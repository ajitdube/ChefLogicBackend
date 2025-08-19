using ChefLogic.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
 
using Microsoft.AspNetCore.Mvc.Authorization;
 
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using System.Configuration;
using ChefLogic.Data.Model;


namespace ChefLogic
{
    
    public class AuthorizeAttribute : TypeFilterAttribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AuthorizeAttribute"/> class.
        /// </summary>
        /// <param name="claim">The claim<see cref="string[]"/>.</param>
        public AuthorizeAttribute(params string[] claim) : base(typeof(JWTAuthorizationFilter))
        {
            Arguments = new object[] { claim };
        }
    }
    //[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method) ]
    public class JWTAuthorizationFilter :   IAuthorizationFilter
    {
        /// <summary>
        /// Defines the _claim.
        /// </summary>
        internal readonly string[] _claim;
        public IConfiguration Configuration { get; }
        /// <summary>
        /// Initializes a new instance of the <see cref="AuthorizeFilter"/> class.
        /// </summary>
        /// <param name="claim">The claim<see cref="string[]"/>.</param>
        public JWTAuthorizationFilter( IConfiguration configuration, params string[] claim)
        {
            _claim = claim;
            Configuration = configuration;

        }
        private ClaimsPrincipal ValidateTokenReturne(string jwtToken)
        {
            try
            {


                if (!string.IsNullOrEmpty(jwtToken))
                {
                    IdentityModelEventSource.ShowPII = true;
                    TokenValidationParameters validationParameters = new TokenValidationParameters
                    {
                        ValidateLifetime = true,
                        ValidAudience = Configuration["Jwt:Issuer"],
                        ValidIssuer = Configuration["Jwt:Issuer"],
                        IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Jwt:Key"])),
                        ClockSkew = TimeSpan.Zero,
                        RequireExpirationTime = true,
                        RequireSignedTokens = true,
                    };
                    ClaimsPrincipal principal = new JwtSecurityTokenHandler().ValidateToken(jwtToken, validationParameters, out SecurityToken validatedToken);

                    return principal;
                }
                else
                {
                    return new ClaimsPrincipal();
                }
            }
            catch (Exception)
            {
                return new ClaimsPrincipal();
            }
            finally
            {
            }
        }
        public string RoleType(string token)
        {

            return ValidateTokenReturne(token).FindFirst("ROLE")?.Value;

        }

        public string UserType(string token)
        {

            return ValidateTokenReturne(token).FindFirst("USERTYPE")?.Value;

        }
        private static void IsTokenValidate(AuthorizationFilterContext context, out string Token)
        {
            context.HttpContext.Request.Headers.TryGetValue("Authorization", out StringValues returnTokenValue);

            // Check if the array has any elements before accessing index 0
            Token = returnTokenValue.Count > 0
                ? returnTokenValue[0].Split(' ').Length > 1
                    ? returnTokenValue[0].Split(' ')[1]
                    : returnTokenValue[0]
                : null;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {

            string TokenData = string.Empty;
            IsTokenValidate(context, out TokenData);

            ChefLogicContext context1 = new ChefLogicContext();

            if (!string.IsNullOrEmpty(UserType(TokenData)))
            {
                
                var userEmail = context.HttpContext.User.Claims.First(c => c.Type == "UserEmail");
                var userType = context.HttpContext.User.Claims.First(c => c.Type == "UserType");
                var useruserEmail = userEmail.Value.ToString();
                var userGuid = context.HttpContext.User.Claims.First(c => c.Type == "jti");
                var userGuids = userGuid.Value.ToString();
                context.HttpContext.Session.SetString("UserId", userGuids);

                bool flagClaim = false;
                if(userType.Value != "GlobalAdmin")
                {
                    foreach (string item in _claim)
                    {
                        if (RoleType(TokenData) == item)
                        {
                            flagClaim = true;
                            break;
                        }
                    }
                    if (!flagClaim)
                    {
                        context.Result = new RedirectResult("~/api/UnAuthorized/UnAuthorizeReturn");
                    }
                }
            }
            else
            {
                context.Result = new RedirectResult("~/api/UnAuthorized/TokenExpiredOrInValid");
            }
            
        }
    }
}
