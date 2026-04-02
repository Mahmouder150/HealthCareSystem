using System;
using System.Collections.Generic;
using System.Text;

namespace HealthcareSystem.Application.Interfaces
{
    public interface IJwtService
    {
        Task<string> CreateTokenAsync(AppUser user);
    }
}
