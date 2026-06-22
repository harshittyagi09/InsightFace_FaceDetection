using HIMS.AIAutomation.Domain.Entities;

namespace HIMS.AIAutomation.Application.Common.Interfaces;

public interface IFaceRecognitionConfigRepository
{
    Task<FaceRecognitionConfig?> GetConfigAsync(int businessLocationId);
    Task<(string Message, bool IsSuccess)> UpsertConfigAsync(
        int businessLocationId, double matchThreshold, int maxCandidates,
        bool isEnabled, Guid updatedBy);
}
