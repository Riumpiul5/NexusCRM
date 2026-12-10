using NexusCRM.Application.Common.Models;

namespace NexusCRM.Web.Models.Opportunity;

public class OpportunityKanbanViewModel
{
    public List<KanbanColumnDto> Board { get; set; } = new();
    public List<CustomerDto> Customers { get; set; } = new();
}