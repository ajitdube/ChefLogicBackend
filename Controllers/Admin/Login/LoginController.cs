using ChefLogic.Data.DataManager.Admin.Login;
using ChefLogic.Data.Enum;
using ChefLogic.Data.Model;
using ChefLogic.ViewModel;
using ChefLogicModelData.Enum;
using ChefLogicModelData.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ChefLogic.Controllers.Admin.AdminProfile
{
    [Route("api/[controller]")]
    [ApiController]

    public class LoginController : BaseController
    {
        LoginResponse _loginResponseModel = null;
        public ILoginManager LoginManager { get; }
        public IBaseModel BaseModel { get; }
       // public IUserRoleManager UserRoleManager { get; }

        CustomResponse resmes;

        public LoginController(IConfiguration configuration,
                                ILoginManager loginManager,
                                IBaseModel baseModel
                               )
        {
            resmes = new CustomResponse();
            Configuration = configuration;
            LoginManager = loginManager;
            BaseModel = baseModel;
         //   UserRoleManager = userRoleManager;
            _loginResponseModel = new LoginResponse();


        }
        public IConfiguration Configuration { get; }



        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] User model)
        {
            IBaseModel baseModel = LoginManager.Login(model).Result;
            if (baseModel.IsSuccess)
            {
                var UserLogin = (User)baseModel.Data;
                if (LoginManager.CheckRefreshToken(UserLogin.Id,null).Result)
                {
                    baseModel.IsSuccess = false;
                    baseModel.Message = AppConst.Login_Already;
                    baseModel.Data = null;
                    return Ok(baseModel);
                }
               // var userrole = await UserRoleManager.Get(UserLogin.Id);

                string roleName = string.Empty;
                //if (userrole != null)
                //{
                //    roleName = await UserRoleManager.GetRoleBasedOnUserId(userrole.RoleId);

                //}
                var tokenString = GenerateJSONWebToken(UserLogin, roleName);
                // Extract the expiration time from the token
                var jwtHandler = new JwtSecurityTokenHandler();
                var jwtToken = jwtHandler.ReadJwtToken(tokenString);
                var expirationTime = jwtToken.ValidTo;
                string refreshToken = AddRefreshToken(UserLogin);
                List<User> companyRecord = await LoginManager.GetCompanyRecords(model.Email);
                //Code Done By Kishan Tyagi 
                // Mapping of the User To UserLogInViewModel Data
                //UserLogInViewModel userLogInViewModel = new UserLogInViewModel();
                //userLogInViewModel.Id = UserLogin.Id;
                //userLogInViewModel.Email = UserLogin.Email;
                //userLogInViewModel.CompanyName = UserLogin.CompanyName;
                //userLogInViewModel.FirstName = UserLogin.FirstName;
                //userLogInViewModel.LastName = UserLogin.LastName;
                //userLogInViewModel.RoleName = roleName;
                //userLogInViewModel.UserType = (UserType?)UserLogin.UserType;
                //userLogInViewModel.Status = UserLogin.Status;
                _loginResponseModel._tokenData = tokenString;
                _loginResponseModel._RefreshToken = refreshToken;
                // Include the expiration time in your response
                //_loginResponseModel.TokenExpirationTime = expirationTimeIst.ToString("HH:mm:ss");
                _loginResponseModel.TokenExpirationTime = DateTime.Now.AddSeconds(1170);
          //      _loginResponseModel._user = userLogInViewModel;
             //   _loginResponseModel._userRole = userrole;
              //  _loginResponseModel._companyData = companyRecord;

                baseModel.Data = _loginResponseModel;
                return Ok(baseModel);
               

            }
            else if(baseModel.Message == AppConst.Wrong_password)
            {
                return Ok(baseModel);
            }
            else if (baseModel.Message == AppConst.ID_NotFind)
            {
                return Ok(baseModel);
            }
            else
            {
                resmes.Status = false;
                resmes.Message = "Status is InActive";

            }

            return Ok(resmes);
        }


        //private string GenerateJSONWebToken(User userInfo,string role, UserType userType )
        //{
        //    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Jwt:Key"]));
        //    var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        //    var claims = new[] {
        //    new Claim("UserEmail", userInfo.Email),
        //    new Claim(JwtRegisteredClaimNames.Jti, userInfo.Id.ToString()),           
        //    new Claim("Role",role),
        //    new Claim("UserType",userType.ToString()),

        //    };
        //    var token = new JwtSecurityToken(Configuration["Jwt:Issuer"],
        //      Configuration["Jwt:Issuer"],
        //      claims,
        //      expires: DateTime.Now.AddMinutes(1),
        //      signingCredentials: credentials);

        //    return new JwtSecurityTokenHandler().WriteToken(token);
        //}

        private string GenerateJSONWebToken(User userInfo, string role)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var KeysData = ValidateSecretKeySaltKey(Request);
            //TODOJogi
            if (!KeysData._KeyIsValid)
            {

                // Set the expiration time to 1 hour from the current time
                var expirationTime = DateTime.UtcNow.AddMinutes(20);


                var claims = new[] {
                                new Claim("UserEmail", userInfo.Email),
                                new Claim(JwtRegisteredClaimNames.Jti, userInfo.Id.ToString()),
                                new Claim("Role", role),                              
                                new Claim("_userid", userInfo.Id.ToString()),
                                new Claim("EncryptdecryptKey",AppConst.EncryptdecryptKey),
                                new Claim("RequestType",RequestType(KeysData))
                                 };

                var token = new JwtSecurityToken(
                    Configuration["Jwt:Issuer"],
                    Configuration["Jwt:Issuer"],
                    claims,
                    expires: expirationTime, // Set the expiration time here
                    signingCredentials: credentials
                );

                return new JwtSecurityTokenHandler().WriteToken(token);

            }
            return string.Empty;
        }
        private string RequestType(ChecksSecretSaltKey checksSecretSaltKey)
        {
            return AppConst.WebKey == checksSecretSaltKey.Key ? "Web" : AppConst.MobileKey == checksSecretSaltKey.Key ? "Mobil" : "API";
        }

        private string AddRefreshToken(User UserLogin)
        {
            string rToken = GenerateRefreshToken();
            var RefreshToken = new RefreshToken { UserId = UserLogin.Id, Rtoken = rToken, ExpirationDate = DateTime.UtcNow.AddMinutes(20), CreatedAt = DateTime.UtcNow, IsActive = true };
            LoginManager.UpdateRefreshToken(RefreshToken);
            LoginManager.AddRefreshTokenAsync(RefreshToken);
            return rToken;
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }
        [HttpPost("refreshtoken")]
        public async Task<IActionResult> RefreshToken([FromBody] AccessTokenModel model)
        {
            string _authKey = HttpContext.Request.Headers["Custom-Key"].ToString();

            if (_authKey == HttpContext.Request.Headers["Custom-Key"].ToString())
            {
                var jwtHandler = new JwtSecurityTokenHandler();
                if (!jwtHandler.CanReadToken(model.token))
                {
                    return BadRequest("Invalid token format");
                }

                var token = jwtHandler.ReadJwtToken(model.token);
                var claims = token.Claims;
                var jti = "";
                var jwtEmail = "";

                foreach (Claim c in claims)
                {
                    if (c.Type == "jti")
                        jti = c.Value;

                    if (c.Type == "UserEmail")
                        jwtEmail = c.Value;
                }

                // ✅ Await async method
                if (!await LoginManager.CheckRefreshToken(1, model.RefreshToken))
                {
                    return BadRequest("Invalid client request");
                }

                // ✅ Await async method
                var userResult = await LoginManager.FindbyEmplID(jwtEmail);
                var usr = (User)userResult.Data;

                string RToken = AddRefreshToken(usr);
                string roleName = string.Empty;

                var tokenString = GenerateJSONWebToken(usr, roleName);

                if (usr != null && usr.Id == long.Parse(jti))
                {
                    resmes.Status = true;
                    resmes.Data = new { data = tokenString, rToken = RToken };
                    resmes.Message = "Token:Refresh";
                }
                else
                {
                    resmes.Status = false;
                    resmes.Message = usr == null ? "Please set proper details for refresh Token" : "Token Are Not Valid";
                }
            }
            else
            {
                resmes.Status = false;
                resmes.Message = "AccessDenied:Message";
            }

            return Ok(resmes);
        }



        [HttpPost("Logout/{Id}")]
        public async Task<IActionResult> Logout(long Id)
        {
            await LoginManager.DisableTokenAsync(Id);
            IBaseModel baseModel = new BaseModel();
            baseModel.IsSuccess = true;
            baseModel.Message = "Logout Successfully";
            return Ok(baseModel);
        }
    }
}
