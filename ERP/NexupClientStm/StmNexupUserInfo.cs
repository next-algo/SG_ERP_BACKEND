using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NexupClient;

namespace ERP.NexupClientStm
{
    /// <summary>
    /// STM's own rules for the NEXUP Client Kit (STM-specific — NOT part of the kit folder):
    ///   Users.CreateTicket   → may raise tickets
    ///   Users.TicketApproval → may approve / reject, and sees the whole company's tickets
    ///   Super Admin          → everything
    /// The login name (UserName) is what STM's old SoftwareComplaints.CreatedBy held, so old tickets
    /// imported into NEXUP still belong to the same people.
    /// </summary>
    public class StmNexupUserInfo : INexupClientUserInfo
    {
        private readonly ERP.Repository.DbContext _db;
        private readonly NexupClientOptions _opt;

        public StmNexupUserInfo(ERP.Repository.DbContext db, IOptions<NexupClientOptions> opt)
        {
            _db = db;
            _opt = opt.Value;
        }

        public async Task<NexupClientUser> GetAsync(ClaimsPrincipal user)
        {
            var id = user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? user.FindFirst("nameid")?.Value;
            var role = NexupClientDefaultUserInfo.RoleOf(user);
            var u = string.IsNullOrEmpty(id) ? null : await _db.Users.AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new { x.UserName, x.TicketApproval, x.CreateTicket })
                .FirstOrDefaultAsync();

            var name = u?.UserName ?? NexupClientDefaultUserInfo.NameOf(user);
            var superAdmin = string.Equals(role, "Super Admin", StringComparison.OrdinalIgnoreCase);
            var approver = (u?.TicketApproval ?? false) || superAdmin || _opt.IsApprover(name, role);

            return new NexupClientUser
            {
                Name = name,
                Role = role,
                CanCreate = (u?.CreateTicket ?? false) || superAdmin,
                CanApprove = approver,
                SeesAll = approver || _opt.SeesAll(role),
            };
        }
    }
}
