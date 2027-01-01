namespace LogsLens;

public class LogEntry : IRegistoLog
{
    public string IP { get; }
    public DateTime Data { get; }
    public int Codigo { get; }
    public string Endpoint { get; }

    public LogEntry(string ip, DateTime data, int codigo, string endpoint)
    {
        IP = ip;
        Data = data;
        Codigo = codigo;
        Endpoint = endpoint;
    }
}
