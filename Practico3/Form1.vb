Public Class Form2
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles LNyA.Click

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TApellido.TextChanged

    End Sub

    Private Sub BGuardar_Click(sender As Object, e As EventArgs) Handles BGuardar.Click

        Dim ask As MsgBoxResult

        If TDni.Text = "" Or TNombre.Text = "" Or TApellido.Text = "" Then

            MsgBox("Debe Completar todos los campos",
               MsgBoxStyle.Critical,
               "Error")

        Else

            ask = MsgBox("Seguro que desea insertar un nuevo Cliente?",
                     MsgBoxStyle.YesNo + MsgBoxStyle.Question + MsgBoxStyle.DefaultButton1,
                     "Confirmar Insercion")

            If ask = MsgBoxResult.Yes Then

                LModificar.Text = TNombre.Text & " " & TApellido.Text

                MsgBox("El Cliente: " & TNombre.Text & " " & TApellido.Text &
                   " se insertó correctamente",
                   MsgBoxStyle.Information,
                   "Guardar")

            End If

        End If

    End Sub
    Private Sub TDni_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TDni.KeyPress

        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If

    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TDni.TextChanged

    End Sub

    Private Sub TNombre_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TNombre.KeyPress

        If Not Char.IsLetter(e.KeyChar) And Not Char.IsControl(e.KeyChar) And Not Char.IsWhiteSpace(e.KeyChar) Then
            e.Handled = True
        End If

    End Sub

    Private Sub TApellido_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TApellido.KeyPress

        If Not Char.IsLetter(e.KeyChar) And Not Char.IsControl(e.KeyChar) And Not Char.IsWhiteSpace(e.KeyChar) Then
            e.Handled = True
        End If

    End Sub

    Private Sub BEliminar_Click(sender As Object, e As EventArgs) Handles BEliminar.Click

        Dim ask As MsgBoxResult

        ask = MsgBox("Está a punto de eliminar el Cliente: " &
                 TNombre.Text & " " & TApellido.Text,
                 MsgBoxStyle.YesNo + MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton2,
                 "Confirmar Eliminación")

        If ask = MsgBoxResult.Yes Then

            MsgBox("El Cliente: " &
               TNombre.Text & " " & TApellido.Text &
               " se eliminó correctamente",
               MsgBoxStyle.Information,
               "Eliminar")

            TDni.Clear()
            TNombre.Clear()
            TApellido.Clear()

            LModificar.Text = ""

        End If

    End Sub

    Private Sub LModificar_Click(sender As Object, e As EventArgs) Handles LModificar.Click

    End Sub

    Private Sub LNombre_Click(sender As Object, e As EventArgs) Handles LNombre.Click

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CBNaranja.CheckedChanged

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub RBVaron_CheckedChanged(sender As Object, e As EventArgs) Handles RBVaron.CheckedChanged
        If RBVaron.Checked Then
            PictureBox1.Image = Imagenes.iconoVaron
        End If
    End Sub

    Private Sub RBMujer_CheckedChanged(sender As Object, e As EventArgs) Handles RBMujer.CheckedChanged
        If RBMujer.Checked Then
            PictureBox1.Image = Imagenes.iconoMujer
        End If
    End Sub

    Private Sub BSalir_Click(sender As Object, e As EventArgs) Handles BSalir.Click
        Me.Close()
    End Sub
End Class
