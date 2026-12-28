using Microsoft.AspNetCore.Authorization;

namespace CarRentalManagment.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class RentalAgencyController : ControllerBase
{
    private readonly IRentalAgencyService _rentalAgencyService;

    public RentalAgencyController(IRentalAgencyService rentalAgencyService)
    {
        _rentalAgencyService = rentalAgencyService;
    }

    [AllowAnonymous]
    [HttpGet()]
    public IActionResult GetAll([FromQuery] RentalAgencyQuery query)
    {
        var result = _rentalAgencyService.GetAll(query);
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var agency = _rentalAgencyService.GetById(id);
        return agency is null ? NotFound() : Ok(agency);
    }
}
