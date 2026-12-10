<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcPengaturanAkun
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        lblJudul = New Label()
        lblNama = New Label()
        lblUsername = New Label()
        txtNama = New TextBox()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        lblPassword = New Label()
        lblRole = New Label()
        cmbRole = New ComboBox()
        chkAktif = New CheckBox()
        btnSimpan = New Button()
        btnUbah = New Button()
        btnResetPass = New Button()
        btnBatal = New Button()
        dgvUsers = New DataGridView()
        CType(dgvUsers, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.ForeColor = Color.FromArgb(CByte(74), CByte(50), CByte(40))
        lblJudul.Location = New Point(20, 15)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(185, 30)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Pengaturan Akun"
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Location = New Point(20, 65)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(87, 15)
        lblNama.TabIndex = 1
        lblNama.Text = "Nama Lengkap"
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Location = New Point(300, 65)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(60, 15)
        lblUsername.TabIndex = 2
        lblUsername.Text = "Username"
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(20, 85)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(260, 23)
        txtNama.TabIndex = 3
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(300, 85)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(200, 23)
        txtUsername.TabIndex = 4
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(520, 85)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(200, 23)
        txtPassword.TabIndex = 5
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Location = New Point(520, 65)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(57, 15)
        lblPassword.TabIndex = 6
        lblPassword.Text = "Password"
        ' 
        ' lblRole
        ' 
        lblRole.AutoSize = True
        lblRole.Location = New Point(740, 65)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(30, 15)
        lblRole.TabIndex = 7
        lblRole.Text = "Role"
        ' 
        ' cmbRole
        ' 
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRole.FormattingEnabled = True
        cmbRole.Location = New Point(740, 85)
        cmbRole.Name = "cmbRole"
        cmbRole.Size = New Size(140, 23)
        cmbRole.TabIndex = 9
        ' 
        ' chkAktif
        ' 
        chkAktif.AutoSize = True
        chkAktif.Checked = True
        chkAktif.CheckState = CheckState.Checked
        chkAktif.Location = New Point(20, 125)
        chkAktif.Name = "chkAktif"
        chkAktif.Size = New Size(80, 19)
        chkAktif.TabIndex = 10
        chkAktif.Text = "Akun aktif"
        chkAktif.UseVisualStyleBackColor = True
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Location = New Point(20, 160)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(75, 23)
        btnSimpan.TabIndex = 11
        btnSimpan.Text = "Simpan (Tambah)"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' btnUbah
        ' 
        btnUbah.Location = New Point(101, 160)
        btnUbah.Name = "btnUbah"
        btnUbah.Size = New Size(75, 23)
        btnUbah.TabIndex = 12
        btnUbah.Text = "Ubah"
        btnUbah.UseVisualStyleBackColor = True
        ' 
        ' btnResetPass
        ' 
        btnResetPass.Location = New Point(182, 160)
        btnResetPass.Name = "btnResetPass"
        btnResetPass.Size = New Size(75, 23)
        btnResetPass.TabIndex = 13
        btnResetPass.Text = "Reset Password"
        btnResetPass.UseVisualStyleBackColor = True
        ' 
        ' btnBatal
        ' 
        btnBatal.Location = New Point(263, 160)
        btnBatal.Name = "btnBatal"
        btnBatal.Size = New Size(75, 23)
        btnBatal.TabIndex = 14
        btnBatal.Text = "Batal"
        btnBatal.UseVisualStyleBackColor = True
        ' 
        ' dgvUsers
        ' 
        dgvUsers.AllowUserToAddRows = False
        dgvUsers.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvUsers.BackgroundColor = Color.White
        dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvUsers.Location = New Point(20, 214)
        dgvUsers.MultiSelect = False
        dgvUsers.Name = "dgvUsers"
        dgvUsers.ReadOnly = True
        dgvUsers.RowHeadersVisible = False
        dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvUsers.Size = New Size(960, 360)
        dgvUsers.TabIndex = 15
        ' 
        ' UcPengaturanAkun
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(250), CByte(246), CByte(242))
        Controls.Add(dgvUsers)
        Controls.Add(btnBatal)
        Controls.Add(btnResetPass)
        Controls.Add(btnUbah)
        Controls.Add(btnSimpan)
        Controls.Add(chkAktif)
        Controls.Add(cmbRole)
        Controls.Add(lblRole)
        Controls.Add(lblPassword)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        Controls.Add(txtNama)
        Controls.Add(lblUsername)
        Controls.Add(lblNama)
        Controls.Add(lblJudul)
        Name = "UcPengaturanAkun"
        Size = New Size(1000, 600)
        CType(dgvUsers, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblNama As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents lblRole As Label
    Friend WithEvents cmbRole As ComboBox
    Friend WithEvents chkAktif As CheckBox
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnUbah As Button
    Friend WithEvents btnResetPass As Button
    Friend WithEvents btnBatal As Button
    Friend WithEvents dgvUsers As DataGridView

End Class
