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
        Me.tlpUtama = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.pnlIsiKeranjang = New System.Windows.Forms.Panel()
        Me.flpKeranjang = New System.Windows.Forms.FlowLayoutPanel()
        Me.pnlJudulKeranjang = New System.Windows.Forms.Panel()
        Me.tlpJudulKeranjang = New System.Windows.Forms.TableLayoutPanel()
        Me.lblJudulProduk = New System.Windows.Forms.Label()
        Me.lblJudulQty = New System.Windows.Forms.Label()
        Me.lblJudulSubtotal = New System.Windows.Forms.Label()
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.lblIdPesanan = New System.Windows.Forms.Label()
        Me.btnBatal = New System.Windows.Forms.Button()
        Me.lblJamAmbil = New System.Windows.Forms.Label()
        Me.dtpJamAmbil = New System.Windows.Forms.DateTimePicker()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.DateTimePicker2 = New System.Windows.Forms.DateTimePicker()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.pnlKatalog = New System.Windows.Forms.Panel()
        Me.flpDaftar = New System.Windows.Forms.FlowLayoutPanel()
        Me.tlpBarisContoh = New System.Windows.Forms.TableLayoutPanel()
        Me.lblContohNama = New System.Windows.Forms.Label()
        Me.lblContohKategori = New System.Windows.Forms.Label()
        Me.lblContohHarga = New System.Windows.Forms.Label()
        Me.lblContohStatus = New System.Windows.Forms.Label()
        Me.btnContohMin = New System.Windows.Forms.Button()
        Me.lblContohQty = New System.Windows.Forms.Label()
        Me.btnContohPlus = New System.Windows.Forms.Button()
        Me.lblTidakAda = New System.Windows.Forms.Label()
        Me.pnlJudulKatalog = New System.Windows.Forms.Panel()
        Me.tlpJudulKatalog = New System.Windows.Forms.TableLayoutPanel()
        Me.lblJudulNama = New System.Windows.Forms.Label()
        Me.lblJudulKategori = New System.Windows.Forms.Label()
        Me.lblJudulHarga = New System.Windows.Forms.Label()
        Me.lblJudulStatus = New System.Windows.Forms.Label()
        Me.lblJudulJumlah = New System.Windows.Forms.Label()
        Me.tlpFilter = New System.Windows.Forms.TableLayoutPanel()
        Me.txtCari = New System.Windows.Forms.TextBox()
        Me.cmbKategori = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblDeskripsiHalaman = New System.Windows.Forms.Label()
        Me.tlpUtama.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.pnlIsiKeranjang.SuspendLayout()
        Me.pnlJudulKeranjang.SuspendLayout()
        Me.tlpJudulKeranjang.SuspendLayout()
        Me.FlowLayoutPanel1.SuspendLayout()
        Me.Panel8.SuspendLayout()
        Me.pnlKatalog.SuspendLayout()
        Me.flpDaftar.SuspendLayout()
        Me.tlpBarisContoh.SuspendLayout()
        Me.pnlJudulKatalog.SuspendLayout()
        Me.tlpJudulKatalog.SuspendLayout()
        Me.tlpFilter.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'tlpUtama
        '
        Me.tlpUtama.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.tlpUtama.ColumnCount = 2
        Me.tlpUtama.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64.0!))
        Me.tlpUtama.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36.0!))
        Me.tlpUtama.Controls.Add(Me.Panel7, 1, 0)
        Me.tlpUtama.Controls.Add(Me.Panel8, 0, 1)
        Me.tlpUtama.Controls.Add(Me.pnlKatalog, 0, 0)
        Me.tlpUtama.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpUtama.Location = New System.Drawing.Point(0, 0)
        Me.tlpUtama.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpUtama.Name = "tlpUtama"
        Me.tlpUtama.RowCount = 2
        Me.tlpUtama.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpUtama.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 275.0!))
        Me.tlpUtama.Size = New System.Drawing.Size(1098, 721)
        Me.tlpUtama.TabIndex = 10
        '
        'Panel7
        '
        Me.Panel7.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.Panel7.Controls.Add(Me.pnlIsiKeranjang)
        Me.Panel7.Controls.Add(Me.FlowLayoutPanel1)
        Me.Panel7.Controls.Add(Me.Label8)
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel7.Location = New System.Drawing.Point(710, 8)
        Me.Panel7.Margin = New System.Windows.Forms.Padding(8)
        Me.Panel7.Name = "Panel7"
        Me.tlpUtama.SetRowSpan(Me.Panel7, 2)
        Me.Panel7.Size = New System.Drawing.Size(380, 705)
        Me.Panel7.TabIndex = 7
        '
        'pnlIsiKeranjang
        '
        Me.pnlIsiKeranjang.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pnlIsiKeranjang.Controls.Add(Me.flpKeranjang)
        Me.pnlIsiKeranjang.Controls.Add(Me.pnlJudulKeranjang)
        Me.pnlIsiKeranjang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlIsiKeranjang.Location = New System.Drawing.Point(0, 56)
        Me.pnlIsiKeranjang.Name = "pnlIsiKeranjang"
        Me.pnlIsiKeranjang.Size = New System.Drawing.Size(380, 599)
        Me.pnlIsiKeranjang.TabIndex = 23
        '
        'flpKeranjang
        '
        Me.flpKeranjang.AutoScroll = True
        Me.flpKeranjang.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.flpKeranjang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpKeranjang.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flpKeranjang.Location = New System.Drawing.Point(0, 38)
        Me.flpKeranjang.Name = "flpKeranjang"
        Me.flpKeranjang.Padding = New System.Windows.Forms.Padding(12, 8, 12, 4)
        Me.flpKeranjang.Size = New System.Drawing.Size(380, 561)
        Me.flpKeranjang.TabIndex = 1
        Me.flpKeranjang.WrapContents = False
        '
        'pnlJudulKeranjang
        '
        Me.pnlJudulKeranjang.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pnlJudulKeranjang.Controls.Add(Me.tlpJudulKeranjang)
        Me.pnlJudulKeranjang.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlJudulKeranjang.Location = New System.Drawing.Point(0, 0)
        Me.pnlJudulKeranjang.Name = "pnlJudulKeranjang"
        Me.pnlJudulKeranjang.Padding = New System.Windows.Forms.Padding(12, 0, 12, 0)
        Me.pnlJudulKeranjang.Size = New System.Drawing.Size(380, 38)
        Me.pnlJudulKeranjang.TabIndex = 0
        '
        'tlpJudulKeranjang
        '
        Me.tlpJudulKeranjang.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.tlpJudulKeranjang.ColumnCount = 3
        Me.tlpJudulKeranjang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpJudulKeranjang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15.0!))
        Me.tlpJudulKeranjang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35.0!))
        Me.tlpJudulKeranjang.Controls.Add(Me.lblJudulProduk, 0, 0)
        Me.tlpJudulKeranjang.Controls.Add(Me.lblJudulQty, 1, 0)
        Me.tlpJudulKeranjang.Controls.Add(Me.lblJudulSubtotal, 2, 0)
        Me.tlpJudulKeranjang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpJudulKeranjang.Location = New System.Drawing.Point(12, 0)
        Me.tlpJudulKeranjang.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpJudulKeranjang.Name = "tlpJudulKeranjang"
        Me.tlpJudulKeranjang.RowCount = 1
        Me.tlpJudulKeranjang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpJudulKeranjang.Size = New System.Drawing.Size(356, 38)
        Me.tlpJudulKeranjang.TabIndex = 0
        '
        'lblJudulProduk
        '
        Me.lblJudulProduk.AutoEllipsis = True
        Me.lblJudulProduk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJudulProduk.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulProduk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(95, Byte), Integer))
        Me.lblJudulProduk.Location = New System.Drawing.Point(0, 0)
        Me.lblJudulProduk.Margin = New System.Windows.Forms.Padding(0)
        Me.lblJudulProduk.Name = "lblJudulProduk"
        Me.lblJudulProduk.Size = New System.Drawing.Size(178, 38)
        Me.lblJudulProduk.TabIndex = 0
        Me.lblJudulProduk.Text = "Produk"
        Me.lblJudulProduk.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblJudulQty
        '
        Me.lblJudulQty.AutoEllipsis = True
        Me.lblJudulQty.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJudulQty.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulQty.ForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(95, Byte), Integer))
        Me.lblJudulQty.Location = New System.Drawing.Point(178, 0)
        Me.lblJudulQty.Margin = New System.Windows.Forms.Padding(0)
        Me.lblJudulQty.Name = "lblJudulQty"
        Me.lblJudulQty.Size = New System.Drawing.Size(53, 38)
        Me.lblJudulQty.TabIndex = 1
        Me.lblJudulQty.Text = "Qty"
        Me.lblJudulQty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblJudulSubtotal
        '
        Me.lblJudulSubtotal.AutoEllipsis = True
        Me.lblJudulSubtotal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJudulSubtotal.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulSubtotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(95, Byte), Integer))
        Me.lblJudulSubtotal.Location = New System.Drawing.Point(231, 0)
        Me.lblJudulSubtotal.Margin = New System.Windows.Forms.Padding(0)
        Me.lblJudulSubtotal.Name = "lblJudulSubtotal"
        Me.lblJudulSubtotal.Size = New System.Drawing.Size(125, 38)
        Me.lblJudulSubtotal.TabIndex = 2
        Me.lblJudulSubtotal.Text = "Subtotal"
        Me.lblJudulSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.FlowLayoutPanel1.Controls.Add(Me.Label18)
        Me.FlowLayoutPanel1.Controls.Add(Me.Label19)
        Me.FlowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.FlowLayoutPanel1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(0, 655)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(380, 50)
        Me.FlowLayoutPanel1.TabIndex = 20
        Me.FlowLayoutPanel1.WrapContents = False
        '
        'Label18
        '
        Me.Label18.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.Label18.Location = New System.Drawing.Point(3, 0)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(74, 42)
        Me.Label18.TabIndex = 21
        Me.Label18.Text = "Total"
        Me.Label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label19
        '
        Me.Label19.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label19.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(83, 3)
        Me.Label19.Margin = New System.Windows.Forms.Padding(3)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(285, 38)
        Me.Label19.TabIndex = 22
        Me.Label19.Text = "Rp0"
        Me.Label19.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label8
        '
        Me.Label8.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.Label8.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(0, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(380, 56)
        Me.Label8.TabIndex = 10
        Me.Label8.Text = "Keranjang Pesanan"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel8
        '
        Me.Panel8.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.Panel8.Controls.Add(Me.lblIdPesanan)
        Me.Panel8.Controls.Add(Me.btnBatal)
        Me.Panel8.Controls.Add(Me.lblJamAmbil)
        Me.Panel8.Controls.Add(Me.dtpJamAmbil)
        Me.Panel8.Controls.Add(Me.btnSimpan)
        Me.Panel8.Controls.Add(Me.DateTimePicker2)
        Me.Panel8.Controls.Add(Me.Label26)
        Me.Panel8.Controls.Add(Me.DateTimePicker1)
        Me.Panel8.Controls.Add(Me.Label25)
        Me.Panel8.Controls.Add(Me.TextBox2)
        Me.Panel8.Controls.Add(Me.TextBox1)
        Me.Panel8.Controls.Add(Me.ComboBox1)
        Me.Panel8.Controls.Add(Me.Label23)
        Me.Panel8.Controls.Add(Me.Label22)
        Me.Panel8.Controls.Add(Me.Label21)
        Me.Panel8.Controls.Add(Me.Label20)
        Me.Panel8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel8.Location = New System.Drawing.Point(16, 454)
        Me.Panel8.Margin = New System.Windows.Forms.Padding(16, 8, 8, 8)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(678, 259)
        Me.Panel8.TabIndex = 8
        '
        'lblIdPesanan
        '
        Me.lblIdPesanan.AutoSize = True
        Me.lblIdPesanan.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblIdPesanan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(122, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblIdPesanan.Location = New System.Drawing.Point(254, 14)
        Me.lblIdPesanan.Name = "lblIdPesanan"
        Me.lblIdPesanan.Size = New System.Drawing.Size(0, 30)
        Me.lblIdPesanan.TabIndex = 26
        '
        'btnBatal
        '
        Me.btnBatal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnBatal.BackColor = System.Drawing.Color.FromArgb(CType(CType(185, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.btnBatal.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBatal.FlatAppearance.BorderSize = 0
        Me.btnBatal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(164, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(88, Byte), Integer))
        Me.btnBatal.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(222, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.btnBatal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatal.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBatal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnBatal.Location = New System.Drawing.Point(343, 202)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Size = New System.Drawing.Size(150, 44)
        Me.btnBatal.TabIndex = 7
        Me.btnBatal.Text = "Batal"
        Me.btnBatal.UseVisualStyleBackColor = False
        '
        'lblJamAmbil
        '
        Me.lblJamAmbil.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblJamAmbil.AutoSize = True
        Me.lblJamAmbil.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJamAmbil.ForeColor = System.Drawing.Color.FromArgb(CType(CType(122, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblJamAmbil.Location = New System.Drawing.Point(375, 154)
        Me.lblJamAmbil.Name = "lblJamAmbil"
        Me.lblJamAmbil.Size = New System.Drawing.Size(101, 25)
        Me.lblJamAmbil.TabIndex = 25
        Me.lblJamAmbil.Text = "Jam Ambil"
        '
        'dtpJamAmbil
        '
        Me.dtpJamAmbil.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtpJamAmbil.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpJamAmbil.Location = New System.Drawing.Point(485, 148)
        Me.dtpJamAmbil.Name = "dtpJamAmbil"
        Me.dtpJamAmbil.ShowUpDown = True
        Me.dtpJamAmbil.Size = New System.Drawing.Size(158, 34)
        Me.dtpJamAmbil.TabIndex = 6
        '
        'btnSimpan
        '
        Me.btnSimpan.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSimpan.BackColor = System.Drawing.Color.FromArgb(CType(CType(102, Byte), Integer), CType(CType(134, Byte), Integer), CType(CType(107, Byte), Integer))
        Me.btnSimpan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSimpan.FlatAppearance.BorderSize = 0
        Me.btnSimpan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(85, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnSimpan.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSimpan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnSimpan.Location = New System.Drawing.Point(503, 202)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(150, 44)
        Me.btnSimpan.TabIndex = 8
        Me.btnSimpan.Text = "Simpan"
        Me.btnSimpan.UseVisualStyleBackColor = False
        '
        'DateTimePicker2
        '
        Me.DateTimePicker2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker2.Location = New System.Drawing.Point(485, 100)
        Me.DateTimePicker2.Name = "DateTimePicker2"
        Me.DateTimePicker2.Size = New System.Drawing.Size(158, 34)
        Me.DateTimePicker2.TabIndex = 5
        '
        'Label26
        '
        Me.Label26.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.ForeColor = System.Drawing.Color.FromArgb(CType(CType(122, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.Label26.Location = New System.Drawing.Point(375, 106)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(92, 25)
        Me.Label26.TabIndex = 21
        Me.Label26.Text = "Tgl Ambil"
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker1.Location = New System.Drawing.Point(485, 52)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(158, 34)
        Me.DateTimePicker1.TabIndex = 4
        '
        'Label25
        '
        Me.Label25.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.ForeColor = System.Drawing.Color.FromArgb(CType(CType(122, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.Label25.Location = New System.Drawing.Point(375, 58)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(91, 25)
        Me.Label25.TabIndex = 19
        Me.Label25.Text = "Tgl Pesan"
        '
        'TextBox2
        '
        Me.TextBox2.Location = New System.Drawing.Point(150, 100)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(200, 34)
        Me.TextBox2.TabIndex = 2
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(150, 52)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(200, 34)
        Me.TextBox1.TabIndex = 1
        '
        'ComboBox1
        '
        Me.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"Belum Bayar", "DP", "Lunas"})
        Me.ComboBox1.Location = New System.Drawing.Point(150, 148)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(200, 36)
        Me.ComboBox1.TabIndex = 3
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.ForeColor = System.Drawing.Color.FromArgb(CType(CType(122, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.Label23.Location = New System.Drawing.Point(20, 154)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(117, 25)
        Me.Label23.TabIndex = 14
        Me.Label23.Text = "Pembayaran"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.ForeColor = System.Drawing.Color.FromArgb(CType(CType(122, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.Label22.Location = New System.Drawing.Point(20, 106)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(72, 25)
        Me.Label22.TabIndex = 13
        Me.Label22.Text = "No WA"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.FromArgb(CType(CType(122, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.Label21.Location = New System.Drawing.Point(20, 58)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(62, 25)
        Me.Label21.TabIndex = 12
        Me.Label21.Text = "Nama"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.Label20.Location = New System.Drawing.Point(20, 10)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(194, 32)
        Me.Label20.TabIndex = 2
        Me.Label20.Text = "Data Pelanggan"
        '
        'pnlKatalog
        '
        Me.pnlKatalog.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.pnlKatalog.Controls.Add(Me.flpDaftar)
        Me.pnlKatalog.Controls.Add(Me.pnlJudulKatalog)
        Me.pnlKatalog.Controls.Add(Me.tlpFilter)
        Me.pnlKatalog.Controls.Add(Me.Label1)
        Me.pnlKatalog.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKatalog.Location = New System.Drawing.Point(3, 3)
        Me.pnlKatalog.Name = "pnlKatalog"
        Me.pnlKatalog.Padding = New System.Windows.Forms.Padding(10)
        Me.pnlKatalog.Size = New System.Drawing.Size(696, 440)
        Me.pnlKatalog.TabIndex = 6
        '
        'flpDaftar
        '
        Me.flpDaftar.AutoScroll = True
        Me.flpDaftar.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.flpDaftar.Controls.Add(Me.tlpBarisContoh)
        Me.flpDaftar.Controls.Add(Me.lblTidakAda)
        Me.flpDaftar.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpDaftar.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.flpDaftar.Location = New System.Drawing.Point(10, 150)
        Me.flpDaftar.Name = "flpDaftar"
        Me.flpDaftar.Padding = New System.Windows.Forms.Padding(10, 6, 10, 4)
        Me.flpDaftar.Size = New System.Drawing.Size(676, 280)
        Me.flpDaftar.TabIndex = 4
        Me.flpDaftar.WrapContents = False
        '
        'tlpBarisContoh
        '
        Me.tlpBarisContoh.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.tlpBarisContoh.ColumnCount = 7
        Me.tlpBarisContoh.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
        Me.tlpBarisContoh.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.0!))
        Me.tlpBarisContoh.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.0!))
        Me.tlpBarisContoh.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.tlpBarisContoh.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.0!))
        Me.tlpBarisContoh.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.0!))
        Me.tlpBarisContoh.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.0!))
        Me.tlpBarisContoh.Controls.Add(Me.lblContohNama, 0, 0)
        Me.tlpBarisContoh.Controls.Add(Me.lblContohKategori, 1, 0)
        Me.tlpBarisContoh.Controls.Add(Me.lblContohHarga, 2, 0)
        Me.tlpBarisContoh.Controls.Add(Me.lblContohStatus, 3, 0)
        Me.tlpBarisContoh.Controls.Add(Me.btnContohMin, 4, 0)
        Me.tlpBarisContoh.Controls.Add(Me.lblContohQty, 5, 0)
        Me.tlpBarisContoh.Controls.Add(Me.btnContohPlus, 6, 0)
        Me.tlpBarisContoh.Location = New System.Drawing.Point(10, 6)
        Me.tlpBarisContoh.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.tlpBarisContoh.Name = "tlpBarisContoh"
        Me.tlpBarisContoh.RowCount = 1
        Me.tlpBarisContoh.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpBarisContoh.Size = New System.Drawing.Size(640, 70)
        Me.tlpBarisContoh.TabIndex = 0
        '
        'lblContohNama
        '
        Me.lblContohNama.AutoEllipsis = True
        Me.lblContohNama.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblContohNama.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!)
        Me.lblContohNama.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblContohNama.Location = New System.Drawing.Point(0, 0)
        Me.lblContohNama.Margin = New System.Windows.Forms.Padding(0)
        Me.lblContohNama.Name = "lblContohNama"
        Me.lblContohNama.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.lblContohNama.Size = New System.Drawing.Size(192, 70)
        Me.lblContohNama.TabIndex = 0
        Me.lblContohNama.Text = "Bolen Pisang"
        Me.lblContohNama.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblContohKategori
        '
        Me.lblContohKategori.AutoEllipsis = True
        Me.lblContohKategori.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblContohKategori.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblContohKategori.ForeColor = System.Drawing.Color.FromArgb(CType(CType(122, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(92, Byte), Integer))
        Me.lblContohKategori.Location = New System.Drawing.Point(192, 0)
        Me.lblContohKategori.Margin = New System.Windows.Forms.Padding(0)
        Me.lblContohKategori.Name = "lblContohKategori"
        Me.lblContohKategori.Size = New System.Drawing.Size(89, 70)
        Me.lblContohKategori.TabIndex = 1
        Me.lblContohKategori.Text = "Bolen"
        Me.lblContohKategori.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblContohHarga
        '
        Me.lblContohHarga.AutoEllipsis = True
        Me.lblContohHarga.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblContohHarga.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblContohHarga.ForeColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.lblContohHarga.Location = New System.Drawing.Point(281, 0)
        Me.lblContohHarga.Margin = New System.Windows.Forms.Padding(0)
        Me.lblContohHarga.Name = "lblContohHarga"
        Me.lblContohHarga.Size = New System.Drawing.Size(102, 70)
        Me.lblContohHarga.TabIndex = 2
        Me.lblContohHarga.Text = "Rp5.000"
        Me.lblContohHarga.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblContohStatus
        '
        Me.lblContohStatus.BackColor = System.Drawing.Color.FromArgb(CType(CType(85, Byte), Integer), CType(CType(116, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.lblContohStatus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblContohStatus.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lblContohStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblContohStatus.Location = New System.Drawing.Point(389, 16)
        Me.lblContohStatus.Margin = New System.Windows.Forms.Padding(6, 16, 6, 16)
        Me.lblContohStatus.Name = "lblContohStatus"
        Me.lblContohStatus.Size = New System.Drawing.Size(116, 38)
        Me.lblContohStatus.TabIndex = 3
        Me.lblContohStatus.Text = "Tersedia"
        Me.lblContohStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnContohMin
        '
        Me.btnContohMin.BackColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.btnContohMin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnContohMin.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnContohMin.Enabled = False
        Me.btnContohMin.FlatAppearance.BorderSize = 0
        Me.btnContohMin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnContohMin.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnContohMin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.btnContohMin.Location = New System.Drawing.Point(514, 11)
        Me.btnContohMin.Margin = New System.Windows.Forms.Padding(3, 11, 3, 11)
        Me.btnContohMin.Name = "btnContohMin"
        Me.btnContohMin.Size = New System.Drawing.Size(45, 48)
        Me.btnContohMin.TabIndex = 4
        Me.btnContohMin.Text = "-"
        Me.btnContohMin.UseVisualStyleBackColor = False
        '
        'lblContohQty
        '
        Me.lblContohQty.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblContohQty.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblContohQty.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.lblContohQty.Location = New System.Drawing.Point(562, 0)
        Me.lblContohQty.Margin = New System.Windows.Forms.Padding(0)
        Me.lblContohQty.Name = "lblContohQty"
        Me.lblContohQty.Size = New System.Drawing.Size(38, 70)
        Me.lblContohQty.TabIndex = 5
        Me.lblContohQty.Text = "0"
        Me.lblContohQty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnContohPlus
        '
        Me.btnContohPlus.BackColor = System.Drawing.Color.FromArgb(CType(CType(197, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(104, Byte), Integer))
        Me.btnContohPlus.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnContohPlus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnContohPlus.FlatAppearance.BorderSize = 0
        Me.btnContohPlus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnContohPlus.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnContohPlus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.btnContohPlus.Location = New System.Drawing.Point(603, 11)
        Me.btnContohPlus.Margin = New System.Windows.Forms.Padding(3, 11, 3, 11)
        Me.btnContohPlus.Name = "btnContohPlus"
        Me.btnContohPlus.Size = New System.Drawing.Size(34, 48)
        Me.btnContohPlus.TabIndex = 6
        Me.btnContohPlus.Text = "+"
        Me.btnContohPlus.UseVisualStyleBackColor = False
        '
        'lblTidakAda
        '
        Me.lblTidakAda.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTidakAda.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblTidakAda.Location = New System.Drawing.Point(13, 86)
        Me.lblTidakAda.Name = "lblTidakAda"
        Me.lblTidakAda.Size = New System.Drawing.Size(640, 64)
        Me.lblTidakAda.TabIndex = 1
        Me.lblTidakAda.Text = "Produk tidak ditemukan"
        Me.lblTidakAda.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblTidakAda.Visible = False
        '
        'pnlJudulKatalog
        '
        Me.pnlJudulKatalog.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.pnlJudulKatalog.Controls.Add(Me.tlpJudulKatalog)
        Me.pnlJudulKatalog.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlJudulKatalog.Location = New System.Drawing.Point(10, 110)
        Me.pnlJudulKatalog.Name = "pnlJudulKatalog"
        Me.pnlJudulKatalog.Padding = New System.Windows.Forms.Padding(10, 0, 27, 0)
        Me.pnlJudulKatalog.Size = New System.Drawing.Size(676, 40)
        Me.pnlJudulKatalog.TabIndex = 3
        '
        'tlpJudulKatalog
        '
        Me.tlpJudulKatalog.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.tlpJudulKatalog.ColumnCount = 7
        Me.tlpJudulKatalog.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
        Me.tlpJudulKatalog.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.0!))
        Me.tlpJudulKatalog.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.0!))
        Me.tlpJudulKatalog.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.tlpJudulKatalog.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.0!))
        Me.tlpJudulKatalog.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.0!))
        Me.tlpJudulKatalog.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.0!))
        Me.tlpJudulKatalog.Controls.Add(Me.lblJudulNama, 0, 0)
        Me.tlpJudulKatalog.Controls.Add(Me.lblJudulKategori, 1, 0)
        Me.tlpJudulKatalog.Controls.Add(Me.lblJudulHarga, 2, 0)
        Me.tlpJudulKatalog.Controls.Add(Me.lblJudulStatus, 3, 0)
        Me.tlpJudulKatalog.Controls.Add(Me.lblJudulJumlah, 4, 0)
        Me.tlpJudulKatalog.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpJudulKatalog.Location = New System.Drawing.Point(10, 0)
        Me.tlpJudulKatalog.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpJudulKatalog.Name = "tlpJudulKatalog"
        Me.tlpJudulKatalog.RowCount = 1
        Me.tlpJudulKatalog.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpJudulKatalog.Size = New System.Drawing.Size(639, 40)
        Me.tlpJudulKatalog.TabIndex = 0
        '
        'lblJudulNama
        '
        Me.lblJudulNama.AutoEllipsis = True
        Me.lblJudulNama.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJudulNama.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulNama.ForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(95, Byte), Integer))
        Me.lblJudulNama.Location = New System.Drawing.Point(0, 0)
        Me.lblJudulNama.Margin = New System.Windows.Forms.Padding(0)
        Me.lblJudulNama.Name = "lblJudulNama"
        Me.lblJudulNama.Padding = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.lblJudulNama.Size = New System.Drawing.Size(191, 40)
        Me.lblJudulNama.TabIndex = 0
        Me.lblJudulNama.Text = "Nama Produk"
        Me.lblJudulNama.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblJudulKategori
        '
        Me.lblJudulKategori.AutoEllipsis = True
        Me.lblJudulKategori.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJudulKategori.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulKategori.ForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(95, Byte), Integer))
        Me.lblJudulKategori.Location = New System.Drawing.Point(191, 0)
        Me.lblJudulKategori.Margin = New System.Windows.Forms.Padding(0)
        Me.lblJudulKategori.Name = "lblJudulKategori"
        Me.lblJudulKategori.Size = New System.Drawing.Size(89, 40)
        Me.lblJudulKategori.TabIndex = 1
        Me.lblJudulKategori.Text = "Kategori"
        Me.lblJudulKategori.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblJudulHarga
        '
        Me.lblJudulHarga.AutoEllipsis = True
        Me.lblJudulHarga.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJudulHarga.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulHarga.ForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(95, Byte), Integer))
        Me.lblJudulHarga.Location = New System.Drawing.Point(280, 0)
        Me.lblJudulHarga.Margin = New System.Windows.Forms.Padding(0)
        Me.lblJudulHarga.Name = "lblJudulHarga"
        Me.lblJudulHarga.Size = New System.Drawing.Size(102, 40)
        Me.lblJudulHarga.TabIndex = 2
        Me.lblJudulHarga.Text = "Harga"
        Me.lblJudulHarga.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblJudulStatus
        '
        Me.lblJudulStatus.AutoEllipsis = True
        Me.lblJudulStatus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJudulStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(95, Byte), Integer))
        Me.lblJudulStatus.Location = New System.Drawing.Point(382, 0)
        Me.lblJudulStatus.Margin = New System.Windows.Forms.Padding(0)
        Me.lblJudulStatus.Name = "lblJudulStatus"
        Me.lblJudulStatus.Size = New System.Drawing.Size(127, 40)
        Me.lblJudulStatus.TabIndex = 3
        Me.lblJudulStatus.Text = "Status"
        Me.lblJudulStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblJudulJumlah
        '
        Me.lblJudulJumlah.AutoEllipsis = True
        Me.tlpJudulKatalog.SetColumnSpan(Me.lblJudulJumlah, 3)
        Me.lblJudulJumlah.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJudulJumlah.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulJumlah.ForeColor = System.Drawing.Color.FromArgb(CType(CType(118, Byte), Integer), CType(CType(104, Byte), Integer), CType(CType(95, Byte), Integer))
        Me.lblJudulJumlah.Location = New System.Drawing.Point(509, 0)
        Me.lblJudulJumlah.Margin = New System.Windows.Forms.Padding(0)
        Me.lblJudulJumlah.Name = "lblJudulJumlah"
        Me.lblJudulJumlah.Size = New System.Drawing.Size(130, 40)
        Me.lblJudulJumlah.TabIndex = 4
        Me.lblJudulJumlah.Text = "Jumlah"
        Me.lblJudulJumlah.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'tlpFilter
        '
        Me.tlpFilter.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.tlpFilter.ColumnCount = 2
        Me.tlpFilter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62.0!))
        Me.tlpFilter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.0!))
        Me.tlpFilter.Controls.Add(Me.txtCari, 0, 0)
        Me.tlpFilter.Controls.Add(Me.cmbKategori, 1, 0)
        Me.tlpFilter.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpFilter.Location = New System.Drawing.Point(10, 60)
        Me.tlpFilter.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpFilter.Name = "tlpFilter"
        Me.tlpFilter.RowCount = 1
        Me.tlpFilter.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpFilter.Size = New System.Drawing.Size(676, 50)
        Me.tlpFilter.TabIndex = 2
        '
        'txtCari
        '
        Me.txtCari.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCari.Location = New System.Drawing.Point(10, 8)
        Me.txtCari.Margin = New System.Windows.Forms.Padding(10, 3, 12, 3)
        Me.txtCari.Name = "txtCari"
        Me.txtCari.Size = New System.Drawing.Size(397, 34)
        Me.txtCari.TabIndex = 0
        '
        'cmbKategori
        '
        Me.cmbKategori.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKategori.FormattingEnabled = True
        Me.cmbKategori.Items.AddRange(New Object() {"Semua Kategori", "Bolen", "Donat", "Brownies", "Asinan", "Bolu", "Pizza"})
        Me.cmbKategori.Location = New System.Drawing.Point(422, 11)
        Me.cmbKategori.Margin = New System.Windows.Forms.Padding(3, 3, 10, 3)
        Me.cmbKategori.Name = "cmbKategori"
        Me.cmbKategori.Size = New System.Drawing.Size(244, 36)
        Me.cmbKategori.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(62, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(10, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Padding = New System.Windows.Forms.Padding(10, 0, 0, 0)
        Me.Label1.Size = New System.Drawing.Size(676, 50)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Katalog Produk"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblDeskripsiHalaman)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(789, 48)
        Me.pnlHeader.TabIndex = 9
        '
        'lblDeskripsiHalaman
        '
        Me.lblDeskripsiHalaman.AutoSize = True
        Me.lblDeskripsiHalaman.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblDeskripsiHalaman.ForeColor = System.Drawing.Color.FromArgb(CType(CType(130, Byte), Integer), CType(CType(119, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblDeskripsiHalaman.Location = New System.Drawing.Point(24, 10)
        Me.lblDeskripsiHalaman.Name = "lblDeskripsiHalaman"
        Me.lblDeskripsiHalaman.Size = New System.Drawing.Size(629, 30)
        Me.lblDeskripsiHalaman.TabIndex = 0
        Me.lblDeskripsiHalaman.Text = "Pilih produk dan isi data pelanggan untuk mencatat pesanan baru."
        '
        'UcTambahPesanan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 28.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.Controls.Add(Me.tlpUtama)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Name = "UcTambahPesanan"
        Me.Size = New System.Drawing.Size(1098, 721)
        Me.tlpUtama.ResumeLayout(False)
        Me.Panel7.ResumeLayout(False)
        Me.pnlIsiKeranjang.ResumeLayout(False)
        Me.pnlJudulKeranjang.ResumeLayout(False)
        Me.tlpJudulKeranjang.ResumeLayout(False)
        Me.FlowLayoutPanel1.ResumeLayout(False)
        Me.Panel8.ResumeLayout(False)
        Me.Panel8.PerformLayout()
        Me.pnlKatalog.ResumeLayout(False)
        Me.flpDaftar.ResumeLayout(False)
        Me.tlpBarisContoh.ResumeLayout(False)
        Me.pnlJudulKatalog.ResumeLayout(False)
        Me.tlpJudulKatalog.ResumeLayout(False)
        Me.tlpFilter.ResumeLayout(False)
        Me.tlpFilter.PerformLayout()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.ResumeLayout(False)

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