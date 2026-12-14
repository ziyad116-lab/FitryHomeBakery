<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UcDataPesanan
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.dgvDataPesanan = New System.Windows.Forms.DataGridView()
        Me.lblPetunjuk = New System.Windows.Forms.Label()
        Me.btnEditStatus = New System.Windows.Forms.Button()
        Me.btnLihatDetail = New System.Windows.Forms.Button()
        Me.btnResetFilter = New System.Windows.Forms.Button()
        Me.dtpTanggalAkhir = New System.Windows.Forms.DateTimePicker()
        Me.lblSampai = New System.Windows.Forms.Label()
        Me.dtpTanggalMulai = New System.Windows.Forms.DateTimePicker()
        Me.pnlTombol = New System.Windows.Forms.Panel()
        Me.lblTanggalAmbil = New System.Windows.Forms.Label()
        Me.btnCariPesanan = New System.Windows.Forms.Button()
        Me.txtCariPesanan = New System.Windows.Forms.TextBox()
        Me.pnlTabel = New System.Windows.Forms.Panel()
        Me.pnlFilter = New System.Windows.Forms.Panel()
        Me.cmbFilterStatus = New System.Windows.Forms.ComboBox()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblDeskripsiHalaman = New System.Windows.Forms.Label()
        CType(Me.dgvDataPesanan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTombol.SuspendLayout()
        Me.pnlTabel.SuspendLayout()
        Me.pnlFilter.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvDataPesanan
        '
        Me.dgvDataPesanan.AllowUserToAddRows = False
        Me.dgvDataPesanan.AllowUserToDeleteRows = False
        Me.dgvDataPesanan.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(247, 243, 237)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(243, 229, 217)
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.dgvDataPesanan.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvDataPesanan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDataPesanan.BackgroundColor = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.dgvDataPesanan.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvDataPesanan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvDataPesanan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(255, 252, 248)
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(118, 104, 95)
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(255, 252, 248)
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(118, 104, 95)
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDataPesanan.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvDataPesanan.ColumnHeadersHeight = 42
        Me.dgvDataPesanan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(255, 252, 248)
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(243, 229, 217)
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDataPesanan.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvDataPesanan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvDataPesanan.EnableHeadersVisualStyles = False
        Me.dgvDataPesanan.GridColor = System.Drawing.Color.FromArgb(222, 213, 202)
        Me.dgvDataPesanan.Location = New System.Drawing.Point(24, 0)
        Me.dgvDataPesanan.MultiSelect = False
        Me.dgvDataPesanan.Name = "dgvDataPesanan"
        Me.dgvDataPesanan.ReadOnly = True
        Me.dgvDataPesanan.RowHeadersVisible = False
        Me.dgvDataPesanan.RowHeadersWidth = 62
        Me.dgvDataPesanan.RowTemplate.Height = 42
        Me.dgvDataPesanan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDataPesanan.Size = New System.Drawing.Size(1050, 499)
        Me.dgvDataPesanan.TabIndex = 0
        '
        'lblPetunjuk
        '
        Me.lblPetunjuk.AutoSize = True
        Me.lblPetunjuk.ForeColor = System.Drawing.Color.FromArgb(130, 119, 110)
        Me.lblPetunjuk.Location = New System.Drawing.Point(24, 20)
        Me.lblPetunjuk.Name = "lblPetunjuk"
        Me.lblPetunjuk.Size = New System.Drawing.Size(583, 28)
        Me.lblPetunjuk.TabIndex = 2
        Me.lblPetunjuk.Text = "Pilih satu pesanan di tabel. Klik 2x pada baris untuk melihat detail."
        '
        'btnEditStatus
        '
        Me.btnEditStatus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnEditStatus.BackColor = System.Drawing.Color.FromArgb(197, 139, 104)
        Me.btnEditStatus.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEditStatus.FlatAppearance.BorderSize = 0
        Me.btnEditStatus.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(174, 119, 88)
        Me.btnEditStatus.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(233, 216, 204)
        Me.btnEditStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEditStatus.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEditStatus.ForeColor = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.btnEditStatus.Location = New System.Drawing.Point(944, 12)
        Me.btnEditStatus.Name = "btnEditStatus"
        Me.btnEditStatus.Size = New System.Drawing.Size(130, 40)
        Me.btnEditStatus.TabIndex = 0
        Me.btnEditStatus.Text = "Ubah Status"
        Me.btnEditStatus.UseVisualStyleBackColor = False
        '
        'btnLihatDetail
        '
        Me.btnLihatDetail.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnLihatDetail.BackColor = System.Drawing.Color.FromArgb(241, 233, 225)
        Me.btnLihatDetail.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLihatDetail.FlatAppearance.BorderSize = 0
        Me.btnLihatDetail.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 229, 217)
        Me.btnLihatDetail.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(226, 215, 204)
        Me.btnLihatDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLihatDetail.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnLihatDetail.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.btnLihatDetail.Location = New System.Drawing.Point(802, 12)
        Me.btnLihatDetail.Name = "btnLihatDetail"
        Me.btnLihatDetail.Size = New System.Drawing.Size(130, 40)
        Me.btnLihatDetail.TabIndex = 1
        Me.btnLihatDetail.Text = "Lihat Detail"
        Me.btnLihatDetail.UseVisualStyleBackColor = False
        '
        'btnResetFilter
        '
        Me.btnResetFilter.BackColor = System.Drawing.Color.FromArgb(241, 233, 225)
        Me.btnResetFilter.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnResetFilter.FlatAppearance.BorderSize = 0
        Me.btnResetFilter.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 229, 217)
        Me.btnResetFilter.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(226, 215, 204)
        Me.btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnResetFilter.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnResetFilter.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.btnResetFilter.Location = New System.Drawing.Point(673, 59)
        Me.btnResetFilter.Name = "btnResetFilter"
        Me.btnResetFilter.Size = New System.Drawing.Size(90, 33)
        Me.btnResetFilter.TabIndex = 7
        Me.btnResetFilter.Text = "Reset"
        Me.btnResetFilter.UseVisualStyleBackColor = False
        '
        'dtpTanggalAkhir
        '
        Me.dtpTanggalAkhir.Checked = False
        Me.dtpTanggalAkhir.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTanggalAkhir.BackColor = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.dtpTanggalAkhir.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.dtpTanggalAkhir.CalendarForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.dtpTanggalAkhir.CalendarMonthBackground = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.dtpTanggalAkhir.CalendarTitleBackColor = System.Drawing.Color.FromArgb(197, 139, 104)
        Me.dtpTanggalAkhir.CalendarTitleForeColor = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.dtpTanggalAkhir.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(130, 119, 110)
        Me.dtpTanggalAkhir.Location = New System.Drawing.Point(520, 60)
        Me.dtpTanggalAkhir.Name = "dtpTanggalAkhir"
        Me.dtpTanggalAkhir.ShowCheckBox = True
        Me.dtpTanggalAkhir.Size = New System.Drawing.Size(130, 34)
        Me.dtpTanggalAkhir.TabIndex = 6
        '
        'lblSampai
        '
        Me.lblSampai.AutoSize = True
        Me.lblSampai.ForeColor = System.Drawing.Color.FromArgb(130, 119, 110)
        Me.lblSampai.Location = New System.Drawing.Point(476, 66)
        Me.lblSampai.Name = "lblSampai"
        Me.lblSampai.Size = New System.Drawing.Size(40, 28)
        Me.lblSampai.TabIndex = 5
        Me.lblSampai.Text = "s/d"
        '
        'dtpTanggalMulai
        '
        Me.dtpTanggalMulai.Checked = False
        Me.dtpTanggalMulai.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTanggalMulai.BackColor = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.dtpTanggalMulai.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.dtpTanggalMulai.CalendarForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.dtpTanggalMulai.CalendarMonthBackground = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.dtpTanggalMulai.CalendarTitleBackColor = System.Drawing.Color.FromArgb(197, 139, 104)
        Me.dtpTanggalMulai.CalendarTitleForeColor = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.dtpTanggalMulai.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(130, 119, 110)
        Me.dtpTanggalMulai.Location = New System.Drawing.Point(336, 60)
        Me.dtpTanggalMulai.Name = "dtpTanggalMulai"
        Me.dtpTanggalMulai.ShowCheckBox = True
        Me.dtpTanggalMulai.Size = New System.Drawing.Size(130, 34)
        Me.dtpTanggalMulai.TabIndex = 4
        '
        'pnlTombol
        '
        Me.pnlTombol.BackColor = System.Drawing.Color.FromArgb(247, 243, 237)
        Me.pnlTombol.Controls.Add(Me.lblPetunjuk)
        Me.pnlTombol.Controls.Add(Me.btnEditStatus)
        Me.pnlTombol.Controls.Add(Me.btnLihatDetail)
        Me.pnlTombol.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlTombol.Location = New System.Drawing.Point(0, 657)
        Me.pnlTombol.Name = "pnlTombol"
        Me.pnlTombol.Size = New System.Drawing.Size(1098, 64)
        Me.pnlTombol.TabIndex = 0
        '
        'lblTanggalAmbil
        '
        Me.lblTanggalAmbil.AutoSize = True
        Me.lblTanggalAmbil.ForeColor = System.Drawing.Color.FromArgb(130, 119, 110)
        Me.lblTanggalAmbil.Location = New System.Drawing.Point(204, 66)
        Me.lblTanggalAmbil.Name = "lblTanggalAmbil"
        Me.lblTanggalAmbil.Size = New System.Drawing.Size(138, 28)
        Me.lblTanggalAmbil.TabIndex = 3
        Me.lblTanggalAmbil.Text = "Tanggal ambil:"
        '
        'btnCariPesanan
        '
        Me.btnCariPesanan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCariPesanan.BackColor = System.Drawing.Color.FromArgb(197, 139, 104)
        Me.btnCariPesanan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCariPesanan.FlatAppearance.BorderSize = 0
        Me.btnCariPesanan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(174, 119, 88)
        Me.btnCariPesanan.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(233, 216, 204)
        Me.btnCariPesanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCariPesanan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCariPesanan.ForeColor = System.Drawing.Color.White
        Me.btnCariPesanan.Location = New System.Drawing.Point(974, 15)
        Me.btnCariPesanan.Name = "btnCariPesanan"
        Me.btnCariPesanan.Size = New System.Drawing.Size(100, 33)
        Me.btnCariPesanan.TabIndex = 1
        Me.btnCariPesanan.Text = "Cari"
        Me.btnCariPesanan.UseVisualStyleBackColor = False
        '
        'txtCariPesanan
        '
        Me.txtCariPesanan.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCariPesanan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCariPesanan.BackColor = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.txtCariPesanan.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.txtCariPesanan.Location = New System.Drawing.Point(24, 16)
        Me.txtCariPesanan.Name = "txtCariPesanan"
        Me.txtCariPesanan.Size = New System.Drawing.Size(938, 34)
        Me.txtCariPesanan.TabIndex = 0
        '
        'pnlTabel
        '
        Me.pnlTabel.BackColor = System.Drawing.Color.FromArgb(247, 243, 237)
        Me.pnlTabel.Controls.Add(Me.dgvDataPesanan)
        Me.pnlTabel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTabel.Location = New System.Drawing.Point(0, 158)
        Me.pnlTabel.Name = "pnlTabel"
        Me.pnlTabel.Padding = New System.Windows.Forms.Padding(24, 0, 24, 0)
        Me.pnlTabel.Size = New System.Drawing.Size(1098, 499)
        Me.pnlTabel.TabIndex = 1
        '
        'pnlFilter
        '
        Me.pnlFilter.BackColor = System.Drawing.Color.FromArgb(247, 243, 237)
        Me.pnlFilter.Controls.Add(Me.btnResetFilter)
        Me.pnlFilter.Controls.Add(Me.dtpTanggalAkhir)
        Me.pnlFilter.Controls.Add(Me.lblSampai)
        Me.pnlFilter.Controls.Add(Me.dtpTanggalMulai)
        Me.pnlFilter.Controls.Add(Me.lblTanggalAmbil)
        Me.pnlFilter.Controls.Add(Me.cmbFilterStatus)
        Me.pnlFilter.Controls.Add(Me.btnCariPesanan)
        Me.pnlFilter.Controls.Add(Me.txtCariPesanan)
        Me.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlFilter.Location = New System.Drawing.Point(0, 48)
        Me.pnlFilter.Name = "pnlFilter"
        Me.pnlFilter.Size = New System.Drawing.Size(1098, 110)
        Me.pnlFilter.TabIndex = 2
        '
        'cmbFilterStatus
        '
        Me.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbFilterStatus.BackColor = System.Drawing.Color.FromArgb(255, 252, 248)
        Me.cmbFilterStatus.ForeColor = System.Drawing.Color.FromArgb(81, 70, 62)
        Me.cmbFilterStatus.FormattingEnabled = True
        Me.cmbFilterStatus.Location = New System.Drawing.Point(24, 60)
        Me.cmbFilterStatus.Name = "cmbFilterStatus"
        Me.cmbFilterStatus.Size = New System.Drawing.Size(160, 36)
        Me.cmbFilterStatus.TabIndex = 2
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(247, 243, 237)
        Me.pnlHeader.Controls.Add(Me.lblDeskripsiHalaman)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1098, 48)
        Me.pnlHeader.TabIndex = 3
        '
        'lblDeskripsiHalaman
        '
        Me.lblDeskripsiHalaman.AutoSize = True
        Me.lblDeskripsiHalaman.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.lblDeskripsiHalaman.ForeColor = System.Drawing.Color.FromArgb(130, 119, 110)
        Me.lblDeskripsiHalaman.Location = New System.Drawing.Point(24, 10)
        Me.lblDeskripsiHalaman.Name = "lblDeskripsiHalaman"
        Me.lblDeskripsiHalaman.Size = New System.Drawing.Size(485, 30)
        Me.lblDeskripsiHalaman.TabIndex = 0
        Me.lblDeskripsiHalaman.Text = "Lihat, cari, dan perbarui status pesanan pelanggan."
        '
        'UcDataPesanan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 28.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(247, 243, 237)
        Me.Controls.Add(Me.pnlTabel)
        Me.Controls.Add(Me.pnlTombol)
        Me.Controls.Add(Me.pnlFilter)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Name = "UcDataPesanan"
        Me.Size = New System.Drawing.Size(1098, 721)
        CType(Me.dgvDataPesanan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTombol.ResumeLayout(False)
        Me.pnlTombol.PerformLayout()
        Me.pnlTabel.ResumeLayout(False)
        Me.pnlFilter.ResumeLayout(False)
        Me.pnlFilter.PerformLayout()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dgvDataPesanan As DataGridView
    Friend WithEvents lblPetunjuk As Label
    Friend WithEvents btnEditStatus As Button
    Friend WithEvents btnLihatDetail As Button
    Friend WithEvents btnResetFilter As Button
    Friend WithEvents dtpTanggalAkhir As DateTimePicker
    Friend WithEvents lblSampai As Label
    Friend WithEvents dtpTanggalMulai As DateTimePicker
    Friend WithEvents pnlTombol As Panel
    Friend WithEvents lblTanggalAmbil As Label
    Friend WithEvents btnCariPesanan As Button
    Friend WithEvents txtCariPesanan As TextBox
    Friend WithEvents pnlTabel As Panel
    Friend WithEvents pnlFilter As Panel
    Friend WithEvents cmbFilterStatus As ComboBox

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblDeskripsiHalaman As Label

End Class