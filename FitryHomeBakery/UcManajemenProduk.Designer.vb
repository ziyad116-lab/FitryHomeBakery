<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UcManajemenProduk
    Inherits System.Windows.Forms.UserControl

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private components As System.ComponentModel.IContainer
    Friend WithEvents txtCariProduk As TextBox
    Friend WithEvents cmbFilterKategori As ComboBox
    Friend WithEvents btnTambahProduk As Button
    Friend WithEvents pnlKartuDaftar As Panel
    Friend WithEvents lblDaftarProduk As Label
    Friend WithEvents lblKolomNama As Label
    Friend WithEvents lblKolomHarga As Label
    Friend WithEvents lblKolomStatus As Label
    Friend WithEvents pnlBarisProduk As FlowLayoutPanel

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.txtCariProduk = New System.Windows.Forms.TextBox()
        Me.cmbFilterKategori = New System.Windows.Forms.ComboBox()
        Me.btnTambahProduk = New System.Windows.Forms.Button()
        Me.pnlKartuDaftar = New System.Windows.Forms.Panel()
        Me.pnlBarisProduk = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblKolomNama = New System.Windows.Forms.Label()
        Me.lblKolomHarga = New System.Windows.Forms.Label()
        Me.lblKolomStatus = New System.Windows.Forms.Label()
        Me.lblDaftarProduk = New System.Windows.Forms.Label()
        Me.lblDeskripsiProduk = New System.Windows.Forms.Label()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.pnlKartuDaftar.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtCariProduk
        '
        Me.txtCariProduk.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCariProduk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCariProduk.BackColor = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.txtCariProduk.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.txtCariProduk.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtCariProduk.Location = New System.Drawing.Point(24, 64)
        Me.txtCariProduk.Name = "txtCariProduk"
        Me.txtCariProduk.Size = New System.Drawing.Size(626, 35)
        Me.txtCariProduk.TabIndex = 1
        '
        'cmbFilterKategori
        '
        Me.cmbFilterKategori.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbFilterKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterKategori.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbFilterKategori.BackColor = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.cmbFilterKategori.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.cmbFilterKategori.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cmbFilterKategori.FormattingEnabled = True
        Me.cmbFilterKategori.Items.AddRange(New Object() {"Semua Kategori", "Brownies", "Kue Bolu", "Jajanan Pasar", "Pastry", "Kue Kering", "Donat", "Asinan", "Pizza"})
        Me.cmbFilterKategori.Location = New System.Drawing.Point(662, 64)
        Me.cmbFilterKategori.Name = "cmbFilterKategori"
        Me.cmbFilterKategori.Size = New System.Drawing.Size(240, 38)
        Me.cmbFilterKategori.TabIndex = 2
        '
        'btnTambahProduk
        '
        Me.btnTambahProduk.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTambahProduk.BackColor = System.Drawing.Color.FromArgb(102, 134, 107)
        Me.btnTambahProduk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTambahProduk.FlatAppearance.BorderSize = 0
        Me.btnTambahProduk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(85, 116, 90)
        Me.btnTambahProduk.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(220, 232, 220)
        Me.btnTambahProduk.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambahProduk.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnTambahProduk.ForeColor = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.btnTambahProduk.Location = New System.Drawing.Point(914, 64)
        Me.btnTambahProduk.Name = "btnTambahProduk"
        Me.btnTambahProduk.Size = New System.Drawing.Size(200, 36)
        Me.btnTambahProduk.TabIndex = 3
        Me.btnTambahProduk.Text = "+ Tambah Produk"
        Me.btnTambahProduk.UseVisualStyleBackColor = False
        '
        'pnlKartuDaftar
        '
        Me.pnlKartuDaftar.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlKartuDaftar.BackColor = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.pnlKartuDaftar.Controls.Add(Me.pnlBarisProduk)
        Me.pnlKartuDaftar.Controls.Add(Me.lblKolomNama)
        Me.pnlKartuDaftar.Controls.Add(Me.lblKolomHarga)
        Me.pnlKartuDaftar.Controls.Add(Me.lblKolomStatus)
        Me.pnlKartuDaftar.Controls.Add(Me.lblDaftarProduk)
        Me.pnlKartuDaftar.Location = New System.Drawing.Point(24, 116)
        Me.pnlKartuDaftar.Name = "pnlKartuDaftar"
        Me.pnlKartuDaftar.Padding = New System.Windows.Forms.Padding(12)
        Me.pnlKartuDaftar.Size = New System.Drawing.Size(1090, 581)
        Me.pnlKartuDaftar.TabIndex = 4
        '
        'pnlBarisProduk
        '
        Me.pnlBarisProduk.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlBarisProduk.AutoScroll = True
        Me.pnlBarisProduk.BackColor = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.pnlBarisProduk.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.pnlBarisProduk.Location = New System.Drawing.Point(12, 91)
        Me.pnlBarisProduk.Name = "pnlBarisProduk"
        Me.pnlBarisProduk.Size = New System.Drawing.Size(1066, 478)
        Me.pnlBarisProduk.TabIndex = 4
        Me.pnlBarisProduk.WrapContents = False
        '
        'lblKolomNama
        '
        Me.lblKolomNama.AutoSize = True
        Me.lblKolomNama.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblKolomNama.ForeColor = System.Drawing.Color.FromArgb(118, 104, 95)
        Me.lblKolomNama.Location = New System.Drawing.Point(12, 59)
        Me.lblKolomNama.Name = "lblKolomNama"
        Me.lblKolomNama.Size = New System.Drawing.Size(141, 28)
        Me.lblKolomNama.TabIndex = 1
        Me.lblKolomNama.Text = "Nama Produk"
        '
        'lblKolomHarga
        '
        Me.lblKolomHarga.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblKolomHarga.AutoSize = True
        Me.lblKolomHarga.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblKolomHarga.ForeColor = System.Drawing.Color.FromArgb(118, 104, 95)
        Me.lblKolomHarga.Location = New System.Drawing.Point(542, 59)
        Me.lblKolomHarga.Name = "lblKolomHarga"
        Me.lblKolomHarga.Size = New System.Drawing.Size(69, 28)
        Me.lblKolomHarga.TabIndex = 2
        Me.lblKolomHarga.Text = "Harga"
        '
        'lblKolomStatus
        '
        Me.lblKolomStatus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblKolomStatus.AutoSize = True
        Me.lblKolomStatus.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblKolomStatus.ForeColor = System.Drawing.Color.FromArgb(118, 104, 95)
        Me.lblKolomStatus.Location = New System.Drawing.Point(1000, 59)
        Me.lblKolomStatus.Name = "lblKolomStatus"
        Me.lblKolomStatus.Size = New System.Drawing.Size(71, 28)
        Me.lblKolomStatus.TabIndex = 3
        Me.lblKolomStatus.Text = "Status"
        '
        'lblDaftarProduk
        '
        Me.lblDaftarProduk.AutoSize = True
        Me.lblDaftarProduk.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblDaftarProduk.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.lblDaftarProduk.Location = New System.Drawing.Point(12, 12)
        Me.lblDaftarProduk.Name = "lblDaftarProduk"
        Me.lblDaftarProduk.Size = New System.Drawing.Size(176, 32)
        Me.lblDaftarProduk.TabIndex = 0
        Me.lblDaftarProduk.Text = "Daftar Produk"
        '
        'lblDeskripsiProduk
        '
        Me.lblDeskripsiProduk.AutoSize = True
        Me.lblDeskripsiProduk.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblDeskripsiProduk.ForeColor = System.Drawing.Color.FromArgb(130, 119, 110)
        Me.lblDeskripsiProduk.Location = New System.Drawing.Point(24, 10)
        Me.lblDeskripsiProduk.Name = "lblDeskripsiProduk"
        Me.lblDeskripsiProduk.Size = New System.Drawing.Size(374, 30)
        Me.lblDeskripsiProduk.TabIndex = 1
        Me.lblDeskripsiProduk.Text = "Kelola daftar produk Fitry Homebakery."
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(247, 243, 237)
        Me.pnlHeader.Controls.Add(Me.lblDeskripsiProduk)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1138, 48)
        Me.pnlHeader.TabIndex = 0
        '
        'UcManajemenProduk
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit
        Me.AutoScroll = True
        Me.BackColor = System.Drawing.Color.FromArgb(247, 243, 237)
        Me.Controls.Add(Me.pnlKartuDaftar)
        Me.Controls.Add(Me.btnTambahProduk)
        Me.Controls.Add(Me.cmbFilterKategori)
        Me.Controls.Add(Me.txtCariProduk)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Name = "UcManajemenProduk"
        Me.Size = New System.Drawing.Size(1138, 721)
        Me.pnlKartuDaftar.ResumeLayout(False)
        Me.pnlKartuDaftar.PerformLayout()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblDeskripsiProduk As Label
    Friend WithEvents pnlHeader As Panel
End Class