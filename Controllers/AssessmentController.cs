using System.Collections;
using System.Net;
using CLLearnLiteAPI.Helpers;
using CLLearnLiteAPI.Models;
using CLLearnLiteAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CLLearnLiteAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = "Bearer,ApiKey")]
public class AssessmentController : ControllerBase
{
    private readonly ILoggerManager _logger;
    private readonly IAssessmentRepository _assessmentRepository;

    public AssessmentController(ILoggerManager logger, IAssessmentRepository assessmentRepository)
    {
        _logger = logger;
        _assessmentRepository = assessmentRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAssessments([FromQuery] AssessmentQueryRequest request)
    {
        if (!ModelState.IsValid)
        {
            return this.ValidationErrorResponse();
        }
        var Assessments = await _assessmentRepository.GetAssessments(request.LearnerId);
        return Ok(new APIResponse<IEnumerable<Assessment>>(Assessments, "Assessments retrieved successfully."));
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var assessment = await _assessmentRepository.GetAssessmentById(id);
        if (assessment == null)
            return NotFound(new APIResponse<string>("Assessment not found."));
        return Ok(new APIResponse<Assessment>(assessment, "Assessments retrieved successfully."));
    }

    [HttpGet("{assessmentId:int}/questions")]
    public async Task<IActionResult> GetAssessmentQuestions(int assessmentId)
    {
        var assessementQuestions = await _assessmentRepository.GetAssessmentQuestions(assessmentId);
        if (!assessementQuestions.Any())
            return NotFound(new APIResponse<IEnumerable<AssessementQuestions>>(null,"Assessment questions are not found."));

        return Ok(new APIResponse<IEnumerable<AssessementQuestions>>(assessementQuestions, "Assessment Questions retrieved successfully."));
    }

    [HttpPost("assessments/{assessmentId:int}/results")]
    public async Task<IActionResult> SaveStudentAssessmentResult([FromRoute] int assessmentId, [FromBody] StudentAssessmentResultRequest oRequest)
    {
        bool isValid = assessmentId > 0;
        if (!isValid)
        {
            ModelState.AddModelError("AssessmentId", "Please provide valid assessment id");
            return this.ValidationErrorResponse();
        }
        var response = await _assessmentRepository.StudentAssessmentResult(oRequest,assessmentId);
        return Ok(new APIResponse<string>(response, "Assessement result saved successfully."));
    }

    [HttpGet("{id:int}/ai-questions")]
    public async Task<IActionResult> GetAIAssessmentQuestions(int id)
    {        
        if (id<=0)
        {
            ModelState.AddModelError("AssessmentId", "Please provide valid assessment id");
            return this.ValidationErrorResponse();
        }
        var AssessementQuestions = await _assessmentRepository.GetAIAssessmentQuestions(id);
        if (AssessementQuestions.Any())
            return Ok(new APIResponse<IEnumerable<AIAssessementQuestions>>(AssessementQuestions, "Assessment Questions retrieved successfully."));
        else
            return NotFound(new APIResponse<IEnumerable<AIAssessementQuestions>>(AssessementQuestions, "Questions are not found."));
    }

    [HttpPost("SaveStudentAIAssessmentResult")]
    public async Task<IActionResult> SaveStudentAIAssessmentResult([FromBody] StudentAIAssessmentResultRequest oRequest)
    {
        bool isValid = oRequest.AssessmentId > 0;
        if (!isValid)
        {
            ModelState.AddModelError("AssessmentId", "Please provide valid assessment id");
            return this.ValidationErrorResponse();
        }
        var response = await _assessmentRepository.StudentAIAssessmentResult(oRequest);
        return Ok(new APIResponse<string>(response, "AI Assessement result saved successfully."));
    }

    [HttpGet("GetAdaptiveAssessmentNextQuestion")]
    public async Task<IActionResult> GetAdaptiveAssessmentNextQuestion(string AssessmentId, string LearnerId,string UserPaperSetId)
    {
        try
        {
            bool isValid = int.TryParse(AssessmentId, out int result);
            if (!isValid)
            {
                ModelState.AddModelError("AssessmentId", "Please provide valid assessment id");
                var errors = ModelState.Where(e => e.Value.Errors.Count > 0)
                    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray());
                return BadRequest(new APIResponse<IEnumerable<AssessementQuestions>>(HttpStatusCode.BadRequest, "Validation Error", errors, true));
            }
            var AssessementQuestions = await _assessmentRepository.GetAdaptiveAssessmentNextQuestion(AssessmentId, LearnerId,UserPaperSetId);
            return Ok(new APIResponse<IEnumerable<AssessementQuestions>>(AssessementQuestions, "Assessment Questions retrieved successfully."));
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("AssessmentController => GetAdaptiveAssessmentNextQuestion =>", ex);
            return StatusCode(StatusCodes.Status500InternalServerError,new {message="Internal server error",detail=ex.Message});
        }
    }

    [HttpGet("GetUserPaperSet")]
    public async Task<IActionResult> GetUserPaperSet(string UserPaperSetId)
    {
        try
        {
            bool isValid = int.TryParse(UserPaperSetId, out int result);
            if (!isValid)
            {
                ModelState.AddModelError("UserPaperSetId", "Please provide valid userPaperSet id");
                var errors = ModelState.Where(e => e.Value.Errors.Count > 0)
                    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray());
                return BadRequest(new APIResponse<AdaptiveAssessmentResult>(HttpStatusCode.BadRequest, "Validation Error", errors, true));
            }
            var oAssessmentResult = await _assessmentRepository.GetUserPaperSet(UserPaperSetId);
            return Ok(new APIResponse<AdaptiveAssessmentResult>(oAssessmentResult, "UserPaperSet details retrieved successfully."));
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("AssessmentController => UpdateUserPaperSet =>", ex);
            return StatusCode(StatusCodes.Status500InternalServerError,new {message="Internal server error",detail=ex.Message});
        }
    }
    
    [HttpGet("{assessmentId}/learners/{learnerId}/attempts")]
    public async Task<IActionResult> GetLearnerAssessmentAttempted(int AssessmentId, int LearnerId)
    {
        try
        {
            bool isValid = AssessmentId>0;
            if (!isValid)
            {
                ModelState.AddModelError("AssessmentId", "Please provide valid assessment id");
                var errors = ModelState.Where(e => e.Value.Errors.Count > 0)
                    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray());
                return BadRequest(new APIResponse<IEnumerable<AssessementQuestions>>(HttpStatusCode.BadRequest, "Validation Error", errors, true));
            }
            var oAssessmentAttempt = await _assessmentRepository.GetLearnerAssessmentAttempted(LearnerId, AssessmentId);
            return Ok(new APIResponse<AssessmentAttempt>(oAssessmentAttempt, "Assessment Questions retrieved successfully."));
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("AssessmentController => GetLearnerAssessmentAttempted =>", ex);
            return StatusCode(StatusCodes.Status500InternalServerError,new {message="Internal server error",detail=ex.Message});
        }
    }
}