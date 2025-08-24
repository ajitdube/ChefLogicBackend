using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using ChefLogic.Data.Enum;
//using ProcessifyLib.Data.Models.CustomLog;
using static ChefLogicModelData.Enum.ExtensionMethod;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System;
using ChefLogicModelData.Enum;

namespace ChefLogic
{
    public class GlobalException : BaseController
    {


        private readonly RequestDelegate _next;
       // private readonly ICustomLogs customLogs;
        private readonly IHttpLogResponseModel httpLogResponseModel;
        private HttpLogResponseModel response;

        private List<int> _successHttpStatusCodes = new List<int>
        {
            200,
            201,
            202
        };

        public GlobalException(RequestDelegate next, IHttpLogResponseModel httpLogResponseModel)
        {
            _next = next;
           // this.customLogs = customLogs;
            this.httpLogResponseModel = httpLogResponseModel;
        }

        public async Task Invoke(HttpContext context)
        {
            //First, get the incoming request
            var request = await FormatRequest(context.Request);

            //Copy a pointer to the original response body stream
            var originalBodyStream = context.Response.Body;

            //Create a new memory stream...
            using (var responseBody = new MemoryStream())
            {
                //...and use that for the temporary response body
                context.Response.Body = responseBody;

                //Continue down the Middleware pipeline, eventually returning to this class
                try
                {
                    await _next(context);
                }
                catch (Exception ex)
                {
                    try
                    {
                        var controllerActionDescriptor = context
                        .GetEndpoint()
                        .Metadata
                        .GetMetadata<ControllerActionDescriptor>();
                        httpLogResponseModel.ControllerName = controllerActionDescriptor.ControllerName;
                        httpLogResponseModel.ActionNameName = controllerActionDescriptor.ActionName;
                    }
                    finally { }

                    IBaseModel baseModel = new BaseModel();
                    Guid? loggedId = null;
                    if (context.Request.Headers.TryGetValue("Authorization", out StringValues returnTokenValue))
                    {
                        string TokenValue = returnTokenValue[0].Split(' ')[1];
                        loggedId = !string.IsNullOrEmpty(TokenValue)
                            ? Guid.Parse((ValidateToken(TokenValue)?.FindFirst("PartnerId")?.Value))
                            : throw new CoreException("you are not authorized to access");

                    }
                    request.LoggedId = loggedId;
                    httpLogResponseModel.ResponseBody = ex.ToString();
                    LogHttp(request, httpLogResponseModel);
                    context.Response.ContentType = "application/json; charset=utf-8";

                    baseModel.IsSuccess = false;
                    baseModel.Data = DBNull.Value;
                    baseModel.Message = enumStatusCodes.OopsSomethingUnexceptedHappensRequestYouToWait._GetDisplayPromptValue();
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