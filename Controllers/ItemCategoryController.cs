using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.ViewModel.ItemCategory;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   
    public class ItemCategoryController : BaseController
    {
        private readonly IItemCategoryManager _manager;

        public ItemCategoryController(IItemCategoryManager manager)
        {
            _manager = manager;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddCategory([FromBody] ItemCategoryDto request)
        {
             var result = await _manager.AddItemCategoryAsync(request);
                return Ok(result);
           
            
        }
    }
}
