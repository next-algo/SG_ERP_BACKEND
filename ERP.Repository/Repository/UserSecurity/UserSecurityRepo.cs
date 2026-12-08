using ERP.Common;
using ERP.Common.Helper;
using Microsoft.EntityFrameworkCore;

namespace ERP.Repository.Repository
{
    /// <summary>
    /// User Security Center data: the sign-in gate (devices, Device Lock, Single Session, alerts),
    /// device approvals, per-request session state, and the admin screens.
    /// All times are stored in UTC; the screens convert to local time.
    /// </summary>
    public class UserSecurityRepo : IUserSecurityRepo
    {
        private const string SYSTEM = "SYSTEM";
        /// <summary>Tokens live 8 hours — an open session older than that is dead whatever its row says.</summary>
        private const int TOKEN_HOURS = 8;

        private readonly DbContext _db;

        public UserSecurityRepo(DbContext db)
        {
            _db = db;
        }

        // ═══════════════════════════════════════════════════════════════════════
        // Sign-in gate
        // ═══════════════════════════════════════════════════════════════════════

        public async Task<User?> GetUserWithRole(string userId)
        {
            return await _db.Users.Include(u => u.IRole).FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<LoginGateResultVM> BeginLogin(LoginGateInput input)
        {
            var now = DateTime.UtcNow;
            // Super Admin and the emergency switch are tracked but never held back.
            bool restrict = !input.IsSuperAdmin && !input.Paused;
            UserDevice? device = null;

            if (input.DeviceKeyHash == null)
            {
                // A browser still on the old frontend sends no device key.
                if (restrict && input.DeviceLock)
                    return Deny("Please reload the page (Ctrl + F5) and sign in again.");
            }
            else
            {
                device = await _db.UserDevices.FirstOrDefaultAsync(d => d.UserId == input.UserId && d.DeviceKeyHash == input.DeviceKeyHash);

                if (device == null)
                {
                    // The first device recorded for a user is their baseline, not news.
                    bool hadDevices = await _db.UserDevices.AnyAsync(d => d.UserId == input.UserId);

                    device = new UserDevice
                    {
                        UserId = input.UserId,
                        DeviceKeyHash = input.DeviceKeyHash,
                        DeviceName = input.Agent.SuggestedName,
                        DeviceType = input.Agent.SuggestedType,
                        Browser = input.Agent.Browser,
                        OS = input.Agent.OS,
                        Model = input.Agent.Model,
                        FirstIP = input.IP,
                        LastIP = input.IP,
                        LastSeen = now,
                        ApprovalStatus = UserSecurity.DEVICE_NOT_APPROVED,
                        CreationDate = now,
                        CreatedBy = SYSTEM,
                        Status = (int)Common.Status.Active,
                    };
                    _db.UserDevices.Add(device);
                    await _db.SaveChangesAsync();

                    if (hadDevices)
                        AddAlert(UserSecurity.ALERT_NEW_DEVICE, input.UserId, device.Id, input.IP, $"New device: {Describe(device)}.", now);

                    int deviceCount = await _db.UserDevices.CountAsync(d => d.UserId == input.UserId && d.ApprovalStatus != UserSecurity.DEVICE_BLOCKED);
                    if (deviceCount > input.MaxDevices)
                        AddAlert(UserSecurity.ALERT_MANY_DEVICES, input.UserId, device.Id, input.IP,
                            $"{deviceCount} devices — more than the limit of {input.MaxDevices}. Newest: {Describe(device)}.", now);
                }
                else
                {
                    device.LastIP = input.IP;
                    device.LastSeen = now;
                    device.Browser = input.Agent.Browser;
                    device.OS = input.Agent.OS;
                    device.Model ??= input.Agent.Model;
                }

                if (device.ApprovalStatus == UserSecurity.DEVICE_BLOCKED)
                {
                    AddAlert(UserSecurity.ALERT_BLOCKED_DEVICE, input.UserId, device.Id, input.IP, $"Sign-in tried on a blocked device: {Describe(device)}.", now);
                    await _db.SaveChangesAsync();
                    return Deny("This device is blocked. Please contact your admin.");
                }

                if (restrict && input.DeviceLock && device.ApprovalStatus != UserSecurity.DEVICE_APPROVED)
                {
                    // One live request per device: an older one from the same device is replaced.
                    var older = await _db.DeviceApprovalRequests
                        .Where(r => r.UserDeviceId == device.Id && r.RequestStatus == UserSecurity.REQUEST_PENDING)
                        .ToListAsync();
                    older.ForEach(r => { r.RequestStatus = UserSecurity.REQUEST_EXPIRED; r.ModificationDate = now; r.ModifiedBy = SYSTEM; });

                    var request = new DeviceApprovalRequest
                    {
                        UserId = input.UserId,
                        UserDeviceId = device.Id,
                        CodeHash = input.CodeHash,
                        TicketHash = input.TicketHash,
                        ExpiresAt = now.AddMinutes(UserSecurity.CODE_VALID_MINUTES),
                        RequestStatus = UserSecurity.REQUEST_PENDING,
                        DeviceName = device.DeviceName,
                        DeviceType = device.DeviceType,
                        IP = input.IP,
                        CreationDate = now,
                        CreatedBy = SYSTEM,
                        Status = (int)Common.Status.Active,
                    };
                    _db.DeviceApprovalRequests.Add(request);
                    await _db.SaveChangesAsync();

                    return new LoginGateResultVM
                    {
                        Outcome = LoginGateOutcome.ApprovalRequired,
                        Approval = new DeviceApprovalPendingVM
                        {
                            RequestId = request.Id,
                            Code = input.Code,
                            Ticket = input.Ticket,
                            ExpiresAt = request.ExpiresAt,
                            DeviceName = device.DeviceName,
                            DeviceType = device.DeviceType,
                            IsMobile = input.Agent.IsMobile || input.Agent.IsTablet,
                        },
                    };
                }
            }

            await CheckUncommonIp(input.UserId, device?.Id, input.IP, now);

            var ended = await OpenSession(input.UserId, device, input.IP, input.SessionId, restrict && input.SingleSession, now);
            await _db.SaveChangesAsync();

            return new LoginGateResultVM { Outcome = LoginGateOutcome.Allow, SessionId = input.SessionId, EndedSessions = ended };
        }

        public async Task<DeviceApprovalPollResultVM> PollApproval(DeviceApprovalPollVM poll, string ticketHash, string newSessionId, bool paused)
        {
            var now = DateTime.UtcNow;
            var request = await _db.DeviceApprovalRequests.FirstOrDefaultAsync(r => r.Id == poll.RequestId);

            // Wrong or missing ticket looks exactly like a missing request.
            if (request == null || !FixedEquals(request.TicketHash, ticketHash))
                return new DeviceApprovalPollResultVM { Status = UserSecurity.REQUEST_EXPIRED, Message = "This request was not found. Please sign in again." };

            if (request.RequestStatus == UserSecurity.REQUEST_PENDING && now > request.ExpiresAt)
            {
                request.RequestStatus = UserSecurity.REQUEST_EXPIRED;
                request.ModificationDate = now;
                request.ModifiedBy = SYSTEM;
                await _db.SaveChangesAsync();
            }

            switch (request.RequestStatus)
            {
                case UserSecurity.REQUEST_PENDING:
                    // Keep what the user has typed so far, so the admin sees it.
                    var name = CleanName(poll.DeviceName);
                    var type = CleanType(poll.DeviceType);
                    if (name != null && name != request.DeviceName) request.DeviceName = name;
                    if (type != null && type != request.DeviceType) request.DeviceType = type;
                    await _db.SaveChangesAsync();
                    return new DeviceApprovalPollResultVM { Status = UserSecurity.REQUEST_PENDING };

                case UserSecurity.REQUEST_REJECTED:
                    return new DeviceApprovalPollResultVM { Status = UserSecurity.REQUEST_REJECTED, Message = "Your admin did not approve this device." };

            }

            var device = await _db.UserDevices.FirstOrDefaultAsync(d => d.Id == request.UserDeviceId);
            var deviceApproved = device != null && device.ApprovalStatus == UserSecurity.DEVICE_APPROVED;

            if (request.RequestStatus != UserSecurity.REQUEST_APPROVED)
            {
                // Used / ended / replaced by a newer sign-in, yet this device is approved now (STM-1384): the
                // screen missed its sign-in (answer lost, a second Sign In click replaced this request, the
                // admin approved the newer code…). The ticket proves it is the same waiting screen of the same
                // browser, so let it in instead of showing "expired" — but only shortly after the code's time.
                if (!deviceApproved || now > request.ExpiresAt.AddMinutes(10))
                {
                    var replaced = request.RequestStatus == UserSecurity.REQUEST_EXPIRED && now < request.ExpiresAt;
                    return new DeviceApprovalPollResultVM
                    {
                        Status = UserSecurity.REQUEST_EXPIRED,
                        Message = replaced
                            ? "A newer sign-in replaced this code. Use the code on the newest screen, or sign in again."
                            : "This code has expired. Please sign in again for a new code.",
                    };
                }
            }

            // Approved: sign the waiting screen in.
            var user = await GetUserWithRole(request.UserId);
            if (user == null || user.Status != (int)Common.Status.Active)
                return new DeviceApprovalPollResultVM { Status = UserSecurity.REQUEST_EXPIRED, Message = "This user is not active." };

            if (!deviceApproved || device == null)
                return new DeviceApprovalPollResultVM { Status = UserSecurity.REQUEST_EXPIRED, Message = "This device is no longer approved. Please sign in again." };

            request.RequestStatus = UserSecurity.REQUEST_USED;
            request.ModificationDate = now;
            request.ModifiedBy = SYSTEM;
            device.LastSeen = now;

            bool single = user.SingleSession && !paused && user.IRole?.Name != Roles.SuperAdmin;
            var ended = await OpenSession(user.Id, device, request.IP, newSessionId, single, now);
            await _db.SaveChangesAsync();

            return new DeviceApprovalPollResultVM
            {
                Status = UserSecurity.REQUEST_APPROVED,
                UserId = user.Id,
                SessionId = newSessionId,
                EndedSessions = ended,
            };
        }

        public async Task<SessionStateVM> GetSessionState(string sessionId)
        {
            var row = await _db.UserLoginSessions.AsNoTracking()
                .Where(s => s.Id == sessionId)
                .Select(s => new
                {
                    s.EndedAt,
                    s.EndReason,
                    Hash = _db.UserDevices.Where(d => d.Id == s.UserDeviceId).Select(d => d.DeviceKeyHash).FirstOrDefault(),
                })
                .FirstOrDefaultAsync();

            if (row == null)
                return new SessionStateVM { Exists = false };

            return new SessionStateVM { Exists = true, Active = row.EndedAt == null, EndReason = row.EndReason, DeviceKeyHash = row.Hash };
        }

        public async Task TouchSession(string sessionId, string? ip)
        {
            var now = DateTime.UtcNow;
            await _db.UserLoginSessions.Where(s => s.Id == sessionId && s.EndedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.LastSeen, now).SetProperty(x => x.IP, x => ip ?? x.IP));
        }

