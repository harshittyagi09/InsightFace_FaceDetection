using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.AIAutomation.Domain.Entities
{
    public class PatientFaceMatchLogDocument
    {
        [BsonId]
        public long Id { get; set; }

        [BsonElement("requestCorrelationId")]
        public string? RequestCorrelationId { get; set; }

        [BsonElement("sourcePatientId")]
        public long? SourcePatientId { get; set; }

        [BsonElement("matchedPatientId")]
        public long? MatchedPatientId { get; set; }

        [BsonElement("similarityScore")]
        public double SimilarityScore { get; set; }

        [BsonElement("matchThreshold")]
        public double MatchThreshold { get; set; }

        [BsonElement("isMatch")]
        public bool IsMatch { get; set; }

        [BsonElement("actionTaken")]
        public string ActionTaken { get; set; } = null!;

        [BsonElement("imageUrl")]
        public string? ImageUrl { get; set; }

        [BsonElement("businessLocationId")]
        public int BusinessLocationId { get; set; }

        [BsonElement("quarterId")]
        public int QuarterId { get; set; }

        [BsonElement("createdOn")]
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        [BsonElement("createdBy")]
        public string CreatedBy { get; set; } = null!;

        [BsonElement("createdByIp")]
        public string? CreatedByIp { get; set; }
    }
}
