using Microsoft.AspNetCore.Identity;
using PnL.Application.DTO;
using PnL.Application.Interfaces;
using PnL.Domain.Entities;

namespace PnL.Application.Services
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository _repository;

        private readonly PasswordHasher<User> _passwordHasher = new();

        public LoginService(ILoginRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> ValidateUserAsync(LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password))
            {
                return false;
            }
            var username = request.Username.Trim();
            var user = await _repository.GetUserByEmailAsync(username);
            if (user == null || !user.IsActive)
            {
                return false;   
            }
            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password
            );

            return result != PasswordVerificationResult.Failed;
        }
    }
}