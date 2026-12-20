using PnL.Application.DTO;
using PnL.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PnL.Application.Interfaces
{
    public interface IPnLService
    {

        Task<PnLRecordsResponse> GetValidRecordsUsingPagination(int pageNumber, int PageSize);
        Task<PnLRecordsResponse> GetExcludedRecordsUsingPagination(int pageNumber, int PageSize);
        Task<List<PnLRecord>> GetValidRecordsAsync();
        Task<List<PnLRecord>> GetExcludedRecordsAsync();
        Task<int> GetTotalRecordsCountAsync();
        Task SaveRecordsAsync(List<PnLRecord> records);
        Task ProcessRecordsAsync(List<PnLCSVRow> rows, string inputSource,bool notify = true);
    }
}
