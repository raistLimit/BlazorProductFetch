using System.Net.Http.Json;
public class ProductService
{
    private readonly HttpClient _http;

    public ProductService(HttpClient http)
    {
        _http = http;
    }

    public async Task<Product[]?> GetProductsAsync(CancellationToken token)
    {
        return await _http.GetFromJsonAsync<Product[]>("/api/productlist", token);
    }
}