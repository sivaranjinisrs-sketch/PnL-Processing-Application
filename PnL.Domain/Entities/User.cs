using System;
using System.Collections.Generic;
using System.Text;

namespace PnL.Domain.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public bool ChangePassword { get; set; } = true;
        public DateTime CreatedDate { get; set; }

    }
}
