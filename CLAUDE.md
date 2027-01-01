# Contexto do projeto LogLens e do meu percurso de aprendizagem

Este ficheiro dá contexto ao Claude Code. Lê-o antes de qualquer tarefa neste repositório.

## Quem sou

- Programador júnior .NET (20 anos), trabalhador-estudante.
- Trabalho com C#, .NET, ASP.NET/APIs, Blazor, SQL Server, Git, Docker; algum Python e React/Expo.
- Licenciatura em Engenharia de Redes e Segurança Informática (ISTEC Porto), em regime pós-laboral.
- Objetivo de longo prazo: backend .NET forte, com sistemas, redes, segurança e cloud.
- O meu maior ponto fraco: decompor problemas e saber por onde começar sem depender de IA.

## Como quero que me ajudes (regras obrigatórias)

Este projeto é para **aprender**, não para entregar depressa. Age como mentor sénior.

- **Não escrevas código completo sem eu pedir explicitamente** ("dá-me o código", "implementa").
- Ensina antes de implementar: explica o conceito, faz perguntas, deixa-me tentar e depois revê.
- **Uma coisa de cada vez.** Listas longas de correções fazem-me tratar só de uma parte. No máximo 5 perguntas por vez.
- **Mensagens curtas:** uma pergunta por mensagem, com um exemplo concreto. Sem resumos longos nem várias tabelas juntas — perco-me e acabo por dizer "não percebi".
- **Decisão antes do código:** antes de implementar, pede-me a decisão e uma frase de justificação.
- **Regra da explicação:** código gerado por IA só fica se eu o conseguir explicar linha a linha.
- Se usares código gerado (nível 6–7), pede-me para o reescrever sozinho no dia seguinte.
- Nas revisões, separa: crítico / recomendado / opcional. Não reescrevas por preferência de estilo.
- Feedback honesto e específico, sem elogios automáticos. Português de Portugal.
- Não afirmes ter testado código que não correste.

### Níveis de ajuda da IA

| Nível | Ajuda |
| --- | --- |
| 0 | Nenhuma |
| 1 | Pato de borracha: só perguntas |
| 2 | Uma pista, sem código |
| 3 | Explicação de conceito com um exemplo **diferente** do meu caso |
| 4 | Revisão do meu código/desenho, sem reescrever |
| 5 | Esqueleto / pseudo-código |
| 6 | Código para uma parte isolada |
| 7 | Código completo |

No LogLens: implementação no nível 0–2; desenho até ao nível 4. Sobe um nível de cada vez, depois de eu tentar ~25 min.

### Hábitos meus a vigiar

- Tendo a saltar as perguntas de "porquê" e as previsões, e a ir direto ao código. Insiste nelas.
- Tendo a corrigir só parte de uma lista de feedback. Prefiro um ponto de cada vez.
- Quando estou preso, peço a resposta. Dá-a depois de duas tentativas reais, com a regra da explicação.
- Respondo "porque é mais profissional/flexível" em vez de uma razão concreta. Pede-me o porquê verdadeiro.

## Ambiente

- Windows (computador pessoal) + Visual Studio para editar.
- O Windows (Smart App Control / Controlo de Aplicações) **bloqueia o .exe e a .dll** compilados. Por isso o programa **corre no WSL**.
- WSL: **Ubuntu 26.04 LTS** (definido como predefinido; atenção à distribuição `docker-desktop`, que não é para usar).
- .NET 8 instalado no Ubuntu com o script oficial `dotnet-install.sh --channel 8.0` (o `apt` não tem .NET 8 no 26.04), em `~/.dotnet`. Foi preciso `sudo apt install libicu-dev`.
- Pasta do projeto: `C:\DEV\LogsLens\LogsLens` = `/mnt/c/DEV/LogsLens/LogsLens`.
- Correr: `dotnet run -- access.log [--codigo 500] [--desde 2026-10-05] [--ate 2026-10-05]`
- Repositório: github.com/gustavomendo/LogLens (pasta/solução chamam-se `LogsLens`).
- Se houver erros estranhos de compilação ao alternar Windows/Linux: apagar `bin` e `obj`.

## O projeto: LogLens

Aplicação de consola em C# (.NET 8) que lê ficheiros de log de acesso (formato *combined* do nginx) e responde a perguntas: pedidos por código HTTP, linhas inválidas, top de IPs e endpoints, filtros. Projeto de treino de decomposição, OOP, parsing e testes. Mais tarde será absorvido pelo projeto principal (Sentinela).

### Versões planeadas

