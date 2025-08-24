using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChefLogicEntity.Model;
using Microsoft.AspNetCore.SignalR;
 


//2Tutorial


namespace ChefLogic.HubConfig
{
    public class MyHub : Hub
    {
        //2Tutorial
        private readonly ChefLogicContext ctx;

        public MyHub(ChefLogicContext context)
        {
            ctx = context;
        }

        public async Task askServer(string someTextFromClient)
        {
            string tempString;

            if (someTextFromClient == "hey")
            {
                tempString = "message was 'hey'";
            }
            else
            {
                tempString = "message was something else";
            }

            await Clients.Client(this.Context.ConnectionId).SendAsync("askServerResponse", tempString);
        }


        


        ////2Tutorial
        public async Task GetNotification(Guid userid)
        {
            //string currSignalrID = Context.ConnectionId;
            //List<NotificationTable> data = ctx.NotificationTables.Where(e => e.IsRead == false && e.ToUserId == userid).OrderByDescending(e => e.CreatedDateTime).ToList();


            //if (data != null) //if credentials are correct
            //{
            //    await Clients.Caller.SendAsync("GetNotificationSuccess", data);
            //}

            //else //if credentials are incorrect
            //{
            //    await Clients.Caller.SendAsync("GetNotificationFail");
            //}
        }

        
    }
}