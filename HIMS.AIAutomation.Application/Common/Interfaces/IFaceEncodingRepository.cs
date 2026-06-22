using HIMS.AIAutomation.Domain.Entities;

namespace HIMS.AIAutomation.Application.Common.Interfaces;

public interface IFaceEncodingRepository
{
    Task<(long EncodingId, string Message, bool IsSuccess)> UpsertEncodingAsync(
        long patientId, byte[] faceEncoding, string? imageUrl,
        string encodingHash, double confidence,
        Guid createdBy, string createdByIp);

    Task<List<PatientFaceEncodingWithInfo>> GetAllActiveEncodingsAsync(
        int businessLocationId, int quarterId);

    Task<PatientFaceEncoding?> GetByPatientIdAsync(long patientId);

    Task<(string Message, bool IsSuccess)> DeleteEncodingAsync(
        long patientId, Guid updatedBy);
}

public class PatientFaceEncodingWithInfo
{
    public long Id { get; set; }
    public long PatientId { get; set; }
    public byte[] FaceEncoding { get; set; } = Array.Empty<byte>();
    public double Confidence { get; set; }
    public string UHID { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? MobileNo { get; set; }
}
