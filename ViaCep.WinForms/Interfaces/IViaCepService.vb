Public Interface IViaCepService
    Function ConsultarCep(cep As String) As Task(Of EnderecoModel)
End Interface
