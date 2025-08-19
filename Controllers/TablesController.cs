using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.ViewModel.Table;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   
    public class TablesController : BaseController
    {
        private readonly ITableManager _tableManager;

        public TablesController(ITableManager tableManager)
        {
            _tableManager = tableManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetTables([FromQuery] long? areaId, [FromQuery] string? filterAvailable)
        {
            var result = await _tableManager.GetTablesAsync(areaId, filterAvailable);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTable(long id)
        {
            var result = await _tableManager.GetTableByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTable([FromBody] CreateTableRequest request)
        {
            var result = await _tableManager.CreateTableAsync(request);
            return CreatedAtAction(nameof(GetTable), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTable(long id, [FromBody] UpdateTableRequest request)
        {
            if (id != request.Id) return BadRequest();
            var result = await _tableManager.UpdateTableAsync(request);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTable(long id)
        {
            var success = await _tableManager.DeleteTableAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }

}
