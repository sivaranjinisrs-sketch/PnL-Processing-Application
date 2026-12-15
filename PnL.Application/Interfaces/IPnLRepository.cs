using PnL.Application.DTO;
using PnL.Domain.Entities;

namespace PnL.Application.Interfaces
{
    public interface IPnLRepository
    {
        Task<PnLRecordsResponse> GetValidRecordsUsingPagination(int pageNumber, int PageSize);
        Task<PnLRecordsResponse> GetExcludedRecordsUsingPagination(int pageNumber, int PageSize);
        Task<List<PnLRecord>> GetValidRecordsAsync();
        Task<List<PnLRecord>> GetExcludedRecordsAsync();
        Task<int> GetTotalRecordsCountAsync();
        Task SaveRecordsAsync(List<PnLRecord> records);

    }
}
