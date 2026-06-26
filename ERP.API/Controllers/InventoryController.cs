using ERP.Application.DTOs;
using ERP.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet("transactions")]
    public async Task<ActionResult<List<InventoryTransactionDto>>> GetTransactions([FromQuery] int? productId)
    {
        var transactions = await _inventoryService.GetTransactionsAsync(productId);
        return Ok(transactions);
    }

    [HttpPost("transactions")]
    public async Task<ActionResult<InventoryTransactionDto>> AddTransaction([FromBody] CreateInventoryTransactionDto dto)
    {
        var transaction = await _inventoryService.AddTransactionAsync(dto, 1);
        return CreatedAtAction(nameof(GetTransactions), null, transaction);
    }
}
