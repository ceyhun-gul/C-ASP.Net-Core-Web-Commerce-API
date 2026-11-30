using CommerceAPI.Api.Interfaces;
using CommerceAPI.Api.Middlewares;
using CommerceAPI.Api.Services;
using CommerceAPI.Api.Validators;
using FluentValidation;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IProductService, ProductService>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();
var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();