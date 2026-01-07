using Microsoft.AspNetCore.SignalR;

namespace MedicalQueueSystem.Web.Hubs;

public sealed class QueueHub : Hub
{
    public Task JoinQueue(string queueId)
        => Groups.AddToGroupAsync(Context.ConnectionId, $"queue:{queueId}");

    public Task LeaveQueue(string queueId)
        => Groups.RemoveFromGroupAsync(Context.ConnectionId, $"queue:{queueId}");
}
