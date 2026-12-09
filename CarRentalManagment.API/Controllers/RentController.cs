using CarRentalManagment.API.Data.SeedData;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalManagment.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class RentController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(RentSeedData.Rents);
    }
}
