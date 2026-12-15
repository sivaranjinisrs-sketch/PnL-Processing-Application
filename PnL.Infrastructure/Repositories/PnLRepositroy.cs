using Microsoft.EntityFrameworkCore;
using PnL.Application.DTO;
using PnL.Application.Interfaces;
using PnL.Domain.Entities;
using PnL.Infrastructure.Database;
namespace PnL.Infrastructure.Repositories
{
    public class PnLRepositroy : IPnLRepository
    {
        private readonly PnLDbContext _dbcontect;
        public PnLRepositroy(PnLDbContext dbContext)
        {
            _dbcontect = dbContext;
        }

        public async Task<PnLRecordsResponse> GetValidRecordsUsingPagination(int pageNumber, int pageSize)
        {
            var query = _dbcontect.PnLRecords.AsNoTracking().Where(x => x.ProcessingStatus == "Valid");
            PnLRecordsResponse result = new PnLRecordsResponse();
            result.PnLRecords = await query.OrderByDescending(x => x.RecordId).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            result.TotalCount = await query.CountAsync();
            return result;
        }

        public async Task<PnLRecordsResponse> GetExcludedRecordsUsingPagination(int pageNumber, int pageSize)
        {
            var query = _dbcontect.PnLRecords.AsNoTracking().Where(x => x.ProcessingStatus == "Excluded");
            PnLRecordsResponse result = new PnLRecordsResponse();
            result.PnLRecords = await query.OrderByDescending(x => x.RecordId).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            result.TotalCount = await query.CountAsync();
            return result;
        }

        public async Task<List<PnLRecord>> GetValidRecordsAsync()
        {
            return await _dbcontect.PnLRecords.Where(x => x.ProcessingStatus == "Valid").ToListAsync();
        }

        public async Task<List<PnLRecord>> GetExcludedRecordsAsync()
        {
            return await _dbcontect.PnLRecords.Where(x => x.ProcessingStatus == "Excluded").ToListAsync();
        }

        public async Task<int> GetTotalRecordsCountAsync()
        {
            return await _dbcontect.PnLRecords.CountAsync();
        }

        public async Task SaveRecordsAsync(List<PnLRecord> records)
        {
            await _dbcontect.PnLRecords.AddRangeAsync(records);
            await _dbcontect.SaveChangesAsync();
        }
    }

}
