using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Runtime.CompilerServices;

namespace GameDealAPI.DTO.Steam
{
    public record GameDetailsDto
    (
        int AppId,
        string Name,
        string ShortDescription,
        string HeaderImageUrl,
        string Genres,
        string Categories,
        string? TrailerUrl,
        string ReleaseDate,
        string AgeRestriction,
        decimal CurrentPrice,
        bool HasTrailer,
        string TrailerName,
        string SourceAttribution = "Steam"
    );
}
