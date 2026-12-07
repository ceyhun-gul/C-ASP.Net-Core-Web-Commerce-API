using CommerceAPI.Api.Data;
using CommerceAPI.Api.Data.UnitOfWork;
using Serilog;
using Elastic.Serilog.Sinks;
using CommerceAPI.Api.Interfaces;
using CommerceAPI.Api.Middlewares;
using CommerceAPI.Api.Repositories;
using CommerceAPI.Api.Repositories.interfaces;
using CommerceAPI.Api.Services;
using CommerceAPI.Api.Validators;
using Elastic.Ingest.Elasticsearch;
using FluentValidation;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File(
        "Logs/log-.txt",
        rollingInterval: RollingInterval.Day
    ).WriteTo.Elasticsearch(
        new[] { new Uri("http://localhost:9200") },
        options => { options.BootstrapMethod = BootstrapMethod.Failure; }
    )
    .CreateLogger();
builder.Host.UseSerilog();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);


var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();


    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "CommerceAPI v1"
        );
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();