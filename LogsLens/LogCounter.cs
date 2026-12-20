namespace LogsLens;

public class LogCounter
{
    Dictionary<int, int> contagemCodigos = new Dictionary<int, int>();
    Dictionary<string, int> contagemIps = new Dictionary<string, int>();
    Dictionary<string, int> contagemEndpoints = new Dictionary<string, int>();
    Dictionary<string, int> tipoErro = new Dictionary<string, int>();

    public LogCounter()
    {
        
    }

    private void Contar<TChave>(Dictionary<TChave, int> contagens, TChave chave) where TChave : notnull
    {
        if (contagens.ContainsKey(chave))
        {
            contagens[chave]++;
        }
        else
        {
            contagens[chave] = 1;
        }
    }
    public void RegistarLog(LogEntry logEntry)
    {
        Contar(contagemCodigos, logEntry.Codigo);
        Contar(contagemIps, logEntry.IP);
        Contar(contagemEndpoints, logEntry.Endpoint);
    }

    public void RegistarErro(string tipo)
    {
        Contar(tipoErro, tipo);
    }
}
