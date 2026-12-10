using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace QuizBuilder.Api.Data;

public static class DatabaseUpgrade
{
    private const string InitialMigration = "20261210194917_QuizBuilderInicial";

    public static async Task ApplyAsync(AppDbContext db)
    {
        await AdoptLegacySchemaAsync(db);
        await db.Database.MigrateAsync();
    }

    // El proyecto inicial creaba SQLite con EnsureCreated, sin historial de EF.
    private static async Task AdoptLegacySchemaAsync(AppDbContext db)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        var history = db.GetService<IHistoryRepository>();
        if (!await history.ExistsAsync())
        {
            var legacyTables = await db.Database.SqlQueryRaw<int>("""
                SELECT count(*) AS Value FROM sqlite_master WHERE type = 'table'
                AND name IN ('Branches','Users','Quizzes','Questions','Options','QuizSubmissions','QuizAnswers')
                """).SingleAsync();
            if (legacyTables == 7)
            {
                await db.Database.ExecuteSqlRawAsync(history.GetCreateIfNotExistsScript());
                await db.Database.ExecuteSqlRawAsync(history.GetInsertScript(new HistoryRow(InitialMigration, "10.0.0")));
            }
            else if (legacyTables != 0)
            {
                throw new InvalidOperationException("La base heredada está incompleta. Revisa la copia de seguridad antes de migrar.");
            }
        }
        await transaction.CommitAsync();
    }
}
