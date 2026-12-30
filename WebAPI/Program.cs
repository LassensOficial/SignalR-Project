using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSignalR();
builder.Services.AddControllers();

builder.Services.AddSingleton<IUserIdProvider, UserIdProvider>();
builder.Services.AddScoped<IMessageCommand, SendMessage>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();
app.MapHub<ChatHub>("/chat");

app.Run();