        public async Task EndOwnSession(string sessionId)
        {
            var now = DateTime.UtcNow;
            await _db.UserLoginSessions.Where(s => s.Id == sessionId && s.EndedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.EndedAt, now).SetProperty(x => x.EndReason, UserSecurity.END_LOGOUT));
        }

        /// <summary>
        /// Records the new session. With Single Session, open sessions of the user on OTHER devices
        /// end (the same browser's other tabs share its device and stay). An alert is raised only when
        /// a closed session was actually in use, not for one left open since the morning.
        /// </summary>
        private async Task<List<EndedSessionVM>> OpenSession(string userId, UserDevice? device, string? ip, string sessionId, bool single, DateTime now)
        {
            var ended = new List<EndedSessionVM>();

            if (single)
            {
                var since = now.AddHours(-TOKEN_HOURS);
                int? deviceId = device?.Id;
                var others = await _db.UserLoginSessions
                    .Where(s => s.UserId == userId && s.EndedAt == null && s.CreationDate >= since
                                && (deviceId == null || s.UserDeviceId == null || s.UserDeviceId != deviceId))
                    .ToListAsync();

                var replacedInUse = new List<string>();
                var deviceText = device != null ? Describe(device) : "a device";
                var when = _DateTime.Now().ToString("dd-MMM hh:mm tt");

                foreach (var s in others)
                {
                    s.EndedAt = now;
                    s.EndReason = UserSecurity.END_REPLACED;
                    s.EndedBy = SYSTEM;
                    ended.Add(new EndedSessionVM
                    {
                        SessionId = s.Id,
                        UserId = userId,
                        Reason = UserSecurity.END_REPLACED,
                        Message = $"Your account was signed in on another device ({deviceText}, IP {ip ?? "unknown"}) at {when}. This session was closed. If this was not you, contact your admin.",
                    });

                    if (s.LastSeen >= now.AddMinutes(-UserSecurity.ONLINE_MINUTES))
                    {
                        var oldDevice = s.UserDeviceId == null ? null : await _db.UserDevices.FindAsync(s.UserDeviceId.Value);
                        replacedInUse.Add($"{(oldDevice != null ? Describe(oldDevice) : "an older browser")} (IP {s.IP ?? "unknown"})");
                    }
                }

                if (replacedInUse.Count > 0)
                    AddAlert(UserSecurity.ALERT_SESSION_REPLACED, userId, device?.Id, ip,
                        $"Signed in on {deviceText} (IP {ip ?? "unknown"}) while in use on {string.Join(", ", replacedInUse)} — that session was closed.", now);
            }

            _db.UserLoginSessions.Add(new UserLoginSession
            {
                Id = sessionId,
                UserId = userId,
                UserDeviceId = device?.Id,
                IP = ip,
                LastSeen = now,
                CreationDate = now,
                CreatedBy = SYSTEM,
                Status = (int)Common.Status.Active,
            });

            return ended;
        }

