' Transporte.vb — núcleo matemático do ARA 378 (transporte ótimo).
'
' Tudo é calculado aqui, em Visual Basic puro sobre o .NET 8, sem
' nenhum pacote NuGet:
'   * problema clássico de transporte: canto noroeste (northwest
'     corner) + método MODI (potenciais u/v, custos reduzidos e
'     pivôs em ciclos da árvore básica — o simplex de rede);
'   * dualidade: preços-sombra u_i, v_j com u_i + v_j <= c_ij e
'     folga complementar;
'   * distância de Wasserstein discreta 1D: W1 pela integral de
'     |F - G| (CDFs) e Wp pelos quantis; interpolação de
'     deslocamento (geodésica) e baricentro de Wasserstein;
'   * Earth mover's distance (EMD) como transporte normalizado;
'   * algoritmo de Sinkhorn (regularização entrópica);
'   * atribuição ótima pelo algoritmo húngaro O(n^3).
Option Strict On
Imports System
Imports System.Collections.Generic

Namespace Ara378

    ''' <summary>Resultado do problema clássico de transporte.</summary>
    Public Class ResultadoTransporte
        Public Plano As Double(,)          ' x_ij (inclui destino fictício, se houver)
        Public PlanoInicial As Double(,)   ' plano do canto noroeste
        Public CustoInicial As Double
        Public Custo As Double
        Public U As Double()               ' preços-sombra das origens
        Public V As Double()               ' preços-sombra dos destinos
        Public Pivos As Integer
        Public Linhas As Integer
        Public Colunas As Integer          ' inclui a coluna fictícia, se houver
        Public Ficticio As Double          ' massa enviada ao destino fictício
    End Class

    ''' <summary>Medida discreta 1D: posições e pesos (somam 1).</summary>
    Public Class Medida
        Public Posicoes As Double()
        Public Pesos As Double()
        Public Sub New(pos As Double(), pesos As Double())
            Posicoes = pos
            Me.Pesos = pesos
        End Sub
    End Class

    Public Module Transporte

        ' ----------------------------------------------------------
        ' Problema clássico de transporte (Kantorovich discreto)
        '   min  soma_ij c_ij x_ij
        '   s.a. soma_j x_ij = oferta_i, soma_i x_ij = demanda_j,
        '        x_ij >= 0.
        ' Se a oferta supera a demanda, entra um destino fictício de
        ' custo zero (e vice-versa, uma origem fictícia).
        ' ----------------------------------------------------------
        Public Function ResolverTransporte(oferta0 As Double(),
                                           demanda0 As Double(),
                                           custo0 As Double(,)) As ResultadoTransporte
            Dim m0 As Integer = oferta0.Length
            Dim n0 As Integer = demanda0.Length
            Dim totalO As Double = 0, totalD As Double = 0
            For Each valor In oferta0 : totalO += valor : Next
            For Each valor In demanda0 : totalD += valor : Next

            Dim m As Integer = m0, n As Integer = n0
            If totalO > totalD + 0.000000001 Then n += 1
            If totalD > totalO + 0.000000001 Then m += 1
            Dim oferta(m - 1) As Double, demanda(n - 1) As Double
            Dim custo(m - 1, n - 1) As Double
            For i = 0 To m0 - 1 : oferta(i) = oferta0(i) : Next
            For j = 0 To n0 - 1 : demanda(j) = demanda0(j) : Next
            If n > n0 Then demanda(n - 1) = totalO - totalD
            If m > m0 Then oferta(m - 1) = totalD - totalO
            For i = 0 To m0 - 1
                For j = 0 To n0 - 1
                    custo(i, j) = custo0(i, j)
                Next
            Next

            ' --- canto noroeste (northwest corner) ---
            Dim x(m - 1, n - 1) As Double
            Dim basica(m - 1, n - 1) As Boolean
            Dim restaO = CType(oferta.Clone(), Double())
            Dim restaD = CType(demanda.Clone(), Double())
            Dim ii As Integer = 0, jj As Integer = 0
            While ii < m AndAlso jj < n
                Dim q As Double = Math.Min(restaO(ii), restaD(jj))
                x(ii, jj) = q
                basica(ii, jj) = True
                restaO(ii) -= q
                restaD(jj) -= q
                If restaO(ii) <= 0.000000001 AndAlso restaD(jj) <= 0.000000001 Then
                    ii += 1 : jj += 1
                ElseIf restaO(ii) <= 0.000000001 Then
                    ii += 1
                Else
                    jj += 1
                End If
            End While
            Dim planoInicial = CType(x.Clone(), Double(,))
            Dim custoInicial As Double = CustoTotal(x, custo)

            ' Completa a árvore básica (degenerescência): células
            ' básicas de fluxo zero ligando componentes distintas,
            ' até ter m + n - 1 células básicas.
            Dim pai(m + n - 1) As Integer
            For k = 0 To m + n - 1 : pai(k) = k : Next
            Dim contaBasicas As Integer = 0
            For i = 0 To m - 1
                For j = 0 To n - 1
                    If basica(i, j) Then
                        contaBasicas += 1
                        Unir(pai, i, m + j)
                    End If
                Next
            Next
            For i = 0 To m - 1
                For j = 0 To n - 1
                    If contaBasicas >= m + n - 1 Then Exit For
                    If Not basica(i, j) AndAlso Achar(pai, i) <> Achar(pai, m + j) Then
                        basica(i, j) = True
                        contaBasicas += 1
                        Unir(pai, i, m + j)
                    End If
                Next
            Next

            ' --- MODI: potenciais, custos reduzidos, pivôs em ciclo ---
            Dim u(m - 1) As Double, v(n - 1) As Double
            Dim pivos As Integer = 0
            For iteracao = 1 To 10000
                CalcularPotenciais(basica, custo, u, v)
                Dim pior As Double = -0.000000001
                Dim entraI As Integer = -1, entraJ As Integer = -1
                For i = 0 To m - 1
                    For j = 0 To n - 1
                        If Not basica(i, j) Then
                            Dim reduzido As Double = custo(i, j) - u(i) - v(j)
                            If reduzido < pior Then
                                pior = reduzido
                                entraI = i : entraJ = j
                            End If
                        End If
                    Next
                Next
                If entraI < 0 Then Exit For   ' ótimo: reduzidos >= 0

                ' Ciclo único da árvore básica + célula que entra:
                ' caminho BFS entre a linha entraI e a coluna entraJ.
                Dim ciclo = AcharCiclo(basica, m, n, entraI, entraJ)
                Dim theta As Double = Double.PositiveInfinity
                For k = 1 To ciclo.Count - 1 Step 2
                    theta = Math.Min(theta, x(ciclo(k).Item1, ciclo(k).Item2))
                Next
                Dim saiI As Integer = -1, saiJ As Integer = -1
                For k = 0 To ciclo.Count - 1
                    Dim ci = ciclo(k).Item1, cj = ciclo(k).Item2
                    If k Mod 2 = 0 Then
                        x(ci, cj) += theta
                    Else
                        x(ci, cj) -= theta
                        If x(ci, cj) <= 0.000000001 AndAlso saiI < 0 Then
                            saiI = ci : saiJ = cj
                        End If
                    End If
                Next
                basica(saiI, saiJ) = False
                basica(entraI, entraJ) = True
                pivos += 1
            Next
            CalcularPotenciais(basica, custo, u, v)

            Dim ficticio As Double = 0
            If n > n0 Then
                For i = 0 To m - 1 : ficticio += x(i, n - 1) : Next
            End If
            Return New ResultadoTransporte With {
                .Plano = x, .PlanoInicial = planoInicial,
                .CustoInicial = custoInicial, .Custo = CustoTotal(x, custo),
                .U = u, .V = v, .Pivos = pivos,
                .Linhas = m, .Colunas = n, .Ficticio = ficticio}
        End Function

        Private Function Achar(pai As Integer(), a As Integer) As Integer
            Dim r = a
            While pai(r) <> r : r = pai(r) : End While
            While pai(a) <> r
                Dim prox = pai(a) : pai(a) = r : a = prox
            End While
            Return r
        End Function

        Private Sub Unir(pai As Integer(), a As Integer, b As Integer)
            pai(Achar(pai, a)) = Achar(pai, b)
        End Sub

        Private Sub CalcularPotenciais(basica As Boolean(,), custo As Double(,),
                                       u As Double(), v As Double())
            Dim m = u.Length, n = v.Length
            Dim uOk(m - 1) As Boolean, vOk(n - 1) As Boolean
            u(0) = 0 : uOk(0) = True
            Dim mudou As Boolean = True
            While mudou
                mudou = False
                For i = 0 To m - 1
                    For j = 0 To n - 1
                        If basica(i, j) Then
                            If uOk(i) AndAlso Not vOk(j) Then
                                v(j) = custo(i, j) - u(i) : vOk(j) = True : mudou = True
                            ElseIf vOk(j) AndAlso Not uOk(i) Then
                                u(i) = custo(i, j) - v(j) : uOk(i) = True : mudou = True
                            End If
                        End If
                    Next
                Next
            End While
        End Sub

        ' Devolve as células do ciclo: a que entra primeiro, depois as
        ' básicas do caminho linha->coluna (sinais + - + - ...).
        Private Function AcharCiclo(basica As Boolean(,), m As Integer, n As Integer,
                                    entraI As Integer, entraJ As Integer) As List(Of Tuple(Of Integer, Integer))
            ' nós 0..m-1 = linhas, m..m+n-1 = colunas
            Dim anterior(m + n - 1) As Integer
            For k = 0 To m + n - 1 : anterior(k) = -2 : Next
            Dim fila As New Queue(Of Integer)()
            anterior(entraI) = -1
            fila.Enqueue(entraI)
            While fila.Count > 0
                Dim atual = fila.Dequeue()
                If atual = m + entraJ Then Exit While
                If atual < m Then
                    For j = 0 To n - 1
                        If basica(atual, j) AndAlso anterior(m + j) = -2 Then
                            anterior(m + j) = atual
                            fila.Enqueue(m + j)
                        End If
                    Next
                Else
                    Dim j = atual - m
                    For i = 0 To m - 1
                        If basica(i, j) AndAlso anterior(i) = -2 Then
                            anterior(i) = atual
                            fila.Enqueue(i)
                        End If
                    Next
                End If
            End While
            Dim caminho As New List(Of Integer)()
            Dim cur = m + entraJ
            While cur <> -1
                caminho.Add(cur)
                cur = anterior(cur)
            End While
            caminho.Reverse()
            Dim ciclo As New List(Of Tuple(Of Integer, Integer))()
            ciclo.Add(Tuple.Create(entraI, entraJ))
            For k = 0 To caminho.Count - 2
                Dim a = caminho(k), b = caminho(k + 1)
                Dim i = If(a < m, a, b)
                Dim j = If(a < m, b - m, a - m)
                ciclo.Add(Tuple.Create(i, j))
            Next
            Return ciclo
        End Function

        Public Function CustoTotal(x As Double(,), custo As Double(,)) As Double
            Dim total As Double = 0
            For i = 0 To x.GetLength(0) - 1
                For j = 0 To x.GetLength(1) - 1
                    total += x(i, j) * custo(i, j)
                Next
            Next
            Return total
        End Function

        ' ----------------------------------------------------------
        ' Wasserstein discreto 1D
        ' ----------------------------------------------------------

        ''' <summary>W1 = integral de |F - G| dx (CDFs).</summary>
        Public Function Wasserstein1(a As Medida, b As Medida) As Double
            Dim pontos As New SortedSet(Of Double)()
            For Each p In a.Posicoes : pontos.Add(p) : Next
            For Each p In b.Posicoes : pontos.Add(p) : Next
            Dim lista As New List(Of Double)(pontos)
            Dim total As Double = 0
            For k = 0 To lista.Count - 2
                Dim fa = Cdf(a, lista(k)), fb = Cdf(b, lista(k))
                total += Math.Abs(fa - fb) * (lista(k + 1) - lista(k))
            Next
            Return total
        End Function

        Private Function Cdf(m As Medida, x As Double) As Double
            Dim s As Double = 0
            For i = 0 To m.Posicoes.Length - 1
                If m.Posicoes(i) <= x Then s += m.Pesos(i)
            Next
            Return s
        End Function

        ''' <summary>Wp^p = integral |Qa(t) - Qb(t)|^p dt (quantis).</summary>
        Public Function WassersteinP(a As Medida, b As Medida, p As Double) As Double
            Dim total As Double = 0
            For Each seg In SegmentosQuantil(a, b)
                total += seg.Item3 * Math.Pow(Math.Abs(seg.Item1 - seg.Item2), p)
            Next
            Return Math.Pow(total, 1.0 / p)
        End Function

        ' Segmentos onde os dois quantis são constantes:
        ' (posição em a, posição em b, massa do segmento).
        Private Function SegmentosQuantil(a As Medida, b As Medida) As List(Of Tuple(Of Double, Double, Double))
            Dim resultado As New List(Of Tuple(Of Double, Double, Double))()
            Dim i As Integer = 0, j As Integer = 0
            Dim restoA As Double = a.Pesos(0), restoB As Double = b.Pesos(0)
            While i < a.Posicoes.Length AndAlso j < b.Posicoes.Length
                Dim massa = Math.Min(restoA, restoB)
                If massa > 0.000000000001 Then
                    resultado.Add(Tuple.Create(a.Posicoes(i), b.Posicoes(j), massa))
                End If
                restoA -= massa : restoB -= massa
                If restoA <= 0.000000000001 Then
                    i += 1
                    If i < a.Posicoes.Length Then restoA = a.Pesos(i)
                End If
                If restoB <= 0.000000000001 Then
                    j += 1
                    If j < b.Posicoes.Length Then restoB = b.Pesos(j)
                End If
            End While
            Return resultado
        End Function

        ''' <summary>
        ''' Interpolação de deslocamento: quantil (1-t)Qa + t Qb.
        ''' Em t = 1/2 é o ponto médio da geodésica de Wasserstein.
        ''' </summary>
        Public Function Interpolacao(a As Medida, b As Medida, t As Double) As Medida
            Dim pos As New List(Of Double)(), pesos As New List(Of Double)()
            For Each seg In SegmentosQuantil(a, b)
                pos.Add((1 - t) * seg.Item1 + t * seg.Item2)
                pesos.Add(seg.Item3)
            Next
            Return New Medida(pos.ToArray(), pesos.ToArray())
        End Function

        ''' <summary>
        ''' Baricentro de Wasserstein (W2) de medidas 1D: o quantil do
        ''' baricentro é a média ponderada dos quantis.
        ''' </summary>
        Public Function Baricentro(medidas As Medida(), pesos As Double()) As Medida
            ' pontos de quebra: todas as somas acumuladas de pesos
            Dim quebras As New SortedSet(Of Double) From {0.0, 1.0}
            For Each med In medidas
                Dim s As Double = 0
                For Each w In med.Pesos
                    s += w
                    quebras.Add(Math.Min(1.0, s))
                Next
            Next
            Dim lista As New List(Of Double)(quebras)
            Dim pos As New List(Of Double)(), massa As New List(Of Double)()
            For k = 0 To lista.Count - 2
                Dim meio = (lista(k) + lista(k + 1)) / 2
                Dim media As Double = 0
                For idx = 0 To medidas.Length - 1
                    media += pesos(idx) * Quantil(medidas(idx), meio)
                Next
                pos.Add(media)
                massa.Add(lista(k + 1) - lista(k))
            Next
            Return New Medida(pos.ToArray(), massa.ToArray())
        End Function

        Private Function Quantil(m As Medida, t As Double) As Double
            Dim s As Double = 0
            For i = 0 To m.Posicoes.Length - 1
                s += m.Pesos(i)
                If t < s Then Return m.Posicoes(i)
            Next
            Return m.Posicoes(m.Posicoes.Length - 1)
        End Function

        ''' <summary>
        ''' Earth mover's distance: transporte entre histogramas
        ''' normalizados com custo = distância no chão.
        ''' </summary>
        Public Function EarthMover(oferta As Double(), demanda As Double(),
                                   distancia As Double(,)) As Double
            Dim r = ResolverTransporte(oferta, demanda, distancia)
            Dim total As Double = 0
            For Each valor In oferta : total += valor : Next
            Return r.Custo / total
        End Function

        ' ----------------------------------------------------------
        ' Sinkhorn: min soma P_ij C_ij + eps * KL(P | a b^T)
        ' Escalonamento alternado de K_ij = exp(-C_ij / eps).
        ' ----------------------------------------------------------
        Public Function Sinkhorn(a As Double(), b As Double(), custo As Double(,),
                                 eps As Double, iteracoes As Integer,
                                 ByRef erroMarginal As Double) As Double(,)
            Dim m = a.Length, n = b.Length
            Dim k(m - 1, n - 1) As Double
            For i = 0 To m - 1
                For j = 0 To n - 1
                    k(i, j) = Math.Exp(-custo(i, j) / eps)
                Next
            Next
            Dim u(m - 1) As Double, v(n - 1) As Double
            For i = 0 To m - 1 : u(i) = 1 : Next
            For j = 0 To n - 1 : v(j) = 1 : Next
            For iteracao = 1 To iteracoes
                For i = 0 To m - 1
                    Dim s As Double = 0
                    For j = 0 To n - 1 : s += k(i, j) * v(j) : Next
                    u(i) = a(i) / s
                Next
                For j = 0 To n - 1
                    Dim s As Double = 0
                    For i = 0 To m - 1 : s += k(i, j) * u(i) : Next
                    v(j) = b(j) / s
                Next
            Next
            Dim p(m - 1, n - 1) As Double
            erroMarginal = 0
            For i = 0 To m - 1
                Dim linha As Double = 0
                For j = 0 To n - 1
                    p(i, j) = u(i) * k(i, j) * v(j)
                    linha += p(i, j)
                Next
                erroMarginal = Math.Max(erroMarginal, Math.Abs(linha - a(i)))
            Next
            For j = 0 To n - 1
                Dim coluna As Double = 0
                For i = 0 To m - 1 : coluna += p(i, j) : Next
                erroMarginal = Math.Max(erroMarginal, Math.Abs(coluna - b(j)))
            Next
            Return p
        End Function

        ' ----------------------------------------------------------
        ' Algoritmo húngaro O(n^3) (potenciais, matriz quadrada).
        ' Devolve, para cada linha i, a coluna atribuída.
        ' ----------------------------------------------------------
        Public Function Hungara(custo As Double(,)) As Integer()
            Dim n = custo.GetLength(0)
            ' índices 1..n; coluna 0 é fictícia (algoritmo clássico)
            Dim u(n) As Double, v(n) As Double
            Dim p(n) As Integer, caminho(n) As Integer
            For i = 1 To n
                p(0) = i
                Dim j0 As Integer = 0
                Dim minv(n) As Double, usado(n) As Boolean
                For j = 0 To n : minv(j) = Double.PositiveInfinity : Next
                Do
                    usado(j0) = True
                    Dim i0 = p(j0), delta As Double = Double.PositiveInfinity, j1 As Integer = -1
                    For j = 1 To n
                        If Not usado(j) Then
                            Dim cur = custo(i0 - 1, j - 1) - u(i0) - v(j)
                            If cur < minv(j) Then
                                minv(j) = cur : caminho(j) = j0
                            End If
                            If minv(j) < delta Then
                                delta = minv(j) : j1 = j
                            End If
                        End If
                    Next
                    For j = 0 To n
                        If usado(j) Then
                            u(p(j)) += delta : v(j) -= delta
                        Else
                            minv(j) -= delta
                        End If
                    Next
                    j0 = j1
                Loop While p(j0) <> 0
                Do
                    Dim j1 = caminho(j0)
                    p(j0) = p(j1)
                    j0 = j1
                Loop While j0 <> 0
            Next
            Dim atribuicao(n - 1) As Integer
            For j = 1 To n
                If p(j) > 0 Then atribuicao(p(j) - 1) = j - 1
            Next
            Return atribuicao
        End Function

    End Module
End Namespace
