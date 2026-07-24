using Application.DTOs.Login.Request;
using Application.DTOs.Login.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface  IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);

    }
}
