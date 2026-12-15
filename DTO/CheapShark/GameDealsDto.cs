using System.Text.Json.Serialization;

namespace GameDealAPI.DTO.CheapShark
{
    public record GameDealsDto(
        string GameId,
        int SteamId,
        string Cheapest,
        string ExternalName,
        string InternalName,
        string HeaderImage,
        string CheapestId
        );
}
