using LogsLens;

namespace LogLens.Tests;

public class DetetorForcaBrutaTests
{
    [Fact]
    public void Detetar_QuatroFalhasEmCincoMinutos_AlertaOIp()
    {
        // Arrange: mesmo caso calculado à mão (09:00:00, 09:01:30, 09:02:00, 09:06:00, 09:06:30)
        var detetor = new DetetorForcaBruta();
        var falhas = new List<EntradaAuth>
        {
            new EntradaAuth("admin", false, "203.0.113.15", new DateTime(2026, 10, 05, 9, 0, 0)),
            new EntradaAuth("admin", false, "203.0.113.15", new DateTime(2026, 10, 05, 9, 1, 30)),
            new EntradaAuth("admin", false, "203.0.113.15", new DateTime(2026, 10, 05, 9, 2, 0)),
            new EntradaAuth("admin", false, "203.0.113.15", new DateTime(2026, 10, 05, 9, 6, 0)),
            new EntradaAuth("admin", false, "203.0.113.15", new DateTime(2026, 10, 05, 9, 6, 30)),
        };

        // Act
        List<string> ipsAlertados = detetor.Detetar(falhas, numFalhas: 4, janelaMinutos: 5);

        // Assert
        Assert.Contains("203.0.113.15", ipsAlertados);
    }

    [Fact]
    public void Detetar_FalhasEspalhadasForaDaJanela_NaoAlerta()
    {
        // Arrange: 4 falhas, mas com mais de 5 minutos entre a primeira e a última
        var detetor = new DetetorForcaBruta();
        var falhas = new List<EntradaAuth>
        {
            new EntradaAuth("admin", false, "10.0.0.1", new DateTime(2026, 10, 05, 9, 0, 0)),
            new EntradaAuth("admin", false, "10.0.0.1", new DateTime(2026, 10, 05, 9, 10, 0)),
            new EntradaAuth("admin", false, "10.0.0.1", new DateTime(2026, 10, 05, 9, 20, 0)),
            new EntradaAuth("admin", false, "10.0.0.1", new DateTime(2026, 10, 05, 9, 30, 0)),
        };

        // Act
        List<string> ipsAlertados = detetor.Detetar(falhas, numFalhas: 4, janelaMinutos: 5);

        // Assert
        Assert.DoesNotContain("10.0.0.1", ipsAlertados);
    }

    [Fact]
    public void Detetar_LoginComSucesso_NaoContaParaAsFalhas()
    {
        // Arrange: 4 tentativas no mesmo minuto, mas uma é sucesso
        var detetor = new DetetorForcaBruta();
        var falhas = new List<EntradaAuth>
        {
            new EntradaAuth("admin", false, "10.0.0.2", new DateTime(2026, 10, 05, 9, 0, 0)),
            new EntradaAuth("admin", false, "10.0.0.2", new DateTime(2026, 10, 05, 9, 0, 10)),
            new EntradaAuth("admin", true, "10.0.0.2", new DateTime(2026, 10, 05, 9, 0, 20)),
            new EntradaAuth("admin", false, "10.0.0.2", new DateTime(2026, 10, 05, 9, 0, 30)),
        };

        // Act
        List<string> ipsAlertados = detetor.Detetar(falhas, numFalhas: 4, janelaMinutos: 5);

        // Assert: só há 3 falhas verdadeiras, não chega a 4
        Assert.DoesNotContain("10.0.0.2", ipsAlertados);
    }
}
