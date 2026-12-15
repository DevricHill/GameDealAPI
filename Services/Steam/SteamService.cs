using GameDealAPI.DTO.Steam;
using GameDealAPI.Model.Steam;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using System.Diagnostics;
using System.Globalization;

namespace GameDealAPI.Services.Steam
{
    public class SteamService : ISteamService
    {
        HttpClient client;
        IMemoryCache cache;        

        public SteamService(HttpClient _client, IMemoryCache _cache)
        {
            client = _client;
            cache = _cache;
        }

        public async Task<List<GameCardsDto>?> GetFeaturedGamesAsync(CancellationToken ct = default)
        {
            const string cacheKey = "steam:featured";

            return await cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);

                try
                {

                    var response = await client.GetAsync("featuredcategories?cc=us&l=english");

                    if (!response.IsSuccessStatusCode) 
                    {
                        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                        return null; 
                    }


                    var featured = await response.Content.ReadFromJsonAsync<SteamFeaturedResponse>();

                    List<FeaturedItem>? NewRelease = featured?.NewReleases?.Items ?? new List<FeaturedItem>();
                    List<FeaturedItem>? TopSeller = featured?.TopSellers?.Items ?? new List<FeaturedItem>();
                    List<FeaturedItem>? Specials = featured?.Specials?.Items ?? new List<FeaturedItem>();


                    List<FeaturedItem> TotalList = (from game in NewRelease.Concat(TopSeller).Concat(Specials)
                                                    where game != null && !string.IsNullOrEmpty(game.HeaderImage) && game.Type == 0
                                                    select game)
                                                    .OrderBy(game => game.FinalPrice).DistinctBy(game => game.Id).ToList();

                    return TotalList.Select(game => new GameCardsDto(
                        AppId: game.Id,
                        Name: game.Name,
                        HeaderImageUrl: game.HeaderImage,
                        OriginalPrice: game.OriginalPrice,
                        FinalPrice: game.FinalPrice,
                        DiscountPercentage: game.DiscountText,
                        SourceAttribution: "Steam"
                        )).ToList();
                }
                catch(Exception ex)
                {
                    Debug.WriteLine($"Steam Featured Error: " + ex);
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                    return null;
                }

            });
        }

        public async Task<GameDetailsDto?> GetGameDetailsAsync(string appId, CancellationToken ct = default)
        {
            var cacheKey = $"steam:details:{appId}";

            return await cache.GetOrCreateAsync(cacheKey, async entry =>
            {

                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);

                try
                {
                    if (string.IsNullOrEmpty(appId)) 
                    {
                        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                        return null; 
                    }

                    var response = await client.GetAsync($"appdetails?appids={appId}&cc=us&l=english");

                    if (!response.IsSuccessStatusCode)
                    {
                        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                        return null;
                    }

                    var gameDetails = await response.Content.ReadFromJsonAsync<Dictionary<string, SteamAppResponse>>();

                    if (gameDetails == null || !gameDetails.TryGetValue(appId, out var app) || !app.Success)
                    {
                        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                        return null;
                    }

                    return new GameDetailsDto(
                        AppId: int.TryParse(appId, out int id) == true ? id : 0,
                        Name: app.Data?.Name ?? "",
                        HeaderImageUrl: app.Data?.HeaderImage ?? "",
                        ShortDescription: app.Data?.ShortDescription ?? "",
                        Genres: app.Data?.GetGenreText ?? "",
                        Categories: app.Data?.GetCategoriesText ?? "",
                        TrailerUrl: app.Data?.Trailer?.HlsH264 ?? "",
                        ReleaseDate: app.Data?.ReleaseDate?.Date ?? "",
                        AgeRestriction: app.Data?.GetESRB ?? "",
                        HasTrailer: app.Data?.HasTrailer ?? false,
                        TrailerName: app.Data?.Trailer?.Name ?? "",
                        CurrentPrice: app.Data?.FinalPrice ?? 0m
                        );
                }
                catch(Exception ex)
                {
                    Debug.WriteLine($"Steam Game Detail Error ({appId}): {ex.Message}");
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                    return null;
                }

            });
        }

        public async Task<List<GameCardsDto>?> GetSearchedGamesAsync(string query, CancellationToken ct = default)
        {
            var cacheKey = $"steam:search:{query}";

            return await cache.GetOrCreateAsync(cacheKey, async entry =>
            {

                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);

                try
                {

                    var response = await client.GetAsync($"storesearch/?term={Uri.EscapeDataString(query)}&cc=us&l=english");

                    if (!response.IsSuccessStatusCode)
                    {
                        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                        return null;
                    }

                    var result = await response.Content.ReadFromJsonAsync<SearchItem>();
                    var games = result?.GameList ?? new List<SearchedGame>();

                    return games.Select(game => new GameCardsDto(
                        AppId: game.ItemId,
                        Name: game.ItemName ?? "Unknown",
                        HeaderImageUrl: game.Image ?? "",
                        OriginalPrice: game.Price?.OriginalPrice ?? 0m,
                        FinalPrice: game.Price?.FinalPrice ?? 0m,

                        DiscountPercentage: game.Price is { OriginalPrice: > 0 } price && price.OriginalPrice > price.FinalPrice
                            ? $"-{Math.Round((1m - (game.Price.FinalPrice / game.Price.OriginalPrice)) * 100m)}% off" : "N/A"
                        )).ToList();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Steam Game Detail Error ({query}): {ex.Message}");
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                    return null;
                }

            });
        }
    }
}
