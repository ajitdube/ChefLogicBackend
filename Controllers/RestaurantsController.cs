using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.Enum;
using ChefLogicModelData.ViewModel.Restaurant;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   
    public class RestaurantsController : BaseController
    {
        private readonly IRestaurantManager _restaurantManager;
        private readonly IBaseModel baseModel;
        public RestaurantsController(IRestaurantManager restaurantManager, IBaseModel baseModel)
        {
            _restaurantManager = restaurantManager;
            this.baseModel = baseModel;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateRestaurant([FromBody] RestaurantDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            IBaseModel baseModel  = await _restaurantManager.AddRestaurantAsync(request);

          

            return Ok(baseModel);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRestaurant(Guid id, [FromBody] RestaurantDto request)
        {
            request.RestaurantId = id;
            var result = await _restaurantManager.UpdateRestaurantAsync(request);
            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("phone-codes")]
        public async Task<IActionResult> GetPhoneCodes()
        {
            var phoneCodes = await _restaurantManager.GetPhoneCodesAsync();
            return Ok(phoneCodes);
        }
        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] RestaurantSignupRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            IBaseModel baseModel = await _restaurantManager.SignupRestaurantAsync(request);
          

            return Ok(baseModel);
        }
    }

}
