using System;
using System.Collections.Generic;
using System.Text;

namespace PnL.Application.Interfaces
{
    public interface IPnLNotificationService
    {
        Task NotifyPnLRecordsUpdatedAsync();
    }
}
