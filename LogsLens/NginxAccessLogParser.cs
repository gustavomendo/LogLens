using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace LogsLens;

public class NginxAccessLogParser
{
    private const string FormatoDataLog = "dd/MMM/yyyy:HH:mm:ss";
    public bool TryParse(string linha, out LogEntry entrada, out string motivoErro)
    {
        string[] partes = linha.Split(' ');
        int statusCode = int.Parse(partes[8]);
        string textoData = partes[3].TrimStart('[');

        DateTime dataLog = DateTime.ParseExact(
            textoData,
            FormatoDataLog,
            CultureInfo.InvariantCulture
        );

        string ip = partes[0];
        string endpoint = partes[6];

        entrada = new LogEntry(ip, dataLog, statusCode, endpoint);
        motivoErro = null;
        return true;
    }

}   