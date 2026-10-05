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

Dictionary<int, int> statusCodeCounts = new Dictionary<int, int>();

foreach (var logEntry in linhas)
{
    int statusCode = 0;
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
        Console.WriteLine("Linha corrompida: formato de código de status inválido.");
    }
    catch (IndexOutOfRangeException)
    {
        Console.WriteLine("Linha corrompida: A requisição não contem dados suficientes");
    }
}


Console.WriteLine("\nContagem de códigos de status: ");
foreach (var status in statusCodeCounts)
{
    Console.WriteLine($"{status.Key}: {status.Value} pedidos");
}


class FileReader
{
    public static IEnumerable<string> ReadLogFile(string filePath)
    {
        return File.ReadLines(filePath);
    }
}




