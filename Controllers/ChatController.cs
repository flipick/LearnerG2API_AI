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
public class ChatController : ControllerBase
{
    private ILoggerManager _logger;

    private IChatRepository _chatRepository;
    private ITenantRepository _tenantRepository;
    private ICourseRepository _courseRepository;

    public ChatController(ILoggerManager loggerManager, IChatRepository chatRepository,
                          ITenantRepository tenantRepository, ICourseRepository courseRepository)
    {
        _logger = loggerManager;
        _chatRepository = chatRepository;
        _tenantRepository = tenantRepository;
        _courseRepository = courseRepository;
    }

    [HttpPost("QueryResponseBySource")]
    public async Task<APIResponse<QueryResponseModel>> QueryResponseBySource([FromBody] QueryRequestModel objModel)
    {
        _logger.LogInfo("[ChatController]|[QueryResponseBySource]|[Start] => QueryResponseBySource");
        try
        {
            if (objModel.TenantId <= 0)
            {
                ModelState.AddModelError("TenantId", "Please provide tenant id");
            }
            var _tenantData = await _tenantRepository.GetTenantById(objModel.TenantId);
            if (_tenantData == null || string.IsNullOrEmpty(_tenantData.AgentId))
            {
                ModelState.AddModelError("AgentId", "Agent not generated for provided tenant");
            }
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Where(e => e.Value.Errors.Count > 0).ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray());
                return new APIResponse<QueryResponseModel>(HttpStatusCode.BadRequest, "Validation Error", errors, true);
            }

            objModel.CustomGptProjectId = _tenantData.AgentId;
            objModel.Tags = new List<string>();
            try
            {
                var _tenantCourses = _courseRepository.GetLearnerTenantCourses(objModel.TenantId,objModel.LearnerId);
                if (_tenantCourses != null && _tenantCourses.Result != null && _tenantCourses.Result.Count > 0)
                {
                    foreach (var item in _tenantCourses.Result)
                    {
                        objModel.Tags.Add(item.AgentTagId);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogLocationWithException("ChatController => QueryResponseBySource: Get Tenant Tags =>", ex);
            }
            var result = await _chatRepository.QueryRAG(objModel);
            if (!result.IsError)
            {
                return new APIResponse<QueryResponseModel>(result, "Query response generated successfully.");
            }
            else
            {
                return new APIResponse<QueryResponseModel>(HttpStatusCode.InternalServerError, result.ErrorDetails.Reason, null);
            }
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("ChatController => QueryResponseBySource =>", ex);
            return new APIResponse<QueryResponseModel>(HttpStatusCode.InternalServerError, "An unexpected error occurred.", error: ex.Message);
        }
    }
}