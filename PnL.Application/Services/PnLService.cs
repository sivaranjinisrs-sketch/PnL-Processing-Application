
using PnL.Application.DTO;
using PnL.Application.Interfaces;
using PnL.Domain.Entities;

namespace PnL.Application.Services
{
    public class PnLService : IPnLService
    {
        private readonly IPnLRepository _repository;
        private readonly IPnLNotificationService _notificationService;

        public PnLService(IPnLRepository repository, IPnLNotificationService notificationService)
        {
            _repository = repository;
            _notificationService = notificationService;
        }

        public Task<PnLRecordsResponse> GetValidRecordsUsingPagination(int pageNumber, int pageSize)
        {
            return _repository.GetValidRecordsUsingPagination(pageNumber,pageSize);
        }

        public Task<PnLRecordsResponse> GetExcludedRecordsUsingPagination(int pageNumber, int pageSize)
        {
            return _repository.GetExcludedRecordsUsingPagination(pageNumber, pageSize);
        }

        public Task<List<PnLRecord>> GetValidRecordsAsync()
        {
            return _repository.GetValidRecordsAsync();
        }

        public Task<List<PnLRecord>> GetExcludedRecordsAsync()
        {
            return _repository.GetExcludedRecordsAsync();
        }

        public Task<int> GetTotalRecordsCountAsync()
        {
            return _repository.GetTotalRecordsCountAsync();
        }

        public async Task SaveRecordsAsync(List<PnLRecord> records)
        {
            await _repository.SaveRecordsAsync(records);
        }

        public async Task ProcessRecordsAsync( List<PnLCSVRow> rows,string inputSource, bool notify = true)
        {
            var records = rows.Select(row => new PnLRecord
            {
                SourceSystem = row.SourceSystem,
                AccountNumber = row.AccountNumber,
                PnlAmount = row.PnLAmount,
                ProcessingStatus = row.PnLAmount == 0 ? "Excluded": "Valid",
                ExclusionReason = row.PnLAmount == 0 ? "PnL amount is zero"  : null,
                InputSource = inputSource,
                UserId = 1,
                ReceivedDateTime = DateTime.UtcNow,
                ProcessedDateTime = DateTime.UtcNow
            }).ToList();

            await _repository.SaveRecordsAsync(records);

            if (notify)
            {
                await _notificationService.NotifyPnLRecordsUpdatedAsync();
            }
        }
    }
}
