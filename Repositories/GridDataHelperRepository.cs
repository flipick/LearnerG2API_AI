using CLLearnLiteAPI.Models;
using CLLearnLiteAPI.Services;


namespace CLLearnLiteAPI.Repositories;

public interface IGridDataHelperRepository
{
    List<ColumnsDetails> GetTenantsColumnDetails();
    List<FilterDetails> GetTenantsFilterDetails();
    List<ColumnsDetails> GetAdminUsersColumnDetails();
    List<FilterDetails> GetAdminUsersFilterDetails();
    List<ColumnsDetails> GetCategoriesColumnDetails();
    List<FilterDetails> GetCategoriesFilterDetails();
    List<ColumnsDetails> GetDifficultyLevelsColumnDetails();
    List<FilterDetails> GetDifficultyLevelsFilterDetails();
    List<ColumnsDetails> GetCourseColumnDetails();
    List<FilterDetails> GetCourseFilterDetails();
    List<ColumnsDetails> GetEnrollmentColumnDetails();
    List<FilterDetails> GetEnrollmentFilterDetails();  

    List<ColumnsDetails> GetLearnerColumnDetails();
    List<FilterDetails> GetLearnerFilterDetails(); 
    
}

public class GridDataHelperRepository : IGridDataHelperRepository
{
    private readonly ILoggerManager _logger;
    public GridDataHelperRepository(ILoggerManager logger)
    {
        _logger = logger;
    }

    public List<ColumnsDetails> GetTenantsColumnDetails()
    {
        List<ColumnsDetails> lstColumnDetail = new List<ColumnsDetails>();
        ColumnsDetails objColumnDetail;
        try
        {

            //Sr. No.
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "rownum";
            objColumnDetail.DisplayName = "Sr. No.";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "num";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "num";
            objColumnDetail.filter.FilterName = "rownum";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

            //Tenant Name
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "tenantname";
            objColumnDetail.DisplayName = "Tenant Name";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "tenantname";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);


            //Tenant created date
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "tenantcreateddate";
            objColumnDetail.DisplayName = "Tenant Created Date";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "tenantcreateddate";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);


            //Action
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "action";
            objColumnDetail.DisplayName = "Action";
            objColumnDetail.Html = true;
            objColumnDetail.HtmlName = "Action";
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = false;
            objColumnDetail.filter.IsFiltering = false;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "action";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

