using System.Collections.Generic;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AnasSert.Accounting.Infrastructure.Persistence
{
    public class DbExecutor : IDbExecutor
    {
        private readonly ApplicationDbContext _dbContext;

        public DbExecutor(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<T>> RawSqlQueryAsync<T>(string sql, params object[] parameters) where T : class
        {
            return await _dbContext.Database.SqlQueryRaw<T>(sql, parameters).ToListAsync();
        }

        public async Task<T?> RawSqlFirstOrDefaultAsync<T>(string sql, params object[] parameters) where T : class
        {
            var results = await _dbContext.Database.SqlQueryRaw<T>(sql, parameters).ToListAsync();
            return results.FirstOrDefault();
        }
    }
}
