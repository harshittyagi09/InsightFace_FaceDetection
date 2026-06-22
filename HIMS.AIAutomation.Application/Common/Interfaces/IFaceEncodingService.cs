namespace HIMS.AIAutomation.Application.Common.Interfaces;

public interface IFaceEncodingService
{
    /// <summary>
    /// Extracts 128-dimension face encoding vector from image bytes.
    /// Uses FaceRecognition (dlib-based) or Azure Cognitive Services.
    /// </summary>
    Task<FaceEncodingResult> ExtractEncodingAsync(byte[] imageBytes);

    /// <summary>
    /// Computes Euclidean distance between two face encoding vectors.
    /// Lower distance = more similar. Threshold ~0.6 for match.
    /// </summary>
    double ComputeDistance(float[] encoding1, float[] encoding2);
}

public class FaceEncodingResult
{
    public bool Success { get; set; }
    public float[]? Encoding { get; set; }
    public double Confidence { get; set; }
    public string? ErrorMessage { get; set; }
    public int FaceCount { get; set; }
}
