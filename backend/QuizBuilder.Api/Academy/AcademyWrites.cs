using System.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using QuizBuilder.Api.Data;

namespace QuizBuilder.Api.Academy;

public sealed class AcademyWrites(AppDbContext db)
{
    public async Task<T> ExecuteAsync<T>(Func<Task<T>> action)
    {
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var result = await action();
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
            return result;
        }
        catch (Exception error) when (IsWriteConflict(error.GetBaseException()))
        {
            throw new AcademyFailure(409, "Otra solicitud registró un cambio. Actualiza el curso para consultar el resultado.");
        }
    }

    private static bool IsWriteConflict(Exception error) => error switch
    {
        SqliteException { SqliteErrorCode: 5 or 6 } => true,
        SqliteException { SqliteExtendedErrorCode: 1555 or 2067 } => true,
        _ => false
    };
}
