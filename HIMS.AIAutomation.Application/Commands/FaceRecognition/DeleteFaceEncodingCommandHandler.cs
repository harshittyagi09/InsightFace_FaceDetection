using MediatR;
using HIMS.AIAutomation.Application.Common.Interfaces;
using HIMS.Shared.Responses;

namespace HIMS.AIAutomation.Application.Commands.FaceRecognition;

public class DeleteFaceEncodingCommandHandler : IRequestHandler<DeleteFaceEncodingCommand, ApiResponse<bool>>
{
    private readonly IFaceEncodingRepository _repo;

    public DeleteFaceEncodingCommandHandler(IFaceEncodingRepository repo) => _repo = repo;

    public async Task<ApiResponse<bool>> Handle(DeleteFaceEncodingCommand command, CancellationToken ct)
    {
        var (message, isSuccess) = await _repo.DeleteEncodingAsync(command.PatientId, command.UserId);
        return isSuccess
            ? ApiResponse<bool>.Success(true, message)
            : ApiResponse<bool>.Fail(message);
    }
}
