
namespace PnL.Application.DTO
{
    public class PnLCSVRow
    {
        public string SourceSystem { get; set; } = string.Empty;
        public int AccountNumber { get; set; }
        public int PnLAmount { get; set; }
    }
}
