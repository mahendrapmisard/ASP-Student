using StudentManagementApi.Models;
using StudentManagementApi.Interfaces;

namespace StudentManagementApi.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly List<User> users = new()
    {
        new User
        {
            Id = 1,
            Username = "mahendra",
            Password = "mahendra123",
            Role = "Admin"
        },
        new User
        {
            Id = 2,
            Username = "misard",
            Password = "misard123",
            Role = "Employee"
        }
    };

        public User? ValidateUser(string username, string password)
        {
            return users.FirstOrDefault(u =>
                u.Username == username &&
                u.Password == password);
        }
    }
}