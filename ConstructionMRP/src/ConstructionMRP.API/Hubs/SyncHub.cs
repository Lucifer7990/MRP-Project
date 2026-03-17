using Microsoft.AspNetCore.SignalR;

namespace ConstructionMRP.API.Hubs;

public class SyncHub : Hub
{
    public async Task NotifySync(string userId, string message)
    {
        await Clients.User(userId).SendAsync("SyncUpdate", message);
    }

    public async Task NotifyBill(string projectId, string message)
    {
        await Clients.Group($"project_{projectId}").SendAsync("BillNotification", message);
    }

    public override async Task OnConnectedAsync()
    {
        var projectId = Context.GetHttpContext()?.Request.Query["projectId"].ToString();
        if (!string.IsNullOrEmpty(projectId))
            await Groups.AddToGroupAsync(Context.ConnectionId, $"project_{projectId}");
        await base.OnConnectedAsync();
    }
}
