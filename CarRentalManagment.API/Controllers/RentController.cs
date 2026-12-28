using CarRentalManagement.API.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace CarRentalManagment.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class RentController : ControllerBase
{
    private readonly IRentService _rentService;
    private readonly IAuthorizationService _authorizationService;

    public RentController(IRentService rentService, IAuthorizationService authorizationService)
    {
        _rentService = rentService;
        _authorizationService = authorizationService;
    }

    [Authorize(Roles = "RentalAgency")]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult GetAll([FromQuery] RentQuery query)
    {
        return Ok(_rentService.GetAll(query));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var rent = _rentService.GetById(id);
        if (rent is null) return NotFound();

        var authResult = await _authorizationService.AuthorizeAsync(User, rent, RentOperations.Read);
        if (!authResult.Succeeded) return Forbid();

        return Ok(rent);
    }

    [Authorize(Roles = "Renter")]
    [HttpPost()]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult CreateOrder([FromBody] CreateRentDTO createDTO)
    {
        var result = _rentService.CreateRent(createDTO);

        if (!result.IsSuccess)
        {
            return Problem(
                title: result.Error?.Message,
                statusCode: result.Error?.Status,
                detail: result.Error?.Code
                );
        }

        var rent = result.Value;

        return CreatedAtAction(nameof(GetById), new { id = rent.Id }, rent);

    }
}
