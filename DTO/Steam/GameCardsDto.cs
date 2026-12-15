namespace GameDealAPI.DTO.Steam
{
    public record GameCardsDto
    (
        int AppId,
        string Name,
        string HeaderImageUrl,
        decimal OriginalPrice,
        decimal FinalPrice,
        string DiscountPercentage,
        string SourceAttribution = "Steam"
    );
}
