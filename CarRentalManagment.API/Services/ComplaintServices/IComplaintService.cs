namespace CarRentalManagement.API.Services.Complaints;

public interface IComplaintService
{
    List<Complaint> GetByRentId(int rentId);
    Task<Complaint> CreateAndClassifyAsync(int rentId, int renterId, string text, CancellationToken ct = default);
}
