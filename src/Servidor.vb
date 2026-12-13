' Servidor.vb — servidor web do ARA 378 em Visual Basic puro
' (System.Net.HttpListener, sem NuGet). Escuta SÓ em 127.0.0.1.
'
' Rotas:
'   GET /                              página-mapa (HTML do núcleo)
'   GET /api/resumo                    JSON
'   GET /api/transporte                JSON
'   GET /api/wasserstein?caso=classico|delta|divisao
'   GET /api/sinkhorn?eps=0.5
'   GET /api/hungara                   JSON
'   GET /api/baricentro                JSON
' Parâmetro inválido -> 400; rota desconhecida -> 404;
' método diferente de GET -> 405.
Option Strict On
Imports System
Imports System.Net
Imports System.Text

Namespace Ara378

    Public Module Servidor

        Public Function Servir(porta As Integer) As Integer
            Dim ouvinte As New HttpListener()
            ouvinte.Prefixes.Add("http://127.0.0.1:" & porta & "/")
            ouvinte.Start()
            Console.WriteLine("ARA 378 em http://127.0.0.1:" & porta & "/ (só localhost)")
            Console.Out.Flush()
            Try
                While True
                    Dim ctx = ouvinte.GetContext()
                    Tratar(ctx)
                End While
            Catch ex As HttpListenerException
                ' ouvinte fechado
            Catch ex As ObjectDisposedException
                ' ouvinte fechado
            End Try
            Return 0
        End Function

        Private Sub Tratar(ctx As HttpListenerContext)
            Try
                If ctx.Request.HttpMethod <> "GET" Then
                    Responder(ctx, 405, "application/json; charset=utf-8",
                              "{""erro"":""método não permitido; use GET""}" & vbLf)
                    Return
                End If
                Dim caminho As String = ctx.Request.Url.AbsolutePath
                If caminho = "/" Then
                    Responder(ctx, 200, "text/html; charset=utf-8", Svg.Pagina())
                    Return
                End If
                If caminho.StartsWith("/api/") Then
                    Dim nome As String = caminho.Substring(5).ToLowerInvariant()
                    Dim param As String = ""
                    If nome = "wasserstein" Then
                        param = If(ctx.Request.QueryString("caso"), "")
                    ElseIf nome = "sinkhorn" Then
                        param = If(ctx.Request.QueryString("eps"), "")
                    End If
                    Dim corpo As String = Nothing
                    Dim codigo As Integer = Program.ApiJson(nome, param.ToLowerInvariant(), corpo)
                    Dim http As Integer = If(codigo = 0, 200, If(codigo = 2, 400, 404))
                    Responder(ctx, http, "application/json; charset=utf-8", corpo & vbLf)
                    Return
                End If
                Responder(ctx, 404, "application/json; charset=utf-8",
                          "{""erro"":""rota desconhecida""}" & vbLf)
            Catch ex As Exception
                Try
                    Responder(ctx, 500, "application/json; charset=utf-8",
                              "{""erro"":""falha interna""}" & vbLf)
                Catch
                    ' cliente já foi embora
                End Try
            End Try
        End Sub

        Private Sub Responder(ctx As HttpListenerContext, codigo As Integer,
                              tipo As String, corpo As String)
            Dim bytes = New UTF8Encoding(False).GetBytes(corpo)
            ctx.Response.StatusCode = codigo
            ctx.Response.ContentType = tipo
            ctx.Response.ContentLength64 = bytes.Length
            ctx.Response.OutputStream.Write(bytes, 0, bytes.Length)
            ctx.Response.OutputStream.Close()
        End Sub

    End Module
End Namespace
