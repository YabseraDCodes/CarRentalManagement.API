namespace CarRentalManagment.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class RentController : ControllerBase
{
    private readonly IRentService _rentService;

    public RentController(IRentService rentService)
    {
        _rentService = rentService;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] RentQuery query)
    {
        return Ok(_rentService.GetAll(query));
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var rent = _rentService.GetById(id);
        return rent is null ? NotFound() : Ok(rent);
    }
}
