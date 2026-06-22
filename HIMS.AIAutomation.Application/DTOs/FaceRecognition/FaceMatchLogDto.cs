namespace HIMS.AIAutomation.Application.DTO.FaceRecognition;

public class FaceMatchLogDto
{
    public long Id { get; set; }
    public string? CorrelationId { get; set; }
    public long? SourcePatientId { get; set; }
    public long? MatchedPatientId { get; set; }
    public double SimilarityScore { get; set; }
    public double MatchThreshold { get; set; }
    public bool IsMatch { get; set; }
    public string ActionTaken { get; set; } = string.Empty;
    public DateTime MatchedOn { get; set; }
}
