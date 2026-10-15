using System.IO;

if (args.Length == 0)
{
    Console.WriteLine("Utilização: dotnet run <caminho_do_ficheiro_de_log>");
    return; // Encerra o programa
}
string caminho = args[0];
IEnumerable<string> linhas;

try
{

    linhas = FileReader.ReadLogFile(caminho);
}
catch (FileNotFoundException)
{
    Console.WriteLine($"O ficheiro {caminho} não foi encontrado.");
    return; // Encerra o programa

}
catch (UnauthorizedAccessException)
{
    Console.WriteLine($"Acesso negado ao ficheiro {caminho}.");
    return; // Encerra o programa
}

if (!linhas.Any())
{
    Console.WriteLine($"O ficheiro {caminho} está vazio. Nenhum pedido para analisar.");
    return; // Encerra o programa
}

int contadorLinhas = 0;
Dictionary<string, int> tipoErro = new();
const string FormatoInvalido = "Formato inválido";
const string DadosInsuficientes = "Dados insuficientes";

Dictionary<int, int> statusCodeCounts = new();

foreach (var logEntry in linhas)
{
    int statusCode = 0;
    contadorLinhas++;
    try
    {
        statusCode = int.Parse(logEntry.Split(' ')[8]);
        if (statusCodeCounts.ContainsKey(statusCode))
        {
            statusCodeCounts[statusCode]++;
        }
        else
        {
            statusCodeCounts[statusCode] = 1;
        }
    }
    catch (FormatException)
    {
        if (!tipoErro.ContainsKey(FormatoInvalido))
        {
            tipoErro[FormatoInvalido] = 1;
        }
        else
        {
            tipoErro[FormatoInvalido]++;
        }

    }
    catch (IndexOutOfRangeException)
    {
        if (!tipoErro.ContainsKey(DadosInsuficientes))
        {
            tipoErro[DadosInsuficientes] = 1;
        }
        else
        {
            tipoErro[DadosInsuficientes]++;
        }
    }
}
int linhasInvalidas = tipoErro.Values.Sum();

Console.WriteLine($"\nFicheiro: {caminho}");
Console.WriteLine($"\nLinhas Lidas: {contadorLinhas}");
Console.WriteLine($"Linhas Válidas: {contadorLinhas - linhasInvalidas}");
Console.WriteLine($"Linhas Inválidas: {linhasInvalidas}");

Console.WriteLine("\nContagem de códigos de status: ");
foreach (var status in statusCodeCounts.OrderBy(x => x.Key))
{
    string palavraPedido = status.Value == 1 ? "pedido" : "pedidos";
    Console.WriteLine($"{status.Key}: {status.Value} {palavraPedido}");
}

Console.WriteLine("\nLinhas inválidas por tipo de erro: ");
Console.WriteLine($"{FormatoInvalido}: {tipoErro.GetValueOrDefault(FormatoInvalido, 0)}");
Console.WriteLine($"{DadosInsuficientes}: {tipoErro.GetValueOrDefault(DadosInsuficientes, 0)}");

class FileReader
{
    public static IEnumerable<string> ReadLogFile(string filePath)
    {
        return File.ReadLines(filePath);
    }
}