using System;
using System.Collections.Generic;

namespace NedSwiss.Core.DTOs
{
    public class AuthDTO
    {
        public string Email { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsAuthenticated { get; set; }
        public string Token { get; set; }
        public DateTime ExpiresOn { get; set; }
        public List<string> Roles { get; set; }
        public string Message { get; set; }
    }
}
