using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace NexupClient
{
    /// <summary>
    /// NEXUP Client Kit proxy: the client's own logged-in users talk to THIS controller; it adds the
    /// company's NEXUP API key (from appsettings, never sent to the browser) and the user's name, then
    /// calls NEXT ALGO's public API. Who may create / approve / see everything comes from
    /// INexupClientUserInfo (default: JWT + appsettings; STM plugs in its own user flags).
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    [Route("api/nexup-client/[action]")]
    [ApiController]
    [Authorize]
    public class NexupClientController : ControllerBase
    {
        public const string HttpClientName = "nexup-client";
        private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        private readonly IHttpClientFactory _http;
        private readonly NexupClientOptions _opt;
        private readonly INexupClientUserInfo _users;
        private NexupClientUser? _me;

        public NexupClientController(IHttpClientFactory http, IOptions<NexupClientOptions> opt, INexupClientUserInfo users)
        {
            _http = http;
            _opt = opt.Value;
            _users = users;
        }

        /// <summary>Who is asking — resolved once per request.</summary>
        private async Task<NexupClientUser> MeAsync() => _me ??= await _users.GetAsync(User);
        private bool Configured => !string.IsNullOrWhiteSpace(_opt.ApiKey) && !string.IsNullOrWhiteSpace(_opt.BaseUrl);

        /// <summary>What the screen needs to know about this user and this company's setup.</summary>
        [HttpGet]
        public async Task<IActionResult> Me()
        {
            var me = await MeAsync();
            return Ok(new
            {
                user = me.Name, role = me.Role, canCreate = me.CanCreate, canApprove = me.CanApprove, seesAll = me.SeesAll,
                requireApproval = _opt.RequireApproval, approvalSkipTypes = _opt.ApprovalSkipTypes, maxFileMb = _opt.MaxFileMb, configured = Configured,
            });
        }

        /// <summary>The list. mine=true (default) → only what this user raised.</summary>
        [HttpGet]
        public async Task<IActionResult> Tickets(string? bucket, string? search, bool mine = true, int skip = 0, int take = 50,
            string? from = null, string? to = null, string? types = null, string? priorities = null, string? sort = null, bool desc = true,
            string? categories = null, string? origins = null)
        {
            var me = await MeAsync();
            // approvers look at every pending ticket of the company; "see all" users may switch "mine" off
            var all = (bucket == "approval" && me.CanApprove) || (me.SeesAll && !mine);
            string Opt(string name, string? v) => string.IsNullOrWhiteSpace(v) ? "" : "&" + name + "=" + Uri.EscapeDataString(v);
            var q = $"Tickets?bucket={Uri.EscapeDataString(bucket ?? "all")}&skip={skip}&take={take}&desc={(desc ? "true" : "false")}"
                  + Opt("search", search) + Opt("from", from) + Opt("to", to) + Opt("types", types) + Opt("priorities", priorities) + Opt("sort", sort)
                  + Opt("categories", categories) + Opt("origins", origins)
                  + (all ? "" : "&raisedBy=" + Uri.EscapeDataString(me.Name));
            return await Forward(HttpMethod.Get, q);
        }

        [HttpGet]
        public async Task<IActionResult> Ticket(string number)
        {
            var (code, body) = await Call(HttpMethod.Get, "Ticket?number=" + Uri.EscapeDataString(number ?? ""));
            if (code == 200 && !MayOpen(await MeAsync(), body)) return StatusCode(403, new { message = "This ticket was raised by someone else." });
            return Raw(code, body);
        }

        public class RaiseBody
        {
            public string? Type { get; set; }            // bug | improvement | new_feature | request
            public string Subject { get; set; } = "";
            public string? Detail { get; set; }
            public string? Location { get; set; }
            public string? ContactName { get; set; }
            public string? ContactNumber { get; set; }
            public bool Urgent { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> Raise([FromBody] RaiseBody b)
        {
            if (string.IsNullOrWhiteSpace(b?.Subject)) return BadRequest(new { message = "Subject is required." });
            var me = await MeAsync();
            if (!me.CanCreate) return StatusCode(403, new { message = "You are not allowed to raise tickets." });
            var skip = _opt.ApprovalSkipTypes.Exists(t => string.Equals(t, b!.Type, StringComparison.OrdinalIgnoreCase));
            var payload = new
            {
                type = b!.Type, subject = b.Subject.Trim(), detail = b.Detail, location = b.Location,
                contactName = string.IsNullOrWhiteSpace(b.ContactName) ? me.Name : b.ContactName, contactNumber = b.ContactNumber,
                clientUrgent = b.Urgent, raisedBy = me.Name,
                // approvers' own tickets, and the skip types (bugs), need no approval
                needsApproval = _opt.RequireApproval && !me.CanApprove && !skip,
                externalId = Guid.NewGuid().ToString("N"),     // makes a double-click harmless
            };
            return await Forward(HttpMethod.Post, "Raise", JsonBody(payload));
        }

        public class ActionBody
        {
            public string Number { get; set; } = "";
            public string? Body { get; set; }
        }

        public class EditBody
        {
            public string Number { get; set; } = "";
            public string? Subject { get; set; }
            public string? Detail { get; set; }
            public string? Location { get; set; }
            public string? ContactName { get; set; }
            public string? ContactNumber { get; set; }
            public string? Type { get; set; }
        }

        /// <summary>Edit my own ticket (or any, for approvers / see-all users) before NEXT ALGO starts on it.</summary>
        [HttpPost]
        public async Task<IActionResult> Edit([FromBody] EditBody b)
        {
            if (string.IsNullOrWhiteSpace(b?.Number)) return BadRequest(new { message = "Ticket number is required." });
            if (!await Owns(b!.Number)) return StatusCode(403, new { message = "This ticket was raised by someone else." });
            return await Forward(HttpMethod.Post, "Edit", JsonBody(new
            {
                number = b.Number, subject = b.Subject, detail = b.Detail, location = b.Location,
                contactName = b.ContactName, contactNumber = b.ContactNumber, type = b.Type, by = (await MeAsync()).Name,
            }));
        }

        [HttpPost] public Task<IActionResult> Reply([FromBody] ActionBody b) => Act("Reply", b, ownerOnly: true);
        [HttpPost] public Task<IActionResult> Complete([FromBody] ActionBody b) => Act("CompleteTicket", b, ownerOnly: true);
        [HttpPost] public Task<IActionResult> Reopen([FromBody] ActionBody b) => Act("Reopen", b, ownerOnly: true);

        [HttpPost]
        public async Task<IActionResult> Approve([FromBody] ActionBody b) =>
            (await MeAsync()).CanApprove ? await Act("Approve", b, ownerOnly: false) : StatusCode(403, new { message = "You are not an approver." });

        [HttpPost]
        public async Task<IActionResult> Reject([FromBody] ActionBody b) =>
            (await MeAsync()).CanApprove ? await Act("Reject", b, ownerOnly: false) : StatusCode(403, new { message = "You are not an approver." });

        /// <summary>One file per call (multipart: number, optional commentId, file).</summary>
        [HttpPost]
        [RequestSizeLimit(200_000_000)]
        public async Task<IActionResult> Upload([FromForm] string number, [FromForm] int? commentId, IFormFile file)
        {
            if (file == null || file.Length == 0) return BadRequest(new { message = "No file." });
            if (file.Length > _opt.MaxFileMb * 1024L * 1024L) return BadRequest(new { message = $"File is larger than {_opt.MaxFileMb} MB." });
            if (!await Owns(number)) return StatusCode(403, new { message = "This ticket was raised by someone else." });

            var form = new MultipartFormDataContent
            {
                { new StringContent(number), "number" },
                { new StringContent((await MeAsync()).Name), "by" },
            };
            if (commentId.HasValue) form.Add(new StringContent(commentId.Value.ToString()), "commentId");
            var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            ms.Position = 0;
            var fc = new StreamContent(ms);
            // "audio/webm;codecs=opus" (a browser voice note) makes the MediaTypeHeaderValue constructor throw, so every voice
            // note failed here and only an empty reply arrived (TST-0013). Parse it — parameters and all — or fall back.
            fc.Headers.ContentType = MediaTypeHeaderValue.TryParse(file.ContentType, out var _ct) ? _ct : new MediaTypeHeaderValue("application/octet-stream");
            form.Add(fc, "file", file.FileName);
            return await Forward(HttpMethod.Post, "Upload", form);
        }

        // ───────────────────────── plumbing ─────────────────────────
        private async Task<IActionResult> Act(string path, ActionBody b, bool ownerOnly)
        {
            if (string.IsNullOrWhiteSpace(b?.Number)) return BadRequest(new { message = "Ticket number is required." });
            if (ownerOnly && !await Owns(b!.Number)) return StatusCode(403, new { message = "This ticket was raised by someone else." });
            return await Forward(HttpMethod.Post, path, JsonBody(new { number = b!.Number, body = b.Body, by = (await MeAsync()).Name }));
        }

        /// <summary>May this user open / act on the ticket? Their own, or they see all, or they approve.</summary>
        private async Task<bool> Owns(string number)
        {
            var me = await MeAsync();
            if (me.SeesAll || me.CanApprove) return true;
            var (code, body) = await Call(HttpMethod.Get, "Ticket?number=" + Uri.EscapeDataString(number ?? ""));
            return code == 200 && MayOpen(me, body);
        }

        private static bool MayOpen(NexupClientUser me, string ticketJson)
        {
            if (me.SeesAll || me.CanApprove) return true;
            try
            {
                using var doc = JsonDocument.Parse(ticketJson);
                var by = doc.RootElement.TryGetProperty("raisedBy", out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
                return string.Equals(by, me.Name, StringComparison.OrdinalIgnoreCase);
            }
            catch { return false; }
        }

        private static StringContent JsonBody(object o) => new(JsonSerializer.Serialize(o, Json), Encoding.UTF8, "application/json");

        private async Task<(int Code, string Body)> Call(HttpMethod method, string path, HttpContent? content = null)
        {
            if (!Configured) return (503, "{\"message\":\"NEXUP is not configured yet (appsettings: NexupClient:ApiKey).\"}");
            try
            {
                var req = new HttpRequestMessage(method, _opt.BaseUrl.TrimEnd('/') + "/api/public/nexup/" + path) { Content = content };
                req.Headers.TryAddWithoutValidation("X-Api-Key", _opt.ApiKey);
                var res = await _http.CreateClient(HttpClientName).SendAsync(req);
                return ((int)res.StatusCode, await res.Content.ReadAsStringAsync());
            }
            catch (Exception ex)
            {
                return (502, JsonSerializer.Serialize(new { message = "NEXT ALGO could not be reached: " + ex.Message }, Json));
            }
        }

        private async Task<IActionResult> Forward(HttpMethod method, string path, HttpContent? content = null)
        {
            var (code, body) = await Call(method, path, content);
            return Raw(code, body);
        }

        private static ContentResult Raw(int code, string body) =>
            new() { StatusCode = code, Content = string.IsNullOrEmpty(body) ? "{}" : body, ContentType = "application/json" };
    }
}
