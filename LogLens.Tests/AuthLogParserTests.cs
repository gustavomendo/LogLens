using LogsLens;

namespace LogLens.Tests;

public class AuthLogParserTests
{
    [Fact]
    public void TryParse_LinhaValidaComFalha_DevolveTrueEEntradaAuthCorreta()
    {
        // Arrange
        var parser = new AuthLogParser();
        string linha = "Oct  5 09:14:02 host sshd[1234]: Failed password for admin from 1.2.3.4 port 5678 ssh2";

        // Act
        bool resultado = parser.TryParse(linha, out IRegistoLog? entrada, out string motivoErro);

        // Assert
        Assert.True(resultado);
        var entradaAuth = Assert.IsType<EntradaAuth>(entrada);
        Assert.Equal("admin", entradaAuth.Utilizador);
        Assert.Equal("1.2.3.4", entradaAuth.IP);
        Assert.False(entradaAuth.Sucesso);
        Assert.Equal("", motivoErro);
    }

    [Fact]
    public void TryParse_LinhaValidaComSucesso_DevolveSucessoTrue()
    {
        // Arrange
        var parser = new AuthLogParser();
        string linha = "Oct 15 10:22:05 host sshd[999]: Accepted password for root from 10.0.0.5 port 22 ssh2";

        // Act
        bool resultado = parser.TryParse(linha, out IRegistoLog? entrada, out string motivoErro);

        // Assert
        Assert.True(resultado);
        var entradaAuth = Assert.IsType<EntradaAuth>(entrada);
        Assert.True(entradaAuth.Sucesso);
    }

    [Fact]
    public void TryParse_MenosDeOnzePartes_DevolveFalseComDadosInsuficientes()
    {
        // Arrange
        var parser = new AuthLogParser();
        string linha = "Oct 5 09:14:02";

        // Act
        bool resultado = parser.TryParse(linha, out IRegistoLog? entrada, out string motivoErro);

        // Assert
        Assert.False(resultado);
        Assert.Null(entrada);
        Assert.Equal("Dados insuficientes", motivoErro);
    }

    [Fact]
    public void TryParse_PalavraDeEstadoDesconhecida_DevolveFalseComFormatoInvalido()
    {
        // Arrange
        var parser = new AuthLogParser();
        string linha = "Oct 15 10:22:05 host sshd[999]: Invalid password for root from 10.0.0.5 port 22 ssh2";

        // Act
        bool resultado = parser.TryParse(linha, out IRegistoLog? entrada, out string motivoErro);

        // Assert
        Assert.False(resultado);
        Assert.Null(entrada);
        Assert.Equal("Formato inválido", motivoErro);
    }
}