| Versão | Funcionalidades | Estado |
| --- | --- | --- |
| v0.1 | Ler log; contar pedidos por código HTTP; tratar linhas inválidas | ✅ Concluída |
| v0.2 | Top IPs e endpoints; filtros por código e data | ✅ Concluída (05/11/2026, commit `a230ad2`) |
| v0.3 | Testes unitários (xUnit) do parser e das consultas; ficheiros grandes em stream | ✅ Concluída (29/12/2026) |
| v0.4 | Segundo formato: `auth.log` do Linux, através de uma interface `ILogParser` | ✅ Concluída (01/01/2027) |
| v1.0 | Deteção de força bruta (N falhas do mesmo IP em M minutos) → alerta; saída em JSON | ✅ Concluída (01/01/2027) |

Sem BD, API, autenticação ou Docker neste projeto. Logging não é necessário.

### Estado atual do código (Program.cs, top-level statements)

- Valida `args` (guard clause) e lê o caminho de `args[0]`. Mensagem de utilização com as 3 flags, cada uma opcional.
- Flags procuradas com `Array.FindIndex(args, arg => arg.ToLower() == "--flag")`: aceitam maiúsculas/minúsculas sem alterar o `args` (o caminho do ficheiro mantém-se).
- `--codigo <n>`: `int.TryParse`; `int? filtroCodigo` (null = sem filtro). Erro se faltar o valor ou não for número.
- `--desde` / `--ate`: `DateTime.TryParseExact` com `const FormatoISO = "yyyy-MM-dd"` e `CultureInfo.InvariantCulture`. `DateTime? filtroDataDesde`, `filtroDataAte` (o que o utilizador escreveu, para mostrar) e `limiteDataAte` (= `--ate` + 1 dia, para filtrar). Erro se faltar o valor, se a data for inválida ou se o `--ate` for anterior ao `--desde`.
- `FileReader.ReadLogFile` devolve `IEnumerable<string>` com `File.ReadLines` (leitura linha a linha).
- `try/catch` à volta da leitura: `FileNotFoundException`, `UnauthorizedAccessException`. Ficheiro vazio: mensagem e termina.
- Ciclo: `Split(' ')` uma vez para `string[] partes`; código em `[8]`, IP em `[0]`, endpoint em `[6]`, data em `[3]` (sem o `[`), lida com `ParseExact` e `const FormatoDataLog = "dd/MMM/yyyy:HH:mm:ss"` (declarada fora do ciclo).
- Filtros aplicados com `continue`, juntos com E: código, `dataLog < filtroDataDesde`, `dataLog >= limiteDataAte`.
- Linhas inválidas: `FormatException` → "Formato inválido"; `IndexOutOfRangeException` → "Dados insuficientes" (constantes), contadas num `Dictionary<string,int>`.
- Método genérico `Contar<TChave>(Dictionary<TChave,int>, TChave) where TChave : notnull` (static).
- Função local `ExibirTopPedidos(string nome, Dictionary<string,int> contagem, int topN)` para os tops de IPs e endpoints.
- Output: ficheiro, uma linha "Filtro:" por filtro ativo, linhas lidas/válidas/inválidas (ou "correspondem ao filtro" se houver algum filtro), contagem por código ordenada por código, singular/plural, top N IPs e endpoints (`OrderByDescending(Value).ThenBy(Key).Take(TopN)`), `const int TopN = 5`.

### Decisões tomadas (e porquê)

