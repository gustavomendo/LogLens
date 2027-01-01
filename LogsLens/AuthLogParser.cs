using System.Globalization;
namespace LogsLens;

public class AuthLogParser : ILogParser
{
    private const string FormatoDataLog = "MMM d HH:mm:ss";

    public bool TryParse(string linha, out IRegistoLog? entrada, out string motivoErro)
    {
        string[] partes = linha.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (partes.Length < 11)
        {
            entrada = null;
            motivoErro = "Dados insuficientes";
            return false;
        }

        string textoData = $"{partes[0]} {partes[1]} {partes[2]}";
        if (!DateTime.TryParseExact(
            textoData,
            FormatoDataLog,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime dataSemAno))
        {
            entrada = null;
            motivoErro = "Formato inválido";
            return false;
        }

        DateTime data = new DateTime(DateTime.Now.Year, dataSemAno.Month, dataSemAno.Day, dataSemAno.Hour, dataSemAno.Minute, dataSemAno.Second);

        bool sucesso;
        if (partes[5] == "Failed")
        {
            sucesso = false;
        }
        else if (partes[5] == "Accepted")
        {
            sucesso = true;
        }
        else
        {
            entrada = null;
            motivoErro = "Formato inválido";
            return false;
        }

        string utilizador = partes[8];
        string ip = partes[10];

        entrada = new EntradaAuth(utilizador, sucesso, ip, data);
        motivoErro = "";
        return true;
    }
}
