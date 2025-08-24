using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using ChefLogic.Data.Enum;
using ChefLogicModelData.Enum;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using static ChefLogicModelData.Enum.ExtensionMethod;

public class BaseController : ControllerBase
{
    

    #region Public Properties
    public ActionContextAccessor _accessor;
    public string _DefaultencryptionKey;
    public string _IPAddress => ReturnIpAddress();

   
    public bool IsDevelopment;
    public int TokenExpiredTime;
    #endregion

    #region Private Properties
    private readonly IConfiguration _config;
    private readonly IUtil _util;
    #endregion

    public enumRequestType _enumRequestType
    {
        get
        {
            StringValues returnTokenValue = GetTokenFromHeader();
            if (!string.IsNullOrWhiteSpace(returnTokenValue))
            {
                string TokenValue = returnTokenValue[0].Split(' ')[1];
                return Request.Headers != null && !string.IsNullOrEmpty(TokenValue)
                    ? enumRequestType.WebAPI //(enumRequestType)(ValidateToken(TokenValue)?.FindFirst(AppConst.RequestType)?.Value)
                    : enumRequestType.Website;
            }
            return enumRequestType.Website;
        }
    }

    protected ChecksSecretSaltKey ValidateSecretKeySaltKey(HttpRequest request)

    {
        ChecksSecretSaltKey checksSecretSaltKey  = new ChecksSecretSaltKey();
        IHeaderDictionary headers = request.Headers;

        if (headers.Keys.Any(x => x.Contains(AppConst.Key, StringComparison.OrdinalIgnoreCase)) )
        {
            headers.TryGetValue(AppConst.Key, out StringValues vs);
            string Key = vs.ToString();
          
            if (
                !string.IsNullOrEmpty(Key.Trim()) && !string.IsNullOrWhiteSpace(Key.Trim())
                
                )
            {
                checksSecretSaltKey.Key = Key.Trim();

                checksSecretSaltKey._KeyIsValid = true;
            }
            else
            {
                checksSecretSaltKey._KeyIsValid = false;
            }
        }
        else
        {
            checksSecretSaltKey._KeyIsValid = false;
        }
        return checksSecretSaltKey;
    }

   
    public Guid _userid
    {
        get
        {
            StringValues returnTokenValue = GetTokenFromHeader();
            if (!string.IsNullOrWhiteSpace(returnTokenValue))
            {
                string TokenValue = returnTokenValue[0].Split(' ')[1];
                return Request.Headers != null && !string.IsNullOrEmpty(TokenValue)
                    ? Guid.Parse(ValidateToken(TokenValue)?.FindFirst("_userid")?.Value)
                    : Guid.Empty; 
            }
            return Guid.Empty; 
        }
    }
    public Guid _branchid
    {
        get
        {
            StringValues returnTokenValue = GetTokenFromHeader();
            if (!string.IsNullOrWhiteSpace(returnTokenValue))
            {
                string TokenValue = returnTokenValue[0].Split(' ')[1];

                if (Request.Headers != null && !string.IsNullOrEmpty(TokenValue))
                {
                    var principal = ValidateToken(TokenValue);

                    var branchIdClaim = principal?.FindFirst("_branchid")?.Value;

                    if (Guid.TryParse(branchIdClaim, out var branchId))
                        return branchId;

                   
                }
            }

            return Guid.Empty;  // default if claim not found or invalid
        }
    }

    public string EncryptdecryptKey
    {
        get
        {
            StringValues returnTokenValue = GetTokenFromHeader();
            if (!string.IsNullOrWhiteSpace(returnTokenValue))
            {
                string TokenValue = returnTokenValue[0].Split(' ')[1];
                return Request.Headers != null && !string.IsNullOrEmpty(TokenValue)
                    ? Convert.ToString(ValidateToken(TokenValue)?.FindFirst(AppConst.EncryptdecryptKey)?.Value)
                    : string.Empty;
            }
            return string.Empty;
        }
    }
    public BaseController(IConfiguration configuration = null, IUtil util = null)
    {
        if (util._IsNull())
            _util = new Util(configuration);
        else
            _util = util;
        _config = configuration;
        IsDevelopment = _config._Isnotnull() && _config.GetValue<bool>("Commonkeys:IsDevelopment");
         TokenExpiredTime = _config._Isnotnull() ? _config.GetValue<int>("Commonkeys:TokenExpiredTime") : AppConst.ONE;

    var remaining = TimeSpan.FromHours(24) - DateTime.Now.TimeOfDay;
        TokenExpiredTime = Convert.ToInt32(remaining.TotalMinutes);
      //  TokenExpiredTime = Convert.ToInt32((TimeSpan.FromHours(24) - DateTime.UtcNow.TimeOfDay).TotalMinutes);
        _DefaultencryptionKey = _config._Isnotnull() ? _config.GetValue<string>("Commonkeys:DefaultencryptionKey") : string.Empty;
    }
    private StringValues GetTokenFromHeader()
    {

        Request.Headers.TryGetValue(AppConst.Authorization, out StringValues returnTokenValue);
        return returnTokenValue;
    }
    protected string ReturnIpAddress()
    {
        _accessor = new ActionContextAccessor();
        return _accessor.ActionContext.HttpContext.Connection.RemoteIpAddress.ToString();
    }
    //[HttpGet("ValidateToken")]
    //protected ClaimsPrincipal ValidateToken(string jwtToken)
    //{
    //    try
    //    {
    //        if (!string.IsNullOrEmpty(jwtToken))
    //        {
    //           // var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
    //           // var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

