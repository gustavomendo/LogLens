using System.Globalization;

if (args.Length == 0)
{
    Console.WriteLine("Utilização: dotnet run -- <caminho_do_ficheiro_de_log> [--codigo <número>] [--desde <AAAA-MM-DD>] [--ate <AAAA-MM-DD>]");
    return;
}

string caminho = args[0];
IEnumerable<string> linhas;


int? filtroCodigo = null;
int indiceCodigo = Array.FindIndex(
    args,
    arg => arg.ToLower() == "--codigo");

if (indiceCodigo != -1)
{
    if (indiceCodigo + 1 >= args.Length)
    {
        Console.WriteLine("Falta o valor do --codigo. Exemplo: --codigo 500");
        return;
    }

    string valorCodigo = args[indiceCodigo + 1];

    if (!int.TryParse(valorCodigo, out int codigo))
    {
        Console.WriteLine($"Código inválido: {valorCodigo}. Indica um número, por exemplo --codigo 500");
        return;
    }

    filtroCodigo = codigo;
}

const string FormatoISO = "yyyy-MM-dd";
DateTime? filtroDataDesde = null;
int indiceDataDesde = Array.FindIndex(
    args, 
    arg => arg.ToLower() == "--desde");

if (indiceDataDesde != -1)
{
    if (indiceDataDesde + 1 >= args.Length)
    {
        Console.WriteLine("Falta o valor do --desde. Exemplo: --desde 2023-01-01");
        return;
    }
    string valorDataDesde = args[indiceDataDesde + 1];

    if (!DateTime.TryParseExact(
            valorDataDesde,
            FormatoISO,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime dataDesde))
    {
        Console.WriteLine($"Data inválida: {valorDataDesde}. Formato obrigatório: AAAA-MM-DD.");
        return;
    }
    filtroDataDesde = dataDesde;
}


DateTime? filtroDataAte = null;
DateTime? limiteDataAte = null;

int indiceDataAte = Array.FindIndex(
    args, 
    arg => arg.ToLower() == "--ate");

if (indiceDataAte != -1)
{
    if (indiceDataAte + 1 >= args.Length)
    {
        Console.WriteLine("Falta o valor do --ate. Exemplo: --ate 2023-01-01");
        return;
    }
    string valorDataAte = args[indiceDataAte + 1];

    if (!DateTime.TryParseExact(
            valorDataAte,
            FormatoISO,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime dataAte))
    {
        Console.WriteLine($"Data inválida: {valorDataAte}. Formato obrigatório: AAAA-MM-DD.");
        return;
    }
    filtroDataAte = dataAte;
    limiteDataAte = dataAte.AddDays(1);
    if (filtroDataDesde != null && limiteDataAte <= filtroDataDesde)
    {
        Console.WriteLine($"O valor do --ate ({valorDataAte}) não pode ser anterior ao valor do --desde ({filtroDataDesde.Value.ToString("yyyy-MM-dd")}).");
        return;
    }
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
Dictionary<string, int> contagemEndpoints = new();
Dictionary<int, int> statusCodeCounts = new();

const int TopN = 5;
const string FormatoDataLog = "dd/MMM/yyyy:HH:mm:ss";

foreach (var logEntry in linhas)
{
    contadorLinhas++;
    try
    {
        string[] partes = logEntry.Split(' ');
        int statusCode = int.Parse(partes[8]);
        string textoData = partes[3].TrimStart('[');

        DateTime dataLog = DateTime.ParseExact(
            textoData,
            FormatoDataLog,
            CultureInfo.InvariantCulture
        );

        if (filtroCodigo != null && statusCode != filtroCodigo)
        {
            continue;
        }

        if (filtroDataDesde != null && dataLog < filtroDataDesde)
        {
            continue;
        }

        if (limiteDataAte != null && dataLog >= limiteDataAte)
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
if (filtroDataDesde != null)
{
    Console.WriteLine($"Filtro: desde {filtroDataDesde.Value.ToString("yyyy-MM-dd")}");
}
if (filtroDataAte != null)
{
    Console.WriteLine($"Filtro: até {filtroDataAte.Value.ToString("yyyy-MM-dd")}");
}
if (filtroCodigo != null)
{
    Console.WriteLine($"Filtro: código {filtroCodigo}");
}

Console.WriteLine($"\nLinhas Lidas: {contadorLinhas}");
if (filtroCodigo != null || filtroDataDesde != null || filtroDataAte != null)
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

 static void ExibirTopPedidos(string nome, Dictionary<string, int> contagem, int topN)
{
    Console.WriteLine($"\nTop {topN} {nome} com mais pedidos: ");
    foreach (var item in contagem.OrderByDescending(x => x.Value).ThenBy(x => x.Key).Take(topN))
    {
        string palavraPedido = item.Value == 1 ? "pedido" : "pedidos";
        Console.WriteLine($"{item.Key}: {item.Value} {palavraPedido}");
    }
}

ExibirTopPedidos("IPs", contagemIps, TopN);
ExibirTopPedidos("Endpoints", contagemEndpoints, TopN);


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

