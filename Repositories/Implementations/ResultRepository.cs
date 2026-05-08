using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Multipage_elerning_platform_backend.Data;
using Multipage_elerning_platform_backend.Models;
using Multipage_elerning_platform_backend.Repositories.Interfaces;

namespace Multipage_elerning_platform_backend.Repositories.Implementations
{
    public class ResultRepository : IResultRepository
    {
        private readonly ApplicationDbContext _context;

        public ResultRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result> GetResultByIdAsync(int id)
        {
            return await _context.Results.FindAsync(id);
        }

        public async Task<IEnumerable<Result>> GetAllResultsAsync()
        {
            return await _context.Results.ToListAsync();
        }

        public async Task<Result> AddResultAsync(Result result)
        {
            await _context.Results.AddAsync(result);
            await _context.SaveChangesAsync();
            return result;
        }

        public async Task UpdateResultAsync(Result result)
        {
            _context.Results.Update(result);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteResultAsync(int id)
        {
            var result = await GetResultByIdAsync(id);
            if (result != null)
            {
                _context.Results.Remove(result);
                await _context.SaveChangesAsync();
            }
        }
    }
}