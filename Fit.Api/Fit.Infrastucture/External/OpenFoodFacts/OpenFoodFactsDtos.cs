using System.Text.Json;
using System.Text.Json.Serialization;

namespace Fit.Infrastructure.External.OpenFoodFacts;

public class OpenFoodFactsResponse
{
    public int status { get; set; }
    public string? status_verbose { get; set; }
    public OpenFoodFactsProduct? product { get; set; }
}

public class OpenFoodFactsProduct
{
    public string? product_name { get; set; }
    public string? brands { get; set; }
    public string? quantity { get; set; }
    public OpenFoodFactsNutriments? nutriments { get; set; }
}

public class OpenFoodFactsNutriments
{
    [JsonPropertyName("energy-kcal_100g")]
    public double? EnergyKcal100g { get; set; }

    [JsonPropertyName("proteins_100g")]
    public double? Proteins100g { get; set; }

    [JsonPropertyName("fat_100g")]
    public double? Fat100g { get; set; }

    [JsonPropertyName("carbohydrates_100g")]
    public double? Carbohydrates100g { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement> Additional { get; set; } = new();
}
