using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

namespace GameDealAPI.Model.Steam
{
    public class AppDetails
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("short_description")] public string? ShortDescription { get; set; }
        [JsonPropertyName("header_image")] public string? HeaderImage { get; set; }
        [JsonPropertyName("required_age")] public int? RequiredAge { get; set; }
        [JsonPropertyName("genres")] public List<Genre>? Genres { get; set; }
        [JsonPropertyName("categories")] public List<Category>? Categories { get; set; }
        [JsonPropertyName("movies")] public List<Movies> GameMovies { get; set; }
        [JsonPropertyName("release_date")] public ReleaseDate? ReleaseDate { get; set; }
        [JsonPropertyName("ratings")] public AgeRating? Ratings { get; set; }
        [JsonPropertyName("price_overview")] public Price Prices { get; set; }

        [JsonIgnore] public string? GetGenreText { get { return Genres == null || Genres.Count == 0 ? null : string.Join(", ", Genres.Select(g => g.Description)); } }
        [JsonIgnore] public string? GetCategoriesText { get { return Categories == null || Categories.Count == 0 ? null : string.Join(", ", Categories.Select(c => c.Description)); } }

        [JsonIgnore] public Movies? Trailer => GameMovies?.FirstOrDefault(m => m.Highlight) ?? GameMovies?.FirstOrDefault();

        [JsonIgnore] public bool HasTrailer => !string.IsNullOrEmpty(Trailer?.HlsH264);
        [JsonIgnore] public string? GetESRB { get {
                if (GetRatingValue is null) return null;
                if(string.IsNullOrEmpty(GetRatingValue)) return null;
                return GetRatingValue.ToUpper();
            } }

        [JsonIgnore] private string? GetRatingValue { get {
                var ratings = Ratings?.EntertainmentSoftwareRatingBoard?.Rating;
                if(ratings is null) return null;
                if(string.IsNullOrEmpty(ratings)) return null;
                return ratings; 
            } }

        [JsonIgnore] public decimal FinalPrice { get { return Prices?.FinalPriceNF != null ? Prices.FinalPriceNF / 100 : 0; } }
        [JsonIgnore] public decimal OriginalPrice { get { return Prices?.OriginalPriceNF != null ? Prices.OriginalPriceNF / 100 : 0; } }
        [JsonIgnore] public string FinalPriceText 
        { get 
            {
            if (FinalPrice == 0) return "Free";
            return $"{FinalPrice:C}"; 
            } 
        }

        [JsonIgnore] public string OriginalPriceText 
        { get 
            {
                if (OriginalPrice == 0) return "Free";
                return $"{OriginalPrice:C}"; 
            } 
        }

    }

    public class Price
    {
        [JsonPropertyName("initial")] public decimal OriginalPriceNF { get; set; } 
        [JsonPropertyName("final")] public decimal FinalPriceNF { get; set; } 

    }

    public class Genre
    {
        [JsonPropertyName("id")] public string Id { get; set; } = "";
        [JsonPropertyName("description")] public string Description { get; set; } = "";
    }

    public class Category
    {
        [JsonPropertyName("description")] public string? Description { get; set; }
    }

    public class Movies()
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("thumbnail")] public string? Thumbnail { get; set; }
        [JsonPropertyName("hls_h264")] public string? HlsH264 { get; set; }
        [JsonPropertyName("highlight")] public bool Highlight { get; set; }


    }

    public class AgeRating
    {
        [JsonPropertyName("esrb")] public ESRB? EntertainmentSoftwareRatingBoard { get; set; }
    }

    public class ESRB
    {
        [JsonPropertyName("rating")] public string? Rating { get; set; }
        [JsonPropertyName("descriptors")] public string? Descriptors { get; set; }
    }

    public class ReleaseDate
    {
        [JsonPropertyName("date")] public string? Date { get; set; } = "";
    }
}
