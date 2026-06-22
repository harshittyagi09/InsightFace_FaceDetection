namespace HIMS.AIAutomation.Application.Common.Interfaces;

public interface IFaceMatchLogRepository
{
    Task LogMatchAttemptAsync(
        string? correlationId, long? sourcePatientId, long? matchedPatientId,
        double similarityScore, double matchThreshold, bool isMatch,
        string actionTaken, string? imageUrl,
        int businessLocationId, int quarterId,
        Guid createdBy, string createdByIp);

    Task<(string JsonOutput, string Message, bool IsSuccess)> GetByPatientAsync(
        long patientId, int businessLocationId, int quarterId,
        int pageNumber, int pageSize);
}
