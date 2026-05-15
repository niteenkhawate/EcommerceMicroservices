using MVCApp.Models;

namespace MVCApp.Services;

public class CatalogServiceClient
{
    private readonly HttpClient _httpClient;

    public CatalogServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ProductModel>> GetProductsAsync()
    {
        var products = await _httpClient.GetFromJsonAsync<List<ProductModel>>(
            "/api/products");

        return products ?? [];
    }
}