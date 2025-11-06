using System.Data;
using System.Reflection.Metadata.Ecma335;
using CLLearnLiteAPI.Models;
using CLLearnLiteAPI.Services;
using Dapper;

public interface IAssessmentRepository
{
    Task<IEnumerable<Assessment>> GetAssessments(int learnerId = 0);
    Task<IEnumerable<AssessementQuestions>> GetAssessmentQuestions(int assessmentId);
    Task<string> StudentAssessmentResult(StudentAssessmentResultRequest oRequest, int assessmentId);
    Task<IEnumerable<AIAssessementQuestions>> GetAIAssessmentQuestions(int assessmentId);
    Task<Assessment> GetAssessmentById(int assessmentId);
    Task<IEnumerable<Assessment>> GetUserPaperSetAssessments(int learnerId = 0);
    Task<string> StudentAIAssessmentResult(StudentAIAssessmentResultRequest oRequest);
    Task<IEnumerable<AssessementQuestions>> GetAdaptiveAssessmentNextQuestion(string assessmentId, string learnerId, string userPaperSetId);
    Task<AdaptiveAssessmentResult> GetUserPaperSet(string userPaperSetId);
    Task<AssessmentAttempt> GetLearnerAssessmentAttempted(int learnerId, int assessmentId);
}

public class AssessmentRepository : IAssessmentRepository
{
    private readonly ILoggerManager _logger;
    private readonly DataContext _dataContext;

    public AssessmentRepository(ILoggerManager logger, DataContext dataContext)
    {
        _logger = logger;
        _dataContext = dataContext;
    }

    public async Task<IEnumerable<AssessementQuestions>> GetAssessmentQuestions(int assessmentId)
    {
        using var con = _dataContext.CreateConnection();
        string query = "SELECT * FROM f_get_questions_by_assessmentid(@p_assessmentid)";
        return await con.QueryAsync<AssessementQuestions>(query, new { p_assessmentid = Convert.ToInt32(assessmentId) });
    }

    public async Task<IEnumerable<Assessment>> GetAssessments(int learnerId = 0)
    {
        using var con = _dataContext.CreateConnection();
        const string query = "SELECT * FROM f_get_publishedassessments(null,@p_learnerid, null, null,null)";
        var parameters = new DynamicParameters();
        parameters.Add("@p_learnerid", learnerId);
        var assessments = await con.QueryAsync<Assessment>(query, parameters);

        const string userPaperSetQuery = "SELECT * FROM f_get_userpaperset(null, @p_learnerid, null)";

        var oUserPaperSet = (await con.QueryAsync<UserPaperSet>(userPaperSetQuery, parameters)).ToList();

        if (oUserPaperSet.Any())
        {
            foreach (var oAssessment in assessments)
            {
                var assessmentScores = oUserPaperSet.Where(x => x.AssessmentId == oAssessment.AssessmentId);
                if (assessmentScores.Count() > 0)
                {
                    var lastPaperSet = assessmentScores.Last();
                    oAssessment.BestScore = lastPaperSet.ScorePercentage;
                    oAssessment.Attempted = assessmentScores.Count().ToString();
                    oAssessment.Status = "Completed";
                }
                else
                {
                    oAssessment.Status = "Not Started";
                }
            }
        }
        return assessments;
    }

