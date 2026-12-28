using CarRentalManagement.API.Authorization;
using CarRentalManagement.API.Services.Complaints;
using CarRentalManagement.API.Services.PhotoServices;
using Microsoft.AspNetCore.Authorization;

namespace CarRentalManagment.API.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class RentController : ControllerBase
{
    private readonly IRentService _rentService;
    private readonly IAuthorizationService _authorizationService;
    private readonly IPhotoService _photoService;
    private readonly IComplaintService _complaintService;

    public RentController(
        IRentService rentService,
        IAuthorizationService authorizationService,
        IPhotoService photoService,
        IComplaintService complaintService)
    {
        _rentService = rentService;
        _authorizationService = authorizationService;
        _photoService = photoService;
        _complaintService = complaintService;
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
    public async Task<IActionResult> CreateOrder([FromBody] CreateRentDTO createDTO)
    {
        var result = await _rentService.CreateRentAsync(createDTO);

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

    [HttpPost("{id:int}/confirmation-photo")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [ProducesResponseType(typeof(PhotoDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UploadConfirmationPhoto(int id, IFormFile file, CancellationToken ct)
    {
        var rent = _rentService.GetById(id);
        if (rent is null) return NotFound();

        var authResult = await _authorizationService.AuthorizeAsync(User, rent, RentOperations.Read);
        if (!authResult.Succeeded) return Forbid();

        var result = await _photoService.StoreAsync(file, $"/api/v1/rent/{id}/confirmation-photo", ct);
        if (!result.IsSuccess)
        {
            return Problem(
                title: result.Error?.Message,
                statusCode: result.Error?.Status,
                detail: result.Error?.Code);
        }

        if (!string.IsNullOrEmpty(rent.ConfirmationPhoto))
        {
            await _photoService.DeleteAsync(rent.ConfirmationPhoto, ct);
        }

        rent.ConfirmationPhoto = result.Value!.StoredName;
        rent.ConfirmationOriginalName = result.Value.OriginalName;
        rent.ConfirmationContentType = result.Value.ContentType;

        return CreatedAtAction(nameof(GetConfirmationPhoto), new { id }, result.Value);
    }

    [HttpGet("{id:int}/confirmation-photo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetConfirmationPhoto(int id, CancellationToken ct)
    {
        var rent = _rentService.GetById(id);
        if (rent?.ConfirmationPhoto is null) return NotFound();

        var authResult = await _authorizationService.AuthorizeAsync(User, rent, RentOperations.Read);
        if (!authResult.Succeeded) return Forbid();

        var stream = await _photoService.OpenAsync(rent.ConfirmationPhoto, ct);
        if (stream is null) return NotFound();

        Response.Headers.CacheControl = "private, no-store";
        return File(stream, rent.ConfirmationContentType ?? "image/jpeg");
    }

    [Authorize(Roles = "RentalAgency")]
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateRentStatusDTO dto, CancellationToken ct)
    {
        var result = await _rentService.UpdateStatusAsync(id, dto.Status, ct);
        if (!result.IsSuccess)
        {
            return Problem(
                title: result.Error?.Message,
                statusCode: result.Error?.Status,
                detail: result.Error?.Code);
        }

        return Ok(result.Value);
    }

    [HttpPost("{id:int}/complaints")]
    [ProducesResponseType(typeof(Complaint), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateComplaint(int id, [FromBody] CreateComplaintDTO dto, CancellationToken ct)
    {
        var rent = _rentService.GetById(id);
        if (rent is null) return NotFound();

        var authResult = await _authorizationService.AuthorizeAsync(User, rent, RentOperations.Read);
        if (!authResult.Succeeded) return Forbid();

        var complaint = await _complaintService.CreateAndClassifyAsync(id, rent.RenterId, dto.Text, ct);
        return CreatedAtAction(nameof(GetComplaints), new { id }, complaint);
    }

    [HttpGet("{id:int}/complaints")]
    [ProducesResponseType(typeof(List<Complaint>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetComplaints(int id)
    {
        var rent = _rentService.GetById(id);
        if (rent is null) return NotFound();

        var authResult = await _authorizationService.AuthorizeAsync(User, rent, RentOperations.Read);
        if (!authResult.Succeeded) return Forbid();

        return Ok(_complaintService.GetByRentId(id));
    }
}
