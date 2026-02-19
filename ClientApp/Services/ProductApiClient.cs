using System.Net.Http.Json;
using System.Text.Json;
using ClientApp.Models;

namespace ClientApp.Services;

public sealed class ProductApiClient
{
    private const string ProductsEndpoint = "http://localhost:5152/api/products";
    private const string ProductsNestedEndpoint = "http://localhost:5152/api/products-nested";
    private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(10);

    private readonly HttpClient http;
    private Task<ApiResult<Product[]>>? productsTask;
    private Task<ApiResult<ProductWithCategory[]>>? productsNestedTask;

    public ProductApiClient(HttpClient http)
    {
        this.http = http;
    }

    public async Task<ApiResult<Product[]>> GetProductsAsync(bool forceRefresh = false)
    {
        return await GetCachedAsync(ProductsEndpoint, ref productsTask, forceRefresh);
    }

    public async Task<ApiResult<ProductWithCategory[]>> GetProductsNestedAsync(bool forceRefresh = false)
    {
        return await GetCachedAsync(ProductsNestedEndpoint, ref productsNestedTask, forceRefresh);
    }

    private async Task<ApiResult<T>> GetCachedAsync<T>(
        string endpoint,
        ref Task<ApiResult<T>>? cachedTask,
        bool forceRefresh)
    {
        if (forceRefresh || cachedTask is null)
        {
            cachedTask = FetchAsync<T>(endpoint);
        }

        var result = await cachedTask;
        if (!result.IsSuccess)
        {
            cachedTask = null;
        }

        return result;
    }

    private async Task<ApiResult<T>> FetchAsync<T>(string endpoint)
    {
        try
        {
            using var cts = new CancellationTokenSource(RequestTimeout);
            var data = await http.GetFromJsonAsync<T>(endpoint, cts.Token);

            if (data is null)
            {
                return ApiResult<T>.Fail("No product data was returned.");
            }

            return ApiResult<T>.Success(data);
        }
        catch (TaskCanceledException)
        {
            return ApiResult<T>.Fail("Request timed out while loading products.");
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Fail("Failed to load products from the server.");
        }
        catch (JsonException)
        {
            return ApiResult<T>.Fail("Received invalid product data from the server.");
        }
    }
}

public sealed record ApiResult<T>(T? Data, string? ErrorMessage)
{
    public bool IsSuccess => ErrorMessage is null;

    public static ApiResult<T> Success(T data) => new(data, null);

    public static ApiResult<T> Fail(string errorMessage) => new(default, errorMessage);
}
