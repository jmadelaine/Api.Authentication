using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.Swagger;

namespace Api.BaseMoveThisToANuget
{
    public abstract class StartupBase
    {
        public StartupBase(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        protected IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddMvc();

            // App Config
            services.Configure<AppSettings>(Configuration.GetSection("AppSettings"));
            services.Configure<DatabaseSettings>(Configuration.GetSection("DatabaseSettings"));

            // Swagger
            ConfigureSwagger(services);

            // App Services
            ConfigureApplicationServices(services);
        }

        public static void ConfigureSwagger(IServiceCollection services)
        {
            var serviceProvider = services.BuildServiceProvider();
            var appName = serviceProvider.GetService<IOptions<AppSettings>>().Value.Name;
            Console.WriteLine(appName);
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new Info
                {
                    Title = appName,
                    Version = "v1",
                    Description = appName
                });
            });

            services.ConfigureSwaggerGen(options =>
            {
                options.DescribeAllEnumsAsStrings();
            });
        }

        protected abstract void ConfigureApplicationServices(IServiceCollection services);

        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
            {
                app.UseCors(builder =>
                {
                    builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
                });
            }

            app.UseMiddleware<CorrelationIdMiddleware>();

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "V1");
            });

            app.UseMvc();

        }
    }
}