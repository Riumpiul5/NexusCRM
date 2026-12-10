namespace NexusCRM.Web.Models;

public class HomeViewModel
{
    public bool DatabaseConnected { get; set; }
    public int CompanyCount { get; set; }
    public int CustomerCount { get; set; }
    public int LeadCount { get; set; }
    public string EnvironmentName { get; set; } = string.Empty;
}