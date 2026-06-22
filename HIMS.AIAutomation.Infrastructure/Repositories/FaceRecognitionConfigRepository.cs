using MongoDB.Driver;
using HIMS.AIAutomation.Application.Common.Interfaces;
using HIMS.AIAutomation.Domain.Entities;
using HIMS.AIAutomation.Infrastructure.Persistence;

namespace HIMS.AIAutomation.Infrastructure.Repositories;

public class FaceRecognitionConfigRepository : IFaceRecognitionConfigRepository
{
    private readonly MongoDbContext _db;

    public FaceRecognitionConfigRepository(MongoDbContext db) => _db = db;

    public async Task<FaceRecognitionConfig?> GetConfigAsync(int businessLocationId)
    {
        var doc = await _db.FaceConfig
            .Find(x => x.BusinessLocationId == businessLocationId)
            .FirstOrDefaultAsync();

        if (doc == null) return null;

        return new FaceRecognitionConfig
        {
            Id = doc.Id,
            BusinessLocationId = doc.BusinessLocationId,
            MatchThreshold = doc.MatchThreshold,
            MaxCandidates = doc.MaxCandidates,
            IsEnabled = doc.IsEnabled
        };
    }

    public async Task<(string Message, bool IsSuccess)> UpsertConfigAsync(
        int businessLocationId, double matchThreshold,
        int maxCandidates, bool isEnabled, Guid updatedBy)
    {
        var filter = Builders<FaceRecognitionConfigDocument>.Filter
            .Eq(x => x.BusinessLocationId, businessLocationId);

        var existing = await _db.FaceConfig.Find(filter).FirstOrDefaultAsync();

        if (existing != null)
        {
            var update = Builders<FaceRecognitionConfigDocument>.Update
                .Set(x => x.MatchThreshold, matchThreshold)
                .Set(x => x.MaxCandidates, maxCandidates)
                .Set(x => x.IsEnabled, isEnabled)
                .Set(x => x.UpdatedOn, DateTime.Now)
                .Set(x => x.UpdatedBy, updatedBy.ToString());

            await _db.FaceConfig.UpdateOneAsync(filter, update);
        }
        else
        {
            var nextId = await _db.GetNextSequenceIntAsync("faceRecognitionConfig");

            await _db.FaceConfig.InsertOneAsync(new FaceRecognitionConfigDocument
            {
                Id = nextId,
                BusinessLocationId = businessLocationId,
                MatchThreshold = matchThreshold,
                MaxCandidates = maxCandidates,
                IsEnabled = isEnabled,
                CreatedOn = DateTime.Now,
                CreatedBy = updatedBy.ToString()
            });
        }

        return ("Configuration saved successfully", true);
    }
}
