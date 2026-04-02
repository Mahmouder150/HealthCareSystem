using HealthcareSystem.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthcareSystem.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterDto dto);
        Task<AuthResponse> LoginAsync(LoginDto dto);

        Task ForgotPasswordAsync(string email);
        Task ResetPasswordAsync(ResetPasswordDto dto);
        Task<AuthResponse> RefreshTokenAsync(string token);
        Task LogoutAsync(string token);
    }
}
