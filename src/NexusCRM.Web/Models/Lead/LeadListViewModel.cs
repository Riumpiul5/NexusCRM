using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;
using NexusCRM.Domain.Enums;

namespace NexusCRM.Web.Models.Lead;

public class LeadListViewModel
{
    public PagedResult<LeadDto> Data { get; set; } = new();
    public string? Search { get; set; }
    public LeadStatus? Status { get; set; }
    public List<LeadSourceDto> LeadSources { get; set; } = new();
}