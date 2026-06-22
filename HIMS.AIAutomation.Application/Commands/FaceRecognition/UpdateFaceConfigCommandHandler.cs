using MediatR;
using HIMS.AIAutomation.Application.Common.Interfaces;
using HIMS.Shared.Responses;

namespace HIMS.AIAutomation.Application.Commands.FaceRecognition;

public class UpdateFaceConfigCommandHandler : IRequestHandler<UpdateFaceConfigCommand, ApiResponse<bool>>
{
    private readonly IFaceRecognitionConfigRepository _configRepo;

    public UpdateFaceConfigCommandHandler(IFaceRecognitionConfigRepository configRepo)
        => _configRepo = configRepo;

    public async Task<ApiResponse<bool>> Handle(UpdateFaceConfigCommand command, CancellationToken ct)
    {
        var (message, isSuccess) = await _configRepo.UpsertConfigAsync(
            command.BusinessLocationId,
            command.Request.MatchThreshold,
            command.Request.MaxCandidates,
            command.Request.IsEnabled,
            command.UserId);
        return isSuccess ? ApiResponse<bool>.Success(true, message) : ApiResponse<bool>.Fail(message);
    }
}
