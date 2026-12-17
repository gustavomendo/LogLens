namespace LogsLens;
public class LogFilter
{
    public int? Codigo { get; }
    public DateTime? Desde { get; }
    public DateTime? LimiteAte { get; }

    public LogFilter(int? codigo, DateTime? desde, DateTime? limiteAte)
    {
        Codigo = codigo;
        Desde = desde;
        LimiteAte = limiteAte;
    }

    public bool Filtrar(LogEntry entrada)
    {
        if (Codigo.HasValue && entrada.Codigo != Codigo.Value)
        {
            return false;
        }
        if (Desde.HasValue && entrada.Data < Desde.Value)
        {
            return false;
        }
        if (LimiteAte.HasValue && entrada.Data >= LimiteAte.Value)
        {
            return false;
        }
        return true;
    }
}
