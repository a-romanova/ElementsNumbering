namespace ElementsNumbering.Logs
{
    public class LogEntry
    {
        public int ElementId { get; }
        public string Message { get; }

        public LogEntry(int elementId, string message)
        {
            ElementId = elementId;
            Message = message;
        }
    }
}
