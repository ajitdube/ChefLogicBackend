using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.Enum;
using ChefLogicModelData.ViewModel.Restaurant;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   
    public class RestaurantsController : ControllerBase
    {
        private readonly IRestaurantManager _restaurantManager;

        public RestaurantsController(IRestaurantManager restaurantManager)
        {
            _restaurantManager = restaurantManager;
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
        public async Task<IActionResult> UpdateRestaurant(int id, [FromBody] RestaurantDto request)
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
