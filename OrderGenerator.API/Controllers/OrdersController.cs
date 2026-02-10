using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using OrderGenerator.API.Models;
using OrderGenerator.API.Services;

namespace OrderGenerator.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly FixClientService _fixService;

    public OrdersController(FixClientService fixService)
    {
        _fixService = fixService;
    }

    [HttpPost("send")]
    public async Task<ActionResult<OrderResponse>> SendOrder([FromBody] OrderRequest request)
    {
        try
        {
            if (!IsValidSymbol(request.Symbol))
                return BadRequest(new OrderResponse { Success = false, Message = "Invalid symbol" });

            if (!IsValidSide(request.Side))
                return BadRequest(new OrderResponse { Success = false, Message = "Invalid side" });

            if (request.Quantity <= 0 || request.Quantity >= 100000)
                return BadRequest(new OrderResponse { Success = false, Message = "Quantity must be between 1 and 99,999" });

            if (request.Price <= 0 || request.Price >= 1000 || request.Price % 0.01m != 0)
                return BadRequest(new OrderResponse { Success = false, Message = "Price must be positive, less than 1000, and multiple of 0.01" });

            var side = request.Side == "Compra" ? '1' : '2';
            var result = await _fixService.SendOrderAsync(request.Symbol, side, request.Quantity, request.Price);

            if (result == null)
            {
                return StatusCode(500, new OrderResponse { Success = false, Message = "No response from server" });
            }

            var execType = result.Get(39);
            var isAccepted = execType == "0";

            return Ok(new OrderResponse
            {
                Success = isAccepted,
                Message = isAccepted ? "Order accepted" : "Order rejected",
                OrderId = result.Get(37),
                ExecType = execType,
                Status = isAccepted ? "New" : "Rejected"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new OrderResponse { Success = false, Message = ex.Message });
        }
    }

    private bool IsValidSymbol(string symbol)
    {
        return symbol is "PETR4" or "VALE3" or "VIIA4";
    }

    private bool IsValidSide(string side)
    {
        return side is "Compra" or "Venda";
    }
}
