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
        Dim lblDeskripsiPesananMendatang As Label
        Dim lblDeskripsiRingkasanPenjualan As Label
        Dim lblDeskripsiProdukTerlaris As Label
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle16 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle13 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle14 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle15 As DataGridViewCellStyle = New DataGridViewCellStyle()
        pnlSidebar = New Panel()
        btnLogout = New Button()
        btnPengaturanAkun = New Button()
        btnMenuPesanan = New Button()
        btnLaporan = New Button()
        btnPembayaran = New Button()
        btnDataProduk = New Button()
        btnCustomPesanan = New Button()
        btnDataPesanan = New Button()
        btnTambahPesanan = New Button()
        btnBeranda = New Button()
        lblNamaUsaha = New Label()
        pnlHeader = New Panel()
        lblJudulHalaman = New Label()
        pnlContent = New Panel()
        pnlProdukTerlaris = New Panel()
        lblBelumAdaProduk = New Label()
        dgvProdukTerlaris = New DataGridView()
        No = New DataGridViewTextBoxColumn()
        NamaProduk = New DataGridViewTextBoxColumn()
        JumlahTerjual = New DataGridViewTextBoxColumn()
        lblJudulProdukTerlaris = New Label()
        pnlRingkasanPenjualan = New Panel()
        pnlGrafikPenjualan = New Panel()
        lblKeteranganGrafik = New Label()
        pnlBatangPenjualan4 = New Panel()
        pnlBatangPenjualan3 = New Panel()
        pnlBatangPenjualan2 = New Panel()
        pnlBatangPenjualan1 = New Panel()
        lblJudulGrafikPenjualan = New Label()
        cmbPeriodePenjualan = New ComboBox()
        lblPeriodePenjualan = New Label()
        lblNominalPenjualan = New Label()
        lblTotalPenjualan = New Label()
        lblJudulRingkasanPenjualan = New Label()
        pnlPesananMendatang = New Panel()
        lblBelumAdaPesanan = New Label()
        dgvPesananMendatang = New DataGridView()
        NoPesanan = New DataGridViewTextBoxColumn()
        NamaPelanggan = New DataGridViewTextBoxColumn()
        Produk = New DataGridViewTextBoxColumn()
        Jumlah = New DataGridViewTextBoxColumn()
        TanggalAmbil = New DataGridViewTextBoxColumn()
        JamAmbil = New DataGridViewTextBoxColumn()
        StatusPesanan = New DataGridViewTextBoxColumn()
        lblJudulPesananMendatang = New Label()
        tlpKartuRingkasan = New TableLayoutPanel()
        pnlBelumLunas = New Panel()
        lblKeteranganBelumLunas = New Label()
        lblNamaBelumLunas = New Label()
        lblAngkaBelumLunas = New Label()
        pnlBelumSelesai = New Panel()
        lblKeteranganBelumSelesai = New Label()
        lblNamaBelumSelesai = New Label()
        lblAngkaBelumSelesai = New Label()
        pnlPesananBesok = New Panel()
        lblKeteranganPesananBesok = New Label()
        lblNamaPesananBesok = New Label()
        lblAngkaPesananBesok = New Label()
        pnlPesananHariIni = New Panel()
        lblKeteranganPesananHariIni = New Label()
        lblNamaPesananHariIni = New Label()
        lblAngkaPesananHariIni = New Label()
        flpKartuRingkasan = New FlowLayoutPanel()
        lblRingkasanAktivitas = New Label()
        pnlBannerBeranda = New Panel()
        lblDeskripsiDashboard = New Label()
        lblDeskripsiPesananMendatang = New Label()
        lblDeskripsiRingkasanPenjualan = New Label()
        lblDeskripsiProdukTerlaris = New Label()
        pnlSidebar.SuspendLayout()
        pnlHeader.SuspendLayout()
        pnlContent.SuspendLayout()
        pnlProdukTerlaris.SuspendLayout()
        CType(dgvProdukTerlaris, ComponentModel.ISupportInitialize).BeginInit()
        pnlRingkasanPenjualan.SuspendLayout()
        pnlGrafikPenjualan.SuspendLayout()
        pnlPesananMendatang.SuspendLayout()
        CType(dgvPesananMendatang, ComponentModel.ISupportInitialize).BeginInit()
        tlpKartuRingkasan.SuspendLayout()
        pnlBelumLunas.SuspendLayout()
        pnlBelumSelesai.SuspendLayout()
        pnlPesananBesok.SuspendLayout()
        pnlPesananHariIni.SuspendLayout()
        pnlBannerBeranda.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblDeskripsiPesananMendatang
        ' 
        lblDeskripsiPesananMendatang.AutoSize = True
        lblDeskripsiPesananMendatang.BackColor = Color.Transparent
        lblDeskripsiPesananMendatang.Dock = DockStyle.Top
        lblDeskripsiPesananMendatang.Font = New Font("Segoe UI", 9F)
        lblDeskripsiPesananMendatang.ForeColor = Color.FromArgb(CByte(117), CByte(107), CByte(101))
        lblDeskripsiPesananMendatang.Location = New Point(15, 36)
        lblDeskripsiPesananMendatang.Name = "lblDeskripsiPesananMendatang"
        lblDeskripsiPesananMendatang.Size = New Size(340, 15)
        lblDeskripsiPesananMendatang.TabIndex = 1
        lblDeskripsiPesananMendatang.Text = "Pesanan yang perlu dipantau berdasarkan jadwal pengambilan."
        ' 
        ' lblDeskripsiRingkasanPenjualan
        ' 
        lblDeskripsiRingkasanPenjualan.AutoSize = True
        lblDeskripsiRingkasanPenjualan.BackColor = Color.Transparent
        lblDeskripsiRingkasanPenjualan.Dock = DockStyle.Top
        lblDeskripsiRingkasanPenjualan.Font = New Font("Segoe UI", 9F)
        lblDeskripsiRingkasanPenjualan.ForeColor = Color.FromArgb(CByte(117), CByte(107), CByte(101))
        lblDeskripsiRingkasanPenjualan.Location = New Point(15, 36)
        lblDeskripsiRingkasanPenjualan.Name = "lblDeskripsiRingkasanPenjualan"
        lblDeskripsiRingkasanPenjualan.Size = New Size(226, 15)
        lblDeskripsiRingkasanPenjualan.TabIndex = 1
        lblDeskripsiRingkasanPenjualan.Text = "Pantau total penjualan Fitry Homebakery."
        ' 
        ' lblDeskripsiProdukTerlaris
        ' 
        lblDeskripsiProdukTerlaris.AutoSize = True
        lblDeskripsiProdukTerlaris.BackColor = Color.Transparent
        lblDeskripsiProdukTerlaris.Dock = DockStyle.Top
        lblDeskripsiProdukTerlaris.Font = New Font("Segoe UI", 9F)
        lblDeskripsiProdukTerlaris.ForeColor = Color.FromArgb(CByte(117), CByte(107), CByte(101))
        lblDeskripsiProdukTerlaris.Location = New Point(15, 36)
        lblDeskripsiProdukTerlaris.Name = "lblDeskripsiProdukTerlaris"
        lblDeskripsiProdukTerlaris.Size = New Size(268, 15)
        lblDeskripsiProdukTerlaris.TabIndex = 1
        lblDeskripsiProdukTerlaris.Text = "Daftar produk dengan jumlah pesanan terbanyak."
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        pnlSidebar.Controls.Add(btnLogout)
        pnlSidebar.Controls.Add(btnPengaturanAkun)
        pnlSidebar.Controls.Add(btnMenuPesanan)
        pnlSidebar.Controls.Add(btnLaporan)
        pnlSidebar.Controls.Add(btnPembayaran)
        pnlSidebar.Controls.Add(btnDataProduk)
        pnlSidebar.Controls.Add(btnCustomPesanan)
        pnlSidebar.Controls.Add(btnDataPesanan)
        pnlSidebar.Controls.Add(btnTambahPesanan)
        pnlSidebar.Controls.Add(btnBeranda)
        pnlSidebar.Controls.Add(lblNamaUsaha)
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Location = New Point(0, 0)
        pnlSidebar.MinimumSize = New Size(220, 0)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(240, 682)
        pnlSidebar.TabIndex = 0
        ' 
        ' btnLogout
        ' 
        btnLogout.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnLogout.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        btnLogout.Cursor = Cursors.Hand
        btnLogout.FlatAppearance.BorderSize = 0
        btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(96), CByte(68), CByte(58))
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(16, 628)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(210, 45)
        btnLogout.TabIndex = 11
        btnLogout.Text = "Logout"
        btnLogout.TextAlign = ContentAlignment.MiddleLeft
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnPengaturanAkun
        ' 
        btnPengaturanAkun.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        btnPengaturanAkun.Cursor = Cursors.Hand
        btnPengaturanAkun.FlatAppearance.BorderSize = 0
        btnPengaturanAkun.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(96), CByte(68), CByte(58))
        btnPengaturanAkun.FlatStyle = FlatStyle.Flat
        btnPengaturanAkun.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPengaturanAkun.ForeColor = Color.White
        btnPengaturanAkun.Location = New Point(16, 339)
        btnPengaturanAkun.Name = "btnPengaturanAkun"
        btnPengaturanAkun.Size = New Size(210, 45)
        btnPengaturanAkun.TabIndex = 10
        btnPengaturanAkun.Text = "Pengaturan Akun"
        btnPengaturanAkun.TextAlign = ContentAlignment.MiddleLeft
        btnPengaturanAkun.UseVisualStyleBackColor = False
        ' 
        ' btnMenuPesanan
        ' 
        btnMenuPesanan.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        btnMenuPesanan.Cursor = Cursors.Hand
        btnMenuPesanan.FlatAppearance.BorderSize = 0
        btnMenuPesanan.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(96), CByte(68), CByte(58))
        btnMenuPesanan.FlatStyle = FlatStyle.Flat
        btnMenuPesanan.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMenuPesanan.ForeColor = Color.White
        btnMenuPesanan.Location = New Point(16, 121)
        btnMenuPesanan.Name = "btnMenuPesanan"
        btnMenuPesanan.Size = New Size(210, 45)
        btnMenuPesanan.TabIndex = 8
        btnMenuPesanan.Text = "Pesanan   ▼"
        btnMenuPesanan.TextAlign = ContentAlignment.MiddleLeft
        btnMenuPesanan.UseVisualStyleBackColor = False
        ' 
        ' btnLaporan
        ' 
        btnLaporan.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        btnLaporan.Cursor = Cursors.Hand
        btnLaporan.FlatAppearance.BorderSize = 0
        btnLaporan.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(96), CByte(68), CByte(58))
        btnLaporan.FlatStyle = FlatStyle.Flat
        btnLaporan.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLaporan.ForeColor = Color.White
        btnLaporan.Location = New Point(16, 275)
        btnLaporan.Name = "btnLaporan"
        btnLaporan.Size = New Size(210, 45)
        btnLaporan.TabIndex = 9
        btnLaporan.Text = "Laporan"
        btnLaporan.TextAlign = ContentAlignment.MiddleLeft
        btnLaporan.UseVisualStyleBackColor = False
        ' 
        ' btnPembayaran
        ' 
        btnPembayaran.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        btnPembayaran.Cursor = Cursors.Hand
        btnPembayaran.FlatAppearance.BorderSize = 0
        btnPembayaran.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(96), CByte(68), CByte(58))
        btnPembayaran.FlatStyle = FlatStyle.Flat
        btnPembayaran.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPembayaran.ForeColor = Color.White
        btnPembayaran.Location = New Point(16, 223)
        btnPembayaran.Name = "btnPembayaran"
        btnPembayaran.Size = New Size(210, 45)
        btnPembayaran.TabIndex = 6
        btnPembayaran.Text = "Pelunasan"
        btnPembayaran.TextAlign = ContentAlignment.MiddleLeft
        btnPembayaran.UseVisualStyleBackColor = False
        ' 
        ' btnDataProduk
        ' 
        btnDataProduk.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        btnDataProduk.Cursor = Cursors.Hand
        btnDataProduk.FlatAppearance.BorderSize = 0
        btnDataProduk.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(96), CByte(68), CByte(58))
        btnDataProduk.FlatStyle = FlatStyle.Flat
        btnDataProduk.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDataProduk.ForeColor = Color.White
        btnDataProduk.Location = New Point(16, 172)
        btnDataProduk.Name = "btnDataProduk"
        btnDataProduk.Size = New Size(210, 45)
        btnDataProduk.TabIndex = 5
        btnDataProduk.Text = "Data Produk"
        btnDataProduk.TextAlign = ContentAlignment.MiddleLeft
        btnDataProduk.UseVisualStyleBackColor = False
        ' 
        ' btnCustomPesanan
        ' 
        btnCustomPesanan.BackColor = Color.FromArgb(CByte(58), CByte(40), CByte(34))
        btnCustomPesanan.Cursor = Cursors.Hand
        btnCustomPesanan.FlatAppearance.BorderSize = 0
        btnCustomPesanan.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(96), CByte(68), CByte(58))
        btnCustomPesanan.FlatStyle = FlatStyle.Flat
        btnCustomPesanan.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCustomPesanan.ForeColor = Color.White
        btnCustomPesanan.Location = New Point(16, 223)
        btnCustomPesanan.Name = "btnCustomPesanan"
        btnCustomPesanan.Padding = New Padding(20, 0, 0, 0)
        btnCustomPesanan.Size = New Size(210, 45)
        btnCustomPesanan.TabIndex = 4
        btnCustomPesanan.Text = "Custom Pesanan"
        btnCustomPesanan.TextAlign = ContentAlignment.MiddleLeft
        btnCustomPesanan.UseVisualStyleBackColor = False
        btnCustomPesanan.Visible = False
        ' 
        ' btnDataPesanan
        ' 
        btnDataPesanan.BackColor = Color.FromArgb(CByte(58), CByte(40), CByte(34))
        btnDataPesanan.Cursor = Cursors.Hand
        btnDataPesanan.FlatAppearance.BorderSize = 0
        btnDataPesanan.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(96), CByte(68), CByte(58))
        btnDataPesanan.FlatStyle = FlatStyle.Flat
        btnDataPesanan.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDataPesanan.ForeColor = Color.White
        btnDataPesanan.Location = New Point(16, 172)
        btnDataPesanan.Name = "btnDataPesanan"
        btnDataPesanan.Padding = New Padding(20, 0, 0, 0)
        btnDataPesanan.Size = New Size(210, 45)
        btnDataPesanan.TabIndex = 3
        btnDataPesanan.Text = "Data Pesanan"
        btnDataPesanan.TextAlign = ContentAlignment.MiddleLeft
        btnDataPesanan.UseVisualStyleBackColor = False
        btnDataPesanan.Visible = False
        ' 
        ' btnTambahPesanan
        ' 
        btnTambahPesanan.BackColor = Color.FromArgb(CByte(58), CByte(40), CByte(34))
        btnTambahPesanan.Cursor = Cursors.Hand
        btnTambahPesanan.FlatAppearance.BorderSize = 0
        btnTambahPesanan.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(96), CByte(68), CByte(58))
        btnTambahPesanan.FlatStyle = FlatStyle.Flat
        btnTambahPesanan.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTambahPesanan.ForeColor = Color.White
        btnTambahPesanan.Location = New Point(16, 121)
        btnTambahPesanan.Name = "btnTambahPesanan"
        btnTambahPesanan.Padding = New Padding(20, 0, 0, 0)
        btnTambahPesanan.Size = New Size(210, 45)
        btnTambahPesanan.TabIndex = 2
        btnTambahPesanan.Text = "Tambah Pesanan"
        btnTambahPesanan.TextAlign = ContentAlignment.MiddleLeft
        btnTambahPesanan.UseVisualStyleBackColor = False
        btnTambahPesanan.Visible = False
        ' 
        ' btnBeranda
        ' 
        btnBeranda.BackColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        btnBeranda.Cursor = Cursors.Hand
        btnBeranda.FlatAppearance.BorderSize = 0
        btnBeranda.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(96), CByte(68), CByte(58))
        btnBeranda.FlatStyle = FlatStyle.Flat
        btnBeranda.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBeranda.ForeColor = Color.White
        btnBeranda.Location = New Point(16, 70)
        btnBeranda.Name = "btnBeranda"
        btnBeranda.Size = New Size(210, 45)
        btnBeranda.TabIndex = 1
        btnBeranda.Text = "Beranda"
        btnBeranda.TextAlign = ContentAlignment.MiddleLeft
        btnBeranda.UseVisualStyleBackColor = False
        ' 
        ' lblNamaUsaha
        ' 
        lblNamaUsaha.AutoSize = True
        lblNamaUsaha.Cursor = Cursors.Hand
        lblNamaUsaha.FlatStyle = FlatStyle.Flat
        lblNamaUsaha.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNamaUsaha.ForeColor = Color.White
        lblNamaUsaha.Location = New Point(16, 23)
        lblNamaUsaha.Name = "lblNamaUsaha"
        lblNamaUsaha.Size = New Size(145, 19)
        lblNamaUsaha.TabIndex = 0
        lblNamaUsaha.Text = "FITRY HOMEBAKERY"
        lblNamaUsaha.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        pnlHeader.Controls.Add(lblJudulHalaman)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(240, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(842, 70)
        pnlHeader.TabIndex = 1
        ' 
        ' lblJudulHalaman
        ' 
        lblJudulHalaman.AutoSize = True
        lblJudulHalaman.Font = New Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulHalaman.ForeColor = Color.White
        lblJudulHalaman.Location = New Point(16, 13)
        lblJudulHalaman.Name = "lblJudulHalaman"
        lblJudulHalaman.Size = New Size(99, 30)
        lblJudulHalaman.TabIndex = 0
        lblJudulHalaman.Text = "Beranda"
        ' 
        ' pnlContent
        ' 
        pnlContent.AutoScroll = True
        pnlContent.AutoScrollMargin = New Size(0, 24)
        pnlContent.BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(238))
        pnlContent.Controls.Add(pnlProdukTerlaris)
        pnlContent.Controls.Add(pnlRingkasanPenjualan)
        pnlContent.Controls.Add(pnlPesananMendatang)
        pnlContent.Controls.Add(tlpKartuRingkasan)
        pnlContent.Controls.Add(flpKartuRingkasan)
        pnlContent.Controls.Add(lblRingkasanAktivitas)
        pnlContent.Controls.Add(pnlBannerBeranda)
        pnlContent.Dock = DockStyle.Fill
        pnlContent.Location = New Point(240, 70)
        pnlContent.Name = "pnlContent"
        pnlContent.Size = New Size(842, 612)
        pnlContent.TabIndex = 2
        ' 
        ' pnlProdukTerlaris
        ' 
        pnlProdukTerlaris.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlProdukTerlaris.BackColor = Color.White
        pnlProdukTerlaris.Controls.Add(lblBelumAdaProduk)
        pnlProdukTerlaris.Controls.Add(dgvProdukTerlaris)
        pnlProdukTerlaris.Controls.Add(lblDeskripsiProdukTerlaris)
        pnlProdukTerlaris.Controls.Add(lblJudulProdukTerlaris)
        pnlProdukTerlaris.Location = New Point(24, 1153)
        pnlProdukTerlaris.Name = "pnlProdukTerlaris"
        pnlProdukTerlaris.Padding = New Padding(15)
        pnlProdukTerlaris.Size = New Size(768, 276)
        pnlProdukTerlaris.TabIndex = 6
        ' 
        ' lblBelumAdaProduk
        ' 
        lblBelumAdaProduk.Anchor = AnchorStyles.Top
        lblBelumAdaProduk.BackColor = Color.Transparent
        lblBelumAdaProduk.ForeColor = Color.FromArgb(CByte(117), CByte(107), CByte(101))
        lblBelumAdaProduk.Location = New Point(171, 130)
        lblBelumAdaProduk.Name = "lblBelumAdaProduk"
        lblBelumAdaProduk.Size = New Size(425, 38)
        lblBelumAdaProduk.TabIndex = 4
        lblBelumAdaProduk.Text = "Belum ada data produk terlaris."
        lblBelumAdaProduk.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' dgvProdukTerlaris
        ' 
        dgvProdukTerlaris.AllowUserToAddRows = False
        dgvProdukTerlaris.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(238))
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle1.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        dgvProdukTerlaris.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvProdukTerlaris.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvProdukTerlaris.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvProdukTerlaris.BackgroundColor = Color.White
        dgvProdukTerlaris.BorderStyle = BorderStyle.None
        dgvProdukTerlaris.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 10F)
        DataGridViewCellStyle2.ForeColor = Color.White
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvProdukTerlaris.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvProdukTerlaris.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvProdukTerlaris.Columns.AddRange(New DataGridViewColumn() {No, NamaProduk, JumlahTerjual})
        DataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = Color.White
        DataGridViewCellStyle6.Font = New Font("Segoe UI", 10F)
        DataGridViewCellStyle6.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        DataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(CByte(233), CByte(222), CByte(211))
        DataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        DataGridViewCellStyle6.WrapMode = DataGridViewTriState.True
        dgvProdukTerlaris.DefaultCellStyle = DataGridViewCellStyle6
        dgvProdukTerlaris.EnableHeadersVisualStyles = False
        dgvProdukTerlaris.GridColor = Color.FromArgb(CByte(233), CByte(222), CByte(211))
        dgvProdukTerlaris.Location = New Point(15, 72)
        dgvProdukTerlaris.MultiSelect = False
        dgvProdukTerlaris.Name = "dgvProdukTerlaris"
        dgvProdukTerlaris.ReadOnly = True
        dgvProdukTerlaris.RowHeadersVisible = False
        dgvProdukTerlaris.RowHeadersWidth = 62
        dgvProdukTerlaris.RowTemplate.Height = 36
        dgvProdukTerlaris.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvProdukTerlaris.Size = New Size(738, 190)
        dgvProdukTerlaris.TabIndex = 2
        ' 
        ' No
        ' 
        No.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter
        No.DefaultCellStyle = DataGridViewCellStyle3
        No.HeaderText = "No."
        No.MinimumWidth = 8
        No.Name = "No"
        No.ReadOnly = True
        No.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' NamaProduk
        ' 
        NamaProduk.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft
        NamaProduk.DefaultCellStyle = DataGridViewCellStyle4
        NamaProduk.HeaderText = "Nama Produk"
        NamaProduk.MinimumWidth = 8
        NamaProduk.Name = "NamaProduk"
        NamaProduk.ReadOnly = True
        NamaProduk.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' JumlahTerjual
        ' 
        JumlahTerjual.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter
        JumlahTerjual.DefaultCellStyle = DataGridViewCellStyle5
        JumlahTerjual.HeaderText = "Jumlah Terjual"
        JumlahTerjual.MinimumWidth = 8
        JumlahTerjual.Name = "JumlahTerjual"
        JumlahTerjual.ReadOnly = True
        JumlahTerjual.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' lblJudulProdukTerlaris
        ' 
        lblJudulProdukTerlaris.AutoSize = True
        lblJudulProdukTerlaris.BackColor = Color.Transparent
        lblJudulProdukTerlaris.Dock = DockStyle.Top
        lblJudulProdukTerlaris.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulProdukTerlaris.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        lblJudulProdukTerlaris.Location = New Point(15, 15)
        lblJudulProdukTerlaris.Name = "lblJudulProdukTerlaris"
        lblJudulProdukTerlaris.Size = New Size(124, 21)
        lblJudulProdukTerlaris.TabIndex = 0
        lblJudulProdukTerlaris.Text = "Produk Terlaris"
        lblJudulProdukTerlaris.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlRingkasanPenjualan
        ' 
        pnlRingkasanPenjualan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlRingkasanPenjualan.BackColor = Color.White
        pnlRingkasanPenjualan.Controls.Add(pnlGrafikPenjualan)
        pnlRingkasanPenjualan.Controls.Add(cmbPeriodePenjualan)
        pnlRingkasanPenjualan.Controls.Add(lblPeriodePenjualan)
        pnlRingkasanPenjualan.Controls.Add(lblNominalPenjualan)
        pnlRingkasanPenjualan.Controls.Add(lblTotalPenjualan)
        pnlRingkasanPenjualan.Controls.Add(lblDeskripsiRingkasanPenjualan)
        pnlRingkasanPenjualan.Controls.Add(lblJudulRingkasanPenjualan)
        pnlRingkasanPenjualan.Location = New Point(24, 664)
        pnlRingkasanPenjualan.Name = "pnlRingkasanPenjualan"
        pnlRingkasanPenjualan.Padding = New Padding(15)
        pnlRingkasanPenjualan.Size = New Size(768, 473)
        pnlRingkasanPenjualan.TabIndex = 5
        ' 
        ' pnlGrafikPenjualan
        ' 
        pnlGrafikPenjualan.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        pnlGrafikPenjualan.BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(238))
        pnlGrafikPenjualan.Controls.Add(lblKeteranganGrafik)
        pnlGrafikPenjualan.Controls.Add(pnlBatangPenjualan4)
        pnlGrafikPenjualan.Controls.Add(pnlBatangPenjualan3)
        pnlGrafikPenjualan.Controls.Add(pnlBatangPenjualan2)
        pnlGrafikPenjualan.Controls.Add(pnlBatangPenjualan1)
        pnlGrafikPenjualan.Controls.Add(lblJudulGrafikPenjualan)
        pnlGrafikPenjualan.Location = New Point(15, 187)
        pnlGrafikPenjualan.Name = "pnlGrafikPenjualan"
        pnlGrafikPenjualan.Size = New Size(738, 274)
        pnlGrafikPenjualan.TabIndex = 6
        ' 
        ' lblKeteranganGrafik
        ' 
        lblKeteranganGrafik.AutoSize = True
        lblKeteranganGrafik.BackColor = Color.Transparent
        lblKeteranganGrafik.Font = New Font("Segoe UI", 9F)
        lblKeteranganGrafik.ForeColor = Color.FromArgb(CByte(117), CByte(107), CByte(101))
        lblKeteranganGrafik.Location = New Point(15, 44)
        lblKeteranganGrafik.Name = "lblKeteranganGrafik"
        lblKeteranganGrafik.Size = New Size(225, 15)
        lblKeteranganGrafik.TabIndex = 7
        lblKeteranganGrafik.Text = "Visualisasi penjualan berdasarkan periode"
        ' 
        ' pnlBatangPenjualan4
        ' 
        pnlBatangPenjualan4.Anchor = AnchorStyles.Bottom
        pnlBatangPenjualan4.BackColor = Color.FromArgb(CByte(184), CByte(111), CByte(82))
        pnlBatangPenjualan4.Location = New Point(552, 138)
        pnlBatangPenjualan4.Name = "pnlBatangPenjualan4"
        pnlBatangPenjualan4.Size = New Size(35, 113)
        pnlBatangPenjualan4.TabIndex = 4
        ' 
        ' pnlBatangPenjualan3
        ' 
        pnlBatangPenjualan3.Anchor = AnchorStyles.Bottom
        pnlBatangPenjualan3.BackColor = Color.FromArgb(CByte(184), CByte(111), CByte(82))
        pnlBatangPenjualan3.Location = New Point(408, 215)
        pnlBatangPenjualan3.Name = "pnlBatangPenjualan3"
        pnlBatangPenjualan3.Size = New Size(35, 36)
        pnlBatangPenjualan3.TabIndex = 3
        ' 
        ' pnlBatangPenjualan2
        ' 
        pnlBatangPenjualan2.Anchor = AnchorStyles.Bottom
        pnlBatangPenjualan2.BackColor = Color.FromArgb(CByte(184), CByte(111), CByte(82))
        pnlBatangPenjualan2.Location = New Point(280, 154)
        pnlBatangPenjualan2.Name = "pnlBatangPenjualan2"
        pnlBatangPenjualan2.Size = New Size(35, 97)
        pnlBatangPenjualan2.TabIndex = 2
        ' 
        ' pnlBatangPenjualan1
        ' 
        pnlBatangPenjualan1.Anchor = AnchorStyles.Bottom
        pnlBatangPenjualan1.BackColor = Color.FromArgb(CByte(184), CByte(111), CByte(82))
        pnlBatangPenjualan1.Location = New Point(136, 186)
        pnlBatangPenjualan1.Name = "pnlBatangPenjualan1"
        pnlBatangPenjualan1.Size = New Size(35, 65)
        pnlBatangPenjualan1.TabIndex = 1
        ' 
        ' lblJudulGrafikPenjualan
        ' 
        lblJudulGrafikPenjualan.AutoSize = True
        lblJudulGrafikPenjualan.BackColor = Color.Transparent
        lblJudulGrafikPenjualan.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulGrafikPenjualan.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        lblJudulGrafikPenjualan.Location = New Point(15, 12)
        lblJudulGrafikPenjualan.Name = "lblJudulGrafikPenjualan"
        lblJudulGrafikPenjualan.Size = New Size(119, 19)
        lblJudulGrafikPenjualan.TabIndex = 0
        lblJudulGrafikPenjualan.Text = "Grafik Penjualan"
        ' 
        ' cmbPeriodePenjualan
        ' 
        cmbPeriodePenjualan.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        cmbPeriodePenjualan.BackColor = Color.White
        cmbPeriodePenjualan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPeriodePenjualan.Font = New Font("Segoe UI", 9F)
        cmbPeriodePenjualan.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        cmbPeriodePenjualan.FormattingEnabled = True
        cmbPeriodePenjualan.Items.AddRange(New Object() {"Hari Ini", "Minggu Ini", "Bulan Ini", "Bulan Lalu", "Tahun Ini"})
        cmbPeriodePenjualan.Location = New Point(603, 18)
        cmbPeriodePenjualan.Name = "cmbPeriodePenjualan"
        cmbPeriodePenjualan.Size = New Size(150, 23)
        cmbPeriodePenjualan.TabIndex = 5
        ' 
        ' lblPeriodePenjualan
        ' 
        lblPeriodePenjualan.AutoSize = True
        lblPeriodePenjualan.BackColor = Color.Transparent
        lblPeriodePenjualan.Font = New Font("Segoe UI", 9F)
        lblPeriodePenjualan.ForeColor = Color.FromArgb(CByte(117), CByte(107), CByte(101))
        lblPeriodePenjualan.Location = New Point(15, 159)
        lblPeriodePenjualan.Name = "lblPeriodePenjualan"
        lblPeriodePenjualan.Size = New Size(167, 15)
        lblPeriodePenjualan.TabIndex = 4
        lblPeriodePenjualan.Text = "Akumulasi penjualan bulan ini"
        ' 
        ' lblNominalPenjualan
        ' 
        lblNominalPenjualan.AutoSize = True
        lblNominalPenjualan.BackColor = Color.Transparent
        lblNominalPenjualan.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNominalPenjualan.ForeColor = Color.FromArgb(CByte(184), CByte(111), CByte(82))
        lblNominalPenjualan.Location = New Point(15, 105)
        lblNominalPenjualan.Name = "lblNominalPenjualan"
        lblNominalPenjualan.Size = New Size(68, 37)
        lblNominalPenjualan.TabIndex = 3
        lblNominalPenjualan.Text = "Rp0"
        ' 
        ' lblTotalPenjualan
        ' 
        lblTotalPenjualan.AutoSize = True
        lblTotalPenjualan.BackColor = Color.Transparent
        lblTotalPenjualan.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotalPenjualan.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        lblTotalPenjualan.Location = New Point(15, 80)
        lblTotalPenjualan.Name = "lblTotalPenjualan"
        lblTotalPenjualan.Size = New Size(111, 19)
        lblTotalPenjualan.TabIndex = 2
        lblTotalPenjualan.Text = "Total Penjualan"
        ' 
        ' lblJudulRingkasanPenjualan
        ' 
        lblJudulRingkasanPenjualan.AutoSize = True
        lblJudulRingkasanPenjualan.BackColor = Color.Transparent
        lblJudulRingkasanPenjualan.Dock = DockStyle.Top
        lblJudulRingkasanPenjualan.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulRingkasanPenjualan.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        lblJudulRingkasanPenjualan.Location = New Point(15, 15)
        lblJudulRingkasanPenjualan.Name = "lblJudulRingkasanPenjualan"
        lblJudulRingkasanPenjualan.Size = New Size(170, 21)
        lblJudulRingkasanPenjualan.TabIndex = 0
        lblJudulRingkasanPenjualan.Text = "Ringkasan Penjualan"
        lblJudulRingkasanPenjualan.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlPesananMendatang
        ' 
        pnlPesananMendatang.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlPesananMendatang.BackColor = Color.White
        pnlPesananMendatang.Controls.Add(lblBelumAdaPesanan)
        pnlPesananMendatang.Controls.Add(dgvPesananMendatang)
        pnlPesananMendatang.Controls.Add(lblDeskripsiPesananMendatang)
        pnlPesananMendatang.Controls.Add(lblJudulPesananMendatang)
        pnlPesananMendatang.Location = New Point(24, 352)
        pnlPesananMendatang.Name = "pnlPesananMendatang"
        pnlPesananMendatang.Padding = New Padding(15)
        pnlPesananMendatang.Size = New Size(768, 296)
        pnlPesananMendatang.TabIndex = 4
        ' 
        ' lblBelumAdaPesanan
        ' 
        lblBelumAdaPesanan.Anchor = AnchorStyles.Top
        lblBelumAdaPesanan.BackColor = Color.Transparent
        lblBelumAdaPesanan.ForeColor = Color.FromArgb(CByte(117), CByte(107), CByte(101))
        lblBelumAdaPesanan.Location = New Point(171, 130)
        lblBelumAdaPesanan.Name = "lblBelumAdaPesanan"
        lblBelumAdaPesanan.Size = New Size(425, 38)
        lblBelumAdaPesanan.TabIndex = 3
        lblBelumAdaPesanan.Text = "Belum ada pesanan mendatang."
        lblBelumAdaPesanan.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' dgvPesananMendatang
        ' 
        dgvPesananMendatang.AllowUserToAddRows = False
        dgvPesananMendatang.AllowUserToDeleteRows = False
        DataGridViewCellStyle7.BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(238))
        DataGridViewCellStyle7.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle7.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        dgvPesananMendatang.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle7
        dgvPesananMendatang.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvPesananMendatang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvPesananMendatang.BackgroundColor = Color.White
        dgvPesananMendatang.BorderStyle = BorderStyle.None
        dgvPesananMendatang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle8.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        DataGridViewCellStyle8.Font = New Font("Segoe UI", 10F)
        DataGridViewCellStyle8.ForeColor = Color.White
        DataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        DataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = DataGridViewTriState.False
        dgvPesananMendatang.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle8
        dgvPesananMendatang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPesananMendatang.Columns.AddRange(New DataGridViewColumn() {NoPesanan, NamaPelanggan, Produk, Jumlah, TanggalAmbil, JamAmbil, StatusPesanan})
        DataGridViewCellStyle16.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle16.BackColor = Color.White
        DataGridViewCellStyle16.Font = New Font("Segoe UI", 10F)
        DataGridViewCellStyle16.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        DataGridViewCellStyle16.SelectionBackColor = Color.FromArgb(CByte(233), CByte(222), CByte(211))
        DataGridViewCellStyle16.SelectionForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        DataGridViewCellStyle16.WrapMode = DataGridViewTriState.True
        dgvPesananMendatang.DefaultCellStyle = DataGridViewCellStyle16
        dgvPesananMendatang.EnableHeadersVisualStyles = False
        dgvPesananMendatang.GridColor = Color.FromArgb(CByte(233), CByte(222), CByte(211))
        dgvPesananMendatang.Location = New Point(15, 72)
        dgvPesananMendatang.MultiSelect = False
        dgvPesananMendatang.Name = "dgvPesananMendatang"
        dgvPesananMendatang.ReadOnly = True
        dgvPesananMendatang.RowHeadersVisible = False
        dgvPesananMendatang.RowHeadersWidth = 62
        dgvPesananMendatang.RowTemplate.Height = 36
        dgvPesananMendatang.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPesananMendatang.Size = New Size(738, 209)
        dgvPesananMendatang.TabIndex = 2
        ' 
        ' NoPesanan
        ' 
        NoPesanan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleCenter
        NoPesanan.DefaultCellStyle = DataGridViewCellStyle9
        NoPesanan.HeaderText = "No. Pesanan"
        NoPesanan.MinimumWidth = 8
        NoPesanan.Name = "NoPesanan"
        NoPesanan.ReadOnly = True
        ' 
        ' NamaPelanggan
        ' 
        NamaPelanggan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        NamaPelanggan.DataPropertyName = "nama_pelanggan"
        DataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft
        NamaPelanggan.DefaultCellStyle = DataGridViewCellStyle10
        NamaPelanggan.HeaderText = "Nama Pelanggan"
        NamaPelanggan.MinimumWidth = 8
        NamaPelanggan.Name = "NamaPelanggan"
        NamaPelanggan.ReadOnly = True
        ' 
        ' Produk
        ' 
        Produk.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft
        Produk.DefaultCellStyle = DataGridViewCellStyle11
        Produk.HeaderText = "Produk"
        Produk.MinimumWidth = 8
        Produk.Name = "Produk"
        Produk.ReadOnly = True
        ' 
        ' Jumlah
        ' 
        Jumlah.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleCenter
        Jumlah.DefaultCellStyle = DataGridViewCellStyle12
        Jumlah.HeaderText = "Jumlah"
        Jumlah.MinimumWidth = 8
        Jumlah.Name = "Jumlah"
        Jumlah.ReadOnly = True
        ' 
        ' TanggalAmbil
        ' 
        TanggalAmbil.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleCenter
        TanggalAmbil.DefaultCellStyle = DataGridViewCellStyle13
        TanggalAmbil.HeaderText = "Tanggal Pengambilan"
        TanggalAmbil.MinimumWidth = 8
        TanggalAmbil.Name = "TanggalAmbil"
        TanggalAmbil.ReadOnly = True
        ' 
        ' JamAmbil
        ' 
        JamAmbil.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleCenter
        JamAmbil.DefaultCellStyle = DataGridViewCellStyle14
        JamAmbil.HeaderText = "Jam Pengambilan"
        JamAmbil.MinimumWidth = 8
        JamAmbil.Name = "JamAmbil"
        JamAmbil.ReadOnly = True
        ' 
        ' StatusPesanan
        ' 
        StatusPesanan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleCenter
        StatusPesanan.DefaultCellStyle = DataGridViewCellStyle15
        StatusPesanan.HeaderText = "Status Pesanan"
        StatusPesanan.MinimumWidth = 8
        StatusPesanan.Name = "StatusPesanan"
        StatusPesanan.ReadOnly = True
        ' 
        ' lblJudulPesananMendatang
        ' 
        lblJudulPesananMendatang.AutoSize = True
        lblJudulPesananMendatang.BackColor = Color.Transparent
        lblJudulPesananMendatang.Dock = DockStyle.Top
        lblJudulPesananMendatang.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulPesananMendatang.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        lblJudulPesananMendatang.Location = New Point(15, 15)
        lblJudulPesananMendatang.Name = "lblJudulPesananMendatang"
        lblJudulPesananMendatang.Size = New Size(166, 21)
        lblJudulPesananMendatang.TabIndex = 0
        lblJudulPesananMendatang.Text = "Pesanan Mendatang"
        lblJudulPesananMendatang.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' tlpKartuRingkasan
        ' 
        tlpKartuRingkasan.ColumnCount = 2
        tlpKartuRingkasan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlpKartuRingkasan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        tlpKartuRingkasan.Controls.Add(pnlBelumLunas, 1, 1)
        tlpKartuRingkasan.Controls.Add(pnlBelumSelesai, 0, 1)
        tlpKartuRingkasan.Controls.Add(pnlPesananBesok, 1, 0)
        tlpKartuRingkasan.Controls.Add(pnlPesananHariIni, 0, 0)
        tlpKartuRingkasan.Dock = DockStyle.Top
        tlpKartuRingkasan.Location = New Point(0, 85)
        tlpKartuRingkasan.Name = "tlpKartuRingkasan"
        tlpKartuRingkasan.Padding = New Padding(24, 16, 24, 0)
        tlpKartuRingkasan.RowCount = 2
        tlpKartuRingkasan.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        tlpKartuRingkasan.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        tlpKartuRingkasan.Size = New Size(825, 286)
        tlpKartuRingkasan.TabIndex = 3
        ' 
        ' pnlBelumLunas
        ' 
        pnlBelumLunas.BackColor = Color.White
        pnlBelumLunas.Controls.Add(lblKeteranganBelumLunas)
        pnlBelumLunas.Controls.Add(lblNamaBelumLunas)
        pnlBelumLunas.Controls.Add(lblAngkaBelumLunas)
        pnlBelumLunas.Dock = DockStyle.Fill
        pnlBelumLunas.Location = New Point(418, 157)
        pnlBelumLunas.Margin = New Padding(6)
        pnlBelumLunas.Name = "pnlBelumLunas"
        pnlBelumLunas.Padding = New Padding(15, 12, 15, 12)
        pnlBelumLunas.Size = New Size(377, 123)
        pnlBelumLunas.TabIndex = 5
        ' 
        ' lblKeteranganBelumLunas
        ' 
        lblKeteranganBelumLunas.Dock = DockStyle.Bottom
        lblKeteranganBelumLunas.Font = New Font("Segoe UI", 9F)
        lblKeteranganBelumLunas.ForeColor = Color.FromArgb(CByte(180), CByte(110), CByte(0))
        lblKeteranganBelumLunas.Location = New Point(15, 81)
        lblKeteranganBelumLunas.Name = "lblKeteranganBelumLunas"
        lblKeteranganBelumLunas.Size = New Size(347, 30)
        lblKeteranganBelumLunas.TabIndex = 1
        lblKeteranganBelumLunas.Text = "Pesanan masih memiliki tagihan"
        ' 
        ' lblNamaBelumLunas
        ' 
        lblNamaBelumLunas.Dock = DockStyle.Top
        lblNamaBelumLunas.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNamaBelumLunas.ForeColor = Color.FromArgb(CByte(180), CByte(110), CByte(0))
        lblNamaBelumLunas.Location = New Point(15, 12)
        lblNamaBelumLunas.Name = "lblNamaBelumLunas"
        lblNamaBelumLunas.Size = New Size(347, 30)
        lblNamaBelumLunas.TabIndex = 0
        lblNamaBelumLunas.Text = "Belum Lunas"
        ' 
        ' lblAngkaBelumLunas
        ' 
        lblAngkaBelumLunas.AutoSize = True
        lblAngkaBelumLunas.BackColor = Color.Transparent
        lblAngkaBelumLunas.Font = New Font("Segoe UI", 22F, FontStyle.Bold)
        lblAngkaBelumLunas.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        lblAngkaBelumLunas.Location = New Point(18, 31)
        lblAngkaBelumLunas.Name = "lblAngkaBelumLunas"
        lblAngkaBelumLunas.Size = New Size(35, 41)
        lblAngkaBelumLunas.TabIndex = 2
        lblAngkaBelumLunas.Text = "0"
        ' 
        ' pnlBelumSelesai
        ' 
        pnlBelumSelesai.BackColor = Color.White
        pnlBelumSelesai.Controls.Add(lblKeteranganBelumSelesai)
        pnlBelumSelesai.Controls.Add(lblNamaBelumSelesai)
        pnlBelumSelesai.Controls.Add(lblAngkaBelumSelesai)
        pnlBelumSelesai.Dock = DockStyle.Fill
        pnlBelumSelesai.Location = New Point(30, 157)
        pnlBelumSelesai.Margin = New Padding(6)
        pnlBelumSelesai.Name = "pnlBelumSelesai"
        pnlBelumSelesai.Padding = New Padding(15, 12, 15, 12)
        pnlBelumSelesai.Size = New Size(376, 123)
        pnlBelumSelesai.TabIndex = 4
        ' 
        ' lblKeteranganBelumSelesai
        ' 
        lblKeteranganBelumSelesai.Dock = DockStyle.Bottom
        lblKeteranganBelumSelesai.Font = New Font("Segoe UI", 9F)
        lblKeteranganBelumSelesai.ForeColor = Color.FromArgb(CByte(117), CByte(107), CByte(101))
        lblKeteranganBelumSelesai.Location = New Point(15, 81)
        lblKeteranganBelumSelesai.Name = "lblKeteranganBelumSelesai"
        lblKeteranganBelumSelesai.Size = New Size(346, 30)
        lblKeteranganBelumSelesai.TabIndex = 1
        lblKeteranganBelumSelesai.Text = "Pesanan perlu dikerjakan"
        ' 
        ' lblNamaBelumSelesai
        ' 
        lblNamaBelumSelesai.Dock = DockStyle.Top
        lblNamaBelumSelesai.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNamaBelumSelesai.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblNamaBelumSelesai.Location = New Point(15, 12)
        lblNamaBelumSelesai.Name = "lblNamaBelumSelesai"
        lblNamaBelumSelesai.Size = New Size(346, 30)
        lblNamaBelumSelesai.TabIndex = 0
        lblNamaBelumSelesai.Text = "Belum Selesai"
        ' 
        ' lblAngkaBelumSelesai
        ' 
        lblAngkaBelumSelesai.AutoSize = True
        lblAngkaBelumSelesai.BackColor = Color.Transparent
        lblAngkaBelumSelesai.Font = New Font("Segoe UI", 22F, FontStyle.Bold)
        lblAngkaBelumSelesai.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        lblAngkaBelumSelesai.Location = New Point(18, 31)
        lblAngkaBelumSelesai.Name = "lblAngkaBelumSelesai"
        lblAngkaBelumSelesai.Size = New Size(35, 41)
        lblAngkaBelumSelesai.TabIndex = 2
        lblAngkaBelumSelesai.Text = "0"
        ' 
        ' pnlPesananBesok
        ' 
        pnlPesananBesok.BackColor = Color.White
        pnlPesananBesok.Controls.Add(lblKeteranganPesananBesok)
        pnlPesananBesok.Controls.Add(lblNamaPesananBesok)
        pnlPesananBesok.Controls.Add(lblAngkaPesananBesok)
        pnlPesananBesok.Dock = DockStyle.Fill
        pnlPesananBesok.Location = New Point(418, 22)
        pnlPesananBesok.Margin = New Padding(6)
        pnlPesananBesok.Name = "pnlPesananBesok"
        pnlPesananBesok.Padding = New Padding(15, 12, 15, 12)
        pnlPesananBesok.Size = New Size(377, 123)
        pnlPesananBesok.TabIndex = 3
        ' 
        ' lblKeteranganPesananBesok
        ' 
        lblKeteranganPesananBesok.Dock = DockStyle.Bottom
        lblKeteranganPesananBesok.Font = New Font("Segoe UI", 9F)
        lblKeteranganPesananBesok.ForeColor = Color.FromArgb(CByte(117), CByte(107), CByte(101))
        lblKeteranganPesananBesok.Location = New Point(15, 81)
        lblKeteranganPesananBesok.Name = "lblKeteranganPesananBesok"
        lblKeteranganPesananBesok.Size = New Size(347, 30)
        lblKeteranganPesananBesok.TabIndex = 1
        lblKeteranganPesananBesok.Text = "Jadwal pengambilan besok"
        ' 
        ' lblNamaPesananBesok
        ' 
        lblNamaPesananBesok.Dock = DockStyle.Top
        lblNamaPesananBesok.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNamaPesananBesok.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblNamaPesananBesok.Location = New Point(15, 12)
        lblNamaPesananBesok.Name = "lblNamaPesananBesok"
        lblNamaPesananBesok.Size = New Size(347, 30)
        lblNamaPesananBesok.TabIndex = 0
        lblNamaPesananBesok.Text = "Pesanan Besok"
        ' 
        ' lblAngkaPesananBesok
        ' 
        lblAngkaPesananBesok.AutoSize = True
        lblAngkaPesananBesok.BackColor = Color.Transparent
        lblAngkaPesananBesok.Font = New Font("Segoe UI", 22F, FontStyle.Bold)
        lblAngkaPesananBesok.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        lblAngkaPesananBesok.Location = New Point(18, 29)
        lblAngkaPesananBesok.Name = "lblAngkaPesananBesok"
        lblAngkaPesananBesok.Size = New Size(35, 41)
        lblAngkaPesananBesok.TabIndex = 2
        lblAngkaPesananBesok.Text = "0"
        ' 
        ' pnlPesananHariIni
        ' 
        pnlPesananHariIni.BackColor = Color.White
        pnlPesananHariIni.Controls.Add(lblKeteranganPesananHariIni)
        pnlPesananHariIni.Controls.Add(lblNamaPesananHariIni)
        pnlPesananHariIni.Controls.Add(lblAngkaPesananHariIni)
        pnlPesananHariIni.Dock = DockStyle.Fill
        pnlPesananHariIni.Location = New Point(30, 22)
        pnlPesananHariIni.Margin = New Padding(6)
        pnlPesananHariIni.Name = "pnlPesananHariIni"
        pnlPesananHariIni.Padding = New Padding(15, 12, 15, 12)
        pnlPesananHariIni.Size = New Size(376, 123)
        pnlPesananHariIni.TabIndex = 0
        ' 
        ' lblKeteranganPesananHariIni
        ' 
        lblKeteranganPesananHariIni.Dock = DockStyle.Bottom
        lblKeteranganPesananHariIni.Font = New Font("Segoe UI", 9F)
        lblKeteranganPesananHariIni.ForeColor = Color.FromArgb(CByte(117), CByte(107), CByte(101))
        lblKeteranganPesananHariIni.Location = New Point(15, 81)
        lblKeteranganPesananHariIni.Name = "lblKeteranganPesananHariIni"
        lblKeteranganPesananHariIni.Size = New Size(346, 30)
        lblKeteranganPesananHariIni.TabIndex = 1
        lblKeteranganPesananHariIni.Text = "Pesanan masuk hari ini"
        ' 
        ' lblNamaPesananHariIni
        ' 
        lblNamaPesananHariIni.Dock = DockStyle.Top
        lblNamaPesananHariIni.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNamaPesananHariIni.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblNamaPesananHariIni.Location = New Point(15, 12)
        lblNamaPesananHariIni.Name = "lblNamaPesananHariIni"
        lblNamaPesananHariIni.Size = New Size(346, 30)
        lblNamaPesananHariIni.TabIndex = 0
        lblNamaPesananHariIni.Text = "Pesanan Hari Ini"
        ' 
        ' lblAngkaPesananHariIni
        ' 
        lblAngkaPesananHariIni.AutoSize = True
        lblAngkaPesananHariIni.BackColor = Color.Transparent
        lblAngkaPesananHariIni.Font = New Font("Segoe UI", 22F, FontStyle.Bold)
        lblAngkaPesananHariIni.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        lblAngkaPesananHariIni.Location = New Point(18, 29)
        lblAngkaPesananHariIni.Name = "lblAngkaPesananHariIni"
        lblAngkaPesananHariIni.Size = New Size(35, 41)
        lblAngkaPesananHariIni.TabIndex = 2
        lblAngkaPesananHariIni.Text = "0"
        ' 
        ' flpKartuRingkasan
        ' 
        flpKartuRingkasan.AutoSize = True
        flpKartuRingkasan.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpKartuRingkasan.Location = New Point(93, 353)
        flpKartuRingkasan.Name = "flpKartuRingkasan"
        flpKartuRingkasan.Size = New Size(0, 0)
        flpKartuRingkasan.TabIndex = 2
        ' 
        ' lblRingkasanAktivitas
        ' 
        lblRingkasanAktivitas.AutoSize = True
        lblRingkasanAktivitas.Dock = DockStyle.Top
        lblRingkasanAktivitas.Font = New Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblRingkasanAktivitas.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        lblRingkasanAktivitas.Location = New Point(0, 48)
        lblRingkasanAktivitas.Name = "lblRingkasanAktivitas"
        lblRingkasanAktivitas.Size = New Size(270, 37)
        lblRingkasanAktivitas.TabIndex = 0
        lblRingkasanAktivitas.Text = "Ringkasan Aktivitas"
        lblRingkasanAktivitas.Visible = False
        ' 
        ' pnlBannerBeranda
        ' 
        pnlBannerBeranda.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        pnlBannerBeranda.Controls.Add(lblDeskripsiDashboard)
        pnlBannerBeranda.Dock = DockStyle.Top
        pnlBannerBeranda.Location = New Point(0, 0)
        pnlBannerBeranda.Name = "pnlBannerBeranda"
        pnlBannerBeranda.Size = New Size(825, 48)
        pnlBannerBeranda.TabIndex = 7
        ' 
        ' lblDeskripsiDashboard
        ' 
        lblDeskripsiDashboard.AutoSize = True
        lblDeskripsiDashboard.Font = New Font("Segoe UI", 10.5F)
        lblDeskripsiDashboard.ForeColor = Color.FromArgb(CByte(238), CByte(228), CByte(220))
        lblDeskripsiDashboard.Location = New Point(24, 10)
        lblDeskripsiDashboard.Name = "lblDeskripsiDashboard"
        lblDeskripsiDashboard.Size = New Size(349, 19)
        lblDeskripsiDashboard.TabIndex = 1
        lblDeskripsiDashboard.Text = "Pantau pesanan dan aktivitas Fitry Homebakery hari ini."
        ' 
        ' FormMain
        ' 
        AutoScaleMode = AutoScaleMode.None
        BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(238))
        ClientSize = New Size(1082, 682)
        Controls.Add(pnlContent)
        Controls.Add(pnlHeader)
        Controls.Add(pnlSidebar)
        Font = New Font("Segoe UI", 10F)
        MinimumSize = New Size(1098, 721)
        Name = "FormMain"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Fitry Homebakery - Admin"
        WindowState = FormWindowState.Maximized
        pnlSidebar.ResumeLayout(False)
        pnlSidebar.PerformLayout()
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlContent.ResumeLayout(False)
        pnlContent.PerformLayout()
        pnlProdukTerlaris.ResumeLayout(False)
        pnlProdukTerlaris.PerformLayout()
        CType(dgvProdukTerlaris, ComponentModel.ISupportInitialize).EndInit()
        pnlRingkasanPenjualan.ResumeLayout(False)
        pnlRingkasanPenjualan.PerformLayout()
        pnlGrafikPenjualan.ResumeLayout(False)
        pnlGrafikPenjualan.PerformLayout()
        pnlPesananMendatang.ResumeLayout(False)
        pnlPesananMendatang.PerformLayout()
        CType(dgvPesananMendatang, ComponentModel.ISupportInitialize).EndInit()
        tlpKartuRingkasan.ResumeLayout(False)
        pnlBelumLunas.ResumeLayout(False)
        pnlBelumLunas.PerformLayout()
        pnlBelumSelesai.ResumeLayout(False)
        pnlBelumSelesai.PerformLayout()
        pnlPesananBesok.ResumeLayout(False)
        pnlPesananBesok.PerformLayout()
        pnlPesananHariIni.ResumeLayout(False)
        pnlPesananHariIni.PerformLayout()
        pnlBannerBeranda.ResumeLayout(False)
        pnlBannerBeranda.PerformLayout()
        ResumeLayout(False)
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
    Friend WithEvents lblDeskripsiPesananMendatang As Label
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