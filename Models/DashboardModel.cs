namespace CLLearnLiteAPI.Models;

public class DashboardDetails
{
    public List<Course> Courses { get; set; }
    public IEnumerable<Assessment> Assessments{ get; set; }
}