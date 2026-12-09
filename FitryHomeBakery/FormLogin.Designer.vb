<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormLogin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        btnLogin = New Button()
        pnlBranding = New Panel()
        Label2 = New Label()
        Label1 = New Label()
        pnlForm = New Panel()
        chkShowPass = New CheckBox()
        Label4 = New Label()
        pnlBranding.SuspendLayout()
        pnlForm.SuspendLayout()
        SuspendLayout()
        ' 
        ' txtUsername
        ' 
        txtUsername.Anchor = AnchorStyles.None
        txtUsername.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUsername.HideSelection = False
        txtUsername.Location = New Point(65, 106)
        txtUsername.Name = "txtUsername"
        txtUsername.PlaceholderText = "Username"
        txtUsername.Size = New Size(256, 27)
        txtUsername.TabIndex = 0
        ' 
        ' txtPassword
        ' 
        txtPassword.Anchor = AnchorStyles.None
        txtPassword.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPassword.Location = New Point(65, 150)
        txtPassword.Name = "txtPassword"
        txtPassword.PlaceholderText = "Password"
        txtPassword.Size = New Size(256, 27)
        txtPassword.TabIndex = 1
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' btnLogin
        ' 
        btnLogin.Anchor = AnchorStyles.None
        btnLogin.BackColor = Color.FromArgb(CByte(207), CByte(104), CByte(17))
        btnLogin.Cursor = Cursors.Hand
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(71, 233)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(256, 35)
        btnLogin.TabIndex = 3
        btnLogin.Text = "MASUK"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' pnlBranding
        ' 
        pnlBranding.BackColor = Color.FromArgb(CByte(207), CByte(104), CByte(17))
        pnlBranding.Controls.Add(Label2)
        pnlBranding.Controls.Add(Label1)
        pnlBranding.Dock = DockStyle.Left
        pnlBranding.Location = New Point(0, 0)
        pnlBranding.Name = "pnlBranding"
        pnlBranding.Size = New Size(320, 450)
        pnlBranding.TabIndex = 4
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(250), CByte(246), CByte(242))
        Label2.Location = New Point(48, 92)
        Label2.Name = "Label2"
        Label2.Size = New Size(207, 17)
        Label2.TabIndex = 5
        Label2.Text = "Sistem Manajemen Pesanan & Kasir"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(40, 40)
        Label1.Name = "Label1"
        Label1.Size = New Size(219, 30)
        Label1.TabIndex = 0
        Label1.Text = "FITRY HOMEBAKERY"
        ' 
        ' pnlForm
        ' 
        pnlForm.BackColor = Color.FromArgb(CByte(250), CByte(246), CByte(242))
        pnlForm.Controls.Add(chkShowPass)
        pnlForm.Controls.Add(Label4)
        pnlForm.Controls.Add(txtPassword)
        pnlForm.Controls.Add(btnLogin)
        pnlForm.Controls.Add(txtUsername)
        pnlForm.Dock = DockStyle.Fill
        pnlForm.Location = New Point(320, 0)
        pnlForm.Name = "pnlForm"
        pnlForm.Size = New Size(480, 450)
        pnlForm.TabIndex = 5
        ' 
        ' chkShowPass
        ' 
        chkShowPass.Anchor = AnchorStyles.None
        chkShowPass.AutoSize = True
        chkShowPass.ForeColor = Color.DimGray
        chkShowPass.Location = New Point(71, 197)
        chkShowPass.Name = "chkShowPass"
        chkShowPass.Size = New Size(133, 19)
        chkShowPass.TabIndex = 2
        chkShowPass.Text = "Tampilkan password"
        chkShowPass.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.None
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        Label4.Location = New Point(117, 45)
        Label4.Name = "Label4"
        Label4.Size = New Size(152, 25)
        Label4.TabIndex = 1
        Label4.Text = "Selamat Datang"
        ' 
        ' FormLogin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(pnlForm)
        Controls.Add(pnlBranding)
        Name = "FormLogin"
        Text = "FormLogin"
        pnlBranding.ResumeLayout(False)
        pnlBranding.PerformLayout()
        pnlForm.ResumeLayout(False)
        pnlForm.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents pnlBranding As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents pnlForm As Panel
    Friend WithEvents chkShowPass As CheckBox
    Friend WithEvents Label4 As Label
End Class
