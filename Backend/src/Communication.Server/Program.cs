using Communication.Server.Data;
using Communication.Server.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddServerServices(builder.Configuration);
var app = builder.Build();
app.UseExceptionHandler();
using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
app.MapServerEndpoints();
app.Run();

public partial class Program;
