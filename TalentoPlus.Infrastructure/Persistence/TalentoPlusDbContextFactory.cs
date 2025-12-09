using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TalentoPlus.Infrastructure.Persistence;

public class TalentoPlusDbContextFactory : IDesignTimeDbContextFactory<TalentoPlusDbContext>
{
    public TalentoPlusDbContext CreateDbContext(string[] args)
    {
        var dbHost = Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost";
        var dbPortRaw = Environment.GetEnvironmentVariable("DB_PORT");
        var dbPort = int.TryParse(dbPortRaw, out var p) ? p : 3306;
        var dbName = Environment.GetEnvironmentVariable("DB_NAME") ?? "defaultdb";
        var dbUser = Environment.GetEnvironmentVariable("DB_USER") ?? "root";
        var dbPass = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "root";

        var conn =
            $"Server={dbHost};Port={dbPort};Database={dbName};User={dbUser};Password={dbPass};" +
            $"SslMode=Required;AllowPublicKeyRetrieval=True;";

        var optionsBuilder = new DbContextOptionsBuilder<TalentoPlusDbContext>();
        optionsBuilder.UseMySql(
            conn,
            new MySqlServerVersion(new Version(8, 0, 36)),
            opt => opt.EnableRetryOnFailure()
        );

        return new TalentoPlusDbContext(optionsBuilder.Options);
    }
}