using System;
using System.Collections.Generic;
using ChefLogic.Data.DataManager;
using ChefLogic.ViewModel;
using Microsoft.AspNetCore.Mvc;

using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using ChefLogic.Data.DataManager.Admin.User;
using ChefLogicEntity.Model;
using ChefLogicModelData.Enum;


namespace ChefLogic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[JWTAuthorizationFilter]
 //   [Authorize(AppConst.Employee, AppConst.Super_Admin, AppConst.Vendor, AppConst.Vendor_Manager,AppConst.HR, AppConst.Manager)]
    public class UserController : BaseController
    {
        private readonly IUserManager userManager;
      
        private readonly IRoleManager roleManager;
        private readonly IBaseModel baseModel;
        private readonly IConfiguration configuration;

        public UserController(IUserManager userManager, IRoleManager roleManager,
                              IBaseModel baseModel, IConfiguration configuration) : base(configuration)
        {
           
            this.userManager = userManager;
            this.baseModel = baseModel;
            this.configuration = configuration;
            this.roleManager = roleManager;
        }

     
 


        [HttpGet("{id}")]
        public async Task<IActionResult> getById(Guid id)
        {
            baseModel.Data = await userManager.GetById(id);
            return Ok(baseModel);
        }


        [HttpPut]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> updateById(User entity)
        {
            baseModel.Data = await userManager.Update(entity, _userid);
            return Ok(baseModel);
        }


        [HttpPut("ChangePasswordById")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> ChangePasswordById(User entity)
        {
            baseModel.Data = await userManager.UpdatePassword(entity, _userid);
            return Ok(baseModel);
        }

        // code end by kishan on 30/1/2023


        [HttpPost]
         public async Task<IActionResult> Post([FromBody] User model)
        {
            User user = await userManager.Get(model.Email);
            if (user == null)
            {
                baseModel.Data = await userManager.Add(model, _userid);
            }
            else
            {
                baseModel.Message = AppConst.User_Exists;
                baseModel.IsSuccess = false;
            }

            return Ok(baseModel);
        }


        [HttpDelete]
        public async Task<IActionResult> Delete(User record)
        {
            baseModel.Data = await userManager.Delete(record);
            return Ok(baseModel);
        }


      

       
        [HttpGet("GetUserInfoByEmail/{email}")]
        public async Task<IActionResult> getUserInfoEmail(string email)
        {
            baseModel.Data = await userManager.GetUserInfoByEmail(email);
            return Ok(baseModel);
        }
      



        [HttpGet("GetUserInfoById/{id}")]
        public async Task<IActionResult> getProfileById(Guid id)
        {
            baseModel.Data = await userManager.GetUserInfoById(id);
            return Ok(baseModel);
        }
    }
}
