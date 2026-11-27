using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElementsNumbering.Logs
{
    public class Logger
    {
        private readonly List<LogEntry> _entries = new List<LogEntry>();
        private readonly object _lock = new object();

        public void Add(int elementId, string message)
        {
            lock (_lock)
            {
                _entries.Add(new LogEntry(elementId, message));
            }
        }

        public void Clear()
        {
            lock (_lock)
            {
                _entries.Clear();
            }
        }

        public string GetReport()
        {
            lock (_lock)
            {
                if (_entries.Count == 0)
                    return string.Empty;

                var grouped = _entries
                    .GroupBy(e => e.Message)
                    .OrderBy(g => g.Key);

                var sb = new StringBuilder();

                foreach (var group in grouped)
                {
                    sb.AppendLine(group.Key);
                    sb.AppendLine(string.Join("; ", group.Select(e => e.ElementId)));
                    sb.AppendLine();
                }

                return sb.ToString().TrimEnd();
            }
        }

        public int Count
        {
            get
            {
                lock (_lock)
                {
                    return _entries.Count;
                }
            }
        }
    }
}