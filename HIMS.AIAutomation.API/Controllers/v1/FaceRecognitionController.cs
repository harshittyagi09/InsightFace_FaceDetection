using HIMS.AIAutomation.Application.Commands.FaceRecognition;
using HIMS.AIAutomation.Application.DTO.FaceRecognition;
using HIMS.AIAutomation.Application.Queries.FaceRecognition;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HIMS.AIAutomation.API.Controllers.v1;

/// <summary>
/// Face recognition endpoints for patient duplicate detection and identity verification
/// </summary>
public class FaceRecognitionController : BaseApiController
{
    private readonly IMediator _mediator;
    private readonly ILogger<FaceRecognitionController> _logger;

    public FaceRecognitionController(IMediator mediator, ILogger<FaceRecognitionController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Enroll a patient's face encoding for duplicate detection
    /// </summary>
    /// <param name="request">Face encoding upload request with patient ID and image</param>
    /// <returns>Face encoding response with encoding ID and confidence</returns>
    [HttpPost("enroll")]
    [ProducesResponseType(typeof(ApiResponse<FaceEncodingResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> EnrollFace([FromBody] FaceEncodingUploadRequest request)
    {
        try
        {
            var businessLocationId = GetBusinessLocationId();
            var quarterId = GetQuarterId();
            var userId = GetUserId();
            var userIp = GetClientIpAddress();

            if (businessLocationId == 0 || quarterId == 0)
                return BadRequest(ApiResponse<object>.Fail("Business Location ID and Quarter ID are required"));

            var command = new EnrollFaceCommand
            {
                Request = request,
                BusinessLocationId = businessLocationId,
                QuarterId = quarterId,
                UserId = userId,
                UserIp = userIp
            };

            var result = await _mediator.Send(command);

            return result.Status
                ? Ok(result)
                : BadRequest(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enrolling face for patient {PatientId}", request.PatientId);
            return StatusCode(500, ApiResponse<object>.Fail("An error occurred while enrolling face encoding"));
        }
    }

    /// <summary>
    /// Search for patients with similar facial features
    /// </summary>
    /// <param name="request">Face search request with image and optional exclusion</param>
    /// <returns>List of matched patients with similarity scores</returns>
    [HttpPost("search")]
    [ProducesResponseType(typeof(ApiResponse<FaceSearchResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SearchFace([FromBody] FaceSearchRequest request)
    {
        try
        {
            var businessLocationId = GetBusinessLocationId();
            var quarterId = GetQuarterId();
            var userId = GetUserId();
            var userIp = GetClientIpAddress();
            var correlationId = GetConnectionId();

            if (businessLocationId == 0 || quarterId == 0)
                return BadRequest(ApiResponse<object>.Fail("Business Location ID and Quarter ID are required"));

            var query = new SearchFaceQuery
            {
                Request = request,
                BusinessLocationId = businessLocationId,
                QuarterId = quarterId,
                UserId = userId,
                UserIp = userIp,
                CorrelationId = correlationId
            };

            var result = await _mediator.Send(query);

            return result.Status
                ? Ok(result)
                : BadRequest(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching for face matches");
            return StatusCode(500, ApiResponse<object>.Fail("An error occurred while searching for face matches"));
        }
    }

    /// <summary>
    /// Delete a patient's face encoding
    /// </summary>
    /// <param name="patientId">Patient ID</param>
    /// <returns>Success or failure response</returns>
    [HttpDelete("{patientId:long}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteFaceEncoding(long patientId)
    {
        try
        {
            var userId = GetUserId();

            var command = new DeleteFaceEncodingCommand
            {
                PatientId = patientId,
                UserId = userId
            };

            var result = await _mediator.Send(command);

            return result.Status
                ? Ok(result)
                : BadRequest(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting face encoding for patient {PatientId}", patientId);
            return StatusCode(500, ApiResponse<object>.Fail("An error occurred while deleting face encoding"));
        }
    }

    /// <summary>
    /// Get face recognition configuration for current business location
    /// </summary>
    /// <returns>Configuration with threshold, max candidates, and enabled status</returns>
    [HttpGet("config")]
    [ProducesResponseType(typeof(ApiResponse<FaceConfigDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetConfig()
    {
        try
        {
            var businessLocationId = GetBusinessLocationId();

            if (businessLocationId == 0)
                return BadRequest(ApiResponse<object>.Fail("Business Location ID is required"));

            var query = new GetFaceConfigQuery
            {
                BusinessLocationId = businessLocationId
            };

            var result = await _mediator.Send(query);

            return result.Status
                ? Ok(result)
                : BadRequest(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting face recognition config for location {LocationId}", GetBusinessLocationId());
            return StatusCode(500, ApiResponse<object>.Fail("An error occurred while retrieving configuration"));
        }
    }

    /// <summary>
    /// Update face recognition configuration for current business location
    /// </summary>
    /// <param name="request">Configuration update request</param>
    /// <returns>Success or failure response</returns>
    [HttpPut("config")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateConfig([FromBody] FaceConfigUpdateRequest request)
    {
        try
        {
            var businessLocationId = GetBusinessLocationId();
            var userId = GetUserId();

            if (businessLocationId == 0)
                return BadRequest(ApiResponse<object>.Fail("Business Location ID is required"));

            var command = new UpdateFaceConfigCommand
            {
                Request = request,
                BusinessLocationId = businessLocationId,
                UserId = userId
            };

            var result = await _mediator.Send(command);

            return result.Status
                ? Ok(result)
                : BadRequest(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating face recognition config for location {LocationId}", GetBusinessLocationId());
            return StatusCode(500, ApiResponse<object>.Fail("An error occurred while updating configuration"));
        }
    }
}
