using MediatR;
using HIMS.AIAutomation.Application.DTO.FaceRecognition;
using HIMS.Shared.Responses;

namespace HIMS.AIAutomation.Application.Commands.FaceRecognition;

public class UpdateFaceConfigCommand : IRequest<ApiResponse<bool>>
{
    public FaceConfigUpdateRequest Request { get; set; } = null!;
    public int BusinessLocationId { get; set; }
    public Guid UserId { get; set; }
}
