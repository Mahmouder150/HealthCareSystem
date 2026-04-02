using System;
using System.Collections.Generic;
using System.Text;

namespace HealthcareSystem.Application.DTOs
{
    public class RegisterDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
    }
}
