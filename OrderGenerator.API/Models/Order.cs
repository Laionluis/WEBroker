namespace OrderGenerator.API.Models;

public class OrderRequest
{
    public string Symbol { get; set; } = "";
    public string Side { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}

public class OrderResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public string? OrderId { get; set; }
    public string? ExecType { get; set; }
    public string? Status { get; set; }
}
