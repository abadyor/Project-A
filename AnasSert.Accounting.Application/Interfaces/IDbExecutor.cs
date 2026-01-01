using System.Collections.Generic;
using System.Threading.Tasks;

namespace AnasSert.Accounting.Application.Interfaces
{
    public interface IDbExecutor
    {
        Task<IReadOnlyList<T>> RawSqlQueryAsync<T>(string sql, params object[] parameters) where T : class;
        Task<T?> RawSqlFirstOrDefaultAsync<T>(string sql, params object[] parameters) where T : class;
    }
}
