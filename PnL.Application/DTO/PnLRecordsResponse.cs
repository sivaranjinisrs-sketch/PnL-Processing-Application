using PnL.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PnL.Application.DTO
{
    public class PnLRecordsResponse
    {
        public List<PnLRecord> PnLRecords { get; set; }
        public int TotalCount { get; set; }
    }
}
