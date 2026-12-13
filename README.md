# ARA 378 — Transporte ótimo em Visual Basic

![logo](assets/logo.svg)

**A terra se move pelo menor custo**

![demo](assets/demo.gif)

Um agente de **transporte ótimo** escrito em **Visual Basic**
(.NET 8, zero pacotes NuGet). Ele resolve o problema clássico de
transporte pelo canto noroeste e pelo método MODI, exibe o
certificado dual de otimalidade, calcula distâncias de
Wasserstein discretas em 1D, roda o algoritmo de Sinkhorn, resolve
atribuições pelo algoritmo húngaro e encontra baricentros de
Wasserstein — a "média" de medidas de probabilidade que desloca a
massa em vez de espalhá-la.

A identidade visual é o **mapa de metrô da Vila do Transporte**,
cidade fictícia de quatro linhas — L1 Azul, L2 Vermelha, L3 Verde e
L4 Amarela — com estações como círculos brancos de borda grossa,
linhas em ângulos de 45 graus e placas de estação. Os pátios
abastecem as estações; os fluxos do plano ótimo são as linhas do
mapa.

![print](assets/print.png)

Linguagem principal: Visual Basic.

## O que ele calcula

| Pergunta | Resposta do ARA 378 |
|---|---|
| Qual o plano mais barato para abastecer 4 estações a partir de 3 pátios (75 vagões)? | Custo **635**, achado pelo MODI em 3 pivôs a partir do canto noroeste (que custa 755 — economia de 120, ou 15,9%). Norte → Universidade 15, Hospital 5; Leste → Mercado 15, Hospital 15; Sul → Universidade 10, Parque 15. |
| Como saber que 635 é mesmo o mínimo? | Pelo dual: preços-sombra u = (0, 3, 3) e v = (6, 6, 10, 2) satisfazem u_i + v_j ≤ c_ij, com igualdade nas rotas usadas (folga complementar), e o objetivo dual 165 + 470 = 635 iguala o custo primal. |
| E se a oferta supera a demanda? | Entra um destino fictício de custo zero. No exemplo 50 contra 40, ele recebe 10 vagões e o custo ótimo do resto é 165. |
| Qual a distância de Wasserstein entre μ = 0,5@0 + 0,3@2 + 0,2@5 e ν = 0,6@1 + 0,4@4? | W₁ = **1,2** (integral de \|F − G\|) e W₂² = **1,6**, W₂ ≈ 1,264911 (pelos quantis). O ponto médio da geodésica fica a W₂ ≈ 0,632456 de μ — exatamente metade. |
| Monge ou Kantorovich? | δ₀ contra 0,5@−1 + 0,5@1 tem W₁ = 1, mas nenhum mapa T empurra δ₀ para os dois lados: a massa precisa se dividir. É Kantorovich, não Monge. |
| O que o Sinkhorn faz com o plano? | Com regularização entrópica ε = 0,5, o plano simétrico borra: diagonal 0,440399, fora dela 0,059601, custo 0,119203 (o exato é 0). Com ε = 0,1 o custo cai para 0,000045; no limite ε → 0 volta o plano exato. |
| Qual a atribuição ótima de 4 equipes às 4 estações? | **13 minutos** pelo algoritmo húngaro: A → Universidade (2), B → Mercado (6), C → Hospital (1), D → Parque (4). |
| Qual a média de duas medidas? | O baricentro de Wasserstein de 0,5@0 + 0,5@4 com 0,5@2 + 0,5@6 é 0,5@1 + 0,5@5, a W₂ = 1 de cada uma: a massa anda até o meio do caminho. |

![gráfico](assets/grafico.svg)

## Como rodar

