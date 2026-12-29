using PnL.Application.DTO;
using PnL.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PnL.Application.Interfaces
{
    public interface ILoginService
    {
        Task<bool> ValidateUserAsync(LoginRequest request);
    }
}
