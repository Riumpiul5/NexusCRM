using NexusCRM.Domain.Enums;

namespace NexusCRM.Application.Common.Models;

public class OpportunityDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Guid PipelineStageId { get; set; }
    public decimal Amount { get; set; }
    public DateTime? ExpectedCloseDate { get; set; }
    public OpportunityStatus Status { get; set; }
}

public class KanbanColumnDto
{
    public Guid StageId { get; set; }
    public string StageName { get; set; } = string.Empty;
    public int Order { get; set; }
    public bool IsWon { get; set; }
    public bool IsLost { get; set; }
    public List<OpportunityDto> Opportunities { get; set; } = new();
    public decimal TotalValue => Opportunities.Sum(o => o.Amount);
}

public class CreateOpportunityDto
{
    public string Name { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public Guid PipelineStageId { get; set; }
    public decimal Amount { get; set; }
    public DateTime? ExpectedCloseDate { get; set; }
}

public class UpdateOpportunityDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime? ExpectedCloseDate { get; set; }
}