using MediatR;
using HIMS.AIAutomation.Application.DTO.FaceRecognition;
using HIMS.AIAutomation.Application.Common.Interfaces;
using HIMS.AIAutomation.Domain.Constants;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using HIMS.Shared.Responses;

namespace HIMS.AIAutomation.Application.Commands.FaceRecognition;

public class EnrollFaceCommandHandler : IRequestHandler<EnrollFaceCommand, ApiResponse<FaceEncodingResponse>>
{
    private readonly IFaceEncodingRepository _encodingRepo;
    private readonly IFaceEncodingService _faceService;
    private readonly IFaceRecognitionConfigRepository _configRepo;
    private readonly ILogger<EnrollFaceCommandHandler> _logger;
    private readonly IConfiguration _config;

    public EnrollFaceCommandHandler(
        IFaceEncodingRepository encodingRepo,
        IFaceEncodingService faceService,
        IFaceRecognitionConfigRepository configRepo,
        ILogger<EnrollFaceCommandHandler> logger,
        IConfiguration config)
    {
        _encodingRepo = encodingRepo;
        _faceService = faceService;
        _configRepo = configRepo;
        _logger = logger;
        _config = config;
    }

    public async Task<ApiResponse<FaceEncodingResponse>> Handle(EnrollFaceCommand command, CancellationToken cancellationToken)
    {
        try
        {
            // 1. Decode Base64 image
            var base64 = command.Request.ImageBase64;
            if (base64.Contains(','))
                base64 = base64.Split(',')[1];
            var imageBytes = Convert.FromBase64String(base64);

            // 2. Extract face encoding via ML service
            var result = await _faceService.ExtractEncodingAsync(imageBytes);
            if (!result.Success || result.Encoding == null)
            {
                return ApiResponse<FaceEncodingResponse>.Fail(
                    result.ErrorMessage ?? FaceRecognitionConstants.NoFaceDetectedMessage);
            }

            if (result.FaceCount > 1)
            {
                return ApiResponse<FaceEncodingResponse>.Fail(
                    FaceRecognitionConstants.MultipleFacesMessage);
            }

            // 3. Serialize encoding to bytes and compute hash
            var encodingBytes = SerializeEncoding(result.Encoding);
            var encodingHash = ComputeHash(encodingBytes);

            // =============================================
            // 4. CHECK FOR DUPLICATE FACE ACROSS PATIENTS
            // =============================================
            var matchThreshold = _config.GetValue<double>("AIAutomation:MatchThreshold", 0.45);

            var allEncodings = await _encodingRepo.GetAllActiveEncodingsAsync(
                command.BusinessLocationId, command.QuarterId);

            foreach (var existing in allEncodings)
            {
                if (existing.FaceEncoding == null || existing.FaceEncoding.Length == 0)
                    continue;

                var existingFloats = DeserializeEncoding(existing.FaceEncoding);
                if (existingFloats.Length != result.Encoding.Length)
                    continue;

                // ArcFace: Cosine Similarity (normalized embeddings)
                var similarity = CosineSimilarity(result.Encoding, existingFloats);

                if (similarity >= matchThreshold)
                {
                    var matchPercentage = similarity * 100;

                    _logger.LogWarning(
                        "Duplicate face detected: PatientId {NewPatient} matches " +
                        "existing PatientId {ExistingPatient} with {Similarity:F1}% match",
                        command.Request.PatientId, existing.PatientId, matchPercentage);

                    return ApiResponse<FaceEncodingResponse>.Success(
                        new FaceEncodingResponse
                        {
                            EncodingId = existing.Id,
                            PatientId = existing.PatientId,
                            Confidence = existing.Confidence,
                            ImageUrl = existing.ImageUrl
                        },
                        $"Face encoding already exists for Patient {existing.UHID} " +
                        $"({existing.FullName}) with {matchPercentage:F0}% match");
                }
            }

            // 5. No duplicate — persist via stored procedure
            var (encodingId, message, isSuccess) = await _encodingRepo.UpsertEncodingAsync(
                command.Request.PatientId,
                encodingBytes,
                command.Request.ImageUrl,
                encodingHash,
                result.Confidence,
                command.UserId,
                command.UserIp);

            if (!isSuccess)
                return ApiResponse<FaceEncodingResponse>.Fail(message);

            return ApiResponse<FaceEncodingResponse>.Success(new FaceEncodingResponse
            {
                EncodingId = encodingId,
                PatientId = command.Request.PatientId,
                Confidence = result.Confidence,
                ImageUrl = command.Request.ImageUrl
            }, message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enrolling face for PatientId {PatientId}",
                command.Request.PatientId);
            return ApiResponse<FaceEncodingResponse>.Fail(
                "An error occurred during face enrollment");
        }
    }

    // ===== HELPER METHODS =====

    private static byte[] SerializeEncoding(float[] encoding)
    {
        var bytes = new byte[encoding.Length * sizeof(float)];
        Buffer.BlockCopy(encoding, 0, bytes, 0, bytes.Length);
        return bytes;
    }

    private static float[] DeserializeEncoding(byte[] bytes)
    {
        var floats = new float[bytes.Length / sizeof(float)];
        Buffer.BlockCopy(bytes, 0, floats, 0, bytes.Length);
        return floats;
    }

    private static string ComputeHash(byte[] data)
    {
        var hash = SHA256.HashData(data);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static double CosineSimilarity(float[] a, float[] b)
    {
        double dot = 0, normA = 0, normB = 0;
        for (int i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }
        var denom = Math.Sqrt(normA) * Math.Sqrt(normB);
        return denom == 0 ? 0 : dot / denom;
    }
    private static double EuclideanDistance(float[] a, float[] b)
    {
        double sum = 0;
        for (int i = 0; i < a.Length; i++)
        {
            var diff = a[i] - b[i];
            sum += diff * diff;
        }
        return Math.Sqrt(sum);
    }

}
