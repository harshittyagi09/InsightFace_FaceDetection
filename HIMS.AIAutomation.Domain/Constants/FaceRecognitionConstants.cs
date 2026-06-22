namespace HIMS.AIAutomation.Domain.Constants;

public static class FaceRecognitionConstants
{
    public const double DefaultMatchThreshold = 0.45; 
    public const int DefaultMaxCandidates = 10;
    public const int FaceEncodingDimensions = 512;  
    public const string NoFaceDetectedMessage = "No face detected in the provided image";
    public const string MultipleFacesMessage = "Multiple faces detected. Please provide a single-face image";
}
