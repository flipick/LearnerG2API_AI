using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace CLLearnLiteAPI.Models;

public class ConverstationRequestRAG
{
    public string agent_id { get; set; }
    public string session_name { get; set; }

}

public class ConversationResponseRAG
{
    [JsonProperty("message")]
    public string Message { get; set; }
    [JsonProperty("session")]
    public SessionDetailsRAG Session { get; set; }
    public bool IsError { get; set; }
}

public class SessionDetailsRAG
{
    [JsonProperty("session_name")]
    public string SessionName { get; set; }
    [JsonProperty("session_id")]
    public string SessionId { get; set; }

    [JsonProperty("created_at")]
    public string CreatedAt { get; set; }
    [JsonProperty("updated_at")]
    public string UpdatedAt { get; set; }
    [JsonProperty("agent_id")]
    public string ProjectId { get; set; }
    [JsonProperty("user_id")]
    public int UserId { get; set; }
}


public class ChatCompletionsResponseRAG
{
    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("object")]
    public string Object { get; set; }

    [JsonPropertyName("created")]
    public int Created { get; set; }

    [JsonPropertyName("model")]
    public string Model { get; set; }

    [JsonPropertyName("choices")]
    public List<RAGChatCompletionsChoiceResponse> Choices { get; set; }

    public string ErrorResponse { get; set; }
    public bool IsError { get; set; }

    [JsonProperty("is_answered")]
    public bool IsAnswered { get; set; }

    public HttpStatusCode StatusCode { get; set; }

    [JsonProperty("tags")]
    public List<Tag> Tags { get; set; }  // Deserialize tags properly

    [JsonProperty("references")]
    public List<string> References { get; set; }  // Deserialize references properly
    public string ConversationId { get; set; }
}


public class RAGChatCompletionsChoiceResponse
{
    [JsonPropertyName("index")]
    public int Index { get; set; }

    [JsonPropertyName("message")]
    public RAGChatCompletionsChoiceMessageResponse Message { get; set; }

    [JsonPropertyName("finish_reason")]
    public string FinishReason { get; set; }
}

public class RAGChatCompletionsChoiceMessageResponse
{
    [JsonPropertyName("role")]
    public string Role { get; set; }

    [JsonPropertyName("content")]
    public string Content { get; set; }
}

public class CreateAgentResponse
{
    [JsonPropertyName("agent_id")]
    public string AgentId { get; set; }

    [JsonPropertyName("agent_pk")]
    public int AgentPk { get; set; }

    [JsonPropertyName("error_files")]
    public List<string> ErrorFiles { get; set; }

    [JsonPropertyName("files_uploaded")]
    public int FilesUploaded { get; set; }

    [JsonPropertyName("live_status")]
    public bool LiveStatus { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; }

    [JsonPropertyName("not_supported_files")]
    public List<string> NotSupportedFiles { get; set; }

    public CreateAgentResponse()
    {
        ErrorFiles = new List<string>();
        NotSupportedFiles = new List<string>();
    }

    public bool IsError { get; set; }

    public string ErrorResponse { get; set; }

    public HttpStatusCode StatusCode { get; set; }
}


public class ProjectUpdatePromtResponse
{
    public string message { get; set; }
    public bool IsError { get; set; }
    public string ErrorResponse { get; set; }
    public HttpStatusCode StatusCode { get; set; }
}

public class CreateTagRequest
{
    public string TagName { get; set; }
    public string Title { get; set; }
    public string TagDescription { get; set; }
    public string ProjectId { get; set; }
    public int ClientId { get; set; }
}

public class CreateTagResponse
{
    [JsonPropertyName("message")]
    public string Message { get; set; }
    [JsonPropertyName("tag")]
    public Tag Tag { get; set; }

    public bool IsError { get; set; }

    public string ErrorResponse { get; set; }

    public HttpStatusCode StatusCode { get; set; }
}

public class Tag
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; }
}

public class ResponseTagModel
{
    [JsonProperty("file_tags")]
    public List<Tag> FileTags { get; set; }

    [JsonProperty("url_tags")]
    public List<Tag> UrlTags { get; set; }

    [JsonProperty("youtube_tags")]
    public List<Tag> YoutubeTags { get; set; }
}

public class RagBotChatRequest
{
    public string message { get; set; }
    public string session_id { get; set; }

    [System.Text.Json.Serialization.JsonConverter(typeof(ConditionalTagsConverter))]
    public string[] tags { get; set; }
    public List<object> filter { get; set; }
    public string request_format { get; set; }
}

public class ConditionalTagsConverter : System.Text.Json.Serialization.JsonConverter<string[]>
{
    // Condition flag, e.g., can be passed from external logic
    public static bool IncludeTags { get; set; } = false;

    public override string[] Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return System.Text.Json.JsonSerializer.Deserialize<string[]>(ref reader,options);
    }

    public override void Write(Utf8JsonWriter writer, string[] value, JsonSerializerOptions options)
    {
        if (IncludeTags)
        {
            System.Text.Json.JsonSerializer.Serialize(writer,value,options);            
        }
    }
}