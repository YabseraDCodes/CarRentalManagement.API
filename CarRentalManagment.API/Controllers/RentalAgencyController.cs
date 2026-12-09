using CarRentalManagment.API.Data.SeedData;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalManagment.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class RentalAgencyController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(RentalAgencySeedData.Agencies);
    }
}
