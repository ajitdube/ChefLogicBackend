using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.Enum;
using ChefLogicModelData.ViewModel.Currency;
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
    
    public class CurrencyController : BaseController
    {
        private readonly ICurrencyManager _currencyService;
        private readonly IBaseModel baseModel;
        private readonly IConfiguration configuration;
        public CurrencyController(ICurrencyManager currencyService, IBaseModel baseModel, IConfiguration configuration) : base(configuration)
        {
            _currencyService = currencyService;
            this.baseModel = baseModel;
            this.configuration = configuration;
        }

        /// <summary>
        /// Add a new currency
        /// </summary>
        [HttpPost("add")]
        public async Task<IActionResult> AddCurrency([FromBody] CurrencyDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RestaurantCurrency) ||
                string.IsNullOrWhiteSpace(dto.CurrencySymbol) ||
                string.IsNullOrWhiteSpace(dto.CurrencyCode))
            {
                return BadRequest("Currency Name, Symbol, and Code are required.");
            }

            var result = await _currencyService.AddCurrencyAsync(dto);
            return Ok(result);
        }

        /// <summary>
        /// Get formatted sample currency
        /// </summary>
        [HttpPost("format")]
        public IActionResult GetFormattedCurrency([FromBody] CurrencyDto dto, [FromQuery] decimal amount = 12345.6789m)
        {
            var formatted = _currencyService.CurrencyFormat(amount, dto);
            return Ok(new { sampleFormat = formatted });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCurrency(Guid id)
        {
            var dto = await _currencyService.GetCurrencyByIdAsync(id);
            if (dto == null) return NotFound();
            return Ok(new
            {
                dto,
                SampleFormat = _currencyService.CurrencyFormat( 12345.6789m, dto)
            });
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateCurrency([FromBody] CurrencyDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RestaurantCurrency) ||
                string.IsNullOrWhiteSpace(dto.CurrencySymbol) ||
                string.IsNullOrWhiteSpace(dto.CurrencyCode))
            {
                return BadRequest("RestaurantCurrency, CurrencySymbol, and CurrencyCode are required.");
            }

            var success = await _currencyService.UpdateCurrencyAsync(dto);
            if (!success) return NotFound();

            return Ok(new { message = "Currency updated successfully" });
        }
    }
}
