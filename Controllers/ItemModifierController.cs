using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.ViewModel.ItemModifier;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemModifierController : BaseController
    {
        private readonly IItemModifierManager _manager;

        public ItemModifierController(IItemModifierManager manager)
        {
            _manager = manager;
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] ItemModifierDto request)
        {
            var result = await _manager.AddItemModifierAsync(request);
            return Ok(result);
        }

        [HttpGet("menu-item/{menuItemId}")]
        public async Task<IActionResult> GetByMenuItem(long menuItemId)
        {
            var result = await _manager.GetModifiersByMenuItemAsync(menuItemId);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var success = await _manager.DeleteItemModifierAsync(id);
            if (!success) return NotFound();
            return Ok(new { message = "Deleted successfully." });
        }
        [HttpGet("menu-items")]
        public async Task<IActionResult> GetMenuItems()
        {
            var items = await _manager.GetMenuItemsAsync();
            return Ok(items);
        }

        [HttpGet("modifier-groups")]
        public async Task<IActionResult> GetModifierGroups()
        {
            var groups = await _manager.GetModifierGroupsAsync();
            return Ok(groups);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetItemModifier(long id)
        {
            var itemModifier = await _manager.GetByIdAsync(id);
            if (itemModifier == null) return NotFound("ItemModifier not found.");

            return Ok(itemModifier);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update(ItemModifierDto dto)
        {
            try
            {
                await _manager.UpdateAsync(dto);
                return Ok(new { message = "Item modifier group updated successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
