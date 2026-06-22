namespace HIMS.AIAutomation.Application.DTO.FaceRecognition;

public class FaceEncodingUploadRequest
{
    public long PatientId { get; set; }
    public string ImageBase64 { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
}
