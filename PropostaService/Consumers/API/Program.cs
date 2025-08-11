using Application;
using Application.Proposta.Ports;
using Domain.Ports;
using Microsoft.EntityFrameworkCore;
using Data.Proposta;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

#region IoC

builder.Services.AddScoped<IPropostaManager, PropostaManager>();
builder.Services.AddScoped<IPropostaRepository, PropostaRepository>();

#endregion IoC

var connectionString = builder.Configuration.GetConnectionString("Main");
builder.Services.AddDbContext<Data.DbContext>(
        options => options.UseSqlServer(connectionString));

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
