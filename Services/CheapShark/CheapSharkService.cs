using GameDealAPI.DTO.CheapShark;
using GameDealAPI.Model.CheapShark;
using System.Diagnostics;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Mvc.Formatters;

namespace GameDealAPI.Services.CheapShark
{
    public class CheapSharkService : ICheapSharkService
    {
        

        HttpClient client;
        IMemoryCache cache;

        public CheapSharkService(HttpClient _client, IMemoryCache _cache)
        {
            client = _client;
            cache = _cache;
        }

        public async Task<byte[]?> GetStoreLogoAsync(int storeId, CancellationToken ct = default)
        {
            return await cache.GetOrCreateAsync($"logo:{storeId}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1);

                try
                {
                    var stores = await client.GetFromJsonAsync<List<CheapSharkStore>>("1.0/stores");
                    var logoPath = stores?.FirstOrDefault(s => s.StoreId == storeId)?.Images?.Logo;
                    if (logoPath is null) 
                    {
                        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                        return null; 
                    }

                    var logoUrl = logoPath.StartsWith("http") ? logoPath : "https://www.cheapshark.com" + logoPath;
                    return await client.GetByteArrayAsync(logoUrl);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"CheapShark Store Logo Error ({storeId}): " + ex);
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                    return null;
                }
            }
                
            );
        }

        public async Task<List<GameDealsStoresDto>?> GetGameDealStoresAsync(CancellationToken ct = default)
        {

            const string cacheKey = "cheapshark:stores";


            return await cache.GetOrCreateAsync(cacheKey, async entry =>
            {

                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);

                try
                {
                    Debug.WriteLine("Retrieving Stores...");

                    var response = await client.GetAsync($"1.0/stores");

                    if (!response.IsSuccessStatusCode)
                    {
                        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                        return null;
                    }

                    var stores = await response.Content.ReadFromJsonAsync<List<CheapSharkStore>>();

                    return stores?.Select(store => new GameDealsStoresDto
                    (
                        StoreId: store.StoreId,
                        StoreName: store.StoreName ?? "None",
                        IsActive: store.IsActive,
                        Images: store?.Images ?? new StoreImages()
                    )).ToList();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("CheapShark Store Error: " + ex);
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                    return null;
                }
            });
        }

        public async Task<GameDealsDetailsDto?> GetGameDetailsAsync(string gameId, CancellationToken ct = default)
        {
            var cacheKey = $"cheapshark:game:{gameId}";

            return await cache.GetOrCreateAsync(cacheKey, async entry =>
            {

                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);

                try
                {
                    var repsonse = await client.GetAsync($"1.0/games?id={Uri.EscapeDataString(gameId)}");
                    if (!repsonse.IsSuccessStatusCode)
                    {
                        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                        return null;
                    }

                    var detail = await repsonse.Content.ReadFromJsonAsync<CheapSharkGameLookup>();

                    if (detail == null) 
                    {
                        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                        return null; 
                    }

                    return new GameDealsDetailsDto
                    (
                    gameId,
                    detail.Info?.Title ?? "None",
                    detail.Info?.SteamAppId ?? "None",
                    detail.Info?.ThumbnailUrl ?? "None",
                    detail.CheapestPriceEver?.Price ?? 0,
                    detail.CheapestPriceEver is { Date: > 0 } date ? DateTimeOffset.FromUnixTimeSeconds(date.Date) : null,
                    (detail.Deals ?? []).Select(d => new StoreDealDto
                    (
                        d.StoreId ?? "None",
                        d.DealId ?? "None",
                        d.Price,
                        d.RetailPrice,
                        d.Savings
                    )).ToList()
                    );
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"CheapShark Game Details Error ({gameId}): " + ex);
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                    return null;
                }

            });
        }

        public async Task<List<GameDealsDto>?> SearchGameDealAsync(string title, CancellationToken ct = default)
        {
            var cacheKey = $"cheapshartk:search:{title.Trim().ToLowerInvariant()}";
            return await cache.GetOrCreateAsync(cacheKey, async entry =>
            {

                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);

                try
                {
                    var response = await client.GetAsync($"1.0/games?title={Uri.EscapeDataString(title)}");
                    if (!response.IsSuccessStatusCode)
                    {
                        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                        return null;
                    }

                    var result = await response.Content.ReadFromJsonAsync<List<CheapSharkGame>>() ?? [];

                    return result.Select(game => new GameDealsDto(

                    GameId: game?.GameId ?? "None",
                    SteamId: game?.SteamId ?? 0,
                    Cheapest: game?.Cheapest ?? "None",
                    ExternalName: game?.ExternalName ?? "None",
                    InternalName: game?.InternalName ?? "None",
                    HeaderImage: game?.ThumbNailUrl ?? "None",
                    CheapestId: game?.CheapestId ?? "None"
                    )).ToList();
                }
                catch (Exception ex)
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                    Debug.WriteLine($"CheapShark Search Error ({title}): " + ex.Message);
                    return null;
                }
                
            });
        }
    }
}
