namespace HIMS.AIAutomation.Application.DTO.FaceRecognition;

public class FaceSearchRequest
{
    public string ImageBase64 { get; set; } = string.Empty;
    public long? ExcludePatientId { get; set; }
}
