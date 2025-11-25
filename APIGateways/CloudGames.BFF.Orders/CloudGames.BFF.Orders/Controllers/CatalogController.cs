using CloudGames.BFF.Orders.DTOs;
using CloudGames.BFF.Orders.Services;
using Microsoft.AspNetCore.Mvc;

namespace CloudGames.BFF.Orders.Controllers;

[ApiController]
[Route("bff/api/games")]
public class CatalogController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public CatalogController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<GameDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<GameDto>>> GetAll()
    {
        return Ok(await _catalogService.GetAll());
    }
}