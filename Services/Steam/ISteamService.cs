using GameDealAPI.DTO.Steam;

namespace GameDealAPI.Services.Steam
{
    public interface ISteamService
    {
        Task<List<GameCardsDto>?> GetFeaturedGamesAsync();
        Task<GameDetailsDto?> GetGameDetailsAsync(string id);
        Task<List<GameCardsDto>?> GetSearchedGamesAsync(string query);
    }
}
