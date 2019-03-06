using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Authentication.Models.Database;
using Api.Authentication.Services;
using Api.Authentication.Services.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Api.Authentication
{
    public class Startup
    {
        public Startup (IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration
        {
            get;
        }

        public void ConfigureServices (IServiceCollection services)
        {
            services.AddMvc ();

            // Logging
            services.AddSingleton<ILoggerFactory, LoggerFactory> ();
            services.AddSingleton (typeof (ILogger<>), typeof (Logger<>));
            services.AddLogging (loggingBuilder => loggingBuilder
                .AddConsole ()
                .AddDebug ()
                .AddFilter ("System", LogLevel.Information)
                .AddFilter ("Microsoft", LogLevel.Information)
                .SetMinimumLevel (LogLevel.Information));

            // Singletons
            services.AddSingleton<IDatabaseAccessService, DatabaseAccessService> ();

            // Transients
            services.AddTransient<ISignService, SignService> ();

            // Config
            services.Configure<DatabaseSettings> (Configuration.GetSection ("DatabaseSettings"));
        }

        public void Configure (IApplicationBuilder app, IHostingEnvironment env)
        {
            if (Environment.GetEnvironmentVariable ("ASPNETCORE_ENVIRONMENT") == "Development")
            {
                app.UseCors (builder =>
                {
                    builder.AllowAnyOrigin ().AllowAnyHeader ().AllowAnyMethod ();
                });
            }

            app.UseMvc ();
        }
    }
}