using FluentValidation;
using HIMS.AIAutomation.Application.DTO.FaceRecognition;

namespace HIMS.AIAutomation.Application.Validators;

public class FaceEncodingUploadValidator : AbstractValidator<FaceEncodingUploadRequest>
{
    public FaceEncodingUploadValidator()
    {
        RuleFor(x => x.PatientId).GreaterThan(0).WithMessage("PatientId is required");
        RuleFor(x => x.ImageBase64).NotEmpty().WithMessage("Image data is required");
        RuleFor(x => x.ImageBase64).Must(BeValidBase64).When(x => !string.IsNullOrEmpty(x.ImageBase64))
            .WithMessage("Invalid Base64 image data");
    }

    private bool BeValidBase64(string base64)
    {
        try
        {
            Convert.FromBase64String(base64.Contains(',') ? base64.Split(',')[1] : base64);
            return true;
        }
        catch { return false; }
    }
}
