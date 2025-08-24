using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.Enum;
using ChefLogicModelData.ViewModel.ItemCategory;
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
    public class ItemCategoryController : BaseController
    {
        private readonly IItemCategoryManager _manager;
        private readonly IBaseModel baseModel;
        private readonly IConfiguration configuration;
        public ItemCategoryController(IItemCategoryManager manager, IBaseModel baseModel, IConfiguration configuration) : base(configuration)
        {
            _manager = manager;
            this.baseModel = baseModel;
            this.configuration = configuration;
        }
        [HttpGet]
        public async Task<IActionResult> GetItemCategory()
        {
            IBaseModel baseModel = await _manager.GetItemCategoryAsync(_branchid);
            return Ok(baseModel);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTable(Guid id)
        {
            IBaseModel baseModel = await _manager.GetCategoryByIdAsync(id);

            return Ok(baseModel);
        }
        [HttpPost("add")]
        public async Task<IActionResult> AddCategory([FromBody] ItemCategoryDto request)
        {
            IBaseModel baseModel = await _manager.AddItemCategoryAsync(request,_branchid);
                return Ok(baseModel);
           
            
        }
        [HttpPost("Update")]
        public async Task<IActionResult> AddOrUpdateCategory([FromBody] ItemCategoryDto request)
        {
            if (request == null)
                return BadRequest("Invalid request.");

            IBaseModel baseModel = await _manager.UpdateItemCategoryAsync(request, _branchid);
            return Ok(baseModel);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTable(Guid id)
        {
            IBaseModel baseModel = await _manager.DeleteCategoryAsync(id);

            return Ok(baseModel); ;
        }
    }
}
