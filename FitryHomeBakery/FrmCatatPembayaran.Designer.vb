<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmCatatPembayaran
    Inherits System.Windows.Forms.Form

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
        pnlJudul = New Panel()
        lblJudul = New Label()
        lblPilihPesanan = New Label()
        cmbPilihPesanan = New ComboBox()
        lblNamaPelanggan = New Label()
        txtNamaPelanggan = New TextBox()
        lblTotalTagihan = New Label()
        txtTotalTagihan = New TextBox()
        lblTotalDibayar = New Label()
        txtTotalDibayar = New TextBox()
        lblSisaTagihan = New Label()
        txtSisaTagihan = New TextBox()
        lblJumlahBayar = New Label()
        txtJumlahBayar = New TextBox()
        lblMetodePembayaran = New Label()
        cmbMetodePembayaran = New ComboBox()
        lblTanggalPembayaran = New Label()
        dtpTanggalPembayaran = New DateTimePicker()
        btnSimpanPembayaran = New Button()
        btnBatalPembayaran = New Button()
        pnlJudul.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlJudul
        ' 
        pnlJudul.BackColor = Color.FromArgb(CByte(233), CByte(222), CByte(209))
        pnlJudul.Controls.Add(lblJudul)
        pnlJudul.Dock = DockStyle.Top
        pnlJudul.Location = New Point(0, 0)
        pnlJudul.Name = "pnlJudul"
        pnlJudul.Size = New Size(580, 56)
        pnlJudul.TabIndex = 100
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 15.0F, FontStyle.Bold)
        lblJudul.ForeColor = Color.FromArgb(CByte(81), CByte(70), CByte(62))
        lblJudul.Location = New Point(24, 12)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(274, 41)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Catat Pembayaran"
        ' 
        ' lblPilihPesanan
        ' 
        lblPilihPesanan.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblPilihPesanan.ForeColor = Color.FromArgb(CByte(122), CByte(104), CByte(92))
        lblPilihPesanan.Location = New Point(24, 76)
        lblPilihPesanan.Name = "lblPilihPesanan"
        lblPilihPesanan.Size = New Size(160, 28)
        lblPilihPesanan.TabIndex = 101
        lblPilihPesanan.Text = "Pilih Pesanan"
        lblPilihPesanan.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbPilihPesanan
        ' 
        cmbPilihPesanan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        cmbPilihPesanan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPilihPesanan.BackColor = Color.FromArgb(CByte(255), CByte(252), CByte(248))
        cmbPilihPesanan.ForeColor = Color.FromArgb(CByte(81), CByte(70), CByte(62))
        cmbPilihPesanan.FlatStyle = FlatStyle.Flat
        cmbPilihPesanan.FormattingEnabled = True
        cmbPilihPesanan.Location = New Point(190, 76)
        cmbPilihPesanan.Name = "cmbPilihPesanan"
        cmbPilihPesanan.Size = New Size(360, 36)
        cmbPilihPesanan.TabIndex = 0
        ' 
        ' lblNamaPelanggan
        ' 
        lblNamaPelanggan.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblNamaPelanggan.ForeColor = Color.FromArgb(CByte(122), CByte(104), CByte(92))
        lblNamaPelanggan.Location = New Point(24, 116)
        lblNamaPelanggan.Name = "lblNamaPelanggan"
        lblNamaPelanggan.Size = New Size(160, 28)
        lblNamaPelanggan.TabIndex = 102
        lblNamaPelanggan.Text = "Nama Pelanggan"
        lblNamaPelanggan.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtNamaPelanggan
        ' 
        txtNamaPelanggan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtNamaPelanggan.BackColor = Color.FromArgb(CByte(241), CByte(233), CByte(225))
        txtNamaPelanggan.ForeColor = Color.FromArgb(CByte(122), CByte(104), CByte(92))
        txtNamaPelanggan.BorderStyle = BorderStyle.FixedSingle
        txtNamaPelanggan.Location = New Point(190, 116)
        txtNamaPelanggan.Name = "txtNamaPelanggan"
        txtNamaPelanggan.ReadOnly = True
        txtNamaPelanggan.Size = New Size(360, 34)
        txtNamaPelanggan.TabIndex = 112
        txtNamaPelanggan.TabStop = False
        ' 
        ' lblTotalTagihan
        ' 
        lblTotalTagihan.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblTotalTagihan.ForeColor = Color.FromArgb(CByte(122), CByte(104), CByte(92))
        lblTotalTagihan.Location = New Point(24, 156)
        lblTotalTagihan.Name = "lblTotalTagihan"
        lblTotalTagihan.Size = New Size(160, 28)
        lblTotalTagihan.TabIndex = 103
        lblTotalTagihan.Text = "Total Tagihan"
        lblTotalTagihan.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtTotalTagihan
        ' 
        txtTotalTagihan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtTotalTagihan.BackColor = Color.FromArgb(CByte(241), CByte(233), CByte(225))
        txtTotalTagihan.ForeColor = Color.FromArgb(CByte(122), CByte(104), CByte(92))
        txtTotalTagihan.BorderStyle = BorderStyle.FixedSingle
        txtTotalTagihan.Location = New Point(190, 156)
        txtTotalTagihan.Name = "txtTotalTagihan"
        txtTotalTagihan.ReadOnly = True
        txtTotalTagihan.Size = New Size(360, 34)
        txtTotalTagihan.TabIndex = 111
        txtTotalTagihan.TabStop = False
        ' 
        ' lblTotalDibayar
        ' 
        lblTotalDibayar.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblTotalDibayar.ForeColor = Color.FromArgb(CByte(122), CByte(104), CByte(92))
        lblTotalDibayar.Location = New Point(24, 196)
        lblTotalDibayar.Name = "lblTotalDibayar"
        lblTotalDibayar.Size = New Size(160, 28)
        lblTotalDibayar.TabIndex = 104
        lblTotalDibayar.Text = "Total Dibayar"
        lblTotalDibayar.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtTotalDibayar
        ' 
        txtTotalDibayar.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtTotalDibayar.BackColor = Color.FromArgb(CByte(241), CByte(233), CByte(225))
        txtTotalDibayar.ForeColor = Color.FromArgb(CByte(122), CByte(104), CByte(92))
        txtTotalDibayar.BorderStyle = BorderStyle.FixedSingle
        txtTotalDibayar.Location = New Point(190, 196)
        txtTotalDibayar.Name = "txtTotalDibayar"
        txtTotalDibayar.ReadOnly = True
        txtTotalDibayar.Size = New Size(360, 34)
        txtTotalDibayar.TabIndex = 110
        txtTotalDibayar.TabStop = False
        ' 
        ' lblSisaTagihan
        ' 
        lblSisaTagihan.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblSisaTagihan.ForeColor = Color.FromArgb(CByte(122), CByte(104), CByte(92))
        lblSisaTagihan.Location = New Point(24, 236)
        lblSisaTagihan.Name = "lblSisaTagihan"
        lblSisaTagihan.Size = New Size(160, 28)
        lblSisaTagihan.TabIndex = 105
        lblSisaTagihan.Text = "Sisa Tagihan"
        lblSisaTagihan.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtSisaTagihan
        ' 
        txtSisaTagihan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtSisaTagihan.BackColor = Color.FromArgb(CByte(241), CByte(233), CByte(225))
        txtSisaTagihan.ForeColor = Color.FromArgb(CByte(122), CByte(104), CByte(92))
        txtSisaTagihan.BorderStyle = BorderStyle.FixedSingle
        txtSisaTagihan.Location = New Point(190, 236)
        txtSisaTagihan.Name = "txtSisaTagihan"
        txtSisaTagihan.ReadOnly = True
        txtSisaTagihan.Size = New Size(360, 34)
        txtSisaTagihan.TabIndex = 109
        txtSisaTagihan.TabStop = False
        ' 
        ' lblJumlahBayar
        ' 
        lblJumlahBayar.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblJumlahBayar.ForeColor = Color.FromArgb(CByte(122), CByte(104), CByte(92))
        lblJumlahBayar.Location = New Point(24, 276)
        lblJumlahBayar.Name = "lblJumlahBayar"
        lblJumlahBayar.Size = New Size(160, 28)
        lblJumlahBayar.TabIndex = 106
        lblJumlahBayar.Text = "Jumlah Pembayaran"
        lblJumlahBayar.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtJumlahBayar
        ' 
        txtJumlahBayar.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        txtJumlahBayar.BackColor = Color.FromArgb(CByte(255), CByte(252), CByte(248))
        txtJumlahBayar.ForeColor = Color.FromArgb(CByte(81), CByte(70), CByte(62))
        txtJumlahBayar.BorderStyle = BorderStyle.FixedSingle
        txtJumlahBayar.Location = New Point(190, 276)
        txtJumlahBayar.Name = "txtJumlahBayar"
        txtJumlahBayar.Size = New Size(360, 34)
        txtJumlahBayar.TabIndex = 1
        ' 
        ' lblMetodePembayaran
        ' 
        lblMetodePembayaran.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblMetodePembayaran.ForeColor = Color.FromArgb(CByte(122), CByte(104), CByte(92))
        lblMetodePembayaran.Location = New Point(24, 316)
        lblMetodePembayaran.Name = "lblMetodePembayaran"
        lblMetodePembayaran.Size = New Size(160, 28)
        lblMetodePembayaran.TabIndex = 107
        lblMetodePembayaran.Text = "Metode Pembayaran"
        lblMetodePembayaran.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbMetodePembayaran
        ' 
        cmbMetodePembayaran.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        cmbMetodePembayaran.DropDownStyle = ComboBoxStyle.DropDownList
        cmbMetodePembayaran.BackColor = Color.FromArgb(CByte(255), CByte(252), CByte(248))
        cmbMetodePembayaran.ForeColor = Color.FromArgb(CByte(81), CByte(70), CByte(62))
        cmbMetodePembayaran.FlatStyle = FlatStyle.Flat
        cmbMetodePembayaran.FormattingEnabled = True
        cmbMetodePembayaran.Items.AddRange(New Object() {"Tunai", "Transfer Bank", "QRIS"})
        cmbMetodePembayaran.Location = New Point(190, 316)
        cmbMetodePembayaran.Name = "cmbMetodePembayaran"
        cmbMetodePembayaran.Size = New Size(360, 36)
        cmbMetodePembayaran.TabIndex = 2
        ' 
        ' lblTanggalPembayaran
        ' 
        lblTanggalPembayaran.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblTanggalPembayaran.ForeColor = Color.FromArgb(CByte(122), CByte(104), CByte(92))
        lblTanggalPembayaran.Location = New Point(24, 356)
        lblTanggalPembayaran.Name = "lblTanggalPembayaran"
        lblTanggalPembayaran.Size = New Size(160, 28)
        lblTanggalPembayaran.TabIndex = 108
        lblTanggalPembayaran.Text = "Tanggal Pembayaran"
        lblTanggalPembayaran.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' dtpTanggalPembayaran
        ' 
        dtpTanggalPembayaran.Format = DateTimePickerFormat.Short
        dtpTanggalPembayaran.CalendarMonthBackground = Color.FromArgb(CByte(255), CByte(252), CByte(248))
        dtpTanggalPembayaran.CalendarForeColor = Color.FromArgb(CByte(81), CByte(70), CByte(62))
        dtpTanggalPembayaran.CalendarTitleBackColor = Color.FromArgb(CByte(197), CByte(139), CByte(104))
        dtpTanggalPembayaran.CalendarTitleForeColor = Color.FromArgb(CByte(255), CByte(252), CByte(248))
        dtpTanggalPembayaran.CalendarTrailingForeColor = Color.FromArgb(CByte(130), CByte(119), CByte(110))
        dtpTanggalPembayaran.Location = New Point(190, 356)
        dtpTanggalPembayaran.Name = "dtpTanggalPembayaran"
        dtpTanggalPembayaran.Size = New Size(160, 34)
        dtpTanggalPembayaran.TabIndex = 3
        ' 
        ' btnSimpanPembayaran
        ' 
        btnSimpanPembayaran.BackColor = Color.FromArgb(CByte(102), CByte(134), CByte(107))
        btnSimpanPembayaran.Cursor = Cursors.Hand
        btnSimpanPembayaran.FlatAppearance.BorderSize = 0
        btnSimpanPembayaran.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(85), CByte(116), CByte(90))
        btnSimpanPembayaran.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(220), CByte(232), CByte(220))
        btnSimpanPembayaran.FlatStyle = FlatStyle.Flat
        btnSimpanPembayaran.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnSimpanPembayaran.ForeColor = Color.FromArgb(CByte(255), CByte(252), CByte(248))
        btnSimpanPembayaran.Location = New Point(215, 406)
        btnSimpanPembayaran.Name = "btnSimpanPembayaran"
        btnSimpanPembayaran.Size = New Size(185, 42)
        btnSimpanPembayaran.TabIndex = 4
        btnSimpanPembayaran.Text = "Simpan Pembayaran"
        btnSimpanPembayaran.UseVisualStyleBackColor = False
        ' 
        ' btnBatalPembayaran
        ' 
        btnBatalPembayaran.BackColor = Color.FromArgb(CByte(185), CByte(111), CByte(104))
        btnBatalPembayaran.Cursor = Cursors.Hand
        btnBatalPembayaran.FlatAppearance.BorderSize = 0
        btnBatalPembayaran.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(164), CByte(94), CByte(88))
        btnBatalPembayaran.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(240), CByte(222), CByte(219))
        btnBatalPembayaran.FlatStyle = FlatStyle.Flat
        btnBatalPembayaran.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnBatalPembayaran.ForeColor = Color.FromArgb(CByte(255), CByte(252), CByte(248))
        btnBatalPembayaran.Location = New Point(415, 406)
        btnBatalPembayaran.Name = "btnBatalPembayaran"
        btnBatalPembayaran.Size = New Size(110, 42)
        btnBatalPembayaran.TabIndex = 5
        btnBatalPembayaran.Text = "Batal"
        btnBatalPembayaran.UseVisualStyleBackColor = False
        ' 
        ' FrmCatatPembayaran
        ' 
        AcceptButton = btnSimpanPembayaran
        AutoScaleDimensions = New SizeF(11.0F, 28.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(247), CByte(243), CByte(237))
        ForeColor = Color.FromArgb(CByte(81), CByte(70), CByte(62))
        CancelButton = btnBatalPembayaran
        ClientSize = New Size(580, 500)
        Controls.Add(btnBatalPembayaran)
        Controls.Add(btnSimpanPembayaran)
        Controls.Add(dtpTanggalPembayaran)
        Controls.Add(lblTanggalPembayaran)
        Controls.Add(cmbMetodePembayaran)
        Controls.Add(lblMetodePembayaran)
        Controls.Add(txtJumlahBayar)
        Controls.Add(lblJumlahBayar)
        Controls.Add(txtSisaTagihan)
        Controls.Add(lblSisaTagihan)
        Controls.Add(txtTotalDibayar)
        Controls.Add(lblTotalDibayar)
        Controls.Add(txtTotalTagihan)
        Controls.Add(lblTotalTagihan)
        Controls.Add(txtNamaPelanggan)
        Controls.Add(lblNamaPelanggan)
        Controls.Add(cmbPilihPesanan)
        Controls.Add(lblPilihPesanan)
        Controls.Add(pnlJudul)
        Font = New Font("Segoe UI", 10.0F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        MinimumSize = New Size(550, 450)
        Name = "FrmCatatPembayaran"
        StartPosition = FormStartPosition.CenterParent
        Text = "Catat Pembayaran"
        pnlJudul.ResumeLayout(False)
        pnlJudul.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents pnlJudul As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblPilihPesanan As System.Windows.Forms.Label
    Friend WithEvents cmbPilihPesanan As System.Windows.Forms.ComboBox
    Friend WithEvents lblNamaPelanggan As System.Windows.Forms.Label
    Friend WithEvents txtNamaPelanggan As System.Windows.Forms.TextBox
    Friend WithEvents lblTotalTagihan As System.Windows.Forms.Label
    Friend WithEvents txtTotalTagihan As System.Windows.Forms.TextBox
    Friend WithEvents lblTotalDibayar As System.Windows.Forms.Label
    Friend WithEvents txtTotalDibayar As System.Windows.Forms.TextBox
    Friend WithEvents lblSisaTagihan As System.Windows.Forms.Label
    Friend WithEvents txtSisaTagihan As System.Windows.Forms.TextBox
    Friend WithEvents lblJumlahBayar As System.Windows.Forms.Label
    Friend WithEvents txtJumlahBayar As System.Windows.Forms.TextBox
    Friend WithEvents lblMetodePembayaran As System.Windows.Forms.Label
    Friend WithEvents cmbMetodePembayaran As System.Windows.Forms.ComboBox
    Friend WithEvents lblTanggalPembayaran As System.Windows.Forms.Label
    Friend WithEvents dtpTanggalPembayaran As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnSimpanPembayaran As System.Windows.Forms.Button
    Friend WithEvents btnBatalPembayaran As System.Windows.Forms.Button

End Class