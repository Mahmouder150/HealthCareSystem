using System;
using System.Collections.Generic;
using System.Text;

namespace HealthcareSystem.Domain.AuthModels
{
    public class RefreshToken
    {
        public int Id { get; set; }

        public string Token { get; set; }

        public DateTime ExpiresOn { get; set; }

        public bool IsRevoked { get; set; }

        public string UserId { get; set; }
        public AppUser User { get; set; }
    }
}
