using LogsLens;

namespace LogLens.Tests;

public class NginxAccessLogParserTests
{
    [Fact]
    public void TryParse_LinhaValida_DevolveTrueELogEntryCorreto()
    {
        // Arrange
        var parser = new NginxAccessLogParser();
        string linha = "192.168.1.10 - - [05/Oct/2026:09:14:02 +0100] \"GET /api/clients HTTP/1.1\" 200 1532 \"-\" \"Mozilla/5.0\"";

        // Act
        bool resultado = parser.TryParse(linha, out LogEntry? entrada, out string motivoErro);

        // Assert
        Assert.True(resultado);
        Assert.Equal("192.168.1.10", entrada!.IP);
        Assert.Equal(200, entrada.Codigo);
        Assert.Equal("/api/clients", entrada.Endpoint);
        Assert.Equal(new DateTime(2026, 10, 05, 9, 14, 02), entrada.Data);
        Assert.Equal("", motivoErro);
    }

    [Fact]
    public void TryParse_MenosDeNovePartes_DevolveFalseComDadosInsuficientes()
    {
        // Arrange
        var parser = new NginxAccessLogParser();
        string linha = "192.168.1.10 - - [05/Oct/2026:09:14:02 +0100]";

        // Act
        bool resultado = parser.TryParse(linha, out LogEntry? entrada, out string motivoErro);

        // Assert
        Assert.False(resultado);
        Assert.Null(entrada);
        Assert.Equal("Dados insuficientes", motivoErro);
    }

    [Fact]
    public void TryParse_CodigoNaoNumerico_DevolveFalseComFormatoInvalido()
    {
        // Arrange
        var parser = new NginxAccessLogParser();
        string linha = "192.168.1.10 - - [05/Oct/2026:09:14:02 +0100] \"GET /api/clients HTTP/1.1\" abc 1532 \"-\" \"Mozilla/5.0\"";

        // Act
        bool resultado = parser.TryParse(linha, out LogEntry? entrada, out string motivoErro);

        // Assert
        Assert.False(resultado);
        Assert.Null(entrada);
        Assert.Equal("Formato inválido", motivoErro);
    }
}
