using System.Data;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using CLLearnLiteAPI.Models;
using CLLearnLiteAPI.Services;
using Dapper;
using Newtonsoft.Json;

namespace CLLearnLiteAPI.Helpers;

public class RAGBotHelper
{

    private readonly ILoggerManager _logger;
    private readonly IConfiguration _configuration;
    private readonly DataContext _dataContext;
    public string responseObject;

    public RAGBotHelper(ILoggerManager logger, IConfiguration configuration, DataContext dataContext)
    {
        _logger = logger;
        _configuration = configuration;
        _dataContext = dataContext;
    }

    // public async Task<CreateAgentResponse> CreateAgent(string AgentName, string Description)
    // {
    //     CreateAgentResponse customAIApiResponse = new CreateAgentResponse();
    //     try
    //     {
    //         var requestObject = new
    //         {
    //             name = AgentName,
    //             description = Description
    //         };
    //         // Send the request and capture the response               

    //         var httpClient = new HttpClient();
    //         //httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {key}");
    //         var requestJson = JsonConvert.SerializeObject(requestObject);
    //         _logger.LogInfo("CustomRAGBotAPIHelper->CreateAgent: Request: " + requestJson);
    //         var requestContent = new StringContent(requestJson, System.Text.Encoding.UTF8, "application/json");
    //         using (var request = new HttpRequestMessage(HttpMethod.Post, $"{_configuration["AppSettings:RagBotApiUrl"]}/api/agent/api/create/"))
    //         {
    //             request.Content = requestContent;
    //             request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    //             request.Headers.Authorization = new AuthenticationHeaderValue("Token", _configuration["AppSettings:RagBotApiKey"]);
    //             System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
    //             httpClient.Timeout = TimeSpan.FromMinutes(30);
    //             using (var responsee = await httpClient.SendAsync(request))
    //             {
    //                 _logger.LogInfo("CustomRAGBotAPIHelper->CreateAgent: Response: " + responsee.Content.ReadAsStringAsync().Result);

    //                 if (responsee.StatusCode == HttpStatusCode.Created)
    //                 {
    //                     responseObject = responsee.Content.ReadAsStringAsync().Result;
    //                     customAIApiResponse = System.Text.Json.JsonSerializer.Deserialize<CreateAgentResponse>(responseObject);
    //                     customAIApiResponse.IsError = false;
    //                 }
    //                 else
    //                 {
    //                     responseObject = responsee.Content.ReadAsStringAsync().Result;
    //                     customAIApiResponse.StatusCode = responsee.StatusCode;
    //                     customAIApiResponse.ErrorResponse = responseObject;
    //                     customAIApiResponse.IsError = true;

    //                 }
    //             }
    //         }

    //     }
    //     catch (Exception ex)
    //     {
    //         customAIApiResponse.IsError = true;
    //         _logger.LogLocationWithException("CustomRAGBotAPIHelper->CreateAgent()->Error->", ex);
    //     }
    //     return customAIApiResponse;
    // }
    // public async Task<CreateTagResponse> CreateTag(string tagName, string tagDescription)
    // {
    //     CreateTagResponse createTagResponse = new CreateTagResponse();
    //     try
    //     {
    //         var requestObject = new
    //         {
    //             name = tagName,
    //             description = string.IsNullOrWhiteSpace(tagDescription) ? tagName : tagDescription
    //         };
    //         // Send the request and capture the response               

    //         var httpClient = new HttpClient();
    //         //httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {key}");
    //         var requestJson = JsonConvert.SerializeObject(requestObject);
    //         _logger.LogInfo("CustomRAGBotAPIHelper->CreateAgent: Request: " + requestJson);
    //         var requestContent = new StringContent(requestJson, System.Text.Encoding.UTF8, "application/json");
    //         using (var request = new HttpRequestMessage(HttpMethod.Post, $"{_configuration["AppSettings:RagBotApiUrl"]}/api/agent/api/file_tags/"))
    //         {
    //             request.Content = requestContent;
    //             request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    //             request.Headers.Authorization = new AuthenticationHeaderValue("Token", _configuration["AppSettings:RagBotApiKey"]);
    //             System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
    //             httpClient.Timeout = TimeSpan.FromMinutes(30);
    //             using (var responsee = await httpClient.SendAsync(request))
    //             {
    //                 _logger.LogInfo("CustomRAGBotAPIHelper->CreateAgent: Response: " + responsee.Content.ReadAsStringAsync().Result);

