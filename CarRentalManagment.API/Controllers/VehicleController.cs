using Microsoft.AspNetCore.Mvc;
using CarRentalManagment.API.Models;
using CarRentalManagment.API.Data.SeedData;

namespace CarRentalManagment.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class VehicleController : ControllerBase
{

	[HttpGet()]
	public IActionResult GetAll()
	{
		return Ok(VehicleSeedData.Vehicles);
	}
}