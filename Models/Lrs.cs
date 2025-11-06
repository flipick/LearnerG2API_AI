using System.Text.Json.Serialization;

namespace CLLearnLiteAPI.Models;

public class LrsDetails
{
    [JsonPropertyName("lrsdetailsid")]
    public int LrsDetailsId { get; set; }
    [JsonPropertyName("lrsattemptid")]
    public int LrsAttemptId { get; set; }
    [JsonPropertyName("slidename")]
    public string SlideName { get; set; }
    [JsonPropertyName("coursename")]
    public string CourseName { get; set; }
    [JsonPropertyName("activityid")]
    public string ActivityId { get; set; }
    [JsonPropertyName("learnerid")]
    public int LearnerId { get; set; }
    [JsonPropertyName("firstname")]
    public string FirstName { get; set; }
    [JsonPropertyName("verbid")]
    public string VerbId { get; set; }
    [JsonPropertyName("type")]
    public string Type { get; set; }
}

public class LrsDetail
{
    public int LrsDetailsId { get; set; }
    public int LrsAttemptId { get; set; }
    public string? SlideName { get; set; }
    public string? CourseName { get; set; }
    public string? ActivityId { get; set; }
    public int LearnerId { get; set; }
    public string? FirstName { get; set; }
    public string? VerbId { get; set; }
    public string? Type { get; set; }
    public decimal CompletionPercentage { get; set; }
    public int CourseId { get; set; }
    public string? Thumbnailurl { get; set; }
}
public class LrsDetailsRequest
{
    public int TenantId { get; set; }
    public int CourseId { get; set; }
    public int LearnerId { get; set; }
    public string VerbId { get; set; }
    public string ActivityId { get; set; }
    public string Type { get; set; }
}


public class Account
    {
        public string homePage { get; set; }
        public string name { get; set; }
    }

    public class Actor
    {
        public string objectType { get; set; }
        public Account account { get; set; }
        public string name { get; set; }
    }

    public class Display
    {
        public string en { get; set; }
    }

    public class Verb
    {
        public string id { get; set; }
        public Display display { get; set; }
    }

    public class Result
    {
        public bool success { get; set; }
        public string response { get; set; }
        public string duration { get; set; }
        public score score { get; set; }
    }

    public class score
    {
        public string scaled { get; set; }
    }

    public class Category
    {
        public string id { get; set; }
        public string objectType { get; set; }
    }

    public class Name
    {
        public string en_US { get; set; }
    }

    public class Definition
    {
        public Name name { get; set; }
    }

    public class Parent
    {
        public string id { get; set; }
        public Definition definition { get; set; }
        public string objectType { get; set; }
    }

    public class ContextActivities
    {
        public List<Category> category { get; set; }
        public List<Category> grouping { get; set; }
        public List<Parent> parent { get; set; }
    }

    public class Context
    {
        public string registration { get; set; }
        public ContextActivities contextActivities { get; set; }
    }

    public class Account2
    {
        public string homePage { get; set; }
        public string name { get; set; }
    }

    public class Authority
    {
        public string objectType { get; set; }
        public Account2 account { get; set; }
        public string name { get; set; }
    }

    public class Name2
    {
        public string en_US { get; set; }
    }

    public class Description
    {
        //public string en_US { get; set; }
        public LanguageMap en_US { get; set; }
    }



    public class LanguageMap
    {
        public List<string> map;
    }


    public class Definition2
    {
        public Name2 name { get; set; }
        public Dictionary<string,string> description { get; set; }
        public string type { get; set; }
        public string correctResponsesPattern { get; set; }
        public string interactionType { get; set; }

    }

    public class Object
    {
        public string id { get; set; }
        public Definition2 definition { get; set; }
        public string objectType { get; set; }
    }
    
    public class XAPIStatement
    {
        public string id { get; set; }
        public Actor actor { get; set; }
        public Verb verb { get; set; }
        public Result result { get; set; }
        public Context context { get; set; }
        public DateTime timestamp { get; set; }
        public DateTime stored { get; set; }
        public Authority authority { get; set; }
        public string version { get; set; }
        public Object @object { get; set; }
    }

public class SendStatementRequest
{
    public int TenantId { get; set; }
    public int LearnerId { get; set; }
    public int CourseId { get; set; }
    public string CourseName{ get; set; }
    public string CourseType{ get; set; }
    public int SlideCount{ get; set; }
    public XAPIStatement Statement { get; set; }
}