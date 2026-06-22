namespace HIMS.AIAutomation.Application.DTO.FaceRecognition;

public class FaceConfigDto
{
    public double MatchThreshold { get; set; }
    public int MaxCandidates { get; set; }
    public bool IsEnabled { get; set; }
}
