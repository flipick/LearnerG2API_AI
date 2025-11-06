

using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace CLLearnLiteAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class CloudUserMasterController: ControllerBase
{
    private readonly DataContext _dataContext;
    public CloudUserMasterController(DataContext dataContext)
    {
        _dataContext = dataContext;
    }
    [HttpPost("AddUser")]
    public async Task<IActionResult> AddUser(CloudUserMasterRequest oRequest)
    {
        string result = string.Empty;
        using var con = _dataContext.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("io_userid", oRequest.UserId, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
        parameters.Add("p_email", oRequest.Email, DbType.String);
        parameters.Add("p_firstname", oRequest.FirstName, DbType.String);
        parameters.Add("p_lastname", oRequest.LastName, DbType.String);
        parameters.Add("p_password", oRequest.Password, DbType.String);
        parameters.Add("p_flag", 1, DbType.Int32);
        await con.ExecuteAsync("P_AUD_UserMaster", parameters, commandType: CommandType.StoredProcedure);
        var UserPaperSetId = parameters.Get<int>("io_userid");
        return Ok("User added successfully");
    }

    [HttpPost("UpdateUser")]
    public async Task<IActionResult> UpdateUser(CloudUserMasterRequest oRequest)
    {
        string result = string.Empty;
        using var con = _dataContext.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("io_userid", oRequest.UserId, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
        parameters.Add("p_email", oRequest.Email, DbType.String);
        parameters.Add("p_firstname", oRequest.FirstName, DbType.String);
        parameters.Add("p_lastname", oRequest.LastName, DbType.String);
        parameters.Add("p_password", oRequest.Password, DbType.String);
        parameters.Add("p_flag", 2, DbType.Int32);
        await con.ExecuteAsync("P_AUD_UserMaster", parameters, commandType: CommandType.StoredProcedure);
        var UserPaperSetId = parameters.Get<int>("io_userid");
        return Ok("User updated successfully");
    }
    
    [HttpPost("DeleteUser")]
    public async Task<IActionResult> DeleteUser(int UserId)
    {
        string result = string.Empty;
        using var con = _dataContext.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("io_userid", UserId, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);        
        parameters.Add("p_email",null, DbType.String);
        parameters.Add("p_firstname", null, DbType.String);
        parameters.Add("p_lastname", null, DbType.String);
        parameters.Add("p_password", null, DbType.String);
        parameters.Add("p_flag", 3, DbType.Int32);        
        await con.ExecuteAsync("P_AUD_UserMaster", parameters, commandType: CommandType.StoredProcedure);
        var UserPaperSetId = parameters.Get<int>("io_userid");
        return Ok("User deleted successfully.");
    }
}