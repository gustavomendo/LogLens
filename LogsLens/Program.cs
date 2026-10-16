if (args.Length == 0)
{
    Console.WriteLine("Utilização: dotnet run <caminho_do_ficheiro_de_log>");
    return;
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
    return;
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine($"Acesso negado ao ficheiro {caminho}.");
    return;
}

if (!linhas.Any())
{
    Console.WriteLine($"O ficheiro {caminho} está vazio. Nenhum pedido para analisar.");
    return;
}

int contadorLinhas = 0;
Dictionary<string, int> tipoErro = new();
const string FormatoInvalido = "Formato inválido";
const string DadosInsuficientes = "Dados insuficientes";

Dictionary<string, int> contagemIps = new();
Dictionary<int, int> statusCodeCounts = new();
Dictionary<string, int> contagemEndpoints = new();

const int TopN = 5;

foreach (var logEntry in linhas)
{
    contadorLinhas++;
    try
    {
        string[] partes = logEntry.Split(' ');
        int statusCode = int.Parse(partes[8]);
        Contar(statusCodeCounts, statusCode);
        string ip = partes[0];
        Contar(contagemIps, ip);
        string endpoint = partes[6];
        Contar(contagemEndpoints, endpoint);
    }
    catch (FormatException)
    {
        Contar(tipoErro, FormatoInvalido);
    }
    catch (IndexOutOfRangeException)
    {
        Contar(tipoErro, DadosInsuficientes);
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

Console.WriteLine($"\nTop {TopN} IPs com mais pedidos: ");


foreach (var ip in contagemIps.OrderByDescending(x => x.Value).ThenBy(x => x.Key).Take(TopN))
{
    string palavraPedido = ip.Value == 1 ? "pedido" : "pedidos";
    Console.WriteLine($"{ip.Key}: {ip.Value} {palavraPedido}");
}

Console.WriteLine($"\nTop {TopN} Endpoints com mais pedidos: ");
foreach (var endpoint in contagemEndpoints.OrderByDescending(x => x.Value).ThenBy(x => x.Key).Take(TopN))
{
    string palavraPedido = endpoint.Value == 1 ? "pedido" : "pedidos";
    Console.WriteLine($"{endpoint.Key}: {endpoint.Value} {palavraPedido}");
}

// Soma 1 à contagem de uma chave: se ainda não existe, regista-a com 1.
// É genérico (TChave) para servir tanto os códigos HTTP (int) como os tipos de erro (string).
static void Contar<TChave>(Dictionary<TChave, int> contagens, TChave chave) where TChave : notnull
{
    if (contagens.ContainsKey(chave))
    {
        contagens[chave]++;
    }
    else
    {
        contagens[chave] = 1;
    }
}

class FileReader
{
    public static IEnumerable<string> ReadLogFile(string filePath)
    {
        return File.ReadLines(filePath);
    }
}