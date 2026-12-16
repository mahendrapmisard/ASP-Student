using System.Security.Claims;

namespace StudentManagementApi.Interfaces
{
    public interface IAuthenticationCookieService
    {
        ClaimsPrincipal? Authenticate(string? CompanyName);
    }
}
