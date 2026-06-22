using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.AIAutomation.Domain.Entities
{
    public class PatientFaceEncodingDocument
    {
        [BsonId]
        public long Id { get; set; }

        [BsonElement("patientId")]
        public long PatientId { get; set; }

        [BsonElement("faceEncoding")]
        public byte[] FaceEncoding { get; set; } = Array.Empty<byte>();

        [BsonElement("imageUrl")]
        public string? ImageUrl { get; set; }

        [BsonElement("encodingHash")]
        public string EncodingHash { get; set; } = null!;

        [BsonElement("confidence")]
        public double Confidence { get; set; }

        [BsonElement("isActive")]
        public bool IsActive { get; set; } = true;

        [BsonElement("createdOn")]
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        [BsonElement("createdBy")]
        public string CreatedBy { get; set; } = null!;

        [BsonElement("createdByIp")]
        public string? CreatedByIp { get; set; }

        [BsonElement("updatedOn")]
        public DateTime? UpdatedOn { get; set; }

        [BsonElement("updatedBy")]
        public string? UpdatedBy { get; set; }
    }
}
