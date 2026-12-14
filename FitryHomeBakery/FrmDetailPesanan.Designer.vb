Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDetailPesanan
    Inherits System.Windows.Forms.Form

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
        Me.pnlJudul = New System.Windows.Forms.Panel()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.lblPelangganJudul = New System.Windows.Forms.Label()
        Me.lblPelanggan = New System.Windows.Forms.Label()
        Me.lblTanggalJudul = New System.Windows.Forms.Label()
        Me.lblTanggal = New System.Windows.Forms.Label()
        Me.lblStatusJudul = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblJenisJudul = New System.Windows.Forms.Label()
        Me.lblJenis = New System.Windows.Forms.Label()
        Me.lblCatatanJudul = New System.Windows.Forms.Label()
        Me.lblCatatan = New System.Windows.Forms.Label()
        Me.pnlItem = New System.Windows.Forms.Panel()
        Me.tblItem = New System.Windows.Forms.TableLayoutPanel()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.lblSisa = New System.Windows.Forms.Label()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.btnTutup = New System.Windows.Forms.Button()
        Me.lblInfoSelesai = New System.Windows.Forms.Label()
        Me.pnlJudul.SuspendLayout()
        Me.pnlItem.SuspendLayout()
        Me.SuspendLayout()
        '
        ' pnlJudul
        '
        Me.pnlJudul.BackColor = System.Drawing.Color.FromArgb(233, 222, 209)
        Me.pnlJudul.Controls.Add(Me.lblJudul)
        Me.pnlJudul.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlJudul.Location = New System.Drawing.Point(0, 0)
        Me.pnlJudul.Name = "pnlJudul"
        Me.pnlJudul.Size = New System.Drawing.Size(920, 56)
        Me.pnlJudul.TabIndex = 0
        '
        ' lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJudul.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.lblJudul.Location = New System.Drawing.Point(24, 12)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(224, 41)
        Me.lblJudul.TabIndex = 1
        Me.lblJudul.Text = "Detail Pesanan"
        '
        ' lblPelangganJudul
        '
        Me.lblPelangganJudul.AutoSize = True
        Me.lblPelangganJudul.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPelangganJudul.ForeColor = System.Drawing.Color.FromArgb(122, 104, 92)
        Me.lblPelangganJudul.Location = New System.Drawing.Point(24, 78)
        Me.lblPelangganJudul.Name = "lblPelangganJudul"
        Me.lblPelangganJudul.Size = New System.Drawing.Size(101, 25)
        Me.lblPelangganJudul.TabIndex = 2
        Me.lblPelangganJudul.Text = "Pelanggan"
        '
        ' lblPelanggan
        '
        Me.lblPelanggan.AutoEllipsis = True
        Me.lblPelanggan.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.lblPelanggan.Location = New System.Drawing.Point(174, 78)
        Me.lblPelanggan.Name = "lblPelanggan"
        Me.lblPelanggan.Size = New System.Drawing.Size(722, 24)
        Me.lblPelanggan.TabIndex = 3
        Me.lblPelanggan.Text = "Nama Pelanggan"
        Me.lblPelanggan.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        '
        ' lblTanggalJudul
        '
        Me.lblTanggalJudul.AutoSize = True
        Me.lblTanggalJudul.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblTanggalJudul.ForeColor = System.Drawing.Color.FromArgb(122, 104, 92)
        Me.lblTanggalJudul.Location = New System.Drawing.Point(24, 106)
        Me.lblTanggalJudul.Name = "lblTanggalJudul"
        Me.lblTanggalJudul.Size = New System.Drawing.Size(131, 25)
        Me.lblTanggalJudul.TabIndex = 4
        Me.lblTanggalJudul.Text = "Tanggal ambil"
        '
        ' lblTanggal
        '
        Me.lblTanggal.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.lblTanggal.Location = New System.Drawing.Point(174, 106)
        Me.lblTanggal.Name = "lblTanggal"
        Me.lblTanggal.Size = New System.Drawing.Size(722, 24)
        Me.lblTanggal.TabIndex = 5
        Me.lblTanggal.Text = "Tanggal Pengambilan"
        Me.lblTanggal.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        '
        ' lblStatusJudul
        '
        Me.lblStatusJudul.AutoSize = True
        Me.lblStatusJudul.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatusJudul.ForeColor = System.Drawing.Color.FromArgb(122, 104, 92)
        Me.lblStatusJudul.Location = New System.Drawing.Point(24, 134)
        Me.lblStatusJudul.Name = "lblStatusJudul"
        Me.lblStatusJudul.Size = New System.Drawing.Size(65, 25)
        Me.lblStatusJudul.TabIndex = 6
        Me.lblStatusJudul.Text = "Status"
        '
        ' lblStatus
        '
        Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.lblStatus.Location = New System.Drawing.Point(174, 134)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(722, 24)
        Me.lblStatus.TabIndex = 7
        Me.lblStatus.Text = "Status Pesanan"
        Me.lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        '
        ' lblJenisJudul
        '
        Me.lblJenisJudul.AutoSize = True
        Me.lblJenisJudul.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblJenisJudul.ForeColor = System.Drawing.Color.FromArgb(122, 104, 92)
        Me.lblJenisJudul.Location = New System.Drawing.Point(24, 162)
        Me.lblJenisJudul.Name = "lblJenisJudul"
        Me.lblJenisJudul.Size = New System.Drawing.Size(54, 25)
        Me.lblJenisJudul.TabIndex = 8
        Me.lblJenisJudul.Text = "Jenis"
        '
        ' lblJenis
        '
        Me.lblJenis.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.lblJenis.Location = New System.Drawing.Point(174, 162)
        Me.lblJenis.Name = "lblJenis"
        Me.lblJenis.Size = New System.Drawing.Size(722, 24)
        Me.lblJenis.TabIndex = 9
        Me.lblJenis.Text = "Jenis Pesanan"
        Me.lblJenis.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        '
        ' lblCatatanJudul
        '
        Me.lblCatatanJudul.AutoSize = True
        Me.lblCatatanJudul.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCatatanJudul.ForeColor = System.Drawing.Color.FromArgb(122, 104, 92)
        Me.lblCatatanJudul.Location = New System.Drawing.Point(24, 190)
        Me.lblCatatanJudul.Name = "lblCatatanJudul"
        Me.lblCatatanJudul.Size = New System.Drawing.Size(78, 25)
        Me.lblCatatanJudul.TabIndex = 10
        Me.lblCatatanJudul.Text = "Catatan"
        '
        ' lblCatatan
        '
        Me.lblCatatan.AutoEllipsis = True
        Me.lblCatatan.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.lblCatatan.Location = New System.Drawing.Point(174, 190)
        Me.lblCatatan.Name = "lblCatatan"
        Me.lblCatatan.Size = New System.Drawing.Size(722, 40)
        Me.lblCatatan.TabIndex = 11
        Me.lblCatatan.Text = "Catatan Pesanan"
        Me.lblCatatan.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        '
        ' pnlItem
        '
        Me.pnlItem.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.pnlItem.AutoScroll = True
        Me.pnlItem.BackColor = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.pnlItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlItem.Controls.Add(Me.tblItem)
        Me.pnlItem.Location = New System.Drawing.Point(24, 238)
        Me.pnlItem.Name = "pnlItem"
        Me.pnlItem.Size = New System.Drawing.Size(872, 444)
        Me.pnlItem.TabIndex = 12
        '
        ' tblItem
        '
        Me.tblItem.AutoSize = False
        Me.tblItem.BackColor = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.tblItem.ColumnCount = 4
        Me.tblItem.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42.0!))
        Me.tblItem.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18.0!))
        Me.tblItem.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.0!))
        Me.tblItem.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24.0!))
        Me.tblItem.Dock = System.Windows.Forms.DockStyle.Top
        Me.tblItem.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.tblItem.Location = New System.Drawing.Point(0, 0)
        Me.tblItem.Name = "tblItem"
        Me.tblItem.RowCount = 1
        Me.tblItem.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38.0!))
        Me.tblItem.Size = New System.Drawing.Size(870, 38)
        Me.tblItem.TabIndex = 0
        '
        ' lblTotal
        '
        Me.lblTotal.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotal.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.lblTotal.Location = New System.Drawing.Point(24, 702)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(872, 28)
        Me.lblTotal.TabIndex = 13
        Me.lblTotal.Text = "Total: Rp0"
        Me.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        ' lblSisa
        '
        Me.lblSisa.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.lblSisa.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSisa.ForeColor = System.Drawing.Color.FromArgb(168, 121, 69)
        Me.lblSisa.Location = New System.Drawing.Point(24, 730)
        Me.lblSisa.Name = "lblSisa"
        Me.lblSisa.Size = New System.Drawing.Size(872, 24)
        Me.lblSisa.TabIndex = 14
        Me.lblSisa.Text = "Dibayar Rp0 - Sisa Rp0"
        Me.lblSisa.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        ' btnSimpan
        '
        Me.btnSimpan.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right
        Me.btnSimpan.BackColor = System.Drawing.Color.FromArgb(102, 134, 107)
        Me.btnSimpan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSimpan.FlatAppearance.BorderSize = 0
        Me.btnSimpan.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(220, 232, 220)
        Me.btnSimpan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(85, 116, 90)
        Me.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpan.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSimpan.ForeColor = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.btnSimpan.Location = New System.Drawing.Point(594, 774)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(160, 40)
        Me.btnSimpan.TabIndex = 15
        Me.btnSimpan.Text = "Simpan Perubahan"
        Me.btnSimpan.UseVisualStyleBackColor = False
        '
        ' btnTutup
        '
        Me.btnTutup.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right
        Me.btnTutup.BackColor = System.Drawing.Color.FromArgb(233, 222, 209)
        Me.btnTutup.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTutup.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnTutup.FlatAppearance.BorderSize = 0
        Me.btnTutup.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(226, 215, 204)
        Me.btnTutup.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 229, 217)
        Me.btnTutup.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTutup.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTutup.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.btnTutup.Location = New System.Drawing.Point(766, 774)
        Me.btnTutup.Name = "btnTutup"
        Me.btnTutup.Size = New System.Drawing.Size(130, 40)
        Me.btnTutup.TabIndex = 16
        Me.btnTutup.Text = "Tutup"
        Me.btnTutup.UseVisualStyleBackColor = False
        '
        ' lblInfoSelesai
        '
        Me.lblInfoSelesai.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.lblInfoSelesai.AutoSize = False
        Me.lblInfoSelesai.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblInfoSelesai.ForeColor = System.Drawing.Color.FromArgb(130, 119, 110)
        Me.lblInfoSelesai.Location = New System.Drawing.Point(24, 774)
        Me.lblInfoSelesai.Name = "lblInfoSelesai"
        Me.lblInfoSelesai.Size = New System.Drawing.Size(546, 34)
        Me.lblInfoSelesai.TabIndex = 17
        Me.lblInfoSelesai.Text = "Pesanan yang sudah selesai / dibatalkan tidak bisa diubah jumlahnya"
        Me.lblInfoSelesai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        ' FrmDetailPesanan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 28.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(247, 243, 237)
        Me.CancelButton = Me.btnTutup
        Me.ClientSize = New System.Drawing.Size(920, 830)
        Me.Controls.Add(Me.lblInfoSelesai)
        Me.Controls.Add(Me.btnTutup)
        Me.Controls.Add(Me.btnSimpan)
        Me.Controls.Add(Me.lblSisa)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.pnlItem)
        Me.Controls.Add(Me.lblCatatan)
        Me.Controls.Add(Me.lblCatatanJudul)
        Me.Controls.Add(Me.lblJenis)
        Me.Controls.Add(Me.lblJenisJudul)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.lblStatusJudul)
        Me.Controls.Add(Me.lblTanggal)
        Me.Controls.Add(Me.lblTanggalJudul)
        Me.Controls.Add(Me.lblPelanggan)
        Me.Controls.Add(Me.lblPelangganJudul)
        Me.Controls.Add(Me.pnlJudul)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable
        Me.MaximizeBox = True
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(820, 720)
        Me.Name = "FrmDetailPesanan"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Detail Pesanan"
        Me.pnlJudul.ResumeLayout(False)
        Me.pnlJudul.PerformLayout()
        Me.pnlItem.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblPelangganJudul As System.Windows.Forms.Label
    Friend WithEvents lblPelanggan As System.Windows.Forms.Label
    Friend WithEvents lblTanggalJudul As System.Windows.Forms.Label
    Friend WithEvents lblTanggal As System.Windows.Forms.Label
    Friend WithEvents lblStatusJudul As System.Windows.Forms.Label
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents lblJenisJudul As System.Windows.Forms.Label
    Friend WithEvents lblJenis As System.Windows.Forms.Label
    Friend WithEvents pnlJudul As System.Windows.Forms.Panel
    Friend WithEvents lblCatatanJudul As System.Windows.Forms.Label
    Friend WithEvents lblCatatan As System.Windows.Forms.Label
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents pnlItem As System.Windows.Forms.Panel
    Friend WithEvents tblItem As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents lblSisa As System.Windows.Forms.Label
    Friend WithEvents btnSimpan As System.Windows.Forms.Button
    Friend WithEvents btnTutup As System.Windows.Forms.Button
    Friend WithEvents lblInfoSelesai As System.Windows.Forms.Label

End Class