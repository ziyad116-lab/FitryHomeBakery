<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormMain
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
        Dim lblDeskripsiPesananMendatang As System.Windows.Forms.Label
        Dim lblDeskripsiRingkasanPenjualan As System.Windows.Forms.Label
        Dim lblDeskripsiProdukTerlaris As System.Windows.Forms.Label
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle22 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle19 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle20 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle21 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle23 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle24 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle32 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle25 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle26 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle27 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle28 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle29 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle30 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle31 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.btnPengaturanAkun = New System.Windows.Forms.Button()
        Me.btnMenuPesanan = New System.Windows.Forms.Button()
        Me.btnLaporan = New System.Windows.Forms.Button()
        Me.btnPembayaran = New System.Windows.Forms.Button()
        Me.btnDataProduk = New System.Windows.Forms.Button()
        Me.btnCustomPesanan = New System.Windows.Forms.Button()
        Me.btnDataPesanan = New System.Windows.Forms.Button()
        Me.btnTambahPesanan = New System.Windows.Forms.Button()
        Me.btnBeranda = New System.Windows.Forms.Button()
        Me.lblNamaUsaha = New System.Windows.Forms.Label()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblJudulHalaman = New System.Windows.Forms.Label()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.pnlProdukTerlaris = New System.Windows.Forms.Panel()
        Me.lblBelumAdaProduk = New System.Windows.Forms.Label()
        Me.dgvProdukTerlaris = New System.Windows.Forms.DataGridView()
        Me.No = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NamaProduk = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.JumlahTerjual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lblJudulProdukTerlaris = New System.Windows.Forms.Label()
        Me.pnlRingkasanPenjualan = New System.Windows.Forms.Panel()
        Me.pnlGrafikPenjualan = New System.Windows.Forms.Panel()
        Me.lblKeteranganGrafik = New System.Windows.Forms.Label()
        Me.pnlBatangPenjualan4 = New System.Windows.Forms.Panel()
        Me.pnlBatangPenjualan3 = New System.Windows.Forms.Panel()
        Me.pnlBatangPenjualan2 = New System.Windows.Forms.Panel()
        Me.pnlBatangPenjualan1 = New System.Windows.Forms.Panel()
        Me.lblJudulGrafikPenjualan = New System.Windows.Forms.Label()
        Me.cmbPeriodePenjualan = New System.Windows.Forms.ComboBox()
        Me.lblPeriodePenjualan = New System.Windows.Forms.Label()
        Me.lblNominalPenjualan = New System.Windows.Forms.Label()
        Me.lblTotalPenjualan = New System.Windows.Forms.Label()
        Me.lblJudulRingkasanPenjualan = New System.Windows.Forms.Label()
        Me.pnlPesananMendatang = New System.Windows.Forms.Panel()
        Me.lblBelumAdaPesanan = New System.Windows.Forms.Label()
        Me.dgvPesananMendatang = New System.Windows.Forms.DataGridView()
        Me.NoPesanan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NamaPelanggan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Produk = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Jumlah = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TanggalAmbil = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.JamAmbil = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StatusPesanan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lblJudulPesananMendatang = New System.Windows.Forms.Label()
        Me.tlpKartuRingkasan = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlBelumLunas = New System.Windows.Forms.Panel()
        Me.lblKeteranganBelumLunas = New System.Windows.Forms.Label()
        Me.lblNamaBelumLunas = New System.Windows.Forms.Label()
        Me.lblAngkaBelumLunas = New System.Windows.Forms.Label()
        Me.pnlBelumSelesai = New System.Windows.Forms.Panel()
        Me.lblKeteranganBelumSelesai = New System.Windows.Forms.Label()
        Me.lblNamaBelumSelesai = New System.Windows.Forms.Label()
        Me.lblAngkaBelumSelesai = New System.Windows.Forms.Label()
        Me.pnlPesananBesok = New System.Windows.Forms.Panel()
        Me.lblKeteranganPesananBesok = New System.Windows.Forms.Label()
        Me.lblNamaPesananBesok = New System.Windows.Forms.Label()
        Me.lblAngkaPesananBesok = New System.Windows.Forms.Label()
        Me.pnlPesananHariIni = New System.Windows.Forms.Panel()
        Me.lblKeteranganPesananHariIni = New System.Windows.Forms.Label()
        Me.lblNamaPesananHariIni = New System.Windows.Forms.Label()
        Me.lblAngkaPesananHariIni = New System.Windows.Forms.Label()
        Me.flpKartuRingkasan = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblRingkasanAktivitas = New System.Windows.Forms.Label()
        Me.pnlBannerBeranda = New System.Windows.Forms.Panel()
        Me.lblDeskripsiDashboard = New System.Windows.Forms.Label()
        lblDeskripsiPesananMendatang = New System.Windows.Forms.Label()
        lblDeskripsiRingkasanPenjualan = New System.Windows.Forms.Label()
        lblDeskripsiProdukTerlaris = New System.Windows.Forms.Label()
        Me.pnlSidebar.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.pnlContent.SuspendLayout()
        Me.pnlProdukTerlaris.SuspendLayout()
        CType(Me.dgvProdukTerlaris, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlRingkasanPenjualan.SuspendLayout()
        Me.pnlGrafikPenjualan.SuspendLayout()
        Me.pnlPesananMendatang.SuspendLayout()
        CType(Me.dgvPesananMendatang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tlpKartuRingkasan.SuspendLayout()
        Me.pnlBelumLunas.SuspendLayout()
        Me.pnlBelumSelesai.SuspendLayout()
        Me.pnlPesananBesok.SuspendLayout()
        Me.pnlPesananHariIni.SuspendLayout()
        Me.pnlBannerBeranda.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblDeskripsiPesananMendatang
        '
        lblDeskripsiPesananMendatang.AutoSize = True
        lblDeskripsiPesananMendatang.BackColor = System.Drawing.Color.Transparent
        lblDeskripsiPesananMendatang.Dock = System.Windows.Forms.DockStyle.Top
        lblDeskripsiPesananMendatang.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        lblDeskripsiPesananMendatang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(117, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(101, Byte), Integer))
        lblDeskripsiPesananMendatang.Location = New System.Drawing.Point(15, 47)
        lblDeskripsiPesananMendatang.Name = "lblDeskripsiPesananMendatang"
        lblDeskripsiPesananMendatang.Size = New System.Drawing.Size(510, 25)
        lblDeskripsiPesananMendatang.TabIndex = 1
        lblDeskripsiPesananMendatang.Text = "Pesanan yang perlu dipantau berdasarkan jadwal pengambilan."
        '
        'lblDeskripsiRingkasanPenjualan
        '
        lblDeskripsiRingkasanPenjualan.AutoSize = True
        lblDeskripsiRingkasanPenjualan.BackColor = System.Drawing.Color.Transparent
        lblDeskripsiRingkasanPenjualan.Dock = System.Windows.Forms.DockStyle.Top
        lblDeskripsiRingkasanPenjualan.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        lblDeskripsiRingkasanPenjualan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(117, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(101, Byte), Integer))
        lblDeskripsiRingkasanPenjualan.Location = New System.Drawing.Point(15, 47)
        lblDeskripsiRingkasanPenjualan.Name = "lblDeskripsiRingkasanPenjualan"
        lblDeskripsiRingkasanPenjualan.Size = New System.Drawing.Size(337, 25)
        lblDeskripsiRingkasanPenjualan.TabIndex = 1
        lblDeskripsiRingkasanPenjualan.Text = "Pantau total penjualan Fitry Homebakery."
        '
        'lblDeskripsiProdukTerlaris
        '
        lblDeskripsiProdukTerlaris.AutoSize = True
        lblDeskripsiProdukTerlaris.BackColor = System.Drawing.Color.Transparent
        lblDeskripsiProdukTerlaris.Dock = System.Windows.Forms.DockStyle.Top
        lblDeskripsiProdukTerlaris.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        lblDeskripsiProdukTerlaris.ForeColor = System.Drawing.Color.FromArgb(CType(CType(117, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(101, Byte), Integer))
        lblDeskripsiProdukTerlaris.Location = New System.Drawing.Point(15, 47)
        lblDeskripsiProdukTerlaris.Name = "lblDeskripsiProdukTerlaris"
        lblDeskripsiProdukTerlaris.Size = New System.Drawing.Size(405, 25)
        lblDeskripsiProdukTerlaris.TabIndex = 1
        lblDeskripsiProdukTerlaris.Text = "Daftar produk dengan jumlah pesanan terbanyak."
        '
        'pnlSidebar
        '
        Me.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(209, Byte), Integer))
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlSidebar.Controls.Add(Me.btnPengaturanAkun)
        Me.pnlSidebar.Controls.Add(Me.btnMenuPesanan)
        Me.pnlSidebar.Controls.Add(Me.btnLaporan)
        Me.pnlSidebar.Controls.Add(Me.btnPembayaran)
        Me.pnlSidebar.Controls.Add(Me.btnDataProduk)
        Me.pnlSidebar.Controls.Add(Me.btnCustomPesanan)
        Me.pnlSidebar.Controls.Add(Me.btnDataPesanan)
        Me.pnlSidebar.Controls.Add(Me.btnTambahPesanan)
        Me.pnlSidebar.Controls.Add(Me.btnBeranda)
        Me.pnlSidebar.Controls.Add(Me.lblNamaUsaha)
        Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 0)
        Me.pnlSidebar.MinimumSize = New System.Drawing.Size(220, 0)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New System.Drawing.Size(240, 682)
        Me.pnlSidebar.TabIndex = 0
        '
        'btnLogout
        '
        Me.btnLogout.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(CType(CType(185, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(164, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(88, Byte), Integer))
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogout.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnLogout.Location = New System.Drawing.Point(16, 628)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Padding = New System.Windows.Forms.Padding(12, 0, 0, 0)
        Me.btnLogout.Size = New System.Drawing.Size(210, 45)
        Me.btnLogout.TabIndex = 11
        Me.btnLogout.Text = "↪  Logout"
        Me.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'btnPengaturanAkun
        '
        Me.btnPengaturanAkun.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(209, Byte), Integer))
        Me.btnPengaturanAkun.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPengaturanAkun.FlatAppearance.BorderSize = 0
        Me.btnPengaturanAkun.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnPengaturanAkun.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPengaturanAkun.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPengaturanAkun.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnPengaturanAkun.Location = New System.Drawing.Point(16, 339)
        Me.btnPengaturanAkun.Name = "btnPengaturanAkun"
        Me.btnPengaturanAkun.Size = New System.Drawing.Size(210, 45)
        Me.btnPengaturanAkun.TabIndex = 10
        Me.btnPengaturanAkun.Text = "Pengaturan Akun"
        Me.btnPengaturanAkun.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPengaturanAkun.UseVisualStyleBackColor = False
        '
        'btnMenuPesanan
        '
        Me.btnMenuPesanan.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(209, Byte), Integer))
        Me.btnMenuPesanan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuPesanan.FlatAppearance.BorderSize = 0
        Me.btnMenuPesanan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnMenuPesanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuPesanan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMenuPesanan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnMenuPesanan.Location = New System.Drawing.Point(16, 121)
        Me.btnMenuPesanan.Name = "btnMenuPesanan"
        Me.btnMenuPesanan.Size = New System.Drawing.Size(210, 45)
        Me.btnMenuPesanan.TabIndex = 8
        Me.btnMenuPesanan.Text = "Pesanan   ▼"
        Me.btnMenuPesanan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuPesanan.UseVisualStyleBackColor = False
        '
        'btnLaporan
        '
        Me.btnLaporan.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(209, Byte), Integer))
        Me.btnLaporan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLaporan.FlatAppearance.BorderSize = 0
        Me.btnLaporan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnLaporan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLaporan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLaporan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnLaporan.Location = New System.Drawing.Point(16, 275)
        Me.btnLaporan.Name = "btnLaporan"
        Me.btnLaporan.Size = New System.Drawing.Size(210, 45)
        Me.btnLaporan.TabIndex = 9
        Me.btnLaporan.Text = "Laporan"
        Me.btnLaporan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLaporan.UseVisualStyleBackColor = False
        '
        'btnPembayaran
        '
        Me.btnPembayaran.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(209, Byte), Integer))
        Me.btnPembayaran.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPembayaran.FlatAppearance.BorderSize = 0
        Me.btnPembayaran.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnPembayaran.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPembayaran.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPembayaran.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnPembayaran.Location = New System.Drawing.Point(16, 223)
        Me.btnPembayaran.Name = "btnPembayaran"
        Me.btnPembayaran.Size = New System.Drawing.Size(210, 45)
        Me.btnPembayaran.TabIndex = 6
        Me.btnPembayaran.Text = "Pelunasan"
        Me.btnPembayaran.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPembayaran.UseVisualStyleBackColor = False
        '
        'btnDataProduk
        '
        Me.btnDataProduk.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(209, Byte), Integer))
        Me.btnDataProduk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDataProduk.FlatAppearance.BorderSize = 0
        Me.btnDataProduk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnDataProduk.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDataProduk.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDataProduk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnDataProduk.Location = New System.Drawing.Point(16, 172)
        Me.btnDataProduk.Name = "btnDataProduk"
        Me.btnDataProduk.Size = New System.Drawing.Size(210, 45)
        Me.btnDataProduk.TabIndex = 5
        Me.btnDataProduk.Text = "Manajemen Produk"
        Me.btnDataProduk.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDataProduk.UseVisualStyleBackColor = False
        '
        'btnCustomPesanan
        '
        Me.btnCustomPesanan.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnCustomPesanan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCustomPesanan.FlatAppearance.BorderSize = 0
        Me.btnCustomPesanan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnCustomPesanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCustomPesanan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCustomPesanan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnCustomPesanan.Location = New System.Drawing.Point(16, 223)
        Me.btnCustomPesanan.Name = "btnCustomPesanan"
        Me.btnCustomPesanan.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnCustomPesanan.Size = New System.Drawing.Size(210, 45)
        Me.btnCustomPesanan.TabIndex = 4
        Me.btnCustomPesanan.Text = "Custom Pesanan"
        Me.btnCustomPesanan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCustomPesanan.UseVisualStyleBackColor = False
        Me.btnCustomPesanan.Visible = False
        '
        'btnDataPesanan
        '
        Me.btnDataPesanan.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnDataPesanan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDataPesanan.FlatAppearance.BorderSize = 0
        Me.btnDataPesanan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnDataPesanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDataPesanan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDataPesanan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnDataPesanan.Location = New System.Drawing.Point(16, 172)
        Me.btnDataPesanan.Name = "btnDataPesanan"
        Me.btnDataPesanan.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnDataPesanan.Size = New System.Drawing.Size(210, 45)
        Me.btnDataPesanan.TabIndex = 3
        Me.btnDataPesanan.Text = "Data Pesanan"
        Me.btnDataPesanan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDataPesanan.UseVisualStyleBackColor = False
        Me.btnDataPesanan.Visible = False
        '
        'btnTambahPesanan
        '
        Me.btnTambahPesanan.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.btnTambahPesanan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTambahPesanan.FlatAppearance.BorderSize = 0
        Me.btnTambahPesanan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnTambahPesanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambahPesanan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTambahPesanan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnTambahPesanan.Location = New System.Drawing.Point(16, 121)
        Me.btnTambahPesanan.Name = "btnTambahPesanan"
        Me.btnTambahPesanan.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnTambahPesanan.Size = New System.Drawing.Size(210, 45)
        Me.btnTambahPesanan.TabIndex = 2
        Me.btnTambahPesanan.Text = "Tambah Pesanan"
        Me.btnTambahPesanan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTambahPesanan.UseVisualStyleBackColor = False
        Me.btnTambahPesanan.Visible = False
        '
        'btnBeranda
        '
        Me.btnBeranda.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.btnBeranda.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBeranda.FlatAppearance.BorderSize = 0
        Me.btnBeranda.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(174, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(88, Byte), Integer))
        Me.btnBeranda.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBeranda.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBeranda.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnBeranda.Location = New System.Drawing.Point(16, 70)
        Me.btnBeranda.Name = "btnBeranda"
        Me.btnBeranda.Size = New System.Drawing.Size(210, 45)
        Me.btnBeranda.TabIndex = 1
        Me.btnBeranda.Text = "Beranda"
        Me.btnBeranda.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBeranda.UseVisualStyleBackColor = False
        '
        'lblNamaUsaha
        '
        Me.lblNamaUsaha.AutoSize = True
        Me.lblNamaUsaha.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblNamaUsaha.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblNamaUsaha.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNamaUsaha.ForeColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.lblNamaUsaha.Location = New System.Drawing.Point(16, 23)
        Me.lblNamaUsaha.Name = "lblNamaUsaha"
        Me.lblNamaUsaha.Size = New System.Drawing.Size(207, 28)
        Me.lblNamaUsaha.TabIndex = 0
        Me.lblNamaUsaha.Text = "FITRY HOMEBAKERY"
        Me.lblNamaUsaha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblJudulHalaman)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(240, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(842, 70)
        Me.pnlHeader.TabIndex = 1
        '
        'lblJudulHalaman
        '
        Me.lblJudulHalaman.AutoSize = True
        Me.lblJudulHalaman.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJudulHalaman.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblJudulHalaman.Location = New System.Drawing.Point(16, 13)
        Me.lblJudulHalaman.Name = "lblJudulHalaman"
        Me.lblJudulHalaman.Size = New System.Drawing.Size(144, 45)
        Me.lblJudulHalaman.TabIndex = 0
        Me.lblJudulHalaman.Text = "Beranda"
        '
        'pnlContent
        '
        Me.pnlContent.AutoScroll = True
        Me.pnlContent.AutoScrollMargin = New System.Drawing.Size(0, 24)
        Me.pnlContent.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.pnlContent.Controls.Add(Me.pnlProdukTerlaris)
        Me.pnlContent.Controls.Add(Me.pnlRingkasanPenjualan)
        Me.pnlContent.Controls.Add(Me.pnlPesananMendatang)
        Me.pnlContent.Controls.Add(Me.tlpKartuRingkasan)
        Me.pnlContent.Controls.Add(Me.flpKartuRingkasan)
        Me.pnlContent.Controls.Add(Me.lblRingkasanAktivitas)
        Me.pnlContent.Controls.Add(Me.pnlBannerBeranda)
        Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContent.Location = New System.Drawing.Point(240, 70)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New System.Drawing.Size(842, 612)
        Me.pnlContent.TabIndex = 2
        '
        'pnlProdukTerlaris
        '
        Me.pnlProdukTerlaris.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlProdukTerlaris.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pnlProdukTerlaris.Controls.Add(Me.lblBelumAdaProduk)
        Me.pnlProdukTerlaris.Controls.Add(Me.dgvProdukTerlaris)
        Me.pnlProdukTerlaris.Controls.Add(lblDeskripsiProdukTerlaris)
        Me.pnlProdukTerlaris.Controls.Add(Me.lblJudulProdukTerlaris)
        Me.pnlProdukTerlaris.Location = New System.Drawing.Point(24, 1205)
        Me.pnlProdukTerlaris.Name = "pnlProdukTerlaris"
        Me.pnlProdukTerlaris.Padding = New System.Windows.Forms.Padding(15)
        Me.pnlProdukTerlaris.Size = New System.Drawing.Size(768, 276)
        Me.pnlProdukTerlaris.TabIndex = 6
        '
        'lblBelumAdaProduk
        '
        Me.lblBelumAdaProduk.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblBelumAdaProduk.BackColor = System.Drawing.Color.Transparent
        Me.lblBelumAdaProduk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblBelumAdaProduk.Location = New System.Drawing.Point(171, 130)
        Me.lblBelumAdaProduk.Name = "lblBelumAdaProduk"
        Me.lblBelumAdaProduk.Size = New System.Drawing.Size(425, 38)
        Me.lblBelumAdaProduk.TabIndex = 4
        Me.lblBelumAdaProduk.Text = "Belum ada data produk terlaris."
        Me.lblBelumAdaProduk.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'dgvProdukTerlaris
        '
        Me.dgvProdukTerlaris.AllowUserToAddRows = False
        Me.dgvProdukTerlaris.AllowUserToDeleteRows = False
        DataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle17.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle17.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.dgvProdukTerlaris.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle17
        Me.dgvProdukTerlaris.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvProdukTerlaris.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvProdukTerlaris.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.dgvProdukTerlaris.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvProdukTerlaris.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle18.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        DataGridViewCellStyle18.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        DataGridViewCellStyle18.ForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(95, Byte), Integer))
        DataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        DataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(95, Byte), Integer))
        DataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvProdukTerlaris.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle18
        Me.dgvProdukTerlaris.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvProdukTerlaris.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.No, Me.NamaProduk, Me.JumlahTerjual})
        DataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle22.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        DataGridViewCellStyle22.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        DataGridViewCellStyle22.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        DataGridViewCellStyle22.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(217, Byte), Integer))
        DataGridViewCellStyle22.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        DataGridViewCellStyle22.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvProdukTerlaris.DefaultCellStyle = DataGridViewCellStyle22
        Me.dgvProdukTerlaris.EnableHeadersVisualStyles = False
        Me.dgvProdukTerlaris.GridColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(202, Byte), Integer))
        Me.dgvProdukTerlaris.Location = New System.Drawing.Point(15, 72)
        Me.dgvProdukTerlaris.MultiSelect = False
        Me.dgvProdukTerlaris.Name = "dgvProdukTerlaris"
        Me.dgvProdukTerlaris.ReadOnly = True
        Me.dgvProdukTerlaris.RowHeadersVisible = False
        Me.dgvProdukTerlaris.RowHeadersWidth = 62
        Me.dgvProdukTerlaris.RowTemplate.Height = 36
        Me.dgvProdukTerlaris.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvProdukTerlaris.Size = New System.Drawing.Size(738, 190)
        Me.dgvProdukTerlaris.TabIndex = 2
        '
        'No
        '
        Me.No.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.No.DefaultCellStyle = DataGridViewCellStyle19
        Me.No.HeaderText = "No."
        Me.No.MinimumWidth = 8
        Me.No.Name = "No"
        Me.No.ReadOnly = True
        Me.No.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'NamaProduk
        '
        Me.NamaProduk.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        Me.NamaProduk.DefaultCellStyle = DataGridViewCellStyle20
        Me.NamaProduk.HeaderText = "Nama Produk"
        Me.NamaProduk.MinimumWidth = 8
        Me.NamaProduk.Name = "NamaProduk"
        Me.NamaProduk.ReadOnly = True
        Me.NamaProduk.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'JumlahTerjual
        '
        Me.JumlahTerjual.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.JumlahTerjual.DefaultCellStyle = DataGridViewCellStyle21
        Me.JumlahTerjual.HeaderText = "Jumlah Terjual"
        Me.JumlahTerjual.MinimumWidth = 8
        Me.JumlahTerjual.Name = "JumlahTerjual"
        Me.JumlahTerjual.ReadOnly = True
        Me.JumlahTerjual.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'lblJudulProdukTerlaris
        '
        Me.lblJudulProdukTerlaris.AutoSize = True
        Me.lblJudulProdukTerlaris.BackColor = System.Drawing.Color.Transparent
        Me.lblJudulProdukTerlaris.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudulProdukTerlaris.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJudulProdukTerlaris.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblJudulProdukTerlaris.Location = New System.Drawing.Point(15, 15)
        Me.lblJudulProdukTerlaris.Name = "lblJudulProdukTerlaris"
        Me.lblJudulProdukTerlaris.Size = New System.Drawing.Size(187, 32)
        Me.lblJudulProdukTerlaris.TabIndex = 0
        Me.lblJudulProdukTerlaris.Text = "Produk Terlaris"
        Me.lblJudulProdukTerlaris.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlRingkasanPenjualan
        '
        Me.pnlRingkasanPenjualan.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlRingkasanPenjualan.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pnlRingkasanPenjualan.Controls.Add(Me.pnlGrafikPenjualan)
        Me.pnlRingkasanPenjualan.Controls.Add(Me.cmbPeriodePenjualan)
        Me.pnlRingkasanPenjualan.Controls.Add(Me.lblPeriodePenjualan)
        Me.pnlRingkasanPenjualan.Controls.Add(Me.lblNominalPenjualan)
        Me.pnlRingkasanPenjualan.Controls.Add(Me.lblTotalPenjualan)
        Me.pnlRingkasanPenjualan.Controls.Add(lblDeskripsiRingkasanPenjualan)
        Me.pnlRingkasanPenjualan.Controls.Add(Me.lblJudulRingkasanPenjualan)
        Me.pnlRingkasanPenjualan.Location = New System.Drawing.Point(24, 716)
        Me.pnlRingkasanPenjualan.Name = "pnlRingkasanPenjualan"
        Me.pnlRingkasanPenjualan.Padding = New System.Windows.Forms.Padding(15)
        Me.pnlRingkasanPenjualan.Size = New System.Drawing.Size(768, 473)
        Me.pnlRingkasanPenjualan.TabIndex = 5
        '
        'pnlGrafikPenjualan
        '
        Me.pnlGrafikPenjualan.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlGrafikPenjualan.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.pnlGrafikPenjualan.Controls.Add(Me.lblKeteranganGrafik)
        Me.pnlGrafikPenjualan.Controls.Add(Me.pnlBatangPenjualan4)
        Me.pnlGrafikPenjualan.Controls.Add(Me.pnlBatangPenjualan3)
        Me.pnlGrafikPenjualan.Controls.Add(Me.pnlBatangPenjualan2)
        Me.pnlGrafikPenjualan.Controls.Add(Me.pnlBatangPenjualan1)
        Me.pnlGrafikPenjualan.Controls.Add(Me.lblJudulGrafikPenjualan)
        Me.pnlGrafikPenjualan.Location = New System.Drawing.Point(15, 187)
        Me.pnlGrafikPenjualan.Name = "pnlGrafikPenjualan"
        Me.pnlGrafikPenjualan.Size = New System.Drawing.Size(738, 274)
        Me.pnlGrafikPenjualan.TabIndex = 6
        '
        'lblKeteranganGrafik
        '
        Me.lblKeteranganGrafik.AutoSize = True
        Me.lblKeteranganGrafik.BackColor = System.Drawing.Color.Transparent
        Me.lblKeteranganGrafik.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblKeteranganGrafik.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblKeteranganGrafik.Location = New System.Drawing.Point(15, 44)
        Me.lblKeteranganGrafik.Name = "lblKeteranganGrafik"
        Me.lblKeteranganGrafik.Size = New System.Drawing.Size(340, 25)
        Me.lblKeteranganGrafik.TabIndex = 7
        Me.lblKeteranganGrafik.Text = "Visualisasi penjualan berdasarkan periode"
        '
        'pnlBatangPenjualan4
        '
        Me.pnlBatangPenjualan4.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.pnlBatangPenjualan4.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.pnlBatangPenjualan4.Location = New System.Drawing.Point(552, 138)
        Me.pnlBatangPenjualan4.Name = "pnlBatangPenjualan4"
        Me.pnlBatangPenjualan4.Size = New System.Drawing.Size(35, 113)
        Me.pnlBatangPenjualan4.TabIndex = 4
        '
        'pnlBatangPenjualan3
        '
        Me.pnlBatangPenjualan3.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.pnlBatangPenjualan3.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.pnlBatangPenjualan3.Location = New System.Drawing.Point(408, 215)
        Me.pnlBatangPenjualan3.Name = "pnlBatangPenjualan3"
        Me.pnlBatangPenjualan3.Size = New System.Drawing.Size(35, 36)
        Me.pnlBatangPenjualan3.TabIndex = 3
        '
        'pnlBatangPenjualan2
        '
        Me.pnlBatangPenjualan2.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.pnlBatangPenjualan2.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.pnlBatangPenjualan2.Location = New System.Drawing.Point(280, 154)
        Me.pnlBatangPenjualan2.Name = "pnlBatangPenjualan2"
        Me.pnlBatangPenjualan2.Size = New System.Drawing.Size(35, 97)
        Me.pnlBatangPenjualan2.TabIndex = 2
        '
        'pnlBatangPenjualan1
        '
        Me.pnlBatangPenjualan1.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.pnlBatangPenjualan1.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.pnlBatangPenjualan1.Location = New System.Drawing.Point(136, 186)
        Me.pnlBatangPenjualan1.Name = "pnlBatangPenjualan1"
        Me.pnlBatangPenjualan1.Size = New System.Drawing.Size(35, 65)
        Me.pnlBatangPenjualan1.TabIndex = 1
        '
        'lblJudulGrafikPenjualan
        '
        Me.lblJudulGrafikPenjualan.AutoSize = True
        Me.lblJudulGrafikPenjualan.BackColor = System.Drawing.Color.Transparent
        Me.lblJudulGrafikPenjualan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJudulGrafikPenjualan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblJudulGrafikPenjualan.Location = New System.Drawing.Point(15, 12)
        Me.lblJudulGrafikPenjualan.Name = "lblJudulGrafikPenjualan"
        Me.lblJudulGrafikPenjualan.Size = New System.Drawing.Size(168, 28)
        Me.lblJudulGrafikPenjualan.TabIndex = 0
        Me.lblJudulGrafikPenjualan.Text = "Grafik Penjualan"
        '
        'cmbPeriodePenjualan
        '
        Me.cmbPeriodePenjualan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbPeriodePenjualan.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.cmbPeriodePenjualan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPeriodePenjualan.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbPeriodePenjualan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.cmbPeriodePenjualan.FormattingEnabled = True
        Me.cmbPeriodePenjualan.Items.AddRange(New Object() {"Hari Ini", "Minggu Ini", "Bulan Ini", "Bulan Lalu", "Tahun Ini"})
        Me.cmbPeriodePenjualan.Location = New System.Drawing.Point(603, 18)
        Me.cmbPeriodePenjualan.Name = "cmbPeriodePenjualan"
        Me.cmbPeriodePenjualan.Size = New System.Drawing.Size(150, 33)
        Me.cmbPeriodePenjualan.TabIndex = 5
        '
        'lblPeriodePenjualan
        '
        Me.lblPeriodePenjualan.AutoSize = True
        Me.lblPeriodePenjualan.BackColor = System.Drawing.Color.Transparent
        Me.lblPeriodePenjualan.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPeriodePenjualan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblPeriodePenjualan.Location = New System.Drawing.Point(15, 159)
        Me.lblPeriodePenjualan.Name = "lblPeriodePenjualan"
        Me.lblPeriodePenjualan.Size = New System.Drawing.Size(247, 25)
        Me.lblPeriodePenjualan.TabIndex = 4
        Me.lblPeriodePenjualan.Text = "Akumulasi penjualan bulan ini"
        '
        'lblNominalPenjualan
        '
        Me.lblNominalPenjualan.AutoSize = True
        Me.lblNominalPenjualan.BackColor = System.Drawing.Color.Transparent
        Me.lblNominalPenjualan.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNominalPenjualan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.lblNominalPenjualan.Location = New System.Drawing.Point(15, 105)
        Me.lblNominalPenjualan.Name = "lblNominalPenjualan"
        Me.lblNominalPenjualan.Size = New System.Drawing.Size(97, 54)
        Me.lblNominalPenjualan.TabIndex = 3
        Me.lblNominalPenjualan.Text = "Rp0"
        '
        'lblTotalPenjualan
        '
        Me.lblTotalPenjualan.AutoSize = True
        Me.lblTotalPenjualan.BackColor = System.Drawing.Color.Transparent
        Me.lblTotalPenjualan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalPenjualan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblTotalPenjualan.Location = New System.Drawing.Point(15, 80)
        Me.lblTotalPenjualan.Name = "lblTotalPenjualan"
        Me.lblTotalPenjualan.Size = New System.Drawing.Size(157, 28)
        Me.lblTotalPenjualan.TabIndex = 2
        Me.lblTotalPenjualan.Text = "Total Penjualan"
        '
        'lblJudulRingkasanPenjualan
        '
        Me.lblJudulRingkasanPenjualan.AutoSize = True
        Me.lblJudulRingkasanPenjualan.BackColor = System.Drawing.Color.Transparent
        Me.lblJudulRingkasanPenjualan.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudulRingkasanPenjualan.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJudulRingkasanPenjualan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblJudulRingkasanPenjualan.Location = New System.Drawing.Point(15, 15)
        Me.lblJudulRingkasanPenjualan.Name = "lblJudulRingkasanPenjualan"
        Me.lblJudulRingkasanPenjualan.Size = New System.Drawing.Size(251, 32)
        Me.lblJudulRingkasanPenjualan.TabIndex = 0
        Me.lblJudulRingkasanPenjualan.Text = "Ringkasan Penjualan"
        Me.lblJudulRingkasanPenjualan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlPesananMendatang
        '
        Me.pnlPesananMendatang.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlPesananMendatang.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pnlPesananMendatang.Controls.Add(Me.lblBelumAdaPesanan)
        Me.pnlPesananMendatang.Controls.Add(Me.dgvPesananMendatang)
        Me.pnlPesananMendatang.Controls.Add(lblDeskripsiPesananMendatang)
        Me.pnlPesananMendatang.Controls.Add(Me.lblJudulPesananMendatang)
        Me.pnlPesananMendatang.Location = New System.Drawing.Point(24, 404)
        Me.pnlPesananMendatang.Name = "pnlPesananMendatang"
        Me.pnlPesananMendatang.Padding = New System.Windows.Forms.Padding(15)
        Me.pnlPesananMendatang.Size = New System.Drawing.Size(768, 296)
        Me.pnlPesananMendatang.TabIndex = 4
        '
        'lblBelumAdaPesanan
        '
        Me.lblBelumAdaPesanan.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblBelumAdaPesanan.BackColor = System.Drawing.Color.Transparent
        Me.lblBelumAdaPesanan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblBelumAdaPesanan.Location = New System.Drawing.Point(171, 130)
        Me.lblBelumAdaPesanan.Name = "lblBelumAdaPesanan"
        Me.lblBelumAdaPesanan.Size = New System.Drawing.Size(425, 38)
        Me.lblBelumAdaPesanan.TabIndex = 3
        Me.lblBelumAdaPesanan.Text = "Belum ada pesanan mendatang."
        Me.lblBelumAdaPesanan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'dgvPesananMendatang
        '
        Me.dgvPesananMendatang.AllowUserToAddRows = False
        Me.dgvPesananMendatang.AllowUserToDeleteRows = False
        DataGridViewCellStyle23.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle23.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle23.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.dgvPesananMendatang.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle23
        Me.dgvPesananMendatang.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvPesananMendatang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPesananMendatang.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.dgvPesananMendatang.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvPesananMendatang.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle24.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        DataGridViewCellStyle24.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        DataGridViewCellStyle24.ForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(95, Byte), Integer))
        DataGridViewCellStyle24.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        DataGridViewCellStyle24.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(95, Byte), Integer))
        DataGridViewCellStyle24.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvPesananMendatang.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle24
        Me.dgvPesananMendatang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPesananMendatang.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.NoPesanan, Me.NamaPelanggan, Me.Produk, Me.Jumlah, Me.TanggalAmbil, Me.JamAmbil, Me.StatusPesanan})
        DataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle32.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        DataGridViewCellStyle32.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        DataGridViewCellStyle32.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        DataGridViewCellStyle32.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(217, Byte), Integer))
        DataGridViewCellStyle32.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        DataGridViewCellStyle32.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvPesananMendatang.DefaultCellStyle = DataGridViewCellStyle32
        Me.dgvPesananMendatang.EnableHeadersVisualStyles = False
        Me.dgvPesananMendatang.GridColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(202, Byte), Integer))
        Me.dgvPesananMendatang.Location = New System.Drawing.Point(15, 72)
        Me.dgvPesananMendatang.MultiSelect = False
        Me.dgvPesananMendatang.Name = "dgvPesananMendatang"
        Me.dgvPesananMendatang.ReadOnly = True
        Me.dgvPesananMendatang.RowHeadersVisible = False
        Me.dgvPesananMendatang.RowHeadersWidth = 62
        Me.dgvPesananMendatang.RowTemplate.Height = 36
        Me.dgvPesananMendatang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPesananMendatang.Size = New System.Drawing.Size(738, 209)
        Me.dgvPesananMendatang.TabIndex = 2
        '
        'NoPesanan
        '
        Me.NoPesanan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.NoPesanan.DefaultCellStyle = DataGridViewCellStyle25
        Me.NoPesanan.HeaderText = "No. Pesanan"
        Me.NoPesanan.MinimumWidth = 8
        Me.NoPesanan.Name = "NoPesanan"
        Me.NoPesanan.ReadOnly = True
        '
        'NamaPelanggan
        '
        Me.NamaPelanggan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.NamaPelanggan.DataPropertyName = "nama_pelanggan"
        DataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        Me.NamaPelanggan.DefaultCellStyle = DataGridViewCellStyle26
        Me.NamaPelanggan.HeaderText = "Nama Pelanggan"
        Me.NamaPelanggan.MinimumWidth = 8
        Me.NamaPelanggan.Name = "NamaPelanggan"
        Me.NamaPelanggan.ReadOnly = True
        '
        'Produk
        '
        Me.Produk.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        Me.Produk.DefaultCellStyle = DataGridViewCellStyle27
        Me.Produk.HeaderText = "Produk"
        Me.Produk.MinimumWidth = 8
        Me.Produk.Name = "Produk"
        Me.Produk.ReadOnly = True
        '
        'Jumlah
        '
        Me.Jumlah.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.Jumlah.DefaultCellStyle = DataGridViewCellStyle28
        Me.Jumlah.HeaderText = "Jumlah"
        Me.Jumlah.MinimumWidth = 8
        Me.Jumlah.Name = "Jumlah"
        Me.Jumlah.ReadOnly = True
        '
        'TanggalAmbil
        '
        Me.TanggalAmbil.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.TanggalAmbil.DefaultCellStyle = DataGridViewCellStyle29
        Me.TanggalAmbil.HeaderText = "Tanggal Pengambilan"
        Me.TanggalAmbil.MinimumWidth = 8
        Me.TanggalAmbil.Name = "TanggalAmbil"
        Me.TanggalAmbil.ReadOnly = True
        '
        'JamAmbil
        '
        Me.JamAmbil.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle30.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.JamAmbil.DefaultCellStyle = DataGridViewCellStyle30
        Me.JamAmbil.HeaderText = "Jam Pengambilan"
        Me.JamAmbil.MinimumWidth = 8
        Me.JamAmbil.Name = "JamAmbil"
        Me.JamAmbil.ReadOnly = True
        '
        'StatusPesanan
        '
        Me.StatusPesanan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle31.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.StatusPesanan.DefaultCellStyle = DataGridViewCellStyle31
        Me.StatusPesanan.HeaderText = "Status Pesanan"
        Me.StatusPesanan.MinimumWidth = 8
        Me.StatusPesanan.Name = "StatusPesanan"
        Me.StatusPesanan.ReadOnly = True
        '
        'lblJudulPesananMendatang
        '
        Me.lblJudulPesananMendatang.AutoSize = True
        Me.lblJudulPesananMendatang.BackColor = System.Drawing.Color.Transparent
        Me.lblJudulPesananMendatang.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudulPesananMendatang.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJudulPesananMendatang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblJudulPesananMendatang.Location = New System.Drawing.Point(15, 15)
        Me.lblJudulPesananMendatang.Name = "lblJudulPesananMendatang"
        Me.lblJudulPesananMendatang.Size = New System.Drawing.Size(246, 32)
        Me.lblJudulPesananMendatang.TabIndex = 0
        Me.lblJudulPesananMendatang.Text = "Pesanan Mendatang"
        Me.lblJudulPesananMendatang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tlpKartuRingkasan
        '
        Me.tlpKartuRingkasan.ColumnCount = 2
        Me.tlpKartuRingkasan.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpKartuRingkasan.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpKartuRingkasan.Controls.Add(Me.pnlBelumLunas, 1, 1)
        Me.tlpKartuRingkasan.Controls.Add(Me.pnlBelumSelesai, 0, 1)
        Me.tlpKartuRingkasan.Controls.Add(Me.pnlPesananBesok, 1, 0)
        Me.tlpKartuRingkasan.Controls.Add(Me.pnlPesananHariIni, 0, 0)
        Me.tlpKartuRingkasan.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpKartuRingkasan.Location = New System.Drawing.Point(0, 102)
        Me.tlpKartuRingkasan.Name = "tlpKartuRingkasan"
        Me.tlpKartuRingkasan.Padding = New System.Windows.Forms.Padding(24, 16, 24, 0)
        Me.tlpKartuRingkasan.RowCount = 2
        Me.tlpKartuRingkasan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpKartuRingkasan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpKartuRingkasan.Size = New System.Drawing.Size(816, 286)
        Me.tlpKartuRingkasan.TabIndex = 3
        '
        'pnlBelumLunas
        '
        Me.pnlBelumLunas.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pnlBelumLunas.Controls.Add(Me.lblKeteranganBelumLunas)
        Me.pnlBelumLunas.Controls.Add(Me.lblNamaBelumLunas)
        Me.pnlBelumLunas.Controls.Add(Me.lblAngkaBelumLunas)
        Me.pnlBelumLunas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBelumLunas.Location = New System.Drawing.Point(414, 157)
        Me.pnlBelumLunas.Margin = New System.Windows.Forms.Padding(6)
        Me.pnlBelumLunas.Name = "pnlBelumLunas"
        Me.pnlBelumLunas.Padding = New System.Windows.Forms.Padding(15, 12, 15, 12)
        Me.pnlBelumLunas.Size = New System.Drawing.Size(372, 123)
        Me.pnlBelumLunas.TabIndex = 5
        '
        'lblKeteranganBelumLunas
        '
        Me.lblKeteranganBelumLunas.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.lblKeteranganBelumLunas.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblKeteranganBelumLunas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(121, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblKeteranganBelumLunas.Location = New System.Drawing.Point(15, 81)
        Me.lblKeteranganBelumLunas.Name = "lblKeteranganBelumLunas"
        Me.lblKeteranganBelumLunas.Size = New System.Drawing.Size(342, 30)
        Me.lblKeteranganBelumLunas.TabIndex = 1
        Me.lblKeteranganBelumLunas.Text = "Pesanan masih memiliki tagihan"
        '
        'lblNamaBelumLunas
        '
        Me.lblNamaBelumLunas.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblNamaBelumLunas.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNamaBelumLunas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(121, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblNamaBelumLunas.Location = New System.Drawing.Point(15, 12)
        Me.lblNamaBelumLunas.Name = "lblNamaBelumLunas"
        Me.lblNamaBelumLunas.Size = New System.Drawing.Size(342, 30)
        Me.lblNamaBelumLunas.TabIndex = 0
        Me.lblNamaBelumLunas.Text = "Belum Lunas"
        '
        'lblAngkaBelumLunas
        '
        Me.lblAngkaBelumLunas.AutoSize = True
        Me.lblAngkaBelumLunas.BackColor = System.Drawing.Color.Transparent
        Me.lblAngkaBelumLunas.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblAngkaBelumLunas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblAngkaBelumLunas.Location = New System.Drawing.Point(18, 31)
        Me.lblAngkaBelumLunas.Name = "lblAngkaBelumLunas"
        Me.lblAngkaBelumLunas.Size = New System.Drawing.Size(50, 60)
        Me.lblAngkaBelumLunas.TabIndex = 2
        Me.lblAngkaBelumLunas.Text = "0"
        '
        'pnlBelumSelesai
        '
        Me.pnlBelumSelesai.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pnlBelumSelesai.Controls.Add(Me.lblKeteranganBelumSelesai)
        Me.pnlBelumSelesai.Controls.Add(Me.lblNamaBelumSelesai)
        Me.pnlBelumSelesai.Controls.Add(Me.lblAngkaBelumSelesai)
        Me.pnlBelumSelesai.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBelumSelesai.Location = New System.Drawing.Point(30, 157)
        Me.pnlBelumSelesai.Margin = New System.Windows.Forms.Padding(6)
        Me.pnlBelumSelesai.Name = "pnlBelumSelesai"
        Me.pnlBelumSelesai.Padding = New System.Windows.Forms.Padding(15, 12, 15, 12)
        Me.pnlBelumSelesai.Size = New System.Drawing.Size(372, 123)
        Me.pnlBelumSelesai.TabIndex = 4
        '
        'lblKeteranganBelumSelesai
        '
        Me.lblKeteranganBelumSelesai.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.lblKeteranganBelumSelesai.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblKeteranganBelumSelesai.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblKeteranganBelumSelesai.Location = New System.Drawing.Point(15, 81)
        Me.lblKeteranganBelumSelesai.Name = "lblKeteranganBelumSelesai"
        Me.lblKeteranganBelumSelesai.Size = New System.Drawing.Size(342, 30)
        Me.lblKeteranganBelumSelesai.TabIndex = 1
        Me.lblKeteranganBelumSelesai.Text = "Pesanan perlu dikerjakan"
        '
        'lblNamaBelumSelesai
        '
        Me.lblNamaBelumSelesai.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblNamaBelumSelesai.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNamaBelumSelesai.ForeColor = System.Drawing.Color.FromArgb(CType(CType(122, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblNamaBelumSelesai.Location = New System.Drawing.Point(15, 12)
        Me.lblNamaBelumSelesai.Name = "lblNamaBelumSelesai"
        Me.lblNamaBelumSelesai.Size = New System.Drawing.Size(342, 30)
        Me.lblNamaBelumSelesai.TabIndex = 0
        Me.lblNamaBelumSelesai.Text = "Belum Selesai"
        '
        'lblAngkaBelumSelesai
        '
        Me.lblAngkaBelumSelesai.AutoSize = True
        Me.lblAngkaBelumSelesai.BackColor = System.Drawing.Color.Transparent
        Me.lblAngkaBelumSelesai.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblAngkaBelumSelesai.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblAngkaBelumSelesai.Location = New System.Drawing.Point(18, 31)
        Me.lblAngkaBelumSelesai.Name = "lblAngkaBelumSelesai"
        Me.lblAngkaBelumSelesai.Size = New System.Drawing.Size(50, 60)
        Me.lblAngkaBelumSelesai.TabIndex = 2
        Me.lblAngkaBelumSelesai.Text = "0"
        '
        'pnlPesananBesok
        '
        Me.pnlPesananBesok.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pnlPesananBesok.Controls.Add(Me.lblKeteranganPesananBesok)
        Me.pnlPesananBesok.Controls.Add(Me.lblNamaPesananBesok)
        Me.pnlPesananBesok.Controls.Add(Me.lblAngkaPesananBesok)
        Me.pnlPesananBesok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPesananBesok.Location = New System.Drawing.Point(414, 22)
        Me.pnlPesananBesok.Margin = New System.Windows.Forms.Padding(6)
        Me.pnlPesananBesok.Name = "pnlPesananBesok"
        Me.pnlPesananBesok.Padding = New System.Windows.Forms.Padding(15, 12, 15, 12)
        Me.pnlPesananBesok.Size = New System.Drawing.Size(372, 123)
        Me.pnlPesananBesok.TabIndex = 3
        '
        'lblKeteranganPesananBesok
        '
        Me.lblKeteranganPesananBesok.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.lblKeteranganPesananBesok.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblKeteranganPesananBesok.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblKeteranganPesananBesok.Location = New System.Drawing.Point(15, 81)
        Me.lblKeteranganPesananBesok.Name = "lblKeteranganPesananBesok"
        Me.lblKeteranganPesananBesok.Size = New System.Drawing.Size(342, 30)
        Me.lblKeteranganPesananBesok.TabIndex = 1
        Me.lblKeteranganPesananBesok.Text = "Jadwal pengambilan besok"
        '
        'lblNamaPesananBesok
        '
        Me.lblNamaPesananBesok.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblNamaPesananBesok.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNamaPesananBesok.ForeColor = System.Drawing.Color.FromArgb(CType(CType(122, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblNamaPesananBesok.Location = New System.Drawing.Point(15, 12)
        Me.lblNamaPesananBesok.Name = "lblNamaPesananBesok"
        Me.lblNamaPesananBesok.Size = New System.Drawing.Size(342, 30)
        Me.lblNamaPesananBesok.TabIndex = 0
        Me.lblNamaPesananBesok.Text = "Pesanan Besok"
        '
        'lblAngkaPesananBesok
        '
        Me.lblAngkaPesananBesok.AutoSize = True
        Me.lblAngkaPesananBesok.BackColor = System.Drawing.Color.Transparent
        Me.lblAngkaPesananBesok.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblAngkaPesananBesok.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblAngkaPesananBesok.Location = New System.Drawing.Point(18, 29)
        Me.lblAngkaPesananBesok.Name = "lblAngkaPesananBesok"
        Me.lblAngkaPesananBesok.Size = New System.Drawing.Size(50, 60)
        Me.lblAngkaPesananBesok.TabIndex = 2
        Me.lblAngkaPesananBesok.Text = "0"
        '
        'pnlPesananHariIni
        '
        Me.pnlPesananHariIni.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pnlPesananHariIni.Controls.Add(Me.lblKeteranganPesananHariIni)
        Me.pnlPesananHariIni.Controls.Add(Me.lblNamaPesananHariIni)
        Me.pnlPesananHariIni.Controls.Add(Me.lblAngkaPesananHariIni)
        Me.pnlPesananHariIni.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPesananHariIni.Location = New System.Drawing.Point(30, 22)
        Me.pnlPesananHariIni.Margin = New System.Windows.Forms.Padding(6)
        Me.pnlPesananHariIni.Name = "pnlPesananHariIni"
        Me.pnlPesananHariIni.Padding = New System.Windows.Forms.Padding(15, 12, 15, 12)
        Me.pnlPesananHariIni.Size = New System.Drawing.Size(372, 123)
        Me.pnlPesananHariIni.TabIndex = 0
        '
        'lblKeteranganPesananHariIni
        '
        Me.lblKeteranganPesananHariIni.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.lblKeteranganPesananHariIni.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblKeteranganPesananHariIni.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblKeteranganPesananHariIni.Location = New System.Drawing.Point(15, 81)
        Me.lblKeteranganPesananHariIni.Name = "lblKeteranganPesananHariIni"
        Me.lblKeteranganPesananHariIni.Size = New System.Drawing.Size(342, 30)
        Me.lblKeteranganPesananHariIni.TabIndex = 1
        Me.lblKeteranganPesananHariIni.Text = "Pesanan masuk hari ini"
        '
        'lblNamaPesananHariIni
        '
        Me.lblNamaPesananHariIni.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblNamaPesananHariIni.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNamaPesananHariIni.ForeColor = System.Drawing.Color.FromArgb(CType(CType(122, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblNamaPesananHariIni.Location = New System.Drawing.Point(15, 12)
        Me.lblNamaPesananHariIni.Name = "lblNamaPesananHariIni"
        Me.lblNamaPesananHariIni.Size = New System.Drawing.Size(342, 30)
        Me.lblNamaPesananHariIni.TabIndex = 0
        Me.lblNamaPesananHariIni.Text = "Pesanan Hari Ini"
        '
        'lblAngkaPesananHariIni
        '
        Me.lblAngkaPesananHariIni.AutoSize = True
        Me.lblAngkaPesananHariIni.BackColor = System.Drawing.Color.Transparent
        Me.lblAngkaPesananHariIni.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblAngkaPesananHariIni.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblAngkaPesananHariIni.Location = New System.Drawing.Point(18, 29)
        Me.lblAngkaPesananHariIni.Name = "lblAngkaPesananHariIni"
        Me.lblAngkaPesananHariIni.Size = New System.Drawing.Size(50, 60)
        Me.lblAngkaPesananHariIni.TabIndex = 2
        Me.lblAngkaPesananHariIni.Text = "0"
        '
        'flpKartuRingkasan
        '
        Me.flpKartuRingkasan.AutoSize = True
        Me.flpKartuRingkasan.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpKartuRingkasan.Location = New System.Drawing.Point(93, 353)
        Me.flpKartuRingkasan.Name = "flpKartuRingkasan"
        Me.flpKartuRingkasan.Size = New System.Drawing.Size(0, 0)
        Me.flpKartuRingkasan.TabIndex = 2
        '
        'lblRingkasanAktivitas
        '
        Me.lblRingkasanAktivitas.AutoSize = True
        Me.lblRingkasanAktivitas.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblRingkasanAktivitas.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRingkasanAktivitas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblRingkasanAktivitas.Location = New System.Drawing.Point(0, 48)
        Me.lblRingkasanAktivitas.Name = "lblRingkasanAktivitas"
        Me.lblRingkasanAktivitas.Size = New System.Drawing.Size(416, 54)
        Me.lblRingkasanAktivitas.TabIndex = 0
        Me.lblRingkasanAktivitas.Text = "  Ringkasan Aktivitas"
        '
        'pnlBannerBeranda
        '
        Me.pnlBannerBeranda.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.pnlBannerBeranda.Controls.Add(Me.lblDeskripsiDashboard)
        Me.pnlBannerBeranda.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlBannerBeranda.Location = New System.Drawing.Point(0, 0)
        Me.pnlBannerBeranda.Name = "pnlBannerBeranda"
        Me.pnlBannerBeranda.Size = New System.Drawing.Size(816, 48)
        Me.pnlBannerBeranda.TabIndex = 7
        '
        'lblDeskripsiDashboard
        '
        Me.lblDeskripsiDashboard.AutoSize = True
        Me.lblDeskripsiDashboard.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblDeskripsiDashboard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblDeskripsiDashboard.Location = New System.Drawing.Point(24, 10)
        Me.lblDeskripsiDashboard.Name = "lblDeskripsiDashboard"
        Me.lblDeskripsiDashboard.Size = New System.Drawing.Size(525, 30)
        Me.lblDeskripsiDashboard.TabIndex = 1
        Me.lblDeskripsiDashboard.Text = "Pantau pesanan dan aktivitas Fitry Homebakery hari ini."
        '
        'FormMain
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1082, 682)
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlSidebar)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.MinimumSize = New System.Drawing.Size(1098, 721)
        Me.Name = "FormMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Fitry Homebakery - Admin"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlSidebar.ResumeLayout(False)
        Me.pnlSidebar.PerformLayout()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlContent.ResumeLayout(False)
        Me.pnlContent.PerformLayout()
        Me.pnlProdukTerlaris.ResumeLayout(False)
        Me.pnlProdukTerlaris.PerformLayout()
        CType(Me.dgvProdukTerlaris, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlRingkasanPenjualan.ResumeLayout(False)
        Me.pnlRingkasanPenjualan.PerformLayout()
        Me.pnlGrafikPenjualan.ResumeLayout(False)
        Me.pnlGrafikPenjualan.PerformLayout()
        Me.pnlPesananMendatang.ResumeLayout(False)
        Me.pnlPesananMendatang.PerformLayout()
        CType(Me.dgvPesananMendatang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tlpKartuRingkasan.ResumeLayout(False)
        Me.pnlBelumLunas.ResumeLayout(False)
        Me.pnlBelumLunas.PerformLayout()
        Me.pnlBelumSelesai.ResumeLayout(False)
        Me.pnlBelumSelesai.PerformLayout()
        Me.pnlPesananBesok.ResumeLayout(False)
        Me.pnlPesananBesok.PerformLayout()
        Me.pnlPesananHariIni.ResumeLayout(False)
        Me.pnlPesananHariIni.PerformLayout()
        Me.pnlBannerBeranda.ResumeLayout(False)
        Me.pnlBannerBeranda.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents pnlContent As Panel
    Friend WithEvents lblNamaUsaha As Label
    Friend WithEvents btnBeranda As Button
    Friend WithEvents btnDataPesanan As Button
    Friend WithEvents btnTambahPesanan As Button
    Friend WithEvents btnPembayaran As Button
    Friend WithEvents btnDataProduk As Button
    Friend WithEvents btnCustomPesanan As Button
    Friend WithEvents lblJudulHalaman As Label
    Friend WithEvents lblRingkasanAktivitas As Label
    Friend WithEvents lblDeskripsiDashboard As Label
    Friend WithEvents flpKartuRingkasan As FlowLayoutPanel
    Friend WithEvents pnlPesananHariIni As Panel
    Friend WithEvents lblNamaPesananHariIni As Label
    Friend WithEvents lblAngkaPesananHariIni As Label
    Friend WithEvents lblKeteranganPesananHariIni As Label
    Friend WithEvents tlpKartuRingkasan As TableLayoutPanel
    Friend WithEvents pnlPesananBesok As Panel
    Friend WithEvents lblKeteranganPesananBesok As Label
    Friend WithEvents lblNamaPesananBesok As Label
    Friend WithEvents lblAngkaPesananBesok As Label
    Friend WithEvents pnlBelumSelesai As Panel
    Friend WithEvents lblKeteranganBelumSelesai As Label
    Friend WithEvents lblNamaBelumSelesai As Label
    Friend WithEvents lblAngkaBelumSelesai As Label
    Friend WithEvents pnlBelumLunas As Panel
    Friend WithEvents lblKeteranganBelumLunas As Label
    Friend WithEvents lblNamaBelumLunas As Label
    Friend WithEvents lblAngkaBelumLunas As Label
    Friend WithEvents pnlPesananMendatang As Panel
    Friend WithEvents lblJudulPesananMendatang As Label
    Friend WithEvents dgvPesananMendatang As DataGridView
    Friend WithEvents NoPesanan As DataGridViewTextBoxColumn
    Friend WithEvents NamaPelanggan As DataGridViewTextBoxColumn
    Friend WithEvents Produk As DataGridViewTextBoxColumn
    Friend WithEvents Jumlah As DataGridViewTextBoxColumn
    Friend WithEvents TanggalAmbil As DataGridViewTextBoxColumn
    Friend WithEvents JamAmbil As DataGridViewTextBoxColumn
    Friend WithEvents StatusPesanan As DataGridViewTextBoxColumn
    Friend WithEvents lblBelumAdaPesanan As Label
    Friend WithEvents pnlRingkasanPenjualan As Panel
    Friend WithEvents lblJudulRingkasanPenjualan As Label
    Friend WithEvents lblNominalPenjualan As Label
    Friend WithEvents lblTotalPenjualan As Label
    Friend WithEvents cmbPeriodePenjualan As ComboBox
    Friend WithEvents lblPeriodePenjualan As Label
    Friend WithEvents pnlGrafikPenjualan As Panel
    Friend WithEvents lblJudulGrafikPenjualan As Label
    Friend WithEvents pnlBatangPenjualan4 As Panel
    Friend WithEvents pnlBatangPenjualan3 As Panel
    Friend WithEvents pnlBatangPenjualan2 As Panel
    Friend WithEvents pnlBatangPenjualan1 As Panel
    Friend WithEvents lblKeteranganGrafik As Label
    Friend WithEvents pnlProdukTerlaris As Panel
    Friend WithEvents dgvProdukTerlaris As DataGridView
    Friend WithEvents lblJudulProdukTerlaris As Label
    Friend WithEvents No As DataGridViewTextBoxColumn
    Friend WithEvents NamaProduk As DataGridViewTextBoxColumn
    Friend WithEvents JumlahTerjual As DataGridViewTextBoxColumn
    Friend WithEvents lblBelumAdaProduk As Label
    Friend WithEvents pnlBannerBeranda As Panel
    Friend WithEvents btnMenuPesanan As Button
    Friend WithEvents btnLaporan As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnPengaturanAkun As Button

End Class