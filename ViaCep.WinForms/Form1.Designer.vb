<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnConsultar = New Button()
        lblCep = New Label()
        txtCep = New TextBox()
        lblLogradouro = New Label()
        txtLogradouro = New TextBox()
        lblBairro = New Label()
        txtBairro = New TextBox()
        lblCidade = New Label()
        txtUf = New TextBox()
        txtCidade = New TextBox()
        lblUf = New Label()
        SuspendLayout()
        ' 
        ' btnConsultar
        ' 
        btnConsultar.Location = New Point(453, 33)
        btnConsultar.Name = "btnConsultar"
        btnConsultar.Size = New Size(94, 29)
        btnConsultar.TabIndex = 0
        btnConsultar.Text = "Consultar"
        btnConsultar.UseVisualStyleBackColor = True
        ' 
        ' lblCep
        ' 
        lblCep.AutoSize = True
        lblCep.Location = New Point(29, 42)
        lblCep.Name = "lblCep"
        lblCep.Size = New Size(34, 20)
        lblCep.TabIndex = 1
        lblCep.Text = "CEP"
        ' 
        ' txtCep
        ' 
        txtCep.Location = New Point(135, 39)
        txtCep.Name = "txtCep"
        txtCep.Size = New Size(199, 27)
        txtCep.TabIndex = 2
        ' 
        ' lblLogradouro
        ' 
        lblLogradouro.AutoSize = True
        lblLogradouro.Location = New Point(29, 105)
        lblLogradouro.Name = "lblLogradouro"
        lblLogradouro.Size = New Size(90, 20)
        lblLogradouro.TabIndex = 3
        lblLogradouro.Text = "Logradouro:"
        ' 
        ' txtLogradouro
        ' 
        txtLogradouro.Location = New Point(125, 102)
        txtLogradouro.Name = "txtLogradouro"
        txtLogradouro.ReadOnly = True
        txtLogradouro.Size = New Size(422, 27)
        txtLogradouro.TabIndex = 4
        ' 
        ' lblBairro
        ' 
        lblBairro.AutoSize = True
        lblBairro.Location = New Point(29, 171)
        lblBairro.Name = "lblBairro"
        lblBairro.Size = New Size(52, 20)
        lblBairro.TabIndex = 5
        lblBairro.Text = "Bairro:"
        ' 
        ' txtBairro
        ' 
        txtBairro.Location = New Point(125, 164)
        txtBairro.Name = "txtBairro"
        txtBairro.ReadOnly = True
        txtBairro.Size = New Size(422, 27)
        txtBairro.TabIndex = 6
        ' 
        ' lblCidade
        ' 
        lblCidade.AutoSize = True
        lblCidade.Location = New Point(29, 230)
        lblCidade.Name = "lblCidade"
        lblCidade.Size = New Size(59, 20)
        lblCidade.TabIndex = 7
        lblCidade.Text = "Cidade:"
        ' 
        ' txtUf
        ' 
        txtUf.Location = New Point(125, 285)
        txtUf.Name = "txtUf"
        txtUf.ReadOnly = True
        txtUf.Size = New Size(422, 27)
        txtUf.TabIndex = 8
        ' 
        ' txtCidade
        ' 
        txtCidade.Location = New Point(125, 223)
        txtCidade.Name = "txtCidade"
        txtCidade.ReadOnly = True
        txtCidade.Size = New Size(422, 27)
        txtCidade.TabIndex = 9
        ' 
        ' lblUf
        ' 
        lblUf.AutoSize = True
        lblUf.Location = New Point(29, 292)
        lblUf.Name = "lblUf"
        lblUf.Size = New Size(29, 20)
        lblUf.TabIndex = 10
        lblUf.Text = "UF:"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lblUf)
        Controls.Add(txtCidade)
        Controls.Add(txtUf)
        Controls.Add(lblCidade)
        Controls.Add(txtBairro)
        Controls.Add(lblBairro)
        Controls.Add(txtLogradouro)
        Controls.Add(lblLogradouro)
        Controls.Add(txtCep)
        Controls.Add(lblCep)
        Controls.Add(btnConsultar)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnConsultar As Button
    Friend WithEvents lblCep As Label
    Friend WithEvents txtCep As TextBox
    Friend WithEvents lblLogradouro As Label
    Friend WithEvents txtLogradouro As TextBox
    Friend WithEvents lblBairro As Label
    Friend WithEvents txtBairro As TextBox
    Friend WithEvents lblCidade As Label
    Friend WithEvents txtUf As TextBox
    Friend WithEvents txtCidade As TextBox
    Friend WithEvents lblUf As Label

End Class