Pré-requisito: .NET SDK 8 (https://dotnet.microsoft.com). O
lançador procura `dotnet` no PATH ou em `~/dotnet/dotnet` (ou no
caminho em `$DOTNET`) e compila na primeira execução. Nenhum pacote
NuGet é baixado: o projeto usa só a biblioteca padrão do .NET.

```sh
chmod +x bin/ara378
./bin/ara378 demo        # compila na primeira execução
make test                # 80 verificações
make serve               # mapa em http://127.0.0.1:3780/
```

## Comandos

```text
$ ./bin/ara378 --version
ARA 378 1.0.0
```

```text
$ ./bin/ara378 demo
ARA 378 — Transporte ótimo em Visual Basic
A terra se move pelo menor custo

[1] Três pátios (20, 30, 25) abastecem quatro estações
    (15, 25, 20, 15): o canto noroeste custa 755,
    mas o MODI acha o plano ótimo em 3 pivôs: custo 635.
    Pátio Norte -> Universidade 15, Hospital 5;
    Pátio Leste -> Mercado 15, Hospital 15;
    Pátio Sul -> Universidade 10, Parque 15.

[2] Dualidade: preços-sombra u = (0, 3, 3), v = (6, 6, 10, 2).
    u_i + v_j <= c_ij sempre, com igualdade nas rotas usadas;
    objetivo dual = 165 + 470 = 635 = custo primal. Ótimo provado.

[3] Wasserstein 1D: mu = 0,5@0 + 0,3@2 + 0,2@5,
    nu = 0,6@1 + 0,4@4. W1 = 1,2 (integral de |F-G|),
    W2^2 = 1,6, W2 = 1,264911 (quantis).
    O ponto médio da geodésica fica a W2 = 0,632456 de mu:
    metade do caminho, nem um passo a mais.

[4] Sinkhorn (eps = 0,5): o plano borra um pouco —
    diagonal 0,440399, fora dela 0,059601, custo 0,119203.
    Com eps -> 0 o borrão some e volta o plano exato.

[5] Atribuição húngara: 4 equipes, 4 estações,
    custo mínimo 13 minutos (A->Universidade 2,
    B->Mercado 6, C->Hospital 1, D->Parque 4).

[6] Baricentro: a média de 0,5@0+0,5@4 com 0,5@2+0,5@6
    é 0,5@1 + 0,5@5, a W2 = 1 de cada uma.
    Média de medidas não é média de histogramas:
    é a massa andando até o meio do caminho.

Tudo isso é calculado em Visual Basic, sem NuGet.
```

Outros comandos: `transporte`, `dualidade`, `wasserstein`,
`sinkhorn`, `hungara`, `baricentro`, `grafico` (SVG no stdout),
`logo` (SVG no stdout), `pagina` (HTML no stdout),
`api <nome> [parâmetro]` (JSON), `serve [porta]` e `ajuda`.

```text
$ ./bin/ara378 sinkhorn
Sinkhorn: transporte com regularização entrópica

min soma P_ij C_ij + eps * KL(P | a b^T), resolvido por
escalonamento alternado de K_ij = exp(-C_ij/eps).

Caso simétrico a = b = (0,5; 0,5), C = [[0,1],[1,0]]
(o plano exato é a diagonal, custo 0):
  eps = 1,0: diagonal 0,365529, fora 0,134471, custo 0,268941
  eps = 0,5: diagonal 0,440399, fora 0,059601, custo 0,119203
  eps = 0,1: diagonal 0,499977, fora 0,000023, custo 0,000045

Caso 3x3 das pilhas em 0, 2, 5 (exato: custo 0,2):
  eps = 0,5: custo 0,205802, erro de marginal < 0,000000000001
  eps = 0,1: custo 0,200000, erro de marginal < 0,000000000627

eps pequeno aproxima o plano exato; eps grande borra
o plano, mas cada iteração é só multiplicar matrizes —
é por isso que o Sinkhorn roda em GPU e o MODI, não.
```

```text
$ ./bin/ara378 hungara
Atribuição húngara: 4 equipes, 4 estações (minutos)

                   Mercado Universidade     Hospital       Parque
Equipe A                 9          [2]            7            8
Equipe B               [6]            4            3            7
Equipe C                 5            8          [1]            8
Equipe D                 7            6            9          [4]

  Equipe A -> Universidade (2 min)
  Equipe B -> Mercado (6 min)
  Equipe C -> Hospital (1 min)
  Equipe D -> Parque (4 min)
Custo mínimo total: 13 minutos.
É o transporte com oferta = demanda = 1: o plano vira
permutação (teorema de Birkhoff–von Neumann).
```

## Web e API

`make serve` sobe o servidor **em Visual Basic**
(`System.Net.HttpListener`, `src/Servidor.vb`, sem NuGet) escutando
**só em 127.0.0.1:3780**. A página-mapa, o gráfico e o JSON são
gerados pelo núcleo.

| Rota | Resposta |
|---|---|
| `GET /` | página-mapa de metrô (HTML gerado pelo núcleo) |
| `GET /api/resumo` | projeto, tema, linguagem, slogan, porta |
| `GET /api/transporte` | oferta, demanda, custos 755/635, plano, u, v |
| `GET /api/wasserstein?caso=classico\|delta\|divisao` | W₁, W₂ e W₂² do caso |
| `GET /api/sinkhorn?eps=0.5` | plano regularizado e custo para o ε dado |
| `GET /api/hungara` | atribuição ótima e custo mínimo |
| `GET /api/baricentro` | posições e pesos do baricentro |

Parâmetro inválido → **400**; rota desconhecida → **404**; método
diferente de GET → **405**.

```text
$ curl -s 'http://127.0.0.1:3780/api/transporte'
{"oferta":[20,30,25],"demanda":[15,25,20,15],"custo_canto_noroeste":755,"custo_otimo":635,"pivos_modi":3,"plano":[[0,15,5,0],[15,0,15,0],[0,10,0,15]],"u":[0,3,3],"v":[6,6,10,2]}
```

## Testes

```sh
make test
# 80/80 testes passaram
```

São 80 verificações em `tests/testes.sh` sobre a saída real do
binário: âncoras numéricas de cada algoritmo, determinismo da demo,
`logo.svg` e `grafico.svg` byte a byte iguais aos gerados pelo
núcleo, JSON da API e códigos de saída de erro. As âncoras foram
conferidas em Python (inclusive contra `scipy.optimize.linprog`)
antes de serem fixadas nos testes.

## Estrutura

```text
ara378/
├── bin/ara378              lançador (acha o .NET e compila na 1ª vez)
├── src/
│   ├── Transporte.vb       núcleo: MODI, Wasserstein, Sinkhorn, húngara
│   ├── Program.vb          CLI, demo e API JSON
│   ├── Svg.vb              logo, gráfico e página-mapa de metrô
│   ├── Servidor.vb         HttpListener só em 127.0.0.1:3780
│   └── ara378.vbproj       projeto .NET 8, zero NuGet
├── tests/testes.sh         80 verificações
├── tools/make_gifs.py      demo.gif/print.png a partir da demo real
├── assets/                 logo.svg, grafico.svg, demo.gif, print.png
├── Makefile                build / test / demo / grafico / logo / serve / clean
└── .github/workflows/ci.yml
```

## Ressalvas honestas

- **Exemplos fixos**: a CLI trabalha sobre os exemplos da demo (os
  algoritmos do núcleo são gerais — transporte m×n com destino ou
  origem fictícios, Wasserstein/baricentro para medidas discretas
  1D quaisquer, Sinkhorn m×n, húngara n×n — mas não há leitura de
  instâncias externas).
- **Wasserstein só em 1D**: é onde CDF e quantis dão fórmulas
  fechadas. Em dimensão maior, o caminho aqui seria o plano de
  transporte discreto (que o MODI resolve) ou o Sinkhorn.
- **Sinkhorn em ponto flutuante**: o escalonamento é o clássico,
  sem estabilização logarítmica; para ε muito pequeno
  (≲ 0,01 nos exemplos) `exp(-C/ε)` underflowa e o plano degrada.
  A API aceita ε em (0, 10].
- **MODI com empates**: em caso de degenerescência, células básicas
  de fluxo zero completam a árvore; o plano ótimo pode não ser
  único e o desempate segue a ordem das células.
- **Preços-sombra** são definidos a menos de constante (somar t em
  u e subtrair t de v não muda nada); aqui u₁ = 0.
- O servidor é de demonstração para localhost, sem autenticação nem
  TLS — não exponha a porta. (Um POST sem `Content-Length` recebe
  411 do próprio `HttpListener` antes de chegar ao tratador; com
  corpo, métodos diferentes de GET recebem 405.)

## Licença

MIT. Projeto de [allyxzs](https://github.com/allyxzs), da família ARA
de agentes matemáticos.
