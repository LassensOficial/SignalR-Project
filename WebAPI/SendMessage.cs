using Microsoft.AspNetCore.SignalR;

public class SendMessage(IHubContext<ChatHub> hubContext) : IMessageCommand
{
    public async Task SendMessageAsync(int userId, string message)
    {
        await hubContext.Clients.User(userId.ToString()).SendAsync("NewMessage", message);
    }
}