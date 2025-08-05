using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SistemaCCL.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Radzen;
using MatBlazor;
using Blazored.LocalStorage;
using Blazored.SessionStorage;
using Blazored.Modal;
using Blazored.Modal.Services;
using SistemaCCL.iService;
using SistemaCCL.Service;
using Microsoft.AspNetCore.ResponseCompression;
using SistemaCCL.Helpers;


namespace SistemaCCL
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddRazorPages();
            services.AddServerSideBlazor();

            services.AddScoped<CustomHttpClient>();
            services.AddScoped<JsonHttpClient>();

            // Habilitar errores detallados para la configuración de SignalR
            services.AddSignalR(e =>
            {
                e.MaximumReceiveMessageSize = 2147483647;
                e.ClientTimeoutInterval = new TimeSpan(0, 2, 0);
                e.EnableDetailedErrors = true;
            });

            // Servicios de Radzen
            services.AddScoped<DialogService>();
            services.AddScoped<NotificationService>(); // Asegurar que está registrado notificaciones
            services.AddScoped<TooltipService>();
            services.AddScoped<ContextMenuService>();

            // Servicios de MatBlazor
            services.AddMatBlazor();

            // Configuración de Blazored LocalStorage y SessionStorage
            services.AddBlazoredLocalStorage(config =>
                config.JsonSerializerOptions.WriteIndented = true);
            services.AddBlazoredSessionStorage();
            services.AddBlazoredModal();

            // HTTP Client
            services.AddHttpClient();
            services.AddScoped<HttpClient>();

            services.AddScoped<IFileUpload, FileUpload>();

            // Configuración de mensajes flotantes con Mat Toaster
            services.AddScoped<ToastService>();
            //services.AddMatToaster(config =>
            //{
            //    config.Position = MatToastPosition.BottomRight;
            //    config.PreventDuplicates = true;
            //    config.NewestOnTop = true;
            //    config.ShowCloseButton = true;
            //    config.MaximumOpacity = 95;
            //    config.VisibleStateDuration = 3000;
            //});

            services.AddHostedService<CorreoBackgroundService>(); // Tareas en segundo plano
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Sincronizar licencia de Syncfusion si es necesario
            // Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Your Syncfusion License key");

            if (env.IsDevelopment())
            {
                // Habilitar página de excepciones para desarrollo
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

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapBlazorHub();
                endpoints.MapFallbackToPage("/_Host");
            });
        }
    }
}