    public async Task<string> StudentAssessmentResult(StudentAssessmentResultRequest oRequest, int assessmentId)
    {
        string result = string.Empty;
        using var con = _dataContext.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("io_userpapersetid", oRequest.UserPaperSetId, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
        parameters.Add("p_papersetno", oRequest.PaperSetNo, DbType.Int32);
        parameters.Add("p_totalcorrect", oRequest.TotalCorrect, DbType.Int32);
        parameters.Add("p_learnerid", oRequest.LearnerId, DbType.Int32);
        parameters.Add("p_totalwrong", oRequest.TotalWrong, DbType.Int32);
        parameters.Add("p_totalskipped", oRequest.TotalSkipped, DbType.Int32);
        parameters.Add("p_totalmarks", oRequest.TotalMarks, DbType.Int32);

        // numeric in PostgreSQL → DbType.Decimal
        parameters.Add("p_totalscoredmarks", oRequest.TotalScoredMarks, DbType.Decimal);
        parameters.Add("p_scorepercentage", oRequest.ScorePercentage, DbType.Decimal);
        parameters.Add("p_assessmentid", assessmentId, DbType.Int32);
        parameters.Add("p_scoredpercentage", oRequest.ScoredPercentage, DbType.Decimal);

        parameters.Add("p_backuptotalcorrect", oRequest.BackupTotalCorrect, DbType.Int32);
        parameters.Add("p_backuptotalwrong", oRequest.BackupTotalWrong, DbType.Int32);
        parameters.Add("p_backuptotalscoredmarks", oRequest.BackupTotalScoredMarks, DbType.Int32);
        parameters.Add("p_backupscorepercentage", oRequest.BackupScorePercentage, DbType.Int32);

        // character varying → DbType.String
        parameters.Add("p_elapsedtime", oRequest.ElapsedTime, DbType.String);
        parameters.Add("p_ispartial", oRequest.IsPartial, DbType.String);
        parameters.Add("p_meetingid", oRequest.MeetingId, DbType.String);
        parameters.Add("p_testpostedfrom", oRequest.TestPostedFrom, DbType.String);
        parameters.Add("p_testzipurl", oRequest.TestZipUrl, DbType.String);

        parameters.Add("p_papersetpackageid", oRequest.PaperSetPackageId, DbType.Int32);
        parameters.Add("p_isimported", oRequest.IsImported, DbType.String);
        parameters.Add("p_completedlrsattemptid", oRequest.CompletedLrsAttemptId, DbType.Int32);

        // Execute the procedure
        await con.ExecuteAsync("p_insertuserpaperset", parameters, commandType: CommandType.StoredProcedure);
        var UserPaperSetId = parameters.Get<int>("io_userpapersetid");
        foreach (var questionResult in oRequest.QuestionsRusultList)
        {
            var parametersQuestion = new DynamicParameters();

            parametersQuestion.Add("p_userpapersetid", UserPaperSetId);
            parametersQuestion.Add("p_questionid", questionResult.QuestionId);
            parametersQuestion.Add("p_useranswer", questionResult.UserAnswer);
            parametersQuestion.Add("p_questionstatus", questionResult.QuestionStatus);
            parametersQuestion.Add("p_action", questionResult.Action);
            parametersQuestion.Add("p_timetaken", questionResult.TimeTaken);
            parametersQuestion.Add("p_shufflesequence", questionResult.ShuffleSequence);
            parametersQuestion.Add("p_newanswer", questionResult.NewAnswer);
            parametersQuestion.Add("p_scoredmarks", questionResult.ScoredMarks);

            await con.ExecuteAsync("p_insertuserpaperdetails", parametersQuestion, commandType: CommandType.StoredProcedure);
        }

        await UpdateUserPaperSet(Convert.ToString(UserPaperSetId));
        return UserPaperSetId.ToString();
    }

    public async Task<IEnumerable<AIAssessementQuestions>> GetAIAssessmentQuestions(int assessmentId)
    {
        using var con = _dataContext.CreateConnection();
        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@p_assessmentid", Convert.ToInt32(assessmentId));
        const string query = "SELECT * FROM f_get_aiquestions(null,@p_assessmentid,null,null)";
        return await con.QueryAsync<AIAssessementQuestions>(query, parameters);
    }

    public async Task<Assessment> GetAssessmentById(int assessmentId)
    {
        using var con = _dataContext.CreateConnection();
        string query = "SELECT * FROM f_get_assessments(@p_assessmentid, null, null,null)";
        DynamicParameters param = new DynamicParameters();
        param.Add("@p_assessmentid", assessmentId);
        return await con.QueryFirstOrDefaultAsync<Assessment>(query, param);
    }

    public async Task<IEnumerable<Assessment>> GetUserPaperSetAssessments(int learnerId = 0)
    {
        using var con = _dataContext.CreateConnection();
        string userPaperSetQuery = "SELECT * FROM f_get_userpaperset(null, @p_learnerid, null)";
        DynamicParameters dynamicParameters = new DynamicParameters();
        dynamicParameters.Add("@p_learnerid", learnerId);
        List<UserPaperSet> oUserPaperSet = (await con.QueryAsync<UserPaperSet>(userPaperSetQuery, dynamicParameters)).ToList();

        return oUserPaperSet.OrderByDescending(x => x.ScorePercentage)
        .Take(5)
        .Select(x => new Assessment
        {
            BestScore = x.ScorePercentage,
            AssessmentTitle = x.AssessmentTitle,
            AssessmentId = x.AssessmentId,
            Status = "Completed"

        });

    }

    public async Task<string> StudentAIAssessmentResult(StudentAIAssessmentResultRequest oRequest)
    {
        using var con = _dataContext.CreateConnection();

        var parameters = new DynamicParameters();
        parameters.Add("io_aiassessmentscoreid", dbType: DbType.Int32, direction: ParameterDirection.InputOutput, value: 0);
        parameters.Add("p_assessmentid", oRequest.AssessmentId, DbType.Int32);
        parameters.Add("p_learnerid", oRequest.LearnerId, DbType.Int32);
        parameters.Add("p_flag", 1, DbType.Int32);

        // Execute the procedure
        await con.ExecuteAsync("p_aud_aiassessmentscore", parameters, commandType: CommandType.StoredProcedure);
        int aiassessmentscoreId = parameters.Get<int>("io_aiassessmentscoreid");

        foreach (var assessmentScore in oRequest.AIAssessmentScores)
        {
            var oParameters = new DynamicParameters();
            oParameters.Add("io_aiassessmentscoredetailsid", dbType: DbType.Int32, direction: ParameterDirection.InputOutput, value: 0);
            oParameters.Add("p_aiassessmentscoreid", aiassessmentscoreId, DbType.Int32);
            oParameters.Add("p_aiquestionid", assessmentScore.QuestionId, DbType.Int32);
            oParameters.Add("p_score", assessmentScore.Score, DbType.Decimal);
            oParameters.Add("p_flag", 1, DbType.Int32);

            await con.ExecuteAsync("p_aud_aiassessmentscoredetails", oParameters, commandType: CommandType.StoredProcedure);
            int aiassessmentscoreDetailsId = oParameters.Get<int>("io_aiassessmentscoredetailsid");
        }

        return "AIAssessment result saves successfully";
    }

    public async Task<IEnumerable<AssessementQuestions>> GetAdaptiveAssessmentNextQuestion(string assessmentId, string learnerId, string userPaperSetId)
    {
        using var con = _dataContext.CreateConnection();

        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@p_assessmentid", Convert.ToInt32(assessmentId));
        parameters.Add("@p_learnerid", Convert.ToInt32(assessmentId));
        parameters.Add("@p_userpapersetid", Convert.ToInt32(assessmentId));
        string query = "SELECT * FROM get_next_question(@p_learnerid,@p_assessmentid,@p_userpapersetid)";
        return await con.QueryAsync<AssessementQuestions>(query, parameters);
    }

    private async Task<AdaptiveAssessmentResult> UpdateUserPaperSet(string userPaperSetId)
    {
        using var con = _dataContext.CreateConnection();
        DynamicParameters parameters = new DynamicParameters();
        parameters.Add("@p_userpapersetid", Convert.ToInt32(userPaperSetId));
        await con.ExecuteAsync("sp_update_userpapersetmaster", parameters, commandType: CommandType.StoredProcedure);
        return new AdaptiveAssessmentResult();
    }
    public async Task<AdaptiveAssessmentResult> GetUserPaperSet(string userPaperSetId)
    {
        using var con = _dataContext.CreateConnection();
        string query = "SELECT * FROM fn_update_userpapersetmaster(@p_userpapersetid)";
        return await con.QueryFirstOrDefaultAsync<AdaptiveAssessmentResult>(query, new { p_userpapersetid = Convert.ToInt32(userPaperSetId) });
    }
    
    public async Task<AssessmentAttempt> GetLearnerAssessmentAttempted(int learnerId,int assessmentId)
    {
        var result = new AssessmentAttempt();
        using var con = _dataContext.CreateConnection();
       
        var  parameters = new DynamicParameters();
        parameters.Add("@p_learnerid", learnerId);
        parameters.Add("@p_assessmentid", assessmentId);

        const string userPaperSetQuery = "SELECT * FROM f_get_userpaperset(@p_assessmentid, @p_learnerid, null)";

        var oUserPaperSet = (await con.QueryAsync<UserPaperSet>(userPaperSetQuery, parameters)).ToList();
        if (oUserPaperSet.Count > 0)
        {
            result.AssessmentId = assessmentId;
            result.AssessmentTitle = oUserPaperSet[0].AssessmentTitle;
            result.Attempted = oUserPaperSet.Count;
        }    
                
        return result;
    }
    
}