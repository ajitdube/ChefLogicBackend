using Microsoft.AspNetCore.Mvc;
using ChefLogic.Data.DataManager.Notification;
using ChefLogic.Data.Model;
using ChefLogic.Data.Enum;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace ChefLogic.Controllers.Request.General
{
    [Route("api/[controller]")]
    [ApiController]
    //[JWTAuthorizationFilter]
    public class NotificationController : BaseController
    {
        private readonly INotificationManager notificationManager;
        private readonly IConfiguration configuration;
        private readonly IBaseModel baseModel;

        public NotificationController(IBaseModel baseModel, IConfiguration configuration, INotificationManager notificationManager) : base(configuration)
        {
            this.notificationManager = notificationManager;
            this.baseModel = baseModel;
            this.configuration = configuration;
        }

        [HttpGet]
        public IActionResult Get()
        {
            //var  data = _hub.Clients.All.SendAsync("TransferChartData", _dataRepository.GetAll());
            return Ok(new { Message = "Request Completed" });

        }

        [HttpPut]
        public async Task<IActionResult> UpdateById(NotificationTable entity)
        {
            NotificationTable dbEntity = await notificationManager.GetById(entity.Id);
            NotificationTable result = await notificationManager.Update(dbEntity, entity, _userid);
            baseModel.Data = result;
            return Ok(baseModel);
        }
    }
}
