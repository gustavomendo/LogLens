using System.Globalization;
namespace LogsLens;

public class NginxAccessLogParser : ILogParser
{
    private const string FormatoDataLog = "dd/MMM/yyyy:HH:mm:ss";
    public bool TryParse(string linha, out IRegistoLog? entrada, out string motivoErro)
    {
        string[] partes = linha.Split(' ');
        if (partes.Length < 9)
        {
            entrada = null;
            motivoErro = "Dados insuficientes";
            return false;
        }
        if (!int.TryParse(partes[8], out int statusCode))
        {
            entrada = null;
            motivoErro = "Formato inválido";
            return false;
        }
        string textoData = partes[3].TrimStart('[');

        if (!DateTime.TryParseExact(
            textoData,
            FormatoDataLog,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime dataLog))
        {
            entrada = null;
            motivoErro = "Formato inválido";
            return false;
        }

        string ip = partes[0];
        string endpoint = partes[6];

        entrada = new LogEntry(ip, dataLog, statusCode, endpoint);
        motivoErro = "";
        return true;
    }

}   