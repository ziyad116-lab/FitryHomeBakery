<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UcLaporanPenjualan
    Inherits System.Windows.Forms.UserControl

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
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
        Me.lblProduk = New System.Windows.Forms.Label()
        Me.cmbProduk = New System.Windows.Forms.ComboBox()
        Me.lblJenis = New System.Windows.Forms.Label()
        Me.cmbJenis = New System.Windows.Forms.ComboBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.chkSertakanBatal = New System.Windows.Forms.CheckBox()
        Me.pnlReportHost = New System.Windows.Forms.Panel()
        Me.CrystalReportViewer1 = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        Me.pnlHeader.SuspendLayout()
        Me.pnlFilter.SuspendLayout()
        Me.pnlReportHost.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = Tema.LatarSidebar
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
        Me.lblDeskripsiHalaman.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular)
        Me.lblDeskripsiHalaman.ForeColor = Tema.TeksUtama
        Me.lblDeskripsiHalaman.Location = New System.Drawing.Point(24, 10)
        Me.lblDeskripsiHalaman.Name = "lblDeskripsiHalaman"
        Me.lblDeskripsiHalaman.Size = New System.Drawing.Size(650, 30)
        Me.lblDeskripsiHalaman.TabIndex = 0
        Me.lblDeskripsiHalaman.Text = "Atur filter laporan. Preview Crystal Reports akan diperbarui otomatis."
        '
        'pnlFilter
        '
        Me.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlFilter.BackColor = Tema.Kartu
        Me.pnlFilter.Controls.Add(Me.lblPeriode)
        Me.pnlFilter.Controls.Add(Me.cmbPeriode)
        Me.pnlFilter.Controls.Add(Me.lblDari)
        Me.pnlFilter.Controls.Add(Me.dtpDari)
        Me.pnlFilter.Controls.Add(Me.lblSampai)
        Me.pnlFilter.Controls.Add(Me.dtpSampai)
        Me.pnlFilter.Controls.Add(Me.lblDasar)
        Me.pnlFilter.Controls.Add(Me.cmbDasar)
        Me.pnlFilter.Controls.Add(Me.lblProduk)
        Me.pnlFilter.Controls.Add(Me.cmbProduk)
        Me.pnlFilter.Controls.Add(Me.lblJenis)
        Me.pnlFilter.Controls.Add(Me.cmbJenis)
        Me.pnlFilter.Controls.Add(Me.lblStatus)
        Me.pnlFilter.Controls.Add(Me.cmbStatus)
        Me.pnlFilter.Controls.Add(Me.chkSertakanBatal)
        Me.pnlFilter.Location = New System.Drawing.Point(0, 48)
        Me.pnlFilter.Name = "pnlFilter"
        Me.pnlFilter.Size = New System.Drawing.Size(1098, 184)
        Me.pnlFilter.TabIndex = 1
        '
        'lblPeriode
        '
        Me.lblPeriode.AutoSize = True
        Me.lblPeriode.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPeriode.ForeColor = Tema.CoklatSedang
        Me.lblPeriode.Location = New System.Drawing.Point(24, 14)
        Me.lblPeriode.Name = "lblPeriode"
        Me.lblPeriode.Size = New System.Drawing.Size(76, 25)
        Me.lblPeriode.TabIndex = 0
        Me.lblPeriode.Text = "Periode"
        '
        'cmbPeriode
        '
        Me.cmbPeriode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPeriode.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbPeriode.FormattingEnabled = True
        Me.cmbPeriode.Location = New System.Drawing.Point(24, 44)
        Me.cmbPeriode.Name = "cmbPeriode"
        Me.cmbPeriode.Size = New System.Drawing.Size(180, 36)
        Me.cmbPeriode.TabIndex = 1
        '
        'lblDari
        '
        Me.lblDari.AutoSize = True
        Me.lblDari.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblDari.ForeColor = Tema.CoklatSedang
        Me.lblDari.Location = New System.Drawing.Point(224, 14)
        Me.lblDari.Name = "lblDari"
        Me.lblDari.Size = New System.Drawing.Size(117, 25)
        Me.lblDari.TabIndex = 2
        Me.lblDari.Text = "Dari tanggal"
        '
        'dtpDari
        '
        Me.dtpDari.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpDari.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpDari.Location = New System.Drawing.Point(224, 44)
        Me.dtpDari.Name = "dtpDari"
        Me.dtpDari.Size = New System.Drawing.Size(160, 34)
        Me.dtpDari.TabIndex = 3
        '
        'lblSampai
        '
        Me.lblSampai.AutoSize = True
        Me.lblSampai.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblSampai.ForeColor = Tema.CoklatSedang
        Me.lblSampai.Location = New System.Drawing.Point(404, 14)
        Me.lblSampai.Name = "lblSampai"
        Me.lblSampai.Size = New System.Drawing.Size(144, 25)
        Me.lblSampai.TabIndex = 4
        Me.lblSampai.Text = "Sampai tanggal"
        '
        'dtpSampai
        '
        Me.dtpSampai.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpSampai.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpSampai.Location = New System.Drawing.Point(404, 44)
        Me.dtpSampai.Name = "dtpSampai"
        Me.dtpSampai.Size = New System.Drawing.Size(160, 34)
        Me.dtpSampai.TabIndex = 5
        '
        'lblDasar
        '
        Me.lblDasar.AutoSize = True
        Me.lblDasar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblDasar.ForeColor = Tema.CoklatSedang
        Me.lblDasar.Location = New System.Drawing.Point(584, 14)
        Me.lblDasar.Name = "lblDasar"
        Me.lblDasar.Size = New System.Drawing.Size(118, 25)
        Me.lblDasar.TabIndex = 6
        Me.lblDasar.Text = "Berdasarkan"
        '
        'cmbDasar
        '
        Me.cmbDasar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDasar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbDasar.FormattingEnabled = True
        Me.cmbDasar.Location = New System.Drawing.Point(584, 44)
        Me.cmbDasar.Name = "cmbDasar"
        Me.cmbDasar.Size = New System.Drawing.Size(200, 36)
        Me.cmbDasar.TabIndex = 7
        '
        'lblProduk
        '
        Me.lblProduk.AutoSize = True
        Me.lblProduk.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblProduk.ForeColor = Tema.CoklatSedang
        Me.lblProduk.Location = New System.Drawing.Point(804, 14)
        Me.lblProduk.Name = "lblProduk"
        Me.lblProduk.Size = New System.Drawing.Size(67, 25)
        Me.lblProduk.TabIndex = 8
        Me.lblProduk.Text = "Produk"
        '
        'cmbProduk
        '
        Me.cmbProduk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProduk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbProduk.FormattingEnabled = True
        Me.cmbProduk.Location = New System.Drawing.Point(804, 44)
        Me.cmbProduk.Name = "cmbProduk"
        Me.cmbProduk.Size = New System.Drawing.Size(270, 36)
        Me.cmbProduk.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbProduk.TabIndex = 9
        '
        'lblJenis
        '
        Me.lblJenis.AutoSize = True
        Me.lblJenis.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJenis.ForeColor = Tema.CoklatSedang
        Me.lblJenis.Location = New System.Drawing.Point(24, 96)
        Me.lblJenis.Name = "lblJenis"
        Me.lblJenis.Size = New System.Drawing.Size(130, 25)
        Me.lblJenis.TabIndex = 10
        Me.lblJenis.Text = "Jenis pesanan"
        '
        'cmbJenis
        '
        Me.cmbJenis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbJenis.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbJenis.FormattingEnabled = True
        Me.cmbJenis.Location = New System.Drawing.Point(24, 126)
        Me.cmbJenis.Name = "cmbJenis"
        Me.cmbJenis.Size = New System.Drawing.Size(200, 36)
        Me.cmbJenis.TabIndex = 11
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatus.ForeColor = Tema.CoklatSedang
        Me.lblStatus.Location = New System.Drawing.Point(244, 96)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(141, 25)
        Me.lblStatus.TabIndex = 12
        Me.lblStatus.Text = "Status pesanan"
        '
        'cmbStatus
        '
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.Location = New System.Drawing.Point(244, 126)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(190, 36)
        Me.cmbStatus.TabIndex = 13
        '
        'chkSertakanBatal
        '
        Me.chkSertakanBatal.AutoSize = True
        Me.chkSertakanBatal.BackColor = Tema.Kartu
        Me.chkSertakanBatal.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.chkSertakanBatal.ForeColor = Tema.TeksUtama
        Me.chkSertakanBatal.Location = New System.Drawing.Point(454, 130)
        Me.chkSertakanBatal.Name = "chkSertakanBatal"
        Me.chkSertakanBatal.Size = New System.Drawing.Size(288, 30)
        Me.chkSertakanBatal.TabIndex = 14
        Me.chkSertakanBatal.Text = "Sertakan pesanan dibatalkan"
        Me.chkSertakanBatal.UseVisualStyleBackColor = False
        '
        'pnlReportHost
        '
        Me.pnlReportHost.BackColor = Tema.Krem
        Me.pnlReportHost.Controls.Add(Me.CrystalReportViewer1)
        Me.pnlReportHost.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlReportHost.Location = New System.Drawing.Point(0, 232)
        Me.pnlReportHost.Name = "pnlReportHost"
        Me.pnlReportHost.Padding = New System.Windows.Forms.Padding(24, 12, 24, 24)
        Me.pnlReportHost.Size = New System.Drawing.Size(1098, 489)
        Me.pnlReportHost.TabIndex = 2
        '
        'CrystalReportViewer1
        '
        Me.CrystalReportViewer1.ActiveViewIndex = -1
        Me.CrystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CrystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default
        Me.CrystalReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.CrystalReportViewer1.Name = "CrystalReportViewer1"
        Me.CrystalReportViewer1.TabIndex = 0
        '
        'UcLaporanPenjualan
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit
        Me.BackColor = Tema.Krem
        Me.Controls.Add(Me.pnlReportHost)
        Me.Controls.Add(Me.pnlFilter)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Name = "UcLaporanPenjualan"
        Me.Size = New System.Drawing.Size(1098, 721)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlFilter.ResumeLayout(False)
        Me.pnlFilter.PerformLayout()
        Me.pnlReportHost.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblDeskripsiHalaman As System.Windows.Forms.Label
    Friend WithEvents pnlFilter As System.Windows.Forms.Panel
    Friend WithEvents lblPeriode As System.Windows.Forms.Label
    Friend WithEvents cmbPeriode As System.Windows.Forms.ComboBox
    Friend WithEvents lblDari As System.Windows.Forms.Label
    Friend WithEvents dtpDari As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblSampai As System.Windows.Forms.Label
    Friend WithEvents dtpSampai As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblDasar As System.Windows.Forms.Label
    Friend WithEvents cmbDasar As System.Windows.Forms.ComboBox
    Friend WithEvents lblProduk As System.Windows.Forms.Label
    Friend WithEvents cmbProduk As System.Windows.Forms.ComboBox
    Friend WithEvents lblJenis As System.Windows.Forms.Label
    Friend WithEvents cmbJenis As System.Windows.Forms.ComboBox
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents cmbStatus As System.Windows.Forms.ComboBox
    Friend WithEvents chkSertakanBatal As System.Windows.Forms.CheckBox
    Friend WithEvents pnlReportHost As System.Windows.Forms.Panel
    Friend WithEvents CrystalReportViewer1 As CrystalDecisions.Windows.Forms.CrystalReportViewer
End Class