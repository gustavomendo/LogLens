string[] linhas =
{
    "192.168.1.10 - - [05/Oct/2026:09:14:02 +0100] \"GET /api/clients HTTP/1.1\" 200 1532 \"-\" \"Mozilla/5.0\"",
    "192.168.1.10 - - [05/Oct/2026:09:14:05 +0100] \"POST /api/login HTTP/1.1\" 401 87 \"-\" \"curl/8.4.0\"",
    "10.0.0.23 - - [05/Oct/2026:09:15:11 +0100] \"GET /api/clients/42 HTTP/1.1\" 404 120 \"-\" \"Mozilla/5.0\"",
    "esta linha está corrompida e não segue o formato",
    "10.0.0.23 - - [05/Oct/2026:09:16:40 +0100] \"GET /health HTTP/1.1\" 200 2 \"-\" \"kube-probe/1.29\"",
    "203.0.113.7 - - [05/Oct/2026:09:17:03 +0100] \"POST /api/login HTTP/1.1\" 500 45 \"-\" \"python-requests/2.31\""
};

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
foreach (var kvp in statusCodeCounts)
{
    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
}