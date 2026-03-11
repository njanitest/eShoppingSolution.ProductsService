using eShopping.ProductServices.BusinessLogicLayer;
using eShopping.ProductServices.DataAccessLayer;
using FluentValidation.AspNetCore;
using ProductsMicroservice.Api.APIEndpoints;
using ProductsMicroservice.Api.Middleware;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

//DI Injection Data access
builder.Services.AddDataAccessLayer(builder.Configuration);

//DI Injection Business Layer
builder.Services.AddBusinessLogicLayer();

builder.Services.AddControllers();


//Add Fluent Validations
builder.Services.AddFluentValidationAutoValidation();

//Add model binder to read values from JSON to enum
builder.Services.ConfigureHttpJsonOptions(options => {
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});


//Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Enable Cors
builder.Services.AddCors(options => {
    options.AddDefaultPolicy(builder => {
        builder.WithOrigins("http://localhost:4200")
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});



var app = builder.Build();
//1. Exception Handling Middleware
app.UseExceptionHandlingMiddleware();

app.UseRouting();
app.UseCors();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
// Auth
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapProductAPIEndpoints();

app.Run();
