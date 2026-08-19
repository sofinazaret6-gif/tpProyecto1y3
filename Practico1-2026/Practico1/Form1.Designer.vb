<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Formulario1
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
        LApellido = New Label()
        LNombre = New Label()
        TextApellido = New TextBox()
        TextNombre = New TextBox()
        TextResultado = New TextBox()
        BGuardar = New Button()
        BEliminar = New Button()
        BSalir = New Button()
        SuspendLayout()
        ' 
        ' LApellido
        ' 
        LApellido.AutoSize = True
        LApellido.Location = New Point(99, 44)
        LApellido.Name = "LApellido"
        LApellido.Size = New Size(66, 20)
        LApellido.TabIndex = 0
        LApellido.Text = "Apellido"
        ' 
        ' LNombre
        ' 
        LNombre.AutoSize = True
        LNombre.Location = New Point(99, 77)
        LNombre.Name = "LNombre"
        LNombre.Size = New Size(64, 20)
        LNombre.TabIndex = 1
        LNombre.Text = "Nombre"
        ' 
        ' TextApellido
        ' 
        TextApellido.Location = New Point(171, 41)
        TextApellido.Name = "TextApellido"
        TextApellido.Size = New Size(125, 27)
        TextApellido.TabIndex = 2
        ' 
        ' TextNombre
        ' 
        TextNombre.Location = New Point(169, 77)
        TextNombre.Name = "TextNombre"
        TextNombre.Size = New Size(125, 27)
        TextNombre.TabIndex = 3
        ' 
        ' TextResultado
        ' 
        TextResultado.Location = New Point(169, 122)
        TextResultado.Multiline = True
        TextResultado.Name = "TextResultado"
        TextResultado.Size = New Size(125, 52)
        TextResultado.TabIndex = 4
        ' 
        ' BGuardar
        ' 
        BGuardar.BackColor = Color.LightSkyBlue
        BGuardar.Location = New Point(261, 180)
        BGuardar.Name = "BGuardar"
        BGuardar.Size = New Size(94, 29)
        BGuardar.TabIndex = 5
        BGuardar.Text = "Guardar"
        BGuardar.UseVisualStyleBackColor = False
        ' 
        ' BEliminar
        ' 
        BEliminar.BackColor = Color.LightCoral
        BEliminar.Location = New Point(361, 179)
        BEliminar.Name = "BEliminar"
        BEliminar.Size = New Size(94, 29)
        BEliminar.TabIndex = 6
        BEliminar.Text = "Eliminar"
        BEliminar.UseVisualStyleBackColor = False
        ' 
        ' BSalir
        ' 
        BSalir.BackColor = SystemColors.ButtonShadow
        BSalir.Location = New Point(12, 212)
        BSalir.Name = "BSalir"
        BSalir.Size = New Size(94, 29)
        BSalir.TabIndex = 7
        BSalir.Text = "Salir"
        BSalir.UseVisualStyleBackColor = False
        ' 
        ' Formulario1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.Control
        ClientSize = New Size(482, 253)
        Controls.Add(BSalir)
        Controls.Add(BEliminar)
        Controls.Add(BGuardar)
        Controls.Add(TextResultado)
        Controls.Add(TextNombre)
        Controls.Add(TextApellido)
        Controls.Add(LNombre)
        Controls.Add(LApellido)
        KeyPreview = True
        Name = "Formulario1"
        Text = "Mi Primer Forms"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LApellido As Label
    Friend WithEvents LNombre As Label
    Friend WithEvents TextApellido As TextBox
    Friend WithEvents TextNombre As TextBox
    Friend WithEvents TextResultado As TextBox
    Friend WithEvents BGuardar As Button
    Friend WithEvents BEliminar As Button
    Friend WithEvents BSalir As Button

End Class
