using static TodoApp.API.Configurations.CORS;
using TodoApp.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using MediatR;
using System.Reflection;
using FluentValidation.AspNetCore;
using TodoApp.Application.Shared.Response;

var builder = WebApplication.CreateBuilder(args);


// Security
AddCorsPolicy(builder);

// Services
builder.Services.AddControllers();
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TodoDatabase")));
// MediatR expects assembly with handlers
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(TodoApp.Application.Shared.Response.Response).Assembly);
});
// AutoMapper for response mapping
builder.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(TodoApp.Application.Shared.Response.Response).Assembly));
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddSwaggerGen(c => 
    c.CustomSchemaIds(type => type.FullName)
);

// Microservices
//RegisterServices(builder);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
ConfigureCors(app);
app.MapControllers();

ApplyPendingMigrations(app);

app.Run();
