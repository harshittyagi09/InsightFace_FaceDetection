using MediatR;
using HIMS.AIAutomation.Application.DTO.FaceRecognition;
using HIMS.Shared.Responses;

namespace HIMS.AIAutomation.Application.Commands.FaceRecognition;

public class EnrollFaceCommand : IRequest<ApiResponse<FaceEncodingResponse>>
{
    public FaceEncodingUploadRequest Request { get; set; } = null!;
    public int BusinessLocationId { get; set; }
    public int QuarterId { get; set; }
    public Guid UserId { get; set; }
    public string UserIp { get; set; } = string.Empty;
    public string ConnectionId { get; set; } = string.Empty;
}
