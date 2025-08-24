using ChefLogic.Data;
using ChefLogicEntity.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
 
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
 
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.TeamFoundation.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;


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

            return ValidateTokenReturne(token).FindFirst("Role")?.Value;

        }

        //public string UserType(string token)
        //{

        //    return ValidateTokenReturne(token).FindFirst("USERTYPE")?.Value;

        //}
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

            if (!string.IsNullOrEmpty(RoleType(TokenData)))
            {
                
                var userEmail = context.HttpContext.User.Claims.First(c => c.Type == "UserEmail");
                //var userType = context.HttpContext.User.Claims.First(c => c.Type == "UserType");
                var useruserEmail = userEmail.Value.ToString();
                var userGuid = context.HttpContext.User.Claims.First(c => c.Type == "jti");
                var userGuids = userGuid.Value.ToString();
                 
             //   var restaurantId = context.HttpContext.User.Claims.First(c => c.Type == "restaurantid")?.Value; 
                var branchId = context.HttpContext.User.Claims.First(c => c.Type == "_branchid")?.Value;
               
                if (!string.IsNullOrEmpty(userGuids))
                    context.HttpContext.Session.SetString("UserId", userGuids);

                //if (!string.IsNullOrEmpty(restaurantId))
                //    context.HttpContext.Session.SetString("RestaurantId", restaurantId);

                if (!string.IsNullOrEmpty(branchId))
                    context.HttpContext.Session.SetString("BranchId", branchId);
                bool flagClaim = false;
               
            }
            else
            {
                context.Result = new RedirectResult("~/api/UnAuthorized/TokenExpiredOrInValid");
            }
            
        }
    }
}
