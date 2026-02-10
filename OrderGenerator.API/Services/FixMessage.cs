namespace OrderGenerator.API.Services;

public class FixMessage
{
    public Dictionary<int, string> Fields { get; } = new();

    public void Set(int tag, string value)
    {
        Fields[tag] = value;
    }

    public string? Get(int tag)
    {
        Fields.TryGetValue(tag, out var value);
        return value;
    }

    public string Serialize()
    {
        var body = string.Join("\x01", Fields.OrderBy(f => f.Key).Select(f => $"{f.Key}={f.Value}"));
        var bodyLength = System.Text.Encoding.ASCII.GetByteCount(body);
        var header = $"8=FIX.4.4\x019={bodyLength}\x01{body}";
        var checksum = CalculateChecksum(header);
        return $"{header}\x0110={checksum}\x01";
    }

    private static string CalculateChecksum(string msg)
    {
        int sum = 0;
        foreach (byte b in System.Text.Encoding.ASCII.GetBytes(msg))
        {
            sum += b;
        }
        return (sum % 256).ToString("D3");
    }

    public static FixMessage Parse(string msg)
    {
        var message = new FixMessage();
        var fields = msg.Split('\x01');
        foreach (var field in fields)
        {
            if (string.IsNullOrEmpty(field)) continue;
            var parts = field.Split('=');
            if (parts.Length == 2 && int.TryParse(parts[0], out var tag))
            {
                message.Set(tag, parts[1]);
            }
        }
        return message;
    }
}
