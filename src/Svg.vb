' Svg.vb — logo, gráfico e página do ARA 378.
' Identidade: mapa de metrô de uma cidade fictícia (Vila do
' Transporte) — linhas coloridas em ângulos de 45 graus, estações
' como círculos brancos de borda grossa, placas de estação.
' Tudo gerado pelo núcleo: `bin/ara378 logo|grafico|pagina`.
Option Strict On
Imports System
Imports System.Globalization
Imports System.Text

Namespace Ara378

    Public Module Svg

        Private Const Fundo As String = "#f4f1ea"
        Private Const Tinta As String = "#1c2733"
        Private Const Azul As String = "#1450a0"
        Private Const Vermelho As String = "#c0392b"
        Private Const Verde As String = "#1e8449"
        Private Const Amarelo As String = "#b8860b"
        Private Const Cinza As String = "#5d6d7e"

        Private Function Inteiro(x As Double) As String
            Return CInt(Math.Round(x)).ToString(CultureInfo.InvariantCulture)
        End Function

        Private Function D(x As Double) As String
            Return x.ToString("0.0", CultureInfo.InvariantCulture)
        End Function

        Private Sub Estacao(sb As StringBuilder, cx As Integer, cy As Integer,
                            cor As String, raio As Integer)
            sb.AppendLine("<circle cx=""" & cx & """ cy=""" & cy & """ r=""" & raio &
                          """ fill=""#ffffff"" stroke=""" & cor & """ stroke-width=""4""/>")
        End Sub

        Private Sub Texto(sb As StringBuilder, x As Integer, y As Integer,
                          tamanho As Integer, cor As String, conteudo As String,
                          Optional ancora As String = "start",
                          Optional peso As String = "normal")
            sb.AppendLine("<text x=""" & x & """ y=""" & y & """ font-family=""DejaVu Sans, sans-serif"" " &
                          "font-size=""" & tamanho & """ font-weight=""" & peso &
                          """ fill=""" & cor & """ text-anchor=""" & ancora & """>" &
                          conteudo & "</text>")
        End Sub

        ' ----------------------------------------------------------
        Public Function Logo() As String
            Dim sb As New StringBuilder()
            sb.AppendLine("<svg xmlns=""http://www.w3.org/2000/svg"" width=""820"" height=""300"" viewBox=""0 0 820 300"">")
            sb.AppendLine("<rect x=""0"" y=""0"" width=""820"" height=""300"" fill=""" & Fundo & """/>")
            ' grade discreta de mapa
            For gx = 0 To 820 Step 82
                sb.AppendLine("<line x1=""" & gx & """ y1=""0"" x2=""" & gx & """ y2=""300"" stroke=""#e3ddd0"" stroke-width=""1""/>")
            Next
            For gy = 0 To 300 Step 60
                sb.AppendLine("<line x1=""0"" y1=""" & gy & """ x2=""820"" y2=""" & gy & """ stroke=""#e3ddd0"" stroke-width=""1""/>")
            Next
            ' Linha 1 azul: horizontal com uma dobra de 45 graus
            sb.AppendLine("<polyline points=""40,238 300,238 380,158 780,158"" fill=""none"" stroke=""" & Azul & """ stroke-width=""9"" stroke-linejoin=""round""/>")
            ' Linha 2 vermelha: diagonal que cruza a azul
            sb.AppendLine("<polyline points=""120,282 420,60 560,60 780,60"" fill=""none"" stroke=""" & Vermelho & """ stroke-width=""9"" stroke-linejoin=""round""/>")
            ' Linha 3 verde: vertical curta à direita
            sb.AppendLine("<polyline points=""660,282 660,158"" fill=""none"" stroke=""" & Verde & """ stroke-width=""9"" stroke-linejoin=""round""/>")
            ' Linha 4 amarela: embaixo
            sb.AppendLine("<polyline points=""40,282 520,282 600,238 780,238"" fill=""none"" stroke=""" & Amarelo & """ stroke-width=""9"" stroke-linejoin=""round""/>")
            ' estações
            Estacao(sb, 40, 238, Azul, 10)
            Estacao(sb, 170, 238, Azul, 9)
            Estacao(sb, 380, 158, Azul, 11)   ' baldeação
            Estacao(sb, 520, 158, Azul, 9)
            Estacao(sb, 780, 158, Azul, 10)
            Estacao(sb, 270, 171, Vermelho, 9)
            Estacao(sb, 420, 60, Vermelho, 9)
            Estacao(sb, 660, 60, Vermelho, 9)
            Estacao(sb, 660, 158, Verde, 11)  ' baldeação
            Estacao(sb, 660, 282, Verde, 9)
            Estacao(sb, 300, 282, Amarelo, 9)
            ' placa de estação com o título
            sb.AppendLine("<rect x=""36"" y=""30"" width=""430"" height=""118"" rx=""8"" fill=""#ffffff"" stroke=""" & Tinta & """ stroke-width=""3""/>")
            sb.AppendLine("<rect x=""36"" y=""30"" width=""430"" height=""14"" fill=""" & Azul & """/>")
            Texto(sb, 58, 96, 46, Tinta, "ARA 378", peso:="bold")
            Texto(sb, 58, 126, 19, Cinza, "Transporte ótimo em Visual Basic")
            Texto(sb, 58, 196, 21, Tinta, Program.Slogan, peso:="bold")
            Texto(sb, 40, 28, 13, Cinza, "VILA DO TRANSPORTE · MAPA DA REDE")
            ' selos das linhas
            Dim cores = {Azul, Vermelho, Verde, Amarelo}
            For k = 0 To 3
                Dim x = 700 + k * 0
                sb.AppendLine("<rect x=""" & (36 + k * 44) & """ y=""258"" width=""36"" height=""24"" rx=""5"" fill=""" & cores(k) & """/>")
                Texto(sb, 54 + k * 44, 276, 15, "#ffffff", "L" & (k + 1), ancora:="middle", peso:="bold")
                Dim inutil = x
            Next
            sb.AppendLine("</svg>")
            Return sb.ToString()
        End Function

        ' ----------------------------------------------------------
        Public Function Grafico() As String
            Dim r = Transporte.ResolverTransporte(Dados.Oferta, Dados.Demanda, Dados.Custos)
            Dim coresOrigem = {Azul, Vermelho, Verde}
            Dim yOrigem = {130, 240, 350}
            Dim yDestino = {95, 185, 285, 380}
            Dim xOrigem As Integer = 190, xDestino As Integer = 600

            Dim sb As New StringBuilder()
            sb.AppendLine("<svg xmlns=""http://www.w3.org/2000/svg"" width=""820"" height=""460"" viewBox=""0 0 820 460"">")
            sb.AppendLine("<rect x=""0"" y=""0"" width=""820"" height=""460"" fill=""" & Fundo & """/>")
            For gx = 0 To 820 Step 82
                sb.AppendLine("<line x1=""" & gx & """ y1=""0"" x2=""" & gx & """ y2=""460"" stroke=""#e3ddd0"" stroke-width=""1""/>")
            Next
            Texto(sb, 36, 42, 24, Tinta, "Plano ótimo: 75 vagões, custo 635", peso:="bold")
            Texto(sb, 36, 68, 15, Cinza, "largura da linha = vagões na rota · canto noroeste custaria 755")
            ' fluxos (só rotas com fluxo > 0), dobra de 45 graus no meio
            For i = 0 To 2
                For j = 0 To 3
                    Dim fluxo = r.Plano(i, j)
                    If fluxo > 0 Then
                        Dim largura = 2 + fluxo * 0.45
                        Dim xMeio = (xOrigem + xDestino) \ 2
                        Dim dy = yDestino(j) - yOrigem(i)
                        Dim xDobra = xMeio - Math.Abs(dy) \ 2
                        Dim xDobra2 = xMeio + Math.Abs(dy) \ 2
                        sb.AppendLine("<polyline points=""" & xOrigem & "," & yOrigem(i) & " " &
                                      xDobra & "," & yOrigem(i) & " " &
                                      xDobra2 & "," & yDestino(j) & " " &
                                      xDestino & "," & yDestino(j) &
                                      """ fill=""none"" stroke=""" & coresOrigem(i) &
                                      """ stroke-width=""" & D(largura) &
                                      """ stroke-linejoin=""round"" opacity=""0.85""/>")
                        Texto(sb, xMeio, (yOrigem(i) + yDestino(j)) \ 2 - 8, 15, coresOrigem(i),
                              Formato.N(fluxo), ancora:="middle", peso:="bold")
                    End If
                Next
            Next
            ' nós e rótulos
            For i = 0 To 2
                Estacao(sb, xOrigem, yOrigem(i), coresOrigem(i), 12)
                Texto(sb, xOrigem - 22, yOrigem(i) - 2, 17, Tinta, Dados.Origens(i),
                      ancora:="end", peso:="bold")
                Texto(sb, xOrigem - 22, yOrigem(i) + 18, 13, Cinza,
                      "oferta " & Formato.N(Dados.Oferta(i)), ancora:="end")
            Next
            Dim coresDestino = {Amarelo, Azul, Vermelho, Verde}
            For j = 0 To 3
                Estacao(sb, xDestino, yDestino(j), coresDestino(j), 12)
                Texto(sb, xDestino + 22, yDestino(j) - 2, 17, Tinta, Dados.Destinos(j),
                      peso:="bold")
                Texto(sb, xDestino + 22, yDestino(j) + 18, 13, Cinza,
                      "demanda " & Formato.N(Dados.Demanda(j)))
            Next
            ' rodapé: Sinkhorn aproximando o exato
            Dim erro As Double
            Dim partes As New StringBuilder()
            For Each eps In {1.0, 0.5, 0.1}
                Dim p = Transporte.Sinkhorn({0.5, 0.5}, {0.5, 0.5},
                                            {{0.0, 1.0}, {1.0, 0.0}}, eps, 5000, erro)
                Dim custo = Transporte.CustoTotal(p, {{0.0, 1.0}, {1.0, 0.0}})
                If partes.Length > 0 Then partes.Append(" · ")
                partes.Append("eps " & Formato.F(eps, 1) & " -> custo " & Formato.F(custo, 6))
            Next
            sb.AppendLine("<rect x=""0"" y=""420"" width=""820"" height=""40"" fill=""" & Tinta & """/>")
            Texto(sb, 36, 446, 15, "#ffffff",
                  "Sinkhorn (plano exato = 0):  " & partes.ToString())
            sb.AppendLine("</svg>")
            Return sb.ToString()
        End Function

        ' ----------------------------------------------------------
        Public Function Pagina() As String
            Dim r = Transporte.ResolverTransporte(Dados.Oferta, Dados.Demanda, Dados.Custos)
            Dim w1 = Transporte.Wasserstein1(Dados.Mu, Dados.Nu)
            Dim w2 = Transporte.WassersteinP(Dados.Mu, Dados.Nu, 2)
            Dim atr = Transporte.Hungara(Dados.CustoEquipes)
            Dim sb As New StringBuilder()
            sb.AppendLine("<!DOCTYPE html>")
            sb.AppendLine("<html lang=""pt-BR"">")
            sb.AppendLine("<head><meta charset=""utf-8"">")
            sb.AppendLine("<meta name=""viewport"" content=""width=device-width, initial-scale=1"">")
            sb.AppendLine("<title>ARA 378 — Transporte ótimo em Visual Basic</title>")
            sb.AppendLine("<style>")
            sb.AppendLine("body{margin:0;font-family:DejaVu Sans,Arial,sans-serif;background:#f4f1ea;color:#1c2733}")
            sb.AppendLine("header{background:#1450a0;color:#fff;padding:22px 28px;border-bottom:8px solid #c0392b}")
            sb.AppendLine("header h1{margin:0;font-size:34px;letter-spacing:.5px}")
            sb.AppendLine("header p{margin:6px 0 0;font-size:17px}")
            sb.AppendLine(".linhas{display:flex;gap:8px;margin-top:14px}")
            sb.AppendLine(".selo{display:inline-block;padding:3px 12px;border-radius:5px;color:#fff;font-weight:bold;font-size:14px}")
            sb.AppendLine("main{max-width:880px;margin:0 auto;padding:24px 20px 40px}")
            sb.AppendLine(".cartao{background:#fff;border:2px solid #1c2733;border-radius:10px;padding:18px 22px;margin:18px 0}")
            sb.AppendLine(".cartao h2{margin:0 0 10px;font-size:21px}")
            sb.AppendLine("table{border-collapse:collapse;margin:10px 0}")
            sb.AppendLine("th,td{border:1px solid #b9c2cc;padding:6px 12px;text-align:right}")
            sb.AppendLine("th{background:#eef2f6;text-align:left}")
            sb.AppendLine(".estacao{display:inline-block;width:13px;height:13px;border-radius:50%;background:#fff;border:4px solid #1450a0;vertical-align:-3px;margin-right:8px}")
            sb.AppendLine("code{background:#eef2f6;padding:1px 6px;border-radius:4px}")
            sb.AppendLine("a{color:#1450a0}")
            sb.AppendLine("footer{color:#5d6d7e;font-size:14px;text-align:center;padding:18px}")
            sb.AppendLine("</style></head><body>")
            sb.AppendLine("<header>")
            sb.AppendLine("<div style=""font-size:13px;letter-spacing:2px"">VILA DO TRANSPORTE · MAPA DA REDE</div>")
            sb.AppendLine("<h1>ARA 378 — Transporte ótimo</h1>")
            sb.AppendLine("<p>" & Program.Slogan & " · em Visual Basic (.NET), sem NuGet</p>")
            sb.AppendLine("<div class=""linhas"">" &
                          "<span class=""selo"" style=""background:#1450a0"">L1 Azul</span>" &
                          "<span class=""selo"" style=""background:#c0392b"">L2 Vermelha</span>" &
                          "<span class=""selo"" style=""background:#1e8449"">L3 Verde</span>" &
                          "<span class=""selo"" style=""background:#b8860b"">L4 Amarela</span></div>")
            sb.AppendLine("</header><main>")

            sb.AppendLine("<section class=""cartao""><h2><span class=""estacao""></span>Plano ótimo (MODI)</h2>")
            sb.AppendLine("<p>Três pátios abastecem quatro estações com 75 vagões. " &
                          "O canto noroeste custa <b>" & Formato.N(r.CustoInicial) & "</b>; " &
                          "o plano ótimo, achado em " & r.Pivos & " pivôs do MODI, custa <b>" &
                          Formato.N(r.Custo) & "</b>.</p>")
            sb.AppendLine("<table><tr><th></th>")
            For j = 0 To 3
                sb.AppendLine("<th>" & Dados.Destinos(j) & " (" & Formato.N(Dados.Demanda(j)) & ")</th>")
            Next
            sb.AppendLine("</tr>")
            For i = 0 To 2
                sb.Append("<tr><th>" & Dados.Origens(i) & " (" & Formato.N(Dados.Oferta(i)) & ")</th>")
                For j = 0 To 3
                    sb.Append("<td>" & Formato.N(r.Plano(i, j)) & "</td>")
                Next
                sb.AppendLine("</tr>")
            Next
            sb.AppendLine("</table>")
            sb.AppendLine("<p>Preços-sombra do dual: u = (0, 3, 3), v = (6, 6, 10, 2); " &
                          "objetivo dual 165 + 470 = 635 = custo primal.</p></section>")

            sb.AppendLine("<section class=""cartao""><h2><span class=""estacao"" style=""border-color:#c0392b""></span>Wasserstein em 1D</h2>")
            sb.AppendLine("<p>mu = 0,5@0 + 0,3@2 + 0,2@5 contra nu = 0,6@1 + 0,4@4: " &
                          "W1 = <b>" & Formato.F(w1, 1) & "</b> (integral de |F-G|), " &
                          "W2 = <b>" & Formato.F(w2, 6) & "</b> (W2² = " & Formato.F(w2 * w2, 1) & "). " &
                          "O ponto médio da geodésica fica a metade da distância.</p></section>")

            sb.AppendLine("<section class=""cartao""><h2><span class=""estacao"" style=""border-color:#1e8449""></span>Atribuição húngara</h2>")
            sb.Append("<p>Quatro equipes, quatro estações, custo mínimo de <b>13 minutos</b>: ")
            For i = 0 To 3
                If i > 0 Then sb.Append("; ")
                sb.Append(Dados.Equipes(i) & " → " & Dados.Estacoes(atr(i)))
            Next
            sb.AppendLine(".</p></section>")

            sb.AppendLine("<section class=""cartao""><h2><span class=""estacao"" style=""border-color:#b8860b""></span>API JSON</h2>")
            sb.AppendLine("<ul>")
            sb.AppendLine("<li><a href=""/api/resumo""><code>/api/resumo</code></a></li>")
            sb.AppendLine("<li><a href=""/api/transporte""><code>/api/transporte</code></a></li>")
            sb.AppendLine("<li><a href=""/api/wasserstein?caso=classico""><code>/api/wasserstein?caso=classico</code></a></li>")
            sb.AppendLine("<li><a href=""/api/sinkhorn?eps=0.5""><code>/api/sinkhorn?eps=0.5</code></a></li>")
            sb.AppendLine("<li><a href=""/api/hungara""><code>/api/hungara</code></a></li>")
            sb.AppendLine("<li><a href=""/api/baricentro""><code>/api/baricentro</code></a></li>")
            sb.AppendLine("</ul></section>")
            sb.AppendLine("</main>")
            sb.AppendLine("<footer>ARA 378 · família ARA de agentes matemáticos · MIT · servidor só em 127.0.0.1:3780</footer>")
            sb.AppendLine("</body></html>")
            Return sb.ToString()
        End Function

    End Module
End Namespace
