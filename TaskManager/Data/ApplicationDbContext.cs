using Npgsql;
using TaskManager.Models;

namespace TaskManager.Data;

public class ApplicationDbContext(MyApplicationConfig config)
{
    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(config.DbConnectionString);
    }

}