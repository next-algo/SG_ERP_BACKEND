using System.Text;
using Newtonsoft.Json;

namespace ERP.BankReceiver
{
    /// <summary>
    /// The safety net for a notification that arrives while the database cannot be reached. The bank
    /// never sends a notification twice, so the request is parked on disk exactly as received and
    /// SpoolReplayService stores it once the database answers again.
    ///
    /// The file keeps the full body, password included, because the Datahash can only be checked
    /// against the original text. The folder sits outside anything IIS serves (no static files are
    /// enabled in this app) and a file is deleted as soon as its row is in the database.
    /// </summary>
    public class NotificationSpool
    {
        private readonly string _folder;

        public NotificationSpool(IConfiguration configuration, IWebHostEnvironment environment)
        {
            var _configured = configuration["Spool:Folder"];
            _folder = string.IsNullOrWhiteSpace(_configured)
                ? Path.Combine(environment.ContentRootPath, "App_Data", "spool")
                : _configured;

            Directory.CreateDirectory(_folder);
        }

        public string Folder => _folder;

        public class Item
        {
            public DateTime ReceivedAtUtc { get; set; }
            public string? RemoteIp { get; set; }
            public string Body { get; set; } = string.Empty;
        }

        /// <summary>Written to a temp name first and then renamed, so the replay never reads half a file.</summary>
        public async Task Save(Item item)
        {
            var _name = $"{item.ReceivedAtUtc:yyyyMMddHHmmssfff}_{Guid.NewGuid():N}";
            var _temp = Path.Combine(_folder, _name + ".tmp");
            var _final = Path.Combine(_folder, _name + ".json");

            await File.WriteAllTextAsync(_temp, JsonConvert.SerializeObject(item), Encoding.UTF8);
            File.Move(_temp, _final);
        }

        /// <summary>Oldest first, so replayed rows keep the order the bank sent them in.</summary>
        public IEnumerable<string> Pending()
        {
            return Directory.EnumerateFiles(_folder, "*.json").OrderBy(f => f, StringComparer.Ordinal);
        }

        public int PendingCount() => Directory.EnumerateFiles(_folder, "*.json").Count();

        public async Task<Item?> Read(string file)
        {
            return JsonConvert.DeserializeObject<Item>(await File.ReadAllTextAsync(file, Encoding.UTF8));
        }
    }
}
