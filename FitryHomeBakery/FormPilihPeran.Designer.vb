<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPilihPeran
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlBranding = New System.Windows.Forms.Panel()
        Me.picLogo = New System.Windows.Forms.PictureBox()
        Me.lblBrand = New System.Windows.Forms.Label()
        Me.pnlForm = New System.Windows.Forms.Panel()
        Me.lblPetunjuk = New System.Windows.Forms.Label()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.btnLanjutkan = New System.Windows.Forms.Button()
        Me.pnlBranding.SuspendLayout()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlForm.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlBranding
        '
        Me.pnlBranding.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(209, Byte), Integer))
        Me.pnlBranding.Controls.Add(Me.picLogo)
        Me.pnlBranding.Controls.Add(Me.lblBrand)
        Me.pnlBranding.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlBranding.Location = New System.Drawing.Point(0, 0)
        Me.pnlBranding.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.pnlBranding.Name = "pnlBranding"
        Me.pnlBranding.Size = New System.Drawing.Size(274, 461)
        Me.pnlBranding.TabIndex = 4
        '
        'picLogo
        '
        Me.picLogo.BackColor = System.Drawing.Color.Transparent
        Me.picLogo.Location = New System.Drawing.Point(52, 103)
        Me.picLogo.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Size = New System.Drawing.Size(167, 162)
        Me.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picLogo.TabIndex = 6
        Me.picLogo.TabStop = False
        '
        'lblBrand
        '
        Me.lblBrand.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblBrand.BackColor = System.Drawing.Color.Transparent
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 19.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblBrand.Location = New System.Drawing.Point(13, 207)
        Me.lblBrand.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(247, 27)
        Me.lblBrand.TabIndex = 0
        Me.lblBrand.Text = "FITRY HOMEBAKERY"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblBrand.Visible = False
        '
        'pnlForm
        '
        Me.pnlForm.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.pnlForm.Controls.Add(Me.lblPetunjuk)
        Me.pnlForm.Controls.Add(Me.lblJudul)
        Me.pnlForm.Controls.Add(Me.btnLanjutkan)
        Me.pnlForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlForm.Location = New System.Drawing.Point(274, 0)
        Me.pnlForm.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.pnlForm.Name = "pnlForm"
        Me.pnlForm.Size = New System.Drawing.Size(412, 461)
        Me.pnlForm.TabIndex = 5
        '
        'lblPetunjuk
        '
        Me.lblPetunjuk.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblPetunjuk.BackColor = System.Drawing.Color.Transparent
        Me.lblPetunjuk.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPetunjuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblPetunjuk.Location = New System.Drawing.Point(86, 100)
        Me.lblPetunjuk.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblPetunjuk.Name = "lblPetunjuk"
        Me.lblPetunjuk.Size = New System.Drawing.Size(240, 17)
        Me.lblPetunjuk.TabIndex = 1
        Me.lblPetunjuk.Text = "Pilih peran Anda untuk melanjutkan."
        Me.lblPetunjuk.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblJudul
        '
        Me.lblJudul.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblJudul.AutoSize = True
        Me.lblJudul.BackColor = System.Drawing.Color.Transparent
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblJudul.Location = New System.Drawing.Point(98, 67)
        Me.lblJudul.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(222, 37)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "Selamat Datang"
        '
        'btnLanjutkan
        '
        Me.btnLanjutkan.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnLanjutkan.BackColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(194, Byte), Integer))
        Me.btnLanjutkan.FlatAppearance.BorderSize = 0
        Me.btnLanjutkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLanjutkan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLanjutkan.Location = New System.Drawing.Point(86, 327)
        Me.btnLanjutkan.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnLanjutkan.Name = "btnLanjutkan"
        Me.btnLanjutkan.Size = New System.Drawing.Size(240, 30)
        Me.btnLanjutkan.TabIndex = 2
        Me.btnLanjutkan.Text = "LANJUTKAN"
        Me.btnLanjutkan.UseVisualStyleBackColor = False
        '
        'FormPilihPeran
        '
        Me.AcceptButton = Me.btnLanjutkan
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(686, 461)
        Me.Controls.Add(Me.pnlForm)
        Me.Controls.Add(Me.pnlBranding)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "FormPilihPeran"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Fitry Homebakery - Pilih Peran"
        Me.pnlBranding.ResumeLayout(False)
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlForm.ResumeLayout(False)
        Me.pnlForm.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlBranding As Panel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents lblBrand As Label
    Friend WithEvents pnlForm As Panel
    Friend WithEvents lblPetunjuk As Label
    Friend WithEvents lblJudul As Label
    Friend WithEvents btnLanjutkan As Button
End Class
