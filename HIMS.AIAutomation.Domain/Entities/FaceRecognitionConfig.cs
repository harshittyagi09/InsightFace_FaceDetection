namespace HIMS.AIAutomation.Domain.Entities;

public class FaceRecognitionConfig
{
    public int Id { get; set; }
    public int BusinessLocationId { get; set; }
    public double MatchThreshold { get; set; }
    public int MaxCandidates { get; set; }
    public bool IsEnabled { get; set; }
}
