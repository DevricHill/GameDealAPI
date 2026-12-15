using GameDealAPI.Model.CheapShark;

namespace GameDealAPI.DTO.CheapShark
{
    public record GameDealsStoresDto
    (
        int StoreId,
        string StoreName,
        int IsActive,
        StoreImages Images
    );
}
