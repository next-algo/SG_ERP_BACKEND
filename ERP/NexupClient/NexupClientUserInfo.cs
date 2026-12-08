using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace NexupClient
{
    /// <summary>What the kit needs to know about the signed-in user.</summary>
    public class NexupClientUser
    {
        public string Name { get; set; } = "";
        public string? Role { get; set; }
        /// <summary>May raise tickets.</summary>
        public bool CanCreate { get; set; } = true;
        /// <summary>May approve / reject tickets waiting for approval.</summary>
        public bool CanApprove { get; set; }
        /// <summary>Sees every ticket of the company (else only the ones they raised).</summary>
        public bool SeesAll { get; set; }
    }

    /// <summary>
    /// Decides who may create / approve / see all. The kit's default reads the JWT + appsettings lists.
    /// A client whose ERP keeps these as user settings (STM: Users.TicketApproval / CreateTicket) registers
    /// its own implementation AFTER AddNexupClient:
    ///     builder.Services.AddScoped&lt;NexupClient.INexupClientUserInfo, MyNexupUserInfo&gt;();
    /// </summary>
    public interface INexupClientUserInfo
    {
        Task<NexupClientUser> GetAsync(ClaimsPrincipal user);
    }

    public class NexupClientDefaultUserInfo : INexupClientUserInfo
    {
        private readonly NexupClientOptions _opt;
        public NexupClientDefaultUserInfo(IOptions<NexupClientOptions> opt) { _opt = opt.Value; }

        public static string NameOf(ClaimsPrincipal u) =>
            u.Identity?.Name ?? u.FindFirst("unique_name")?.Value ?? u.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "client-user";
        public static string? RoleOf(ClaimsPrincipal u) => u.FindFirst(ClaimTypes.Role)?.Value ?? u.FindFirst("role")?.Value;

        public Task<NexupClientUser> GetAsync(ClaimsPrincipal user)
        {
            var name = NameOf(user);
            var role = RoleOf(user);
            return Task.FromResult(new NexupClientUser
            {
                Name = name, Role = role, CanCreate = true,
                CanApprove = _opt.IsApprover(name, role),
                SeesAll = _opt.SeesAll(role),
            });
        }
    }
}
