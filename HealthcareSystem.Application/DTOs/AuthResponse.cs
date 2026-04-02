using System;
using System.Collections.Generic;
using System.Text;

namespace HealthcareSystem.Application.DTOs
{
    public class AuthResponse
    {
        public string? Token { get; set; }
        public DateTime? Expiration { get; set; }

        public string? RefreshToken { get; set; }

        public string? Message { get; set; }
    }
}
