using System.Text.Json;

namespace Fit.Infrastructure.External.OpenFoodFacts;

public class OpenFoodFactsClient
{
    private readonly HttpClient _httpClient;

    public OpenFoodFactsClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress ??= new Uri("https://world.openfoodfacts.org");
    }

    public async Task<OpenFoodFactsResponse?> GetProductAsync(string barcode, CancellationToken ct = default)
    {
        var resp = await _httpClient.GetAsync($"/api/v0/product/{barcode}.json", ct);
        if (!resp.IsSuccessStatusCode)
            return null;

        var json = await resp.Content.ReadAsStringAsync(ct);
        return JsonSerializer.Deserialize<OpenFoodFactsResponse>(json);
    }
}
