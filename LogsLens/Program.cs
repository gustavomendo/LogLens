using System.IO;

if (args.Length == 0)
{
    Console.WriteLine("Utilização: dotnet run <caminho_do_ficheiro_de_log>");
    return; // Encerra o programa
}

string caminho = args[0];

string[] linhas = FileReader.ReadLogFile(caminho);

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
    public static string[] ReadLogFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"O arquivo {filePath} não foi encontrado.");
        }
        return File.ReadAllLines(filePath);
    }
}




