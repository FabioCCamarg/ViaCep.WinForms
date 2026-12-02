Imports System.Net.Http
Imports System.Text.Json
Imports ViaCep.WinForms.Models

Public Class ViaCepService
    Implements IViaCepService

    Private ReadOnly _httpClient As New HttpClient()
    Public Async Function ConsultarCep(cep As String) As Task(Of EnderecoModel) _
        Implements IViaCepService.ConsultarCep

        Dim url As String = $"https://viacep.com.br/ws/{cep}/json/"
        Dim response = Await _httpClient.GetAsync(url)

        response.EnsureSuccessStatusCode()
        Dim json As String = Await response.Content.ReadAsStringAsync()

        Dim endereco = JsonSerializer.Deserialize(Of EnderecoModel)(json,
            New JsonSerializerOptions With {
                .PropertyNameCaseInsensitive = True
            })

        Return endereco

    End Function
End Class
