using MediatR;
using HIMS.Shared.Responses;

namespace HIMS.AIAutomation.Application.Commands.FaceRecognition;

public class DeleteFaceEncodingCommand : IRequest<ApiResponse<bool>>
{
    public long PatientId { get; set; }
    public Guid UserId { get; set; }
}
