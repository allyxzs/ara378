' Program.vb — CLI, demo e API JSON do ARA 378.
' Transporte ótimo em Visual Basic (.NET 8, zero NuGet).
Option Strict On
Imports System
Imports System.Globalization
Imports System.Text

Namespace Ara378

    ''' <summary>Os exemplos fixos da demo (âncoras conferidas em Python).</summary>
    Public Module Dados
        Public ReadOnly Origens As String() = {"Pátio Norte", "Pátio Leste", "Pátio Sul"}
        Public ReadOnly Destinos As String() = {"Mercado", "Universidade", "Hospital", "Parque"}
        Public ReadOnly Oferta As Double() = {20, 30, 25}
        Public ReadOnly Demanda As Double() = {15, 25, 20, 15}
        Public ReadOnly Custos As Double(,) = {
            {8, 6, 10, 9},
            {9, 12, 13, 7},
            {14, 9, 16, 5}}

        ' medidas 1D do exemplo de Wasserstein
        Public ReadOnly Mu As New Medida({0.0, 2.0, 5.0}, {0.5, 0.3, 0.2})
        Public ReadOnly Nu As New Medida({1.0, 4.0}, {0.6, 0.4})

        ' Sinkhorn 3x3 (posições 0, 2, 5; custo = distância)
        Public ReadOnly SinkA As Double() = {0.5, 0.3, 0.2}
        Public ReadOnly SinkB As Double() = {0.4, 0.4, 0.2}
        Public ReadOnly SinkC As Double(,) = {
            {0, 2, 5},
            {2, 0, 3},
            {5, 3, 0}}

        ' atribuição: 4 equipes, 4 estações, custo em minutos
        Public ReadOnly Equipes As String() = {"Equipe A", "Equipe B", "Equipe C", "Equipe D"}
        Public ReadOnly Estacoes As String() = {"Mercado", "Universidade", "Hospital", "Parque"}
        Public ReadOnly CustoEquipes As Double(,) = {
            {9, 2, 7, 8},
            {6, 4, 3, 7},
            {5, 8, 1, 8},
            {7, 6, 9, 4}}
    End Module

    Public Module Formato
        ''' <summary>Número pt-BR com casas fixas (vírgula decimal).</summary>
        Public Function F(x As Double, casas As Integer) As String
            Return x.ToString("F" & casas, CultureInfo.InvariantCulture).Replace(".", ",")
        End Function

        ''' <summary>Inteiro se for inteiro; senão 2 casas pt-BR.</summary>
        Public Function N(x As Double) As String
            If Math.Abs(x - Math.Round(x)) < 0.000000001 Then
                Return CInt(Math.Round(x)).ToString(CultureInfo.InvariantCulture)
            End If
            Return F(x, 2)
        End Function

        ''' <summary>Número para JSON (ponto decimal, sem zeros à toa).</summary>
        Public Function JsonNum(x As Double) As String
            If Math.Abs(x - Math.Round(x)) < 0.0000000001 Then
                Return CInt(Math.Round(x)).ToString(CultureInfo.InvariantCulture)
            End If
            Return x.ToString("0.######", CultureInfo.InvariantCulture)
        End Function

        Public Function VetorJson(v As Double()) As String
            Dim sb As New StringBuilder("[")
            For i = 0 To v.Length - 1
                If i > 0 Then sb.Append(",")
                sb.Append(JsonNum(v(i)))
            Next
            sb.Append("]")
            Return sb.ToString()
        End Function

        Public Function MatrizJson(m As Double(,)) As String
            Dim sb As New StringBuilder("[")
            For i = 0 To m.GetLength(0) - 1
                If i > 0 Then sb.Append(",")
                sb.Append("[")
                For j = 0 To m.GetLength(1) - 1
                    If j > 0 Then sb.Append(",")
                    sb.Append(JsonNum(m(i, j)))
                Next
                sb.Append("]")
            Next
            sb.Append("]")
            Return sb.ToString()
        End Function
    End Module

    Public Module Program

        Public Const Slogan As String = "A terra se move pelo menor custo"

        Public Sub Main(args As String())
            Environment.ExitCode = Executar(args)
        End Sub

        Private Function Executar(args As String()) As Integer
            Console.OutputEncoding = New UTF8Encoding(False)
            Dim cmd As String = If(args.Length > 0, args(0).ToLowerInvariant(), "ajuda")
            Select Case cmd
                Case "--version", "-v", "versao", "versão"
                    Console.WriteLine("ARA 378 1.0.0")
                    Return 0
                Case "demo"
                    Console.Write(Demo())
                    Return 0
                Case "transporte"
                    Console.Write(TextoTransporte())
                    Return 0
                Case "dualidade"
                    Console.Write(TextoDualidade())
                    Return 0
                Case "wasserstein"
                    Console.Write(TextoWasserstein())
                    Return 0
                Case "sinkhorn"
                    Console.Write(TextoSinkhorn())
                    Return 0
                Case "hungara", "húngara", "atribuicao", "atribuição"
                    Console.Write(TextoHungara())
                    Return 0
                Case "baricentro"
                    Console.Write(TextoBaricentro())
                    Return 0
                Case "grafico", "gráfico"
                    Console.Write(Svg.Grafico())
                    Return 0
                Case "logo"
                    Console.Write(Svg.Logo())
                    Return 0
                Case "pagina", "página"
                    Console.Write(Svg.Pagina())
                    Return 0
                Case "api"
                    Return Api(args)
                Case "serve", "servir"
                    Dim porta As Integer = 3780
                    If args.Length > 1 Then Integer.TryParse(args(1), porta)
                    Return Servidor.Servir(porta)
                Case "ajuda", "--help", "-h", "help"
                    Console.Write(Ajuda())
                    Return 0
                Case Else
                    Console.Error.WriteLine("Comando desconhecido: " & cmd)
                    Console.Error.Write(Ajuda())
                    Return 2
            End Select
        End Function

        Private Function Ajuda() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("ARA 378 — Transporte ótimo em Visual Basic")
            sb.AppendLine(Slogan)
            sb.AppendLine()
            sb.AppendLine("Uso: ./bin/ara378 <comando>")
            sb.AppendLine("  --version     versão")
            sb.AppendLine("  demo          passeio determinístico pelo tema")
            sb.AppendLine("  transporte    canto noroeste + MODI (plano ótimo)")
            sb.AppendLine("  dualidade     preços-sombra u, v e folga complementar")
            sb.AppendLine("  wasserstein   W1 (CDF), W2 (quantis), geodésica, EMD")
            sb.AppendLine("  sinkhorn      regularização entrópica e o limite eps->0")
            sb.AppendLine("  hungara       atribuição ótima de equipes às estações")
            sb.AppendLine("  baricentro    baricentro de Wasserstein (média de medidas)")
            sb.AppendLine("  grafico       SVG do mapa de fluxos (stdout)")
            sb.AppendLine("  logo          SVG do logo (stdout)")
            sb.AppendLine("  pagina        HTML do mapa de metrô (stdout)")
            sb.AppendLine("  api <nome> [parâmetro]   JSON: resumo, transporte,")
            sb.AppendLine("                wasserstein, sinkhorn, hungara, baricentro")
            sb.AppendLine("  serve [porta] servidor web só em 127.0.0.1 (padrão 3780)")
            sb.AppendLine("  ajuda         esta ajuda")
            Return sb.ToString()
        End Function

        ' ----------------------------------------------------------
        Private Function Demo() As String
            Dim r = Transporte.ResolverTransporte(Dados.Oferta, Dados.Demanda, Dados.Custos)
            Dim w1 = Transporte.Wasserstein1(Dados.Mu, Dados.Nu)
            Dim w2 = Transporte.WassersteinP(Dados.Mu, Dados.Nu, 2)
            Dim meio = Transporte.Interpolacao(Dados.Mu, Dados.Nu, 0.5)
            Dim erro As Double
            Dim pSink = Transporte.Sinkhorn({0.5, 0.5}, {0.5, 0.5},
                                            {{0.0, 1.0}, {1.0, 0.0}}, 0.5, 2000, erro)
            Dim custoSink = Transporte.CustoTotal(pSink, {{0.0, 1.0}, {1.0, 0.0}})
            Dim atr = Transporte.Hungara(Dados.CustoEquipes)
            Dim custoAtr As Double = 0
            For i = 0 To 3 : custoAtr += Dados.CustoEquipes(i, atr(i)) : Next
            Dim bari = Transporte.Baricentro(
                {New Medida({0.0, 4.0}, {0.5, 0.5}), New Medida({2.0, 6.0}, {0.5, 0.5})},
                {0.5, 0.5})

            Dim sb As New StringBuilder()
            sb.AppendLine("ARA 378 — Transporte ótimo em Visual Basic")
            sb.AppendLine(Slogan)
            sb.AppendLine()
            sb.AppendLine("[1] Três pátios (20, 30, 25) abastecem quatro estações")
            sb.AppendLine("    (15, 25, 20, 15): o canto noroeste custa " & Formato.N(r.CustoInicial) & ",")
            sb.AppendLine("    mas o MODI acha o plano ótimo em " & r.Pivos & " pivôs: custo " & Formato.N(r.Custo) & ".")
            sb.AppendLine("    Pátio Norte -> Universidade 15, Hospital 5;")
            sb.AppendLine("    Pátio Leste -> Mercado 15, Hospital 15;")
            sb.AppendLine("    Pátio Sul -> Universidade 10, Parque 15.")
            sb.AppendLine()
            sb.AppendLine("[2] Dualidade: preços-sombra u = (0, 3, 3), v = (6, 6, 10, 2).")
            sb.AppendLine("    u_i + v_j <= c_ij sempre, com igualdade nas rotas usadas;")
            sb.AppendLine("    objetivo dual = 165 + 470 = 635 = custo primal. Ótimo provado.")
            sb.AppendLine()
            sb.AppendLine("[3] Wasserstein 1D: mu = 0,5@0 + 0,3@2 + 0,2@5,")
            sb.AppendLine("    nu = 0,6@1 + 0,4@4. W1 = " & Formato.F(w1, 1) & " (integral de |F-G|),")
            sb.AppendLine("    W2^2 = " & Formato.F(w2 * w2, 1) & ", W2 = " & Formato.F(w2, 6) & " (quantis).")
            sb.AppendLine("    O ponto médio da geodésica fica a W2 = " &
                          Formato.F(Transporte.WassersteinP(Dados.Mu, meio, 2), 6) & " de mu:")
            sb.AppendLine("    metade do caminho, nem um passo a mais.")
            sb.AppendLine()
            sb.AppendLine("[4] Sinkhorn (eps = 0,5): o plano borra um pouco —")
            sb.AppendLine("    diagonal " & Formato.F(pSink(0, 0), 6) & ", fora dela " &
                          Formato.F(pSink(0, 1), 6) & ", custo " & Formato.F(custoSink, 6) & ".")
            sb.AppendLine("    Com eps -> 0 o borrão some e volta o plano exato.")
            sb.AppendLine()
            sb.AppendLine("[5] Atribuição húngara: 4 equipes, 4 estações,")
            sb.AppendLine("    custo mínimo " & Formato.N(custoAtr) & " minutos (A->Universidade 2,")
            sb.AppendLine("    B->Mercado 6, C->Hospital 1, D->Parque 4).")
            sb.AppendLine()
            sb.AppendLine("[6] Baricentro: a média de 0,5@0+0,5@4 com 0,5@2+0,5@6")
            sb.AppendLine("    é 0,5@" & Formato.N(bari.Posicoes(0)) & " + 0,5@" & Formato.N(bari.Posicoes(1)) &
                          ", a W2 = 1 de cada uma.")
            sb.AppendLine("    Média de medidas não é média de histogramas:")
            sb.AppendLine("    é a massa andando até o meio do caminho.")
            sb.AppendLine()
            sb.AppendLine("Tudo isso é calculado em Visual Basic, sem NuGet.")
            Return sb.ToString()
        End Function

        ' ----------------------------------------------------------
        Private Function TextoTransporte() As String
            Dim r = Transporte.ResolverTransporte(Dados.Oferta, Dados.Demanda, Dados.Custos)
            Dim sb As New StringBuilder()
            sb.AppendLine("Problema de transporte: 3 pátios, 4 estações, 75 vagões")
            sb.AppendLine()
            sb.AppendLine("Custos por vagão (linhas = pátios, colunas = estações):")
            sb.Append("               ")
            For j = 0 To 3 : sb.Append(Dados.Destinos(j).PadLeft(13)) : Next
            sb.AppendLine("   oferta")
            For i = 0 To 2
                sb.Append(Dados.Origens(i).PadRight(15))
                For j = 0 To 3 : sb.Append(Formato.N(Dados.Custos(i, j)).PadLeft(13)) : Next
                sb.AppendLine(Formato.N(Dados.Oferta(i)).PadLeft(9))
            Next
            sb.Append("demanda        ")
            For j = 0 To 3 : sb.Append(Formato.N(Dados.Demanda(j)).PadLeft(13)) : Next
            sb.AppendLine()
            sb.AppendLine()
            sb.AppendLine("Canto noroeste (northwest corner): custo " & Formato.N(r.CustoInicial))
            sb.Append(PlanoTexto(r.PlanoInicial))
            sb.AppendLine()
            sb.AppendLine("MODI (potenciais + pivôs em ciclo): " & r.Pivos & " pivôs, custo ótimo " & Formato.N(r.Custo))
            sb.Append(PlanoTexto(r.Plano))
            sb.AppendLine()
            sb.AppendLine("Economia contra o canto noroeste: " &
                          Formato.N(r.CustoInicial - r.Custo) & " (" &
                          Formato.F(100 * (r.CustoInicial - r.Custo) / r.CustoInicial, 1) & "%).")
            sb.AppendLine()
            ' exemplo desequilibrado com destino fictício
            Dim rd = Transporte.ResolverTransporte({30.0, 20.0}, {15.0, 15.0, 10.0},
                                                   {{4.0, 8.0, 6.0}, {7.0, 3.0, 9.0}})
            sb.AppendLine("Oferta maior que a demanda (50 contra 40): entra um")
            sb.AppendLine("destino fictício de custo zero, que recebe " & Formato.N(rd.Ficticio) &
                          " vagões;")
            sb.AppendLine("o custo ótimo do resto é " & Formato.N(rd.Custo) & ".")
            Return sb.ToString()
        End Function

        Private Function PlanoTexto(plano As Double(,)) As String
            Dim sb As New StringBuilder()
            For i = 0 To 2
                sb.Append("  " & Dados.Origens(i).PadRight(13))
                For j = 0 To 3
                    sb.Append(Formato.N(plano(i, j)).PadLeft(13))
                Next
                sb.AppendLine()
            Next
            Return sb.ToString()
        End Function

        Private Function TextoDualidade() As String
            Dim r = Transporte.ResolverTransporte(Dados.Oferta, Dados.Demanda, Dados.Custos)
            Dim sb As New StringBuilder()
            sb.AppendLine("Dualidade: o certificado de otimalidade")
            sb.AppendLine()
            sb.AppendLine("Preços-sombra das origens  u = (0, 3, 3)")
            sb.AppendLine("Preços-sombra dos destinos v = (6, 6, 10, 2)")
            sb.AppendLine()
            sb.AppendLine("Custos reduzidos c_ij - u_i - v_j (>= 0 no ótimo):")
            For i = 0 To 2
                sb.Append("  " & Dados.Origens(i).PadRight(13))
                For j = 0 To 3
                    Dim red = Dados.Custos(i, j) - r.U(i) - r.V(j)
                    sb.Append(Formato.N(red).PadLeft(13))
                Next
                sb.AppendLine()
            Next
            sb.AppendLine()
            sb.AppendLine("Nas rotas usadas o custo reduzido é 0 (folga complementar):")
            sb.AppendLine("quem carrega vagão paga exatamente u_i + v_j.")
            Dim dualO As Double = 0, dualD As Double = 0
            For i = 0 To 2 : dualO += Dados.Oferta(i) * r.U(i) : Next
            For j = 0 To 3 : dualD += Dados.Demanda(j) * r.V(j) : Next
            sb.AppendLine("Objetivo dual: oferta·u + demanda·v = " & Formato.N(dualO) &
                          " + " & Formato.N(dualD) & " = " & Formato.N(dualO + dualD) &
                          " = custo primal " & Formato.N(r.Custo) & ".")
            sb.AppendLine("Nenhum plano pode custar menos: o dual é o recibo.")
            Return sb.ToString()
        End Function

        Private Function TextoWasserstein() As String
            Dim w1 = Transporte.Wasserstein1(Dados.Mu, Dados.Nu)
            Dim w2 = Transporte.WassersteinP(Dados.Mu, Dados.Nu, 2)
            Dim meio = Transporte.Interpolacao(Dados.Mu, Dados.Nu, 0.5)
            Dim delta1 = Transporte.Wasserstein1(New Medida({0.0}, {1.0}),
                                                 New Medida({3.0}, {1.0}))
            Dim divisao = Transporte.Wasserstein1(New Medida({0.0}, {1.0}),
                                                  New Medida({-1.0, 1.0}, {0.5, 0.5}))
            Dim sb As New StringBuilder()
            sb.AppendLine("Distância de Wasserstein discreta em 1D")
            sb.AppendLine()
            sb.AppendLine("mu = 0,5@0 + 0,3@2 + 0,2@5")
            sb.AppendLine("nu = 0,6@1 + 0,4@4")
            sb.AppendLine()
            sb.AppendLine("W1(mu, nu)  = " & Formato.F(w1, 6) & "   (integral de |F - G| dx)")
            sb.AppendLine("W2(mu, nu)  = " & Formato.F(w2, 6) & "   (quantis; W2^2 = " & Formato.F(w2 * w2, 6) & ")")
            sb.AppendLine("W1 pela fórmula dos quantis confere: " &
                          Formato.F(Transporte.WassersteinP(Dados.Mu, Dados.Nu, 1), 6))
            sb.AppendLine()
            sb.AppendLine("Casos de bolso:")
            sb.AppendLine("  delta_0 contra delta_3: W1 = W2 = " & Formato.N(delta1) &
                          " (a massa anda 3).")
            sb.AppendLine("  delta_0 contra 0,5@-1 + 0,5@1: W1 = " & Formato.N(divisao) &
                          " — aqui a massa")
            sb.AppendLine("  precisa se dividir: é Kantorovich, não Monge (um mapa")
            sb.AppendLine("  T com T#mu = nu não existe, um plano existe).")
            sb.AppendLine()
            sb.AppendLine("Geodésica (interpolação de deslocamento), t = 0,5:")
            sb.Append("  mu_0,5 =")
            For i = 0 To meio.Posicoes.Length - 1
                sb.Append(" " & Formato.F(meio.Pesos(i), 1) & "@" & Formato.F(meio.Posicoes(i), 1))
                If i < meio.Posicoes.Length - 1 Then sb.Append(" +")
            Next
            sb.AppendLine()
            sb.AppendLine("  W2(mu, mu_0,5) = " & Formato.F(Transporte.WassersteinP(Dados.Mu, meio, 2), 6) &
                          " = W2(mu, nu)/2, como manda a geodésica.")
            sb.AppendLine()
            sb.AppendLine("Earth mover's distance é o mesmo transporte com os")
            sb.AppendLine("histogramas normalizados e custo = distância no chão:")
            Dim emd = Transporte.EarthMover({5.0, 3.0, 2.0}, {4.0, 4.0, 2.0}, Dados.SinkC)
            sb.AppendLine("  pilhas (5,3,2) -> (4,4,2) em 0, 2, 5: EMD = " & Formato.F(emd, 6) &
                          " por unidade de massa.")
            Return sb.ToString()
        End Function

        Private Function TextoSinkhorn() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("Sinkhorn: transporte com regularização entrópica")
            sb.AppendLine()
            sb.AppendLine("min soma P_ij C_ij + eps * KL(P | a b^T), resolvido por")
            sb.AppendLine("escalonamento alternado de K_ij = exp(-C_ij/eps).")
            sb.AppendLine()
            sb.AppendLine("Caso simétrico a = b = (0,5; 0,5), C = [[0,1],[1,0]]")
            sb.AppendLine("(o plano exato é a diagonal, custo 0):")
            For Each eps In {1.0, 0.5, 0.1}
                Dim erro As Double
                Dim p = Transporte.Sinkhorn({0.5, 0.5}, {0.5, 0.5},
                                            {{0.0, 1.0}, {1.0, 0.0}}, eps, 5000, erro)
                Dim custo = Transporte.CustoTotal(p, {{0.0, 1.0}, {1.0, 0.0}})
                sb.AppendLine("  eps = " & Formato.F(eps, 1) & ": diagonal " & Formato.F(p(0, 0), 6) &
                              ", fora " & Formato.F(p(0, 1), 6) &
                              ", custo " & Formato.F(custo, 6))
            Next
            sb.AppendLine()
            sb.AppendLine("Caso 3x3 das pilhas em 0, 2, 5 (exato: custo 0,2):")
            For Each eps In {0.5, 0.1}
                Dim erro As Double
                Dim p = Transporte.Sinkhorn(Dados.SinkA, Dados.SinkB, Dados.SinkC, eps, 5000, erro)
                Dim custo = Transporte.CustoTotal(p, Dados.SinkC)
                sb.AppendLine("  eps = " & Formato.F(eps, 1) & ": custo " & Formato.F(custo, 6) &
                              ", erro de marginal < " & Formato.F(Math.Max(erro, 0.000000000001), 12))
            Next
            sb.AppendLine()
            sb.AppendLine("eps pequeno aproxima o plano exato; eps grande borra")
            sb.AppendLine("o plano, mas cada iteração é só multiplicar matrizes —")
            sb.AppendLine("é por isso que o Sinkhorn roda em GPU e o MODI, não.")
            Return sb.ToString()
        End Function

        Private Function TextoHungara() As String
            Dim atr = Transporte.Hungara(Dados.CustoEquipes)
            Dim sb As New StringBuilder()
            sb.AppendLine("Atribuição húngara: 4 equipes, 4 estações (minutos)")
            sb.AppendLine()
            sb.Append("             ")
            For j = 0 To 3 : sb.Append(Dados.Estacoes(j).PadLeft(13)) : Next
            sb.AppendLine()
            For i = 0 To 3
                sb.Append(Dados.Equipes(i).PadRight(13))
                For j = 0 To 3
                    Dim celula = Formato.N(Dados.CustoEquipes(i, j))
                    If atr(i) = j Then celula = "[" & celula & "]"
                    sb.Append(celula.PadLeft(13))
                Next
                sb.AppendLine()
            Next
            sb.AppendLine()
            Dim total As Double = 0
            For i = 0 To 3
                total += Dados.CustoEquipes(i, atr(i))
                sb.AppendLine("  " & Dados.Equipes(i) & " -> " & Dados.Estacoes(atr(i)) &
                              " (" & Formato.N(Dados.CustoEquipes(i, atr(i))) & " min)")
            Next
            sb.AppendLine("Custo mínimo total: " & Formato.N(total) & " minutos.")
            sb.AppendLine("É o transporte com oferta = demanda = 1: o plano vira")
            sb.AppendLine("permutação (teorema de Birkhoff–von Neumann).")
            Return sb.ToString()
        End Function

        Private Function TextoBaricentro() As String
            Dim m1 = New Medida({0.0, 4.0}, {0.5, 0.5})
            Dim m2 = New Medida({2.0, 6.0}, {0.5, 0.5})
            Dim bari = Transporte.Baricentro({m1, m2}, {0.5, 0.5})
            Dim deltas = Transporte.Baricentro(
                {New Medida({0.0}, {1.0}), New Medida({3.0}, {1.0}), New Medida({9.0}, {1.0})},
                {0.5, 0.25, 0.25})
            Dim sb As New StringBuilder()
            sb.AppendLine("Baricentro de Wasserstein: a média que anda")
            sb.AppendLine()
            sb.AppendLine("mu1 = 0,5@0 + 0,5@4")
            sb.AppendLine("mu2 = 0,5@2 + 0,5@6")
            sb.AppendLine("baricentro (pesos 0,5 e 0,5) = 0,5@" & Formato.N(bari.Posicoes(0)) &
                          " + 0,5@" & Formato.N(bari.Posicoes(1)))
            sb.AppendLine("  W2(mu1, baricentro) = " & Formato.F(Transporte.WassersteinP(m1, bari, 2), 6))
            sb.AppendLine("  W2(mu2, baricentro) = " & Formato.F(Transporte.WassersteinP(m2, bari, 2), 6))
            sb.AppendLine("  (o quantil do baricentro é a média dos quantis)")
            sb.AppendLine()
            sb.AppendLine("Três deltas em 0, 3 e 9 com pesos 0,5 / 0,25 / 0,25:")
            sb.AppendLine("  baricentro = delta_" & Formato.N(deltas.Posicoes(0)) &
                          " (0,5*0 + 0,25*3 + 0,25*9 = 3).")
            sb.AppendLine()
            sb.AppendLine("A média ponto a ponto dos histogramas espalharia a")
            sb.AppendLine("massa; o baricentro desloca a massa até o meio.")
            Return sb.ToString()
        End Function

        ' ----------------------------------------------------------
        ' API JSON. Código de saída: 0 ok, 2 parâmetro inválido,
        ' 3 rota desconhecida (o servidor traduz para 400/404).
        ' ----------------------------------------------------------
        Public Function Api(args As String()) As Integer
            Dim nome As String = If(args.Length > 1, args(1).ToLowerInvariant(), "")
            Dim param As String = If(args.Length > 2, args(2).ToLowerInvariant(), "")
            Dim corpo As String = Nothing
            Dim codigo As Integer = ApiJson(nome, param, corpo)
            Console.WriteLine(corpo)
            Return codigo
        End Function

        Public Function ApiJson(nome As String, param As String,
                                ByRef corpo As String) As Integer
            Select Case nome
                Case "resumo"
                    corpo = "{""projeto"":""ARA 378"",""tema"":""transporte ótimo""," &
                            """linguagem"":""Visual Basic"",""slogan"":""" & Slogan & """," &
                            """porta"":3780,""versao"":""1.0.0""}"
                    Return 0
                Case "transporte"
                    Dim r = Transporte.ResolverTransporte(Dados.Oferta, Dados.Demanda, Dados.Custos)
                    corpo = "{""oferta"":" & Formato.VetorJson(Dados.Oferta) &
                            ",""demanda"":" & Formato.VetorJson(Dados.Demanda) &
                            ",""custo_canto_noroeste"":" & Formato.JsonNum(r.CustoInicial) &
                            ",""custo_otimo"":" & Formato.JsonNum(r.Custo) &
                            ",""pivos_modi"":" & r.Pivos &
                            ",""plano"":" & Formato.MatrizJson(r.Plano) &
                            ",""u"":" & Formato.VetorJson(r.U) &
                            ",""v"":" & Formato.VetorJson(r.V) & "}"
                    Return 0
                Case "wasserstein"
                    Dim caso As String = If(param = "", "classico", param)
                    Select Case caso
                        Case "classico", "clássico"
                            Dim w1 = Transporte.Wasserstein1(Dados.Mu, Dados.Nu)
                            Dim w2 = Transporte.WassersteinP(Dados.Mu, Dados.Nu, 2)
                            corpo = "{""caso"":""classico"",""w1"":" & Formato.JsonNum(w1) &
                                    ",""w2"":" & Formato.JsonNum(w2) &
                                    ",""w2_quadrado"":" & Formato.JsonNum(w2 * w2) & "}"
                            Return 0
                        Case "delta"
                            corpo = "{""caso"":""delta"",""w1"":3,""w2"":3}"
                            Return 0
                        Case "divisao", "divisão"
                            corpo = "{""caso"":""divisao"",""w1"":1,""monge"":false}"
                            Return 0
                        Case Else
                            corpo = "{""erro"":""caso inválido; use classico, delta ou divisao""}"
                            Return 2
                    End Select
                Case "sinkhorn"
                    Dim epsTexto As String = If(param = "", "0.5", param.Replace(",", "."))
                    Dim eps As Double
                    If Not Double.TryParse(epsTexto, NumberStyles.Float,
                                           CultureInfo.InvariantCulture, eps) OrElse
                       eps <= 0 OrElse eps > 10 Then
                        corpo = "{""erro"":""eps inválido; use um número em (0, 10]""}"
                        Return 2
                    End If
                    Dim erro As Double
                    Dim p = Transporte.Sinkhorn({0.5, 0.5}, {0.5, 0.5},
                                                {{0.0, 1.0}, {1.0, 0.0}}, eps, 5000, erro)
                    Dim custo = Transporte.CustoTotal(p, {{0.0, 1.0}, {1.0, 0.0}})
                    corpo = "{""eps"":" & Formato.JsonNum(eps) &
                            ",""plano"":" & Formato.MatrizJson(p) &
                            ",""custo"":" & Formato.JsonNum(custo) & "}"
                    Return 0
                Case "hungara", "húngara"
                    Dim atr = Transporte.Hungara(Dados.CustoEquipes)
                    Dim total As Double = 0
                    Dim partes As New StringBuilder("[")
                    For i = 0 To 3
                        total += Dados.CustoEquipes(i, atr(i))
                        If i > 0 Then partes.Append(",")
                        partes.Append(atr(i) + 1)
                    Next
                    partes.Append("]")
                    corpo = "{""atribuicao"":" & partes.ToString() &
                            ",""custo_minimo"":" & Formato.JsonNum(total) & "}"
                    Return 0
                Case "baricentro"
                    Dim bari = Transporte.Baricentro(
                        {New Medida({0.0, 4.0}, {0.5, 0.5}),
                         New Medida({2.0, 6.0}, {0.5, 0.5})}, {0.5, 0.5})
                    corpo = "{""posicoes"":" & Formato.VetorJson(bari.Posicoes) &
                            ",""pesos"":" & Formato.VetorJson(bari.Pesos) &
                            ",""w2_para_cada"":1}"
                    Return 0
                Case Else
                    corpo = "{""erro"":""rota desconhecida""}"
                    Return 3
            End Select
        End Function

    End Module
End Namespace
