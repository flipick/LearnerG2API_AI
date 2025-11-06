
using System.ComponentModel.DataAnnotations;
using Microsoft.VisualBasic;

namespace CLLearnLiteAPI.Models;

public class Tenant
{
    public int TenantId { get; set; }

    [Required(ErrorMessage = "Required Tenant Name")]
    public string TenantName { get; set; }
    public string AgentId { get; set; }
    public DateTime? TenantCreatedDate { get; set; }
    public bool IsSelected { get; set; }
    public int TotalRowCount { get; set; }
    public int Row { get; set; }
    public int Flag { get; set; }
    public int UserCount { get; set; }
    public int CourseCount { get; set; }
    public int AssessmentCount { get; set; }
}

public class TenantAgent
{
    [Required(ErrorMessage = "Please provide tenant id")]
    public int TenantId { get; set; }
    public string AgentId { get; set; }
}