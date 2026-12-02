Public Class Form1

    Private ReadOnly _viaCepService As IViaCepService
    Public Sub New()
        InitializeComponent()
    End Sub
    Public Sub New(viaCepService As IViaCepService)

        Me.New()

        _viaCepService = viaCepService

    End Sub
    Private Async Sub btnConsultar_Click(sender As Object, e As EventArgs) Handles btnConsultar.Click

        If String.IsNullOrWhiteSpace(txtCep.Text) OrElse
            txtCep.Text.Length <> 8 OrElse
            Not txtCep.Text.All(AddressOf Char.IsDigit) Then

            MessageBox.Show("Informe um CEP válido!")
            Return
        Else
            MessageBox.Show($"O CEP informado foi: {txtCep.Text}")
        End If

        LimparCampos()

        Try
            btnConsultar.Enabled = False
            btnConsultar.Text = "Consultando..."
            Dim endereco As EnderecoModel = Await _viaCepService.ConsultarCep(txtCep.Text.Trim())

            If endereco.Erro Then
                MessageBox.Show("CEP não encontrado!")
                Return
            End If

            txtLogradouro.Text = endereco.Logradouro
            txtBairro.Text = endereco.Bairro
            txtCidade.Text = endereco.Localidade
            txtUf.Text = endereco.Uf

        Catch ex As Exception

            MessageBox.Show($"Erro ao consultar CEP: {ex.Message}")

        Finally
            btnConsultar.Enabled = True
            btnConsultar.Text = "Consultar"
        End Try
    End Sub

    Private Sub LimparCampos()
        txtLogradouro.Clear()
        txtBairro.Clear()
        txtCidade.Clear()
        txtUf.Clear()
    End Sub
End Class
