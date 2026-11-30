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

}
