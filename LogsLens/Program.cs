string linha = "abc";

int statusCode = 0;
try
{
    statusCode = int.Parse(linha.Split(' ')[8]); // Extracting the status code from the log entry
    Console.WriteLine($"Status Code: {statusCode}");
}
catch (FormatException)
{
    Console.WriteLine("Linha corrompida: formato de código de status inválido.");
}
catch (IndexOutOfRangeException)
{
    Console.WriteLine("Linha corrompida: A requisição não contem dados suficientes");
}