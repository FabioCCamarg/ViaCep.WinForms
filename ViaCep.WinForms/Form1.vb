Public Class Form1

    Private ReadOnly _viaCepService As New ViaCepService()
    Private Async Sub btnConsultar_Click(sender As Object, e As EventArgs) Handles btnConsultar.Click

        If String.IsNullOrWhiteSpace(txtCep.Text) OrElse
            txtCep.Text.Length <> 8 OrElse
            Not txtCep.Text.All(AddressOf Char.IsDigit) Then

            MessageBox.Show("Informe um CEP válido!")
            Return
        Else
            MessageBox.Show($"O CEP informado foi: {txtCep.Text}")
        End If

        Try
            btnConsultar.Enabled = False
            Dim endereco As EnderecoModel = Await _viaCepService.ConsultarCep(txtCep.Text.Trim())

            txtLogradouro.Text = endereco.Logradouro
            txtBairro.Text = endereco.Bairro
            txtCidade.Text = endereco.Localidade
            txtUf.Text = endereco.Uf

        Catch ex As Exception

            MessageBox.Show($"Erro ao consultar CEP: {ex.Message}")
        Finally
            btnConsultar.Enabled = True
        End Try
    End Sub
End Class