        /// <summary>
        /// Branch IPs are not fixed, so "uncommon" is judged live: what IP are the other users of this
        /// user's branch on right now? Only for single-branch users (head-office staff span many).
        /// </summary>
        private async Task CheckUncommonIp(string userId, int? deviceId, string? ip, DateTime now)
        {
            if (string.IsNullOrEmpty(ip))
                return;

            var (branch, ips) = await BranchNetworkNow(userId, now);
            if (branch == null || ips.Count == 0 || ips.Contains(ip))
                return;

            // One alert per user and IP every 12 hours is enough.
            var since = now.AddHours(-12);
            if (await _db.UserSecurityAlerts.AnyAsync(a => a.UserId == userId && a.AlertType == UserSecurity.ALERT_UNCOMMON_IP && a.IP == ip && a.CreationDate >= since))
                return;

            AddAlert(UserSecurity.ALERT_UNCOMMON_IP, userId, deviceId, ip,
                $"Signed in from IP {ip}; branch {branch} devices are on {string.Join(", ", ips)} right now.", now);
        }

        /// <summary>The user's only branch and the IPs its other users are online from, or (null, empty).</summary>
        private async Task<(string? Branch, List<string> Ips)> BranchNetworkNow(string userId, DateTime now)
        {
            var branches = await _db.UserBranches.Where(b => b.UserId == userId).Select(b => b.BranchCode).Distinct().ToListAsync();
            if (branches.Count != 1 || branches[0] == null)
                return (null, new List<string>());

            var branch = branches[0]!;
            var since = now.AddMinutes(-UserSecurity.ONLINE_MINUTES);

            // Users of this branch who have no other branch.
            var peers = _db.UserBranches
                .Where(b => b.BranchCode == branch && !_db.UserBranches.Any(o => o.UserId == b.UserId && o.BranchCode != branch))
                .Select(b => b.UserId);

            var ips = await _db.UserLoginSessions
                .Where(s => s.EndedAt == null && s.LastSeen >= since && s.UserId != userId && s.IP != null && peers.Contains(s.UserId))
                .Select(s => s.IP!)
                .Distinct()
                .ToListAsync();

            return (branch, ips);
        }

        // ═══════════════════════════════════════════════════════════════════════
        // User Security Center — lists
        // ═══════════════════════════════════════════════════════════════════════

        public async Task<SecurityOverviewVM> GetOverview()
        {
            var now = DateTime.UtcNow;
            var onlineSince = now.AddMinutes(-UserSecurity.ONLINE_MINUTES);

            var overview = new SecurityOverviewVM
            {
                OnlineNow = await _db.UserLoginSessions.Where(s => s.EndedAt == null && s.LastSeen >= onlineSince).Select(s => s.UserId).Distinct().CountAsync(),
                PendingApprovals = await _db.DeviceApprovalRequests.CountAsync(r => r.RequestStatus == UserSecurity.REQUEST_PENDING && r.ExpiresAt > now),
                OpenAlerts = await _db.UserSecurityAlerts.CountAsync(a => a.ReviewStatus == UserSecurity.ALERT_OPEN),
                ActiveUsers = await _db.Users.CountAsync(u => u.Status == (int)Common.Status.Active),
                DeviceLockUsers = await _db.Users.CountAsync(u => u.Status == (int)Common.Status.Active && u.DeviceLock),
                SingleSessionOffUsers = await _db.Users.CountAsync(u => u.Status == (int)Common.Status.Active && !u.SingleSession),
                BlockedDevices = await _db.UserDevices.CountAsync(d => d.ApprovalStatus == UserSecurity.DEVICE_BLOCKED),
            };

            overview.RecentAlerts = await AlertRows(_db.UserSecurityAlerts.Where(a => a.ReviewStatus == UserSecurity.ALERT_OPEN))
                .OrderByDescending(a => a.RaisedAt).Take(8).ToListAsync();

            overview.PendingRequests = await (
                from r in _db.DeviceApprovalRequests
                join u in _db.Users on r.UserId equals u.Id
                where r.RequestStatus == UserSecurity.REQUEST_PENDING && r.ExpiresAt > now
                orderby r.CreationDate descending
                select new SecurityPendingRequestVM
                {
                    UserId = r.UserId,
                    UserName = u.UserName,
                    FullName = (u.FirstName ?? "") + " " + (u.LastName ?? ""),
                    DeviceName = r.DeviceName,
                    DeviceType = r.DeviceType,
                    IP = r.IP,
                    AskedAt = r.CreationDate,
                    ExpiresAt = r.ExpiresAt,
                }).Take(20).ToListAsync();

            overview.OnlineSessions = await _db.UserLoginSessions.CountAsync(s => s.EndedAt == null && s.LastSeen >= onlineSince);
            overview.DeviceCount = await _db.UserDevices.Select(d => d.DeviceKeyHash).Distinct().CountAsync();
            overview.SingleSessionOnUsers = overview.ActiveUsers - overview.SingleSessionOffUsers;

            // Today = the local day; sessions are stored in UTC.
            var offset = _DateTime.GetUTCOffset();
            var todayStart = _DateTime.Now().Date.AddHours(-offset);
            var startsToday = await _db.UserLoginSessions.Where(s => s.CreationDate >= todayStart).Select(s => s.CreationDate).ToListAsync();
            foreach (var t in startsToday)
                overview.SignInsTodayByHour[(t.Hour + offset + 24) % 24]++;
            overview.SignInsToday = startsToday.Count;

            overview.Activity = await RecentActivity(now);
            return overview;
        }

        /// <summary>Newest sign-ins, waiting devices and alerts of the last day, merged newest first.</summary>
        private async Task<List<SecurityActivityVM>> RecentActivity(DateTime now)
        {
            const int take = 15;
            var since = now.AddDays(-1);

            var signIns = await (
                from s in _db.UserLoginSessions.AsNoTracking()
                join u in _db.Users on s.UserId equals u.Id
                join d0 in _db.UserDevices on s.UserDeviceId equals (int?)d0.Id into dj
                from d in dj.DefaultIfEmpty()
                where s.CreationDate >= since
                orderby s.CreationDate descending
                select new SecurityActivityVM
                {
                    At = s.CreationDate,
                    Kind = "SIGN_IN",
                    UserId = s.UserId,
                    UserName = u.UserName,
                    DeviceName = d != null ? d.DeviceName : null,
                    DeviceType = d != null ? d.DeviceType : null,
                    IP = s.IP,
                }).Take(take).ToListAsync();

            var waiting = await (
                from r in _db.DeviceApprovalRequests.AsNoTracking()
                join u in _db.Users on r.UserId equals u.Id
                where r.RequestStatus == UserSecurity.REQUEST_PENDING && r.ExpiresAt > now
                orderby r.CreationDate descending
                select new SecurityActivityVM
                {
                    At = r.CreationDate,
                    Kind = "WAITING",
                    UserId = r.UserId,
                    UserName = u.UserName,
                    DeviceName = r.DeviceName,
                    DeviceType = r.DeviceType,
                    IP = r.IP,
                }).Take(take).ToListAsync();

            var alerts = await AlertRows(_db.UserSecurityAlerts.Where(a => a.CreationDate >= since))
                .OrderByDescending(a => a.RaisedAt).Take(take)
                .Select(a => new SecurityActivityVM
                {
                    At = a.RaisedAt,
                    Kind = a.AlertType,
                    UserId = a.UserId,
                    UserName = a.UserName,
                    DeviceName = a.DeviceName,
                    DeviceType = a.DeviceType,
                    IP = a.IP,
                    Details = a.Details,
                }).ToListAsync();

            return signIns.Concat(waiting).Concat(alerts).OrderByDescending(x => x.At).Take(take).ToList();
        }

