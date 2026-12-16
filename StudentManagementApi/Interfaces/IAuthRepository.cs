using StudentManagementApi.Models;

namespace StudentManagementApi.Interfaces
{
    public interface IAuthRepository
    {
        User? ValidateUser(string username, string password);
    }
}
