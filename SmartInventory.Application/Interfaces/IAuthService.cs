using SmartInventory.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartInventory.Application.Interfaces
{
    public interface IAuthService
    { 
        Task<RegisterResponseDto> RegisterAsync(RegisterRequestDto request);
    }
}
