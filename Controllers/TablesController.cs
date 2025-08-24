using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.Enum;
using ChefLogicModelData.ViewModel.Table;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Configuration;
using System.Threading.Tasks;

namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TablesController : BaseController
    {
        private readonly ITableManager _tableManager;
        private readonly IBaseModel baseModel;
        private readonly IConfiguration configuration;
        public TablesController(ITableManager tableManager, IBaseModel baseModel, IConfiguration configuration) : base(configuration)
        {
            _tableManager = tableManager;
            this.baseModel = baseModel;
            this.configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetTables([FromQuery] Guid? areaId, [FromQuery] string? filterAvailable)
        {
            IBaseModel baseModel = await _tableManager.GetTablesAsync(areaId, filterAvailable,_branchid);
            return Ok(baseModel);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTable(Guid id)
        {
            IBaseModel baseModel = await _tableManager.GetTableByIdAsync(id);
            
            return Ok(baseModel);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTable([FromBody] CreateTableRequest request)
        {
            IBaseModel baseModel = await _tableManager.CreateTableAsync(request, _branchid);
            return Ok(baseModel); 
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTable(Guid id, [FromBody] UpdateTableRequest request)
        {
            if (id != request.Id) return BadRequest();
            IBaseModel baseModel = await _tableManager.UpdateTableAsync(request);
            
            return Ok(baseModel);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTable(Guid id)
        {
            IBaseModel baseModel = await _tableManager.DeleteTableAsync(id);
            
            return  Ok(baseModel); ;
        }
    }

}
