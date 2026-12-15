using GameDealAPI.DTO.CheapShark;
using GameDealAPI.Services.CheapShark;
using Microsoft.AspNetCore.Mvc;

namespace GameDealAPI.Controllers
{
    [ApiController]
    [Route("api/deals")]
    public class DealsController : ControllerBase
    {
        readonly ICheapSharkService service;

        public DealsController(ICheapSharkService _service)
        {
            service = _service;
        }


        // GET: api/deals/GameName
        [HttpGet("search")]
        public async Task<ActionResult<List<GameDealsDto>>> SearchForDealAsync([FromQuery] string title)
        {
            var deals = await service.SearchGameDealAsync(title);
            return Ok(deals);
        }

        // GET: api/deals/details?id=...
        [HttpGet("details")]
        public async Task<ActionResult<GameDealsDetailsDto>> GetDeatilsForGameAsync([FromQuery(Name = "id")] string dealId)
        {
            var details = await service.GetGameDetailsAsync(dealId);

            if(details == null) return NotFound();

            return Ok(details);
        }

        // GET api/deals/stores
        [HttpGet("stores")]
        public async Task<ActionResult<List<GameDealsStoresDto>>> GetStoresAsync()
        {
            var stores = await service.GetGameDealStoresAsync();

            if(stores == null) return NotFound();

            return Ok(stores);
        }

        // GET api/deals/stores
        [HttpGet("stores/{storeId:int}/logo")]
        public async Task<IActionResult> StoreLogo(int storeId)
        {
            var bytes = await service.GetStoreLogoAsync(storeId);
            if (bytes is null) return NotFound();

            return File(bytes, "image/png");
        }
    }
}