        public async Task<SecurityUserListVM> GetUsers(SecurityUserQueryVM query)
        {
            var rows = await UserRows(null);

            var list = new SecurityUserListVM
            {
                AllCount = rows.Count,
                OnlineCount = rows.Count(r => r.Online),
                LockOnCount = rows.Count(r => r.DeviceLock),
                SingleOffCount = rows.Count(r => !r.SingleSession),
                PendingCount = rows.Count(r => r.PendingRequests > 0),
                AlertsCount = rows.Count(r => r.OpenAlerts > 0),
            };

            var search = (query.Search ?? "").Trim().ToUpper();
            IEnumerable<SecurityUserRowVM> filtered = rows;
            if (search != "")
                filtered = filtered.Where(r => (r.UserName ?? "").ToUpper().Contains(search) || (r.FullName ?? "").ToUpper().Contains(search));
            if (!string.IsNullOrWhiteSpace(query.BranchCode))
                filtered = filtered.Where(r => (", " + (r.Branches ?? "") + ",").Contains(", " + query.BranchCode.Trim() + ","));
            if (!string.IsNullOrWhiteSpace(query.RoleName))
                filtered = filtered.Where(r => r.RoleName == query.RoleName);

            filtered = (query.Filter ?? "ALL").ToUpper() switch
            {
                "ONLINE" => filtered.Where(r => r.Online),
                "LOCK_ON" => filtered.Where(r => r.DeviceLock),
                "SINGLE_OFF" => filtered.Where(r => !r.SingleSession),
                "PENDING" => filtered.Where(r => r.PendingRequests > 0),
                "ALERTS" => filtered.Where(r => r.OpenAlerts > 0),
                _ => filtered,
            };

            list.Rows = filtered
                .OrderByDescending(r => r.PendingRequests > 0)
                .ThenByDescending(r => r.OpenAlerts)
                .ThenByDescending(r => r.Online)
                .ThenBy(r => r.UserName)
                .ToList();
            return list;
        }

        public async Task<SecurityUserDetailVM?> GetUserDetail(string userId)
        {
            var row = (await UserRows(userId)).FirstOrDefault();
            if (row == null)
                return null;

            var now = DateTime.UtcNow;
            var detail = new SecurityUserDetailVM
            {
                User = row,
                Devices = await DeviceRows(_db.UserDevices.Where(d => d.UserId == userId)),
                Alerts = await AlertRows(_db.UserSecurityAlerts.Where(a => a.UserId == userId)).OrderByDescending(a => a.RaisedAt).Take(30).ToListAsync(),
                Sessions = await SessionRows(_db.UserLoginSessions.Where(s => s.UserId == userId && s.CreationDate >= now.AddDays(-14)), 40),
            };

            // Sign-ins by hour of day (local time), last 14 days.
            var offset = _DateTime.GetUTCOffset();
            var starts = await _db.UserLoginSessions.Where(s => s.UserId == userId && s.CreationDate >= now.AddDays(-14)).Select(s => s.CreationDate).ToListAsync();
            foreach (var t in starts)
                detail.SignInsByHour[(t.Hour + offset + 24) % 24]++;

            return detail;
        }

        public async Task<SecurityDeviceListVM> GetDevices(SecurityDeviceQueryVM query)
        {
            var devices = await DeviceRows(_db.UserDevices);

            var groups = devices
                .GroupBy(d => d.DeviceGroup)
                .Select(g =>
                {
                    var latest = g.OrderByDescending(d => d.LastSeen ?? d.FirstSeen).First();
                    return new SecurityDeviceGroupVM
                    {
                        DeviceGroup = g.Key,
                        DeviceName = latest.DeviceName,
                        DeviceType = latest.DeviceType,
                        Browser = latest.Browser,
                        OS = latest.OS,
                        Model = latest.Model,
                        LastIP = latest.LastIP,
                        LastSeen = latest.LastSeen,
                        Online = g.Any(d => d.Online),
                        UserCount = g.Count(),
                        Users = g.OrderByDescending(d => d.LastSeen ?? d.FirstSeen).ToList(),
                    };
                })
                .ToList();

            var list = new SecurityDeviceListVM
            {
                AllCount = groups.Count,
                ApprovedCount = groups.Count(g => g.Users.Any(u => u.ApprovalStatus == UserSecurity.DEVICE_APPROVED)),
                NotApprovedCount = groups.Count(g => g.Users.All(u => u.ApprovalStatus == UserSecurity.DEVICE_NOT_APPROVED)),
                BlockedCount = groups.Count(g => g.Users.Any(u => u.ApprovalStatus == UserSecurity.DEVICE_BLOCKED)),
                MobileCount = groups.Count(g => g.DeviceType == UserSecurity.TYPE_MOBILE || g.DeviceType == UserSecurity.TYPE_TABLET),
                LaptopCount = groups.Count(g => g.DeviceType == UserSecurity.TYPE_LAPTOP),
                PcCount = groups.Count(g => g.DeviceType == UserSecurity.TYPE_PC),
                SharedCount = groups.Count(g => g.UserCount > 1),
            };

            var search = (query.Search ?? "").Trim().ToUpper();
            IEnumerable<SecurityDeviceGroupVM> filtered = groups;
            if (search != "")
                filtered = filtered.Where(g => (g.DeviceName ?? "").ToUpper().Contains(search)
                                               || (g.LastIP ?? "").Contains(search)
                                               || g.Users.Any(u => (u.UserName ?? "").ToUpper().Contains(search) || (u.FullName ?? "").ToUpper().Contains(search)));

            filtered = (query.Filter ?? "ALL").ToUpper() switch
            {
                "APPROVED" => filtered.Where(g => g.Users.Any(u => u.ApprovalStatus == UserSecurity.DEVICE_APPROVED)),
                "NOT_APPROVED" => filtered.Where(g => g.Users.All(u => u.ApprovalStatus == UserSecurity.DEVICE_NOT_APPROVED)),
                "BLOCKED" => filtered.Where(g => g.Users.Any(u => u.ApprovalStatus == UserSecurity.DEVICE_BLOCKED)),
                "MOBILE" => filtered.Where(g => g.DeviceType == UserSecurity.TYPE_MOBILE || g.DeviceType == UserSecurity.TYPE_TABLET),
                "LAPTOP" => filtered.Where(g => g.DeviceType == UserSecurity.TYPE_LAPTOP),
                "PC" => filtered.Where(g => g.DeviceType == UserSecurity.TYPE_PC),
                "SHARED" => filtered.Where(g => g.UserCount > 1),
                _ => filtered,
            };

            list.Rows = filtered.OrderByDescending(g => g.Online).ThenByDescending(g => g.LastSeen).ToList();
            return list;
        }