    //                 if (responsee.StatusCode == HttpStatusCode.Created)
    //                 {
    //                     responseObject = responsee.Content.ReadAsStringAsync().Result;
    //                     createTagResponse = System.Text.Json.JsonSerializer.Deserialize<CreateTagResponse>(responseObject);
    //                     createTagResponse.IsError = false;
    //                 }
    //                 else
    //                 {
    //                     responseObject = responsee.Content.ReadAsStringAsync().Result;
    //                     createTagResponse.StatusCode = responsee.StatusCode;
    //                     createTagResponse.ErrorResponse = responseObject;
    //                     createTagResponse.IsError = true;

    //                 }
    //             }
    //         }
    //     }
    //     catch (Exception ex)
    //     {
    //         createTagResponse.IsError = true;
    //         _logger.LogLocationWithException("CustomRAGBotAPIHelper->CreateTag()->Error->", ex);
    //     }
    //     return createTagResponse;
    // }
    public async Task<HttpResponseMessage> UploadFile(string filePath, string AgentId, List<ProjectTags> tags)
    {
        try
        {
            
            _logger.LogInfo($"UploadFile->Params-> filePath:{filePath} | AgentId:{AgentId} | Tags:{JsonConvert.SerializeObject(tags)}");
            using (HttpClient httpClient = new HttpClient())
            {
                string apiUrl = $"{_configuration["AppSettings:RagBotApiUrl"]}/api/agent/api/{AgentId}/upload-file/";
                httpClient.DefaultRequestHeaders.Add("Authorization", $"Token {_configuration["AppSettings:RagBotApiKey"]}");
                using (var formContent = new MultipartFormDataContent())
                {
                    string pp = filePath.Replace(_configuration["AppSettings:ContentURL"], _configuration["AppSettings:ContentFolderPath"]).Replace("//", "\\");
                    var fileContent = new ByteArrayContent(File.ReadAllBytes(filePath.Replace(_configuration["AppSettings:ContentURL"], _configuration["AppSettings:ContentFolderPath"]).Replace("//", "\\")));
                    formContent.Add(fileContent, "files", Path.GetFileName(filePath));
                    formContent.Add(new StringContent("name"), Path.GetFileName(filePath));
                    formContent.Add(new StringContent("description"), "Upload File");
                    foreach (var tag in tags)
                    {
                        formContent.Add(new StringContent(tag.TagId.ToString()), "tags");
                    }
                    try
                    {
                        httpClient.Timeout = TimeSpan.FromMinutes(30);
                        HttpResponseMessage responsee = await httpClient.PostAsync(apiUrl, formContent);
                        if (responsee.StatusCode == HttpStatusCode.Created)
                        {
                            string responseObject = responsee.Content.ReadAsStringAsync().Result;
                            _logger.LogInfo($"UploadFile->Created-> {responseObject}");
                        }
                        else
                        {
                            string responseObject = responsee.Content.ReadAsStringAsync().Result;
                            _logger.LogInfo($"UploadFile->Error-> {responseObject}");
                        }
                        return responsee;
                    }
                    catch (HttpRequestException ex)
                    {
                        _logger.LogLocationWithException("RAGBotHelper->UploadFile()->Error", ex);
                        Console.WriteLine($"Request error: {ex.Message}");
                        throw;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("RAGBotHelper->UploadTextFile()->Error", ex);
            throw;
        }
    }
    public async Task<ChatCompletionsResponseRAG> GetAnswerRAG(string question, string projectId, List<UserTagDetails> userTagDetails = null, bool isRequiredTags = false, string ConversationId = "")
    {
        ChatCompletionsResponseRAG customAIApiResponse = new ChatCompletionsResponseRAG();
        try
        {
            // Ensure the question ends with a question mark
            if (!string.IsNullOrWhiteSpace(question) && !question.TrimEnd().EndsWith("?"))
            {
                question = question.Trim();
            }

            var conversationResponse = await CreateConversationRAG(projectId, ConversationId);
            if (!conversationResponse.IsError)
            {
                var httpClient = new HttpClient();
                var requestObject = new RagBotChatRequest
                {
                    message = question,
                    session_id = conversationResponse.Session.SessionId,
                    filter = new List<object>() // Initialize filter as empty list
                };
                // if (question.ToUpper() != "START")
                // {
                //     requestObject.request_format = "xml";
                // }
                // else
                // {
                    requestObject.request_format = "markdown";
                //}
                if (userTagDetails != null && userTagDetails.Count > 0 && isRequiredTags)
                {
                    ConditionalTagsConverter.IncludeTags = true;

                    var filterItem = new
                    {
                        agent_id = projectId, // If agent_id needs to be set dynamically, update this
                        tags =userTagDetails.Select(x => x.RagBotTagId.ToString()).ToArray()
                    };

                    requestObject.filter.Add(filterItem);
                }

                var options = new JsonSerializerOptions
                {

                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                };
                var settings = new JsonSerializerSettings
                {
                    StringEscapeHandling = StringEscapeHandling.Default

                };
                string requestJson = JsonConvert.SerializeObject(requestObject, settings);  //System.Text.Json.JsonSerializer.Serialize(requestObject, options);
                //requestJson = requestJson.Replace("u003C", "<").Replace("u003E", ">");
                _logger.LogInfo("CustomRAGBotAPIHelper->GetAnswerRAG: Request: " + requestJson);
                var requestContent = new StringContent(requestJson, System.Text.Encoding.UTF8, "application/json");

                using (var request = new HttpRequestMessage(HttpMethod.Post, $"{_configuration["AppSettings:RagBotApiUrl"]}/api/chat/chat/"))
                {
                    request.Content = requestContent;
                    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    request.Headers.Authorization = new AuthenticationHeaderValue("Token", _configuration["AppSettings:RagBotApiKey"]);
                    System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
                    httpClient.Timeout = TimeSpan.FromMinutes(30);

                    using (var responsee = await httpClient.SendAsync(request))
                    {
                        _logger.LogInfo("RAGBotAPIHelper->GetAnswerRAG: Response: " + responsee.Content.ReadAsStringAsync().Result);

                        if (responsee.StatusCode == HttpStatusCode.OK)
                        {
                            string responseObject = await responsee.Content.ReadAsStringAsync();
                            await LogQueryAndResponse(requestJson, responseObject, projectId);
                            customAIApiResponse = JsonConvert.DeserializeObject<ChatCompletionsResponseRAG>(responseObject);
                            customAIApiResponse.IsError = false;
                            customAIApiResponse.ConversationId = requestObject.session_id;
                        }
                        else
                        {
                            string responseObject = await responsee.Content.ReadAsStringAsync();
                            await LogQueryAndResponse(requestJson, responseObject, projectId);
                            customAIApiResponse.StatusCode = responsee.StatusCode;
                            customAIApiResponse.ErrorResponse = responseObject;
                            customAIApiResponse.IsError = true;
                        }
                    }
                }
            }
            else
            {
                throw new Exception("Unable to create custom GPT conversation.");
            }
        }
        catch (Exception ex)
        {
            customAIApiResponse.IsError = true;
            _logger.LogLocationWithException("RAGBotAPIHelper->GetAnswerRAG()->Error->", ex);
        }
        return customAIApiResponse;
    }
    private async Task<ConversationResponseRAG> CreateConversationRAG(string projectId, string conversationId)
    {
        ConversationResponseRAG conversationResponse = new ConversationResponseRAG();
        try
        {
            if (!string.IsNullOrEmpty(conversationId))
            {
                conversationResponse.Session = new SessionDetailsRAG();
                conversationResponse.Session.SessionId = conversationId;
                conversationResponse.IsError = false;
                return conversationResponse;
            }

            ConverstationRequestRAG requestObject = new ConverstationRequestRAG
            {
                agent_id = projectId,
                session_name = "Mentor Matrix"
            };

            // Send the request and capture the response
            var httpClient = new HttpClient();
            //httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {key}");
            var requestJson = JsonConvert.SerializeObject(requestObject);
            var requestContent = new StringContent(requestJson, System.Text.Encoding.UTF8, "application/json");
            using (var request = new HttpRequestMessage(HttpMethod.Post, $"{_configuration["AppSettings:RagBotApiUrl"]}/api/chat/create-session/"))
            {
                request.Content = requestContent;
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                request.Headers.Authorization = new AuthenticationHeaderValue("Token", _configuration["AppSettings:RagBotApiKey"]);
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
                httpClient.Timeout = TimeSpan.FromMinutes(30);
                using (var responsee = await httpClient.SendAsync(request))
                {
                    if (responsee.StatusCode == HttpStatusCode.Created)
                    {
                        responseObject = responsee.Content.ReadAsStringAsync().Result;

                        conversationResponse = JsonConvert.DeserializeObject<ConversationResponseRAG>(responseObject);
                        conversationResponse.IsError = false;
                    }
                    else
                    {
                        responseObject = responsee.Content.ReadAsStringAsync().Result;
                        conversationResponse.IsError = true;

                    }
                }
            }
        }
        catch (Exception ex)
        {
            conversationResponse.IsError = true;
            _logger.LogLocationWithException("RAGBotAPIHelper->CreateConversationRAG()->Error->", ex);
        }
        return conversationResponse;
    }
    public async Task<int> LogQueryAndResponse(string Query, string Response, string ProjectId)
    {
        using (var con = _dataContext.CreateConnection())
        {
            var param = new DynamicParameters();
            param.Add("p_flag", 1);
            param.Add("p_query", Query);
            param.Add("p_response", Response);
            param.Add("p_projectid", ProjectId);
            param.Add("io_logid", dbType: DbType.Int32, direction: ParameterDirection.InputOutput);

            await con.ExecuteAsync("p_aud_queryandresponselog", param);

            return param.Get<int>("io_logid");
        }
    }
    public async Task<HttpResponseMessage> UploadUrl(string Url, string AgentId, List<ProjectTags> tags)
    {
        try
        {
            _logger.LogInfo($"UploadUrl->Params-> Url:{Url} | AgentId:{AgentId} | Tags:{JsonConvert.SerializeObject(tags)}");

            using (HttpClient httpClient = new HttpClient())
            {
                string apiUrl = $"{_configuration["AppSettings:RagBotApiUrl"]}/api/agent/api/{AgentId}/upload-file/";
                httpClient.DefaultRequestHeaders.Add("Authorization", $"Token {_configuration["AppSettings:RagBotApiKey"]}");
                httpClient.Timeout = TimeSpan.FromMinutes(30);

                using (var formContent = new MultipartFormDataContent())
                {
                    formContent.Add(new StringContent(""), "name");
                    formContent.Add(new StringContent(Url), "urls");
                    formContent.Add(new StringContent(""), "description");

                    foreach (var tag in tags)
                    {
                        formContent.Add(new StringContent(tag.TagId.ToString()), "tags");
                    }

                    HttpResponseMessage response = await httpClient.PostAsync(apiUrl, formContent);

                    string responseObject = await response.Content.ReadAsStringAsync();

                    if (response.StatusCode == HttpStatusCode.Created)
                    {
                        _logger.LogInfo($"UploadUrl->Created-> {responseObject}");
                    }
                    else
                    {
                        _logger.LogInfo($"UploadUrl->Error-> {responseObject}");
                    }

                    return response;
                }
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogLocationWithException("RAGBotHelper->UploadUrl()->RequestError", ex);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("RAGBotHelper->UploadUrl()->Error", ex);
            throw;
        }
    }

}