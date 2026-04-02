using System;
using System.Collections.Generic;
using System.Text;

namespace HealthcareSystem.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
    }
}
