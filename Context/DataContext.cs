using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;

public class DataContext : DbContext
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionString;
    public DataContext(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString("CloudSqlConnection");
    }
    //public IDbConnection CreateConnection => new NpgsqlConnection(_connectionString);
    public IDbConnection CreateConnection()
    {
        return new NpgsqlConnection(_connectionString);

    }
}