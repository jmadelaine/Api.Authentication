using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Authentication.Models.Sign;

namespace Api.Authentication.Services.Interfaces
{
    public interface ISignService
    {
        bool SignUp (string reqId, SignUpRequest req);
        bool SignIn (string reqId, SignInRequest req);
        bool SignOut (string reqId);
    }
}