        public async Task<List<SecuritySessionVM>> GetLiveSessions(SecuritySessionQueryVM query)
        {
            var since = DateTime.UtcNow.AddMinutes(-UserSecurity.ONLINE_MINUTES);
            var rows = await SessionRows(_db.UserLoginSessions.Where(s => s.EndedAt == null && s.LastSeen >= since), 1000);

            await FillBranchNetwork(rows);

            var search = (query.Search ?? "").Trim().ToUpper();
            IEnumerable<SecuritySessionVM> filtered = rows;
            if (search != "")
                filtered = filtered.Where(s => (s.UserName ?? "").ToUpper().Contains(search) || (s.FullName ?? "").ToUpper().Contains(search)
                                               || (s.IP ?? "").Contains(search) || (s.DeviceName ?? "").ToUpper().Contains(search));

            filtered = (query.Filter ?? "ALL").ToUpper() switch
            {
                "MOBILE" => filtered.Where(s => s.DeviceType == UserSecurity.TYPE_MOBILE || s.DeviceType == UserSecurity.TYPE_TABLET),
                "DESKTOP" => filtered.Where(s => s.DeviceType != UserSecurity.TYPE_MOBILE && s.DeviceType != UserSecurity.TYPE_TABLET),
                "UNCOMMON_IP" => filtered.Where(s => s.BranchNetwork == false),
                _ => filtered,
            };

            return filtered.OrderByDescending(s => s.LastSeen).ToList();
        }

        public async Task<SecurityAlertListVM> GetAlerts(SecurityAlertQueryVM query)
        {
            var offset = _DateTime.GetUTCOffset();
            var from = query.From.Date.AddHours(-offset);
            var to = query.To.Date.AddDays(1).AddHours(-offset);

            var inRange = _db.UserSecurityAlerts.Where(a => a.CreationDate >= from && a.CreationDate < to);

            var list = new SecurityAlertListVM
            {
                OpenCount = await _db.UserSecurityAlerts.CountAsync(a => a.ReviewStatus == UserSecurity.ALERT_OPEN),
                CountByType = await inRange.GroupBy(a => a.AlertType).Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count),
            };

            var status = (query.Status ?? "OPEN").ToUpper();
            if (status == "OPEN") inRange = inRange.Where(a => a.ReviewStatus == UserSecurity.ALERT_OPEN);
            else if (status == "REVIEWED") inRange = inRange.Where(a => a.ReviewStatus == UserSecurity.ALERT_REVIEWED);

            if (!string.IsNullOrWhiteSpace(query.AlertType) && query.AlertType.ToUpper() != "ALL")
                inRange = inRange.Where(a => a.AlertType == query.AlertType);

            var rows = await AlertRows(inRange).OrderByDescending(a => a.RaisedAt).Take(1000).ToListAsync();

            var search = (query.Search ?? "").Trim().ToUpper();
            if (search != "")
                rows = rows.Where(a => (a.UserName ?? "").ToUpper().Contains(search) || (a.FullName ?? "").ToUpper().Contains(search)
                                       || (a.IP ?? "").Contains(search) || (a.Details ?? "").ToUpper().Contains(search)).ToList();

