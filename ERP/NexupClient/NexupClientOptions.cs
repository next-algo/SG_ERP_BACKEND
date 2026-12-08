// ─────────────────────────────────────────────────────────────────────────────
// NEXUP Client Kit — backend part (copy the whole NexupClient folder into the
// client's API project). Settings come from appsettings.json → "NexupClient".
// Source of truth: NEXT ALGO repo /NexupClientKit/backend/NexupClient.
// C# 10 / .NET 6+ compatible on purpose (some client ERPs are still on .NET 6).
// ─────────────────────────────────────────────────────────────────────────────
using System;
using System.Collections.Generic;
using System.Linq;

namespace NexupClient
{
    public class NexupClientOptions
    {
        public const string Section = "NexupClient";

        /// <summary>NEXT ALGO's API, e.g. https://api.next-algo.com (HTTPS only — the key travels in a header).</summary>
        public string BaseUrl { get; set; } = "https://api.next-algo.com";

        /// <summary>This client's NEXUP API key (NEXT ALGO → Customers → NEXUP card). Never sent to the browser.</summary>
        public string ApiKey { get; set; } = "";

        /// <summary>true = a new ticket waits for one of this company's approvers before it reaches NEXT ALGO.</summary>
        public bool RequireApproval { get; set; }

        /// <summary>Ticket types that skip approval even when RequireApproval is on (STM: a bug goes straight through).</summary>
        public List<string> ApprovalSkipTypes { get; set; } = new() { "bug" };

        /// <summary>Users (login names) who may approve / reject tickets. Case-insensitive.</summary>
        public List<string> Approvers { get; set; } = new();

        /// <summary>Roles whose users may approve / reject tickets (e.g. "Admin", "Super Admin").</summary>
        public List<string> ApproverRoles { get; set; } = new() { "Admin", "Super Admin" };

        /// <summary>Roles that see EVERY ticket of the company; everyone else sees only the tickets they raised.</summary>
        public List<string> SeeAllRoles { get; set; } = new() { "Admin", "Super Admin" };

        /// <summary>Largest file a user may attach (MB). Videos are usually the big ones.</summary>
        public int MaxFileMb { get; set; } = 50;

        public bool IsApprover(string? user, string? role) =>
            (!string.IsNullOrWhiteSpace(user) && Approvers.Any(a => string.Equals(a, user, StringComparison.OrdinalIgnoreCase)))
            || (!string.IsNullOrWhiteSpace(role) && ApproverRoles.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase)));

        public bool SeesAll(string? role) =>
            !string.IsNullOrWhiteSpace(role) && SeeAllRoles.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase));
    }
}
