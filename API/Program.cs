using API.Data;
using API.Data.Interfaces;
using API.Data.Services;
using API.Models.Legacy;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();


// 1. 注册旧库 (建议设为 NoTracking 以提升读取性能，且防止误改)
builder.Services.AddDbContext<LegacyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OldDbConnection"))
           .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

// 2. 注册新库
builder.Services.AddDbContext<NewAppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("NewDbConnection")));


builder.Services.AddScoped<IMaterialRepository,MaterialRepository>();
var app = builder.Build();
// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
