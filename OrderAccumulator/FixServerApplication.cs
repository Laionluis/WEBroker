using System.Net;
using System.Net.Sockets;

namespace OrderAccumulator;

public class FixServer
{
    private TcpListener? _listener;
    private readonly ExposureTracker _exposureTracker = new();
    private int _executionId = 1;
    private CancellationTokenSource? _cts;

    public async Task StartAsync()
    {
        _cts = new CancellationTokenSource();
        _listener = new TcpListener(System.Net.IPAddress.Any, 9898);
        _listener.Start();
        _ = AcceptClientsAsync(_cts.Token);
    }

    public async Task StopAsync()
    {
        _cts?.Cancel();
        _listener?.Stop();
    }

    private async Task AcceptClientsAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested && _listener != null)
            {
                var client = await _listener.AcceptTcpClientAsync(cancellationToken);
                _ = HandleClientAsync(client, cancellationToken);
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            Console.WriteLine($"Error accepting clients: {ex.Message}");
        }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken cancellationToken)
    {
        using (client)
        using (var stream = client.GetStream())
        {
            byte[] buffer = new byte[4096];
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
                    if (bytesRead == 0) break;

                    var message = System.Text.Encoding.ASCII.GetString(buffer, 0, bytesRead);
                    var parts = message.Split(new[] { "8=FIX.4.4" }, StringSplitOptions.RemoveEmptyEntries);
                    
                    foreach (var part in parts)
                    {
                        if (string.IsNullOrWhiteSpace(part)) continue;
                        
                        var msg = FixMessage.Parse("8=FIX.4.4" + part);
                        var msgType = msg.Get(35);
                        
                        if (msgType == "D")
                        {
                            var response = ProcessNewOrderSingle(msg);
                            await stream.WriteAsync(System.Text.Encoding.ASCII.GetBytes(response.Serialize()));
                        }
                    }
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling client: {ex.Message}");
            }
        }
    }

    private FixMessage ProcessNewOrderSingle(FixMessage message)
    {
        try
        {
            var clOrdId = message.Get(11) ?? "";
            var symbol = message.Get(55) ?? "";
            var sideStr = message.Get(54);
            var quantityStr = message.Get(38);
            var priceStr = message.Get(44);

            if (string.IsNullOrEmpty(symbol) || !char.TryParse(sideStr, out var side) || 
                !int.TryParse(quantityStr, out var quantity) ||
                !decimal.TryParse(priceStr, out var price))
            {
                throw new InvalidOperationException("Invalid order data");
            }

            bool accepted = _exposureTracker.TryAddOrder(symbol, side, quantity, price, out var newExposure);

            var execReport = new FixMessage();
            execReport.Set(35, "8");
            execReport.Set(49, "SERVER");
            execReport.Set(56, "CLIENT");
            execReport.Set(34, DateTime.UtcNow.Ticks.ToString());
            execReport.Set(52, DateTime.UtcNow.ToString("yyyyMMdd-HH:mm:ss"));
            execReport.Set(37, $"ORD{_executionId++}");
            execReport.Set(11, clOrdId);
            execReport.Set(17, $"EXEC{DateTime.UtcNow.Ticks}");
            execReport.Set(55, symbol);
            execReport.Set(54, side.ToString());
            execReport.Set(38, quantity.ToString());
            execReport.Set(44, price.ToString("F2"));
            execReport.Set(39, accepted ? "0" : "8");
            execReport.Set(150, accepted ? "0" : "8");

            if (accepted)
            {
                execReport.Set(14, quantity.ToString());
                execReport.Set(6, price.ToString("F2"));
                execReport.Set(151, "0");
            }

            Console.WriteLine($"Order {clOrdId}: {(accepted ? "ACCEPTED" : "REJECTED")} | Symbol: {symbol} | Exposure: {newExposure:C}");

            return execReport;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error processing order: {ex.Message}");
            throw;
        }
    }
}
