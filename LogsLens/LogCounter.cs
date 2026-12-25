namespace LogsLens;

public class LogCounter
{
    public Dictionary<int, int> ContagemCodigos { get; } = new();
    public Dictionary<string, int> ContagemIps { get; } = new();
    public Dictionary<string, int> ContagemEndpoints { get; } = new();
    public Dictionary<string, int> TipoErro { get; } = new();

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
        Contar(ContagemCodigos, logEntry.Codigo);
        Contar(ContagemIps, logEntry.IP);
        Contar(ContagemEndpoints, logEntry.Endpoint);
    }

    public void RegistarErro(string tipo)
    {
        Contar(TipoErro, tipo);
    }
}
