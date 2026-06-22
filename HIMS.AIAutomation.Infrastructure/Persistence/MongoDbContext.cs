using HIMS.AIAutomation.Domain.Entities;
using Microsoft.Extensions.Configuration;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.AIAutomation.Infrastructure.Persistence
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MongoConnection");
            var databaseName = configuration.GetValue<string>("MongoDB:DatabaseName") ?? "hims_patient";
            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<PatientFaceEncodingDocument> FaceEncodings
            => _database.GetCollection<PatientFaceEncodingDocument>("patientFaceEncodings");

        public IMongoCollection<PatientFaceMatchLogDocument> FaceMatchLogs
            => _database.GetCollection<PatientFaceMatchLogDocument>("patientFaceMatchLogs");

        public IMongoCollection<FaceRecognitionConfigDocument> FaceConfig
            => _database.GetCollection<FaceRecognitionConfigDocument>("faceRecognitionConfig");

        public async Task<long> GetNextSequenceAsync(string collectionName)
        {
            var counters = _database.GetCollection<CounterDocument>("counters");
            var filter = Builders<CounterDocument>.Filter.Eq(c => c.Id, collectionName);
            var update = Builders<CounterDocument>.Update.Inc(c => c.Sequence, 1);
            var options = new FindOneAndUpdateOptions<CounterDocument>
            {
                ReturnDocument = ReturnDocument.After,
                IsUpsert = true
            };
            var result = await counters.FindOneAndUpdateAsync(filter, update, options);
            return result.Sequence;
        }

        public async Task<int> GetNextSequenceIntAsync(string collectionName)
        {
            return (int)await GetNextSequenceAsync(collectionName);
        }
    }

    public class CounterDocument
    {
        [BsonId]
        public string Id { get; set; } = null!;

        [BsonElement("sequence")]
        public long Sequence { get; set; }
    }
}
