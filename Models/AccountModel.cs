namespace CLLearnLiteAPI.Models;

public class LoginResult
{
    public string LearnerId { get; set; }
    public string Email { get; set; }
    public string Name { get; set; }
    public string Role { get; set; }
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public UserClaimData UserClaimData { get; set; }
    public string IsTemplateAccess { get; set; }
}

public class UserClaimData
{
    public string UserId { get; set; }
    public string Name { get; set; }
    public string LoginName { get; set; }
    public string ClientId { get; set; }
    public string UserType { get; set; }
}

public class RefreshTokenRequest
{
    public string RefreshToken { get; set; }
    public string UserId { get; set; }
}

public class CurrentUser
{
    public string LearnerId { get; set; }
    public string Email { get; set; }
    public string Name { get; set; }
    public string TenantId{ get; set; }
}