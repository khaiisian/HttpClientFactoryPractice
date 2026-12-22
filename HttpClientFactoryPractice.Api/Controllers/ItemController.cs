using HttpClientFactoryPractice.Api.Models;
using HttpClientFactoryPractice.Db.AppDbContextModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HttpClientFactoryPractice.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ItemController : ControllerBase
{
    private readonly AppDbContext _db;

    public ItemController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("List")]
    public async Task<IActionResult> GetItemList()
    {
        var lst = await _db.TblItems.ToListAsync();
        return Ok(lst);
    }

    [HttpGet("Detail/{id}")]
    public async Task<IActionResult> GetItemDetail(int id)
    {
        var item = await _db.TblItems.FirstOrDefaultAsync(x=>x.ItemId == id);
        return Ok(item);
    }

    [HttpPost("Create")]
    public async Task<IActionResult> CreateItem(CreateItemModel model)
    {
        var item = new TblItem
        {
            ItemName = model.ItemName,
            ItemPrice = model.ItemPrice,
            DeleteFlag = false
        };
        await _db.TblItems.AddAsync(item);
        int result = await _db.SaveChangesAsync();
        var message = result > 0 ? "Saving successful." : "Saving failed.";
        return Ok(message);
    }

    [HttpPut("Update/{id}")]
    public async Task<IActionResult> UpdateItem(int id, UpdateItem model)
    {
        var item = await _db.TblItems.FirstOrDefaultAsync(x => x.ItemId == id);

        if (item is null) return NotFound();

        item.ItemName = model.ItemName;
        item.ItemPrice = model.ItemPrice;
        item.DeleteFlag = false;

        int result = await _db.SaveChangesAsync();
        var message = result > 0 ? "Updating successful." : "Updating failed.";
        return Ok(message);
    }

    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> DeleteItem(int id)
    {
        var item = await _db.TblItems.FirstOrDefaultAsync(x => x.ItemId == id);

        if (item is null) return NotFound();

        _db.TblItems.Remove(item);

        int result = await _db.SaveChangesAsync();
        var message = result > 0 ? "Delete successful." : "Delete failed.";
        return Ok(message);
    }
}
