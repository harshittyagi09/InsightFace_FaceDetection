using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.AIAutomation.Domain.Entities
{
    public class FaceRecognitionConfigDocument
    {
        [BsonId]
        public int Id { get; set; }

        [BsonElement("businessLocationId")]
        public int BusinessLocationId { get; set; }

        [BsonElement("matchThreshold")]
        public double MatchThreshold { get; set; } = 0.6;

        [BsonElement("maxCandidates")]
        public int MaxCandidates { get; set; } = 10;

        [BsonElement("isEnabled")]
        public bool IsEnabled { get; set; } = true;

        [BsonElement("createdOn")]
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        [BsonElement("createdBy")]
        public string CreatedBy { get; set; } = null!;

        [BsonElement("updatedOn")]
        public DateTime? UpdatedOn { get; set; }

        [BsonElement("updatedBy")]
        public string? UpdatedBy { get; set; }
    }
}
