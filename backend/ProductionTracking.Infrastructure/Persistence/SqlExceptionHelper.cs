using Microsoft.Data.SqlClient;
using ProductionTracking.Domain.Exceptions;

namespace ProductionTracking.Infrastructure.Persistence;

internal static class SqlExceptionHelper
{
    public static void ThrowIfBusinessError(SqlException ex)
    {
        if (ex.Number is >= 51000 and <= 51999)
            throw new BusinessRuleException(ex.Message, ex);
    }
}
