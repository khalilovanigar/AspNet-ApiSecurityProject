using ApiSecurityProject.Services.Abstracts;
using ApiSecurityProject.Services.Concretes;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

app.MapGet("/", () => "API is running...");
app.MapControllers();

app.Run();


// /api/product/1