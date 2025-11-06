using System.ComponentModel.DataAnnotations;


namespace CLLearnLiteAPI.Models;

public class Assessment
{
    public int AssessmentId { get; set; }

    [Required(ErrorMessage = "Please provide assessment title")]
    public string AssessmentTitle { get; set; }
    public int AssessmentTypeId { get; set; }
    public string AssessmentType { get; set; }
    public string Description { get; set; }
    public string TenantScope { get; set; }
    public List<Tenant> AssessmentTenants { get; set; }
    public int TimeLimitInMinutes { get; set; }
    public int AttemptsAllowed { get; set; }
    public decimal PassingScore { get; set; }
    public int NoOfQuestions { get; set; }
    public string Status { get; set; }
    public int Flag { get; set; }
    public string Row { get; set; }
    public string TotalRowCount { get; set; }
    public decimal BestScore { get; set; }
    public string AiAssessmentUrl { get; set; }
    public string Attempted { get; set; }
    public string FormattedExpirationDate{ get; set; }
    public DateTime ExpirationDate { get { return Convert.ToDateTime(FormattedExpirationDate); }   set{ FormattedExpirationDate = value!.ToString("dd-MMM-yyyy");} }
}

public class AssessementQuestions
{
    public int QuestionId { get; set; }
    public int AssessmentId { get; set; }
    public string AssessmentTitle { get; set; }
    public int QuestionTypeId { get; set; }
    public string QuestionTypeName { get; set; }
    public string QuestionText { get; set; }
    public string A { get; set; }
    public string B { get; set; }
    public string C { get; set; }
    public string D { get; set; }
    public string E { get; set; }
    public string F { get; set; }
    public bool IsCorrect { get; set; }
    public string Answer { get; set; }
    public string Description { get; set; }
    public decimal Points { get; set; }
    public string Explanation { get; set; }

}

public class AIAssessementQuestions
{
    public int AiquestionId { get; set; }
    public int AssessmentId { get; set; }
    public int NoOfQuestions { get; set; }
    public string AssessmentTitle { get; set; }
    public string Question { get; set; }  
}

public class StudentAssessmentResultRequest
{
    [Required(ErrorMessage ="Please prove papersetno.")]
    public int PaperSetNo { get; set; }
    [Required(ErrorMessage = "Please provide total correct.")]    
    public int TotalCorrect { get; set; }
    [Required(ErrorMessage = "Please provide learnerid.")]
    [Range(1,int.MaxValue,ErrorMessage ="LearnerId should be greater than 0.")]
    public int LearnerId { get; set; }
    [Required(ErrorMessage = "Please provide learnerid.")]    
    public int TotalWrong { get; set; }
    [Required(ErrorMessage = "Please provide total skipped.")]
    public int TotalSkipped { get; set; }
    [Required(ErrorMessage = "Please provide total marks.")]
    public int TotalMarks { get; set; }
    [Required(ErrorMessage = "Please provide total scored marks.")]
    public decimal TotalScoredMarks { get; set; }
    [Required(ErrorMessage = "Please provide score percentage.")]
    public decimal ScorePercentage { get; set; }
    [Required(ErrorMessage = "Please provide scored percentage.")]
    public decimal ScoredPercentage { get; set; }   // numeric(18,2)
    public int BackupTotalCorrect { get; set; }
    public int BackupTotalWrong { get; set; }
    public int BackupTotalScoredMarks { get; set; }
    public int BackupScorePercentage { get; set; }
    public string ElapsedTime { get; set; }
    public string IsPartial { get; set; }
    public string MeetingId { get; set; }
    public string TestPostedFrom { get; set; }
    public string TestZipUrl { get; set; }
    public int PaperSetPackageId { get; set; }
    public string IsImported { get; set; }
    public int CompletedLrsAttemptId { get; set; }
    [Required(ErrorMessage = "Please provide questions result list.")]
    [MinLength(1, ErrorMessage = "At least one question result is required.")]
    public List<AssessmentQuestionResult> QuestionsRusultList { get; set; }
    public int UserPaperSetId{ get; set; }
}


public class AssessmentQuestionResult
{    
    public int QuestionId { get; set; }
    public string UserAnswer { get; set; }
    public string QuestionStatus { get; set; }
    public string Action { get; set; }
    public int TimeTaken { get; set; }
    public string ShuffleSequence { get; set; }
    public string NewAnswer { get; set; }
    public decimal ScoredMarks { get; set; }
}


public class UserPaperSet
{
    public int UserPaperSetId { get; set; }          // userpapersetid integer
    public int PaperSetNo { get; set; }              // papersetno integer
    public int LearnerId { get; set; }               // learnerid integer
    public DateTime SubmitDateTime { get; set; }     // submitdatetime date
    public int TotalCorrect { get; set; }            // totalcorrect integer
    public int TotalWrong { get; set; }              // totalwrong integer
    public int TotalSkipped { get; set; }            // totalskipped integer
    public int TotalMarks { get; set; }              // totalmarks integer
    public decimal TotalScoredMarks { get; set; }    // totalscoredmarks numeric
    public decimal ScorePercentage { get; set; }     // scorepercentage numeric
    public int AssessmentId { get; set; }            // assessmentid integer
    public string ElapsedTime { get; set; }          // elapsedtime character varying
    public string IsPartial { get; set; }            // ispartial character varying
    public string TestZipUrl { get; set; }           // testzipurl character varying
    public int PaperSetPackageId { get; set; }       // papersetpackageid integer
    public string IsImported { get; set; }           // isimported character varying
    public int CompletedLrsAttemptId { get; set; }   // completedlrsattemptid integer
    public string AssessmentTitle { get; set; }
}

public class StudentAIAssessmentResultRequest
{
    public int LearnerId { get; set; }
    public int AssessmentId { get; set; }
    public List<AIAssessmentScore> AIAssessmentScores{ get; set; }
}

public class AIAssessmentScore
{
    public int QuestionId { get; set; }
    public decimal Score { get; set; }
}

public class AdaptiveAssessmentResult
{
    public int TotalCorrect { get; set; }    
    public int TotalWrong { get; set; }
    public int TotalSkipped { get; set; }
    public int TotalMarks { get; set; }
    public decimal TotalScoredMarks { get; set; }
    public decimal ScorePercentage { get; set; }
}
public class AssessmentAttempt
{
    public string AssessmentTitle { get; set; }
    public int AssessmentId { get; set; }
    public int Attempted{ get; set; }
}

