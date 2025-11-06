using System.Net;
using CLLearnLiteAPI.Models;
using CLLearnLiteAPI.Repositories;
using CLLearnLiteAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CLLearnLiteAPI.Controllers;

[ApiController]
[Route("api")]
[Authorize(AuthenticationSchemes = "Bearer")]
public class LearnerDashboardController(ILoggerManager logger, ILearnerDashboardRepository dashboardRepository) : ControllerBase
{
    private readonly ILoggerManager _logger = logger;
    private readonly ILearnerDashboardRepository _dashboardRepository = dashboardRepository;

    [HttpGet("learners/{learnerId}/tenants/{tenantId}/dashboard")]
    public async Task<IActionResult> GetDashboardDetails(int learnerId, int tenantId)
    {
        try
        {
            if (learnerId <= 0)
            {
                return BadRequest(new APIResponse<DashboardDetails>(null, "Invalid learner id.", HttpStatusCode.BadRequest));
            }
            if (tenantId <= 0)
            {
                return BadRequest(new APIResponse<DashboardDetails>(null, "Invalid tenant id.", HttpStatusCode.BadRequest));
            }
            var response = await _dashboardRepository.GetDashboardDetails(learnerId, tenantId);
            if (response == null)
            {
                return NotFound(new APIResponse<DashboardDetails>(
                    null, "Dashboard not found.", HttpStatusCode.NotFound));
            }
            return Ok(new APIResponse<DashboardDetails>(response, "Dashboard details fetch successfully.", HttpStatusCode.OK));
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("DashboardController => GetDashboardDetails =>", ex);
            return StatusCode(StatusCodes.Status500InternalServerError,
           new APIResponse<DashboardDetails>(HttpStatusCode.InternalServerError, "An unexpected error occurred.", error: ex.Message));

        }
    }
}