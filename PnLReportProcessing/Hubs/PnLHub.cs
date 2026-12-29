using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace PnLReportProcessing.Hubs
{
    [Authorize]
    public class PnLHub : Hub
    {
    }
}