- Código HTTP como `int`: a conversão também valida.
- Partir pelos espaços e usar posição [8]: chega para a v0.1; risco se houver espaços antes do código (a linha passa a inválida, não é contada com valor errado).
- Só usar o primeiro argumento como ficheiro; os restantes são flags.
- Ficheiro vazio não é erro: informa e termina.
- Exceções para ficheiro inexistente/sem permissões (situação excecional); para linhas inválidas, exceções são uma decisão a rever (linhas inválidas são normais; alternativa: `TryParse` + verificar `Length`).
- `ReadLines` em vez de `ReadAllLines`: ficheiros grandes não cabem em memória.
- Contagem por código ordenada por código (previsível, agrupa 2xx/4xx/5xx); tops ordenados por número de pedidos.
- Empates nos tops: desempate alfabético por chave (opção A). Limitação: esconde IPs com a mesma contagem; ordena IPs como texto, não como números.
- Com filtro: as linhas inválidas não são mostradas; mostra "linhas lidas" e "linhas que correspondem ao filtro".
- Validar o input do utilizador antes de abrir o ficheiro.
- Linhas inválidas mostradas antes dos resultados: quem lê fica a saber, antes de ver os números, quanto pode confiar neles.
- **Filtro por data (v0.2):**
  - Datas do utilizador em ISO (`2026-10-05`), não no formato do log: o input não depende do tipo de log (o `auth.log` usa `Oct  5 09:14:02`, sem ano). Cada formato converte a sua data para `DateTime` e compara-se esse valor.
  - `TryParseExact` + `InvariantCulture`: a data é lida sempre da mesma maneira, seja qual for a configuração de idioma/região da máquina (o `TryParse` lia `05/10/2026` como 5 de outubro ou 10 de maio).
  - Intervalo semiaberto: conta se `data >= desde` e `data < ate + 1 dia`. Uma data sem hora vale 00:00; sem o +1 dia, `--ate 05` deixava de fora o dia 5 (0 linhas em vez de 2). Com `<=` contava a linha das 06/Oct 00:00:00. Rejeitada a alternativa de apagar a hora de cada linha: trabalho por linha e deixa de funcionar se um dia houver horas.
  - O +1 dia é calculado uma vez, fora do ciclo.
  - Duas variáveis para o `--ate` (`filtroDataAte` para mostrar, `limiteDataAte` para filtrar): cada variável tem um só significado; senão o output mostrava 06 quando o utilizador escreveu 05.
  - `--desde` e `--ate` opcionais em separado: mais flexível; custo: mais casos a testar.
  - Filtros juntam-se com E: com `--codigo 500 --desde ...`, uma linha do dia certo com 200 não conta.
  - Data inválida → erro e termina (ignorar o filtro induziria em erro). `--ate` anterior ao `--desde` → erro; datas iguais são válidas (= esse dia inteiro).
- Flags aceitam maiúsculas/minúsculas, comparando cada argumento sem alterar o `args`: converter o `args` todo partia o caminho do ficheiro no Linux (`Access.log` ≠ `access.log`).

### Limitações conhecidas (registadas)

- O primeiro argumento tem de ser o ficheiro (`--codigo 500 access.log` falha). Bibliotecas como `System.CommandLine` resolveriam.
- Flags desconhecidas ou mal escritas (ex.: `--desd`) são ignoradas sem aviso: o resultado aparece sem filtro.
- `/api/clients/42` e `/api/clients/15` contam como endpoints diferentes.
- `IOException` (ficheiro bloqueado) não é tratada.
- Com `IEnumerable`, o `Any()` + `foreach` abre o ficheiro duas vezes.
- **Fuso horário ignorado** (`+0100` em `partes[4]` não é lido): as horas comparam-se tal como aparecem. Falha na noite da mudança de hora (uma hora repete-se) e com logs de servidores em fusos diferentes. A rever na v1.0 (janelas de minutos).
- Os blocos de leitura do `--desde` e do `--ate` são quase iguais (candidato a método quando os parsers forem para classes, v0.4).
- `arg.ToLower()` depende da cultura da máquina (caso do "I" turco); `string.Equals(..., StringComparison.OrdinalIgnoreCase)` seria mais robusto. Irrelevante para estas flags.

### Ficheiros de teste

- `access.log` com 41 linhas (2 inválidas: 1 formato inválido, 1 dados insuficientes; 38 do dia 05/Oct e 1 do dia 06/Oct; inclui o IP `203.0.113.15` com 3×401 + 1×429 — caso de teste para a v1.0).
- `vazio.log` (vazio). Testar também `naoexiste.log`.
- Resultados esperados verificados com o terminal: `cut -d' ' -f1 access.log | sort | uniq -c | sort -rn | head -5` (IPs) e `-f7` (endpoints).
- Casos do filtro por data confirmados no WSL: `--desde 2026-10-06` → 1; `--ate 2026-10-05` → 38; `--desde 2026-10-06 --ate 2026-10-06` → 1; `--desde 2026-10-06 --ate 2026-10-05` → erro; `--CODIGO 500 --Desde 2026-10-05 --ATE 2026-10-05` → 4.

## Pendentes e próximos passos

**Perguntas de "porquê" em aberto (retomar antes de começar a v0.3):**

