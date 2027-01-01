namespace LogsLens;

public class EntradaAuth : IRegistoLog
{
    public string Utilizador { get; }
    public bool Sucesso { get; }
    public string IP { get; }
    public DateTime Data { get; }

    public EntradaAuth(string utilizador, bool sucesso, string ip, DateTime data)
    {
        Utilizador = utilizador;
        Sucesso = sucesso;
        IP = ip;
        Data = data;
    }
}
