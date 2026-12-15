using GameDealAPI.DTO.Steam;

namespace GameDealAPI.Services.Steam
{
    public interface ISteamService
    {
        Task<List<GameCardsDto>?> GetFeaturedGamesAsync(CancellationToken ct = default);
        Task<GameDetailsDto?> GetGameDetailsAsync(string id, CancellationToken ct = default);
        Task<List<GameCardsDto>?> GetSearchedGamesAsync(string query, CancellationToken ct = default);
    }
}
