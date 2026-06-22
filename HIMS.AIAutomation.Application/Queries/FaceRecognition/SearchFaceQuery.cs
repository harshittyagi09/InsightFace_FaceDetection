using MediatR;
using HIMS.AIAutomation.Application.DTO.FaceRecognition;
using HIMS.Shared.Responses;

namespace HIMS.AIAutomation.Application.Queries.FaceRecognition;

public class SearchFaceQuery : IRequest<ApiResponse<FaceSearchResponse>>
{
    public FaceSearchRequest Request { get; set; } = null!;
    public int BusinessLocationId { get; set; }
    public int QuarterId { get; set; }
    public Guid UserId { get; set; }
    public string UserIp { get; set; } = string.Empty;
    public string? CorrelationId { get; set; }
}
