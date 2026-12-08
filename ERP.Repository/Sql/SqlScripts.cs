using System.Collections.Concurrent;
using System.Reflection;

namespace ERP.Repository.Sql
{
    /// <summary>
    /// Loads the hand written report queries that ship as embedded .sql files.
    /// Each script is read once and cached for the lifetime of the process.
    /// </summary>
    public static class SqlScripts
    {
        private static readonly Assembly _assembly = typeof(SqlScripts).Assembly;
        private static readonly ConcurrentDictionary<string, string> _cache = new();

        public static string StockVsPayable => Load("StockVsPayable.sql");

        private static string Load(string fileName)
        {
            return _cache.GetOrAdd(fileName, name =>
            {
                var resourceName = $"{_assembly.GetName().Name}.Sql.{name}";

                using var stream = _assembly.GetManifestResourceStream(resourceName)
                    ?? throw new InvalidOperationException($"Embedded SQL script not found: {resourceName}");

                using var reader = new StreamReader(stream);
                return reader.ReadToEnd();
            });
        }
    }
}
