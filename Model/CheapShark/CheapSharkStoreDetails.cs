using System.Text.Json.Serialization;

namespace GameDealAPI.Model.CheapShark
{
    public class CheapSharkGameLookup
    {
        [JsonPropertyName("info")] public CheapSharkGameInfo? Info { get; set; }
        [JsonPropertyName("cheapestPriceEver")] public CheapSharkCheapestEver? CheapestPriceEver { get; set; }
        [JsonPropertyName("deals")] public List<CheapSharkStoreDeal>? Deals { get; set; }
    }

    public class CheapSharkGameInfo
    {
        [JsonPropertyName("title")] public string? Title { get; set; }
        [JsonPropertyName("steamAppID")] public string? SteamAppId { get; set; } 
        [JsonPropertyName("thumb")] public string? ThumbnailUrl { get; set; }
    }

    public class CheapSharkCheapestEver
    {
        [JsonPropertyName("price")] public decimal Price { get; set; } 
        [JsonPropertyName("date")] public long Date { get; set; } 
    }

    public class CheapSharkStoreDeal
    {
        [JsonPropertyName("storeID")] public string? StoreId { get; set; }
        [JsonPropertyName("dealID")] public string? DealId { get; set; }
        [JsonPropertyName("price")] public decimal Price { get; set; }
        [JsonPropertyName("retailPrice")] public decimal RetailPrice { get; set; }
        [JsonPropertyName("savings")] public decimal Savings { get; set; }
    }
}
