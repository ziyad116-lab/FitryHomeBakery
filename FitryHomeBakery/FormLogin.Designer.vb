<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLogin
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
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.btnLogin = New System.Windows.Forms.Button()
        Me.pnlBranding = New System.Windows.Forms.Panel()
        Me.picLogo = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.pnlForm = New System.Windows.Forms.Panel()
        Me.lblPetunjukLogin = New System.Windows.Forms.Label()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.chkShowPass = New System.Windows.Forms.CheckBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lnkGantiPeran = New System.Windows.Forms.LinkLabel()
        Me.pnlBranding.SuspendLayout()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlForm.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtUsername
        '
        Me.txtUsername.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUsername.HideSelection = False
        Me.txtUsername.Location = New System.Drawing.Point(169, 233)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(280, 30)
        Me.txtUsername.TabIndex = 0
        '
        'txtPassword
        '
        Me.txtPassword.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPassword.Location = New System.Drawing.Point(169, 311)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(280, 30)
        Me.txtPassword.TabIndex = 1
        Me.txtPassword.UseSystemPasswordChar = True
        '
        'btnLogin
        '
        Me.btnLogin.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnLogin.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogin.FlatAppearance.BorderSize = 0
        Me.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogin.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnLogin.Location = New System.Drawing.Point(169, 409)
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Size = New System.Drawing.Size(280, 48)
        Me.btnLogin.TabIndex = 3
        Me.btnLogin.Text = "MASUK"
        Me.btnLogin.UseVisualStyleBackColor = False
        '
        'pnlBranding
        '
        Me.pnlBranding.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(209, Byte), Integer))
        Me.pnlBranding.Controls.Add(Me.picLogo)
        Me.pnlBranding.Controls.Add(Me.Label1)
        Me.pnlBranding.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlBranding.Location = New System.Drawing.Point(0, 0)
        Me.pnlBranding.Name = "pnlBranding"
        Me.pnlBranding.Size = New System.Drawing.Size(411, 600)
        Me.pnlBranding.TabIndex = 4
        '
        'picLogo
        '
        Me.picLogo.BackColor = System.Drawing.Color.Transparent
        Me.picLogo.Location = New System.Drawing.Point(78, 159)
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Size = New System.Drawing.Size(250, 250)
        Me.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picLogo.TabIndex = 6
        Me.picLogo.TabStop = False
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 19.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(20, 265)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(371, 42)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "FITRY HOMEBAKERY"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Label1.Visible = False
        '
        'pnlForm
        '
        Me.pnlForm.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.pnlForm.Controls.Add(Me.lnkGantiPeran)
        Me.pnlForm.Controls.Add(Me.lblPetunjukLogin)
        Me.pnlForm.Controls.Add(Me.lblPassword)
        Me.pnlForm.Controls.Add(Me.lblUsername)
        Me.pnlForm.Controls.Add(Me.chkShowPass)
        Me.pnlForm.Controls.Add(Me.Label4)
        Me.pnlForm.Controls.Add(Me.txtPassword)
        Me.pnlForm.Controls.Add(Me.btnLogin)
        Me.pnlForm.Controls.Add(Me.txtUsername)
        Me.pnlForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlForm.Location = New System.Drawing.Point(411, 0)
        Me.pnlForm.Name = "pnlForm"
        Me.pnlForm.Size = New System.Drawing.Size(618, 600)
        Me.pnlForm.TabIndex = 5
        '
        'lblPetunjukLogin
        '
        Me.lblPetunjukLogin.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblPetunjukLogin.BackColor = System.Drawing.Color.Transparent
        Me.lblPetunjukLogin.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPetunjukLogin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblPetunjukLogin.Location = New System.Drawing.Point(169, 159)
        Me.lblPetunjukLogin.Name = "lblPetunjukLogin"
        Me.lblPetunjukLogin.Size = New System.Drawing.Size(280, 26)
        Me.lblPetunjukLogin.TabIndex = 6
        Me.lblPetunjukLogin.Text = "Masuk untuk mengelola pesanan dan data toko."
        Me.lblPetunjukLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblPassword
        '
        Me.lblPassword.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblPassword.AutoSize = True
        Me.lblPassword.BackColor = System.Drawing.Color.Transparent
        Me.lblPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblPassword.Location = New System.Drawing.Point(169, 286)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(101, 28)
        Me.lblPassword.TabIndex = 5
        Me.lblPassword.Text = "Password"
        '
        'lblUsername
        '
        Me.lblUsername.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblUsername.AutoSize = True
        Me.lblUsername.BackColor = System.Drawing.Color.Transparent
        Me.lblUsername.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUsername.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblUsername.Location = New System.Drawing.Point(169, 208)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(106, 28)
        Me.lblUsername.TabIndex = 4
        Me.lblUsername.Text = "Username"
        '
        'chkShowPass
        '
        Me.chkShowPass.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.chkShowPass.AutoSize = True
        Me.chkShowPass.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.chkShowPass.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkShowPass.ForeColor = System.Drawing.Color.FromArgb(CType(CType(122, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.chkShowPass.Location = New System.Drawing.Point(169, 362)
        Me.chkShowPass.Name = "chkShowPass"
        Me.chkShowPass.Size = New System.Drawing.Size(208, 29)
        Me.chkShowPass.TabIndex = 2
        Me.chkShowPass.Text = "Tampilkan password"
        Me.chkShowPass.UseVisualStyleBackColor = False
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(191, 117)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(325, 54)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "Selamat Datang"
        '
        'lnkGantiPeran
        '
        Me.lnkGantiPeran.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lnkGantiPeran.AutoSize = True
        Me.lnkGantiPeran.BackColor = System.Drawing.Color.Transparent
        Me.lnkGantiPeran.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lnkGantiPeran.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lnkGantiPeran.Location = New System.Drawing.Point(250, 475)
        Me.lnkGantiPeran.Name = "lnkGantiPeran"
        Me.lnkGantiPeran.Size = New System.Drawing.Size(120, 25)
        Me.lnkGantiPeran.TabIndex = 4
        Me.lnkGantiPeran.TabStop = True
        Me.lnkGantiPeran.Text = "Ganti peran"
        '
        'FormLogin
        '
        Me.AcceptButton = Me.btnLogin
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1029, 600)
        Me.Controls.Add(Me.pnlForm)
        Me.Controls.Add(Me.pnlBranding)
        Me.Name = "FormLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Fitry Homebakery - Login"
        Me.pnlBranding.ResumeLayout(False)
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlForm.ResumeLayout(False)
        Me.pnlForm.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents pnlBranding As Panel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents pnlForm As Panel
    Friend WithEvents chkShowPass As CheckBox
    Friend WithEvents Label4 As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents lblPetunjukLogin As Label
    Friend WithEvents lnkGantiPeran As LinkLabel
End Class