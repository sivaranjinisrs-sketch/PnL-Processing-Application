using System;
using System.Collections.Generic;
using System.Text;

namespace PnL.Domain.Entities
{
    public class ProcessedMessage
    {
        //public int Id { get; set; }
        public string MessageId { get; set; }
        public DateTime ProcessedDateTime { get; set; }
    }
}