    //            IdentityModelEventSource.ShowPII = true;
    //            TokenValidationParameters validationParameters = new TokenValidationParameters
    //            {
    //                ValidateLifetime = true,
    //                ValidAudience = _config["Jwt:Issuer"],
    //                //TODOStartup.Custom_ConfigInfo[Services.ValidAudience],
    //                ValidIssuer = _config["Jwt:Issuer"],//Startup.Custom_ConfigInfo[Services.ValidIssuer],
    //                IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"])),
    //                ClockSkew = TimeSpan.Zero,
    //                RequireExpirationTime = true,
    //                RequireSignedTokens = true,
    //            };
    //            ClaimsPrincipal principal = new JwtSecurityTokenHandler().ValidateToken(jwtToken, validationParameters, out SecurityToken validatedToken);

    //            return principal;
    //        }
    //        else
    //        {
    //            return new ClaimsPrincipal();
    //        }
    //    }
    //    catch (Exception)
    //    {
    //        return new ClaimsPrincipal();
    //    }
    //    finally
    //    {
    //    }
    //}
    protected ClaimsPrincipal ValidateToken(string jwtToken)
    {
        try
        {
            if (string.IsNullOrEmpty(jwtToken) || _config == null)
                return new ClaimsPrincipal();

            var key = _config["Jwt:Key"];
            var issuer = _config["Jwt:Issuer"];

            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(issuer))
                throw new InvalidOperationException("JWT configuration is missing (Key/Issuer).");

            var validationParameters = new TokenValidationParameters
            {
                ValidateLifetime = true,
                ValidAudience = issuer,
                ValidIssuer = issuer,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                ClockSkew = TimeSpan.Zero,
                RequireExpirationTime = true,
                RequireSignedTokens = true,
            };

            var handler = new JwtSecurityTokenHandler();
            return handler.ValidateToken(jwtToken, validationParameters, out SecurityToken validatedToken);
        }
        catch (Exception ex)
        {
            // Optional: log ex.ToString() to see the root cause
            return new ClaimsPrincipal();
        }
    }
    //protected ClaimsPrincipal ValidateToken(string jwtToken)
    //{
    //    try
    //    {
    //        if (!string.IsNullOrEmpty(jwtToken))
    //        {
    //            // var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
    //            // var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

    //            IdentityModelEventSource.ShowPII = true;
    //            TokenValidationParameters validationParameters = new TokenValidationParameters
    //            {
    //                ValidateLifetime = true,
    //                ValidAudience = _config["Jwt:Issuer"],
    //                //TODOStartup.Custom_ConfigInfo[Services.ValidAudience],
    //                ValidIssuer = _config["Jwt:Issuer"],//Startup.Custom_ConfigInfo[Services.ValidIssuer],
    //                IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"])),
    //                ClockSkew = TimeSpan.Zero,
    //                RequireExpirationTime = true,
    //                RequireSignedTokens = true,
    //            };
    //            ClaimsPrincipal principal = new JwtSecurityTokenHandler().ValidateToken(jwtToken, validationParameters, out SecurityToken validatedToken);

    //            return principal;
    //        }
    //        else
    //        {
    //            return new ClaimsPrincipal();
    //        }
    //    }
    //    catch (Exception)
    //    {
    //        return new ClaimsPrincipal();
    //    }
    //    finally
    //    {
    //    }
    //}
    #region Assign Data 
    public string Name
    {
        get
        {
            string token = GetTokenFromHeader();
            return HttpContext != null && !string.IsNullOrEmpty(token)
                ? Convert.ToString(ValidateToken(token)?.FindFirst("Name")?.Value)
                : string.Empty;
        }
    }

    public string LoginName
    {
        get
        {
            string token = GetTokenFromHeader();
            return HttpContext != null && !string.IsNullOrEmpty(token)
                ? Convert.ToString(ValidateToken(token)?.FindFirst(AppConst.LOGINNAME)?.Value)
                : string.Empty;
        }
    }


    public Guid LoggedId
    {
        get
        {
            try
            {
               
               
                StringValues token = GetTokenFromHeader();
                string TokenValue = token[0].Split(' ')[1];
                return HttpContext != null && !string.IsNullOrEmpty(TokenValue)
                    ? new Guid((ValidateToken(TokenValue)?.FindFirst(AppConst.USERID)?.Value))
                    : throw new CoreException("you are not authorized to access");
            }
            catch (Exception)
            {
                throw new CoreException("you are not authorized to access");
            }
        }
    }
   
  
   
  
   
    #endregion

    #region Return Data
    protected IActionResult ReturnData(enumStatusCodes enumStatusCodes)
    {
        BaseModel baseModel = new BaseModel
        {
            IsSuccess = false,
            StatusCode = enumStatusCodes._GetDisplayShortValue(),
            Message = enumStatusCodes._GetDisplayPromptValue(),
            Data = DBNull.Value
        };
        return Ok(baseModel);
    }
    protected IActionResult ReturnData(NetWorkStatus enumStatusCodes)
    {
        BaseModel baseModel = new BaseModel
        {
            IsSuccess = false,
            StatusCode = enumStatusCodes._GetDisplayShortValue(),
            Message = enumStatusCodes._GetDisplayPromptValue(),
            Data = DBNull.Value
        };
        return Ok(baseModel);
    }
    protected IActionResult ReturnData(IBaseModel baseModel)
    {
        return Ok(baseModel);
    }
    protected IActionResult ReturnData(enumStatusCodes enumStatusCodes, dynamic data)
    {
        BaseModel baseModel = new BaseModel
        {
            IsSuccess = false,
            Data = data,
            StatusCode = enumStatusCodes._GetDisplayShortValue(),
            Message = enumStatusCodes._GetDisplayPromptValue()
        };
        return Ok(baseModel);
    }
    protected IActionResult ReturnData(enumStatusCodes enumStatusCodes, dynamic data, bool isSuccess)
    {
        BaseModel baseModel = new BaseModel
        {
            IsSuccess = isSuccess,
            Data = data,
            StatusCode = enumStatusCodes._GetDisplayShortValue(),
            Message = enumStatusCodes._GetDisplayPromptValue()
        };
        return Ok(baseModel);
    }
    protected IActionResult ReturnDataEx(IBaseModel baseModel, Exception exception = null)
    {

        if (exception._IsNull())
        {
            return Ok(baseModel);
        }
        else
        {
            switch (exception.HResult)
            {
                case -2146233033:


                    baseModel.IsSuccess = false;
                    baseModel.Data = DBNull.Value;
                    baseModel.StatusCode = enumStatusCodes.SomethingWentWrongWhileDecrypting._GetDisplayShortValue();
                    baseModel.Message = enumStatusCodes.SomethingWentWrongWhileDecrypting._GetDisplayPromptValue();
                    break;
                case -2146233087:
                    baseModel.IsSuccess = false;
                    baseModel.Data = DBNull.Value;
                    baseModel.StatusCode = enumStatusCodes.EncryptDecryptkeyInvalid._GetDisplayShortValue();
                    baseModel.Message = enumStatusCodes.EncryptDecryptkeyInvalid._GetDisplayPromptValue();

                    break;

                case -2146233088:
                    baseModel.IsSuccess = false;
                    baseModel.Data = DBNull.Value;
                    baseModel.StatusCode = enumStatusCodes.InvalidPayload._GetDisplayShortValue();
                    baseModel.Message = enumStatusCodes.InvalidPayload._GetDisplayPromptValue();
                    break;

                default:
                    baseModel.IsSuccess = false;
                    baseModel.Data = DBNull.Value;
                    baseModel.StatusCode = enumStatusCodes.OopsSomethingUnexceptedHappensRequestYouToWait._GetDisplayShortValue();
                    baseModel.Message = enumStatusCodes.OopsSomethingUnexceptedHappensRequestYouToWait._GetDisplayPromptValue();
                    break;

            }
            return BadRequest(baseModel);
        }


    }
    #endregion
    protected OkObjectResult ValidateModel(dynamic modelValidate)
    {
        ModelState.Clear();
        TryValidateModel(modelValidate);
        if (!ModelState.IsValid)
        {
            ModelStateDictionary modelState = ModelState;
            ValidationError temp = modelState.Keys.OrderByDescending(x => x)
                .SelectMany(key => modelState[key].Errors.Select(x => new ValidationError(false, x.ErrorMessage.Split("|")[0], x.ErrorMessage.Split("|")[1])))
                .FirstOrDefault();
            return Ok(new BaseModel
            {
                IsSuccess = temp.IsSuccess,
                Data = DBNull.Value,
                Message = temp.Message,
                StatusCode = temp.StatusCode
            });
        }
        else
        {
            return new OkObjectResult("success");
        }
    }

}