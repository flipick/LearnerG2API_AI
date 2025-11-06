using System.ComponentModel.DataAnnotations;

namespace CLLearnLiteAPI.Models;

public class AssessmentQueryRequest
{
    [Range(minimum: 1, maximum: int.MaxValue, ErrorMessage = "LearnerId must be greater than 0.")]
    public int LearnerId { get; set; }
}

public class AssessmentByIdRequest
{
    [Range(minimum:1,maximum:int.MaxValue, ErrorMessage ="LearnerId must be greater than 0.")]
    public int LearnerId { get; set; }
}