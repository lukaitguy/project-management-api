using Microsoft.EntityFrameworkCore;
using ProjektniMenadzmentAPI.Data.Context;
using ProjektniMenadzmentAPI.Repositories;
using ProjektniMenadzmentAPI.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<ProjektniMenadzmentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ProjektniMenadzmentApp"))
);

builder.Services.AddScoped<IZanroviRepository, ZanroviRepository>();
builder.Services.AddScoped<IResursiRepository, ResursiRepository>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
