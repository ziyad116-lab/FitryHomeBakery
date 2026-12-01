<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmProduk
    Inherits System.Windows.Forms.Form

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            If picFotoProduk IsNot Nothing AndAlso picFotoProduk.Image IsNot Nothing Then picFotoProduk.Image.Dispose()
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private components As System.ComponentModel.IContainer
    Friend WithEvents pnlHeaderProduk As Panel
    Friend WithEvents lblJudulFormProduk As Label
    Friend WithEvents lblNamaProduk As Label
    Friend WithEvents txtNamaProduk As TextBox
    Friend WithEvents lblKategoriProduk As Label
    Friend WithEvents cmbKategoriProduk As ComboBox
    Friend WithEvents lblHargaProduk As Label
    Friend WithEvents txtHargaProduk As TextBox
    Friend WithEvents lblStatusProduk As Label
    Friend WithEvents cmbStatusProduk As ComboBox
    Friend WithEvents lblFotoProduk As Label
    Friend WithEvents picFotoProduk As PictureBox
    Friend WithEvents btnUploadFoto As Button
    Friend WithEvents btnSimpanProduk As Button
    Friend WithEvents btnBatalProduk As Button
    Friend WithEvents ofdFotoProduk As OpenFileDialog

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlHeaderProduk = New Panel()
        lblJudulFormProduk = New Label()
        lblNamaProduk = New Label()
        txtNamaProduk = New TextBox()
        lblKategoriProduk = New Label()
        cmbKategoriProduk = New ComboBox()
        lblHargaProduk = New Label()
        txtHargaProduk = New TextBox()
        lblStatusProduk = New Label()
        cmbStatusProduk = New ComboBox()
        lblFotoProduk = New Label()
        picFotoProduk = New PictureBox()
        btnUploadFoto = New Button()
        btnSimpanProduk = New Button()
        btnBatalProduk = New Button()
        ofdFotoProduk = New OpenFileDialog()
        pnlHeaderProduk.SuspendLayout()
        CType(picFotoProduk, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlHeaderProduk
        ' 
        pnlHeaderProduk.BackColor = Color.FromArgb(CByte(73), CByte(51), CByte(43))
        pnlHeaderProduk.Controls.Add(lblJudulFormProduk)
        pnlHeaderProduk.Dock = DockStyle.Top
        pnlHeaderProduk.Location = New Point(0, 0)
        pnlHeaderProduk.Name = "pnlHeaderProduk"
        pnlHeaderProduk.Size = New Size(620, 60)
        pnlHeaderProduk.TabIndex = 14
        ' 
        ' lblJudulFormProduk
        ' 
        lblJudulFormProduk.AutoSize = True
        lblJudulFormProduk.Font = New Font("Segoe UI", 15F, FontStyle.Bold)
        lblJudulFormProduk.ForeColor = Color.White
        lblJudulFormProduk.Location = New Point(24, 14)
        lblJudulFormProduk.Name = "lblJudulFormProduk"
        lblJudulFormProduk.Size = New Size(194, 41)
        lblJudulFormProduk.TabIndex = 0
        lblJudulFormProduk.Text = "Data Produk"
        ' 
        ' lblNamaProduk
        ' 
        lblNamaProduk.AutoSize = True
        lblNamaProduk.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblNamaProduk.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblNamaProduk.Location = New Point(28, 76)
        lblNamaProduk.Name = "lblNamaProduk"
        lblNamaProduk.Size = New Size(128, 25)
        lblNamaProduk.TabIndex = 1
        lblNamaProduk.Text = "Nama Produk"
        ' 
        ' txtNamaProduk
        ' 
        txtNamaProduk.BorderStyle = BorderStyle.FixedSingle
        txtNamaProduk.Location = New Point(28, 101)
        txtNamaProduk.Name = "txtNamaProduk"
        txtNamaProduk.Size = New Size(270, 34)
        txtNamaProduk.TabIndex = 2
        ' 
        ' lblKategoriProduk
        ' 
        lblKategoriProduk.AutoSize = True
        lblKategoriProduk.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblKategoriProduk.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblKategoriProduk.Location = New Point(28, 145)
        lblKategoriProduk.Name = "lblKategoriProduk"
        lblKategoriProduk.Size = New Size(151, 25)
        lblKategoriProduk.TabIndex = 3
        lblKategoriProduk.Text = "Kategori Produk"
        ' 
        ' cmbKategoriProduk
        ' 
        cmbKategoriProduk.DropDownStyle = ComboBoxStyle.DropDownList
        cmbKategoriProduk.FormattingEnabled = True
        cmbKategoriProduk.Items.AddRange(New Object() {"Brownies", "Kue Bolu", "Jajanan Pasar", "Pastry", "Kue Kering", "Donat", "Asinan", "Pizza"})
        cmbKategoriProduk.Location = New Point(28, 170)
        cmbKategoriProduk.Name = "cmbKategoriProduk"
        cmbKategoriProduk.Size = New Size(270, 36)
        cmbKategoriProduk.TabIndex = 4
        ' 
        ' lblHargaProduk
        ' 
        lblHargaProduk.AutoSize = True
        lblHargaProduk.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblHargaProduk.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblHargaProduk.Location = New Point(28, 214)
        lblHargaProduk.Name = "lblHargaProduk"
        lblHargaProduk.Size = New Size(130, 25)
        lblHargaProduk.TabIndex = 5
        lblHargaProduk.Text = "Harga Produk"
        ' 
        ' txtHargaProduk
        ' 
        txtHargaProduk.BorderStyle = BorderStyle.FixedSingle
        txtHargaProduk.Location = New Point(28, 239)
        txtHargaProduk.Name = "txtHargaProduk"
        txtHargaProduk.Size = New Size(270, 34)
        txtHargaProduk.TabIndex = 6
        ' 
        ' lblStatusProduk
        ' 
        lblStatusProduk.AutoSize = True
        lblStatusProduk.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblStatusProduk.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblStatusProduk.Location = New Point(28, 283)
        lblStatusProduk.Name = "lblStatusProduk"
        lblStatusProduk.Size = New Size(131, 25)
        lblStatusProduk.TabIndex = 7
        lblStatusProduk.Text = "Status Produk"
        ' 
        ' cmbStatusProduk
        ' 
        cmbStatusProduk.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatusProduk.FormattingEnabled = True
        cmbStatusProduk.Items.AddRange(New Object() {"Tersedia", "Tidak Tersedia"})
        cmbStatusProduk.Location = New Point(28, 308)
        cmbStatusProduk.Name = "cmbStatusProduk"
        cmbStatusProduk.Size = New Size(270, 36)
        cmbStatusProduk.TabIndex = 8
        ' 
        ' lblFotoProduk
        ' 
        lblFotoProduk.AutoSize = True
        lblFotoProduk.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblFotoProduk.ForeColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        lblFotoProduk.Location = New Point(348, 76)
        lblFotoProduk.Name = "lblFotoProduk"
        lblFotoProduk.Size = New Size(116, 25)
        lblFotoProduk.TabIndex = 9
        lblFotoProduk.Text = "Foto Produk"
        ' 
        ' picFotoProduk
        ' 
        picFotoProduk.BackColor = Color.White
        picFotoProduk.BorderStyle = BorderStyle.FixedSingle
        picFotoProduk.Location = New Point(352, 101)
        picFotoProduk.Name = "picFotoProduk"
        picFotoProduk.Size = New Size(230, 190)
        picFotoProduk.SizeMode = PictureBoxSizeMode.Zoom
        picFotoProduk.TabIndex = 10
        picFotoProduk.TabStop = False
        ' 
        ' btnUploadFoto
        ' 
        btnUploadFoto.BackColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        btnUploadFoto.Cursor = Cursors.Hand
        btnUploadFoto.FlatAppearance.BorderSize = 0
        btnUploadFoto.FlatStyle = FlatStyle.Flat
        btnUploadFoto.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnUploadFoto.ForeColor = Color.White
        btnUploadFoto.Location = New Point(352, 303)
        btnUploadFoto.Name = "btnUploadFoto"
        btnUploadFoto.Size = New Size(130, 35)
        btnUploadFoto.TabIndex = 11
        btnUploadFoto.Text = "Upload Foto"
        btnUploadFoto.UseVisualStyleBackColor = False
        ' 
        ' btnSimpanProduk
        ' 
        btnSimpanProduk.BackColor = Color.FromArgb(CByte(121), CByte(85), CByte(72))
        btnSimpanProduk.Cursor = Cursors.Hand
        btnSimpanProduk.FlatAppearance.BorderSize = 0
        btnSimpanProduk.FlatStyle = FlatStyle.Flat
        btnSimpanProduk.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnSimpanProduk.ForeColor = Color.White
        btnSimpanProduk.Location = New Point(482, 455)
        btnSimpanProduk.Name = "btnSimpanProduk"
        btnSimpanProduk.Size = New Size(100, 40)
        btnSimpanProduk.TabIndex = 12
        btnSimpanProduk.Text = "Simpan"
        btnSimpanProduk.UseVisualStyleBackColor = False
        ' 
        ' btnBatalProduk
        ' 
        btnBatalProduk.BackColor = Color.FromArgb(CByte(176), CByte(58), CByte(46))
        btnBatalProduk.Cursor = Cursors.Hand
        btnBatalProduk.FlatAppearance.BorderSize = 0
        btnBatalProduk.FlatStyle = FlatStyle.Flat
        btnBatalProduk.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        btnBatalProduk.ForeColor = Color.White
        btnBatalProduk.Location = New Point(364, 455)
        btnBatalProduk.Name = "btnBatalProduk"
        btnBatalProduk.Size = New Size(100, 40)
        btnBatalProduk.TabIndex = 13
        btnBatalProduk.Text = "Batal"
        btnBatalProduk.UseVisualStyleBackColor = False
        ' 
        ' ofdFotoProduk
        ' 
        ofdFotoProduk.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
        ofdFotoProduk.Title = "Pilih Foto Produk"
        ' 
        ' FrmProduk
        ' 
        AutoScaleDimensions = New SizeF(11F, 28F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(248), CByte(244), CByte(238))
        ClientSize = New Size(620, 525)
        Controls.Add(btnBatalProduk)
        Controls.Add(btnSimpanProduk)
        Controls.Add(btnUploadFoto)
        Controls.Add(picFotoProduk)
        Controls.Add(lblFotoProduk)
        Controls.Add(cmbStatusProduk)
        Controls.Add(lblStatusProduk)
        Controls.Add(txtHargaProduk)
        Controls.Add(lblHargaProduk)
        Controls.Add(cmbKategoriProduk)
        Controls.Add(lblKategoriProduk)
        Controls.Add(txtNamaProduk)
        Controls.Add(lblNamaProduk)
        Controls.Add(pnlHeaderProduk)
        Font = New Font("Segoe UI", 10F)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FrmProduk"
        StartPosition = FormStartPosition.CenterParent
        Text = "Form Produk"
        pnlHeaderProduk.ResumeLayout(False)
        pnlHeaderProduk.PerformLayout()
        CType(picFotoProduk, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
End Class