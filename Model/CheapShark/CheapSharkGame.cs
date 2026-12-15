using System.Text.Json.Serialization;

namespace GameDealAPI.Model.CheapShark
{
  
    public class CheapSharkGame
    {
        [JsonPropertyName("gameID")] public string? GameId { get; set; }
        [JsonPropertyName("steamAppID")] public int? SteamId { get; set; }
        [JsonPropertyName("cheapest")] public string? Cheapest {  get; set; }
        [JsonPropertyName("cheapestDealID")] public string? CheapestId {  get; set; }
        [JsonPropertyName("external")] public string? ExternalName { get; set; }
        [JsonPropertyName("internalName")] public string? InternalName { get; set; }
        [JsonPropertyName("thumb")] public string? ThumbNailUrl { get; set; }
    }
}
