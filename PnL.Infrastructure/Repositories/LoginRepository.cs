using Microsoft.EntityFrameworkCore;
using PnL.Application.Interfaces;
using PnL.Domain.Entities;
using PnL.Infrastructure.Database;

namespace PnL.Infrastructure.Repositories
{
    public class LoginRepository : ILoginRepository
    {
        private readonly PnLDbContext _context;

        public LoginRepository(PnLDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Username == email);
        }
    }
}