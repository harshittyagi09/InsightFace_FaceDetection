using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HIMS.AIAutomation.Application.Common.Interfaces;
using HIMS.AIAutomation.Domain.Constants;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace HIMS.AIAutomation.Infrastructure.Services;

public class FaceEncodingService : IFaceEncodingService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<FaceEncodingService> _logger;
    private readonly string _baseUrl;

    public FaceEncodingService(
        HttpClient httpClient,
        ILogger<FaceEncodingService> logger,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _logger = logger;
        _baseUrl = configuration["AIAutomation:PythonServiceUrl"]
            ?? "http://localhost:5050";
    }

    public async Task<FaceEncodingResult> ExtractEncodingAsync(byte[] imageBytes)
    {
        try
        {
            // Convert to base64 — Python expects JSON with image_base64
            var base64String = Convert.ToBase64String(imageBytes);

            var payload = new { image_base64 = base64String };

            var response = await _httpClient.PostAsJsonAsync(
                $"{_baseUrl}/encode", payload);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Face encoding service returned {Status}: {Error}",
                    response.StatusCode, error);

                return new FaceEncodingResult
                {
                    Success = false,
                    ErrorMessage = $"Face service error: {response.StatusCode}"
                };
            }

            var result = await response.Content
                .ReadFromJsonAsync<FaceServiceResponse>();

            if (result == null || result.Encoding == null || result.Encoding.Length == 0)
            {
                return new FaceEncodingResult
                {
                    Success = false,
                    FaceCount = result?.FaceCount ?? 0,
                    ErrorMessage = result?.FaceCount == 0
                        ? FaceRecognitionConstants.NoFaceDetectedMessage
                        : FaceRecognitionConstants.MultipleFacesMessage
                };
            }

            return new FaceEncodingResult
            {
                Success = true,
                Encoding = result.Encoding,
                Confidence = result.Confidence,
                FaceCount = result.FaceCount
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Face encoding service unreachable");
            return new FaceEncodingResult
            {
                Success = false,
                ErrorMessage = "Face recognition service is unavailable"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Face encoding extraction failed");
            return new FaceEncodingResult
            {
                Success = false,
                ErrorMessage = "Face encoding extraction failed"
            };
        }
    }

    public double ComputeDistance(float[] a, float[] b)
    {
        // For ArcFace: return (1 - cosineSimilarity) so lower = more similar
        double dot = 0, normA = 0, normB = 0;
        for (int i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }
        var denom = Math.Sqrt(normA) * Math.Sqrt(normB);
        var similarity = denom == 0 ? 0 : dot / denom;
        return 1.0 - similarity; // distance: 0 = identical, 1 = different
    }

    private class FaceServiceResponse
    {
        [JsonPropertyName("encoding")]
        public float[]? Encoding { get; set; }

        [JsonPropertyName("confidence")]
        public double Confidence { get; set; }

        [JsonPropertyName("face_count")]
        public int FaceCount { get; set; }

        [JsonPropertyName("error")]
        public string? Error { get; set; }
    }
}
