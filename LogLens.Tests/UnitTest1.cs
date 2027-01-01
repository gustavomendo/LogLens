using LogsLens;
namespace LogLens.Tests;

public class UnitTest1
{
    [Fact]
    public void Filtrar_DataAposLimiteAte_DevolveFalse()
    {
        var filtro = new LogFilter(null, null, new DateTime(2026, 10, 06));

        var entrada = new LogEntry("1.2.3.4", new DateTime(2026, 10, 06, 0, 0, 0), 200, "/api/teste");

        bool resultado = filtro.Filtrar(entrada);

        Assert.False(resultado);
    }

    [Fact]
    public void Filtrar_DataDentroDoLimiteAte_DevolveTrue()
    {
        var filtro = new LogFilter(null, null, new DateTime(2026, 10, 06));

        var entrada = new LogEntry("1.2.3.4", new DateTime(2026, 10, 05, 23, 0, 0), 200, "/api/teste");

        bool resultado = filtro.Filtrar(entrada);

        Assert.True(resultado);
    }

    [Fact]
    public void Filtrar_DataIgualADesde_DevolveTrue()
    {
        var filtro = new LogFilter(null, new DateTime(2026, 10, 05), null);

        var entrada = new LogEntry("1.2.3.4", new DateTime(2026, 10, 05, 0, 0, 0), 200, "/api/teste");

        bool resultado = filtro.Filtrar(entrada);

        Assert.True(resultado);
    }
}

