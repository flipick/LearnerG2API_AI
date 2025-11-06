using CLLearnLiteAPI.Models;
using Dapper;

namespace CLLearnLiteAPI.Repositories;

public interface ITenantRepository
{
    Task<Tenant> GetTenantById(int TenantId);
}

public class TenantRepository : ITenantRepository
{
    private readonly DataContext _dataContext;
    public TenantRepository(DataContext dataContext)
    {
        _dataContext = dataContext;
    }
    public async Task<Tenant> GetTenantById(int TenantId)
    {
        Tenant objTenant = new Tenant();
        using (var con = _dataContext.CreateConnection())
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@p_tenantid", TenantId);
            objTenant = await con.QueryFirstOrDefaultAsync<Tenant>("SELECT * FROM f_get_tenants(@p_tenantid)", param);
        }
        return objTenant;
    }
}