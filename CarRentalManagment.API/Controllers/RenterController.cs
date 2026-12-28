using Microsoft.AspNetCore.Authorization;

namespace CarRentalManagment.API.Controllers;

[Authorize(Roles = "RentalAgency")]
[ApiController]
[Route("api/v1/[controller]")]
public class RenterController : ControllerBase
{
    private readonly IRenterService _renterService;

    public RenterController(IRenterService renterService)
    {
        _renterService = renterService;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] RenterQuery query)
    {
        return Ok(_renterService.GetAll(query));
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var renter = _renterService.GetById(id);
        return renter is null ? NotFound() : Ok(renter);
    }
}
