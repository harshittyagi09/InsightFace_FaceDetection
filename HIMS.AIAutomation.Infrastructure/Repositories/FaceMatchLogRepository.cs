using MongoDB.Driver;
using HIMS.AIAutomation.Application.Common.Interfaces;
using HIMS.AIAutomation.Domain.Entities;
using HIMS.AIAutomation.Infrastructure.Persistence;

namespace HIMS.AIAutomation.Infrastructure.Repositories;

public class FaceMatchLogRepository : IFaceMatchLogRepository
{
    private readonly MongoDbContext _db;

    public FaceMatchLogRepository(MongoDbContext db) => _db = db;

    public async Task LogMatchAttemptAsync(
        string? correlationId, long? sourcePatientId, long? matchedPatientId,
        double similarityScore, double matchThreshold, bool isMatch,
        string actionTaken, string? imageUrl,
        int businessLocationId, int quarterId,
        Guid createdBy, string createdByIp)
    {
        var nextId = await _db.GetNextSequenceAsync("patientFaceMatchLogs");

        await _db.FaceMatchLogs.InsertOneAsync(new PatientFaceMatchLogDocument
        {
            Id = nextId,
            RequestCorrelationId = correlationId,
            SourcePatientId = sourcePatientId,
            MatchedPatientId = matchedPatientId,
            SimilarityScore = similarityScore,
            MatchThreshold = matchThreshold,
            IsMatch = isMatch,
            ActionTaken = actionTaken,
            ImageUrl = imageUrl,
            BusinessLocationId = businessLocationId,
            QuarterId = quarterId,
            CreatedOn = DateTime.Now,
            CreatedBy = createdBy.ToString(),
            CreatedByIp = createdByIp
        });
    }

    public async Task<(string JsonOutput, string Message, bool IsSuccess)> GetByPatientAsync(
        long patientId, int businessLocationId, int quarterId,
        int pageNumber, int pageSize)
    {
        var filter = Builders<PatientFaceMatchLogDocument>.Filter.And(
            Builders<PatientFaceMatchLogDocument>.Filter.Eq(x => x.BusinessLocationId, businessLocationId),
            Builders<PatientFaceMatchLogDocument>.Filter.Eq(x => x.QuarterId, quarterId),
            Builders<PatientFaceMatchLogDocument>.Filter.Or(
                Builders<PatientFaceMatchLogDocument>.Filter.Eq(x => x.SourcePatientId, patientId),
                Builders<PatientFaceMatchLogDocument>.Filter.Eq(x => x.MatchedPatientId, patientId))
        );

        var totalCount = await _db.FaceMatchLogs.CountDocumentsAsync(filter);

        var logs = await _db.FaceMatchLogs.Find(filter)
            .SortByDescending(x => x.CreatedOn)
            .Skip((pageNumber - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();

        var result = new
        {
            totalCount,
            pageNumber,
            pageSize,
            items = logs.Select(l => new
            {
                id = l.Id,
                correlationId = l.RequestCorrelationId,
                sourcePatientId = l.SourcePatientId,
                matchedPatientId = l.MatchedPatientId,
                similarityScore = l.SimilarityScore,
                matchThreshold = l.MatchThreshold,
                isMatch = l.IsMatch,
                actionTaken = l.ActionTaken,
                matchedOn = l.CreatedOn,
                imageUrl = l.ImageUrl
            })
        };

        var json = System.Text.Json.JsonSerializer.Serialize(result);
        return (json, "Face match logs retrieved successfully", true);
    }
}
