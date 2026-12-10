namespace RecruitmentERP.Application.Interfaces;

public interface IAuthService
{
    Task<string> GenerateJwtToken(int userId, string email, string role);
    Task<bool> ValidateCredentials(string email, string password);
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
}
