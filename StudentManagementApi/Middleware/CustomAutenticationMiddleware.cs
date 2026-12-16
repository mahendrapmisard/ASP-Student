using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using StudentManagementApi.Interfaces;

namespace StudentManagementApi.Middleware
{
    public class CustomAutenticationMiddleware
    {
        private readonly RequestDelegate _next;
 
        public CustomAutenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        // Executes for every incoming HTTP request.
        public async Task InvokeAsync(HttpContext context, IAuthenticationCookieService _cookieAuthenticateService)
        {
            var user = context.User;

            string? CompanyName = context.Request.Headers["username"];

            ClaimsPrincipal? principal = _cookieAuthenticateService.Authenticate(CompanyName);

            await context.SignInAsync(principal);   //create cookie

            //await context.SignOutAsync(principal);  //delete cookie


            context.User = principal;

            var isAuthenticationAfter = context.User.Identity?.IsAuthenticated;

            await _next(context);
        }

    }
}
