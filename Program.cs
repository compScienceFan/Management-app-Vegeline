using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Isuv.ManagementApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
                    webBuilder.UseContentRoot(AppDomain.CurrentDomain.BaseDirectory);
                    if (environment != "Development")
                    {
                        webBuilder.UseKestrel(o =>
                        {
                            o.Listen(IPAddress.Loopback, 5002);
                            o.Listen(IPAddress.Loopback, 5003, l =>
                            {

                                l.UseHttps("VegeLine.pfx", "FdIKqFXvXRpT9uyhR19F");
                            });
                        });
                    }
                    webBuilder.UseStartup<Startup>();
                });
    }
}
