using Api.Base;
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
            services.AddSingleton<IDatabaseAccessService, DatabaseAccessService>();

            // Transients
            services.AddTransient<IAccessTokenService, AccessTokenService>();
            services.AddTransient<IHashService, HashService>();
            services.AddTransient<ISignService, SignService>();
            services.AddTransient<IPasswordService, PasswordService>();

            // Config
            services.Configure<AuthenticationServiceSettings>(Configuration.GetSection("AuthenticationServiceSettings"));
        }
    }
}