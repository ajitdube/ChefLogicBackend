using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using ChefLogic.Data.DataManager;
using ChefLogic.Data.Enum;
 
//using ChefLogicEntity.Models.CustomLog;
using ChefLogicModelData.Enum;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using static ChefLogicModelData.Enum.ExtensionMethod;
using static ChefLogicModelData.Enum.ExtensionMethod;

namespace ChefLogic
{
    public interface IHttpLogResponseModel
    {
        int StatusCode { get; set; }
        string ResponseBody { get; set; }
        string ControllerName { get; set; }
        string ActionNameName { get; set; }
    }

    public interface IHttpLogRequestModel
    {
        int StatusCode { get; set; }
        string ResponseBody { get; set; }
        Guid? LoggedId { get; set; }

    }
    public class HttpLogResponseModel : IHttpLogResponseModel
    {
        public int StatusCode { get; set; }
        public string ResponseBody { get; set; }
        public string ControllerName { get; set; }
        public string ActionNameName { get; set; }
    }

    public class HttpLogRequestModel : IHttpLogRequestModel
    {
        public int StatusCode { get; set; }
        public string ResponseBody { get; set; }
        public Guid? LoggedId { get; set; }

    }

    public class MiddleWare : BaseController
    {


        private readonly RequestDelegate _next;
     //   private readonly ICustomLogs customLogs;
        private readonly IHttpLogResponseModel httpLogResponseModel;
        private readonly IConfiguration configuration;
        private HttpLogResponseModel response;

        private List<int> _successHttpStatusCodes = new List<int>
        {
            200,
            201,
            202
        };

        public MiddleWare(RequestDelegate next, IHttpLogResponseModel httpLogResponseModel,IConfiguration configuration):base(configuration)
        {
            _next = next;
           // this.customLogs = customLogs;
            this.httpLogResponseModel = httpLogResponseModel;
            this.configuration = configuration;
        }

        public async Task Invoke(HttpContext context)
        {
            var requestData = context.Request;
            //var responseData = context.Response;
            var method = requestData.Method;
            var path = requestData.Path;
            var queryString = requestData.QueryString;



            Guid? loggedId = null;
            if (path.HasValue && path.Value.Contains("Login/authorization"))
            {
                loggedId = Guid.Empty;
            }
            try
            {
                if(!loggedId.HasValue && context.Request.Headers.TryGetValue("Authorization", out StringValues returnTokenValue))
                {
                    string tokenValue = returnTokenValue[0].Split(' ')[1];

                    var userIdClaim = ValidateToken(tokenValue)?.FindFirst("_userid")?.Value;

                    loggedId = !string.IsNullOrEmpty(userIdClaim)
       ? Guid.Parse(userIdClaim)
       : throw new CoreException("You are not authorized to access");
                }
            }
            catch(Exception ex) {

                IBaseModel baseModel = new BaseModel();
                context.Response.ContentType = "application/json; charset=utf-8";
                baseModel.IsSuccess = false;
                baseModel.Data = DBNull.Value;
                // auditLog.Exception = ex.ToString();
                // await auditLogManager.UpdateAsyn(auditLog, auditLog.Id);
                baseModel.Message = ex.ToString();
                baseModel.StatusCode = enumStatusCodes.OopsSomethingUnexceptedHappensRequestYouToWait._GetDisplayShortValue();
                var jsonSerializerSettings = new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver()
                };
                await context.Response.WriteAsync(JsonConvert.SerializeObject(baseModel, jsonSerializerSettings));
                return;
            }

       


            // Get user's IP address
            var ipAddress = context?.Connection?.RemoteIpAddress?.ToString();


            // Get user's request details


            //First, get the incoming request
            var request = await FormatRequest(requestData);
            //Copy a pointer to the original response body stream
            var originalBodyStream = context.Response.Body;

            //Create a new memory stream...
            using (var responseBody = new MemoryStream())
            {
                //...and use that for the temporary response body
                context.Response.Body = responseBody;
              //  AuditLog auditLog = null;

                //Continue down the Middleware pipeline, eventually returning to this class
                try
                {
                    await _next(context);
                    var response = await FormatResponse(context.Response);
                    //auditLog = await auditLogManager.Add(new AuditLog
                    //{
                    //    Stage = string.Concat($"Request Details - Method: {method}, Path: {path}, QueryString: {queryString}"),
                    //    CreatedDateTime = DateTime.UtcNow,
                    //    UserId = Convert.ToString(loggedId),
                    //    UserIpAddress = ipAddress,
                    //    JsonSent = request.ResponseBody,
                    //    JsonReceived = response.ResponseBody
                    //});
                }
                catch (Exception ex)
                {

                    IBaseModel baseModel = new BaseModel();
                    request.LoggedId = loggedId;
                    httpLogResponseModel.ResponseBody = ex.ToString();
                    LogHttp(request, httpLogResponseModel);
                    context.Response.ContentType = "application/json; charset=utf-8";
                    baseModel.IsSuccess = false;
                    baseModel.Data = DBNull.Value;
                   // auditLog.Exception = ex.ToString();
                   // await auditLogManager.UpdateAsyn(auditLog, auditLog.Id);
                    baseModel.Message = ex.ToString();
                    baseModel.StatusCode = enumStatusCodes.OopsSomethingUnexceptedHappensRequestYouToWait._GetDisplayShortValue();
                    var jsonSerializerSettings = new JsonSerializerSettings
                    {
                        ContractResolver = new CamelCasePropertyNamesContractResolver()
                    };
                    await context.Response.WriteAsync(JsonConvert.SerializeObject(baseModel, jsonSerializerSettings));
                    return;
                }
                finally
                {
                    //Format the response from the server
                    response = await FormatResponse(context.Response);
                    ///LogHttp(request, response);

                    //Copy the contents of the new memory stream(which contains the response) to the original stream, which is then returned to the client.
                    await responseBody.CopyToAsync(originalBodyStream);
                }
            }
        }

        private void LogHttp(HttpLogRequestModel request, IHttpLogResponseModel response)
        {
           // customLogs.Error(JsonConvert.SerializeObject(response));

        }

        private async Task<HttpLogRequestModel> FormatRequest(HttpRequest request)
        {
            request.EnableBuffering();

            var body = request.Body;

            StringValues version;
            request.Headers.TryGetValue("Version", out version);

            //We now need to read the request stream.  First, we create a new byte[] with the same length as the request stream...
            var buffer = new byte[Convert.ToInt32(request.ContentLength)];

            //...Then we copy the entire request stream into the new buffer.
            await request.Body.ReadAsync(buffer, 0, buffer.Length);

            //We convert the byte[] into a string using UTF8 encoding...
            var bodyAsText = Encoding.UTF8.GetString(buffer);

            request.Body = body;

            //..and finally, assign the read body back to the request body, which is allowed because of EnableRewind()
            request.Body.Position = 0;

            return new HttpLogRequestModel
            {

                ResponseBody = bodyAsText
            };
        }

        private async Task<HttpLogResponseModel> FormatResponse(HttpResponse response)
        {
            //We need to read the response stream from the beginning...
            response.Body.Seek(0, SeekOrigin.Begin);

            //...and copy it into a string
            string body = await new StreamReader(response.Body).ReadToEndAsync();

            //We need to reset the reader for the response so that the client can read it.
            response.Body.Seek(0, SeekOrigin.Begin);

            //Return the string for the response, including the status code (e.g. 200, 404, 401, etc.)
            return new HttpLogResponseModel
            {
                StatusCode = response.StatusCode,
                ResponseBody = body
            };
        }
    }
}

