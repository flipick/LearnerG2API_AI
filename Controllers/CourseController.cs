using System.Net;
using CLLearnLiteAPI.Models;
using CLLearnLiteAPI.Repositories;
using CLLearnLiteAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CLLearnLiteAPI.Controllers;

[ApiController]
[Route("api/[Controller]")]
[Authorize]
public class CourseController : ControllerBase
{
    private readonly ILoggerManager _logger;
    private readonly ICourseRepository _course;

    public CourseController(ILoggerManager logger, ICourseRepository course)
    {
        _logger = logger;
        _course = course;
    }

    [HttpGet("GetCourseById")]
    public async Task<APIResponse<Course>> GetCourseById(int CourseId)
    {
        _logger.LogInfo("[CourseController]|[GetCourseById]|[Start] => Get course by id.");
        try
        {
            if (CourseId == 0)
            {
                ModelState.AddModelError("CourseId", "Please provide course id");
                var errors = ModelState.Where(e => e.Value.Errors.Count > 0).ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray());
                return new APIResponse<Course>(HttpStatusCode.BadRequest, "Validation Error", errors, true);
            }
            var result = await _course.GetCourseById(CourseId);
            if (result == null)
            {
                return new APIResponse<Course>(HttpStatusCode.NotFound, "Course not found.");
            }
            return new APIResponse<Course>(result, "Course retrieved successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("CourseController => GetCourseById =>", ex);
            return new APIResponse<Course>(HttpStatusCode.InternalServerError, "An unexpected error occurred.", error: ex.Message);
        }
    }

    [HttpGet("GetCourses")]
    public async Task<APIResponse<List<Course>>> GetCourses(int TenantId, int LearnerId)
    {
        List<Course> lstCourses = new List<Course>();
        try
        {
            lstCourses = await _course.GetCourses(LearnerId, TenantId);
            return new APIResponse<List<Course>>(lstCourses, "Courses retrived successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("Course => GetCourses =>", ex);
            return new APIResponse<List<Course>>(HttpStatusCode.InternalServerError, "Internal server error: " + ex.Message);
        }
    }

    [HttpGet("GetCoursesByPackageId")]
    public async Task<APIResponse<List<Course>>> GetCoursesByPackageId(int PackageId)
    {
        List<Course> lstCourses = new List<Course>();
        try
        {
            lstCourses = await _course.GetCoursesByPackageId(PackageId);
            return new APIResponse<List<Course>>(lstCourses, "Courses retrived successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("Course => GetCoursesByPackageId =>", ex);
            return new APIResponse<List<Course>>(HttpStatusCode.InternalServerError, "Internal server error: " + ex.Message);
        }
    }
    [HttpPost("GetAllCourses")]
    public async Task<APIResponse<PagedResultDto<List<Course>>>> GetAllCourses([FromBody] GridFilter objFilter)
    {
        try
        {
            _logger.LogInfo("[CourseController]|[GetAllCourses]|[Start] => Get All Courses records.");
            string CourseId = string.Empty;
            if (objFilter == null)
            {
                ModelState.AddModelError("GridFilter", "Grid Filter object is null");
                var errors = ModelState.Where(e => e.Value.Errors.Count > 0).ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray());
                return new APIResponse<PagedResultDto<List<Course>>>(HttpStatusCode.BadRequest, "Grid filter object is null", errors, true);
            }
            if (objFilter != null && objFilter.Filter != null && objFilter.Filter.Count > 0)
            {
                var _filter = objFilter.Filter.Find(x => x.ColId.ToLower() == "courseid");
                if (_filter != null && !string.IsNullOrEmpty(_filter.Value)) { CourseId = _filter.Value; }
            }
            var result = await _course.GetAllCourses(CourseId, objFilter.PageIndex, objFilter.PageSize);
            if (result == null)
            {
                return new APIResponse<PagedResultDto<List<Course>>>(HttpStatusCode.NotFound, "No courses found.");
            }
            return new APIResponse<PagedResultDto<List<Course>>>(result, "Courses retrieved successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("CourseController => GetAllCourses =>", ex);
            return new APIResponse<PagedResultDto<List<Course>>>(HttpStatusCode.InternalServerError, "An unexpected error occurred.", error: ex.Message);
        }
    }
    
    [HttpGet("GetLearnerAchievements")]
    public async Task<IActionResult> GetLearnerAchievements(int TenantId,int LearnerId)
    {
        List<LrsDetail> lstCourses = new List<LrsDetail>();
        try
        {
            lstCourses = await _course.GetLearnerAchievements(TenantId, LearnerId);
            lstCourses = lstCourses.Count > 0 ? [.. lstCourses.DistinctBy(x => x.CourseName)] : lstCourses;
            return Ok(new APIResponse<List<LrsDetail>>(lstCourses, "Achievements retrived successfully."));
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("Course => GetLearnerAchievements =>", ex);
            return StatusCode(
            StatusCodes.Status500InternalServerError,new APIResponse<List<LrsDetail>>(HttpStatusCode.InternalServerError, "Internal server error: " + ex.Message));
        }
    }
}