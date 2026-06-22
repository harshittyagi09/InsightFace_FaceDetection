namespace HIMS.AIAutomation.Domain.Entities;

public class PatientFaceEncoding
{
    public long Id { get; set; }
    public long PatientId { get; set; }
    public byte[] FaceEncoding { get; set; } = Array.Empty<byte>();
    public string? ImageUrl { get; set; }
    public string EncodingHash { get; set; } = string.Empty;
    public double Confidence { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public Guid CreatedBy { get; set; }
    public string? CreatedByIp { get; set; }
}
