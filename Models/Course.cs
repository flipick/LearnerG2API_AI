
using System.ComponentModel.DataAnnotations;
using Microsoft.VisualBasic;

namespace CLLearnLiteAPI.Models;

public class Course
{
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Please provide courseName")]
    public string CourseName { get; set; }
    public string Duration { get; set; }
    public string Description { get; set; }
    public int CategoryId { get; set; }
    public int DifficultyLevelId { get; set; }
    public string CourseType { get; set; }
    public string CourseTypeUrl { get; set; }
    public string Tags { get; set; }
    public string TenantScope { get; set; }
    public int EnrollmentId { get; set; }
    public string Status { get; set; }
    public bool IsTrackLearnerProgess { get; set; }
    public bool IsTrackTimeSpent { get; set; }
    public bool IsTrackAssessmentScores { get; set; }
    public bool IsPackage { get; set; }
    public string CertificationSetting { get; set; }
    public string ThumbnailUrl { get; set; }
    public List<Tenant> CourseTenants { get; set; }
    public int Flag { get; set; }
    public string CompletionPercentage { get; set; }
    public string RowNum { get; set; }
    public string TotalRowCount { get; set; }
    public string FormattedExpirationDate{ get; set; }
    public DateTime ExpirationDate { get { return Convert.ToDateTime(FormattedExpirationDate); }   set{ FormattedExpirationDate = value!.ToString("dd-MMM-yyyy");} }
}

public class CourseUploadDto
{
    public IFormFile ThumbnailFile { get; set; }
    public string CourseJson { get; set; } = string.Empty;
}

public class TenantCourses
{
    public int CourseId { get; set; }
    public string CourseName { get; set; }
    public string AgentTagId { get; set; }
}
