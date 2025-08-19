using ChefLogic.Data.Model;
using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.Enum;
using ChefLogicModelData.ViewModel.Branch;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class BranchController : BaseController
    {
        private readonly IBranchManager _branchService;

        public BranchController(IBranchManager branchService)
        {
            _branchService = branchService;
        }

        [HttpPost]
        public async Task<IActionResult> AddBranch([FromQuery] long restaurantId, [FromBody] BranchRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            IBaseModel baseModel  = await _branchService.AddBranchAsync(restaurantId, request);

       

            return Ok(baseModel);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateBranch([FromBody] BranchRequest request)
        {
            // In real app, RestaurantId should come from logged-in user's claims/session
            long restaurantId = GetRestaurantIdFromUser();

            IBaseModel baseModel = await _branchService.UpdateBranchAsync(request, restaurantId);
             

            return Ok(baseModel);
        }

        private long GetRestaurantIdFromUser()
        {
            // Example: read from JWT claims
            return long.Parse(User.FindFirst("RestaurantId")?.Value ?? "0");
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBranch(int id)
        {
            var success = await _branchService.DeleteBranchAsync(id);
            if (!success) return NotFound();

            return Ok(new { Message = "Branch deleted successfully." });
        }
    }

}
