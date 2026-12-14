Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UcPelunasan
    Inherits System.Windows.Forms.UserControl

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblDeskripsi = New System.Windows.Forms.Label()
        Me.tlpRingkasanPembayaran = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlTotalTagihan = New System.Windows.Forms.Panel()
        Me.lblNilaiTotalTagihan = New System.Windows.Forms.Label()
        Me.lblJudulTotalTagihan = New System.Windows.Forms.Label()
        Me.pnlTotalDiterima = New System.Windows.Forms.Panel()
        Me.lblNilaiTotalDiterima = New System.Windows.Forms.Label()
        Me.lblJudulTotalDiterima = New System.Windows.Forms.Label()
        Me.pnlSisaTagihan = New System.Windows.Forms.Panel()
        Me.lblJudulSisaTagihan = New System.Windows.Forms.Label()
        Me.txtCariPembayaran = New System.Windows.Forms.TextBox()
        Me.cmbFilterPembayaran = New System.Windows.Forms.ComboBox()
        Me.btnCariPembayaran = New System.Windows.Forms.Button()
        Me.btnCatatPembayaran = New System.Windows.Forms.Button()
        Me.dgvPembayaran = New System.Windows.Forms.DataGridView()
        Me.colIDPembayaran = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNomorPesanan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNamaPelanggan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTotalTagihan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTotalDibayar = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colSisaPembayaran = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStatusPembayaran = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lblNilaiSisaTagihan = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        Me.tlpRingkasanPembayaran.SuspendLayout()
        Me.pnlTotalTagihan.SuspendLayout()
        Me.pnlTotalDiterima.SuspendLayout()
        Me.pnlSisaTagihan.SuspendLayout()
        CType(Me.dgvPembayaran, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblDeskripsi)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1098, 48)
        Me.pnlHeader.TabIndex = 0
        '
        'lblDeskripsi
        '
        Me.lblDeskripsi.AutoSize = True
        Me.lblDeskripsi.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblDeskripsi.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblDeskripsi.Location = New System.Drawing.Point(19, 15)
        Me.lblDeskripsi.Name = "lblDeskripsi"
        Me.lblDeskripsi.Size = New System.Drawing.Size(507, 25)
        Me.lblDeskripsi.TabIndex = 0
        Me.lblDeskripsi.Text = "Kelola pembayaran DP dan pelunasan pesanan pelanggan."
        '
        'tlpRingkasanPembayaran
        '
        Me.tlpRingkasanPembayaran.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.tlpRingkasanPembayaran.ColumnCount = 3
        Me.tlpRingkasanPembayaran.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33!))
        Me.tlpRingkasanPembayaran.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33!))
        Me.tlpRingkasanPembayaran.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34!))
        Me.tlpRingkasanPembayaran.Controls.Add(Me.pnlTotalTagihan, 0, 0)
        Me.tlpRingkasanPembayaran.Controls.Add(Me.pnlTotalDiterima, 1, 0)
        Me.tlpRingkasanPembayaran.Controls.Add(Me.pnlSisaTagihan, 2, 0)
        Me.tlpRingkasanPembayaran.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpRingkasanPembayaran.Location = New System.Drawing.Point(0, 48)
        Me.tlpRingkasanPembayaran.Name = "tlpRingkasanPembayaran"
        Me.tlpRingkasanPembayaran.Padding = New System.Windows.Forms.Padding(24, 16, 12, 8)
        Me.tlpRingkasanPembayaran.RowCount = 1
        Me.tlpRingkasanPembayaran.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpRingkasanPembayaran.Size = New System.Drawing.Size(1098, 124)
        Me.tlpRingkasanPembayaran.TabIndex = 1
        '
        'pnlTotalTagihan
        '
        Me.pnlTotalTagihan.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pnlTotalTagihan.Controls.Add(Me.lblNilaiTotalTagihan)
        Me.pnlTotalTagihan.Controls.Add(Me.lblJudulTotalTagihan)
        Me.pnlTotalTagihan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTotalTagihan.Location = New System.Drawing.Point(24, 16)
        Me.pnlTotalTagihan.Margin = New System.Windows.Forms.Padding(0, 0, 12, 0)
        Me.pnlTotalTagihan.Name = "pnlTotalTagihan"
        Me.pnlTotalTagihan.Padding = New System.Windows.Forms.Padding(15)
        Me.pnlTotalTagihan.Size = New System.Drawing.Size(341, 100)
        Me.pnlTotalTagihan.TabIndex = 0
        '
        'lblNilaiTotalTagihan
        '
        Me.lblNilaiTotalTagihan.AutoSize = True
        Me.lblNilaiTotalTagihan.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblNilaiTotalTagihan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblNilaiTotalTagihan.Location = New System.Drawing.Point(13, 40)
        Me.lblNilaiTotalTagihan.Name = "lblNilaiTotalTagihan"
        Me.lblNilaiTotalTagihan.Size = New System.Drawing.Size(233, 48)
        Me.lblNilaiTotalTagihan.TabIndex = 1
        Me.lblNilaiTotalTagihan.Text = "Rp2.500.000"
        '
        'lblJudulTotalTagihan
        '
        Me.lblJudulTotalTagihan.AutoSize = True
        Me.lblJudulTotalTagihan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulTotalTagihan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(122, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblJudulTotalTagihan.Location = New System.Drawing.Point(15, 14)
        Me.lblJudulTotalTagihan.Name = "lblJudulTotalTagihan"
        Me.lblJudulTotalTagihan.Size = New System.Drawing.Size(139, 28)
        Me.lblJudulTotalTagihan.TabIndex = 0
        Me.lblJudulTotalTagihan.Text = "Total Tagihan"
        '
        'pnlTotalDiterima
        '
        Me.pnlTotalDiterima.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pnlTotalDiterima.Controls.Add(Me.lblNilaiTotalDiterima)
        Me.pnlTotalDiterima.Controls.Add(Me.lblJudulTotalDiterima)
        Me.pnlTotalDiterima.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTotalDiterima.Location = New System.Drawing.Point(377, 16)
        Me.pnlTotalDiterima.Margin = New System.Windows.Forms.Padding(0, 0, 12, 0)
        Me.pnlTotalDiterima.Name = "pnlTotalDiterima"
        Me.pnlTotalDiterima.Padding = New System.Windows.Forms.Padding(15)
        Me.pnlTotalDiterima.Size = New System.Drawing.Size(341, 100)
        Me.pnlTotalDiterima.TabIndex = 1
        '
        'lblNilaiTotalDiterima
        '
        Me.lblNilaiTotalDiterima.AutoSize = True
        Me.lblNilaiTotalDiterima.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblNilaiTotalDiterima.ForeColor = System.Drawing.Color.FromArgb(CType(CType(85, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.lblNilaiTotalDiterima.Location = New System.Drawing.Point(13, 40)
        Me.lblNilaiTotalDiterima.Name = "lblNilaiTotalDiterima"
        Me.lblNilaiTotalDiterima.Size = New System.Drawing.Size(233, 48)
        Me.lblNilaiTotalDiterima.TabIndex = 1
        Me.lblNilaiTotalDiterima.Text = "Rp1.800.000"
        '
        'lblJudulTotalDiterima
        '
        Me.lblJudulTotalDiterima.AutoSize = True
        Me.lblJudulTotalDiterima.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulTotalDiterima.ForeColor = System.Drawing.Color.FromArgb(CType(CType(122, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblJudulTotalDiterima.Location = New System.Drawing.Point(15, 14)
        Me.lblJudulTotalDiterima.Name = "lblJudulTotalDiterima"
        Me.lblJudulTotalDiterima.Size = New System.Drawing.Size(148, 28)
        Me.lblJudulTotalDiterima.TabIndex = 0
        Me.lblJudulTotalDiterima.Text = "Total Diterima"
        '
        'pnlSisaTagihan
        '
        Me.pnlSisaTagihan.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pnlSisaTagihan.Controls.Add(Me.lblNilaiSisaTagihan)
        Me.pnlSisaTagihan.Controls.Add(Me.lblJudulSisaTagihan)
        Me.pnlSisaTagihan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlSisaTagihan.Location = New System.Drawing.Point(730, 16)
        Me.pnlSisaTagihan.Margin = New System.Windows.Forms.Padding(0, 0, 12, 0)
        Me.pnlSisaTagihan.Name = "pnlSisaTagihan"
        Me.pnlSisaTagihan.Padding = New System.Windows.Forms.Padding(15)
        Me.pnlSisaTagihan.Size = New System.Drawing.Size(344, 100)
        Me.pnlSisaTagihan.TabIndex = 2
        '
        'lblJudulSisaTagihan
        '
        Me.lblJudulSisaTagihan.AutoSize = True
        Me.lblJudulSisaTagihan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulSisaTagihan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(122, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblJudulSisaTagihan.Location = New System.Drawing.Point(15, 14)
        Me.lblJudulSisaTagihan.Name = "lblJudulSisaTagihan"
        Me.lblJudulSisaTagihan.Size = New System.Drawing.Size(129, 28)
        Me.lblJudulSisaTagihan.TabIndex = 0
        Me.lblJudulSisaTagihan.Text = "Sisa Tagihan"
        '
        'txtCariPembayaran
        '
        Me.txtCariPembayaran.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCariPembayaran.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.txtCariPembayaran.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCariPembayaran.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.txtCariPembayaran.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.txtCariPembayaran.Location = New System.Drawing.Point(24, 184)
        Me.txtCariPembayaran.Name = "txtCariPembayaran"
        Me.txtCariPembayaran.Size = New System.Drawing.Size(574, 35)
        Me.txtCariPembayaran.TabIndex = 2
        '
        'cmbFilterPembayaran
        '
        Me.cmbFilterPembayaran.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbFilterPembayaran.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.cmbFilterPembayaran.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterPembayaran.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbFilterPembayaran.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.cmbFilterPembayaran.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.cmbFilterPembayaran.FormattingEnabled = True
        Me.cmbFilterPembayaran.Items.AddRange(New Object() {"Semua Status", "Belum Lunas", "Lunas"})
        Me.cmbFilterPembayaran.Location = New System.Drawing.Point(610, 184)
        Me.cmbFilterPembayaran.Name = "cmbFilterPembayaran"
        Me.cmbFilterPembayaran.Size = New System.Drawing.Size(150, 38)
        Me.cmbFilterPembayaran.TabIndex = 3
        '
        'btnCariPembayaran
        '
        Me.btnCariPembayaran.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCariPembayaran.BackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(209, Byte), Integer))
        Me.btnCariPembayaran.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCariPembayaran.FlatAppearance.BorderSize = 0
        Me.btnCariPembayaran.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.btnCariPembayaran.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.btnCariPembayaran.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCariPembayaran.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCariPembayaran.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.btnCariPembayaran.Location = New System.Drawing.Point(772, 184)
        Me.btnCariPembayaran.Name = "btnCariPembayaran"
        Me.btnCariPembayaran.Size = New System.Drawing.Size(100, 36)
        Me.btnCariPembayaran.TabIndex = 4
        Me.btnCariPembayaran.Text = "Cari"
        Me.btnCariPembayaran.UseVisualStyleBackColor = False
        '
        'btnCatatPembayaran
        '
        Me.btnCatatPembayaran.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCatatPembayaran.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.btnCatatPembayaran.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCatatPembayaran.FlatAppearance.BorderSize = 0
        Me.btnCatatPembayaran.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(174, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(88, Byte), Integer))
        Me.btnCatatPembayaran.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(174, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(88, Byte), Integer))
        Me.btnCatatPembayaran.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCatatPembayaran.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCatatPembayaran.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnCatatPembayaran.Location = New System.Drawing.Point(884, 184)
        Me.btnCatatPembayaran.Name = "btnCatatPembayaran"
        Me.btnCatatPembayaran.Size = New System.Drawing.Size(190, 36)
        Me.btnCatatPembayaran.TabIndex = 5
        Me.btnCatatPembayaran.Text = "+ Catat Pembayaran"
        Me.btnCatatPembayaran.UseVisualStyleBackColor = False
        '
        'dgvPembayaran
        '
        Me.dgvPembayaran.AllowUserToAddRows = False
        Me.dgvPembayaran.AllowUserToDeleteRows = False
        Me.dgvPembayaran.AllowUserToResizeRows = False
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(CType(CType(241, Byte), Integer), CType(CType(233, Byte), Integer), CType(CType(225, Byte), Integer))
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(217, Byte), Integer))
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.dgvPembayaran.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle6
        Me.dgvPembayaran.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvPembayaran.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPembayaran.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.dgvPembayaran.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvPembayaran.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvPembayaran.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(95, Byte), Integer))
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(95, Byte), Integer))
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvPembayaran.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle7
        Me.dgvPembayaran.ColumnHeadersHeight = 40
        Me.dgvPembayaran.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvPembayaran.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colIDPembayaran, Me.colNomorPesanan, Me.colNamaPelanggan, Me.colTotalTagihan, Me.colTotalDibayar, Me.colSisaPembayaran, Me.colStatusPembayaran})
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        DataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(217, Byte), Integer))
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvPembayaran.DefaultCellStyle = DataGridViewCellStyle10
        Me.dgvPembayaran.EnableHeadersVisualStyles = False
        Me.dgvPembayaran.GridColor = System.Drawing.Color.FromArgb(CType(CType(222, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(202, Byte), Integer))
        Me.dgvPembayaran.Location = New System.Drawing.Point(24, 236)
        Me.dgvPembayaran.MultiSelect = False
        Me.dgvPembayaran.Name = "dgvPembayaran"
        Me.dgvPembayaran.ReadOnly = True
        Me.dgvPembayaran.RowHeadersVisible = False
        Me.dgvPembayaran.RowHeadersWidth = 62
        Me.dgvPembayaran.RowTemplate.Height = 42
        Me.dgvPembayaran.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPembayaran.Size = New System.Drawing.Size(1050, 461)
        Me.dgvPembayaran.TabIndex = 6
        '
        'colIDPembayaran
        '
        Me.colIDPembayaran.HeaderText = "ID Pembayaran"
        Me.colIDPembayaran.MinimumWidth = 8
        Me.colIDPembayaran.Name = "colIDPembayaran"
        Me.colIDPembayaran.ReadOnly = True
        '
        'colNomorPesanan
        '
        Me.colNomorPesanan.HeaderText = "Nomor Pesanan"
        Me.colNomorPesanan.MinimumWidth = 8
        Me.colNomorPesanan.Name = "colNomorPesanan"
        Me.colNomorPesanan.ReadOnly = True
        '
        'colNamaPelanggan
        '
        Me.colNamaPelanggan.HeaderText = "Nama Pelanggan"
        Me.colNamaPelanggan.MinimumWidth = 8
        Me.colNamaPelanggan.Name = "colNamaPelanggan"
        Me.colNamaPelanggan.ReadOnly = True
        '
        'colTotalTagihan
        '
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colTotalTagihan.DefaultCellStyle = DataGridViewCellStyle8
        Me.colTotalTagihan.HeaderText = "Total Tagihan"
        Me.colTotalTagihan.MinimumWidth = 8
        Me.colTotalTagihan.Name = "colTotalTagihan"
        Me.colTotalTagihan.ReadOnly = True
        '
        'colTotalDibayar
        '
        Me.colTotalDibayar.DefaultCellStyle = DataGridViewCellStyle8
        Me.colTotalDibayar.HeaderText = "Total Dibayar"
        Me.colTotalDibayar.MinimumWidth = 8
        Me.colTotalDibayar.Name = "colTotalDibayar"
        Me.colTotalDibayar.ReadOnly = True
        '
        'colSisaPembayaran
        '
        Me.colSisaPembayaran.DefaultCellStyle = DataGridViewCellStyle8
        Me.colSisaPembayaran.HeaderText = "Sisa Pembayaran"
        Me.colSisaPembayaran.MinimumWidth = 8
        Me.colSisaPembayaran.Name = "colSisaPembayaran"
        Me.colSisaPembayaran.ReadOnly = True
        '
        'colStatusPembayaran
        '
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.colStatusPembayaran.DefaultCellStyle = DataGridViewCellStyle9
        Me.colStatusPembayaran.HeaderText = "Status Pembayaran"
        Me.colStatusPembayaran.MinimumWidth = 8
        Me.colStatusPembayaran.Name = "colStatusPembayaran"
        Me.colStatusPembayaran.ReadOnly = True
        '
        'lblNilaiSisaTagihan
        '
        Me.lblNilaiSisaTagihan.AutoSize = True
        Me.lblNilaiSisaTagihan.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblNilaiSisaTagihan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(121, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.lblNilaiSisaTagihan.Location = New System.Drawing.Point(13, 40)
        Me.lblNilaiSisaTagihan.Name = "lblNilaiSisaTagihan"
        Me.lblNilaiSisaTagihan.Size = New System.Drawing.Size(202, 48)
        Me.lblNilaiSisaTagihan.TabIndex = 1
        Me.lblNilaiSisaTagihan.Text = "Rp700.000"
        '
        'UcPelunasan
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.Controls.Add(Me.dgvPembayaran)
        Me.Controls.Add(Me.btnCatatPembayaran)
        Me.Controls.Add(Me.btnCariPembayaran)
        Me.Controls.Add(Me.cmbFilterPembayaran)
        Me.Controls.Add(Me.txtCariPembayaran)
        Me.Controls.Add(Me.tlpRingkasanPembayaran)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Name = "UcPelunasan"
        Me.Size = New System.Drawing.Size(1098, 721)
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.tlpRingkasanPembayaran.ResumeLayout(False)
        Me.pnlTotalTagihan.ResumeLayout(False)
        Me.pnlTotalTagihan.PerformLayout()
        Me.pnlTotalDiterima.ResumeLayout(False)
        Me.pnlTotalDiterima.PerformLayout()
        Me.pnlSisaTagihan.ResumeLayout(False)
        Me.pnlSisaTagihan.PerformLayout()
        CType(Me.dgvPembayaran, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblDeskripsi As Label
    Friend WithEvents tlpRingkasanPembayaran As TableLayoutPanel
    Friend WithEvents pnlTotalTagihan As Panel
    Friend WithEvents lblJudulTotalTagihan As Label
    Friend WithEvents lblNilaiTotalTagihan As Label
    Friend WithEvents pnlTotalDiterima As Panel
    Friend WithEvents lblJudulTotalDiterima As Label
    Friend WithEvents lblNilaiTotalDiterima As Label
    Friend WithEvents pnlSisaTagihan As Panel
    Friend WithEvents lblJudulSisaTagihan As Label
    Friend WithEvents txtCariPembayaran As TextBox
    Friend WithEvents cmbFilterPembayaran As ComboBox
    Friend WithEvents btnCariPembayaran As Button
    Friend WithEvents btnCatatPembayaran As Button
    Friend WithEvents dgvPembayaran As DataGridView
    Friend WithEvents colIDPembayaran As DataGridViewTextBoxColumn
    Friend WithEvents colNomorPesanan As DataGridViewTextBoxColumn
    Friend WithEvents colNamaPelanggan As DataGridViewTextBoxColumn
    Friend WithEvents colTotalTagihan As DataGridViewTextBoxColumn
    Friend WithEvents colTotalDibayar As DataGridViewTextBoxColumn
    Friend WithEvents colSisaPembayaran As DataGridViewTextBoxColumn
    Friend WithEvents colStatusPembayaran As DataGridViewTextBoxColumn
    Friend WithEvents lblNilaiSisaTagihan As Label
End Class
