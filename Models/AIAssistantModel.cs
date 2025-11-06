using System.Xml.Serialization;

namespace CLLearnLiteAPI.Models;

public class ProjectTags
{
    public int TagDetailsId { get; set; }
    public string TagId { get; set; }
    public string TagName { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string ProjectId { get; set; }
    public int ClientId { get; set; }
    public bool IsSelected { get; set; }
    public string ErrorResponse { get; set; }
    public int SuperVisorAgentsId { get; set; }
    public string AgentName { get; set; }
    public string AgentId { get; set; }
    public int IsDefault { get; set; }
    public int Sequence { get; set; }
    public string SuperVisorId { get; set; }
}

public class AIAssessmentQuetionRequest
{
    public int AssessmentId { get; set; }
    public string AgentId { get; set; }
    public string TagId { get; set; }
    public string TagName { get; set; }
    public int NoOfQuestions { get; set; }
}

[XmlRoot("Questions")]
public class AIAssessmentQuetionResponse
{
    [XmlElement("Question")]
    public List<string> Questions { get; set; }
}
public class UserTagDetails
{
    public string TagName { get; set; }
    public int RagBotTagId { get; set; }
}
public class UserAgentDetails
{
    public string AgentName { get; set; }
    public string AgentId { get; set; }
}

public class AIAssessmentQuestionDto
{
    public int AIQuestionid { get; set; }
    public int AssessmentId { get; set; }
    public int NoOfQuestions { get; set; }
    public string Question { get; set; }
    public string AssessmentTitle { get; set; }
}


public class AIAssessmentQuestionRequest
{
    public int AssessmentId { get; set; }
    public List<AIAssessmentQuestionDto> Questions { get; set; } = new List<AIAssessmentQuestionDto>();
}

public class AIQuestion
{
    public int AIQuestionid { get; set; }
    public int AssessmentId { get; set; }
    public int NoOfQuestions { get; set; }
    public string Question { get; set; }
    public string AssessmentTitle { get; set; }
}

public class ErrorResponse
{
    public List<string> Name { get; set; }
}