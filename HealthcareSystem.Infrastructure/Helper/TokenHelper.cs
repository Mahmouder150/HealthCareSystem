using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace HealthcareSystem.Infrastructure.Helper
{
    public static class TokenHelper
    {
        public static string GenerateRefreshToken()
        {
            var random = new byte[32];

            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(random);

            return Convert.ToBase64String(random);
        }
    }
}
