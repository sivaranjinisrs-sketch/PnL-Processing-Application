using System;
using System.Collections.Generic;
using System.Text;

namespace PnL.Application.Interfaces
{
    public record TokenResult(string Token, string Role, DateTime ExpiresAtUtc);
    public interface ITokenService
    {
        TokenResult CreateToken(string email);
    }
}