1. Regra da explicação sobre o `--codigo`: (a) ✅ respondida (05/11/2026): validar antes = erro imediato sem ler o ficheiro; validar depois = o utilizador espera pela leitura toda para saber que escreveu mal ("fail fast"); (b) ✅ respondida: falha esperada (`--codigo abc`) → `TryParse`; situação excecional (ficheiro inexistente) → exceção. Linhas mal formadas no log são **esperadas** (têm contador e secção no output) → o `int.Parse` + `catch` do ciclo está na categoria errada: trocar por `TryParse` + verificar `Length` **na v0.3, depois de haver testes** que protejam o refactor. (A pergunta "quanto vale `filtroCodigo` sem flag" já está respondida: `null`, e porque não `0`.)
2. `ExibirTopPedidos`: ✅ porque é que o título recebe só a palavra (o texto comum fica num só sítio dentro do método; com o título inteiro, mudar "com mais pedidos" obrigava a alterar cada chamada); ✅ e porque é que `topN` é parâmetro e não a constante (cada chamada escolhe o seu tamanho, ex.: 5 IPs e 10 endpoints; com a constante lá dentro, todos os tops teriam 5 — hoje ambos usam 5, por isso é flexibilidade ainda não usada). ✅ Tornado `static` (commit `08e5b01`): o compilador impede-o de usar por engano variáveis que não recebeu.
3. ✅ Reescrita a frio (15/11/2026): `Contar` escrito de memória, certo; `int? filtroCodigo = null` e `FindIndex` certos e explicados volta a volta. Os dois `if` (falta valor / `TryParse`) dados por feitos — o código volta a ser mexido na v0.3.
4. ✅ Testes do `--codigo` sem valor ("Falta o valor": `indiceCodigo + 1 >= args.Length`, a posição do valor não existe) e com `abc` ("Código inválido": `TryParse` falha).

**Desenho da v0.3 (decidido em 15/11/2026):**

- `LogEntry`: uma linha já lida — `IP` (`string`), `Data` (`DateTime`), `Codigo` (`int`), `Endpoint` (`string`). Só os campos que o programa usa. **Imutável**: valores recebidos no construtor e só de leitura, para o `LogEntry` não mudar depois de criado (preferido ao `required` com `set`).
- Parser: `bool TryParse(string linha, out LogEntry entrada, out string motivoErro)` — mesmo padrão do `int.TryParse` (linha inválida é falha esperada, não exceção). O segundo `out` mantém para o utilizador a distinção "Formato inválido" / "Dados insuficientes" (rejeitada a alternativa de devolver só `bool` e perder essa informação).
- O parser do nginx chama-se `NginxAccessLogParser`: o nome diz o formato (na v0.4 haverá o `AuthLogParser`).
- Filtrar e contar são duas responsabilidades (regra do "e") → duas classes:
  - `LogFilter`: recebe no **construtor**, uma vez, o que o utilizador pediu (código, desde, limite até — este já com o "+1 dia" somado por quem chama, não pelo próprio `LogFilter`); método `Filtrar(LogEntry)` devolve `bool` (passa ou não).
  - `LogCounter`: 4 propriedades só de leitura (`ContagemCodigos`, `ContagemIps`, `ContagemEndpoints`, `TipoErro`); `RegistarLog(LogEntry)` e `RegistarErro(string)`.
- Ordem de implementação: `LogEntry` → parser → filtro → contador → testes de cada um.

**v0.3 — testes com xUnit:** ✅ concluído (29/12/2026)

5. ✅ Projeto `LogLens.Tests` criado, com referência ao `LogsLens`.
6. ✅ Testes do `LogFilter` (3 casos de fronteira de data: meia-noite do `LimiteAte`, dentro do limite, igualdade em `Desde`), do `NginxAccessLogParser.TryParse` (linha válida, dados insuficientes, formato inválido) e do `LogCounter` (contagem simples, soma em vez de substituir, `RegistarErro`). 9 testes, todos a passar.
7. ✅ `Program.cs` já usa `LogEntry` + `NginxAccessLogParser` + `LogFilter` + `LogCounter` em vez da lógica inline — output confirmado igual ao de antes do refactor (41/39/2 sem filtro; 38 com `--ate 2026-10-05`; 1 com `--desde 2026-10-06`; 4 com `--codigo 500 --desde/--ate 2026-10-05`).
8. ✅ Ficheiros grandes em stream: testado com ficheiro de 128MB/1,3M linhas — memória subiu só ~28MB face ao ficheiro pequeno, confirma que o `File.ReadLines` não carrega tudo para RAM.

**v0.4:** ✅ concluído (01/01/2027)

