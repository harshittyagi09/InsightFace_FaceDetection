namespace HIMS.AIAutomation.Application.DTO.FaceRecognition;

public class FaceMatchResult
{
    public long PatientId { get; set; }
    public string UHID { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? MobileNo { get; set; }
    public double SimilarityScore { get; set; }
    public bool IsMatch { get; set; }
}
