using LogsLens;
namespace LogLens.Tests;

public class UnitTest1
{
    [Fact]
    public void Filtrar_DataAposLimiteAte_DevolveFalse()
    {
        // Arrange: um LogFilter só com limiteAte = 2026-10-06 (o "+1 dia" já feito à mão)
        var filtro = new LogFilter(null, null, new DateTime(2026, 10, 06));

        // Arrange: uma linha exatamente à meia-noite do dia 06
        var entrada = new LogEntry("1.2.3.4", new DateTime(2026, 10, 06, 0, 0, 0), 200, "/api/teste");

        // Act
        bool resultado = filtro.Filtrar(entrada);

        // Assert: ?
        Assert.False(resultado);
    }

    [Fact]
    public void Filtrar_DataDentroDoLimiteAte_DevolveTrue()
    {
        // Arrange: mesmo LogFilter, limiteAte = 2026-10-06 (equivale a --ate 2026-10-05 + 1 dia)
        var filtro = new LogFilter(null, null, new DateTime(2026, 10, 06));

        // Arrange: uma linha às 23h do dia 05, ainda dentro do dia pedido
        var entrada = new LogEntry("1.2.3.4", new DateTime(2026, 10, 05, 23, 0, 0), 200, "/api/teste");

        // Act
        bool resultado = filtro.Filtrar(entrada);

        // Assert: deve entrar, por isso true
        Assert.True(resultado);
    }

    [Fact]
    public void Filtrar_DataIgualADesde_DevolveTrue()
    {
        // Arrange: --desde 2026-10-05 (datas iguais contam como válidas, esse dia inteiro)
        var filtro = new LogFilter(null, new DateTime(2026, 10, 05), null);

        // Arrange: uma linha exatamente à meia-noite do dia 05 (fronteira "<")
        var entrada = new LogEntry("1.2.3.4", new DateTime(2026, 10, 05, 0, 0, 0), 200, "/api/teste");

        // Act
        bool resultado = filtro.Filtrar(entrada);

        // Assert: >= inclui a própria meia-noite, por isso true
        Assert.True(resultado);
    }
}