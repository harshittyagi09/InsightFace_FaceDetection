using FluentValidation;
using HIMS.AIAutomation.Application.DTO.FaceRecognition;

namespace HIMS.AIAutomation.Application.Validators;

public class FaceSearchValidator : AbstractValidator<FaceSearchRequest>
{
    public FaceSearchValidator()
    {
        RuleFor(x => x.ImageBase64).NotEmpty().WithMessage("Image data is required for face search");
    }
}
