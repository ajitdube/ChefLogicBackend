using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.Enum;
using ChefLogicModelData.ViewModel.ModifierGroup;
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
    public class ModifierGroupController : BaseController
    {
        private readonly IModifierGroupManager _service;
        private readonly IBaseModel baseModel;
        private readonly IConfiguration configuration;
        public ModifierGroupController(IModifierGroupManager service,  IBaseModel baseModel,IConfiguration config) : base(config)
        {
            _service = service;
            this.baseModel = baseModel;
            this.configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> CreateModifierGroup([FromBody] ModifierGroupDto dto)
        {
            IBaseModel baseModel = await _service.CreateModifierGroupAsync(dto, _branchid);
            return Ok(baseModel);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateModifierGroup(Guid id, [FromBody] UpdateModifierGroupDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch");

            var result = await _service.UpdateModifierGroupAsync(dto);
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetModifierGroup(Guid id)
        {
            IBaseModel baseModel = await _service.GetModifierGroupAsync(id);
            return Ok(baseModel);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteModifierGroup(Guid id)
        {
            IBaseModel baseModel = await _service.DeleteModifierGroupAsync(id);
            return Ok(baseModel);
        }
    }

}
