using MediatR;
using HIMS.AIAutomation.Application.DTO.FaceRecognition;
using HIMS.Shared.Responses;

namespace HIMS.AIAutomation.Application.Queries.FaceRecognition;

public class GetFaceConfigQuery : IRequest<ApiResponse<FaceConfigDto>>
{
    public int BusinessLocationId { get; set; }
}
