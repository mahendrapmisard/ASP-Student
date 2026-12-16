using StudentManagementApi.Interfaces;
using StudentManagementApi.Models;

namespace StudentManagementApi.Services
{
    public class AuthService : IAuthService

    {
        private readonly IAuthRepository _repository;

        public AuthService(IAuthRepository repository)
        {
            _repository = repository;
        }

        public User? ValidateCredentials(string username, string password)
        {
            return _repository.ValidateUser(username, password);
        }
    }
}
