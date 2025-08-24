using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ChefLogic.Data.DataManager;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ChefLogicEntity.Model;
using ChefLogicModelData.Enum;


namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AppConst.Employee, AppConst.Super_Admin, AppConst.Vendor_Executive, AppConst.Vendor_Manager, AppConst.Manager)]
    public class RoleController : BaseController
    {
        private readonly IRoleManager _dataRepository;
       
        private readonly IBaseModel baseModel;

        public RoleController(IConfiguration configuration,
                              IRoleManager _dataRepository,
                                                         IBaseModel baseModel)
        {
            Configuration = configuration;
            this._dataRepository = _dataRepository;
                     this.baseModel = baseModel;
        }
        public IConfiguration Configuration { get; }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            IEnumerable<Role> record = await _dataRepository.GetAll();
            baseModel.Data = record;
            return Ok(baseModel);
        }

        [HttpGet("GetTdata")]
        public IActionResult GetTdata()
        {
            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getById(Guid id)
        {
            Role record = await _dataRepository.GetById(id);
            baseModel.Data = record;
            return Ok(baseModel);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Role model)
        {
            Role entity = await _dataRepository.Add(model);
            baseModel.Data = entity;
            return Ok(baseModel);
        }


        [HttpPut]
        public async Task<IActionResult> updateById(Role entity)
        {
            Role result = await _dataRepository.Update(entity);
            baseModel.Data = result;
            return Ok(baseModel);
        }


        [HttpDelete]
        public async Task<IActionResult> Delete(Role entity)
        {
            Role record = await _dataRepository.Get(entity.Id);
            bool result = await _dataRepository.Delete(record);
            baseModel.Data = result;
            return Ok(baseModel);
        }
    }
}
