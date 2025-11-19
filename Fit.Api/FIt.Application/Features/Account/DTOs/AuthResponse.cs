using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIt.Application.Features.Account.DTOs
{
    public class AuthResponse(string accessToken, string refreshToken)
    {
        public string AccessToken { get; set; } = accessToken;

    }
}

