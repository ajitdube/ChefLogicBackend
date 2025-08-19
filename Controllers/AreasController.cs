using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.ViewModel.Area;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AreasController :  BaseController
    {
    
     private readonly IAreaManager _areaService;

        public AreasController(IAreaManager areaService)
        {
            _areaService = areaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAreas()
        {
            var result = await _areaService.GetAreasAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetArea(long id)
        {
            var result = await _areaService.GetAreaByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateArea([FromBody] CreateAreaRequest request)
        {
            var result = await _areaService.CreateAreaAsync(request);
            return CreatedAtAction(nameof(GetArea), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateArea(long id, [FromBody] UpdateAreaRequest request)
        {
            if (id != request.Id) return BadRequest();

            var result = await _areaService.UpdateAreaAsync(request);
            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArea(long id)
        {
            var success = await _areaService.DeleteAreaAsync(id);
            if (!success) return NotFound();

            return NoContent();
        }
    }
}
