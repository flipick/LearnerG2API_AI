using System.Text;
using CLLearnLiteAPI.Models;
using CLLearnLiteAPI.Services;
using Dapper;

namespace CLLearnLiteAPI.Repositories;


public interface ICourseRepository
{
    Task<Course> GetCourseById(int courseId);
    Task<List<Course>> GetCourses(int learnerId, int tenantId);

    Task<List<Course>> GetCoursesByPackageId(int PackageId);
    Task<PagedResultDto<List<Course>>> GetAllCourses(string courseId, int pageIndex = 0, int pageSize = 0);
    Task<List<TenantCourses>> GetTenantCourses(int TenantId);
    Task<List<TenantCourses>> GetLearnerTenantCourses(int TenantId, int LearnerId);
    Task<List<LrsDetail>> GetLearnerAchievements(int TenantId, int LearnerId);
}
public class CourseRepository : ICourseRepository
{
    private readonly DataContext _dataContext;
    private readonly ILoggerManager _logger;
    private readonly IConfiguration _configuration;
    private readonly IGridDataHelperRepository _gridDataHelperRepository;
    private readonly ILRSRepository _lRSRepository;
    public CourseRepository(DataContext dataContext,
                            ILoggerManager loggerManager,
                            IConfiguration configuration,
                            IGridDataHelperRepository gridDataHelperRepository,
                            ILRSRepository lRSRepository)
    {
        _dataContext = dataContext;
        _logger = loggerManager;
        _configuration = configuration;
        _gridDataHelperRepository = gridDataHelperRepository;
        _lRSRepository = lRSRepository;
    }

    public async Task<Course> GetCourseById(int courseId)
    {
        Course objCourse = new Course();
        using (var con = _dataContext.CreateConnection())
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@p_courseid", courseId);
            objCourse = await con.QueryFirstOrDefaultAsync<Course>("SELECT * FROM f_get_courses(@p_courseid)", param);
            if (objCourse == null) return null;
            if (objCourse.CourseId > 0)
            {
                objCourse.CourseTenants = new List<Tenant>();
                var courseTenants = await con.QueryAsync<Tenant>("SELECT * FROM f_get_coursetenants(@p_courseid)", new { p_courseid = objCourse.CourseId });
                objCourse.CourseTenants = courseTenants.ToList();
            }
        }
        return objCourse;
    }
    public async Task<List<Course>> GetCourses(int learnerId, int tenantId)
    {
        var objResp = new List<Course>();
        using (var con = _dataContext.CreateConnection())
        {
            string query = "SELECT * FROM f_get_learnercourses(@p_learnerid,@p_tenantid,null,null)";
            DynamicParameters oParameters = new DynamicParameters();
            oParameters.Add("@p_tenantid", tenantId);
            oParameters.Add("@p_learnerid", learnerId);
            var result = await con.QueryAsync<Course>(query, oParameters);
            objResp = result.ToList();


            var lrsDetails = await _lRSRepository.GetLrsDetailsByLearnerId(tenantId, learnerId);
            if (lrsDetails.Count > 0)
            {
                foreach (var course in objResp)
                {
                    var objCourseLrsDetail = lrsDetails.Where(x => x.CourseId == course.CourseId).FirstOrDefault();
                    if (objCourseLrsDetail != null)
                    {
                        course.CompletionPercentage = "100";
                    }
                    else
                    {
                        course.CompletionPercentage = "0";
                    }
                }
            }
        }
        return objResp;
    }

    public async Task<List<Course>> GetCoursesByPackageId(int PackageId)
    {
        var objResp = new List<Course>();
        using (var con = _dataContext.CreateConnection())
        {
            string query = "SELECT * FROM f_get_courses_by_package(@p_packageid)";
            DynamicParameters oParameters = new DynamicParameters();
            oParameters.Add("@p_packageid", PackageId);
            var result = await con.QueryAsync<Course>(query, oParameters);
            objResp = result.ToList();
        }
        return objResp;
    }

    public async Task<PagedResultDto<List<Course>>> GetAllCourses(string courseId, int pageIndex = 0, int pageSize = 0)
    {
        var objResp = new PagedResultDto<List<Course>>();
        string logParams = "CourseId:" + courseId + "|PageIndex:" + pageIndex + "|PageSize:" + pageSize;
        _logger.LogInfo("[CourseRepository]|[GetAllCourses]|logParams: " + logParams);
        List<ColumnsDetails> lstColumnDetail = new List<ColumnsDetails>();
        List<FilterDetails> lstFilterDetail = new List<FilterDetails>();
        using (var con = _dataContext.CreateConnection())
        {
            var sql = new StringBuilder("SELECT * FROM f_get_courses(@p_courseid,@p_pageindex,@p_pagesize)");
            var paramList = new DynamicParameters();
            if (!string.IsNullOrEmpty(courseId)) { paramList.Add("p_courseid", courseId); } else { paramList.Add("p_courseid", null); }
            if (pageIndex > 0) { paramList.Add("p_pageindex", pageIndex); } else { paramList.Add("p_pageindex", null); }
            if (pageSize > 0) { paramList.Add("p_pagesize", pageSize); } else { paramList.Add("p_pagesize", null); }
            var result = await con.QueryAsync<Course>(sql.ToString(), paramList);
            if (result == null) return null;
            int count = 0;
            if (result.Count() > 0)
            {
                var elm = result.First();
                count = Convert.ToInt32(elm.TotalRowCount);
                lstColumnDetail = _gridDataHelperRepository.GetCourseColumnDetails();
                lstFilterDetail = _gridDataHelperRepository.GetCourseFilterDetails();
                foreach (var item in result)
                {
                    item.CourseTenants = new List<Tenant>();
                    if (item.CourseId > 0)
                    {
                        var courseTenants = await con.QueryAsync<Tenant>("SELECT * FROM f_get_coursetenants(@p_courseid)", new { p_courseid = item.CourseId });
                        item.CourseTenants = courseTenants.ToList();
                    }
                }
            }
            objResp = new PagedResultDto<List<Course>>(pageIndex, pageSize, count, result.ToList(), lstColumnDetail, lstFilterDetail);

        }
        return objResp;
    }

    public async Task<List<TenantCourses>> GetTenantCourses(int TenantId)
    {
        var objResp = new List<TenantCourses>();
        using (var con = _dataContext.CreateConnection())
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@p_tenantid", TenantId);
            var result = await con.QueryAsync<TenantCourses>("SELECT * FROM f_get_courses_by_tenant(@p_tenantid)", param);
            objResp = result.ToList();
        }
        return objResp;
    }

    public async Task<List<TenantCourses>> GetLearnerTenantCourses(int TenantId, int LearnerId)
    {
        var objResp = new List<TenantCourses>();
        using (var con = _dataContext.CreateConnection())
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@p_tenantid", TenantId);
            param.Add("@p_learnerid", LearnerId);
            var result = await con.QueryAsync<TenantCourses>("SELECT * FROM f_get_learnercourses_by_tenant(@p_tenantid,@p_learnerid)", param);
            objResp = result.ToList();
        }
        return objResp;
    }

    public async Task<List<LrsDetail>> GetLearnerAchievements(int TenantId, int LearnerId)
    {
        var objResp = new List<TenantCourses>();
        var lrsDetails = await _lRSRepository.GetLrsDetailsByLearnerId(TenantId, LearnerId);
        return lrsDetails;
    }
}