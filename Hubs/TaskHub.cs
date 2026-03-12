using Microsoft.AspNetCore.SignalR;

namespace EmployeeTaskManagement.Hubs
{
    public class TaskHub : Hub
    {
        public async Task SendTaskUpdate(string message)
        {
            await Clients.All.SendAsync("ReceiveTaskUpdate", message);
        }
    }
}