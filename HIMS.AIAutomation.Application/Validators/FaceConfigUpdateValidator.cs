using FluentValidation;
using HIMS.AIAutomation.Application.DTO.FaceRecognition;

namespace HIMS.AIAutomation.Application.Validators;

public class FaceConfigUpdateValidator : AbstractValidator<FaceConfigUpdateRequest>
{
    public FaceConfigUpdateValidator()
    {
        RuleFor(x => x.MatchThreshold).InclusiveBetween(0.1, 1.0)
            .WithMessage("Threshold must be between 0.1 and 1.0");
        RuleFor(x => x.MaxCandidates).InclusiveBetween(1, 50)
            .WithMessage("MaxCandidates must be between 1 and 50");
    }
}
