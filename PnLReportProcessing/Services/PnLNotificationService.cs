using PnL.Application.Interfaces;
using PnLReportProcessing.Hubs;
using Microsoft.AspNetCore.SignalR;


namespace PnLReportProcessing.Services
{
    public class PnLNotificationService : IPnLNotificationService
    {
        private readonly IHubContext<PnLHub> _hubContext;

        public PnLNotificationService(IHubContext<PnLHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task NotifyPnLRecordsUpdatedAsync()
        {
            await _hubContext.Clients.All.SendAsync( "PnLRecordsUpdated");
        }
    }
}
