using System.Collections.Concurrent;

namespace ERP.Controllers.HR
{
    /// <summary>
    /// Commands waiting to be handed to ADMS devices. A device only receives commands when it polls
    /// /iclock/getrequest (every few seconds), so they are queued per machine and given out one per
    /// poll. Used to make a device re-send old punches ("DATA QUERY ATTLOG") — unlike the relay, an
    /// ADMS device never volunteers punches it already uploaded or that predate ADMS.
    ///
    /// In-memory on purpose: a lost queue (app restart) only means a backfill has to be asked for
    /// again, and re-sent punches are harmless — the Insert pipeline drops duplicates.
    /// </summary>
    public static class AdmsCommandQueue
    {
        private static readonly ConcurrentDictionary<string, ConcurrentQueue<string>> _queues = new();
        private static int _lastCommandId;

        // Ask in month-sized chunks so one reply never carries a whole year of punches.
        private const int ChunkDays = 31;

        /// <summary>Queue "send me your punches between from and to" for a machine. Returns the number of commands queued.</summary>
        public static int EnqueueAttendanceQuery(string machineId, DateTime from, DateTime to)
        {
            if (to < from) (from, to) = (to, from);
            var _queue = _queues.GetOrAdd(machineId, _ => new ConcurrentQueue<string>());

            var _count = 0;
            for (var _start = from.Date; _start <= to; _start = _start.AddDays(ChunkDays))
            {
                var _end = _start.AddDays(ChunkDays).AddSeconds(-1);
                if (_end > to) _end = to;
                _queue.Enqueue($"DATA QUERY ATTLOG StartTime={_start:yyyy-MM-dd HH:mm:ss}\tEndTime={_end:yyyy-MM-dd HH:mm:ss}");
                _count++;
            }
            return _count;
        }

        /// <summary>Next command for this machine in ADMS wire format ("C:&lt;id&gt;:&lt;command&gt;"), or null.</summary>
        public static string? Next(string machineId)
        {
            if (!_queues.TryGetValue(machineId, out var _queue) || !_queue.TryDequeue(out var _command))
                return null;
            return $"C:{Interlocked.Increment(ref _lastCommandId)}:{_command}";
        }

        public static int Pending(string machineId)
            => _queues.TryGetValue(machineId, out var _queue) ? _queue.Count : 0;
    }
}
