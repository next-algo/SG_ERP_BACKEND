using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace NexupClient
{
    public static class NexupClientSetup
    {
        /// <summary>
        /// One line in Program.cs:  builder.Services.AddNexupClient(builder.Configuration);
        /// Reads appsettings "NexupClient" and registers the HttpClient the controller uses.
        /// </summary>
        public static IServiceCollection AddNexupClient(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<NexupClientOptions>(configuration.GetSection(NexupClientOptions.Section));
            services.AddHttpClient(NexupClientController.HttpClientName, c => c.Timeout = TimeSpan.FromMinutes(3));
            // who may create / approve / see all — register your own INexupClientUserInfo AFTER this line
            // if the ERP keeps that per user (STM: Users.TicketApproval / CreateTicket)
            services.AddScoped<INexupClientUserInfo, NexupClientDefaultUserInfo>();
            return services;
        }
    }
}
