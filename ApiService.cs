using System.Net.Http;
using System.Threading.Tasks;

public class ApiService
{
    private readonly HttpClient _httpClient = new HttpClient();

    public async Task<string> GetAllProductsAsync()
    {
        string url = "https://fakestoreapi.com/products";
        return await _httpClient.GetStringAsync(url);
    }

    public async Task<string> GetProductByIdAsync(int id)
    {
        string url = $"https://fakestoreapi.com/products/{id}";
        return await _httpClient.GetStringAsync(url);
    }
}