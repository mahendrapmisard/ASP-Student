using System.Security.Claims;
using StudentManagementApi.Interfaces;

namespace StudentManagementApi.Services
{
    public class AuthenticationCookieService : IAuthenticationCookieService
    {
        public ClaimsPrincipal? Authenticate(string? CompanyName)
        {
            //throw new NotImplementedException();

            if (CompanyName != "Misard")
            {
                return null;
            }

            List<Claim> claims = new List<Claim>()
                    {
                        new Claim(ClaimTypes.Name , "Madan"),
                        new Claim(ClaimTypes.HomePhone , "72041850##"),
                        new Claim(ClaimTypes.Email , "madan@gmail.com"),
                        new Claim(ClaimTypes.Country , "India")
                    };

            ClaimsIdentity identity = new ClaimsIdentity(claims, "CustomAuthentication");

            ClaimsPrincipal principal = new ClaimsPrincipal(identity);
            return principal;

        }
    }
}
