using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.Enum;
using ChefLogicModelData.ViewModel.MenuItem;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
       [Authorize]
    public class MenuItemsController : BaseController
    {
        private readonly IMenuItemManager _menuItemService;
        private readonly IBaseModel _baseModel;

        public MenuItemsController(IMenuItemManager menuItemService, IBaseModel baseModel, IConfiguration config)
            : base(config)
        {
            _menuItemService = menuItemService;
            _baseModel = baseModel;
        }
        [HttpGet]
        public async Task<IActionResult> GetMenuItem()
        {
            IBaseModel baseModel = await _menuItemService.GetMenuItemAsync(_branchid);
            return Ok(baseModel);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTable(Guid id)
        {
            IBaseModel baseModel = await _menuItemService.GetMenuItemIdAsync(id);

            return Ok(baseModel);
        }
        [HttpPost]
        public async Task<IActionResult> CreateMenuItem([FromForm] CreateMenuItemRequest request)
        {
            IBaseModel baseModel = await _menuItemService.CreateMenuItemAsync(request, _branchid);
            return Ok(baseModel);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMenuItem(Guid id, [FromForm] UpdateMenuItemRequest request)
        {
        

            IBaseModel baseModel = await _menuItemService.UpdateMenuItemAsync(request, _branchid);
            return Ok(baseModel);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenuItem(Guid id)
        {
            IBaseModel baseModel = await _menuItemService.DeleteMenuItemAsync(id);

            return Ok(baseModel); ;
        }
    }
}
