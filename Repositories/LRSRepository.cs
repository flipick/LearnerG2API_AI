using System.Data;
using CLLearnLiteAPI.Models;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace CLLearnLiteAPI.Repositories;

public interface ILRSRepository
{
    Task<LrsDetail> GetLrsDetails(LrsDetailsRequest oRequest);
    Task<string> SendStatement(SendStatementRequest oRequest);
    Task<List<LrsDetail>> GetLrsDetailsByLearnerId(int tenantId, int learnerid);
}

public class LRSRepository : ILRSRepository
{
    private readonly DataContext _dataContext;
    private readonly IConfiguration _configuration;

    public LRSRepository(DataContext dataContext)
    {
        _dataContext = dataContext;
    }
    public async Task<LrsDetail> GetLrsDetails(LrsDetailsRequest oRequest)
    {
        LrsDetail objLRSDetail = new LrsDetail();
        using (var con = _dataContext.CreateConnection())
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@p_tenantid", oRequest.TenantId);
            param.Add("@p_courseid", oRequest.CourseId);
            param.Add("@p_learnerid", oRequest.LearnerId);
            param.Add("@p_verbid", oRequest.VerbId);
            param.Add("@p_activityid", oRequest.ActivityId);
            objLRSDetail = await con.QueryFirstOrDefaultAsync<LrsDetail>("SELECT * FROM f_get_lrsdetails(@p_tenantid,@p_courseid,@p_learnerid,@p_verbid,@p_activityid,null)", param);
            if (objLRSDetail == null) return null;

            if (oRequest.Type.ToUpper() == "SCORM")
            {
                objLRSDetail.CompletionPercentage = 100;
            }
        }
        return objLRSDetail;
    }
    public async Task<List<LrsDetail>> GetLrsDetailsByLearnerId(int tenantId,int learnerid)
    {
        List<LrsDetail> objLRSDetails = new List<LrsDetail>();
        using (var con = _dataContext.CreateConnection())
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@p_tenantid", tenantId);            
            param.Add("@p_learnerid", learnerid);
            param.Add("@p_verbid", "experienced");            
            var result = await con.QueryAsync<LrsDetail>("SELECT * FROM f_get_lrsdetails(@p_tenantid,null,@p_learnerid,@p_verbid,null,null)", param);
            if (result == null) return null;
            objLRSDetails = result.ToList();    
            
        }
        return objLRSDetails;
    }
    public async Task<string> SendStatement(SendStatementRequest oRequest)
    {
        string result = string.Empty;
        using (var con = _dataContext.CreateConnection())
        {
            string verbid = oRequest.Statement.verb.id;
            verbid = verbid.Substring(verbid.LastIndexOf("/") + 1);
            DynamicParameters param = new DynamicParameters();
            param.Add("io_lrsattemptid", dbType: DbType.Int32, direction: ParameterDirection.InputOutput, value: 0);
            param.Add("p_tenantid", oRequest.TenantId);
            param.Add("p_courseid", oRequest.CourseId);
            param.Add("p_learnerid", oRequest.LearnerId);
            param.Add("p_verbid", verbid);
            param.Add("p_activityid", oRequest.Statement.@object.id);
            param.Add("p_parentid", oRequest.Statement.@object.id);
            param.Add("p_type", oRequest.CourseType);
            param.Add("p_timespentonslide", oRequest.Statement.result.duration);
            param.Add("p_slidecount", oRequest.SlideCount);
            if (!string.IsNullOrEmpty(oRequest.Statement.result.duration)) param.Add("@p_timespentonslide", oRequest.Statement.result.duration.ToLower().Replace("pt", ""));
            if (!string.IsNullOrEmpty(oRequest.Statement.result.duration)) param.Add("@p_slidename", oRequest.CourseName);
            await con.ExecuteAsync("p_insertlrsdata", param, commandType: CommandType.StoredProcedure);
            int lrsid = param.Get<int>("io_lrsattemptid");
            result = "Lrs post successfully";
        }
        return "";
    }
}