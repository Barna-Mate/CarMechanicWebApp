using MechanicAPI.Data;
using MechanicAPI.Repositories;
using MechanicAPI.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(options => options
    .MinimumLevel.Information()
    .WriteTo.Console());

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<MechanicDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("SQLite")));

builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IWorkRepository, WorkRepository>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IWorkService, WorkService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorApp", policy =>
    {
        policy.WithOrigins("http://localhost:5252", "https://localhost:7172")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MechanicDbContext>();
    db.Database.EnsureCreated();
    DbInitializer.Seed(db);
}

app.UseExceptionHandler("/error");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("BlazorApp");
}

app.MapControllers();

app.Run();