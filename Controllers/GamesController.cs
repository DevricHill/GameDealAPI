using GameDealAPI.DTO;
using GameDealAPI.DTO.Steam;
using GameDealAPI.Services.Steam;
using Microsoft.AspNetCore.Mvc;

namespace GameDealAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        readonly ISteamService steam;

        public GamesController(ISteamService _steam)
        {
            steam = _steam;
        }

        // GET: api/games/featured
        [HttpGet("featured")]
        public async Task<ActionResult<List<GameCardsDto>>> GetFeatured(CancellationToken ct)
        {
            var games = await steam.GetFeaturedGamesAsync(ct) ?? [];
            return Ok(games);
        }

        // GET: api/games/search?query=GameName
        [HttpGet("search")]
        public async Task<ActionResult<List<GameCardsDto>>> Search([FromQuery] GameSearchQueryDto search, CancellationToken ct)
        {
            var results = await steam.GetSearchedGamesAsync(search.Query.Trim(), ct) ?? [];
            return Ok(results);
        }

        // GET: api/games/#######/details
        [HttpGet("{appId:int}/details")]
        public async Task<ActionResult<GameDetailsDto>> GetDetails(int appId, CancellationToken ct)
        {
            var details = await steam.GetGameDetailsAsync(appId.ToString(), ct);
            if(details == null) return NotFound();
            return Ok(details);
        }

    }
}
