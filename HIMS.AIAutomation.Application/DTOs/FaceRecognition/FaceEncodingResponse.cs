namespace HIMS.AIAutomation.Application.DTO.FaceRecognition;

public class FaceEncodingResponse
{
    public long EncodingId { get; set; }
    public long PatientId { get; set; }
    public double Confidence { get; set; }
    public string? ImageUrl { get; set; }
}