            //tenantid
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = false;
            objColumnDetail.Name = "tenantid";
            objColumnDetail.DisplayName = "tenantid";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "num";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "num";
            objColumnDetail.filter.FilterName = "tenantid";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("GridDataHelperRepository->GetTenantsColumnDetails()->Error->", ex);
        }
        return lstColumnDetail;
    }
    public List<FilterDetails> GetTenantsFilterDetails()
    {
        List<FilterDetails> lstFilterDetails = new List<FilterDetails>();
        FilterDetails objFilterDetail;
        try
        {

            //Sr. No.
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "rownum";
            objFilterDetail.Name = "rownum";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "num";
            lstFilterDetails.Add(objFilterDetail);

            //Tenant Name
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "tenantname";
            objFilterDetail.Name = "tenantname";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "cs";
            lstFilterDetails.Add(objFilterDetail);

            //Tenant Created Date
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "tenantcreateddate";
            objFilterDetail.Name = "tenantcreateddate";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "cs";
            lstFilterDetails.Add(objFilterDetail);

            //tenantid
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "tenantid";
            objFilterDetail.Name = "tenantid";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "num";
            lstFilterDetails.Add(objFilterDetail);

        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("GridDataHelperRepository->GetTenantsFilterDetails()->Error->", ex);
        }
        return lstFilterDetails;
    }

    public List<ColumnsDetails> GetAdminUsersColumnDetails()
    {
        List<ColumnsDetails> lstColumnDetail = new List<ColumnsDetails>();
        ColumnsDetails objColumnDetail;
        try
        {

            //Sr. No.
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "rownum";
            objColumnDetail.DisplayName = "Sr. No.";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "num";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "num";
            objColumnDetail.filter.FilterName = "rownum";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

            //First Name
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "firstname";
            objColumnDetail.DisplayName = "First Name";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "firstname";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);


            //Last Name
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "lastname";
            objColumnDetail.DisplayName = "Last Name";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "lastname";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

            //Email
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "email";
            objColumnDetail.DisplayName = "Email";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "email";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);


            //Action
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "action";
            objColumnDetail.DisplayName = "Action";
            objColumnDetail.Html = true;
            objColumnDetail.HtmlName = "Action";
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = false;
            objColumnDetail.filter.IsFiltering = false;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "action";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

            //roleid
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = false;
            objColumnDetail.Name = "roleid";
            objColumnDetail.DisplayName = "roleid";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "num";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "num";
            objColumnDetail.filter.FilterName = "roleid";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

            //userid
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = false;
            objColumnDetail.Name = "userid";
            objColumnDetail.DisplayName = "userid";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "num";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "num";
            objColumnDetail.filter.FilterName = "userid";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("GridDataHelperRepository->GetAdminUsersColumnDetails()->Error->", ex);
        }
        return lstColumnDetail;
    }
    public List<FilterDetails> GetAdminUsersFilterDetails()
    {
        List<FilterDetails> lstFilterDetails = new List<FilterDetails>();
        FilterDetails objFilterDetail;
        try
        {

            //Sr. No.
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "rownum";
            objFilterDetail.Name = "rownum";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "num";
            lstFilterDetails.Add(objFilterDetail);

            //First Name
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "firstname";
            objFilterDetail.Name = "firstname";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "cs";
            lstFilterDetails.Add(objFilterDetail);

            //Last Name
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "lastname";
            objFilterDetail.Name = "lastname";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "cs";
            lstFilterDetails.Add(objFilterDetail);

            //Email
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "email";
            objFilterDetail.Name = "email";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "cs";
            lstFilterDetails.Add(objFilterDetail);

            //userid
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "userid";
            objFilterDetail.Name = "userid";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "num";
            lstFilterDetails.Add(objFilterDetail);

            //roleid
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "roleid";
            objFilterDetail.Name = "roleid";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "num";
            lstFilterDetails.Add(objFilterDetail);

        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("GridDataHelperRepository->GetAdminUsersFilterDetails()->Error->", ex);
        }
        return lstFilterDetails;
    }

    public List<ColumnsDetails> GetCategoriesColumnDetails()
    {
        List<ColumnsDetails> lstColumnDetail = new List<ColumnsDetails>();
        ColumnsDetails objColumnDetail;
        try
        {

            //Sr. No.
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "rownum";
            objColumnDetail.DisplayName = "Sr. No.";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "num";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "num";
            objColumnDetail.filter.FilterName = "rownum";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

            //Category Name
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "categoryname";
            objColumnDetail.DisplayName = "Category Name";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "categoryname";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);


            //Description
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "description";
            objColumnDetail.DisplayName = "Description";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "description";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);


            //Action
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "action";
            objColumnDetail.DisplayName = "Action";
            objColumnDetail.Html = true;
            objColumnDetail.HtmlName = "Action";
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = false;
            objColumnDetail.filter.IsFiltering = false;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "action";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

            //categoryId
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = false;
            objColumnDetail.Name = "categoryId";
            objColumnDetail.DisplayName = "categoryId";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "num";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "num";
            objColumnDetail.filter.FilterName = "categoryId";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("GridDataHelperRepository->GetCategoriesColumnDetails()->Error->", ex);
        }
        return lstColumnDetail;
    }
    public List<FilterDetails> GetCategoriesFilterDetails()
    {
        List<FilterDetails> lstFilterDetails = new List<FilterDetails>();
        FilterDetails objFilterDetail;
        try
        {

            //Sr. No.
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "rownum";
            objFilterDetail.Name = "rownum";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "num";
            lstFilterDetails.Add(objFilterDetail);

            //Category Name
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "categoryname";
            objFilterDetail.Name = "categoryname";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "cs";
            lstFilterDetails.Add(objFilterDetail);

            //Description
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "description";
            objFilterDetail.Name = "description";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "cs";
            lstFilterDetails.Add(objFilterDetail);

            //categoryId
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "categoryId";
            objFilterDetail.Name = "categoryId";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "num";
            lstFilterDetails.Add(objFilterDetail);

        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("GridDataHelperRepository->GetCategoriesFilterDetails()->Error->", ex);
        }
        return lstFilterDetails;
    }

    public List<ColumnsDetails> GetDifficultyLevelsColumnDetails()
    {
        List<ColumnsDetails> lstColumnDetail = new List<ColumnsDetails>();
        ColumnsDetails objColumnDetail;
        try
        {

            //Sr. No.
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "rownum";
            objColumnDetail.DisplayName = "Sr. No.";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "num";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "num";
            objColumnDetail.filter.FilterName = "rownum";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

            //Difficultylevel Name
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "difficultylevelname";
            objColumnDetail.DisplayName = "Difficultylevel Name";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "difficultylevelname";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);


            //Description
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "description";
            objColumnDetail.DisplayName = "Description";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "description";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);


            //Action
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "action";
            objColumnDetail.DisplayName = "Action";
            objColumnDetail.Html = true;
            objColumnDetail.HtmlName = "Action";
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = false;
            objColumnDetail.filter.IsFiltering = false;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "action";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

            //difficultylevelid
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = false;
            objColumnDetail.Name = "difficultylevelid";
            objColumnDetail.DisplayName = "difficultylevelid";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "num";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "num";
            objColumnDetail.filter.FilterName = "difficultylevelid";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("GridDataHelperRepository->GetDifficultyLevelsColumnDetails()->Error->", ex);
        }
        return lstColumnDetail;
    }
    public List<FilterDetails> GetDifficultyLevelsFilterDetails()
    {
        List<FilterDetails> lstFilterDetails = new List<FilterDetails>();
        FilterDetails objFilterDetail;
        try
        {

            //Sr. No.
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "rownum";
            objFilterDetail.Name = "rownum";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "num";
            lstFilterDetails.Add(objFilterDetail);

            //Difficulty Level Name
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "difficultylevelname";
            objFilterDetail.Name = "difficultylevelname";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "cs";
            lstFilterDetails.Add(objFilterDetail);

            //Description
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "description";
            objFilterDetail.Name = "description";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "cs";
            lstFilterDetails.Add(objFilterDetail);

            //categoryId
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "difficultylevelid";
            objFilterDetail.Name = "difficultylevelid";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "num";
            lstFilterDetails.Add(objFilterDetail);

        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("GridDataHelperRepository->GetDifficultyLevelsFilterDetails()->Error->", ex);
        }
        return lstFilterDetails;
    }

    public List<ColumnsDetails> GetCourseColumnDetails()
    {
        List<ColumnsDetails> lstColumnDetail = new List<ColumnsDetails>();
        ColumnsDetails objColumnDetail;
        try
        {

            //Sr. No.
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "rownum";
            objColumnDetail.DisplayName = "Sr. No.";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "num";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "num";
            objColumnDetail.filter.FilterName = "rownum";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

            //Course Name
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "coursename";
            objColumnDetail.DisplayName = "Course Name";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "coursename";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);


            //Duration
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "duration";
            objColumnDetail.DisplayName = "Duration";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "duration";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);


            //Action
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "action";
            objColumnDetail.DisplayName = "Action";
            objColumnDetail.Html = true;
            objColumnDetail.HtmlName = "Action";
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = false;
            objColumnDetail.filter.IsFiltering = false;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "action";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

            //courseid
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = false;
            objColumnDetail.Name = "courseid";
            objColumnDetail.DisplayName = "courseid";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "num";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "num";
            objColumnDetail.filter.FilterName = "courseid";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("GridDataHelperRepository->GetCourseColumnDetails()->Error->", ex);
        }
        return lstColumnDetail;
    }
    public List<FilterDetails> GetCourseFilterDetails()
    {
        List<FilterDetails> lstFilterDetails = new List<FilterDetails>();
        FilterDetails objFilterDetail;
        try
        {

            //Sr. No.
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "rownum";
            objFilterDetail.Name = "rownum";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "num";
            lstFilterDetails.Add(objFilterDetail);

            //Course Name
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "coursename";
            objFilterDetail.Name = "coursename";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "cs";
            lstFilterDetails.Add(objFilterDetail);

            //Duration
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "duration";
            objFilterDetail.Name = "duration";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "cs";
            lstFilterDetails.Add(objFilterDetail);

            //Courseid
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "courseid";
            objFilterDetail.Name = "courseid";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "num";
            lstFilterDetails.Add(objFilterDetail);

        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("GridDataHelperRepository->GetCourseFilterDetails()->Error->", ex);
        }
        return lstFilterDetails;
    }

    public List<ColumnsDetails> GetEnrollmentColumnDetails()
    {
        List<ColumnsDetails> lstColumnDetail = new List<ColumnsDetails>();
        ColumnsDetails objColumnDetail;
        try
        {

            //Sr. No.
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "rownum";
            objColumnDetail.DisplayName = "Sr. No.";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "num";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "num";
            objColumnDetail.filter.FilterName = "rownum";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

            //Enrollment Name
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "enrollmentname";
            objColumnDetail.DisplayName = "Enrollment Name";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "enrollmentname";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);


            //Description
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "duration";
            objColumnDetail.DisplayName = "Description";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "description";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);


            //Action
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "action";
            objColumnDetail.DisplayName = "Action";
            objColumnDetail.Html = true;
            objColumnDetail.HtmlName = "Action";
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = false;
            objColumnDetail.filter.IsFiltering = false;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "action";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

            //enrollmentid
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = false;
            objColumnDetail.Name = "enrollmentid";
            objColumnDetail.DisplayName = "enrollmentid";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "num";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "num";
            objColumnDetail.filter.FilterName = "enrollmentid";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("GridDataHelperRepository->GetEnrollmentColumnDetails()->Error->", ex);
        }
        return lstColumnDetail;
    }
    public List<FilterDetails> GetEnrollmentFilterDetails()
    {
        List<FilterDetails> lstFilterDetails = new List<FilterDetails>();
        FilterDetails objFilterDetail;
        try
        {

            //Sr. No.
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "rownum";
            objFilterDetail.Name = "rownum";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "num";
            lstFilterDetails.Add(objFilterDetail);

            //EnrollmentName 
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "enrollmentname ";
            objFilterDetail.Name = "enrollmentname";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "cs";
            lstFilterDetails.Add(objFilterDetail);

            //Description 
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "description ";
            objFilterDetail.Name = "description";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "cs";
            lstFilterDetails.Add(objFilterDetail);

            //EnrollmentId 
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "enrollmentid ";
            objFilterDetail.Name = "enrollmentid";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "num";
            lstFilterDetails.Add(objFilterDetail);

        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("GridDataHelperRepository->GetEnrollmentFilterDetails()->Error->", ex);
        }
        return lstFilterDetails;
    }

    public List<ColumnsDetails> GetLearnerColumnDetails()
    {
        List<ColumnsDetails> lstColumnDetail = new List<ColumnsDetails>();
        ColumnsDetails objColumnDetail;
        try
        {

            //Sr. No.
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "rownum";
            objColumnDetail.DisplayName = "Sr. No.";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "num";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "num";
            objColumnDetail.filter.FilterName = "rownum";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

            //First Name
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "firstname";
            objColumnDetail.DisplayName = "First Name";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "firstname";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);


            //Last Name
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "lastname";
            objColumnDetail.DisplayName = "Last Name";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "lastname";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

            //Email
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "email";
            objColumnDetail.DisplayName = "Email";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "email";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);


            //Action
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = true;
            objColumnDetail.Name = "action";
            objColumnDetail.DisplayName = "Action";
            objColumnDetail.Html = true;
            objColumnDetail.HtmlName = "Action";
            objColumnDetail.Type = "cs";
            objColumnDetail.IsSorting = false;
            objColumnDetail.filter.IsFiltering = false;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "cs";
            objColumnDetail.filter.FilterName = "action";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);


            //learnerid
            objColumnDetail = new ColumnsDetails();
            objColumnDetail.filter = new FilterConfig();
            objColumnDetail.IsDisplayOnGrid = false;
            objColumnDetail.Name = "learnerid";
            objColumnDetail.DisplayName = "learnerid";
            objColumnDetail.Html = false;
            objColumnDetail.HtmlName = string.Empty;
            objColumnDetail.Type = "num";
            objColumnDetail.IsSorting = true;
            objColumnDetail.filter.IsFiltering = true;
            objColumnDetail.filter.FilterInputType = "input";
            objColumnDetail.filter.FilterType = "num";
            objColumnDetail.filter.FilterName = "learnerid";
            objColumnDetail.filter.FilterFrom = string.Empty;
            objColumnDetail.filter.FilterTo = string.Empty;
            lstColumnDetail.Add(objColumnDetail);

        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("GridDataHelperRepository->GetLearnerColumnDetails()->Error->", ex);
        }
        return lstColumnDetail;
    }
    public List<FilterDetails> GetLearnerFilterDetails()
    {
        List<FilterDetails> lstFilterDetails = new List<FilterDetails>();
        FilterDetails objFilterDetail;
        try
        {

            //Sr. No.
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "rownum";
            objFilterDetail.Name = "rownum";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "num";
            lstFilterDetails.Add(objFilterDetail);

            //First Name
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "firstname";
            objFilterDetail.Name = "firstname";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "cs";
            lstFilterDetails.Add(objFilterDetail);

            //Last Name
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "lastname";
            objFilterDetail.Name = "lastname";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "cs";
            lstFilterDetails.Add(objFilterDetail);

            //Email
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "email";
            objFilterDetail.Name = "email";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "cs";
            lstFilterDetails.Add(objFilterDetail);

            //learnerid
            objFilterDetail = new FilterDetails();
            objFilterDetail.ColId = "learnerid";
            objFilterDetail.Name = "learnerid";
            objFilterDetail.Value = "";
            objFilterDetail.Type = "num";
            lstFilterDetails.Add(objFilterDetail);

        }
        catch (Exception ex)
        {
            _logger.LogLocationWithException("GridDataHelperRepository->GetLearnerFilterDetails()->Error->", ex);
        }
        return lstFilterDetails;
    }


}