using StudentManagementApi.Models;


namespace StudentManagementApi.Interfaces

{
    public interface IAuthService
    {
        User? ValidateCredentials(string username, string password);
    }
}
