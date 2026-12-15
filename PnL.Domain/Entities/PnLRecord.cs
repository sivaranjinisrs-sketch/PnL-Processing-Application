namespace PnL.Domain.Entities;

public class PnLRecord
{
    public long RecordId { get; set; }
    public string SourceSystem { get; set; } = string.Empty;
    public int AccountNumber { get; set; }
    public int PnlAmount { get; set; }
    public string? ProcessingStatus { get; set; }
    public string? ExclusionReason { get; set; }
    public string? FailureReason { get; set; }
    public string? InputSource { get; set; }
    public DateTime ReceivedDateTime { get; set; }
    public DateTime? ProcessedDateTime { get; set; }
}
