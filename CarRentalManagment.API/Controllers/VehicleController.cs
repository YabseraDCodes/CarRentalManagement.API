namespace CarRentalManagment.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class VehicleController : ControllerBase
{
	public IVehicleService _vehicleService;

	public VehicleController(IVehicleService vehicleService)
	{
		_vehicleService = vehicleService;
	}

	[HttpGet()]
	public IActionResult GetAll([FromQuery] VehicleQuery query)
	{
		var result = _vehicleService.GetAll(query);

        return Ok(result);
	}

	[HttpGet("{id}")]
	public IActionResult GetById(int id)
	{
		var result = _vehicleService.GetById(id);

		if(result == null)
		{
			return NotFound();
		}

		return Ok(result);
	}
}
