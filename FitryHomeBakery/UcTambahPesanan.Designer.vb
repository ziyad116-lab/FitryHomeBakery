<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UcTambahPesanan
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

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        tlpUtama = New TableLayoutPanel()
        Panel7 = New Panel()
        pnlIsiKeranjang = New Panel()
        flpKeranjang = New FlowLayoutPanel()
        pnlJudulKeranjang = New Panel()
        tlpJudulKeranjang = New TableLayoutPanel()
        lblJudulProduk = New Label()
        lblJudulQty = New Label()
        lblJudulSubtotal = New Label()
        FlowLayoutPanel1 = New FlowLayoutPanel()
        Label18 = New Label()
        Label19 = New Label()
        Label8 = New Label()
        Panel8 = New Panel()
        lblIdPesanan = New Label()
        btnBatal = New Button()
        lblJamAmbil = New Label()
        dtpJamAmbil = New DateTimePicker()
        btnSimpan = New Button()
        DateTimePicker2 = New DateTimePicker()
        Label26 = New Label()
        DateTimePicker1 = New DateTimePicker()
        Label25 = New Label()
        TextBox2 = New TextBox()
        TextBox1 = New TextBox()
        ComboBox1 = New ComboBox()
        Label23 = New Label()
        Label22 = New Label()
        Label21 = New Label()
        Label20 = New Label()
        pnlKatalog = New Panel()
        flpDaftar = New FlowLayoutPanel()
        tlpBarisContoh = New TableLayoutPanel()
        lblContohNama = New Label()
        lblContohKategori = New Label()
        lblContohHarga = New Label()
        lblContohStatus = New Label()
        btnContohMin = New Button()
        lblContohQty = New Label()
        btnContohPlus = New Button()
        lblTidakAda = New Label()
        pnlJudulKatalog = New Panel()
        tlpJudulKatalog = New TableLayoutPanel()
        lblJudulNama = New Label()
        lblJudulKategori = New Label()
        lblJudulHarga = New Label()
        lblJudulStatus = New Label()
        lblJudulJumlah = New Label()
        tlpFilter = New TableLayoutPanel()
        txtCari = New TextBox()
        cmbKategori = New ComboBox()
        Label1 = New Label()
        pnlHeader = New Panel()
        lblDeskripsiHalaman = New Label()
        tlpUtama.SuspendLayout()
        Panel7.SuspendLayout()
        pnlIsiKeranjang.SuspendLayout()
        pnlJudulKeranjang.SuspendLayout()
        tlpJudulKeranjang.SuspendLayout()
        FlowLayoutPanel1.SuspendLayout()
        Panel8.SuspendLayout()
        pnlKatalog.SuspendLayout()
        flpDaftar.SuspendLayout()
        tlpBarisContoh.SuspendLayout()
        pnlJudulKatalog.SuspendLayout()
        tlpJudulKatalog.SuspendLayout()
        tlpFilter.SuspendLayout()
        pnlHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' tlpUtama
        ' 
        tlpUtama.BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(238))
        tlpUtama.ColumnCount = 2
        tlpUtama.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 64.0F))
        tlpUtama.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 36.0F))
        tlpUtama.Controls.Add(Panel7, 1, 0)
        tlpUtama.Controls.Add(Panel8, 0, 1)
        tlpUtama.Controls.Add(pnlKatalog, 0, 0)
        tlpUtama.Dock = DockStyle.Fill
        tlpUtama.Location = New Point(0, 48)
        tlpUtama.Margin = New Padding(0)
        tlpUtama.Name = "tlpUtama"
        tlpUtama.RowCount = 2
        tlpUtama.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpUtama.RowStyles.Add(New RowStyle(SizeType.Absolute, 275.0F))
        tlpUtama.Size = New Size(1098, 673)
        tlpUtama.TabIndex = 10
        ' 
        ' Panel7
        ' 
        Panel7.BackColor = Color.White
        Panel7.Controls.Add(pnlIsiKeranjang)
        Panel7.Controls.Add(FlowLayoutPanel1)
        Panel7.Controls.Add(Label8)
        Panel7.Dock = DockStyle.Fill
        Panel7.Location = New Point(710, 8)
        Panel7.Margin = New Padding(8)
        Panel7.Name = "Panel7"
        tlpUtama.SetRowSpan(Panel7, 2)
        Panel7.Size = New Size(380, 657)
        Panel7.TabIndex = 7
        ' 
        ' pnlIsiKeranjang
        ' 
        pnlIsiKeranjang.BackColor = Color.White
        pnlIsiKeranjang.Controls.Add(flpKeranjang)
        pnlIsiKeranjang.Controls.Add(pnlJudulKeranjang)
        pnlIsiKeranjang.Dock = DockStyle.Fill
        pnlIsiKeranjang.Location = New Point(0, 56)
        pnlIsiKeranjang.Name = "pnlIsiKeranjang"
        pnlIsiKeranjang.Size = New Size(380, 551)
        pnlIsiKeranjang.TabIndex = 23
        ' 
        ' flpKeranjang
        ' 
        flpKeranjang.AutoScroll = True
        flpKeranjang.BackColor = Color.White
        flpKeranjang.Dock = DockStyle.Fill
        flpKeranjang.FlowDirection = FlowDirection.TopDown
        flpKeranjang.Location = New Point(0, 38)
        flpKeranjang.Name = "flpKeranjang"
        flpKeranjang.Padding = New Padding(12, 8, 12, 4)
        flpKeranjang.Size = New Size(380, 513)
        flpKeranjang.TabIndex = 1
        flpKeranjang.WrapContents = False
        ' 
        ' pnlJudulKeranjang
        ' 
        pnlJudulKeranjang.BackColor = Color.White
        pnlJudulKeranjang.Controls.Add(tlpJudulKeranjang)
        pnlJudulKeranjang.Dock = DockStyle.Top
        pnlJudulKeranjang.Location = New Point(0, 0)
        pnlJudulKeranjang.Name = "pnlJudulKeranjang"
        pnlJudulKeranjang.Padding = New Padding(12, 0, 12, 0)
        pnlJudulKeranjang.Size = New Size(380, 38)
        pnlJudulKeranjang.TabIndex = 0
        ' 
        ' tlpJudulKeranjang
        ' 
        tlpJudulKeranjang.BackColor = Color.White
        tlpJudulKeranjang.ColumnCount = 3
        tlpJudulKeranjang.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tlpJudulKeranjang.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 15.0F))
        tlpJudulKeranjang.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 35.0F))
        tlpJudulKeranjang.Controls.Add(lblJudulProduk, 0, 0)
        tlpJudulKeranjang.Controls.Add(lblJudulQty, 1, 0)
        tlpJudulKeranjang.Controls.Add(lblJudulSubtotal, 2, 0)
        tlpJudulKeranjang.Dock = DockStyle.Fill
        tlpJudulKeranjang.Location = New Point(12, 0)
        tlpJudulKeranjang.Margin = New Padding(0)
        tlpJudulKeranjang.Name = "tlpJudulKeranjang"
        tlpJudulKeranjang.RowCount = 1
        tlpJudulKeranjang.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpJudulKeranjang.Size = New Size(356, 38)
        tlpJudulKeranjang.TabIndex = 0
        ' 
        ' lblJudulProduk
        ' 
        lblJudulProduk.AutoEllipsis = True
        lblJudulProduk.Dock = DockStyle.Fill
        lblJudulProduk.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblJudulProduk.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblJudulProduk.Location = New Point(0, 0)
        lblJudulProduk.Margin = New Padding(0)
        lblJudulProduk.Name = "lblJudulProduk"
        lblJudulProduk.Size = New Size(178, 38)
        lblJudulProduk.TabIndex = 0
        lblJudulProduk.Text = "Produk"
        lblJudulProduk.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblJudulQty
        ' 
        lblJudulQty.AutoEllipsis = True
        lblJudulQty.Dock = DockStyle.Fill
        lblJudulQty.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblJudulQty.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblJudulQty.Location = New Point(178, 0)
        lblJudulQty.Margin = New Padding(0)
        lblJudulQty.Name = "lblJudulQty"
        lblJudulQty.Size = New Size(53, 38)
        lblJudulQty.TabIndex = 1
        lblJudulQty.Text = "Qty"
        lblJudulQty.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblJudulSubtotal
        ' 
        lblJudulSubtotal.AutoEllipsis = True
        lblJudulSubtotal.Dock = DockStyle.Fill
        lblJudulSubtotal.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblJudulSubtotal.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblJudulSubtotal.Location = New Point(231, 0)
        lblJudulSubtotal.Margin = New Padding(0)
        lblJudulSubtotal.Name = "lblJudulSubtotal"
        lblJudulSubtotal.Size = New Size(125, 38)
        lblJudulSubtotal.TabIndex = 2
        lblJudulSubtotal.Text = "Subtotal"
        lblJudulSubtotal.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' FlowLayoutPanel1
        ' 
        FlowLayoutPanel1.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        FlowLayoutPanel1.Controls.Add(Label18)
        FlowLayoutPanel1.Controls.Add(Label19)
        FlowLayoutPanel1.Dock = DockStyle.Bottom
        FlowLayoutPanel1.ForeColor = Color.White
        FlowLayoutPanel1.Location = New Point(0, 607)
        FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        FlowLayoutPanel1.Size = New Size(380, 50)
        FlowLayoutPanel1.TabIndex = 20
        FlowLayoutPanel1.WrapContents = False
        ' 
        ' Label18
        ' 
        Label18.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label18.ForeColor = Color.White
        Label18.Location = New Point(3, 0)
        Label18.Name = "Label18"
        Label18.Size = New Size(74, 42)
        Label18.TabIndex = 21
        Label18.Text = "Total"
        Label18.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label19
        ' 
        Label19.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Label19.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label19.Location = New Point(83, 3)
        Label19.Margin = New Padding(3)
        Label19.Name = "Label19"
        Label19.Size = New Size(285, 38)
        Label19.TabIndex = 22
        Label19.Text = "Rp0"
        Label19.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Label8
        ' 
        Label8.BackColor = Color.White
        Label8.Dock = DockStyle.Top
        Label8.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        Label8.Location = New Point(0, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(380, 56)
        Label8.TabIndex = 10
        Label8.Text = "Keranjang Pesanan"
        Label8.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Panel8
        ' 
        Panel8.BackColor = Color.White
        Panel8.Controls.Add(lblIdPesanan)
        Panel8.Controls.Add(btnBatal)
        Panel8.Controls.Add(lblJamAmbil)
        Panel8.Controls.Add(dtpJamAmbil)
        Panel8.Controls.Add(btnSimpan)
        Panel8.Controls.Add(DateTimePicker2)
        Panel8.Controls.Add(Label26)
        Panel8.Controls.Add(DateTimePicker1)
        Panel8.Controls.Add(Label25)
        Panel8.Controls.Add(TextBox2)
        Panel8.Controls.Add(TextBox1)
        Panel8.Controls.Add(ComboBox1)
        Panel8.Controls.Add(Label23)
        Panel8.Controls.Add(Label22)
        Panel8.Controls.Add(Label21)
        Panel8.Controls.Add(Label20)
        Panel8.Dock = DockStyle.Fill
        Panel8.Location = New Point(16, 406)
        Panel8.Margin = New Padding(16, 8, 8, 8)
        Panel8.Name = "Panel8"
        Panel8.Size = New Size(678, 259)
        Panel8.TabIndex = 8
        ' 
        ' lblIdPesanan
        ' 
        lblIdPesanan.AutoSize = True
        lblIdPesanan.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblIdPesanan.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblIdPesanan.Location = New Point(254, 14)
        lblIdPesanan.Name = "lblIdPesanan"
        lblIdPesanan.Size = New Size(243, 30)
        lblIdPesanan.TabIndex = 26
        lblIdPesanan.Text = "No. Pesanan: PSN-001"
        ' 
        ' btnBatal
        ' 
        btnBatal.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnBatal.BackColor = Color.FromArgb(CByte(176), CByte(58), CByte(46))
        btnBatal.Cursor = Cursors.Hand
        btnBatal.FlatAppearance.BorderSize = 0
        btnBatal.FlatStyle = FlatStyle.Flat
        btnBatal.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBatal.ForeColor = Color.White
        btnBatal.Location = New Point(343, 202)
        btnBatal.Name = "btnBatal"
        btnBatal.Size = New Size(150, 44)
        btnBatal.TabIndex = 7
        btnBatal.Text = "Batal"
        btnBatal.UseVisualStyleBackColor = False
        ' 
        ' lblJamAmbil
        ' 
        lblJamAmbil.AutoSize = True
        lblJamAmbil.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJamAmbil.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblJamAmbil.Location = New Point(410, 154)
        lblJamAmbil.Name = "lblJamAmbil"
        lblJamAmbil.Size = New Size(101, 25)
        lblJamAmbil.TabIndex = 25
        lblJamAmbil.Text = "Jam Ambil"
        ' 
        ' dtpJamAmbil
        ' 
        dtpJamAmbil.Format = DateTimePickerFormat.Time
        dtpJamAmbil.Location = New Point(520, 148)
        dtpJamAmbil.Name = "dtpJamAmbil"
        dtpJamAmbil.ShowUpDown = True
        dtpJamAmbil.Size = New Size(244, 34)
        dtpJamAmbil.TabIndex = 6
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnSimpan.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        btnSimpan.Cursor = Cursors.Hand
        btnSimpan.FlatAppearance.BorderSize = 0
        btnSimpan.FlatStyle = FlatStyle.Flat
        btnSimpan.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSimpan.ForeColor = Color.White
        btnSimpan.Location = New Point(503, 202)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(150, 44)
        btnSimpan.TabIndex = 8
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = False
        ' 
        ' DateTimePicker2
        ' 
        DateTimePicker2.Format = DateTimePickerFormat.Short
        DateTimePicker2.Location = New Point(520, 100)
        DateTimePicker2.Name = "DateTimePicker2"
        DateTimePicker2.Size = New Size(244, 34)
        DateTimePicker2.TabIndex = 5
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label26.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        Label26.Location = New Point(410, 106)
        Label26.Name = "Label26"
        Label26.Size = New Size(92, 25)
        Label26.TabIndex = 21
        Label26.Text = "Tgl Ambil"
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Format = DateTimePickerFormat.Short
        DateTimePicker1.Location = New Point(520, 52)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(244, 34)
        DateTimePicker1.TabIndex = 4
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label25.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        Label25.Location = New Point(410, 58)
        Label25.Name = "Label25"
        Label25.Size = New Size(91, 25)
        Label25.TabIndex = 19
        Label25.Text = "Tgl Pesan"
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(150, 100)
        TextBox2.Name = "TextBox2"
        TextBox2.PlaceholderText = "Nomor WhatsApp"
        TextBox2.Size = New Size(230, 34)
        TextBox2.TabIndex = 2
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(150, 52)
        TextBox1.Name = "TextBox1"
        TextBox1.PlaceholderText = "Nama pelanggan"
        TextBox1.Size = New Size(230, 34)
        TextBox1.TabIndex = 1
        ' 
        ' ComboBox1
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"Belum Bayar", "DP", "Lunas"})
        ComboBox1.Location = New Point(150, 148)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(230, 36)
        ComboBox1.TabIndex = 3
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label23.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        Label23.Location = New Point(20, 154)
        Label23.Name = "Label23"
        Label23.Size = New Size(117, 25)
        Label23.TabIndex = 14
        Label23.Text = "Pembayaran"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label22.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        Label22.Location = New Point(20, 106)
        Label22.Name = "Label22"
        Label22.Size = New Size(72, 25)
        Label22.TabIndex = 13
        Label22.Text = "No WA"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label21.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        Label21.Location = New Point(20, 58)
        Label21.Name = "Label21"
        Label21.Size = New Size(62, 25)
        Label21.TabIndex = 12
        Label21.Text = "Nama"
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label20.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        Label20.Location = New Point(20, 10)
        Label20.Name = "Label20"
        Label20.Size = New Size(194, 32)
        Label20.TabIndex = 2
        Label20.Text = "Data Pelanggan"
        ' 
        ' pnlKatalog
        ' 
        pnlKatalog.BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(238))
        pnlKatalog.Controls.Add(flpDaftar)
        pnlKatalog.Controls.Add(pnlJudulKatalog)
        pnlKatalog.Controls.Add(tlpFilter)
        pnlKatalog.Controls.Add(Label1)
        pnlKatalog.Dock = DockStyle.Fill
        pnlKatalog.Location = New Point(3, 3)
        pnlKatalog.Name = "pnlKatalog"
        pnlKatalog.Padding = New Padding(10)
        pnlKatalog.Size = New Size(696, 392)
        pnlKatalog.TabIndex = 6
        ' 
        ' flpDaftar
        ' 
        flpDaftar.AutoScroll = True
        flpDaftar.BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(238))
        flpDaftar.Controls.Add(tlpBarisContoh)
        flpDaftar.Controls.Add(lblTidakAda)
        flpDaftar.Dock = DockStyle.Fill
        flpDaftar.FlowDirection = FlowDirection.TopDown
        flpDaftar.Location = New Point(10, 150)
        flpDaftar.Name = "flpDaftar"
        flpDaftar.Padding = New Padding(10, 6, 10, 4)
        flpDaftar.Size = New Size(676, 232)
        flpDaftar.TabIndex = 4
        flpDaftar.WrapContents = False
        ' 
        ' tlpBarisContoh
        ' 
        tlpBarisContoh.BackColor = Color.White
        tlpBarisContoh.ColumnCount = 7
        tlpBarisContoh.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpBarisContoh.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 160.0F))
        tlpBarisContoh.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 152.0F))
        tlpBarisContoh.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 184.0F))
        tlpBarisContoh.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 58.0F))
        tlpBarisContoh.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 70.0F))
        tlpBarisContoh.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 58.0F))
        tlpBarisContoh.Controls.Add(lblContohNama, 0, 0)
        tlpBarisContoh.Controls.Add(lblContohKategori, 1, 0)
        tlpBarisContoh.Controls.Add(lblContohHarga, 2, 0)
        tlpBarisContoh.Controls.Add(lblContohStatus, 3, 0)
        tlpBarisContoh.Controls.Add(btnContohMin, 4, 0)
        tlpBarisContoh.Controls.Add(lblContohQty, 5, 0)
        tlpBarisContoh.Controls.Add(btnContohPlus, 6, 0)
        tlpBarisContoh.Location = New Point(10, 6)
        tlpBarisContoh.Margin = New Padding(0, 0, 0, 10)
        tlpBarisContoh.Name = "tlpBarisContoh"
        tlpBarisContoh.RowCount = 1
        tlpBarisContoh.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpBarisContoh.Size = New Size(640, 70)
        tlpBarisContoh.TabIndex = 0
        ' 
        ' lblContohNama
        ' 
        lblContohNama.AutoEllipsis = True
        lblContohNama.Dock = DockStyle.Fill
        lblContohNama.Font = New Font("Segoe UI Semibold", 9.5F)
        lblContohNama.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        lblContohNama.Location = New Point(0, 0)
        lblContohNama.Margin = New Padding(0)
        lblContohNama.Name = "lblContohNama"
        lblContohNama.Padding = New Padding(16, 0, 0, 0)
        lblContohNama.Size = New Size(1, 70)
        lblContohNama.TabIndex = 0
        lblContohNama.Text = "Bolen Pisang"
        lblContohNama.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblContohKategori
        ' 
        lblContohKategori.AutoEllipsis = True
        lblContohKategori.Dock = DockStyle.Fill
        lblContohKategori.Font = New Font("Segoe UI", 9.5F)
        lblContohKategori.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblContohKategori.Location = New Point(-42, 0)
        lblContohKategori.Margin = New Padding(0)
        lblContohKategori.Name = "lblContohKategori"
        lblContohKategori.Size = New Size(160, 70)
        lblContohKategori.TabIndex = 1
        lblContohKategori.Text = "Bolen"
        lblContohKategori.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblContohHarga
        ' 
        lblContohHarga.AutoEllipsis = True
        lblContohHarga.Dock = DockStyle.Fill
        lblContohHarga.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblContohHarga.ForeColor = Color.FromArgb(CByte(184), CByte(111), CByte(82))
        lblContohHarga.Location = New Point(118, 0)
        lblContohHarga.Margin = New Padding(0)
        lblContohHarga.Name = "lblContohHarga"
        lblContohHarga.Size = New Size(152, 70)
        lblContohHarga.TabIndex = 2
        lblContohHarga.Text = "Rp5.000"
        lblContohHarga.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblContohStatus
        ' 
        lblContohStatus.BackColor = Color.FromArgb(CByte(46), CByte(125), CByte(50))
        lblContohStatus.Dock = DockStyle.Fill
        lblContohStatus.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        lblContohStatus.ForeColor = Color.White
        lblContohStatus.Location = New Point(276, 16)
        lblContohStatus.Margin = New Padding(6, 16, 6, 16)
        lblContohStatus.Name = "lblContohStatus"
        lblContohStatus.Size = New Size(172, 38)
        lblContohStatus.TabIndex = 3
        lblContohStatus.Text = "Tersedia"
        lblContohStatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnContohMin
        ' 
        btnContohMin.BackColor = Color.FromArgb(CByte(200), CByte(190), CByte(184))
        btnContohMin.Cursor = Cursors.Hand
        btnContohMin.Dock = DockStyle.Fill
        btnContohMin.Enabled = False
        btnContohMin.FlatAppearance.BorderSize = 0
        btnContohMin.FlatStyle = FlatStyle.Flat
        btnContohMin.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnContohMin.ForeColor = Color.White
        btnContohMin.Location = New Point(457, 11)
        btnContohMin.Margin = New Padding(3, 11, 3, 11)
        btnContohMin.Name = "btnContohMin"
        btnContohMin.Size = New Size(52, 48)
        btnContohMin.TabIndex = 4
        btnContohMin.Text = "-"
        btnContohMin.UseVisualStyleBackColor = False
        ' 
        ' lblContohQty
        ' 
        lblContohQty.Dock = DockStyle.Fill
        lblContohQty.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblContohQty.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        lblContohQty.Location = New Point(512, 0)
        lblContohQty.Margin = New Padding(0)
        lblContohQty.Name = "lblContohQty"
        lblContohQty.Size = New Size(70, 70)
        lblContohQty.TabIndex = 5
        lblContohQty.Text = "0"
        lblContohQty.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnContohPlus
        ' 
        btnContohPlus.BackColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        btnContohPlus.Cursor = Cursors.Hand
        btnContohPlus.Dock = DockStyle.Fill
        btnContohPlus.FlatAppearance.BorderSize = 0
        btnContohPlus.FlatStyle = FlatStyle.Flat
        btnContohPlus.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnContohPlus.ForeColor = Color.White
        btnContohPlus.Location = New Point(585, 11)
        btnContohPlus.Margin = New Padding(3, 11, 3, 11)
        btnContohPlus.Name = "btnContohPlus"
        btnContohPlus.Size = New Size(52, 48)
        btnContohPlus.TabIndex = 6
        btnContohPlus.Text = "+"
        btnContohPlus.UseVisualStyleBackColor = False
        ' 
        ' lblTidakAda
        ' 
        lblTidakAda.Font = New Font("Segoe UI", 9.5F)
        lblTidakAda.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblTidakAda.Location = New Point(13, 86)
        lblTidakAda.Name = "lblTidakAda"
        lblTidakAda.Size = New Size(640, 64)
        lblTidakAda.TabIndex = 1
        lblTidakAda.Text = "Produk tidak ditemukan"
        lblTidakAda.TextAlign = ContentAlignment.MiddleCenter
        lblTidakAda.Visible = False
        ' 
        ' pnlJudulKatalog
        ' 
        pnlJudulKatalog.BackColor = Color.FromArgb(CByte(238), CByte(228), CByte(220))
        pnlJudulKatalog.Controls.Add(tlpJudulKatalog)
        pnlJudulKatalog.Dock = DockStyle.Top
        pnlJudulKatalog.Location = New Point(10, 110)
        pnlJudulKatalog.Name = "pnlJudulKatalog"
        pnlJudulKatalog.Padding = New Padding(10, 0, 27, 0)
        pnlJudulKatalog.Size = New Size(676, 40)
        pnlJudulKatalog.TabIndex = 3
        ' 
        ' tlpJudulKatalog
        ' 
        tlpJudulKatalog.BackColor = Color.FromArgb(CByte(238), CByte(228), CByte(220))
        tlpJudulKatalog.ColumnCount = 7
        tlpJudulKatalog.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpJudulKatalog.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 160.0F))
        tlpJudulKatalog.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 152.0F))
        tlpJudulKatalog.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 184.0F))
        tlpJudulKatalog.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 58.0F))
        tlpJudulKatalog.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 70.0F))
        tlpJudulKatalog.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 58.0F))
        tlpJudulKatalog.Controls.Add(lblJudulNama, 0, 0)
        tlpJudulKatalog.Controls.Add(lblJudulKategori, 1, 0)
        tlpJudulKatalog.Controls.Add(lblJudulHarga, 2, 0)
        tlpJudulKatalog.Controls.Add(lblJudulStatus, 3, 0)
        tlpJudulKatalog.Controls.Add(lblJudulJumlah, 4, 0)
        tlpJudulKatalog.Dock = DockStyle.Fill
        tlpJudulKatalog.Location = New Point(10, 0)
        tlpJudulKatalog.Margin = New Padding(0)
        tlpJudulKatalog.Name = "tlpJudulKatalog"
        tlpJudulKatalog.RowCount = 1
        tlpJudulKatalog.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpJudulKatalog.Size = New Size(639, 40)
        tlpJudulKatalog.TabIndex = 0
        ' 
        ' lblJudulNama
        ' 
        lblJudulNama.AutoEllipsis = True
        lblJudulNama.Dock = DockStyle.Fill
        lblJudulNama.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblJudulNama.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblJudulNama.Location = New Point(0, 0)
        lblJudulNama.Margin = New Padding(0)
        lblJudulNama.Name = "lblJudulNama"
        lblJudulNama.Padding = New Padding(16, 0, 0, 0)
        lblJudulNama.Size = New Size(1, 40)
        lblJudulNama.TabIndex = 0
        lblJudulNama.Text = "Nama Produk"
        lblJudulNama.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblJudulKategori
        ' 
        lblJudulKategori.AutoEllipsis = True
        lblJudulKategori.Dock = DockStyle.Fill
        lblJudulKategori.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblJudulKategori.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblJudulKategori.Location = New Point(-43, 0)
        lblJudulKategori.Margin = New Padding(0)
        lblJudulKategori.Name = "lblJudulKategori"
        lblJudulKategori.Size = New Size(160, 40)
        lblJudulKategori.TabIndex = 1
        lblJudulKategori.Text = "Kategori"
        lblJudulKategori.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblJudulHarga
        ' 
        lblJudulHarga.AutoEllipsis = True
        lblJudulHarga.Dock = DockStyle.Fill
        lblJudulHarga.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblJudulHarga.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblJudulHarga.Location = New Point(117, 0)
        lblJudulHarga.Margin = New Padding(0)
        lblJudulHarga.Name = "lblJudulHarga"
        lblJudulHarga.Size = New Size(152, 40)
        lblJudulHarga.TabIndex = 2
        lblJudulHarga.Text = "Harga"
        lblJudulHarga.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblJudulStatus
        ' 
        lblJudulStatus.AutoEllipsis = True
        lblJudulStatus.Dock = DockStyle.Fill
        lblJudulStatus.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblJudulStatus.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblJudulStatus.Location = New Point(269, 0)
        lblJudulStatus.Margin = New Padding(0)
        lblJudulStatus.Name = "lblJudulStatus"
        lblJudulStatus.Size = New Size(184, 40)
        lblJudulStatus.TabIndex = 3
        lblJudulStatus.Text = "Status"
        lblJudulStatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblJudulJumlah
        ' 
        lblJudulJumlah.AutoEllipsis = True
        tlpJudulKatalog.SetColumnSpan(lblJudulJumlah, 3)
        lblJudulJumlah.Dock = DockStyle.Fill
        lblJudulJumlah.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblJudulJumlah.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblJudulJumlah.Location = New Point(453, 0)
        lblJudulJumlah.Margin = New Padding(0)
        lblJudulJumlah.Name = "lblJudulJumlah"
        lblJudulJumlah.Size = New Size(186, 40)
        lblJudulJumlah.TabIndex = 4
        lblJudulJumlah.Text = "Jumlah"
        lblJudulJumlah.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' tlpFilter
        ' 
        tlpFilter.BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(238))
        tlpFilter.ColumnCount = 2
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 62.0F))
        tlpFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38.0F))
        tlpFilter.Controls.Add(txtCari, 0, 0)
        tlpFilter.Controls.Add(cmbKategori, 1, 0)
        tlpFilter.Dock = DockStyle.Top
        tlpFilter.Location = New Point(10, 60)
        tlpFilter.Margin = New Padding(0)
        tlpFilter.Name = "tlpFilter"
        tlpFilter.RowCount = 1
        tlpFilter.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlpFilter.Size = New Size(676, 50)
        tlpFilter.TabIndex = 2
        ' 
        ' txtCari
        ' 
        txtCari.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtCari.Location = New Point(10, 8)
        txtCari.Margin = New Padding(10, 3, 12, 3)
        txtCari.Name = "txtCari"
        txtCari.PlaceholderText = "Cari nama produk..."
        txtCari.Size = New Size(397, 34)
        txtCari.TabIndex = 0
        ' 
        ' cmbKategori
        ' 
        cmbKategori.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKategori.FormattingEnabled = True
        cmbKategori.Items.AddRange(New Object() {"Semua Kategori", "Bolen", "Donat", "Brownies", "Asinan", "Bolu", "Pizza"})
        cmbKategori.Location = New Point(422, 8)
        cmbKategori.Margin = New Padding(3, 3, 10, 3)
        cmbKategori.Name = "cmbKategori"
        cmbKategori.Size = New Size(244, 36)
        cmbKategori.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.Dock = DockStyle.Top
        Label1.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        Label1.Location = New Point(10, 10)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(10, 0, 0, 0)
        Label1.Size = New Size(676, 50)
        Label1.TabIndex = 1
        Label1.Text = "Katalog Produk"
        Label1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        pnlHeader.Controls.Add(lblDeskripsiHalaman)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1098, 48)
        pnlHeader.TabIndex = 9
        ' 
        ' lblDeskripsiHalaman
        ' 
        lblDeskripsiHalaman.AutoSize = True
        lblDeskripsiHalaman.Font = New Font("Segoe UI", 10.5F)
        lblDeskripsiHalaman.ForeColor = Color.FromArgb(CByte(238), CByte(228), CByte(220))
        lblDeskripsiHalaman.Location = New Point(24, 10)
        lblDeskripsiHalaman.Name = "lblDeskripsiHalaman"
        lblDeskripsiHalaman.Size = New Size(629, 30)
        lblDeskripsiHalaman.TabIndex = 0
        lblDeskripsiHalaman.Text = "Pilih produk dan isi data pelanggan untuk mencatat pesanan baru."
        ' 
        ' UcTambahPesanan
        ' 
        AutoScaleDimensions = New SizeF(11.0F, 28.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(238))
        Controls.Add(tlpUtama)
        Controls.Add(pnlHeader)
        Font = New Font("Segoe UI", 10.0F)
        Name = "UcTambahPesanan"
        Size = New Size(1098, 721)
        tlpUtama.ResumeLayout(False)
        Panel7.ResumeLayout(False)
        pnlIsiKeranjang.ResumeLayout(False)
        pnlJudulKeranjang.ResumeLayout(False)
        tlpJudulKeranjang.ResumeLayout(False)
        FlowLayoutPanel1.ResumeLayout(False)
        Panel8.ResumeLayout(False)
        Panel8.PerformLayout()
        pnlKatalog.ResumeLayout(False)
        flpDaftar.ResumeLayout(False)
        tlpBarisContoh.ResumeLayout(False)
        pnlJudulKatalog.ResumeLayout(False)
        tlpJudulKatalog.ResumeLayout(False)
        tlpFilter.ResumeLayout(False)
        tlpFilter.PerformLayout()
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents tlpUtama As TableLayoutPanel
    Friend WithEvents Panel8 As Panel
    Friend WithEvents lblIdPesanan As Label
    Friend WithEvents lblJamAmbil As Label
    Friend WithEvents dtpJamAmbil As DateTimePicker
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblDeskripsiHalaman As Label
    Friend WithEvents btnBatal As Button
    Friend WithEvents btnSimpan As Button
    Friend WithEvents DateTimePicker2 As DateTimePicker
    Friend WithEvents Label26 As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents Label25 As Label
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label23 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Panel7 As Panel
    Friend WithEvents pnlIsiKeranjang As Panel
    Friend WithEvents flpKeranjang As FlowLayoutPanel
    Friend WithEvents pnlJudulKeranjang As Panel
    Friend WithEvents tlpJudulKeranjang As TableLayoutPanel
    Friend WithEvents lblJudulProduk As Label
    Friend WithEvents lblJudulQty As Label
    Friend WithEvents lblJudulSubtotal As Label
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents Label18 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents pnlKatalog As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents tlpFilter As TableLayoutPanel
    Friend WithEvents txtCari As TextBox
    Friend WithEvents cmbKategori As ComboBox
    Friend WithEvents pnlJudulKatalog As Panel
    Friend WithEvents tlpJudulKatalog As TableLayoutPanel
    Friend WithEvents lblJudulNama As Label
    Friend WithEvents lblJudulKategori As Label
    Friend WithEvents lblJudulHarga As Label
    Friend WithEvents lblJudulStatus As Label
    Friend WithEvents lblJudulJumlah As Label
    Friend WithEvents flpDaftar As FlowLayoutPanel
    Friend WithEvents lblTidakAda As Label
    Friend WithEvents tlpBarisContoh As TableLayoutPanel
    Friend WithEvents lblContohNama As Label
    Friend WithEvents lblContohKategori As Label
    Friend WithEvents lblContohHarga As Label
    Friend WithEvents lblContohStatus As Label
    Friend WithEvents btnContohMin As Button
    Friend WithEvents lblContohQty As Label
    Friend WithEvents btnContohPlus As Button

End Class