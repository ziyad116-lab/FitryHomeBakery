<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmProduk
    Inherits System.Windows.Forms.Form

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private components As System.ComponentModel.IContainer
    Friend WithEvents pnlHeaderProduk As Panel
    Friend WithEvents lblJudulFormProduk As Label
    Friend WithEvents lblNamaProduk As Label
    Friend WithEvents txtNamaProduk As TextBox
    Friend WithEvents lblKategoriProduk As Label
    Friend WithEvents cmbKategoriProduk As ComboBox
    Friend WithEvents lblHargaProduk As Label
    Friend WithEvents txtHargaProduk As TextBox
    Friend WithEvents lblStatusProduk As Label
    Friend WithEvents cmbStatusProduk As ComboBox
    Friend WithEvents lblDeskripsiProduk As Label
    Friend WithEvents txtDeskripsiProduk As TextBox
    Friend WithEvents btnSimpanProduk As Button
    Friend WithEvents btnBatalProduk As Button

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlHeaderProduk = New Panel()
        lblJudulFormProduk = New Label()
        lblNamaProduk = New Label()
        txtNamaProduk = New TextBox()
        lblKategoriProduk = New Label()
        cmbKategoriProduk = New ComboBox()
        lblHargaProduk = New Label()
        txtHargaProduk = New TextBox()
        lblStatusProduk = New Label()
        cmbStatusProduk = New ComboBox()
        lblDeskripsiProduk = New Label()
        txtDeskripsiProduk = New TextBox()
        btnSimpanProduk = New Button()
        btnBatalProduk = New Button()
        pnlHeaderProduk.SuspendLayout()
        SuspendLayout()
        '
        ' pnlHeaderProduk
        '
        pnlHeaderProduk.BackColor = Color.FromArgb(233, 222, 209)
        pnlHeaderProduk.Controls.Add(lblJudulFormProduk)
        pnlHeaderProduk.Dock = DockStyle.Top
        pnlHeaderProduk.Location = New Point(0, 0)
        pnlHeaderProduk.Name = "pnlHeaderProduk"
        pnlHeaderProduk.Size = New Size(356, 60)
        pnlHeaderProduk.TabIndex = 14
        '
        ' lblJudulFormProduk
        '
        lblJudulFormProduk.AutoSize = True
        lblJudulFormProduk.Font = New Font("Segoe UI", 15.0F, FontStyle.Bold)
        lblJudulFormProduk.ForeColor = Color.FromArgb(81, 70, 62)
        lblJudulFormProduk.Location = New Point(24, 14)
        lblJudulFormProduk.Name = "lblJudulFormProduk"
        lblJudulFormProduk.Size = New Size(194, 41)
        lblJudulFormProduk.TabIndex = 0
        lblJudulFormProduk.Text = "Form Produk"
        '
        ' lblNamaProduk
        '
        lblNamaProduk.AutoSize = True
        lblNamaProduk.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblNamaProduk.ForeColor = Color.FromArgb(122, 104, 92)
        lblNamaProduk.Location = New Point(28, 76)
        lblNamaProduk.Name = "lblNamaProduk"
        lblNamaProduk.Size = New Size(128, 25)
        lblNamaProduk.TabIndex = 1
        lblNamaProduk.Text = "Nama Produk"
        '
        ' txtNamaProduk
        '
        txtNamaProduk.BackColor = Color.FromArgb(255, 252, 248)
        txtNamaProduk.BorderStyle = BorderStyle.FixedSingle
        txtNamaProduk.ForeColor = Color.FromArgb(81, 70, 62)
        txtNamaProduk.Location = New Point(28, 101)
        txtNamaProduk.MaxLength = 100
        txtNamaProduk.Name = "txtNamaProduk"
        txtNamaProduk.Size = New Size(300, 34)
        txtNamaProduk.TabIndex = 2
        '
        ' lblKategoriProduk
        '
        lblKategoriProduk.AutoSize = True
        lblKategoriProduk.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblKategoriProduk.ForeColor = Color.FromArgb(122, 104, 92)
        lblKategoriProduk.Location = New Point(28, 145)
        lblKategoriProduk.Name = "lblKategoriProduk"
        lblKategoriProduk.Size = New Size(151, 25)
        lblKategoriProduk.TabIndex = 3
        lblKategoriProduk.Text = "Kategori Produk"
        '
        ' cmbKategoriProduk
        '
        cmbKategoriProduk.BackColor = Color.FromArgb(255, 252, 248)
        cmbKategoriProduk.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKategoriProduk.FlatStyle = FlatStyle.Flat
        cmbKategoriProduk.ForeColor = Color.FromArgb(81, 70, 62)
        cmbKategoriProduk.FormattingEnabled = True
        cmbKategoriProduk.Location = New Point(28, 170)
        cmbKategoriProduk.Name = "cmbKategoriProduk"
        cmbKategoriProduk.Size = New Size(300, 36)
        cmbKategoriProduk.TabIndex = 4
        '
        ' lblHargaProduk
        '
        lblHargaProduk.AutoSize = True
        lblHargaProduk.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblHargaProduk.ForeColor = Color.FromArgb(122, 104, 92)
        lblHargaProduk.Location = New Point(28, 214)
        lblHargaProduk.Name = "lblHargaProduk"
        lblHargaProduk.Size = New Size(130, 25)
        lblHargaProduk.TabIndex = 5
        lblHargaProduk.Text = "Harga Produk"
        '
        ' txtHargaProduk
        '
        txtHargaProduk.BackColor = Color.FromArgb(255, 252, 248)
        txtHargaProduk.BorderStyle = BorderStyle.FixedSingle
        txtHargaProduk.ForeColor = Color.FromArgb(81, 70, 62)
        txtHargaProduk.Location = New Point(28, 239)
        txtHargaProduk.Name = "txtHargaProduk"
        txtHargaProduk.Size = New Size(300, 34)
        txtHargaProduk.TabIndex = 6
        '
        ' lblStatusProduk
        '
        lblStatusProduk.AutoSize = True
        lblStatusProduk.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblStatusProduk.ForeColor = Color.FromArgb(122, 104, 92)
        lblStatusProduk.Location = New Point(28, 283)
        lblStatusProduk.Name = "lblStatusProduk"
        lblStatusProduk.Size = New Size(131, 25)
        lblStatusProduk.TabIndex = 7
        lblStatusProduk.Text = "Status Produk"
        '
        ' cmbStatusProduk
        '
        cmbStatusProduk.BackColor = Color.FromArgb(255, 252, 248)
        cmbStatusProduk.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatusProduk.FlatStyle = FlatStyle.Flat
        cmbStatusProduk.ForeColor = Color.FromArgb(81, 70, 62)
        cmbStatusProduk.FormattingEnabled = True
        cmbStatusProduk.Items.AddRange(New Object() {"Tersedia", "Tidak Tersedia"})
        cmbStatusProduk.Location = New Point(28, 308)
        cmbStatusProduk.Name = "cmbStatusProduk"
        cmbStatusProduk.Size = New Size(300, 36)
        cmbStatusProduk.TabIndex = 8
        '
        ' lblDeskripsiProduk
        '
        lblDeskripsiProduk.AutoSize = True
        lblDeskripsiProduk.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblDeskripsiProduk.ForeColor = Color.FromArgb(122, 104, 92)
        lblDeskripsiProduk.Location = New Point(28, 352)
        lblDeskripsiProduk.Name = "lblDeskripsiProduk"
        lblDeskripsiProduk.Size = New Size(160, 25)
        lblDeskripsiProduk.TabIndex = 9
        lblDeskripsiProduk.Text = "Deskripsi Produk"
        '
        ' txtDeskripsiProduk
        '
        txtDeskripsiProduk.BackColor = Color.FromArgb(255, 252, 248)
        txtDeskripsiProduk.BorderStyle = BorderStyle.FixedSingle
        txtDeskripsiProduk.ForeColor = Color.FromArgb(81, 70, 62)
        txtDeskripsiProduk.Location = New Point(28, 377)
        txtDeskripsiProduk.MaxLength = 255
        txtDeskripsiProduk.Multiline = True
        txtDeskripsiProduk.Name = "txtDeskripsiProduk"
        txtDeskripsiProduk.ScrollBars = ScrollBars.Vertical
        txtDeskripsiProduk.Size = New Size(300, 90)
        txtDeskripsiProduk.TabIndex = 10
        '
        ' btnSimpanProduk
        '
        btnSimpanProduk.BackColor = Color.FromArgb(102, 134, 107)
        btnSimpanProduk.Cursor = Cursors.Hand
        btnSimpanProduk.FlatAppearance.BorderSize = 0
        btnSimpanProduk.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 232, 220)
        btnSimpanProduk.FlatAppearance.MouseOverBackColor = Color.FromArgb(85, 116, 90)
        btnSimpanProduk.FlatStyle = FlatStyle.Flat
        btnSimpanProduk.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnSimpanProduk.ForeColor = Color.White
        btnSimpanProduk.Location = New Point(158, 487)
        btnSimpanProduk.Name = "btnSimpanProduk"
        btnSimpanProduk.Size = New Size(170, 40)
        btnSimpanProduk.TabIndex = 11
        btnSimpanProduk.Text = "Simpan"
        btnSimpanProduk.UseVisualStyleBackColor = False
        '
        ' btnBatalProduk
        '
        btnBatalProduk.BackColor = Color.FromArgb(185, 111, 104)
        btnBatalProduk.Cursor = Cursors.Hand
        btnBatalProduk.FlatAppearance.BorderSize = 0
        btnBatalProduk.FlatAppearance.MouseDownBackColor = Color.FromArgb(240, 222, 219)
        btnBatalProduk.FlatAppearance.MouseOverBackColor = Color.FromArgb(164, 94, 88)
        btnBatalProduk.FlatStyle = FlatStyle.Flat
        btnBatalProduk.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnBatalProduk.ForeColor = Color.White
        btnBatalProduk.Location = New Point(48, 487)
        btnBatalProduk.Name = "btnBatalProduk"
        btnBatalProduk.Size = New Size(100, 40)
        btnBatalProduk.TabIndex = 12
        btnBatalProduk.Text = "Batal"
        btnBatalProduk.UseVisualStyleBackColor = False
        '
        ' FrmProduk
        '
        AutoScaleDimensions = New SizeF(11.0F, 28.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(247, 243, 237)
        ClientSize = New Size(356, 547)
        Controls.Add(btnBatalProduk)
        Controls.Add(btnSimpanProduk)
        Controls.Add(txtDeskripsiProduk)
        Controls.Add(lblDeskripsiProduk)
        Controls.Add(cmbStatusProduk)
        Controls.Add(lblStatusProduk)
        Controls.Add(txtHargaProduk)
        Controls.Add(lblHargaProduk)
        Controls.Add(cmbKategoriProduk)
        Controls.Add(lblKategoriProduk)
        Controls.Add(txtNamaProduk)
        Controls.Add(lblNamaProduk)
        Controls.Add(pnlHeaderProduk)
        Font = New Font("Segoe UI", 10.0F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FrmProduk"
        StartPosition = FormStartPosition.CenterParent
        Text = "Form Produk"
        pnlHeaderProduk.ResumeLayout(False)
        pnlHeaderProduk.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
End Class