using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace Api.Base
{
    public abstract class ProgramBase<TStartup> where TStartup : class
    {
        protected static void MainEntryPoint(string[] args)
        {
            CreateWebHost().Run();
        }

        protected static IWebHost CreateWebHost()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile("hosting.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();

            var host = new WebHostBuilder()
                .UseKestrel()
                .UseConfiguration(config)
                .UseContentRoot(Directory.GetCurrentDirectory())
                .UseStartup<TStartup>()
                .Build();

            return host;
        }
    }
}