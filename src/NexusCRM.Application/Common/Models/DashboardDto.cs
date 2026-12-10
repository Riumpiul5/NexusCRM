namespace NexusCRM.Application.Common.Models;

public class DashboardDto
{
    public KpiDto Kpi { get; set; } = new();
    public List<ChartDataDto> RevenueTrend { get; set; } = new();
    public List<ChartDataDto> PipelineValue { get; set; } = new();
    public List<ChartDataDto> LeadsBySource { get; set; } = new();
}

public class KpiDto
{
    public decimal TotalRevenue { get; set; }
    public decimal PipelineValue { get; set; }
    public int TotalLeads { get; set; }
    public decimal WinRatePercent { get; set; } // 0 - 100
}

public class ChartDataDto
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
}