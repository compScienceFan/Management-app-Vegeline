using Isuv;
using Isuv.Services;
using Isuv.Services.Shared.Models;
using Isuv.Services.Shared.Services;
using Isuv.ManagementApp.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor.Services;
using Microsoft.AspNetCore.Authentication;
using Isuv.Services.Shared.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Isuv.ManagementApp.Authentication;

namespace Isuv.ManagementApp
{
    public class Startup
    {
        private IsuvInstance m_Instance;
        private ServerConfiguration m_Configuration;
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;

            // Isuv instance and interop with the native code
            m_Instance = new();

            // This it not standard way to load configuration but since our solution is multilanguage where different
            // implementations can share common configuration this is the best way to do it
            m_Configuration = m_Instance.GetServerConfiguration().ToJsonObject<ServerConfiguration>();
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            if (Debugger.IsAttached)
            {
                services.AddLogging(options =>
                {
                    options.AddDebug();
                    options.SetMinimumLevel(LogLevel.Trace);
                });
            }
            else
            {
                services.AddLogging(options =>
                {
                    LogLevel level = m_Instance.LogLevel switch
                    {
                        "TRACE" => LogLevel.Information,
                        "INFO" => LogLevel.Warning,
                        "WARN" => LogLevel.Warning,
                        "ERROR" => LogLevel.Error,
                        _ => LogLevel.Information
                    };
                    options.SetMinimumLevel(level);
                });
            }

            services.AddRazorPages();
            services.AddServerSideBlazor();

            services.AddLocalization();

            services.AddMudServices(config =>
            {
                config.SnackbarConfiguration.PreventDuplicates = false;
                config.SnackbarConfiguration.NewestOnTop = true;
                config.SnackbarConfiguration.ShowCloseIcon = true;
                config.SnackbarConfiguration.VisibleStateDuration = 4000;
                config.SnackbarConfiguration.HideTransitionDuration = 100;
                config.SnackbarConfiguration.ShowTransitionDuration = 100;
                config.SnackbarConfiguration.SnackbarVariant = MudBlazor.Variant.Filled;
            });
            
            services.AddSingleton(m_Instance); // Put IsuvInstance and let it continue to live as a singleton
            services.AddSingleton<LidarServiceImpl>();
            services.AddSingleton<DataSourceServiceImpl>();
            services.AddSingleton<TaskServiceImpl>();
            services.AddSingleton<BasemapServiceImpl>();
            services.AddSingleton<WorkOrderServiceImpl>();
            services.AddSingleton<GeoserverServiceImpl>();
            services.AddSingleton<VegetationServiceImpl>();
            services.AddSingleton<AssessmentServiceImpl>();
            services.AddSingleton<ApplicationServiceImpl>();
            services.AddSingleton<BasicAuthorizationServiceImpl>();
            services.AddSingleton<BearerAuthorizationServiceImpl>();
            services.AddSingleton<NegotiateAuthorizationServiceImpl>();
            services.AddHttpContextAccessor();

            services.AddAuthentication()
                    .AddScheme<AuthenticationSchemeOptions, GenericAuthenticationHandler>(AuthenticationSchemas.Default, null);

            // Override of AuthenticationStateProvider for Blazor
            services.AddScoped<AuthenticationStateProvider, AuthenticationStateService>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UsePathBase($"/{m_Instance.ManagementAppBaseEndpoint.Trim('/')}/");

            m_Configuration.IsProduction = !env.IsDevelopment();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseRequestLocalization("sl-SI");

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapBlazorHub();
                endpoints.MapFallbackToPage("/_Host");
            });
        }
    }
}
