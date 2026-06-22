namespace HIMS.AIAutomation.Domain.Entities;

public class PatientFaceMatchLog
{
    public long Id { get; set; }
    public string? RequestCorrelationId { get; set; }
    public long? SourcePatientId { get; set; }
    public long? MatchedPatientId { get; set; }
    public double SimilarityScore { get; set; }
    public double MatchThreshold { get; set; }
    public bool IsMatch { get; set; }
    public string ActionTaken { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int BusinessLocationId { get; set; }
    public int QuarterId { get; set; }
    public DateTime CreatedOn { get; set; }
    public Guid CreatedBy { get; set; }
}
