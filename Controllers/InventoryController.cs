using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly AppDbContext _context;

    public InventoryController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("add-stock")]
    public async Task<IActionResult> AddStock(InventoryItem item)
    {
        item.LastUpdated = DateTime.UtcNow;

        _context.InventoryItems.Add(item);

        await _context.SaveChangesAsync();

        return Ok(item);
    }

    [HttpPatch("{id}/adjust-stock")]
    public async Task<IActionResult> AdjustStock(
        int id,
        [FromBody] int adjustment)
    {
        var item = await _context.InventoryItems.FindAsync(id);

        if (item == null)
        {
            return NotFound();
        }

        item.Quantity += adjustment;

        item.LastUpdated = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(item);
    }
}