- `IRegistoLog` (interface): `IP`, `Data` — mínimo comum aos dois formatos.
- `LogEntry : IRegistoLog` (nginx, já existia) e `EntradaAuth : IRegistoLog` (novo: `Utilizador`, `Sucesso`).
- `ILogParser.TryParse(string, out IRegistoLog?, out string)`; `NginxAccessLogParser` e `AuthLogParser` implementam-na.
- `AuthLogParser`: `Split(' ', StringSplitOptions.RemoveEmptyEntries)` — o `auth.log` usa dois espaços antes de dias de um dígito (`Oct  5`), o `Split` simples criava um elemento vazio e desalinhava os índices. Ano assumido como o atual (`DateTime.Now.Year`) — o `auth.log` não tem ano; falha em logs de anos anteriores ou na viragem de ano (limitação registada, como o fuso horário).
- 4 testes novos no `AuthLogParser` (13/13 no total).
- **Por decisão:** o `AuthLogParser` não está ligado ao `Program.cs`. `LogFilter`/`LogCounter` só sabem lidar com `LogEntry` (conceitos HTTP: código, endpoint); uma `EntradaAuth` passaria pelo `else if (entrada is LogEntry ...)` sem entrar em lado nenhum — nem contada, nem como inválida. Essa ligação fica para a v1.0, quando o detetor de força bruta consumir `EntradaAuth` diretamente (sem passar por `LogFilter`/`LogCounter`).

**v1.0:** ✅ concluído (01/01/2027) — LogLens completo, segundo o plano de evolução.

- `DetetorForcaBruta.Detetar(IEnumerable<EntradaAuth>, int numFalhas, int janelaMinutos)`: agrupa falhas por IP, ordena por data, janela deslizante (ponteiro `esquerda` só avança quando a diferença excede a janela) — devolve a lista de IPs alertados.
- Flags novas: `--formato auth` (liga o `AuthLogParser` + `DetetorForcaBruta`; default é `nginx`), `--falhas` (default 4), `--janela` (default 5, minutos).
- `--json`: saída em JSON (objetos anónimos com `System.Text.Json`, sem classes novas) em vez de texto, mesmos dados nos dois formatos.
- 3 testes novos no `DetetorForcaBruta` (caso calculado à mão de 4 falhas em 5 min, falhas fora da janela, sucesso não conta). 16/16 testes no total.
- Ficheiro de teste novo: `auth.log` (7 linhas: 5 falhas seguidas do mesmo IP que disparam o alerta, 1 sucesso, 1 falha isolada de outro IP). `.gitignore` teve de ganhar exceções (`!LogsLens/access.log` etc.) porque a regra geral `*.log` apanhava também os ficheiros de teste, não só logs de build.
- Testado manualmente: nginx texto/JSON e auth texto/JSON, todos com os números esperados; `--falhas 2 --janela 1` também confirmado à mão.

## Lições já aprendidas (para eu não repetir)

- Resolver à mão primeiro: os passos que faço são o algoritmo.
- Um exemplo concreto à mão apanha bugs antes do código (o filtro por data teve dois: meia-noite e fronteira).
- Uma vez vs. por cada elemento: o que acontece uma vez fica fora do ciclo.
- Âmbito das variáveis: só existem dentro das chavetas onde são declaradas.
- O tipo que um método devolve faz parte do contrato com quem o usa.
- `string` e `DateTime` são imutáveis: `ToLower()`, `AddDays()` devolvem um valor novo; é preciso guardar o resultado.
- `null` quer dizer "não tem valor"; `0` é um valor a sério (com `0`, o filtro filtrava pelo código 0).
- O contrário de `<` é `>=`, não `>` nem `<=`.
- Um refactor não muda o comportamento: comparar o output antes e depois.
- Cada variável deve ter um só significado.
- Quando um teste passa, confirmar porque passou.
- Ler os erros de cima para baixo: o primeiro costuma ser a causa.
- Ler o prompt do terminal antes de escrever comandos.
- Um comentário explica o porquê, não o quê.
- Recusar input inválido à entrada, em vez de devolver um resultado enganador.
- Commit em cada passo que funciona; `git restore` volta ao último ponto estável.

## Convenções

- Variáveis locais em camelCase; constantes e tipos em PascalCase.
- Português nas mensagens, variáveis e comentários.
- Classes com nomes técnicos em inglês (parser, log…), consistentes com o .NET (ex.: `NginxAccessLogParser`, `TryParse`).
- Formato de data para o utilizador escrito como `AAAA-MM-DD` (o `yyyy-MM-dd` é sintaxe do .NET).
- `Ctrl+K, Ctrl+D` no Visual Studio antes de cada commit.
- Mensagens de commit: `vX.Y: descrição`, `Passo N: descrição` ou `Refatorar: descrição`.
