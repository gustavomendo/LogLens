using LogsLens;
using System.Globalization;
using System.Text.Json;
NginxAccessLogParser parser = new NginxAccessLogParser();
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


string formato = "nginx";
int indiceFormato = Array.FindIndex(args, arg => arg.ToLower() == "--formato");
if (indiceFormato != -1)
{
    if (indiceFormato + 1 >= args.Length)
    {
        Console.WriteLine("Falta o valor do --formato. Exemplo: --formato auth");
        return;
    }
    string valorFormato = args[indiceFormato + 1].ToLower();
    if (valorFormato != "nginx" && valorFormato != "auth")
    {
        Console.WriteLine($"Formato inválido: {valorFormato}. Usa \"nginx\" ou \"auth\".");
        return;
    }
    formato = valorFormato;
}

int numFalhas = 4;
int indiceFalhas = Array.FindIndex(args, arg => arg.ToLower() == "--falhas");
if (indiceFalhas != -1)
{
    if (indiceFalhas + 1 >= args.Length || !int.TryParse(args[indiceFalhas + 1], out numFalhas))
    {
        Console.WriteLine("Valor inválido para --falhas. Exemplo: --falhas 4");
        return;
    }
}

int janela = 5;
int indiceJanela = Array.FindIndex(args, arg => arg.ToLower() == "--janela");
if (indiceJanela != -1)
{
    if (indiceJanela + 1 >= args.Length || !int.TryParse(args[indiceJanela + 1], out janela))
    {
        Console.WriteLine("Valor inválido para --janela. Exemplo: --janela 5");
        return;
    }
}

bool json = Array.Exists(args, arg => arg.ToLower() == "--json");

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

if (formato == "auth")
{
    ProcessarAuth(caminho, linhas, numFalhas, janela, json);
    return;
}

int contadorLinhas = 0;
const string FormatoInvalido = "Formato inválido";
const string DadosInsuficientes = "Dados insuficientes";


const int TopN = 5;
LogFilter filtro = new LogFilter(filtroCodigo, filtroDataDesde, limiteDataAte);
LogCounter contador = new LogCounter(); 
foreach (var logEntry in linhas)
{
    contadorLinhas++;
    if (!parser.TryParse(logEntry, out IRegistoLog? entrada, out string motivoErro))
    {
       contador.RegistarErro(motivoErro);
       continue;
    }
    else if (entrada is LogEntry entradaNginx)
    {
        if (!filtro.Filtrar(entradaNginx))
        {
            continue;
        }
       contador.RegistarLog(entradaNginx);
    }
}
int linhasInvalidas = contador.TipoErro.Values.Sum();
int linhasValidas = contadorLinhas - linhasInvalidas;
bool comFiltro = filtroCodigo != null || filtroDataDesde != null || filtroDataAte != null;

List<string> topIps = contador.ContagemIps.OrderByDescending(x => x.Value).ThenBy(x => x.Key).Take(TopN).Select(x => $"{x.Key}: {x.Value}").ToList();
List<string> topEndpoints = contador.ContagemEndpoints.OrderByDescending(x => x.Value).ThenBy(x => x.Key).Take(TopN).Select(x => $"{x.Key}: {x.Value}").ToList();

if (json)
{
    var resultado = new
    {
        Ficheiro = caminho,
        LinhasLidas = contadorLinhas,
        LinhasValidas = comFiltro ? (int?)null : linhasValidas,
        LinhasInvalidas = comFiltro ? (int?)null : linhasInvalidas,
        LinhasQueCorrespondemAoFiltro = comFiltro ? (int?)contador.ContagemCodigos.Values.Sum() : null,
        ContagemPorCodigo = contador.ContagemCodigos,
        TopIps = topIps,
        TopEndpoints = topEndpoints
    };
    Console.WriteLine(JsonSerializer.Serialize(resultado, new JsonSerializerOptions { WriteIndented = true }));
    return;
}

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
if (comFiltro)
{
    Console.WriteLine($"Linhas que correspondem ao filtro: {contador.ContagemCodigos.Values.Sum()}");
}
else
{
    Console.WriteLine($"Linhas Válidas: {linhasValidas}");
    Console.WriteLine($"Linhas Inválidas: {linhasInvalidas}");

    Console.WriteLine("\nLinhas inválidas por tipo de erro: ");
    Console.WriteLine($"{FormatoInvalido}: {contador.TipoErro.GetValueOrDefault(FormatoInvalido, 0)}");
    Console.WriteLine($"{DadosInsuficientes}: {contador.TipoErro.GetValueOrDefault(DadosInsuficientes, 0)}");
}

Console.WriteLine("\nContagem de códigos de status: ");
foreach (var status in contador.ContagemCodigos.OrderBy(x => x.Key))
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

ExibirTopPedidos("IPs", contador.ContagemIps, TopN);
ExibirTopPedidos("Endpoints", contador.ContagemEndpoints, TopN);

static void ProcessarAuth(string caminho, IEnumerable<string> linhas, int numFalhas, int janela, bool json)
{
    var authParser = new AuthLogParser();
    var detetor = new DetetorForcaBruta();
    var entradasValidas = new List<EntradaAuth>();
    int linhasLidas = 0;
    int linhasInvalidas = 0;

    foreach (var linha in linhas)
    {
        linhasLidas++;
        if (!authParser.TryParse(linha, out IRegistoLog? entrada, out string motivoErro))
        {
            linhasInvalidas++;
            continue;
        }
        if (entrada is EntradaAuth entradaAuth)
        {
            entradasValidas.Add(entradaAuth);
        }
    }

    List<string> ipsAlertados = detetor.Detetar(entradasValidas, numFalhas, janela);

    if (json)
    {
        var resultado = new
        {
            Ficheiro = caminho,
            LinhasLidas = linhasLidas,
            LinhasValidas = linhasLidas - linhasInvalidas,
            LinhasInvalidas = linhasInvalidas,
            IpsAlertados = ipsAlertados
        };
        Console.WriteLine(JsonSerializer.Serialize(resultado, new JsonSerializerOptions { WriteIndented = true }));
        return;
    }

    Console.WriteLine($"\nFicheiro: {caminho}");
    Console.WriteLine($"Linhas Lidas: {linhasLidas}");
    Console.WriteLine($"Linhas Válidas: {linhasLidas - linhasInvalidas}");
    Console.WriteLine($"Linhas Inválidas: {linhasInvalidas}");

    Console.WriteLine($"\nDeteção de força bruta (--falhas {numFalhas} em --janela {janela} minutos):");
    if (ipsAlertados.Count == 0)
    {
        Console.WriteLine("Nenhum IP alertado.");
    }
    else
    {
        foreach (var ip in ipsAlertados)
        {
            Console.WriteLine($"ALERTA: {ip}");
        }
    }
}

class FileReader
{
    public static IEnumerable<string> ReadLogFile(string filePath)
    {
        return File.ReadLines(filePath);
    }
}

