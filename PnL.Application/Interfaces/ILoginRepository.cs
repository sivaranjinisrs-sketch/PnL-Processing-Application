using PnL.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PnL.Application.Interfaces
{
    public interface ILoginRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
    }
}
