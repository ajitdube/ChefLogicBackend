using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.Enum;
using ChefLogicModelData.ViewModel.Tax;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaxController : BaseController
    {
        private readonly ITaxManager _taxService;
        private readonly IBaseModel _baseModel;

        public TaxController(ITaxManager taxService, IBaseModel baseModel, IConfiguration config)
            : base(config)
        {
            _taxService = taxService;
            _baseModel = baseModel;
        }

        [HttpGet]
        public async Task<IActionResult> GetTaxes()
        {
            var result = await _taxService.GetAllTaxesAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTax(Guid id)
        {
            var result = await _taxService.GetTaxByIdAsync(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTax([FromBody] TaxDto request)
        {
            var result = await _taxService.CreateTaxAsync(request);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTax(Guid id, [FromBody] TaxDto request)
        {
            if (id != request.Id) return BadRequest("Mismatched Ids");

            var result = await _taxService.UpdateTaxAsync(request);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTax(Guid id)
        {
            var result = await _taxService.DeleteTaxAsync(id);
            return Ok(result);
        }

        //[HttpGet("settings")]
        //public async Task<IActionResult> GetTaxSettings()
        //{
        //    var result = await _taxService.GetTaxSettingsAsync(_branchid);
        //    return Ok(result);
        //}

        //[HttpPut("settings")]
        //public async Task<IActionResult> SaveTaxSettings([FromBody] TaxSettingsDto settings)
        //{
        //    var result = await _taxService.SaveTaxSettingsAsync(settings, _branchid);
        //    return Ok(result);
        //}
    }
    }
