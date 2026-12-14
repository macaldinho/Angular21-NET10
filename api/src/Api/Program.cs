using Api;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var services = builder.Services;




app.ConfigureWebApplication();

app.Run();