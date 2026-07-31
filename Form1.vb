Public Class textuser
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged, textuser1.TextChanged

    End Sub

    Private Sub btnIngresar_Click(sender As Object, e As EventArgs) Handles btnIngresar.Click
        Dim miNombre As String = "Nayeli"
        Dim miClave As String = "54410"
        If textuser1.Text = miNombre And txtconclave.Text = miClave Then
            MsgBox("Bienvenido" & miNombre)
        Else
            MsgBox("Usuarioo clave incorrecto")
        End If
    End Sub
End Class
