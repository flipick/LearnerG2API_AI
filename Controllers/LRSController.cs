using System.Net;
using CLLearnLiteAPI.Models;
using CLLearnLiteAPI.Repositories;
using CLLearnLiteAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CLLearnLiteAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LRSController : ControllerBase
{
    private readonly ILoggerManager _logger;
    private readonly ILRSRepository _lRSRepository;

    public LRSController(ILoggerManager loggerManager, ILRSRepository lRSRepository)
    {
        _logger = loggerManager;
        _lRSRepository = lRSRepository;
    }

    [HttpPost("SendStatement")]
    public async Task<IActionResult> SendStatement([FromBody] SendStatementRequest oRequest)
    {
        try
        {
            bool isValid = oRequest.LearnerId > 0 ? true : false;
            if (!isValid)
            {
                ModelState.AddModelError("LearnerId", "Please provide valid learner id");
                var errors = ModelState.Where(e => e.Value.Errors.Count > 0)
                    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray());
                return BadRequest(new APIResponse<string>(HttpStatusCode.BadRequest, "Validation Error", errors, true));
            }
            var response = await _lRSRepository.SendStatement(oRequest);
            return Ok(new APIResponse<string>(response, "LRS result saved successfully."));
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("LRSController => SendStatement =>", ex);
            return StatusCode(StatusCodes.Status500InternalServerError,
            new { message = "Internal Server Error", detail = ex.Message });
        }
    }

    [HttpPost("GetLrsDetails")]
    public async Task<IActionResult> GetLrsDetails([FromBody] LrsDetailsRequest oRequest)
    {
        try
        {
            bool isValid = oRequest.LearnerId > 0 ? true : false;
            if (!isValid)
            {
                ModelState.AddModelError("LearnerId", "Please provide valid learner id");
                var errors = ModelState.Where(e => e.Value.Errors.Count > 0)
                    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray());
                return BadRequest(new APIResponse<string>(HttpStatusCode.BadRequest, "Validation Error", errors, true));
            }
            var response = await _lRSRepository.GetLrsDetails(oRequest);
            return Ok(new APIResponse<LrsDetail>(response, "LRS details get successfully."));
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("LRSController => GetLrsDetails =>", ex);
            return StatusCode(StatusCodes.Status500InternalServerError,
            new { message = "Internal Server Error", detail = ex.Message });
        }
    }

}