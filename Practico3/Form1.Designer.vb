<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form2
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
        LNyA = New Label()
        LDni = New Label()
        LNombre = New Label()
        LApellido = New Label()
        LModificar = New Label()
        BGuardar = New Button()
        BEliminar = New Button()
        TApellido = New TextBox()
        TDni = New TextBox()
        TNombre = New TextBox()
        Panel1 = New Panel()
        CBMastercard = New CheckBox()
        CBVisa = New CheckBox()
        CBNaranja = New CheckBox()
        RBMujer = New RadioButton()
        RBVaron = New RadioButton()
        PictureBox1 = New PictureBox()
        BSalir = New Button()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' LNyA
        ' 
        LNyA.AutoSize = True
        LNyA.Location = New Point(26, 15)
        LNyA.Name = "LNyA"
        LNyA.Size = New Size(139, 20)
        LNyA.TabIndex = 0
        LNyA.Text = "Nombre y Apellido:"
        ' 
        ' LDni
        ' 
        LDni.AutoSize = True
        LDni.Location = New Point(80, 57)
        LDni.Name = "LDni"
        LDni.Size = New Size(38, 20)
        LDni.TabIndex = 1
        LDni.Text = "DNI:"
        ' 
        ' LNombre
        ' 
        LNombre.AutoSize = True
        LNombre.Location = New Point(66, 114)
        LNombre.Name = "LNombre"
        LNombre.Size = New Size(67, 20)
        LNombre.TabIndex = 2
        LNombre.Text = "Nombre:"
        ' 
        ' LApellido
        ' 
        LApellido.AutoSize = True
        LApellido.Location = New Point(66, 179)
        LApellido.Name = "LApellido"
        LApellido.Size = New Size(69, 20)
        LApellido.TabIndex = 3
        LApellido.Text = "Apellido:"
        ' 
        ' LModificar
        ' 
        LModificar.AutoSize = True
        LModificar.BackColor = Color.FromArgb(CByte(192), CByte(0), CByte(0))
        LModificar.BorderStyle = BorderStyle.Fixed3D
        LModificar.ForeColor = Color.Black
        LModificar.Location = New Point(215, 15)
        LModificar.Name = "LModificar"
        LModificar.Size = New Size(75, 22)
        LModificar.TabIndex = 4
        LModificar.Text = "Modificar"
        ' 
        ' BGuardar
        ' 
        BGuardar.Image = Imagenes.aceptarIcono
        BGuardar.ImageAlign = ContentAlignment.MiddleRight
        BGuardar.Location = New Point(318, 570)
        BGuardar.Name = "BGuardar"
        BGuardar.RightToLeft = RightToLeft.Yes
        BGuardar.Size = New Size(105, 53)
        BGuardar.TabIndex = 5
        BGuardar.Text = "Guardar"
        BGuardar.TextImageRelation = TextImageRelation.ImageBeforeText
        BGuardar.UseVisualStyleBackColor = True
        ' 
        ' BEliminar
        ' 
        BEliminar.Image = Imagenes.eliminarIcono
        BEliminar.ImageAlign = ContentAlignment.MiddleRight
        BEliminar.Location = New Point(477, 570)
        BEliminar.Name = "BEliminar"
        BEliminar.Size = New Size(119, 53)
        BEliminar.TabIndex = 6
        BEliminar.Text = "Eliminar"
        BEliminar.TextAlign = ContentAlignment.MiddleLeft
        BEliminar.UseVisualStyleBackColor = True
        ' 
        ' TApellido
        ' 
        TApellido.Location = New Point(154, 176)
        TApellido.Name = "TApellido"
        TApellido.Size = New Size(125, 27)
        TApellido.TabIndex = 7
        ' 
        ' TDni
        ' 
        TDni.Location = New Point(154, 54)
        TDni.Name = "TDni"
        TDni.Size = New Size(125, 27)
        TDni.TabIndex = 8
        ' 
        ' TNombre
        ' 
        TNombre.Location = New Point(154, 111)
        TNombre.Name = "TNombre"
        TNombre.Size = New Size(125, 27)
        TNombre.TabIndex = 9
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Lavender
        Panel1.Controls.Add(CBMastercard)
        Panel1.Controls.Add(CBVisa)
        Panel1.Controls.Add(CBNaranja)
        Panel1.Controls.Add(TApellido)
        Panel1.Controls.Add(LDni)
        Panel1.Controls.Add(LNombre)
        Panel1.Controls.Add(LApellido)
        Panel1.Controls.Add(TNombre)
        Panel1.Controls.Add(LNyA)
        Panel1.Controls.Add(TDni)
        Panel1.Controls.Add(LModificar)
        Panel1.Location = New Point(24, 96)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(360, 360)
        Panel1.TabIndex = 10
        ' 
        ' CBMastercard
        ' 
        CBMastercard.AutoSize = True
        CBMastercard.Location = New Point(28, 284)
        CBMastercard.Name = "CBMastercard"
        CBMastercard.Size = New Size(107, 24)
        CBMastercard.TabIndex = 16
        CBMastercard.Text = "MasterCard"
        CBMastercard.UseVisualStyleBackColor = True
        ' 
        ' CBVisa
        ' 
        CBVisa.AutoSize = True
        CBVisa.Location = New Point(40, 254)
        CBVisa.Name = "CBVisa"
        CBVisa.Size = New Size(58, 24)
        CBVisa.TabIndex = 15
        CBVisa.Text = "Visa"
        CBVisa.UseVisualStyleBackColor = True
        ' 
        ' CBNaranja
        ' 
        CBNaranja.AutoSize = True
        CBNaranja.Location = New Point(40, 224)
        CBNaranja.Name = "CBNaranja"
        CBNaranja.Size = New Size(83, 24)
        CBNaranja.TabIndex = 14
        CBNaranja.Text = "Naranja"
        CBNaranja.UseVisualStyleBackColor = True
        ' 
        ' RBMujer
        ' 
        RBMujer.AutoSize = True
        RBMujer.Location = New Point(448, 379)
        RBMujer.Name = "RBMujer"
        RBMujer.Size = New Size(68, 24)
        RBMujer.TabIndex = 13
        RBMujer.Text = "Mujer"
        RBMujer.UseVisualStyleBackColor = True
        ' 
        ' RBVaron
        ' 
        RBVaron.AutoSize = True
        RBVaron.CheckAlign = ContentAlignment.MiddleRight
        RBVaron.Checked = True
        RBVaron.Location = New Point(550, 379)
        RBVaron.Name = "RBVaron"
        RBVaron.Size = New Size(68, 24)
        RBVaron.TabIndex = 12
        RBVaron.TabStop = True
        RBVaron.Text = "Varon"
        RBVaron.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.LightGray
        PictureBox1.Location = New Point(413, 96)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(235, 233)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 11
        PictureBox1.TabStop = False
        ' 
        ' BSalir
        ' 
        BSalir.Image = Imagenes.salidaIcono
        BSalir.ImageAlign = ContentAlignment.MiddleRight
        BSalir.Location = New Point(12, 589)
        BSalir.Name = "BSalir"
        BSalir.Size = New Size(110, 53)
        BSalir.TabIndex = 14
        BSalir.Text = "Salir"
        BSalir.UseVisualStyleBackColor = True
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(716, 654)
        Controls.Add(BSalir)
        Controls.Add(Panel1)
        Controls.Add(BEliminar)
        Controls.Add(BGuardar)
        Controls.Add(PictureBox1)
        Controls.Add(RBMujer)
        Controls.Add(RBVaron)
        Name = "Form2"
        Text = "Pequeño Formulario"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LNyA As Label
    Friend WithEvents LDni As Label
    Friend WithEvents LNombre As Label
    Friend WithEvents LApellido As Label
    Friend WithEvents LModificar As Label
    Friend WithEvents BGuardar As Button
    Friend WithEvents BEliminar As Button
    Friend WithEvents TApellido As TextBox
    Friend WithEvents TDni As TextBox
    Friend WithEvents TNombre As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents RBMujer As RadioButton
    Friend WithEvents RBVaron As RadioButton
    Friend WithEvents CBNaranja As CheckBox
    Friend WithEvents CBVisa As CheckBox
    Friend WithEvents CBMastercard As CheckBox
    Friend WithEvents BSalir As Button

End Class
