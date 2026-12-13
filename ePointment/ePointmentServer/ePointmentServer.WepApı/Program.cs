using ePointmentServer.Application;
using ePointmentServer.Domain.Entities;
using ePointmentServer.Infrastructure;
using ePointmentServer.WepApý;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
//kanka CORS desteði burasý yani yaptýðým API ye kim eriþecek burda ondan bahsettim 
if (app.Environment.IsDevelopment())
{
    app.UseCors("AllowAll");
}
else
{
    app.UseCors("FrontendPolicy"); // Sadece izin verdiðin domainler
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

Helper.CreateUser(app).Wait();











app.Run();
