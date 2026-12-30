using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/message")]
public class MessageController(IMessageCommand messageCommand) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> SendMessageApi([FromBody] SendMessageQuery query)
    {
        await messageCommand.SendMessageAsync(query.UserId, query.Message);

        return Ok();
    }
}

public record SendMessageQuery(int UserId, string Message);
public interface IMessageCommand
{
    Task SendMessageAsync(int userId, string message);
}