using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace Api.Authentication
{
    public class Program
    {
        public static void Main (string[] args)
        {
            CreateWebHost ().Run ();
        }

        private static IWebHost CreateWebHost ()
        {
            var config = new ConfigurationBuilder ()
                .SetBasePath (Directory.GetCurrentDirectory ())
                .AddJsonFile ("appsettings.json", optional : true, reloadOnChange : true)
                .AddJsonFile ("hosting.json", optional : false, reloadOnChange : true)
                .AddEnvironmentVariables ()
                .Build ();

            var host = new WebHostBuilder ()
                .UseKestrel ()
                .UseConfiguration (config)
                .UseContentRoot (Directory.GetCurrentDirectory ())
                .UseStartup<Startup> ()
                .Build ();

            return host;
        }
    }
}