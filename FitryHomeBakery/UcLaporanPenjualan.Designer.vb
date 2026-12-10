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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblDeskripsiHalaman = New System.Windows.Forms.Label()
        Me.pnlFilter = New System.Windows.Forms.Panel()
        Me.lblPeriode = New System.Windows.Forms.Label()
        Me.cmbPeriode = New System.Windows.Forms.ComboBox()
        Me.lblDari = New System.Windows.Forms.Label()
        Me.dtpDari = New System.Windows.Forms.DateTimePicker()
        Me.lblSampai = New System.Windows.Forms.Label()
        Me.dtpSampai = New System.Windows.Forms.DateTimePicker()
        Me.lblDasar = New System.Windows.Forms.Label()
        Me.cmbDasar = New System.Windows.Forms.ComboBox()
        Me.lblJenis = New System.Windows.Forms.Label()
        Me.cmbJenis = New System.Windows.Forms.ComboBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.chkSertakanBatal = New System.Windows.Forms.CheckBox()
        Me.btnUnduhExcel = New System.Windows.Forms.Button()
        Me.tlpRingkasan = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlTotalPenjualan = New System.Windows.Forms.Panel()
        Me.lblNilaiTotalPenjualan = New System.Windows.Forms.Label()
        Me.lblJudulTotalPenjualan = New System.Windows.Forms.Label()
        Me.pnlJumlahPesanan = New System.Windows.Forms.Panel()
        Me.lblNilaiJumlahPesanan = New System.Windows.Forms.Label()
        Me.lblJudulJumlahPesanan = New System.Windows.Forms.Label()
        Me.pnlTotalDiterima = New System.Windows.Forms.Panel()
        Me.lblNilaiTotalDiterima = New System.Windows.Forms.Label()
        Me.lblJudulTotalDiterima = New System.Windows.Forms.Label()
        Me.pnlSisaTagihan = New System.Windows.Forms.Panel()
        Me.lblNilaiSisaTagihan = New System.Windows.Forms.Label()
        Me.lblJudulSisaTagihan = New System.Windows.Forms.Label()
        Me.lblInfoData = New System.Windows.Forms.Label()
        Me.dgvLaporan = New System.Windows.Forms.DataGridView()
        Me.CrystalReportViewer1 = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        Me.pnlHeader.SuspendLayout()
        Me.pnlFilter.SuspendLayout()
        Me.tlpRingkasan.SuspendLayout()
        Me.pnlTotalPenjualan.SuspendLayout()
        Me.pnlJumlahPesanan.SuspendLayout()
        Me.pnlTotalDiterima.SuspendLayout()
        Me.pnlSisaTagihan.SuspendLayout()
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblDeskripsiHalaman)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1098, 48)
        Me.pnlHeader.TabIndex = 0
        '
        'lblDeskripsiHalaman
        '
        Me.lblDeskripsiHalaman.AutoSize = True
        Me.lblDeskripsiHalaman.BackColor = System.Drawing.Color.Transparent
        Me.lblDeskripsiHalaman.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblDeskripsiHalaman.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.lblDeskripsiHalaman.Location = New System.Drawing.Point(24, 10)
        Me.lblDeskripsiHalaman.Name = "lblDeskripsiHalaman"
        Me.lblDeskripsiHalaman.Size = New System.Drawing.Size(810, 30)
        Me.lblDeskripsiHalaman.TabIndex = 0
        Me.lblDeskripsiHalaman.Text = "Pilih periode, lihat ringkasannya, lalu unduh sebagai Excel untuk dianalisis lebi" &
    "h lanjut."
        '
        'pnlFilter
        '
        Me.pnlFilter.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlFilter.BackColor = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.pnlFilter.Controls.Add(Me.lblPeriode)
        Me.pnlFilter.Controls.Add(Me.cmbPeriode)
        Me.pnlFilter.Controls.Add(Me.lblDari)
        Me.pnlFilter.Controls.Add(Me.dtpDari)
        Me.pnlFilter.Controls.Add(Me.lblSampai)
        Me.pnlFilter.Controls.Add(Me.dtpSampai)
        Me.pnlFilter.Controls.Add(Me.lblDasar)
        Me.pnlFilter.Controls.Add(Me.cmbDasar)
        Me.pnlFilter.Controls.Add(Me.lblJenis)
        Me.pnlFilter.Controls.Add(Me.cmbJenis)
        Me.pnlFilter.Controls.Add(Me.lblStatus)
        Me.pnlFilter.Controls.Add(Me.cmbStatus)
        Me.pnlFilter.Controls.Add(Me.chkSertakanBatal)
        Me.pnlFilter.Controls.Add(Me.btnUnduhExcel)
        Me.pnlFilter.Location = New System.Drawing.Point(24, 64)
        Me.pnlFilter.Name = "pnlFilter"
        Me.pnlFilter.Size = New System.Drawing.Size(1050, 168)
        Me.pnlFilter.TabIndex = 1
        '
        'lblPeriode
        '
        Me.lblPeriode.AutoSize = True
        Me.lblPeriode.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPeriode.ForeColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.lblPeriode.Location = New System.Drawing.Point(24, 14)
        Me.lblPeriode.Name = "lblPeriode"
        Me.lblPeriode.Size = New System.Drawing.Size(76, 25)
        Me.lblPeriode.TabIndex = 0
        Me.lblPeriode.Text = "Periode"
        '
        'cmbPeriode
        '
        Me.cmbPeriode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPeriode.FormattingEnabled = True
        Me.cmbPeriode.Location = New System.Drawing.Point(24, 44)
        Me.cmbPeriode.Name = "cmbPeriode"
        Me.cmbPeriode.Size = New System.Drawing.Size(200, 36)
        Me.cmbPeriode.TabIndex = 1
        '
        'lblDari
        '
        Me.lblDari.AutoSize = True
        Me.lblDari.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblDari.ForeColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.lblDari.Location = New System.Drawing.Point(244, 14)
        Me.lblDari.Name = "lblDari"
        Me.lblDari.Size = New System.Drawing.Size(117, 25)
        Me.lblDari.TabIndex = 2
        Me.lblDari.Text = "Dari tanggal"
        '
        'dtpDari
        '
        Me.dtpDari.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpDari.Location = New System.Drawing.Point(244, 44)
        Me.dtpDari.Name = "dtpDari"
        Me.dtpDari.Size = New System.Drawing.Size(170, 34)
        Me.dtpDari.TabIndex = 3
        '
        'lblSampai
        '
        Me.lblSampai.AutoSize = True
        Me.lblSampai.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblSampai.ForeColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.lblSampai.Location = New System.Drawing.Point(434, 14)
        Me.lblSampai.Name = "lblSampai"
        Me.lblSampai.Size = New System.Drawing.Size(144, 25)
        Me.lblSampai.TabIndex = 4
        Me.lblSampai.Text = "Sampai tanggal"
        '
        'dtpSampai
        '
        Me.dtpSampai.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpSampai.Location = New System.Drawing.Point(434, 44)
        Me.dtpSampai.Name = "dtpSampai"
        Me.dtpSampai.Size = New System.Drawing.Size(170, 34)
        Me.dtpSampai.TabIndex = 5
        '
        'lblDasar
        '
        Me.lblDasar.AutoSize = True
        Me.lblDasar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblDasar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.lblDasar.Location = New System.Drawing.Point(624, 14)
        Me.lblDasar.Name = "lblDasar"
        Me.lblDasar.Size = New System.Drawing.Size(118, 25)
        Me.lblDasar.TabIndex = 6
        Me.lblDasar.Text = "Berdasarkan"
        '
        'cmbDasar
        '
        Me.cmbDasar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDasar.FormattingEnabled = True
        Me.cmbDasar.Location = New System.Drawing.Point(624, 44)
        Me.cmbDasar.Name = "cmbDasar"
        Me.cmbDasar.Size = New System.Drawing.Size(200, 36)
        Me.cmbDasar.TabIndex = 7
        '
        'lblJenis
        '
        Me.lblJenis.AutoSize = True
        Me.lblJenis.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJenis.ForeColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.lblJenis.Location = New System.Drawing.Point(24, 88)
        Me.lblJenis.Name = "lblJenis"
        Me.lblJenis.Size = New System.Drawing.Size(130, 25)
        Me.lblJenis.TabIndex = 8
        Me.lblJenis.Text = "Jenis pesanan"
        '
        'cmbJenis
        '
        Me.cmbJenis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbJenis.FormattingEnabled = True
        Me.cmbJenis.Location = New System.Drawing.Point(24, 118)
        Me.cmbJenis.Name = "cmbJenis"
        Me.cmbJenis.Size = New System.Drawing.Size(200, 36)
        Me.cmbJenis.TabIndex = 9
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.lblStatus.Location = New System.Drawing.Point(244, 88)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(141, 25)
        Me.lblStatus.TabIndex = 10
        Me.lblStatus.Text = "Status pesanan"
        '
        'cmbStatus
        '
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.Location = New System.Drawing.Point(244, 118)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(170, 36)
        Me.cmbStatus.TabIndex = 11
        '
        'chkSertakanBatal
        '
        Me.chkSertakanBatal.AutoSize = True
        Me.chkSertakanBatal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.chkSertakanBatal.Location = New System.Drawing.Point(434, 122)
        Me.chkSertakanBatal.Name = "chkSertakanBatal"
        Me.chkSertakanBatal.Size = New System.Drawing.Size(288, 32)
        Me.chkSertakanBatal.TabIndex = 12
        Me.chkSertakanBatal.Text = "Sertakan pesanan dibatalkan"
        Me.chkSertakanBatal.UseVisualStyleBackColor = True
        '
        'btnUnduhExcel
        '
        Me.btnUnduhExcel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnUnduhExcel.BackColor = System.Drawing.Color.FromArgb(CType(CType(207, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(17, Byte), Integer))
        Me.btnUnduhExcel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUnduhExcel.FlatAppearance.BorderSize = 0
        Me.btnUnduhExcel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(184, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.btnUnduhExcel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(184, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(10, Byte), Integer))
        Me.btnUnduhExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUnduhExcel.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnUnduhExcel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(251, Byte), Integer), CType(CType(249, Byte), Integer))
        Me.btnUnduhExcel.Location = New System.Drawing.Point(836, 112)
        Me.btnUnduhExcel.Name = "btnUnduhExcel"
        Me.btnUnduhExcel.Size = New System.Drawing.Size(190, 44)
        Me.btnUnduhExcel.TabIndex = 13
        Me.btnUnduhExcel.Text = "Unduh Excel"
        Me.btnUnduhExcel.UseVisualStyleBackColor = False
        '
        'tlpRingkasan
        '
        Me.tlpRingkasan.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tlpRingkasan.ColumnCount = 4
        Me.tlpRingkasan.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpRingkasan.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpRingkasan.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpRingkasan.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpRingkasan.Controls.Add(Me.pnlTotalPenjualan, 0, 0)
        Me.tlpRingkasan.Controls.Add(Me.pnlJumlahPesanan, 1, 0)
        Me.tlpRingkasan.Controls.Add(Me.pnlTotalDiterima, 2, 0)
        Me.tlpRingkasan.Controls.Add(Me.pnlSisaTagihan, 3, 0)
        Me.tlpRingkasan.Location = New System.Drawing.Point(24, 248)
        Me.tlpRingkasan.Name = "tlpRingkasan"
        Me.tlpRingkasan.RowCount = 1
        Me.tlpRingkasan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpRingkasan.Size = New System.Drawing.Size(1050, 96)
        Me.tlpRingkasan.TabIndex = 2
        '
        'pnlTotalPenjualan
        '
        Me.pnlTotalPenjualan.BackColor = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.pnlTotalPenjualan.Controls.Add(Me.lblNilaiTotalPenjualan)
        Me.pnlTotalPenjualan.Controls.Add(Me.lblJudulTotalPenjualan)
        Me.pnlTotalPenjualan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTotalPenjualan.Location = New System.Drawing.Point(0, 0)
        Me.pnlTotalPenjualan.Margin = New System.Windows.Forms.Padding(0, 0, 12, 0)
        Me.pnlTotalPenjualan.Name = "pnlTotalPenjualan"
        Me.pnlTotalPenjualan.Padding = New System.Windows.Forms.Padding(15)
        Me.pnlTotalPenjualan.Size = New System.Drawing.Size(250, 96)
        Me.pnlTotalPenjualan.TabIndex = 0
        '
        'lblNilaiTotalPenjualan
        '
        Me.lblNilaiTotalPenjualan.AutoSize = True
        Me.lblNilaiTotalPenjualan.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblNilaiTotalPenjualan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(207, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(17, Byte), Integer))
        Me.lblNilaiTotalPenjualan.Location = New System.Drawing.Point(13, 42)
        Me.lblNilaiTotalPenjualan.Name = "lblNilaiTotalPenjualan"
        Me.lblNilaiTotalPenjualan.Size = New System.Drawing.Size(79, 45)
        Me.lblNilaiTotalPenjualan.TabIndex = 1
        Me.lblNilaiTotalPenjualan.Text = "Rp0"
        '
        'lblJudulTotalPenjualan
        '
        Me.lblJudulTotalPenjualan.AutoSize = True
        Me.lblJudulTotalPenjualan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulTotalPenjualan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.lblJudulTotalPenjualan.Location = New System.Drawing.Point(15, 12)
        Me.lblJudulTotalPenjualan.Name = "lblJudulTotalPenjualan"
        Me.lblJudulTotalPenjualan.Size = New System.Drawing.Size(157, 28)
        Me.lblJudulTotalPenjualan.TabIndex = 0
        Me.lblJudulTotalPenjualan.Text = "Total Penjualan"
        '
        'pnlJumlahPesanan
        '
        Me.pnlJumlahPesanan.BackColor = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.pnlJumlahPesanan.Controls.Add(Me.lblNilaiJumlahPesanan)
        Me.pnlJumlahPesanan.Controls.Add(Me.lblJudulJumlahPesanan)
        Me.pnlJumlahPesanan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlJumlahPesanan.Location = New System.Drawing.Point(262, 0)
        Me.pnlJumlahPesanan.Margin = New System.Windows.Forms.Padding(0, 0, 12, 0)
        Me.pnlJumlahPesanan.Name = "pnlJumlahPesanan"
        Me.pnlJumlahPesanan.Padding = New System.Windows.Forms.Padding(15)
        Me.pnlJumlahPesanan.Size = New System.Drawing.Size(250, 96)
        Me.pnlJumlahPesanan.TabIndex = 1
        '
        'lblNilaiJumlahPesanan
        '
        Me.lblNilaiJumlahPesanan.AutoSize = True
        Me.lblNilaiJumlahPesanan.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblNilaiJumlahPesanan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblNilaiJumlahPesanan.Location = New System.Drawing.Point(13, 42)
        Me.lblNilaiJumlahPesanan.Name = "lblNilaiJumlahPesanan"
        Me.lblNilaiJumlahPesanan.Size = New System.Drawing.Size(38, 45)
        Me.lblNilaiJumlahPesanan.TabIndex = 1
        Me.lblNilaiJumlahPesanan.Text = "0"
        '
        'lblJudulJumlahPesanan
        '
        Me.lblJudulJumlahPesanan.AutoSize = True
        Me.lblJudulJumlahPesanan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulJumlahPesanan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.lblJudulJumlahPesanan.Location = New System.Drawing.Point(15, 12)
        Me.lblJudulJumlahPesanan.Name = "lblJudulJumlahPesanan"
        Me.lblJudulJumlahPesanan.Size = New System.Drawing.Size(163, 28)
        Me.lblJudulJumlahPesanan.TabIndex = 0
        Me.lblJudulJumlahPesanan.Text = "Jumlah Pesanan"
        '
        'pnlTotalDiterima
        '
        Me.pnlTotalDiterima.BackColor = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.pnlTotalDiterima.Controls.Add(Me.lblNilaiTotalDiterima)
        Me.pnlTotalDiterima.Controls.Add(Me.lblJudulTotalDiterima)
        Me.pnlTotalDiterima.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTotalDiterima.Location = New System.Drawing.Point(524, 0)
        Me.pnlTotalDiterima.Margin = New System.Windows.Forms.Padding(0, 0, 12, 0)
        Me.pnlTotalDiterima.Name = "pnlTotalDiterima"
        Me.pnlTotalDiterima.Padding = New System.Windows.Forms.Padding(15)
        Me.pnlTotalDiterima.Size = New System.Drawing.Size(250, 96)
        Me.pnlTotalDiterima.TabIndex = 2
        '
        'lblNilaiTotalDiterima
        '
        Me.lblNilaiTotalDiterima.AutoSize = True
        Me.lblNilaiTotalDiterima.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblNilaiTotalDiterima.ForeColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(86, Byte), Integer))
        Me.lblNilaiTotalDiterima.Location = New System.Drawing.Point(13, 42)
        Me.lblNilaiTotalDiterima.Name = "lblNilaiTotalDiterima"
        Me.lblNilaiTotalDiterima.Size = New System.Drawing.Size(79, 45)
        Me.lblNilaiTotalDiterima.TabIndex = 1
        Me.lblNilaiTotalDiterima.Text = "Rp0"
        '
        'lblJudulTotalDiterima
        '
        Me.lblJudulTotalDiterima.AutoSize = True
        Me.lblJudulTotalDiterima.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulTotalDiterima.ForeColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.lblJudulTotalDiterima.Location = New System.Drawing.Point(15, 12)
        Me.lblJudulTotalDiterima.Name = "lblJudulTotalDiterima"
        Me.lblJudulTotalDiterima.Size = New System.Drawing.Size(148, 28)
        Me.lblJudulTotalDiterima.TabIndex = 0
        Me.lblJudulTotalDiterima.Text = "Total Diterima"
        '
        'pnlSisaTagihan
        '
        Me.pnlSisaTagihan.BackColor = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.pnlSisaTagihan.Controls.Add(Me.lblNilaiSisaTagihan)
        Me.pnlSisaTagihan.Controls.Add(Me.lblJudulSisaTagihan)
        Me.pnlSisaTagihan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlSisaTagihan.Location = New System.Drawing.Point(786, 0)
        Me.pnlSisaTagihan.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlSisaTagihan.Name = "pnlSisaTagihan"
        Me.pnlSisaTagihan.Padding = New System.Windows.Forms.Padding(15)
        Me.pnlSisaTagihan.Size = New System.Drawing.Size(264, 96)
        Me.pnlSisaTagihan.TabIndex = 3
        '
        'lblNilaiSisaTagihan
        '
        Me.lblNilaiSisaTagihan.AutoSize = True
        Me.lblNilaiSisaTagihan.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblNilaiSisaTagihan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.lblNilaiSisaTagihan.Location = New System.Drawing.Point(13, 42)
        Me.lblNilaiSisaTagihan.Name = "lblNilaiSisaTagihan"
        Me.lblNilaiSisaTagihan.Size = New System.Drawing.Size(79, 45)
        Me.lblNilaiSisaTagihan.TabIndex = 1
        Me.lblNilaiSisaTagihan.Text = "Rp0"
        '
        'lblJudulSisaTagihan
        '
        Me.lblJudulSisaTagihan.AutoSize = True
        Me.lblJudulSisaTagihan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulSisaTagihan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(96, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(98, Byte), Integer))
        Me.lblJudulSisaTagihan.Location = New System.Drawing.Point(15, 12)
        Me.lblJudulSisaTagihan.Name = "lblJudulSisaTagihan"
        Me.lblJudulSisaTagihan.Size = New System.Drawing.Size(129, 28)
        Me.lblJudulSisaTagihan.TabIndex = 0
        Me.lblJudulSisaTagihan.Text = "Sisa Tagihan"
        '
        'lblInfoData
        '
        Me.lblInfoData.AutoSize = True
        Me.lblInfoData.ForeColor = System.Drawing.Color.FromArgb(CType(CType(108, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(116, Byte), Integer))
        Me.lblInfoData.Location = New System.Drawing.Point(24, 354)
        Me.lblInfoData.Name = "lblInfoData"
        Me.lblInfoData.Size = New System.Drawing.Size(224, 28)
        Me.lblInfoData.TabIndex = 3
        Me.lblInfoData.Text = "Menampilkan 0 pesanan"
        '
        'dgvLaporan
        '
        Me.dgvLaporan.AllowUserToAddRows = False
        Me.dgvLaporan.AllowUserToDeleteRows = False
        Me.dgvLaporan.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(244, Byte), Integer))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(56, Byte), Integer))
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(225, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.dgvLaporan.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvLaporan.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvLaporan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvLaporan.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.dgvLaporan.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvLaporan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvLaporan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(254, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(108, Byte), Integer))
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(254, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(108, Byte), Integer))
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvLaporan.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvLaporan.ColumnHeadersHeight = 40
        Me.dgvLaporan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(254, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(56, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(225, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(56, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvLaporan.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvLaporan.EnableHeadersVisualStyles = False
        Me.dgvLaporan.GridColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.dgvLaporan.Location = New System.Drawing.Point(24, 384)
        Me.dgvLaporan.MultiSelect = False
        Me.dgvLaporan.Name = "dgvLaporan"
        Me.dgvLaporan.ReadOnly = True
        Me.dgvLaporan.RowHeadersVisible = False
        Me.dgvLaporan.RowHeadersWidth = 62
        Me.dgvLaporan.RowTemplate.Height = 40
        Me.dgvLaporan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLaporan.Size = New System.Drawing.Size(1050, 313)
        Me.dgvLaporan.TabIndex = 4
        '
        'CrystalReportViewer1
        '
        Me.CrystalReportViewer1.ActiveViewIndex = -1
        Me.CrystalReportViewer1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CrystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CrystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default
        Me.CrystalReportViewer1.Location = New System.Drawing.Point(24, 384)
        Me.CrystalReportViewer1.Name = "CrystalReportViewer1"
        Me.CrystalReportViewer1.Size = New System.Drawing.Size(1050, 313)
        Me.CrystalReportViewer1.TabIndex = 5
        Me.CrystalReportViewer1.Visible = False
        '
        'UcLaporanPenjualan
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.Controls.Add(Me.CrystalReportViewer1)
        Me.Controls.Add(Me.dgvLaporan)
        Me.Controls.Add(Me.lblInfoData)
        Me.Controls.Add(Me.tlpRingkasan)
        Me.Controls.Add(Me.pnlFilter)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Name = "UcLaporanPenjualan"
        Me.Size = New System.Drawing.Size(1098, 721)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlFilter.ResumeLayout(False)
        Me.pnlFilter.PerformLayout()
        Me.tlpRingkasan.ResumeLayout(False)
        Me.pnlTotalPenjualan.ResumeLayout(False)
        Me.pnlTotalPenjualan.PerformLayout()
        Me.pnlJumlahPesanan.ResumeLayout(False)
        Me.pnlJumlahPesanan.PerformLayout()
        Me.pnlTotalDiterima.ResumeLayout(False)
        Me.pnlTotalDiterima.PerformLayout()
        Me.pnlSisaTagihan.ResumeLayout(False)
        Me.pnlSisaTagihan.PerformLayout()
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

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
    Friend WithEvents CrystalReportViewer1 As CrystalDecisions.Windows.Forms.CrystalReportViewer
End Class