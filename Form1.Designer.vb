<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class textuser
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.textuser1 = New System.Windows.Forms.TextBox()
        Me.btnIngresar = New System.Windows.Forms.Button()
        Me.txtconclave = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'PrintDialog1
        '
        Me.PrintDialog1.UseEXDialog = True
        '
        'textuser1
        '
        Me.textuser1.Location = New System.Drawing.Point(33, 40)
        Me.textuser1.Name = "textuser1"
        Me.textuser1.Size = New System.Drawing.Size(100, 20)
        Me.textuser1.TabIndex = 0
        '
        'btnIngresar
        '
        Me.btnIngresar.Location = New System.Drawing.Point(33, 173)
        Me.btnIngresar.Name = "btnIngresar"
        Me.btnIngresar.Size = New System.Drawing.Size(75, 23)
        Me.btnIngresar.TabIndex = 2
        Me.btnIngresar.Text = "Ingresar"
        Me.btnIngresar.UseVisualStyleBackColor = True
        '
        'txtconclave
        '
        Me.txtconclave.Location = New System.Drawing.Point(33, 87)
        Me.txtconclave.Name = "txtconclave"
        Me.txtconclave.Size = New System.Drawing.Size(100, 20)
        Me.txtconclave.TabIndex = 3
        '
        'textuser
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.txtconclave)
        Me.Controls.Add(Me.btnIngresar)
        Me.Controls.Add(Me.textuser1)
        Me.Name = "textuser"
        Me.Text = "textuser"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents textuser1 As TextBox
    Friend WithEvents btnIngresar As Button
    Friend WithEvents txtconclave As TextBox
End Class
