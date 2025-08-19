using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ChefLogic.Data.DataManager;
using ChefLogic.ViewModel;
 
using System;

namespace ChefLogic.Controllers.Admin.Login
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnAuthorizedController : BaseController
    {
        //[HttpGet("TokenEmpty")]
        //public IActionResult TokenEmpty()
        //{
        //    _baseModel.IsSuccess = false;
        //    //_ICustomLogs.Info("some buddy api call without token passed");
        //    _baseModel.Message = CoreCommon.Data.Enum.enumStatusCodes.TokenRequired._GetDisplayPromptValue();
        //    _baseModel.StatusCode = CoreCommon.Data.Enum.enumStatusCodes.TokenRequired._GetDisplayShortValue();
        //    _baseModel.Data = DBNull.Value;
        //    return Ok(_baseModel);
        //}
        [HttpGet("TokenExpiredOrInValid")]
        public IActionResult TokenExpiredOrInValid()
        {
            var response = CustomResponse.JsonResult(true, null, "TokenExpiredOrInValid");
            return Ok(response);
        }
        //[HttpGet("TimeExpired")]
        //public IActionResult TimeExpired()
        //{
        //    _baseModel.IsSuccess = false;
        //    _baseModel.Data = DBNull.Value;
        //    //_ICustomLogs.Info("This time service down, please contact to admin");
        //    _baseModel.Message = CoreCommon.Data.Enum.enumStatusCodes.OhhServiceDownAtThisTime._GetDisplayPromptValue();
        //    _baseModel.StatusCode = CoreCommon.Data.Enum.enumStatusCodes.OhhServiceDownAtThisTime._GetDisplayShortValue();
        //    return Ok(_baseModel);
        //}
        //[HttpGet("IpAddressNotMatch")]
        //public IActionResult IpAddressNotMatch()
        //{
        //    _baseModel.IsSuccess = false;
        //    _baseModel.Data = DBNull.Value;
        //    //_ICustomLogs.Info("Ip address not Match");
        //    _baseModel.Message = CoreCommon.Data.Enum.enumStatusCodes.ItSeemsYourIPaddressDoesNotMatchOurDatabase._GetDisplayPromptValue();
        //    _baseModel.StatusCode = CoreCommon.Data.Enum.enumStatusCodes.ItSeemsYourIPaddressDoesNotMatchOurDatabase._GetDisplayShortValue();
        //    return Ok(_baseModel);
        //}


        [HttpGet("UnAuthorizeReturn")]
        public IActionResult UnAuthorizeReturn()
        {
            var response = CustomResponse.JsonResult(true, null, "Unauthorized: 401");
            return Ok(response);
        }

        //[HttpGet("RoleNotMatch")]
        //public IActionResult RoleNotMatch()
        //{
        //    _baseModel.IsSuccess = false;
        //    _baseModel.Data = DBNull.Value;
        //    //_ICustomLogs.Info("Role Not match, please contact to admin");
        //    _baseModel.Message = CoreCommon.Data.Enum.enumStatusCodes.RoleNotmatch._GetDisplayPromptValue();
        //    _baseModel.StatusCode = CoreCommon.Data.Enum.enumStatusCodes.RoleNotmatch._GetDisplayShortValue();
        //    return Ok(_baseModel); ;
        //}
    }
}
