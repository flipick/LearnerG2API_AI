using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace CLLearnLiteAPI.Models;

public class QueryRequestModel
{
    public int TenantId { get; set; }

    [Required(ErrorMessage = "Prompt is required.")]
    [JsonPropertyName("search")]
    public string Search { get; set; }

    [JsonPropertyName("custom_gpt_projectid")]
    public string CustomGptProjectId { get; set; }

    [JsonPropertyName("tags")]
    public List<string> Tags { get; set; }   // explicitly mark as "tags"
    
    [JsonPropertyName("learnerId")]
    public int LearnerId { get; set; }
}

public class QueryResponseModel
{
    public bool IsError { get; set; }
    public string QueryResult { get; set; }
    public string ConversationId { get; set; }
    public CustomErrorDetails ErrorDetails { get; set; } = new CustomErrorDetails();
}

public class CustomErrorDetails
{
    public string Name { get; set; } = "Exception";
    public string Reason { get; set; }
}

public class AIAssistanceResponse
{
    public int AIAssistantresponseId { get; set; }
    public int TenantId { get; set; }
    public string Question { get; set; }
    public string Answer { get; set; }
    public string AIQuery { get; set; }
    public string AIResponse { get; set; }
    public string ConversationalId { get; set; }
    public DateTime CreateDate { get; set; }
}