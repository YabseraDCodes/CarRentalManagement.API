using System.Security.Claims;
using CarRentalManagement.API.Services.PhotoServices;
using Microsoft.AspNetCore.Authorization;

namespace CarRentalManagment.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class VehicleController : ControllerBase
{
	public IVehicleService _vehicleService;
	private readonly IPhotoService _photoService;

	public VehicleController(IVehicleService vehicleService, IPhotoService photoService)
	{
		_vehicleService = vehicleService;
		_photoService = photoService;
	}

	[AllowAnonymous]
	[HttpGet()]
	public IActionResult GetAll([FromQuery] VehicleQuery query)
	{
		var result = _vehicleService.GetAll(query);

        return Ok(result);
	}

	[AllowAnonymous]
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

	[Authorize(Roles = "RentalAgency")]
	[HttpPost("{id:int}/photo")]
	[RequestSizeLimit(5 * 1024 * 1024)]
	[ProducesResponseType(typeof(PhotoDTO), StatusCodes.Status201Created)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	[ProducesResponseType(StatusCodes.Status403Forbidden)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> UploadPhoto(int id, IFormFile file, CancellationToken ct)
	{
		var vehicle = _vehicleService.GetById(id);
		if (vehicle is null) return NotFound();

		var agencyId = User.FindFirstValue("rentalAgencyId");
		if (agencyId is null || vehicle.RentalAgencyId.ToString() != agencyId)
			return Forbid();

		var result = await _photoService.StoreAsync(file, $"/api/v1/vehicle/{id}/photo", ct);
		if (!result.IsSuccess)
		{
			return Problem(
				title: result.Error?.Message,
				statusCode: result.Error?.Status,
				detail: result.Error?.Code);
		}

		// Delete previous photo on replacement so disk does not grow with orphans
		if (!string.IsNullOrEmpty(vehicle.PhotoFileName))
		{
			await _photoService.DeleteAsync(vehicle.PhotoFileName, ct);
		}

		vehicle.PhotoFileName = result.Value!.StoredName;
		vehicle.PhotoOriginalName = result.Value.OriginalName;
		vehicle.PhotoContentType = result.Value.ContentType;

		return CreatedAtAction(nameof(GetPhoto), new { id }, result.Value);
	}

	[AllowAnonymous]
	[HttpGet("{id:int}/photo")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status404NotFound)]
	public async Task<IActionResult> GetPhoto(int id, CancellationToken ct)
	{
		var vehicle = _vehicleService.GetById(id);
		if (vehicle?.PhotoFileName is null) return NotFound();

		var stream = await _photoService.OpenAsync(vehicle.PhotoFileName, ct);
		if (stream is null) return NotFound();

		Response.Headers.CacheControl = "public, max-age=604800";
		return File(stream, vehicle.PhotoContentType ?? "image/jpeg");
	}
}
