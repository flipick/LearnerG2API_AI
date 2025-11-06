using System.Data;
using CLLearnLiteAPI.Helpers;
using CLLearnLiteAPI.Models;
using CLLearnLiteAPI.Services;
using Dapper;

namespace CLLearnLiteAPI.Repositories;

public interface IChatRepository
{
    Task<QueryResponseModel> QueryRAG(QueryRequestModel oRequest);
    Task<int> AddAIAssistantResponse(AIAssistanceResponse objModel);
}

public class ChatRepository : IChatRepository
{
    private readonly ILoggerManager _logger;
    private readonly DataContext _dataContext;
    private readonly IConfiguration _configuration;
    private readonly RAGBotHelper _ragBotHelper;

    public ChatRepository(ILoggerManager logger, DataContext dataContext, IConfiguration configuration, RAGBotHelper ragBotHelper)
    {
        _logger = logger;
        _dataContext = dataContext;
        _configuration = configuration;
        _ragBotHelper = ragBotHelper;
    }

    public async Task<QueryResponseModel> QueryRAG(QueryRequestModel objModel)
    {
        var result = new QueryResponseModel();
        result.ErrorDetails = new CustomErrorDetails();
        try
        {
            objModel.Search = objModel.Search.Replace("\"", "'").Replace("“", "'").Replace("&#34;", "'").Replace("&quot;", "'");
            string question = objModel.Search;
            List<UserTagDetails> userTagDetails = new List<UserTagDetails>();
            if (objModel.Tags != null && objModel.Tags.Count > 0)
            {
                userTagDetails = new List<UserTagDetails>();
                objModel.Tags.ForEach((item) =>
                {
                    userTagDetails.Add(new UserTagDetails { RagBotTagId = Convert.ToInt32(item) });
                });
            }

            ChatCompletionsResponseRAG customGPTResponse = null;
            customGPTResponse = await _ragBotHelper.GetAnswerRAG(objModel.Search, objModel.CustomGptProjectId, userTagDetails, isRequiredTags: true, ConversationId: "");
            AIAssistanceResponse objAIAssistanceResponse = new AIAssistanceResponse();
            objAIAssistanceResponse.Question = objAIAssistanceResponse.AIQuery = objModel.Search;
            objAIAssistanceResponse.TenantId = objModel.TenantId;

            if (customGPTResponse.IsError)
            {
                result.IsError = true;
                result.ErrorDetails.Name = "RagBot Error";
                result.ErrorDetails.Reason = customGPTResponse.ErrorResponse;
                objAIAssistanceResponse.Answer = objAIAssistanceResponse.AIResponse = customGPTResponse.ErrorResponse;
                return result;
            }
            else
            {
                result.ConversationId = customGPTResponse.ConversationId;
                result.QueryResult = customGPTResponse.Choices[0].Message.Content.ToString();
                result.QueryResult = result.QueryResult.Replace("```xml", string.Empty).Replace("```", string.Empty).Replace("&", "and");
                objAIAssistanceResponse.Answer = objAIAssistanceResponse.AIResponse = customGPTResponse.Choices[0].Message.Content.ToString();
            }
            await AddAIAssistantResponse(objAIAssistanceResponse);
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("ChatRepository()->QueryRAG()->Error->", ex);
            result.IsError = true;
            result.ErrorDetails.Name = "RagBot Error";
            result.ErrorDetails.Reason = ex.Message; ;
        }
        return result;
    }
    
    public async Task<int> AddAIAssistantResponse(AIAssistanceResponse objModel)
    {
        int aiAssistantresponseId = 0;
        try
        {
            string logParams = $"TenantId:{objModel.TenantId}";
            _logger.LogInfo("ChatRepository:AddAIAssistantResponse:logParams: " + logParams);

            using (var con = _dataContext.CreateConnection())
            {
                DynamicParameters param = new DynamicParameters();
                param.Add("io_aiassistantresponseid", objModel.AIAssistantresponseId > 0 ? objModel.AIAssistantresponseId : null, DbType.Int32, ParameterDirection.InputOutput);
                param.Add("@p_tenantid", objModel.TenantId);
                if(!string.IsNullOrEmpty(objModel.Question)) param.Add("@p_question", objModel.Question);
                if(!string.IsNullOrEmpty(objModel.Answer)) param.Add("@p_answer", objModel.Answer);
                if(!string.IsNullOrEmpty(objModel.AIQuery)) param.Add("@p_aiquery", objModel.AIQuery);
                if(!string.IsNullOrEmpty(objModel.AIResponse)) param.Add("@p_airesponse", objModel.AIResponse);
                if(!string.IsNullOrEmpty(objModel.ConversationalId)) param.Add("@p_conversationalid", objModel.ConversationalId);
                param.Add("@p_flag", 1);
                await con.ExecuteAsync("p_aud_aiassistantresponse", param, commandType: CommandType.StoredProcedure);
                aiAssistantresponseId = param.Get<int>("io_aiassistantresponseid");
            }
        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("ChatRepository()->AddAIAssistantResponse()->Error->", ex);
        }
        return aiAssistantresponseId;
    }
}