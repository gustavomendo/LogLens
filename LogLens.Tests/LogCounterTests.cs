using LogsLens;

namespace LogLens.Tests;

public class LogCounterTests
{
    [Fact]
    public void RegistarLog_UmaEntrada_IncrementaAs3Contagens()
    {
        // Arrange
        var contador = new LogCounter();
        var entrada = new LogEntry("192.168.1.10", new DateTime(2026, 10, 05), 200, "/api/clients");

        // Act
        contador.RegistarLog(entrada);

        // Assert
        Assert.Equal(1, contador.ContagemCodigos[200]);
        Assert.Equal(1, contador.ContagemIps["192.168.1.10"]);
        Assert.Equal(1, contador.ContagemEndpoints["/api/clients"]);
    }

    [Fact]
    public void RegistarLog_MesmoCodigoDuasVezes_Soma2EmVezDeSubstituir()
    {
        // Arrange
        var contador = new LogCounter();
        var entrada1 = new LogEntry("192.168.1.10", new DateTime(2026, 10, 05), 200, "/api/clients");
        var entrada2 = new LogEntry("10.0.0.23", new DateTime(2026, 10, 05), 200, "/api/users");

        // Act
        contador.RegistarLog(entrada1);
        contador.RegistarLog(entrada2);

        // Assert
        Assert.Equal(2, contador.ContagemCodigos[200]);
    }

    [Fact]
    public void RegistarErro_MesmoMotivoDuasVezes_IncrementaTipoErro()
    {
        // Arrange
        var contador = new LogCounter();

        // Act
        contador.RegistarErro("Formato inválido");
        contador.RegistarErro("Formato inválido");

        // Assert
        Assert.Equal(2, contador.TipoErro["Formato inválido"]);
    }
}
