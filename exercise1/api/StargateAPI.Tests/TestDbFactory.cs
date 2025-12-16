using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;

namespace StargateAPI.StargateAPI.Tests;

public class TestDbFactory : IDisposable
{
    private readonly SqliteConnection _conn;

    public StargateContext Db { get; }

    public TestDbFactory()
    {
        _conn = new SqliteConnection("DataSource=:memory:");
        _conn.Open();

        using (var cmd = _conn.CreateCommand())
        {
            cmd.CommandText = "PRAGMA foreign_keys = ON;";
            cmd.ExecuteNonQuery();
        }

        var opts = new DbContextOptionsBuilder<StargateContext>()
            .UseSqlite(_conn)
            .EnableSensitiveDataLogging()
            .Options;

        Db = new StargateContext(opts);

        Db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Db.Dispose();
        _conn.Dispose();
    }
}
