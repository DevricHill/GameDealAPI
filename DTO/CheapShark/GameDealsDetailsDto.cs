using GameDealAPI.Model.CheapShark;

namespace GameDealAPI.DTO.CheapShark
{
    public record GameDealsDetailsDto(
        string GameId,
        string Title,
        string SteamId,
        string ThumbnailUrl,
        decimal CheapestPriceEver,
        DateTimeOffset? CheapestPriceDate,
        List<StoreDealDto> Deals
    );

    public record StoreDealDto(
        string StoreId,
        string DealId,
        decimal Price,
        decimal RetailPrice,
        decimal Savings
    );
}
