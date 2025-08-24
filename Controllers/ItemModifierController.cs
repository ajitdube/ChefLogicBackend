using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.Enum;
using ChefLogicModelData.ViewModel.ItemModifier;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemModifierController : BaseController
    {
        private readonly IItemModifierManager _manager;
        private readonly IBaseModel baseModel;
        private readonly IConfiguration configuration;
        public ItemModifierController(IItemModifierManager manager, IBaseModel baseModel, IConfiguration configuration) : base(configuration)
        {
            _manager = manager;
            this.baseModel = baseModel;
            this.configuration = configuration;
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] ItemModifierDto request)
        {
            IBaseModel baseModel = await _manager.AddItemModifierAsync(request);
            return Ok(baseModel);
        }

        [HttpGet("menu-item/{menuItemId}")]
        public async Task<IActionResult> GetByMenuItem(Guid menuItemId)
        {
            IBaseModel baseModel = await _manager.GetModifiersByMenuItemAsync(menuItemId);
            return Ok(baseModel);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            IBaseModel baseModel = await _manager.DeleteItemModifierAsync(id);
            
            return Ok(baseModel);
        }
        [HttpGet("menu-items")]
        public async Task<IActionResult> GetMenuItems()
        {
            IBaseModel baseModel = await _manager.GetMenuItemsAsync();
            return Ok(baseModel);
        }

        [HttpGet("modifier-groups")]
        public async Task<IActionResult> GetModifierGroups()
        {
            IBaseModel baseModel = await _manager.GetModifierGroupsAsync();
            return Ok(baseModel);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetItemModifier(Guid id)
        {
            IBaseModel baseModel = await _manager.GetByIdAsync(id);
           

            return Ok(baseModel);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update(ItemModifierDto dto)
        {
           
                IBaseModel baseModel = await _manager.UpdateAsync(dto);
                return Ok(baseModel);
           
        }
    }
}
