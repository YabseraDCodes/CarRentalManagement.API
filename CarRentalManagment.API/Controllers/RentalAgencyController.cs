namespace CarRentalManagment.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class RentalAgencyController : ControllerBase
{
    private readonly IRentalAgencyService _rentalAgencyService;

    public RentalAgencyController(IRentalAgencyService rentalAgencyService)
    {
        _rentalAgencyService = rentalAgencyService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_rentalAgencyService.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var agency = _rentalAgencyService.GetById(id);
        return agency is null ? NotFound() : Ok(agency);
    }
}
