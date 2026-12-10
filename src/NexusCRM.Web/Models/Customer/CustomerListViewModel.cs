using NexusCRM.Application.Common.Models;

namespace NexusCRM.Web.Models.Customer;

public class CustomerListViewModel
{
    public PagedResult<CustomerDto> Data { get; set; } = new();
    public string? Search { get; set; }
}