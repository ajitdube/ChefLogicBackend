using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.ViewModel.Charge;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChargesController : BaseController
    {
        private readonly IChargeManager _chargeManager;

        public ChargesController(IChargeManager chargeManager)
        {
            _chargeManager = chargeManager;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCharge(Guid id)
        {
            var result = await _chargeManager.GetChargeByIdAsync(id);
            if (result == null)
                return NotFound("Charge not found");

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> SaveCharge([FromBody] ChargeRequest request)
        {
            var result = await _chargeManager.AddOrUpdateChargeAsync(request);
            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result);
        }
    }
}
