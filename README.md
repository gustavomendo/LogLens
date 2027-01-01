# LogLens

Aplicação de consola em C# (.NET 8) para analisar ficheiros de log de servidor: contagens, filtros, deteção de força bruta em tentativas de login SSH, e saída em JSON.

Projeto de treino focado em decomposição de problemas, programação orientada a objetos, parsing de texto e testes automatizados com xUnit.

## Funcionalidades

- **Logs de acesso nginx** (formato *combined*): parsing de cada linha, contagem de pedidos por código HTTP, top 5 IPs e top 5 endpoints com mais pedidos, deteção e contagem de linhas inválidas por motivo.
- **Filtros**: por código HTTP (`--codigo`) e por intervalo de datas (`--desde`/`--ate`), combináveis entre si.
- **Logs de autenticação Linux** (`auth.log`): parsing de tentativas de login SSH (sucesso/falha, utilizador, IP, data).
- **Deteção de força bruta**: alerta quando um IP acumula N falhas de login dentro de uma janela de M minutos (janela deslizante).
- **Saída em JSON**: qualquer um dos dois modos acima pode devolver o resultado em JSON em vez de texto, para consumo por outras ferramentas.
- Leitura em *stream* (`File.ReadLines`), sem carregar o ficheiro inteiro para memória — testado com ficheiros de mais de 1 milhão de linhas.

## Exemplo de uso

Correr a partir da pasta `LogsLens` (onde está o `.csproj`):

```bash
cd LogsLens

# Log de acesso nginx, sem filtros
dotnet run -- access.log

# Com filtro por código e intervalo de datas
dotnet run -- access.log --codigo 500 --desde 2026-10-01 --ate 2026-10-31

# Log de autenticação, deteção de força bruta (4 falhas em 5 minutos, por omissão)
dotnet run -- auth.log --formato auth

# Ajustar o limiar de deteção
dotnet run -- auth.log --formato auth --falhas 3 --janela 2

# Qualquer um dos modos anteriores, em JSON
dotnet run -- access.log --json
dotnet run -- auth.log --formato auth --json
```

### Flags disponíveis

| Flag | Aplica-se a | Descrição | Omissão |
| --- | --- | --- | --- |
| `--codigo <n>` | nginx | Filtra por código HTTP | sem filtro |
| `--desde <AAAA-MM-DD>` | nginx | Filtra a partir desta data (inclusive) | sem filtro |
| `--ate <AAAA-MM-DD>` | nginx | Filtra até esta data (inclusive) | sem filtro |
| `--formato <nginx\|auth>` | ambos | Formato do ficheiro de log | `nginx` |
| `--falhas <n>` | auth | Número de falhas para disparar o alerta | `4` |
| `--janela <n>` | auth | Janela de tempo em minutos | `5` |
| `--json` | ambos | Saída em JSON em vez de texto | texto |

## Arquitetura

| Classe / Interface | Responsabilidade |
| --- | --- |
| `IRegistoLog` | Interface mínima comum a qualquer entrada de log: `IP`, `Data` |
| `LogEntry` | Entrada de um log nginx: `IP`, `Data`, `Codigo`, `Endpoint` |
| `EntradaAuth` | Entrada de um log de autenticação: `IP`, `Data`, `Utilizador`, `Sucesso` |
| `ILogParser` | Contrato comum aos parsers: `TryParse(string, out IRegistoLog?, out string)` |
| `NginxAccessLogParser` | Converte uma linha do log nginx num `LogEntry` |
| `AuthLogParser` | Converte uma linha do `auth.log` numa `EntradaAuth` |
| `LogFilter` | Filtra `LogEntry` por código HTTP e/ou intervalo de datas |
| `LogCounter` | Acumula contagens por código, IP, endpoint e motivo de erro |
| `DetetorForcaBruta` | Deteta, por IP, se há N falhas de login dentro de uma janela de M minutos |
| `Program` | Orquestra leitura do ficheiro, escolha de parser, filtros/contagens ou deteção, e formato de saída |

Os dois parsers implementam a mesma interface (`ILogParser`) para que o resto do programa não precise de saber qual formato está a ler — só o parser concreto conhece os detalhes de cada formato de log.

## Limitações conhecidas

- O primeiro argumento da linha de comandos tem de ser sempre o caminho do ficheiro.
- Flags desconhecidas ou mal escritas são ignoradas silenciosamente (sem aviso).
- `/api/clients/42` e `/api/clients/15` contam como endpoints diferentes (sem normalização de parâmetros de rota).
- O fuso horário dos logs nginx não é considerado nas comparações de data.
- O `auth.log` não inclui o ano na data; assume-se o ano atual da máquina — falha perto da viragem de ano.
- Sem suporte a ficheiros bloqueados (`IOException` não tratada).

## Testes

```bash
cd LogLens.Tests
dotnet test
```

16 testes com xUnit, cobrindo casos de fronteira de data, parsing de linhas válidas/inválidas nos dois formatos, contagens, e o algoritmo de deteção de força bruta (incluindo o caso de falhas fora da janela de tempo e de tentativas com sucesso).

## Requisitos

- .NET 8 SDK

## Roteiro de versões

| Versão | Descrição |
| --- | --- |
| v0.1 | Leitura de logs, contagem por código HTTP, tratamento de linhas inválidas |
| v0.2 | Tops de IPs/endpoints, filtros por código e data |
| v0.3 | Testes unitários, leitura em stream para ficheiros grandes |
| v0.4 | Segundo formato de log (`auth.log`) via interface comum |
| v1.0 | Deteção de força bruta, saída em JSON |
