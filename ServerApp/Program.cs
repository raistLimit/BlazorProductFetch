using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5198")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
builder.Services.AddMemoryCache();

var app = builder.Build();

app.UseCors();

app.MapGet("/api/productlist", async (IMemoryCache cache) =>
{
    return await cache.GetOrCreateAsync("product_list", entry =>
    {
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60);

        return Task.FromResult(new[]
        {
            new ProductDto(1, "Laptop", 1200.50, 25, new CategoryDto(101, "Electronics")),
            new ProductDto(2, "Headphones", 50.00, 100, new CategoryDto(102, "Accessories"))
        });
    });
});

app.Run();