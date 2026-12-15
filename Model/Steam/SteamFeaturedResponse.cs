using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace GameDealAPI.Model.Steam
{
    public class SteamFeaturedResponse
    {
        // Game lists: all share the same shape
        [JsonPropertyName("new_releases")] public FeaturedSection? NewReleases { get; set; }  // 30 items
        [JsonPropertyName("top_sellers")] public FeaturedSection? TopSellers { get; set; }   // 10 items
        [JsonPropertyName("specials")] public FeaturedSection? Specials { get; set; }     // 10 items
        [JsonPropertyName("coming_soon")] public FeaturedSection? ComingSoon { get; set; }   // 10 items

        public class FeaturedSection
        {
            [JsonPropertyName("id")] public string Id { get; set; } = "";     // "cat_newreleases"
            [JsonPropertyName("name")] public string Name { get; set; } = "";   // "New Releases"
            [JsonPropertyName("items")] public List<FeaturedItem> Items { get; set; } = new();
        }
    }
}
