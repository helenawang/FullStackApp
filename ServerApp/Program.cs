using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});
builder.Services.AddMemoryCache();

var app = builder.Build();

app.UseCors();

const string ProductsCacheKey = "products";
const string ProductsNestedCacheKey = "products-nested";
static MemoryCacheEntryOptions CreateCacheOptions()
{
    return new MemoryCacheEntryOptions
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
    };
}

app.MapGet("/api/products", (IMemoryCache cache) =>
{
    return cache.GetOrCreate(ProductsCacheKey, entry =>
    {
        entry.SetOptions(CreateCacheOptions());
        return new[]
        {
            new { Id = 1, Name = "Laptop", Price = 1200.50, Stock = 25 },
            new { Id = 2, Name = "Headphones", Price = 50.00, Stock = 100 }
        };
    });
});

app.MapGet("/api/products-nested", (IMemoryCache cache) =>
{
    return cache.GetOrCreate(ProductsNestedCacheKey, entry =>
    {
        entry.SetOptions(CreateCacheOptions());
        return new[]
        {
            new
            {
                Id = 1,
                Name = "Laptop",
                Price = 1200.50,
                Stock = 25,
                Category = new { Id = 101, Name = "Electronics" }
            },
            new
            {
                Id = 2,
                Name = "Headphones",
                Price = 50.00,
                Stock = 100,
                Category = new { Id = 102, Name = "Accessories" }
            }
        };
    });
});

app.Run();