using MongoDB.Driver;
using HIMS.AIAutomation.Application.Common.Interfaces;
using HIMS.AIAutomation.Domain.Entities;
using HIMS.AIAutomation.Infrastructure.Persistence;

namespace HIMS.AIAutomation.Infrastructure.Repositories;

public class FaceEncodingRepository : IFaceEncodingRepository
{
    private readonly MongoDbContext _db;

    public FaceEncodingRepository(MongoDbContext db) => _db = db;

    public async Task<(long EncodingId, string Message, bool IsSuccess)> UpsertEncodingAsync(
        long patientId, byte[] faceEncoding, string? imageUrl,
        string encodingHash, double confidence,
        Guid createdBy, string createdByIp)
    {
        var existingByHash = await _db.FaceEncodings
            .Find(x => x.EncodingHash == encodingHash && x.IsActive)
            .FirstOrDefaultAsync();

        if (existingByHash != null)
            return (existingByHash.Id, "Face encoding already exists", true);

        var deactivateFilter = Builders<PatientFaceEncodingDocument>.Filter
            .Where(x => x.PatientId == patientId && x.IsActive);
        var deactivateUpdate = Builders<PatientFaceEncodingDocument>.Update
            .Set(x => x.IsActive, false)
            .Set(x => x.UpdatedOn, DateTime.Now)
            .Set(x => x.UpdatedBy, createdBy.ToString());

        await _db.FaceEncodings.UpdateManyAsync(deactivateFilter, deactivateUpdate);

        var nextId = await _db.GetNextSequenceAsync("patientFaceEncodings");

        await _db.FaceEncodings.InsertOneAsync(new PatientFaceEncodingDocument
        {
            Id = nextId,
            PatientId = patientId,
            FaceEncoding = faceEncoding,
            ImageUrl = imageUrl,
            EncodingHash = encodingHash,
            Confidence = confidence,
            IsActive = true,
            CreatedOn = DateTime.Now,
            CreatedBy = createdBy.ToString(),
            CreatedByIp = createdByIp
        });

        return (nextId, "Face encoding saved successfully", true);
    }

    public async Task<List<PatientFaceEncodingWithInfo>> GetAllActiveEncodingsAsync(
        int businessLocationId, int quarterId)
    {
        var encodings = await _db.FaceEncodings
            .Find(x => x.IsActive)
            .ToListAsync();

        return encodings.Select(e => new PatientFaceEncodingWithInfo
        {
            Id = e.Id,
            PatientId = e.PatientId,
            FaceEncoding = e.FaceEncoding,
            Confidence = e.Confidence,
            ImageUrl = e.ImageUrl,
            UHID = string.Empty,
            FullName = string.Empty
        }).ToList();
    }

    public async Task<PatientFaceEncoding?> GetByPatientIdAsync(long patientId)
    {
        var doc = await _db.FaceEncodings
            .Find(x => x.PatientId == patientId && x.IsActive)
            .FirstOrDefaultAsync();

        if (doc == null) return null;

        return new PatientFaceEncoding
        {
            Id = doc.Id,
            PatientId = doc.PatientId,
            FaceEncoding = doc.FaceEncoding,
            ImageUrl = doc.ImageUrl,
            EncodingHash = doc.EncodingHash,
            Confidence = doc.Confidence,
            CreatedOn = doc.CreatedOn
        };
    }

    public async Task<(string Message, bool IsSuccess)> DeleteEncodingAsync(
        long patientId, Guid updatedBy)
    {
        var filter = Builders<PatientFaceEncodingDocument>.Filter
            .Where(x => x.PatientId == patientId && x.IsActive);

        var existing = await _db.FaceEncodings.Find(filter).FirstOrDefaultAsync();
        if (existing == null)
            return ("No active face encoding found for this patient", false);

        var update = Builders<PatientFaceEncodingDocument>.Update
            .Set(x => x.IsActive, false)
            .Set(x => x.UpdatedOn, DateTime.Now)
            .Set(x => x.UpdatedBy, updatedBy.ToString());

        await _db.FaceEncodings.UpdateOneAsync(filter, update);

        return ("Face encoding removed successfully", true);
    }
}
