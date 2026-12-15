using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

namespace GameDealAPI.Model.Steam
{
    public class FeaturedItem
    {
        [JsonPropertyName("id")] public int Id { get; set; } // Steam App ID
        [JsonPropertyName("name")] public string Name { get; set; } = "";

        [JsonPropertyName("final_price")] public decimal? FinalPriceCents { get; set; }
        [JsonIgnore] public decimal FinalPrice { get { return (FinalPriceCents ?? 0) / 100; }  }

        [JsonPropertyName("original_price")] public decimal? OriginalPriceCents { get; set; }
        [JsonIgnore] public decimal OriginalPrice { get { return (OriginalPriceCents ?? 0) / 100; } }

        [JsonPropertyName("discount_percent")] public decimal? DiscountPercent { get { return field > 0 ? field : 0; } set; }

        [JsonPropertyName("header_image")] public string HeaderImage { get; set; } = "";
        [JsonPropertyName("type")] public int Type { get; set; }

        [JsonIgnore] public string FinalPriceText { get { return FinalPrice == 0 ? "Free" : FinalPrice.ToString("C", new CultureInfo("en-US")); } }
        [JsonIgnore] public string OriginalPriceText { get { return OriginalPrice == 0 ? "Free" : OriginalPrice.ToString("C", new CultureInfo("en-US")); } }
        [JsonIgnore] public string DiscountText { get { return DiscountPercent == 0 ? "N/A" : $"-{DiscountPercent}% off"; } }

    }
}
