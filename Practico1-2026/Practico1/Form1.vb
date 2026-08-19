Public Class Formulario1

    Private Sub Formulario1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextApellido.TextChanged

    End Sub

    Private Sub TextResultado_TextChanged(sender As Object, e As EventArgs) Handles TextResultado.TextChanged

    End Sub

    Private Sub BGuardar_Click(sender As Object, e As EventArgs) Handles BGuardar.Click

        TextResultado.Text = TextApellido.Text & " " & TextNombre.Text

    End Sub

    Private Sub BEliminar_Click(sender As Object, e As EventArgs) Handles BEliminar.Click

        TextResultado.Clear()

    End Sub

    Private Sub BSalir_Click(sender As Object, e As EventArgs) Handles BSalir.Click

        End

    End Sub
    Private Sub Formulario1_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown

        If e.Control AndAlso e.KeyCode = Keys.S Then
            BGuardar.PerformClick()
        End If

    End Sub
End Class
