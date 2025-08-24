using ChefLogic.Data.DataManager;
using ChefLogic.Data.Enum;
using ChefLogic.ViewModel;
using ChefLogicModelData.Enum;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
 
using System;
using System.Configuration;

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
        private readonly IConfiguration configuration;

        private readonly IBaseModel baseModel;

        public UnAuthorizedController(IConfiguration configuration,IBaseModel baseModel)
        {
           
            this.configuration = configuration;
            this.baseModel = baseModel;
        }
        [HttpGet("TokenExpiredOrInValid")]
        public IActionResult TokenExpiredOrInValid()
        {
            baseModel.IsSuccess = false;
            baseModel.Data = DBNull.Value;
            baseModel.Message = enumStatusCodes.SessionTokenExpire.ToString();
            baseModel.StatusCode = null;
         
            return Ok(baseModel);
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
            baseModel.IsSuccess = false;
            baseModel.Data = DBNull.Value;
            baseModel.Message = "You are not authorized to access this resource.";
            baseModel.StatusCode = null;

            return Ok(baseModel);
            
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
