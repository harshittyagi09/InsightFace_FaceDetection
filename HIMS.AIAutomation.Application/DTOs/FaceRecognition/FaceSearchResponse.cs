namespace HIMS.AIAutomation.Application.DTO.FaceRecognition;

public class FaceSearchResponse
{
    public bool HasDuplicates { get; set; }
    public int TotalMatches { get; set; }
    public double ThresholdUsed { get; set; }
    public List<FaceMatchResult> Matches { get; set; } = new();
}
