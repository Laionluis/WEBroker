using System.Net.Sockets;
using OrderGenerator.API.Services;

namespace OrderGenerator.API.Services;

public class FixClientService
{
    private TcpClient? _client;
    private NetworkStream? _stream;
    private readonly object _lockObject = new();
    private Dictionary<string, TaskCompletionSource<FixMessage>> _pendingOrders = new();
    private int _orderSequence = 1;
    private CancellationTokenSource? _readCts;
    private readonly string _fixHost = Environment.GetEnvironmentVariable("FIX_HOST") ?? "127.0.0.1";
    private readonly int _fixPort = int.TryParse(Environment.GetEnvironmentVariable("FIX_PORT"), out var port) ? port : 9898;

    public async Task StartAsync()
    {
        try
        {
            _client = new TcpClient();
            await _client.ConnectAsync(_fixHost, _fixPort);
            _stream = _client.GetStream();
            _readCts = new CancellationTokenSource();
            _ = ReadMessagesAsync(_readCts.Token);
            Console.WriteLine("FIX client connected");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error starting FIX client: {ex.Message}");
        }
    }

    public void Stop()
    {
        _readCts?.Cancel();
        _stream?.Close();
        _client?.Close();
    }

    public async Task<FixMessage?> SendOrderAsync(string symbol, char side, int quantity, decimal price)
    {
        var orderId = $"ORD{DateTime.UtcNow.Ticks}{_orderSequence++}";
        
        if (_stream == null || !_client?.Connected == true)
        {
            throw new InvalidOperationException("FIX session not connected");
        }

        var order = new FixMessage();
        order.Set(35, "D");
        order.Set(49, "CLIENT");
        order.Set(56, "SERVER");
        order.Set(34, _orderSequence.ToString());
        order.Set(52, DateTime.UtcNow.ToString("yyyyMMdd-HH:mm:ss"));
        order.Set(11, orderId);
        order.Set(55, symbol);
        order.Set(54, side.ToString());
        order.Set(38, quantity.ToString());
        order.Set(40, "2");
        order.Set(44, price.ToString("F2"));

        var tcs = new TaskCompletionSource<FixMessage>();
        lock (_lockObject)
        {
            _pendingOrders[orderId] = tcs;
        }

        await _stream.WriteAsync(System.Text.Encoding.ASCII.GetBytes(order.Serialize()));

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        try
        {
            var result = await tcs.Task.WaitAsync(cts.Token);
            return result;
        }
        catch (OperationCanceledException)
        {
            lock (_lockObject)
            {
                _pendingOrders.Remove(orderId);
            }
            return null;
        }
    }

    private async Task ReadMessagesAsync(CancellationToken cancellationToken)
    {
        byte[] buffer = new byte[4096];
        try
        {
            while (!cancellationToken.IsCancellationRequested && _stream != null)
            {
                int bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
                if (bytesRead == 0) break;

                var message = System.Text.Encoding.ASCII.GetString(buffer, 0, bytesRead);
                var parts = message.Split(new[] { "8=FIX.4.4" }, StringSplitOptions.RemoveEmptyEntries);
                
                foreach (var part in parts)
                {
                    if (string.IsNullOrWhiteSpace(part)) continue;
                    
                    var msg = FixMessage.Parse("8=FIX.4.4" + part);
                    var msgType = msg.Get(35);
                    
                    if (msgType == "8")
                    {
                        var clOrdId = msg.Get(11);
                        if (clOrdId != null)
                        {
                            lock (_lockObject)
                            {
                                if (_pendingOrders.TryGetValue(clOrdId, out var tcs))
                                {
                                    _pendingOrders.Remove(clOrdId);
                                    tcs.SetResult(msg);
                                }
                            }
                        }
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading messages: {ex.Message}");
        }
    }
}
