using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

namespace GameDealAPI.Model.Steam
{
    public class SearchItem
    {
        [JsonPropertyName("total")] public int TotalItems { get; set; }
        [JsonPropertyName("items")] public List<SearchedGame>? GameList { get; set; }
    }

    public class SearchedGame
    {
        [JsonPropertyName("type")] public string ItemType { get; set; } = "";
        [JsonPropertyName("name")] public string ItemName { get; set; } = "";
        [JsonPropertyName("id")] public int ItemId { get; set; }
        [JsonPropertyName("price")] public ItemPrice? Price { get; set; }
        [JsonPropertyName("tiny_image")] public string? Image { get; set; }

        [JsonIgnore]
        public string PriceText
        {
            get { return Price == null ? "Free" : Price.FinalPriceFormated; }
        }
    }

    public class ItemPrice
    {
        [JsonPropertyName("currency")] public string CurrencySymbol { get; set; } = "";
        [JsonPropertyName("initial")] public int OriginalPriceCents { get; set; }
        [JsonPropertyName("final")] public int FinalPriceCents { get; set; }

        [JsonIgnore] public decimal OriginalPrice => OriginalPriceCents / 100m;
        [JsonIgnore] public decimal FinalPrice => FinalPriceCents / 100m;

        [JsonIgnore]
        public string FinalPriceFormated =>
            FinalPrice.ToString("C", CultureInfo.GetCultureInfo("en-US"));
    }

}
