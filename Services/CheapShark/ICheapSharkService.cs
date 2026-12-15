using GameDealAPI.DTO.CheapShark;
using GameDealAPI.Model;

namespace GameDealAPI.Services.CheapShark
{
    public interface ICheapSharkService
    {
        Task<List<GameDealsDto>?> SearchGameDealAsync(string title);
        Task<GameDealsDetailsDto?> GetGameDetailsAsync(string gameId);
        Task<List<GameDealsStoresDto>?> GetGameDealStoresAsync();
        Task<byte[]?> GetStoreLogoAsync(int storeId);
    }
}
