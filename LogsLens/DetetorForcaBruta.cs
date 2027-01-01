namespace LogsLens;

public class DetetorForcaBruta
{
    public List<string> Detetar(IEnumerable<EntradaAuth> entradas, int numFalhas, int janelaMinutos)
    {
        var ipsAlertados = new List<string>();

        var falhasPorIp = entradas
            .Where(entrada => !entrada.Sucesso)
            .GroupBy(entrada => entrada.IP);

        foreach (var grupo in falhasPorIp)
        {
            List<EntradaAuth> falhas = grupo.OrderBy(entrada => entrada.Data).ToList();
            int esquerda = 0;

            for (int i = 0; i < falhas.Count; i++)
            {
                while (falhas[i].Data - falhas[esquerda].Data > TimeSpan.FromMinutes(janelaMinutos))
                {
                    esquerda++;
                }

                if (i - esquerda + 1 >= numFalhas)
                {
                    ipsAlertados.Add(grupo.Key);
                    break;
                }
            }
        }

        return ipsAlertados;
    }
}
