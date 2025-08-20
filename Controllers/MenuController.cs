using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.Enum;
using ChefLogicModelData.ViewModel.Menu;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class MenuController : BaseController
    {
        private readonly IMenuManager _manager;
        private readonly IBaseModel baseModel;
        public MenuController(IMenuManager manager, IBaseModel baseModel)
        {
            _manager = manager;
            this.baseModel = baseModel;
        }

        [HttpPost]
        public async Task<IActionResult> AddMenu([FromBody] MenuCreateRequest request)
        {
            IBaseModel baseModel = await _manager.AddMenuAsync(request);

           

            return Ok(baseModel);
        }
        [HttpPut("edit")]
        public async Task<IActionResult> EditMenu([FromBody] EditMenuRequest request)
        {
            await _manager.UpdateMenuAsync(request);
            return Ok(new { message = "Menu updated successfully." });
        }
    }

}
