using System.Configuration;
using Microsoft.EntityFrameworkCore;

namespace WPF_TutorSearch.DataAccess;

public static class DatabaseInitializer
{
    public static string GetConnectionString()
    {
        var cs = ConfigurationManager.ConnectionStrings["TutorSearchDb"]?.ConnectionString;
        if (string.IsNullOrWhiteSpace(cs))
            throw new InvalidOperationException("Missing connection string 'TutorSearchDb' in App.config.");
        return cs;
    }

    public static async Task ApplyMigrationsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = new TutorSearchDbContext();
        await db.Database.MigrateAsync(cancellationToken);
    }
}
