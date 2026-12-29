using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PnL.Application.DTO;
using PnL.Application.Interfaces;
using PnL.Application.Services;
using PnL.Domain.Entities;
using PnL.Infrastructure.Messaging;
using System.Text;

namespace PnLReportProcessing.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/PnL")]
    public class PnLController : ControllerBase
    {
        private readonly IPnLService _pnlService;
        private readonly PnLMessagePublisher _publisher;


        public PnLController(IPnLService pnlService, PnLMessagePublisher publisher)
        {
            _pnlService = pnlService;
            _publisher = publisher;
        }


        [HttpGet("valid-records")]
        // Retrieves all PnL records that passed the business validation.
        // Valid records have a non-zero PnL amount (positive or negative).
        public async Task<IActionResult> GetValidRecords([FromQuery] string? sourceSystem, int pageNumber, int pageSize)
        {

            var records = await _pnlService.GetValidRecordsUsingPagination(pageNumber, pageSize);
            if (!string.IsNullOrWhiteSpace(sourceSystem))
            {
                records.PnLRecords = records.PnLRecords.Where(x => x.SourceSystem == sourceSystem).ToList();
                if (records == null || records.TotalCount == 0)
                {
                    return Ok(new
                    {
                        Success = true,
                        Message = "No valid PnL records found for the specified source system",
                    });
                }
            }
            return Ok(records);
        }

        [HttpGet("excluded-records")]
        // Retrieves records that were excluded during processing.
        // Records with zero PnL amount are excluded.
        public async Task<IActionResult> GetExcludedRecords([FromQuery] string? sourceSystem, int pageNumber, int pageSize)
        {
            var records = await _pnlService.GetExcludedRecordsUsingPagination(pageNumber, pageSize);
            if (!string.IsNullOrWhiteSpace(sourceSystem))
            {
                records.PnLRecords = records.PnLRecords.Where(x => x.SourceSystem == sourceSystem).ToList();
                if (records == null || records.TotalCount == 0)
                {
                    return Ok(new
                    {
                        Success = true,
                        Message = "No Excluded PnL records found for the specified source system",
                    });
                }
            }
            return Ok(records);
        }

        [HttpGet("summary")]
        // Returns the total number of records stored in the database.
        public async Task<IActionResult> GetSummary()
        {
            var total = await _pnlService.GetTotalRecordsCountAsync();
            return Ok(new { TotalRecords = total });
        }


        [HttpPost("start-of-day-feed")]
        // Upload CSV records and save in the DB
        public async Task<IActionResult> UploadCsv(IFormFile file)
        {
            // Check uploaded file
            if (file == null || file.Length == 0)
                return BadRequest("Please upload a valid CSV file.");

            // Check file extension
            if (!Path.GetExtension(file.FileName).Equals(".csv", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Only CSV files are allowed.");

            var rows = new List<PnLCSVRow>();
            // Read CSV file
            using var reader = new StreamReader(file.OpenReadStream());
            var header = reader.ReadLine();

            if (string.IsNullOrWhiteSpace(header))
            {
                return BadRequest(
                    "CSV file is empty. Please upload a CSV file with valid records.");
            }

            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }
                var columns = line.Split(',');
                if (columns.Length != 3) {
                    return BadRequest("Invalid CSV format. Missing Columns");
                }

                if (!int.TryParse(columns[1].Trim(), out int accountNumber))
                {
                    return BadRequest("Invalid Account Number. Please upload a CSV file with valid numeric values.");
                }

                if (!int.TryParse(columns[2].Trim(), out int pnlAmount))
                {
                    return BadRequest("Invalid PnL Amount. Please upload a CSV file with valid numeric values.");
                }


                rows.Add(new PnLCSVRow
                {
                    SourceSystem = columns[0].Trim(),
                    AccountNumber = accountNumber,
                    PnLAmount = pnlAmount
                });
            }
            // Check whether CSV contains data rows
            if (rows.Count == 0)
            {
                return BadRequest("CSV file contains no records.");
            }

            // Process records through Application service
            await _pnlService.ProcessRecordsAsync(rows, "File");

            return Ok(new
            {
                Message = "CSV processed successfully",
                TotalRecords = rows.Count,
                ValidRecords = rows.Count(x => x.PnLAmount != 0),
                ExcludedRecords = rows.Count(x => x.PnLAmount == 0)
            });
        }


        [HttpGet("download-report")]
        // Download all saved records from the DB based on reportType
        public async Task<IActionResult> DownloadPnLReport([FromQuery] string reportType)
        {
            if (string.IsNullOrWhiteSpace(reportType))
            {
                throw new ArgumentException("Report type is required");
            }
            List<PnLRecord> records;

            if (reportType.Equals("Valid", StringComparison.OrdinalIgnoreCase))
            {
                records = await _pnlService.GetValidRecordsAsync();
            }
            else if (reportType.Equals("Excluded", StringComparison.OrdinalIgnoreCase))
            {
                records = await _pnlService.GetExcludedRecordsAsync();
            }
            else
            {
                return BadRequest("Invalid report type. Use Valid or Excluded.");
            }

            var csv = new StringBuilder();

            csv.AppendLine("SourceSystem,AccountNumber,PnlAmount,ProcessingStatus,InputSource,ReceivedDate,ProcessedDate");

            foreach (var record in records)
            {
                csv.AppendLine(
                    $"{record.SourceSystem}," +
                    $"{record.AccountNumber}," +
                    $"{record.PnlAmount}," +
                    $"{record.ProcessingStatus}," +
                    $"{record.InputSource},"+
                    $"{record.ReceivedDateTime},"+
                    $"{record.ProcessedDateTime}"
                );
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());

            var fileName = $"{reportType}PnLReport_{DateTime.UtcNow:yyyyMMdd_HHmmss_fff}.csv";

            return File(bytes, "text/csv", fileName);
        }


        [HttpPost("realtime-feed")]
        // Publish Message to RabbitMQ 
        public async Task<IActionResult> PublishMessage([FromBody] PnLCSVRow request)
        {
            await _publisher.PublishAsync(request);
            return Ok("Message published successfully.");
        }
    }
}
