using MediatR;
using HIMS.AIAutomation.Application.DTO.FaceRecognition;
using HIMS.AIAutomation.Application.Common.Interfaces;
using HIMS.AIAutomation.Domain.Constants;
using HIMS.Shared.Responses;

namespace HIMS.AIAutomation.Application.Queries.FaceRecognition;

public class GetFaceConfigQueryHandler : IRequestHandler<GetFaceConfigQuery, ApiResponse<FaceConfigDto>>
{
    private readonly IFaceRecognitionConfigRepository _configRepo;

    public GetFaceConfigQueryHandler(IFaceRecognitionConfigRepository configRepo)
        => _configRepo = configRepo;

    public async Task<ApiResponse<FaceConfigDto>> Handle(GetFaceConfigQuery query, CancellationToken ct)
    {
        var config = await _configRepo.GetConfigAsync(query.BusinessLocationId);
        return ApiResponse<FaceConfigDto>.Success(new FaceConfigDto
        {
            MatchThreshold = config?.MatchThreshold ?? FaceRecognitionConstants.DefaultMatchThreshold,
            MaxCandidates = config?.MaxCandidates ?? FaceRecognitionConstants.DefaultMaxCandidates,
            IsEnabled = config?.IsEnabled ?? true
        });
    }
}
