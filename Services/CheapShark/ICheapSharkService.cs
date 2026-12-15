using GameDealAPI.DTO.CheapShark;
using GameDealAPI.Model;

namespace GameDealAPI.Services.CheapShark
{
    public interface ICheapSharkService
    {
        Task<List<GameDealsDto>?> SearchGameDealAsync(string title, CancellationToken ct = default);
        Task<GameDealsDetailsDto?> GetGameDetailsAsync(string gameId, CancellationToken ct = default);
        Task<List<GameDealsStoresDto>?> GetGameDealStoresAsync(CancellationToken ct = default);
        Task<byte[]?> GetStoreLogoAsync(int storeId, CancellationToken ct = default);
    }
}