            list.Rows = rows;
            return list;
        }

        public async Task<int> ReviewAlerts(List<int> alertIds, string admin)
        {
            var now = DateTime.UtcNow;
            return await _db.UserSecurityAlerts
                .Where(a => alertIds.Contains(a.Id) && a.ReviewStatus == UserSecurity.ALERT_OPEN)
                .ExecuteUpdateAsync(a => a
                    .SetProperty(x => x.ReviewStatus, UserSecurity.ALERT_REVIEWED)
                    .SetProperty(x => x.ReviewedBy, admin)
                    .SetProperty(x => x.ReviewedAt, now));
        }

        // ═══════════════════════════════════════════════════════════════════════
        // User Security Center — actions
        // ═══════════════════════════════════════════════════════════════════════

        public async Task<ApprovalLookupResultVM?> FindApprovalRequest(string userId, string codeHash)
        {
            var now = DateTime.UtcNow;
            var pending = await _db.DeviceApprovalRequests
                .Where(r => r.UserId == userId && r.RequestStatus == UserSecurity.REQUEST_PENDING && r.ExpiresAt > now)
                .ToListAsync();

            var request = pending.FirstOrDefault(r => FixedEquals(r.CodeHash, codeHash));
            if (request == null)
                return null;

            var user = await _db.Users.AsNoTracking().FirstAsync(u => u.Id == userId);
            var device = await _db.UserDevices.AsNoTracking().FirstOrDefaultAsync(d => d.Id == request.UserDeviceId);
            var (branch, ips) = await BranchNetworkNow(userId, now);

            return new ApprovalLookupResultVM
            {
                RequestId = request.Id,
                UserId = userId,
                UserName = user.UserName,
                FullName = ((user.FirstName ?? "") + " " + (user.LastName ?? "")).Trim(),
                DeviceName = request.DeviceName,
                DeviceType = request.DeviceType,
                Browser = device?.Browser,
                OS = device?.OS,
                Model = device?.Model,
                IP = request.IP,
                BranchNetwork = branch == null || ips.Count == 0 || request.IP == null ? null : ips.Contains(request.IP),
                AskedAt = request.CreationDate,
                ExpiresAt = request.ExpiresAt,
                ApprovedDevices = await DeviceRows(_db.UserDevices.Where(d => d.UserId == userId && d.ApprovalStatus == UserSecurity.DEVICE_APPROVED)),
                OtherPendingRequests = pending.Count - 1,
            };
        }

        public async Task<SecurityActionResultVM> DecideApproval(ApprovalDecisionVM decision, string codeHash, string admin)
        {
            var now = DateTime.UtcNow;
            var request = await _db.DeviceApprovalRequests.FirstOrDefaultAsync(r => r.Id == decision.RequestId);

            if (request == null || request.RequestStatus != UserSecurity.REQUEST_PENDING || request.ExpiresAt <= now || !FixedEquals(request.CodeHash, codeHash))
                throw new Exception("This request is no longer waiting, or the code does not match. Ask the user for the code on their screen.");

            var device = await _db.UserDevices.FirstOrDefaultAsync(d => d.Id == request.UserDeviceId)
                         ?? throw new Exception("The device of this request was not found.");

            request.DecidedBy = admin;
            request.DecidedAt = now;
            request.ModificationDate = now;
            request.ModifiedBy = admin;

            if (!decision.Approve)
            {
                request.RequestStatus = UserSecurity.REQUEST_REJECTED;
                await _db.SaveChangesAsync();
                return new SecurityActionResultVM { Message = "Request rejected." };
            }

            if (device.ApprovalStatus == UserSecurity.DEVICE_BLOCKED)
                throw new Exception("This device is blocked. Unblock it first.");

            request.RequestStatus = UserSecurity.REQUEST_APPROVED;
            device.ApprovalStatus = UserSecurity.DEVICE_APPROVED;
            device.ApprovedBy = admin;
            device.ApprovedAt = now;
            device.DeviceName = CleanName(decision.DeviceName) ?? request.DeviceName ?? device.DeviceName;
            device.DeviceType = CleanType(decision.DeviceType) ?? request.DeviceType ?? device.DeviceType;
            device.ModificationDate = now;
            device.ModifiedBy = admin;

            await _db.SaveChangesAsync();
            return new SecurityActionResultVM { Message = $"Device approved: {Describe(device)}." };
        }

        public async Task<SecurityActionResultVM> SetUserSwitches(UserSecuritySwitchVM model, string admin)
        {
            var now = DateTime.UtcNow;
            var users = await _db.Users.Include(u => u.IRole).Where(u => model.UserIds.Contains(u.Id)).ToListAsync();
            var result = new SecurityActionResultVM();
            int changed = 0, skipped = 0;

            foreach (var user in users)
            {
                // Super Admin is never restricted — nothing to switch.
                if (user.IRole?.Name == Roles.SuperAdmin)
                {
                    skipped++;
                    continue;
                }

                if (model.SingleSession.HasValue && user.SingleSession != model.SingleSession.Value)
                {
                    user.SingleSession = model.SingleSession.Value;
                    changed++;
                }

                if (model.DeviceLock.HasValue && user.DeviceLock != model.DeviceLock.Value)
                {
                    user.DeviceLock = model.DeviceLock.Value;
                    changed++;

                    if (user.DeviceLock)
                    {
                        // Turning the lock on approves nothing: every device, old or new, asks for a code,
                        // and whoever is signed in now (possibly with a shared password) is signed out.
                        await _db.UserDevices.Where(d => d.UserId == user.Id && d.ApprovalStatus == UserSecurity.DEVICE_APPROVED)
                            .ExecuteUpdateAsync(d => d.SetProperty(x => x.ApprovalStatus, UserSecurity.DEVICE_NOT_APPROVED)
                                                      .SetProperty(x => x.ModifiedBy, admin)
                                                      .SetProperty(x => x.ModificationDate, now));
                        await ExpirePending(user.Id, null, now, admin);
                        result.EndedSessions.AddRange(await EndOpenSessions(s => s.UserId == user.Id, UserSecurity.END_DEVICE_LOCK_ON, admin, now,
                            "Device Lock was turned on for your account. Sign in again — this device must be approved with a code."));
                    }
                    else
                    {
                        await ExpirePending(user.Id, null, now, admin);
                    }
                }

                user.ModificationDate = now;
                user.ModifiedBy = admin;
            }

            await _db.SaveChangesAsync();
            result.Message = skipped > 0 ? $"Saved. Super Admin is never restricted ({skipped} skipped)." : "Saved.";
            return result;
        }

        public async Task<SecurityActionResultVM> DeviceAction(DeviceActionVM model, string admin)
        {
            var now = DateTime.UtcNow;
            var device = await _db.UserDevices.FirstOrDefaultAsync(d => d.Id == model.DeviceId)
                         ?? throw new Exception("Device not found.");
            var result = new SecurityActionResultVM();

            switch ((model.Action ?? "").ToUpper())
            {
                case "RENAME":
                    device.DeviceName = CleanName(model.DeviceName) ?? throw new Exception("Please enter a device name (up to 40 characters).");
                    if (model.DeviceType != null)
                        device.DeviceType = CleanType(model.DeviceType) ?? throw new Exception("Please pick the device type.");
                    result.Message = "Device renamed.";
                    break;

                case "BLOCK":
                    device.ApprovalStatus = UserSecurity.DEVICE_BLOCKED;
                    await ExpirePending(device.UserId, device.Id, now, admin);
                    result.EndedSessions = await EndOpenSessions(s => s.UserDeviceId == device.Id, UserSecurity.END_DEVICE_BLOCKED, admin, now,
                        "This device was blocked by your admin.");
                    result.Message = "Device blocked and signed out.";
                    break;

                case "UNBLOCK":
                    if (device.ApprovalStatus == UserSecurity.DEVICE_BLOCKED)
                        device.ApprovalStatus = UserSecurity.DEVICE_NOT_APPROVED;
                    result.Message = "Device unblocked. With Device Lock on it will ask for a code again.";
                    break;

                case "REMOVE":
                    device.ApprovalStatus = UserSecurity.DEVICE_NOT_APPROVED;
                    device.ApprovedBy = null;
                    device.ApprovedAt = null;
                    result.EndedSessions = await EndOpenSessions(s => s.UserDeviceId == device.Id, UserSecurity.END_DEVICE_REMOVED, admin, now,
                        "This device was removed by your admin.");
                    result.Message = "Approval removed and the device signed out. With Device Lock on it will ask for a code again.";
                    break;

                case "LOGOUT":
                    result.EndedSessions = await EndOpenSessions(s => s.UserDeviceId == device.Id, UserSecurity.END_ADMIN, admin, now,
                        "You were signed out by your admin.");
                    result.Message = "Device signed out.";
                    break;

                default:
                    throw new Exception("Unknown action.");
            }

            device.ModificationDate = now;
            device.ModifiedBy = admin;
            await _db.SaveChangesAsync();
            return result;
        }

        public async Task<SecurityActionResultVM> EndSessions(EndSessionsVM model, string admin)
        {
            var now = DateTime.UtcNow;
            List<EndedSessionVM> ended;

            if (!string.IsNullOrWhiteSpace(model.SessionId))
                ended = await EndOpenSessions(s => s.Id == model.SessionId, UserSecurity.END_ADMIN, admin, now, "You were signed out by your admin.");
            else if (!string.IsNullOrWhiteSpace(model.UserId))
                ended = await EndOpenSessions(s => s.UserId == model.UserId, UserSecurity.END_ADMIN, admin, now, "You were signed out by your admin.");
            else
                throw new Exception("Nothing to sign out.");

            await _db.SaveChangesAsync();
            return new SecurityActionResultVM
            {
                Message = ended.Count == 0 ? "No open session to sign out." : $"{ended.Count} session(s) signed out.",
                EndedSessions = ended,
            };
        }

        // ═══════════════════════════════════════════════════════════════════════
        // Helpers
        // ═══════════════════════════════════════════════════════════════════════

        private async Task<List<EndedSessionVM>> EndOpenSessions(System.Linq.Expressions.Expression<Func<UserLoginSession, bool>> which,
            string reason, string by, DateTime now, string message)
        {
            var sessions = await _db.UserLoginSessions.Where(s => s.EndedAt == null).Where(which).ToListAsync();
            foreach (var s in sessions)
            {
                s.EndedAt = now;
                s.EndReason = reason;
                s.EndedBy = by;
            }
            return sessions.Select(s => new EndedSessionVM { SessionId = s.Id, UserId = s.UserId, Reason = reason, Message = message }).ToList();
        }

        private async Task ExpirePending(string userId, int? deviceId, DateTime now, string by)
        {
            await _db.DeviceApprovalRequests
                .Where(r => r.UserId == userId && r.RequestStatus == UserSecurity.REQUEST_PENDING && (deviceId == null || r.UserDeviceId == deviceId))
                .ExecuteUpdateAsync(r => r.SetProperty(x => x.RequestStatus, UserSecurity.REQUEST_EXPIRED)
                                          .SetProperty(x => x.ModifiedBy, by)
                                          .SetProperty(x => x.ModificationDate, now));
        }

        private void AddAlert(string type, string userId, int? deviceId, string? ip, string details, DateTime now)
        {
            _db.UserSecurityAlerts.Add(new UserSecurityAlert
            {
                AlertType = type,
                UserId = userId,
                UserDeviceId = deviceId,
                IP = ip,
                Details = details,
                ReviewStatus = UserSecurity.ALERT_OPEN,
                CreationDate = now,
                CreatedBy = SYSTEM,
                Status = (int)Common.Status.Active,
            });
        }

        /// <summary>One row per user with switches and counts — the Users tab and the detail header.</summary>
        private async Task<List<SecurityUserRowVM>> UserRows(string? onlyUserId)
        {
            var now = DateTime.UtcNow;
            var onlineSince = now.AddMinutes(-UserSecurity.ONLINE_MINUTES);

            var users = await _db.Users.AsNoTracking()
                .Where(u => u.Status == (int)Common.Status.Active && (onlyUserId == null || u.Id == onlyUserId))
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    FullName = ((u.FirstName ?? "") + " " + (u.LastName ?? "")).Trim(),
                    RoleName = u.IRole != null ? u.IRole.Name : null,
                    u.SingleSession,
                    u.DeviceLock,
                })
                .ToListAsync();

            var ids = users.Select(u => u.Id).ToList();

            var branches = (await _db.UserBranches.AsNoTracking().Where(b => ids.Contains(b.UserId!)).Select(b => new { b.UserId, b.BranchCode }).ToListAsync())
                .GroupBy(b => b.UserId!).ToDictionary(g => g.Key, g => g.Select(x => x.BranchCode).Distinct().OrderBy(x => x).ToList());

            var devices = (await _db.UserDevices.AsNoTracking().Where(d => ids.Contains(d.UserId)).Select(d => new { d.UserId, d.ApprovalStatus }).ToListAsync())
                .GroupBy(d => d.UserId).ToDictionary(g => g.Key, g => g.Select(x => x.ApprovalStatus).ToList());

            var online = (await _db.UserLoginSessions.AsNoTracking().Where(s => s.EndedAt == null && s.LastSeen >= onlineSince && ids.Contains(s.UserId))
                .Select(s => s.UserId).Distinct().ToListAsync()).ToHashSet();

            var lastSignIn = (await _db.UserLoginSessions.AsNoTracking().Where(s => ids.Contains(s.UserId))
                .GroupBy(s => s.UserId).Select(g => new { g.Key, Last = g.Max(s => s.CreationDate) }).ToListAsync())
                .ToDictionary(x => x.Key, x => x.Last);

            var alerts = (await _db.UserSecurityAlerts.AsNoTracking().Where(a => a.ReviewStatus == UserSecurity.ALERT_OPEN && ids.Contains(a.UserId))
                .GroupBy(a => a.UserId).Select(g => new { g.Key, Count = g.Count() }).ToListAsync())
                .ToDictionary(x => x.Key, x => x.Count);

            var pending = (await _db.DeviceApprovalRequests.AsNoTracking().Where(r => r.RequestStatus == UserSecurity.REQUEST_PENDING && r.ExpiresAt > now && ids.Contains(r.UserId))
                .GroupBy(r => r.UserId).Select(g => new { g.Key, Count = g.Count() }).ToListAsync())
                .ToDictionary(x => x.Key, x => x.Count);

            return users.Select(u =>
            {
                var statuses = devices.TryGetValue(u.Id, out var s) ? s : new List<string>();
                var userBranches = branches.TryGetValue(u.Id, out var b) ? b : new List<string?>();
                return new SecurityUserRowVM
                {
                    UserId = u.Id,
                    UserName = u.UserName,
                    FullName = u.FullName,
                    RoleName = u.RoleName,
                    IsSuperAdmin = u.RoleName == Roles.SuperAdmin,
                    Branches = string.Join(", ", userBranches),
                    BranchCount = userBranches.Count,
                    SingleSession = u.SingleSession,
                    DeviceLock = u.DeviceLock,
                    Online = online.Contains(u.Id),
                    ApprovedDevices = statuses.Count(x => x == UserSecurity.DEVICE_APPROVED),
                    PendingDevices = pending.TryGetValue(u.Id, out var p) ? p : 0,
                    BlockedDevices = statuses.Count(x => x == UserSecurity.DEVICE_BLOCKED),
                    TotalDevices = statuses.Count,
                    OpenAlerts = alerts.TryGetValue(u.Id, out var a) ? a : 0,
                    PendingRequests = pending.TryGetValue(u.Id, out var p2) ? p2 : 0,
                    LastSignIn = lastSignIn.TryGetValue(u.Id, out var l) ? l : null,
                };
            }).ToList();
        }

        /// <summary>Device rows with their user and the other users seen on the same browser.</summary>
        private async Task<List<SecurityDeviceVM>> DeviceRows(IQueryable<UserDevice> source)
        {
            var onlineSince = DateTime.UtcNow.AddMinutes(-UserSecurity.ONLINE_MINUTES);

            var rows = await (
                from d in source.AsNoTracking()
                join u in _db.Users on d.UserId equals u.Id
                select new
                {
                    Row = new SecurityDeviceVM
                    {
                        Id = d.Id,
                        UserId = d.UserId,
                        UserName = u.UserName,
                        FullName = ((u.FirstName ?? "") + " " + (u.LastName ?? "")).Trim(),
                        DeviceName = d.DeviceName,
                        DeviceType = d.DeviceType,
                        Browser = d.Browser,
                        OS = d.OS,
                        Model = d.Model,
                        FirstIP = d.FirstIP,
                        LastIP = d.LastIP,
                        FirstSeen = d.CreationDate,
                        LastSeen = d.LastSeen,
                        ApprovalStatus = d.ApprovalStatus,
                        ApprovedBy = d.ApprovedBy,
                        ApprovedAt = d.ApprovedAt,
                        Online = _db.UserLoginSessions.Any(s => s.UserDeviceId == d.Id && s.EndedAt == null && s.LastSeen >= onlineSince),
                    },
                    d.DeviceKeyHash,
                }).ToListAsync();

            // Other users on the same browser (same key hash).
            var hashes = rows.Select(r => r.DeviceKeyHash).Distinct().ToList();
            var sharers = (await (
                from d in _db.UserDevices.AsNoTracking()
                join u in _db.Users on d.UserId equals u.Id
                where hashes.Contains(d.DeviceKeyHash)
                select new { d.DeviceKeyHash, d.UserId, u.UserName }).ToListAsync())
                .GroupBy(x => x.DeviceKeyHash).ToDictionary(g => g.Key, g => g.ToList());

            foreach (var r in rows)
            {
                r.Row.DeviceGroup = r.DeviceKeyHash.Length >= 12 ? r.DeviceKeyHash.Substring(0, 12) : r.DeviceKeyHash;
                if (sharers.TryGetValue(r.DeviceKeyHash, out var list))
                    r.Row.AlsoUsedBy = list.Where(x => x.UserId != r.Row.UserId).Select(x => x.UserName ?? x.UserId).OrderBy(x => x).ToList();
            }

            return rows.Select(r => r.Row).OrderByDescending(r => r.Online).ThenByDescending(r => r.LastSeen ?? r.FirstSeen).ToList();
        }

        private async Task<List<SecuritySessionVM>> SessionRows(IQueryable<UserLoginSession> source, int take)
        {
            var onlineSince = DateTime.UtcNow.AddMinutes(-UserSecurity.ONLINE_MINUTES);

            return await (
                from s in source.AsNoTracking()
                join u in _db.Users on s.UserId equals u.Id
                join d0 in _db.UserDevices on s.UserDeviceId equals (int?)d0.Id into dj
                from d in dj.DefaultIfEmpty()
                orderby s.LastSeen descending
                select new SecuritySessionVM
                {
                    SessionId = s.Id,
                    UserId = s.UserId,
                    UserName = u.UserName,
                    FullName = ((u.FirstName ?? "") + " " + (u.LastName ?? "")).Trim(),
                    DeviceId = s.UserDeviceId,
                    DeviceName = d != null ? d.DeviceName : "Older browser (no device key)",
                    DeviceType = d != null ? d.DeviceType : null,
                    Browser = d != null ? d.Browser : null,
                    OS = d != null ? d.OS : null,
                    IP = s.IP,
                    StartedAt = s.CreationDate,
                    LastSeen = s.LastSeen,
                    EndedAt = s.EndedAt,
                    EndReason = s.EndReason,
                    EndedBy = s.EndedBy,
                    Online = s.EndedAt == null && s.LastSeen >= onlineSince,
                }).Take(take).ToListAsync();
        }

        /// <summary>Marks each live session on / off its branch's network (only for single-branch users).</summary>
        private async Task FillBranchNetwork(List<SecuritySessionVM> sessions)
        {
            if (sessions.Count == 0)
                return;

            var userIds = sessions.Select(s => s.UserId).Distinct().ToList();
            var branchOf = (await _db.UserBranches.AsNoTracking().Where(b => userIds.Contains(b.UserId!)).Select(b => new { b.UserId, b.BranchCode }).ToListAsync())
                .GroupBy(b => b.UserId!)
                .Where(g => g.Select(x => x.BranchCode).Distinct().Count() == 1)
                .ToDictionary(g => g.Key, g => g.First().BranchCode);

            // IPs per branch = the live sessions of that branch's single-branch users.
            var ipsByBranch = sessions.Where(s => s.IP != null && branchOf.ContainsKey(s.UserId))
                .GroupBy(s => branchOf[s.UserId]!)
                .ToDictionary(g => g.Key, g => g.Select(s => (s.UserId, s.IP!)).ToList());

            foreach (var s in sessions)
            {
                if (s.IP == null || !branchOf.TryGetValue(s.UserId, out var branch) || branch == null || !ipsByBranch.TryGetValue(branch, out var peers))
                    continue;
                var others = peers.Where(p => p.UserId != s.UserId).Select(p => p.Item2).Distinct().ToList();
                if (others.Count > 0)
                    s.BranchNetwork = others.Contains(s.IP);
            }
        }

        private IQueryable<SecurityAlertVM> AlertRows(IQueryable<UserSecurityAlert> source)
        {
            return from a in source.AsNoTracking()
                   join u in _db.Users on a.UserId equals u.Id
                   join d0 in _db.UserDevices on a.UserDeviceId equals (int?)d0.Id into dj
                   from d in dj.DefaultIfEmpty()
                   select new SecurityAlertVM
                   {
                       Id = a.Id,
                       AlertType = a.AlertType,
                       UserId = a.UserId,
                       UserName = u.UserName,
                       FullName = ((u.FirstName ?? "") + " " + (u.LastName ?? "")).Trim(),
                       DeviceId = a.UserDeviceId,
                       DeviceName = d != null ? d.DeviceName : null,
                       DeviceType = d != null ? d.DeviceType : null,
                       IP = a.IP,
                       Details = a.Details,
                       RaisedAt = a.CreationDate,
                       ReviewStatus = a.ReviewStatus,
                       ReviewedBy = a.ReviewedBy,
                       ReviewedAt = a.ReviewedAt,
                   };
        }

        private static string Describe(UserDevice d)
        {
            var type = d.DeviceType switch
            {
                UserSecurity.TYPE_MOBILE => "Mobile",
                UserSecurity.TYPE_TABLET => "Tablet",
                UserSecurity.TYPE_LAPTOP => "Laptop",
                UserSecurity.TYPE_PC => "PC",
                _ => null,
            };
            var system = $"{d.Browser} · {d.OS}";
            var name = string.IsNullOrWhiteSpace(d.DeviceName) ? system : d.DeviceName;
            return name == system ? (type != null ? $"{name}, {type}" : name) : $"{name} ({(type != null ? type + ", " : "")}{system})";
        }

        /// <summary>A device name as stored: trimmed, single spaces, up to 40 characters; null when empty.</summary>
        public static string? CleanName(string? name)
        {
            var clean = string.Join(" ", (name ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
            if (clean.Length == 0) return null;
            return clean.Length > 40 ? clean.Substring(0, 40).TrimEnd() : clean;
        }

        public static string? CleanType(string? type)
        {
            var t = (type ?? "").Trim().ToUpper();
            return UserSecurity.DEVICE_TYPES.Contains(t) ? t : null;
        }

        /// <summary>Compares two hashes in constant time.</summary>
        private static bool FixedEquals(string a, string b)
        {
            return System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(
                System.Text.Encoding.ASCII.GetBytes(a ?? ""), System.Text.Encoding.ASCII.GetBytes(b ?? ""));
        }

        private static LoginGateResultVM Deny(string message) => new() { Outcome = LoginGateOutcome.Deny, Message = message };
    }
}
