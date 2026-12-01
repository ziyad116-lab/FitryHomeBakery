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
        pnlJudul.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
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
        lblJudul.Font = New Font("Segoe UI", 15F, FontStyle.Bold)
        lblJudul.ForeColor = Color.White
        lblJudul.Location = New Point(24, 12)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(274, 41)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Catat Pembayaran"
        ' 
        ' lblPilihPesanan
        ' 
        lblPilihPesanan.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblPilihPesanan.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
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
        cmbPilihPesanan.FormattingEnabled = True
        cmbPilihPesanan.Location = New Point(190, 76)
        cmbPilihPesanan.Name = "cmbPilihPesanan"
        cmbPilihPesanan.Size = New Size(360, 36)
        cmbPilihPesanan.TabIndex = 0
        ' 
        ' lblNamaPelanggan
        ' 
        lblNamaPelanggan.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblNamaPelanggan.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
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
        txtNamaPelanggan.BackColor = Color.FromArgb(CByte(232), CByte(222), CByte(211))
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
        lblTotalTagihan.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblTotalTagihan.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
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
        txtTotalTagihan.BackColor = Color.FromArgb(CByte(232), CByte(222), CByte(211))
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
        lblTotalDibayar.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblTotalDibayar.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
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
        txtTotalDibayar.BackColor = Color.FromArgb(CByte(232), CByte(222), CByte(211))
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
        lblSisaTagihan.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblSisaTagihan.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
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
        txtSisaTagihan.BackColor = Color.FromArgb(CByte(232), CByte(222), CByte(211))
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
        lblJumlahBayar.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblJumlahBayar.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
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
        txtJumlahBayar.BorderStyle = BorderStyle.FixedSingle
        txtJumlahBayar.Location = New Point(190, 276)
        txtJumlahBayar.Name = "txtJumlahBayar"
        txtJumlahBayar.Size = New Size(360, 34)
        txtJumlahBayar.TabIndex = 1
        ' 
        ' lblMetodePembayaran
        ' 
        lblMetodePembayaran.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblMetodePembayaran.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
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
        cmbMetodePembayaran.FormattingEnabled = True
        cmbMetodePembayaran.Items.AddRange(New Object() {"Tunai", "Transfer Bank", "QRIS"})
        cmbMetodePembayaran.Location = New Point(190, 316)
        cmbMetodePembayaran.Name = "cmbMetodePembayaran"
        cmbMetodePembayaran.Size = New Size(360, 36)
        cmbMetodePembayaran.TabIndex = 2
        ' 
        ' lblTanggalPembayaran
        ' 
        lblTanggalPembayaran.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblTanggalPembayaran.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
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
        dtpTanggalPembayaran.Location = New Point(190, 356)
        dtpTanggalPembayaran.Name = "dtpTanggalPembayaran"
        dtpTanggalPembayaran.Size = New Size(160, 34)
        dtpTanggalPembayaran.TabIndex = 3
        ' 
        ' btnSimpanPembayaran
        ' 
        btnSimpanPembayaran.BackColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        btnSimpanPembayaran.Cursor = Cursors.Hand
        btnSimpanPembayaran.FlatAppearance.BorderSize = 0
        btnSimpanPembayaran.FlatStyle = FlatStyle.Flat
        btnSimpanPembayaran.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnSimpanPembayaran.ForeColor = Color.White
        btnSimpanPembayaran.Location = New Point(190, 406)
        btnSimpanPembayaran.Name = "btnSimpanPembayaran"
        btnSimpanPembayaran.Size = New Size(120, 40)
        btnSimpanPembayaran.TabIndex = 4
        btnSimpanPembayaran.Text = "Simpan Pembayaran"
        btnSimpanPembayaran.UseVisualStyleBackColor = False
        ' 
        ' btnBatalPembayaran
        ' 
        btnBatalPembayaran.BackColor = Color.FromArgb(CByte(176), CByte(58), CByte(46))
        btnBatalPembayaran.Cursor = Cursors.Hand
        btnBatalPembayaran.FlatAppearance.BorderSize = 0
        btnBatalPembayaran.FlatStyle = FlatStyle.Flat
        btnBatalPembayaran.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnBatalPembayaran.ForeColor = Color.White
        btnBatalPembayaran.Location = New Point(325, 406)
        btnBatalPembayaran.Name = "btnBatalPembayaran"
        btnBatalPembayaran.Size = New Size(120, 40)
        btnBatalPembayaran.TabIndex = 5
        btnBatalPembayaran.Text = "Batal"
        btnBatalPembayaran.UseVisualStyleBackColor = False
        ' 
        ' FrmCatatPembayaran
        ' 
        AcceptButton = btnSimpanPembayaran
        AutoScaleDimensions = New SizeF(11F, 28F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(238))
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
        Font = New Font("Segoe UI", 10F)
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
