using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.Enum;
using ChefLogicModelData.ViewModel.Area;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AreasController :  BaseController
    {
    
     private readonly IAreaManager _areaService;
        private readonly IBaseModel baseModel;
        private readonly IConfiguration configuration;
        public AreasController(IAreaManager areaService, IBaseModel baseModel, IConfiguration configuration) : base(configuration)
        {
            _areaService = areaService;
            this.baseModel = baseModel;
            this.configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetAreas()
        {
            IBaseModel baseModel= await _areaService.GetAreasAsync(_branchid);

          //  var result = await _areaService.GetAreasAsync(_branchid);
            return Ok(baseModel);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetArea(Guid id)
        {
            IBaseModel baseModel = await _areaService.GetAreaByIdAsync(id);
             
            return Ok(baseModel);
        }

        [HttpPost]
        public async Task<IActionResult> CreateArea([FromBody] CreateAreaRequest request)
        {
            IBaseModel baseModel = await _areaService.CreateAreaAsync(request, _branchid);
            return Ok(baseModel); 
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateArea(Guid id, [FromBody] UpdateAreaRequest request)
        {
          //  if (id != request.Id) return BadRequest();

            IBaseModel baseModel = await _areaService.UpdateAreaAsync(request, _branchid);
            
            return Ok(baseModel);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArea(Guid id)
        {
            IBaseModel baseModel = await _areaService.DeleteAreaAsync(id);
            

            return  Ok(baseModel); 
        }
    }
}
