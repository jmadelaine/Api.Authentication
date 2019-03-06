using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Authentication.Models.Sign;

namespace Api.Authentication.Services.Interfaces
{
    public interface ISignService
    {
        void SignUp(string reqId, SignUpRequest req);
        void SignIn(string reqId, SignInRequest req);
        void SignOut(string reqId);
    }
}