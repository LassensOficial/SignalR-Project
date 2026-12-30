using Microsoft.AspNetCore.SignalR;

public class ChatHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var connectionId = Context.ConnectionId;
        var userId = Context.UserIdentifier;

        await Clients.User(userId.ToString()).SendAsync("NewMessage", $"[SYSTEM] : You are connected. user id : {userId}, connection id : {connectionId}");

        await base.OnConnectedAsync();
    }
}