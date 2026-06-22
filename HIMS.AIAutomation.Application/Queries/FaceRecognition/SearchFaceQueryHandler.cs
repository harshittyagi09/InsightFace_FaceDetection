using MediatR;
using HIMS.AIAutomation.Application.DTO.FaceRecognition;
using HIMS.AIAutomation.Application.Common.Interfaces;
using HIMS.AIAutomation.Domain.Constants;
using HIMS.AIAutomation.Domain.Enums;
using Microsoft.Extensions.Logging;
using HIMS.Shared.Responses;

namespace HIMS.AIAutomation.Application.Queries.FaceRecognition;

public class SearchFaceQueryHandler : IRequestHandler<SearchFaceQuery, ApiResponse<FaceSearchResponse>>
{
    private readonly IFaceEncodingRepository _encodingRepo;
    private readonly IFaceEncodingService _faceService;
    private readonly IFaceRecognitionConfigRepository _configRepo;
    private readonly IFaceMatchLogRepository _matchLogRepo;
    private readonly ILogger<SearchFaceQueryHandler> _logger;

    public SearchFaceQueryHandler(
        IFaceEncodingRepository encodingRepo,
        IFaceEncodingService faceService,
        IFaceRecognitionConfigRepository configRepo,
        IFaceMatchLogRepository matchLogRepo,
        ILogger<SearchFaceQueryHandler> logger)
    {
        _encodingRepo = encodingRepo;
        _faceService = faceService;
        _configRepo = configRepo;
        _matchLogRepo = matchLogRepo;
        _logger = logger;
    }

    public async Task<ApiResponse<FaceSearchResponse>> Handle(
        SearchFaceQuery query, CancellationToken cancellationToken)
    {
        try
        {
            // 1. Get config
            var config = await _configRepo.GetConfigAsync(query.BusinessLocationId);
            var threshold = config?.MatchThreshold ?? FaceRecognitionConstants.DefaultMatchThreshold;
            var maxCandidates = config?.MaxCandidates ?? FaceRecognitionConstants.DefaultMaxCandidates;

            if (config != null && !config.IsEnabled)
            {
                return ApiResponse<FaceSearchResponse>.Success(new FaceSearchResponse
                {
                    HasDuplicates = false,
                    TotalMatches = 0,
                    ThresholdUsed = threshold,
                    Matches = new()
                }, "Face recognition is disabled for this location");
            }

            // 2. Extract encoding from uploaded image
            var base64 = query.Request.ImageBase64;
            if (base64.Contains(','))
                base64 = base64.Split(',')[1];
            var imageBytes = Convert.FromBase64String(base64);

            var extractionResult = await _faceService.ExtractEncodingAsync(imageBytes);
            if (!extractionResult.Success || extractionResult.Encoding == null)
            {
                return ApiResponse<FaceSearchResponse>.Fail(
                    extractionResult.ErrorMessage ?? FaceRecognitionConstants.NoFaceDetectedMessage);
            }

            if (extractionResult.FaceCount > 1)
            {
                return ApiResponse<FaceSearchResponse>.Fail(
                    FaceRecognitionConstants.MultipleFacesMessage
                    ?? "Multiple faces detected. Please provide a single-face image");
            }


            // 3. Load all active encodings
            var allEncodings = await _encodingRepo.GetAllActiveEncodingsAsync(
                query.BusinessLocationId, query.QuarterId);

            // 4. Compare against all encodings (brute-force for now; can add ANN index later)
            var matches = new List<FaceMatchResult>();
            foreach (var candidate in allEncodings)
            {
                if (query.Request.ExcludePatientId.HasValue &&
                    candidate.PatientId == query.Request.ExcludePatientId.Value)
                    continue;

                var candidateEncoding = DeserializeEncoding(candidate.FaceEncoding);
                var distance = _faceService.ComputeDistance(extractionResult.Encoding, candidateEncoding);
                var similarity = 1.0 - distance; // Convert distance to similarity

                if (similarity >= threshold)
                {
                    matches.Add(new FaceMatchResult
                    {
                        PatientId = candidate.PatientId,
                        UHID = candidate.UHID,
                        FullName = candidate.FullName,
                        ImageUrl = candidate.ImageUrl,
                        MobileNo = candidate.MobileNo,
                        SimilarityScore = Math.Round(similarity, 4),
                        IsMatch = true
                    });
                }
            }

            // 5. Sort by similarity descending, take top N
            matches = matches
                .OrderByDescending(m => m.SimilarityScore)
                .Take(maxCandidates)
                .ToList();

            // 6. Log match attempts (best match or no match)
            var bestMatch = matches.FirstOrDefault();
            var action = matches.Count > 0 ? FaceMatchAction.FLAGGED.ToString() : FaceMatchAction.ALLOWED.ToString();

            await _matchLogRepo.LogMatchAttemptAsync(
                query.CorrelationId,
                query.Request.ExcludePatientId,
                bestMatch?.PatientId,
                bestMatch?.SimilarityScore ?? 0,
                threshold,
                matches.Count > 0,
                action,
                null,
                query.BusinessLocationId,
                query.QuarterId,
                query.UserId,
                query.UserIp);

            return ApiResponse<FaceSearchResponse>.Success(new FaceSearchResponse
            {
                HasDuplicates = matches.Count > 0,
                TotalMatches = matches.Count,
                ThresholdUsed = threshold,
                Matches = matches
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during face search");
            return ApiResponse<FaceSearchResponse>.Fail("An error occurred during face search");
        }
    }

    private static float[] DeserializeEncoding(byte[] bytes)
    {
        var floats = new float[bytes.Length / sizeof(float)];
        Buffer.BlockCopy(bytes, 0, floats, 0, bytes.Length);
        return floats;
    }
}
