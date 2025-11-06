using System.Data;
using Dapper;

namespace CLLearnLiteAPI.Services;

public interface IAuthService
{
    UserMaster IsValidUserCredentials(string username, string password, string role);
    void UpdateLoginTime(string username);
    void AddAuditLog(int LearnerId,int TenantId,string Action);
}

public class AuthService : IAuthService
{
    private readonly ILoggerManager _logger;
    private readonly DataContext _dataContext;

    public AuthService(ILoggerManager logger, DataContext dataContext)
    {
        _logger = logger;
        _dataContext = dataContext;
    }
    public UserMaster IsValidUserCredentials(string username, string password, string role)
    {
        try
        {
            // string decryptedPassword=EncryptionHelper.Decrypt("pBLZCFErsK6u");
            string logParams = "username: " + username + "|password: " + password;
            _logger.LogInfo("[UsersRepository]|[IsValidUserCredentials]|logParams: " + logParams);
            string _password = string.Empty;

            try
            {
                _password = password;// EncryptionHelper.Encrypt(password);
            }
            catch { }
            using (var con = _dataContext.CreateConnection())
            {
                string query = "SELECT * FROM f_auth_learner(@p_email,@p_password)";


                con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@p_email", username);
                param.Add("@p_password", _password);
                var result = con.QueryFirstOrDefault<UserMaster>(
                    query,
                    param
                );
                if (result == null)
                    return null;
                return result;
            }
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException(
                "UsersRepository->IsValidUserCredentials()->Error->",
                ex
            );
            return null;
        }
    }

    public void UpdateLoginTime(string username)
    {
        try
        {
            // string decryptedPassword=EncryptionHelper.Decrypt("pBLZCFErsK6u");
            string logParams = "username: " + username;
            _logger.LogInfo("[UsersRepository]|[UpdateLoginTime]|logParams: " + logParams);
            string _password = string.Empty;


            using (var con = _dataContext.CreateConnection())
            {
                string query = "p_update_learnerlogintime";


                con.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@p_email", username);
                var result = con.ExecuteAsync(
                    query,
                    param,
                    commandType: CommandType.StoredProcedure
                );

            }
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException(
                "UsersRepository->UpdateLoginTime()->Error->",
                ex
            );
        }
    }
    
    public void AddAuditLog(int LearnerId,int TenantId,string Action)
    {
        try
        {
            // string decryptedPassword=EncryptionHelper.Decrypt("pBLZCFErsK6u");
            string logParams = "LearnerId: " + LearnerId+ " TenantId:"+TenantId;
            _logger.LogInfo("[UsersRepository]|[AddAuditLog]|logParams: " + logParams);
            string _password = string.Empty;

            
            using (var con = _dataContext.CreateConnection())
            {
                string query = string.Empty;
                if (Action.ToUpper() == "LOGIN") {
                    query = "INSERT INTO auditlogin(learnerid,logingdatetime,tenantid)";
                    query = $"{query} VALUES(@p_learnerid,NOW(),@p_tenantid)";
                }
                else {
                     query = "INSERT INTO auditlogin(learnerid,logoutdatetime,tenantid)";
                    query = $"{query} VALUES(@p_learnerid,NOW(),@p_tenantid)";
                }

                con.Open();
                DynamicParameters param = new DynamicParameters();
                
                param.Add("@p_learnerid", LearnerId);
                param.Add("@p_tenantid", TenantId);
                
                var result = con.ExecuteAsync(
                    query,
                    param
                );
               
            }
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException(
                "UsersRepository->AddAuditLog()->Error->",
                ex
            );
        }
    }
}