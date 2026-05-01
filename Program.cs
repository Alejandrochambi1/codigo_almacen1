using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Almacen_MIS.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<Almacen_MISContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Almacen_MISContext") ?? throw new InvalidOperationException("Connection string 'Almacen_MISContext' not found.")));

// Add services to the container.

builder.Services.AddControllers();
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
