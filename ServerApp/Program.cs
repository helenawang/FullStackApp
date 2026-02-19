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
const double LaptopPrice = 1200.50;
const double HeadphonesPrice = 50.00;

var baseProducts = new[]
{
    new Product(1, "Laptop", LaptopPrice, 25),
    new Product(2, "Headphones", HeadphonesPrice, 100)
};

var nestedProducts = new[]
{
    new ProductWithCategory(1, "Laptop", LaptopPrice, 25, new Category(101, "Electronics")),
    new ProductWithCategory(2, "Headphones", HeadphonesPrice, 100, new Category(102, "Accessories"))
};

static MemoryCacheEntryOptions CreateCacheOptions()
{
    return new MemoryCacheEntryOptions
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
    };
}

static T GetOrCreateCached<T>(IMemoryCache cache, string key, Func<T> factory)
{
    return cache.GetOrCreate(key, entry =>
    {
        entry.SetOptions(CreateCacheOptions());
        return factory();
    })!;
}

app.MapGet("/api/products", (IMemoryCache cache) =>
{
    return GetOrCreateCached(cache, ProductsCacheKey, () => baseProducts);
});

app.MapGet("/api/products-nested", (IMemoryCache cache) =>
{
    return GetOrCreateCached(cache, ProductsNestedCacheKey, () => nestedProducts);
});

app.Run();

internal sealed record Product(int Id, string Name, double Price, int Stock);
internal sealed record Category(int Id, string Name);
internal sealed record ProductWithCategory(int Id, string Name, double Price, int Stock, Category Category);