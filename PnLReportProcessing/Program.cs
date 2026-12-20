using Microsoft.EntityFrameworkCore;
using PnL.Infrastructure.Database;
using PnL.Infrastructure.Repositories;
using PnL.Application.Interfaces;
using PnL.Application.Services;
using PnLReportProcessing.Hubs;
using PnL.Infrastructure.Messaging;
using PnLReportProcessing.Services;
using PnLReportProcessing.Middleware;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});
builder.Services.AddSignalR();
builder.Services.AddControllers();
builder.Services.AddDbContext<PnLDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("PnLConnection")));
//builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.Configure<RabbitMqSettings>(builder.Configuration.GetSection("RabbitMQ"));

builder.Services.AddScoped<IPnLRepository, PnLRepositroy>();
builder.Services.AddScoped<IPnLService, PnLService>();
builder.Services.AddHostedService<PnLMessageConsumer>();
builder.Services.AddSingleton<PnLMessagePublisher>();
builder.Services.AddScoped<IPnLNotificationService, PnLNotificationService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<PnLDbContext>();

    Console.WriteLine($"Database Connected: {dbContext.Database.CanConnect()}");
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseCors("AngularPolicy");
app.UseAuthorization();
app.MapControllers();
app.MapHub<PnLHub>("/pnlHub");
app.Run();
