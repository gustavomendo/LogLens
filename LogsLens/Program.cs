if (args.Length == 0)
{
    Console.WriteLine("Utilização: dotnet run -- <caminho_do_ficheiro_de_log> [--codigo <número>]");
    return;
}

string caminho = args[0];
IEnumerable<string> linhas;

// --- Ler e validar o filtro --codigo (opcional) ---
// int? significa "um int que pode não ter valor": null = sem filtro.
int? filtroCodigo = null;
int indiceCodigo = Array.IndexOf(args, "--codigo");

if (indiceCodigo != -1)
{
    // A flag existe, mas não tem nenhum valor a seguir.
    if (indiceCodigo + 1 >= args.Length)
    {
        Console.WriteLine("Falta o valor do --codigo. Exemplo: --codigo 500");
        return;
    }

    string valorCodigo = args[indiceCodigo + 1];

    // Converter para int também serve de validação:
    // se falhar, o utilizador não escreveu um número.
    if (!int.TryParse(valorCodigo, out int codigo))
    {
        Console.WriteLine($"Código inválido: {valorCodigo}. Indica um número, por exemplo --codigo 500");
        return;
    }

    filtroCodigo = codigo;
}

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

        // O filtro é aplicado depois de extrair o código e antes de contar:
        // as linhas que não correspondem não entram em nenhuma contagem.
        if (filtroCodigo != null && statusCode != filtroCodigo)
        {
            continue;
        }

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
if (filtroCodigo != null)
{
    Console.WriteLine($"Filtro: código {filtroCodigo}");
}

Console.WriteLine($"\nLinhas Lidas: {contadorLinhas}");
if (filtroCodigo != null)
{
    Console.WriteLine($"Linhas que correspondem ao filtro: {statusCodeCounts.Values.Sum()}");
}
else
{
    Console.WriteLine($"Linhas Válidas: {contadorLinhas - linhasInvalidas}");
    Console.WriteLine($"Linhas Inválidas: {linhasInvalidas}");

    Console.WriteLine("\nLinhas inválidas por tipo de erro: ");
    Console.WriteLine($"{FormatoInvalido}: {tipoErro.GetValueOrDefault(FormatoInvalido, 0)}");
    Console.WriteLine($"{DadosInsuficientes}: {tipoErro.GetValueOrDefault(DadosInsuficientes, 0)}");
}

Console.WriteLine("\nContagem de códigos de status: ");
foreach (var status in statusCodeCounts.OrderBy(x => x.Key))
{
    string palavraPedido = status.Value == 1 ? "pedido" : "pedidos";
    Console.WriteLine($"{status.Key}: {status.Value} {palavraPedido}");
}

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