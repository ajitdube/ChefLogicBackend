using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.Enum;
using ChefLogicModelData.ViewModel.Menu;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AppConst.Admin, AppConst.Super_Admin)]
    public class MenuController : BaseController
    {
        private readonly IMenuManager _manager;
        private readonly IBaseModel baseModel;
        private readonly IConfiguration configuration;
        public MenuController(IMenuManager manager, IBaseModel baseModel, IConfiguration configuration) : base(configuration)
        {
            _manager = manager;
            this.baseModel = baseModel;
            this.configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> AddMenu([FromBody] MenuCreateRequest request)
        {
            
           // var branchId = HttpContext.Session.GetString("BranchId");
            IBaseModel baseModel = await _manager.AddMenuAsync(request, _branchid);

           

            return Ok(baseModel);
        }
        [HttpPut("edit")]
        public async Task<IActionResult> EditMenu([FromBody] EditMenuRequest request)
        {

            IBaseModel baseModel = await _manager.UpdateMenuAsync(request, _branchid);
            return Ok(baseModel);
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {

            IBaseModel baseModel  = await _manager.GetMenuAsync(_branchid);
            return Ok(baseModel);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMenu(Guid id)
        {

            IBaseModel baseModel = await _manager.GetMenuByIdAsync(id);
           
            return Ok(baseModel);
        }
    }

}
