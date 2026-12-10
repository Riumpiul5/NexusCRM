namespace NexusCRM.Application.Common.Models;

public class SalesReportDto
{
    public string SalesName { get; set; } = string.Empty;
    public int TotalLeads { get; set; }
    public decimal OpenPipelineValue { get; set; }
    public int WonDealsCount { get; set; }
    public decimal WonRevenue { get; set; }
}