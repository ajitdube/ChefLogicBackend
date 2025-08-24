using ChefLogicDal.Data.DataManager;
using ChefLogicModelData.ViewModel.Customer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   
    public class CustomerController : BaseController
    {
        private readonly ICustomerManager _manager;

        public CustomerController(ICustomerManager manager)
        {
            _manager = manager;
        }

        [HttpPost]
        public async Task<IActionResult> AddCustomer([FromBody] CustomerRequest request)
        {
            var result = await _manager.AddCustomerAsync(request);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> EditCustomer(Guid id, [FromBody] CustomerEditRequest request)
        {
            var result = await _manager.UpdateCustomerAsync(id, request);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result);
        }
    }

}
