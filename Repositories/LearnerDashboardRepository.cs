using CLLearnLiteAPI.Models;

namespace CLLearnLiteAPI.Repositories;

public interface ILearnerDashboardRepository
{
    Task<DashboardDetails> GetDashboardDetails(int LearnerId, int TenantId);
}

public class LearnerDashboardRepository(IAssessmentRepository assessmentRepository, ICourseRepository courseRepository) : ILearnerDashboardRepository
{

    private readonly IAssessmentRepository _assessment = assessmentRepository;
    private readonly ICourseRepository _course = courseRepository;

    public async Task<DashboardDetails> GetDashboardDetails(int LearnerId, int TenantId)
    {
        DashboardDetails result = new DashboardDetails();

        result.Assessments = await _assessment.GetUserPaperSetAssessments(LearnerId);
        result.Courses = await _course.GetCourses(LearnerId, TenantId);

        return result;
    }
}