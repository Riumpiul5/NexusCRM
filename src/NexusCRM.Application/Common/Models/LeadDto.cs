using NexusCRM.Domain.Enums;

namespace NexusCRM.Application.Common.Models;

public class LeadDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public LeadStatus Status { get; set; }
    public int Score { get; set; }
    public LeadRating Rating { get; set; }
    public decimal EstimatedValue { get; set; }
    public Guid? LeadSourceId { get; set; }
    public string? LeadSourceName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateLeadDto
{
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string? CompanyName { get; set; }
    public string? JobTitle { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public Guid? LeadSourceId { get; set; }
    public decimal EstimatedValue { get; set; }
    public string? Notes { get; set; }
}

public class UpdateLeadDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string? CompanyName { get; set; }
    public string? JobTitle { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public Guid? LeadSourceId { get; set; }
    public decimal EstimatedValue { get; set; }
    public LeadStatus Status { get; set; }
    public string? Notes { get; set; }
}