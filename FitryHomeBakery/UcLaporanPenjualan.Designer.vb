<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UcLaporanPenjualan
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim LapHdr As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim LapCell As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim LapAlt As DataGridViewCellStyle = New DataGridViewCellStyle()
        pnlHeader = New Panel()
        lblDeskripsiHalaman = New Label()
        pnlFilter = New Panel()
        lblPeriode = New Label()
        cmbPeriode = New ComboBox()
        lblDari = New Label()
        dtpDari = New DateTimePicker()
        lblSampai = New Label()
        dtpSampai = New DateTimePicker()
        lblDasar = New Label()
        cmbDasar = New ComboBox()
        lblJenis = New Label()
        cmbJenis = New ComboBox()
        lblStatus = New Label()
        cmbStatus = New ComboBox()
        chkSertakanBatal = New CheckBox()
        btnUnduhExcel = New Button()
        tlpRingkasan = New TableLayoutPanel()
        pnlTotalPenjualan = New Panel()
        lblJudulTotalPenjualan = New Label()
        lblNilaiTotalPenjualan = New Label()
        pnlJumlahPesanan = New Panel()
        lblJudulJumlahPesanan = New Label()
        lblNilaiJumlahPesanan = New Label()
        pnlTotalDiterima = New Panel()
        lblJudulTotalDiterima = New Label()
        lblNilaiTotalDiterima = New Label()
        pnlSisaTagihan = New Panel()
        lblJudulSisaTagihan = New Label()
        lblNilaiSisaTagihan = New Label()
        lblInfoData = New Label()
        dgvLaporan = New DataGridView()
        pnlHeader.SuspendLayout()
        pnlFilter.SuspendLayout()
        tlpRingkasan.SuspendLayout()
        pnlTotalPenjualan.SuspendLayout()
        pnlJumlahPesanan.SuspendLayout()
        pnlTotalDiterima.SuspendLayout()
        pnlSisaTagihan.SuspendLayout()
        CType(dgvLaporan, System.ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        pnlHeader.Controls.Add(lblDeskripsiHalaman)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1098, 48)
        pnlHeader.TabIndex = 0
        ' 
        ' lblDeskripsiHalaman
        ' 
        lblDeskripsiHalaman.AutoSize = True
        lblDeskripsiHalaman.Font = New Font("Segoe UI", 10.5F)
        lblDeskripsiHalaman.ForeColor = Color.FromArgb(CByte(238), CByte(228), CByte(220))
        lblDeskripsiHalaman.Location = New Point(24, 10)
        lblDeskripsiHalaman.Name = "lblDeskripsiHalaman"
        lblDeskripsiHalaman.Size = New Size(520, 28)
        lblDeskripsiHalaman.TabIndex = 0
        lblDeskripsiHalaman.Text = "Pilih periode, lihat ringkasannya, lalu unduh sebagai Excel untuk dianalisis lebih lanjut."
        ' 
        ' pnlFilter
        ' 
        pnlFilter.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlFilter.BackColor = Color.White
        pnlFilter.Controls.Add(lblPeriode)
        pnlFilter.Controls.Add(cmbPeriode)
        pnlFilter.Controls.Add(lblDari)
        pnlFilter.Controls.Add(dtpDari)
        pnlFilter.Controls.Add(lblSampai)
        pnlFilter.Controls.Add(dtpSampai)
        pnlFilter.Controls.Add(lblDasar)
        pnlFilter.Controls.Add(cmbDasar)
        pnlFilter.Controls.Add(lblJenis)
        pnlFilter.Controls.Add(cmbJenis)
        pnlFilter.Controls.Add(lblStatus)
        pnlFilter.Controls.Add(cmbStatus)
        pnlFilter.Controls.Add(chkSertakanBatal)
        pnlFilter.Controls.Add(btnUnduhExcel)
        pnlFilter.Location = New Point(24, 64)
        pnlFilter.Name = "pnlFilter"
        pnlFilter.Size = New Size(1050, 168)
        pnlFilter.TabIndex = 1
        ' 
        ' lblPeriode
        ' 
        lblPeriode.AutoSize = True
        lblPeriode.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblPeriode.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblPeriode.Location = New Point(24, 14)
        lblPeriode.Name = "lblPeriode"
        lblPeriode.Size = New Size(100, 25)
        lblPeriode.TabIndex = 0
        lblPeriode.Text = "Periode"
        ' 
        ' cmbPeriode
        ' 
        cmbPeriode.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPeriode.FormattingEnabled = True
        cmbPeriode.Location = New Point(24, 44)
        cmbPeriode.Name = "cmbPeriode"
        cmbPeriode.Size = New Size(200, 33)
        cmbPeriode.TabIndex = 1
        ' 
        ' lblDari
        ' 
        lblDari.AutoSize = True
        lblDari.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblDari.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblDari.Location = New Point(244, 14)
        lblDari.Name = "lblDari"
        lblDari.Size = New Size(100, 25)
        lblDari.TabIndex = 2
        lblDari.Text = "Dari tanggal"
        ' 
        ' dtpDari
        ' 
        dtpDari.Format = DateTimePickerFormat.Short
        dtpDari.Location = New Point(244, 44)
        dtpDari.Name = "dtpDari"
        dtpDari.Size = New Size(170, 31)
        dtpDari.TabIndex = 3
        ' 
        ' lblSampai
        ' 
        lblSampai.AutoSize = True
        lblSampai.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblSampai.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblSampai.Location = New Point(434, 14)
        lblSampai.Name = "lblSampai"
        lblSampai.Size = New Size(100, 25)
        lblSampai.TabIndex = 4
        lblSampai.Text = "Sampai tanggal"
        ' 
        ' dtpSampai
        ' 
        dtpSampai.Format = DateTimePickerFormat.Short
        dtpSampai.Location = New Point(434, 44)
        dtpSampai.Name = "dtpSampai"
        dtpSampai.Size = New Size(170, 31)
        dtpSampai.TabIndex = 5
        ' 
        ' lblDasar
        ' 
        lblDasar.AutoSize = True
        lblDasar.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblDasar.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblDasar.Location = New Point(624, 14)
        lblDasar.Name = "lblDasar"
        lblDasar.Size = New Size(100, 25)
        lblDasar.TabIndex = 6
        lblDasar.Text = "Berdasarkan"
        ' 
        ' cmbDasar
        ' 
        cmbDasar.DropDownStyle = ComboBoxStyle.DropDownList
        cmbDasar.FormattingEnabled = True
        cmbDasar.Location = New Point(624, 44)
        cmbDasar.Name = "cmbDasar"
        cmbDasar.Size = New Size(200, 33)
        cmbDasar.TabIndex = 7
        ' 
        ' lblJenis
        ' 
        lblJenis.AutoSize = True
        lblJenis.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblJenis.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblJenis.Location = New Point(24, 88)
        lblJenis.Name = "lblJenis"
        lblJenis.Size = New Size(100, 25)
        lblJenis.TabIndex = 8
        lblJenis.Text = "Jenis pesanan"
        ' 
        ' cmbJenis
        ' 
        cmbJenis.DropDownStyle = ComboBoxStyle.DropDownList
        cmbJenis.FormattingEnabled = True
        cmbJenis.Location = New Point(24, 118)
        cmbJenis.Name = "cmbJenis"
        cmbJenis.Size = New Size(200, 33)
        cmbJenis.TabIndex = 9
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblStatus.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblStatus.Location = New Point(244, 88)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(100, 25)
        lblStatus.TabIndex = 10
        lblStatus.Text = "Status pesanan"
        ' 
        ' cmbStatus
        ' 
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatus.FormattingEnabled = True
        cmbStatus.Location = New Point(244, 118)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(170, 33)
        cmbStatus.TabIndex = 11
        ' 
        ' chkSertakanBatal
        ' 
        chkSertakanBatal.AutoSize = True
        chkSertakanBatal.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        chkSertakanBatal.Location = New Point(434, 122)
        chkSertakanBatal.Name = "chkSertakanBatal"
        chkSertakanBatal.Size = New Size(260, 29)
        chkSertakanBatal.TabIndex = 12
        chkSertakanBatal.Text = "Sertakan pesanan dibatalkan"
        chkSertakanBatal.UseVisualStyleBackColor = True
        ' 
        ' btnUnduhExcel
        ' 
        btnUnduhExcel.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnUnduhExcel.BackColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        btnUnduhExcel.Cursor = Cursors.Hand
        btnUnduhExcel.FlatAppearance.BorderSize = 0
        btnUnduhExcel.FlatStyle = FlatStyle.Flat
        btnUnduhExcel.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnUnduhExcel.ForeColor = Color.White
        btnUnduhExcel.Location = New Point(836, 112)
        btnUnduhExcel.Name = "btnUnduhExcel"
        btnUnduhExcel.Size = New Size(190, 44)
        btnUnduhExcel.TabIndex = 13
        btnUnduhExcel.Text = "Unduh Excel"
        btnUnduhExcel.UseVisualStyleBackColor = False
        ' 
        ' tlpRingkasan
        ' 
        tlpRingkasan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        tlpRingkasan.ColumnCount = 4
        tlpRingkasan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tlpRingkasan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tlpRingkasan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tlpRingkasan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tlpRingkasan.Controls.Add(pnlTotalPenjualan, 0, 0)
        tlpRingkasan.Controls.Add(pnlJumlahPesanan, 1, 0)
        tlpRingkasan.Controls.Add(pnlTotalDiterima, 2, 0)
        tlpRingkasan.Controls.Add(pnlSisaTagihan, 3, 0)
        tlpRingkasan.Location = New Point(24, 248)
        tlpRingkasan.Name = "tlpRingkasan"
        tlpRingkasan.RowCount = 1
        tlpRingkasan.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpRingkasan.Size = New Size(1050, 96)
        tlpRingkasan.TabIndex = 2
        ' 
        ' pnlTotalPenjualan
        ' 
        pnlTotalPenjualan.BackColor = Color.White
        pnlTotalPenjualan.Controls.Add(lblNilaiTotalPenjualan)
        pnlTotalPenjualan.Controls.Add(lblJudulTotalPenjualan)
        pnlTotalPenjualan.Dock = DockStyle.Fill
        pnlTotalPenjualan.Margin = New Padding(0, 0, 12, 0)
        pnlTotalPenjualan.Name = "pnlTotalPenjualan"
        pnlTotalPenjualan.Padding = New Padding(15)
        pnlTotalPenjualan.Size = New Size(250, 96)
        pnlTotalPenjualan.TabIndex = 0
        ' 
        ' lblJudulTotalPenjualan
        ' 
        lblJudulTotalPenjualan.AutoSize = True
        lblJudulTotalPenjualan.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblJudulTotalPenjualan.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblJudulTotalPenjualan.Location = New Point(15, 12)
        lblJudulTotalPenjualan.Name = "lblJudulTotalPenjualan"
        lblJudulTotalPenjualan.Size = New Size(126, 28)
        lblJudulTotalPenjualan.TabIndex = 0
        lblJudulTotalPenjualan.Text = "Total Penjualan"
        ' 
        ' lblNilaiTotalPenjualan
        ' 
        lblNilaiTotalPenjualan.AutoSize = True
        lblNilaiTotalPenjualan.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblNilaiTotalPenjualan.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        lblNilaiTotalPenjualan.Location = New Point(13, 42)
        lblNilaiTotalPenjualan.Name = "lblNilaiTotalPenjualan"
        lblNilaiTotalPenjualan.Size = New Size(100, 45)
        lblNilaiTotalPenjualan.TabIndex = 1
        lblNilaiTotalPenjualan.Text = "Rp0"
        ' 
        ' pnlJumlahPesanan
        ' 
        pnlJumlahPesanan.BackColor = Color.White
        pnlJumlahPesanan.Controls.Add(lblNilaiJumlahPesanan)
        pnlJumlahPesanan.Controls.Add(lblJudulJumlahPesanan)
        pnlJumlahPesanan.Dock = DockStyle.Fill
        pnlJumlahPesanan.Margin = New Padding(0, 0, 12, 0)
        pnlJumlahPesanan.Name = "pnlJumlahPesanan"
        pnlJumlahPesanan.Padding = New Padding(15)
        pnlJumlahPesanan.Size = New Size(250, 96)
        pnlJumlahPesanan.TabIndex = 1
        ' 
        ' lblJudulJumlahPesanan
        ' 
        lblJudulJumlahPesanan.AutoSize = True
        lblJudulJumlahPesanan.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblJudulJumlahPesanan.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblJudulJumlahPesanan.Location = New Point(15, 12)
        lblJudulJumlahPesanan.Name = "lblJudulJumlahPesanan"
        lblJudulJumlahPesanan.Size = New Size(126, 28)
        lblJudulJumlahPesanan.TabIndex = 0
        lblJudulJumlahPesanan.Text = "Jumlah Pesanan"
        ' 
        ' lblNilaiJumlahPesanan
        ' 
        lblNilaiJumlahPesanan.AutoSize = True
        lblNilaiJumlahPesanan.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblNilaiJumlahPesanan.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        lblNilaiJumlahPesanan.Location = New Point(13, 42)
        lblNilaiJumlahPesanan.Name = "lblNilaiJumlahPesanan"
        lblNilaiJumlahPesanan.Size = New Size(100, 45)
        lblNilaiJumlahPesanan.TabIndex = 1
        lblNilaiJumlahPesanan.Text = "0"
        ' 
        ' pnlTotalDiterima
        ' 
        pnlTotalDiterima.BackColor = Color.White
        pnlTotalDiterima.Controls.Add(lblNilaiTotalDiterima)
        pnlTotalDiterima.Controls.Add(lblJudulTotalDiterima)
        pnlTotalDiterima.Dock = DockStyle.Fill
        pnlTotalDiterima.Margin = New Padding(0, 0, 12, 0)
        pnlTotalDiterima.Name = "pnlTotalDiterima"
        pnlTotalDiterima.Padding = New Padding(15)
        pnlTotalDiterima.Size = New Size(250, 96)
        pnlTotalDiterima.TabIndex = 2
        ' 
        ' lblJudulTotalDiterima
        ' 
        lblJudulTotalDiterima.AutoSize = True
        lblJudulTotalDiterima.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblJudulTotalDiterima.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblJudulTotalDiterima.Location = New Point(15, 12)
        lblJudulTotalDiterima.Name = "lblJudulTotalDiterima"
        lblJudulTotalDiterima.Size = New Size(126, 28)
        lblJudulTotalDiterima.TabIndex = 0
        lblJudulTotalDiterima.Text = "Total Diterima"
        ' 
        ' lblNilaiTotalDiterima
        ' 
        lblNilaiTotalDiterima.AutoSize = True
        lblNilaiTotalDiterima.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblNilaiTotalDiterima.ForeColor = Color.FromArgb(CByte(6), CByte(95), CByte(70))
        lblNilaiTotalDiterima.Location = New Point(13, 42)
        lblNilaiTotalDiterima.Name = "lblNilaiTotalDiterima"
        lblNilaiTotalDiterima.Size = New Size(100, 45)
        lblNilaiTotalDiterima.TabIndex = 1
        lblNilaiTotalDiterima.Text = "Rp0"
        ' 
        ' pnlSisaTagihan
        ' 
        pnlSisaTagihan.BackColor = Color.White
        pnlSisaTagihan.Controls.Add(lblNilaiSisaTagihan)
        pnlSisaTagihan.Controls.Add(lblJudulSisaTagihan)
        pnlSisaTagihan.Dock = DockStyle.Fill
        pnlSisaTagihan.Margin = New Padding(0, 0, 0, 0)
        pnlSisaTagihan.Name = "pnlSisaTagihan"
        pnlSisaTagihan.Padding = New Padding(15)
        pnlSisaTagihan.Size = New Size(250, 96)
        pnlSisaTagihan.TabIndex = 3
        ' 
        ' lblJudulSisaTagihan
        ' 
        lblJudulSisaTagihan.AutoSize = True
        lblJudulSisaTagihan.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        lblJudulSisaTagihan.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblJudulSisaTagihan.Location = New Point(15, 12)
        lblJudulSisaTagihan.Name = "lblJudulSisaTagihan"
        lblJudulSisaTagihan.Size = New Size(126, 28)
        lblJudulSisaTagihan.TabIndex = 0
        lblJudulSisaTagihan.Text = "Sisa Tagihan"
        ' 
        ' lblNilaiSisaTagihan
        ' 
        lblNilaiSisaTagihan.AutoSize = True
        lblNilaiSisaTagihan.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblNilaiSisaTagihan.ForeColor = Color.FromArgb(CByte(180), CByte(110), CByte(0))
        lblNilaiSisaTagihan.Location = New Point(13, 42)
        lblNilaiSisaTagihan.Name = "lblNilaiSisaTagihan"
        lblNilaiSisaTagihan.Size = New Size(100, 45)
        lblNilaiSisaTagihan.TabIndex = 1
        lblNilaiSisaTagihan.Text = "Rp0"
        ' 
        ' lblInfoData
        ' 
        lblInfoData.AutoSize = True
        lblInfoData.ForeColor = Color.FromArgb(CByte(117), CByte(107), CByte(101))
        lblInfoData.Location = New Point(24, 354)
        lblInfoData.Name = "lblInfoData"
        lblInfoData.Size = New Size(300, 25)
        lblInfoData.TabIndex = 3
        lblInfoData.Text = "Menampilkan 0 pesanan"
        ' 
        ' dgvLaporan
        ' 
        dgvLaporan.AllowUserToAddRows = False
        dgvLaporan.AllowUserToDeleteRows = False
        dgvLaporan.AllowUserToResizeRows = False
        dgvLaporan.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvLaporan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        LapHdr.Alignment = DataGridViewContentAlignment.MiddleCenter
        LapHdr.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        LapHdr.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LapHdr.ForeColor = Color.White
        LapHdr.SelectionBackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        LapHdr.SelectionForeColor = Color.White
        LapHdr.WrapMode = DataGridViewTriState.False
        LapCell.Alignment = DataGridViewContentAlignment.MiddleLeft
        LapCell.BackColor = Color.White
        LapCell.Font = New Font("Segoe UI", 10.0F)
        LapCell.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        LapCell.SelectionBackColor = Color.FromArgb(CByte(233), CByte(222), CByte(211))
        LapCell.SelectionForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        LapAlt.BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(238))
        LapAlt.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        LapAlt.SelectionBackColor = Color.FromArgb(CByte(233), CByte(222), CByte(211))
        LapAlt.SelectionForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        dgvLaporan.AlternatingRowsDefaultCellStyle = LapAlt
        dgvLaporan.BackgroundColor = Color.White
        dgvLaporan.BorderStyle = BorderStyle.None
        dgvLaporan.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgvLaporan.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgvLaporan.ColumnHeadersDefaultCellStyle = LapHdr
        dgvLaporan.ColumnHeadersHeight = 40
        dgvLaporan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvLaporan.DefaultCellStyle = LapCell
        dgvLaporan.EnableHeadersVisualStyles = False
        dgvLaporan.GridColor = Color.FromArgb(CByte(233), CByte(222), CByte(211))
        dgvLaporan.RowTemplate.Height = 40
        dgvLaporan.Location = New Point(24, 384)
        dgvLaporan.MultiSelect = False
        dgvLaporan.Name = "dgvLaporan"
        dgvLaporan.ReadOnly = True
        dgvLaporan.RowHeadersVisible = False
        dgvLaporan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLaporan.Size = New Size(1050, 313)
        dgvLaporan.TabIndex = 4
        ' 
        ' UcLaporanPenjualan
        ' 
        AutoScaleMode = AutoScaleMode.Inherit
        BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(238))
        Controls.Add(dgvLaporan)
        Controls.Add(lblInfoData)
        Controls.Add(tlpRingkasan)
        Controls.Add(pnlFilter)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 10.0F)
        Name = "UcLaporanPenjualan"
        Size = New Size(1098, 721)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlFilter.ResumeLayout(False)
        pnlFilter.PerformLayout()
        tlpRingkasan.ResumeLayout(False)
        pnlTotalPenjualan.ResumeLayout(False)
        pnlTotalPenjualan.PerformLayout()
        pnlJumlahPesanan.ResumeLayout(False)
        pnlJumlahPesanan.PerformLayout()
        pnlTotalDiterima.ResumeLayout(False)
        pnlTotalDiterima.PerformLayout()
        pnlSisaTagihan.ResumeLayout(False)
        pnlSisaTagihan.PerformLayout()
        CType(dgvLaporan, System.ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblDeskripsiHalaman As Label
    Friend WithEvents pnlFilter As Panel
    Friend WithEvents lblPeriode As Label
    Friend WithEvents cmbPeriode As ComboBox
    Friend WithEvents lblDari As Label
    Friend WithEvents dtpDari As DateTimePicker
    Friend WithEvents lblSampai As Label
    Friend WithEvents dtpSampai As DateTimePicker
    Friend WithEvents lblDasar As Label
    Friend WithEvents cmbDasar As ComboBox
    Friend WithEvents lblJenis As Label
    Friend WithEvents cmbJenis As ComboBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents chkSertakanBatal As CheckBox
    Friend WithEvents btnUnduhExcel As Button
    Friend WithEvents tlpRingkasan As TableLayoutPanel
    Friend WithEvents pnlTotalPenjualan As Panel
    Friend WithEvents lblJudulTotalPenjualan As Label
    Friend WithEvents lblNilaiTotalPenjualan As Label
    Friend WithEvents pnlJumlahPesanan As Panel
    Friend WithEvents lblJudulJumlahPesanan As Label
    Friend WithEvents lblNilaiJumlahPesanan As Label
    Friend WithEvents pnlTotalDiterima As Panel
    Friend WithEvents lblJudulTotalDiterima As Label
    Friend WithEvents lblNilaiTotalDiterima As Label
    Friend WithEvents pnlSisaTagihan As Panel
    Friend WithEvents lblJudulSisaTagihan As Label
    Friend WithEvents lblNilaiSisaTagihan As Label
    Friend WithEvents lblInfoData As Label
    Friend WithEvents dgvLaporan As DataGridView

End Class