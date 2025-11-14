using Microsoft.Extensions.Options;
using TaskManager.Data;
using TaskManager.Models;
using TaskManager.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ITaskManagerService, TaskManagerService>();
builder.Services.AddScoped<ApplicationDbContext>();
builder.WebHost.UseUrls("http://localhost:5000", "https://localhost:7000");
builder.Services.Configure<MyApplicationConfig>(builder.Configuration.GetSection("MyApplicationConfig"));
builder.Services.AddSingleton(resolver =>
    resolver.GetRequiredService<IOptions<MyApplicationConfig>>().Value);


var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthorization();
app.MapControllers();

//app.UseAuthorization();
app.Run();