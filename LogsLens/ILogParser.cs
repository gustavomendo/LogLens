namespace LogsLens;

public interface ILogParser 
{
    public bool TryParse(string linha, out IRegistoLog? entrada, out string motivoErro);
}
