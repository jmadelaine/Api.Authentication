using Api.BaseMoveThisToANuget;
using Api.Authentication.Services;
using Api.Authentication.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Api.Authentication.Models.Configuration;

namespace Api.Authentication
{
    public class Startup : StartupBase
    {
        public Startup(IConfiguration configuration) : base(configuration)
        {

        }

        protected override void ConfigureApplicationServices(IServiceCollection services)
        {
            // Singletons
            services
                .AddSingleton<IDatabaseAccessService, DatabaseAccessServiceMock>();
            // TODO: Currently using mock db access service. Change for prod

            // Transients
            services
                .AddTransient<ITokenService, TokenService>()
                .AddTransient<IHashService, HashService>()
                .AddTransient<IAuthenticateService, AuthenticateService>()
                .AddTransient<IPasswordService, PasswordService>();

            // Config
            services
                .Configure<AuthenticationServiceSettings>(Configuration.GetSection("AuthenticationServiceSettings"));
        }
    }
}