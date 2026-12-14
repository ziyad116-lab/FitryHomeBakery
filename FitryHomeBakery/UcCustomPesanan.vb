Imports System.Globalization
Imports System.IO
Imports System.Drawing
Imports System.Windows.Forms

Public Class UcCustomPesanan

    Private lokasiReferensi As String = ""
    Private gambarBawaan As Image
    Private sedangAturLayout As Boolean = False
    Private ReadOnly ofdReferensi As New OpenFileDialog With {
        .Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
        .Title = "Pilih Foto Referensi"
    }

    Private Sub UcCustomPesanan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Me.DesignMode Then Return

        gambarBawaan = PictureBox1.Image
        Label2.Cursor = Cursors.Hand
        Label2.Text = "Upload Referensi (klik gambar)"
        Label2.AutoSize = False
        Label2.Width = PictureBox1.Width
        Label2.Left = PictureBox1.Left
        Label2.TextAlign = ContentAlignment.MiddleCenter

        Panel1.AutoScroll = True
        Panel1.AutoScrollMinSize = New Size(920, 590)
        AddHandler Panel1.SizeChanged, AddressOf Panel1_SizeChanged
        TerapkanTemaCustom()
        AturLayoutResponsif()

        ComboBox2.Items.AddRange(New Object() {
        "Diameter 16 cm",
        "Diameter 18 cm",
        "Diameter 20 cm",
        "Diameter 22 cm",
        "Diameter 24 cm",
        "Lainnya"
    })

        Try
            ComboBox1.DataSource = KatalogProdukRepository.AmbilKategori()
            ComboBox1.DisplayMember = "nama_kategori"
            ComboBox1.ValueMember = "id_kategori"
            ComboBox1.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show(
            "Gagal mengambil kategori dari database: " & ex.Message,
            "Kesalahan Database",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        )
        End Try

        PlaceholderHelper.SetPlaceholder(txtNamaPelanggan, "Nama pelanggan")
        PlaceholderHelper.SetPlaceholder(txtNoWA, "Nomor WhatsApp")
        PlaceholderHelper.SetPlaceholder(TextBox1, "Contoh: pink pastel")
        PlaceholderHelper.SetPlaceholder(TextBox2, "Contoh: Happy Birthday Sinta")
        PlaceholderHelper.SetPlaceholder(TextBox3, "Harga dalam rupiah, mis. 250000")
        PlaceholderHelper.SetPlaceholder(TextBox4, "Catatan tambahan dari pelanggan...")

        Kosongkan()
    End Sub

    ' ============================================================
    '  TEMA DAN LAYOUT RESPONSIF
    ' ============================================================
    Private Sub TerapkanTemaCustom()
        BackColor = Tema.Krem
        Panel1.BackColor = Tema.Krem
        pnlHeader.BackColor = Tema.Krem
        lblDeskripsiHalaman.BackColor = Color.Transparent
        lblDeskripsiHalaman.ForeColor = Tema.TeksRedup

        For Each lbl As Label In New Label() {
            lblNamaPelanggan, lblNoWA, lblTglAmbil,
            Label21, Label3, Label4, Label5, Label6, Label7
        }
            lbl.ForeColor = Tema.CoklatSedang
            lbl.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            lbl.BackColor = Color.Transparent
        Next

        Label2.ForeColor = Tema.Aksen
        Label2.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        Label2.BackColor = Color.Transparent

        For Each txt As TextBox In New TextBox() {
            txtNamaPelanggan, txtNoWA, TextBox1, TextBox2, TextBox3, TextBox4
        }
            txt.BackColor = Tema.Kartu
            txt.ForeColor = Tema.TeksUtama
            txt.BorderStyle = BorderStyle.FixedSingle
            txt.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
        Next

        For Each cmb As ComboBox In New ComboBox() {ComboBox1, ComboBox2}
            cmb.BackColor = Tema.Kartu
            cmb.ForeColor = Tema.TeksUtama
            cmb.FlatStyle = FlatStyle.Flat
            cmb.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
        Next

        PictureBox1.BackColor = Tema.Kartu
        PictureBox1.BorderStyle = BorderStyle.FixedSingle

        For Each dtp As DateTimePicker In New DateTimePicker() {dtpTglAmbil, dtpJamAmbil}
            dtp.CalendarForeColor = Tema.TeksUtama
            dtp.CalendarMonthBackground = Tema.Kartu
            dtp.CalendarTitleBackColor = Tema.Aksen
            dtp.CalendarTitleForeColor = Tema.TeksTerang
            dtp.CalendarTrailingForeColor = Tema.TeksRedup
            dtp.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
        Next

        btnSimpan.UseVisualStyleBackColor = False
        btnSimpan.BackColor = Tema.TombolSimpan
        btnSimpan.ForeColor = Tema.TeksTerang
        btnSimpan.FlatStyle = FlatStyle.Flat
        btnSimpan.FlatAppearance.BorderSize = 0
        btnSimpan.FlatAppearance.MouseOverBackColor = Tema.TombolSimpanHover
        btnSimpan.FlatAppearance.MouseDownBackColor = Tema.TombolSimpanTekan

        btnHapus.UseVisualStyleBackColor = False
        btnHapus.BackColor = Tema.TombolBatal
        btnHapus.ForeColor = Tema.TeksTerang
        btnHapus.FlatStyle = FlatStyle.Flat
        btnHapus.FlatAppearance.BorderSize = 0
        btnHapus.FlatAppearance.MouseOverBackColor = Tema.TombolBatalHover
        btnHapus.FlatAppearance.MouseDownBackColor = Tema.TombolBatalTekan
    End Sub

    Private Sub Panel1_SizeChanged(sender As Object, e As EventArgs)
        AturLayoutResponsif()
    End Sub

    Private Sub AturLayoutResponsif()
        If Panel1 Is Nothing OrElse Panel1.IsDisposed OrElse sedangAturLayout Then Return

        sedangAturLayout = True
        Try
            ' DisplayRectangle mencakup area virtual AutoScroll, sehingga kontrol
            ' tetap berada di dalam layout walaupun lebar viewport lebih kecil.
            Dim lebarPanel As Integer = Math.Max(Panel1.ClientSize.Width, Panel1.DisplayRectangle.Width)
            If lebarPanel <= 0 Then Return

            ' Semua kolom input mengikuti lebar panel dan menyisakan margin kanan 24 px.
            Dim daftarInput As Control() = {
                txtNamaPelanggan, txtNoWA, ComboBox1, ComboBox2,
                TextBox1, TextBox2, TextBox3, TextBox4
            }

            For Each kontrol As Control In daftarInput
                kontrol.Width = Math.Max(200, lebarPanel - kontrol.Left - 24)
                kontrol.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            Next

            ' Tombol selalu menempel di kanan dengan jarak yang konsisten.
            btnSimpan.Left = Math.Max(24, lebarPanel - 24 - btnSimpan.Width)
            btnHapus.Left = Math.Max(24, btnSimpan.Left - 16 - btnHapus.Width)
            btnSimpan.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnHapus.Anchor = AnchorStyles.Top Or AnchorStyles.Right

            PictureBox1.Anchor = AnchorStyles.Top Or AnchorStyles.Left
            Label2.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        Finally
            sedangAturLayout = False
        End Try
    End Sub

    ' ============================================================
    '  UPLOAD FOTO REFERENSI (klik gambar atau tulisannya)
    ' ============================================================
    Private Sub PilihFoto(sender As Object, e As EventArgs) Handles PictureBox1.Click, Label2.Click
        If ofdReferensi.ShowDialog(Me.FindForm()) <> DialogResult.OK Then Return
        Try
            Dim baru As Image
            Using fs As New FileStream(ofdReferensi.FileName, FileMode.Open, FileAccess.Read)
                Using asli As Image = Image.FromStream(fs)
                    baru = New Bitmap(asli)
                End Using
            End Using

            If PictureBox1.Image IsNot Nothing AndAlso Not ReferenceEquals(PictureBox1.Image, gambarBawaan) Then
                PictureBox1.Image.Dispose()
            End If
            PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
            PictureBox1.Image = baru
            lokasiReferensi = ofdReferensi.FileName
            Label2.Text = "Ganti Referensi"
        Catch ex As Exception
            MessageBox.Show("Foto tidak bisa dibuka: " & ex.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' ============================================================
    '  FORM
    ' ============================================================
    Private Sub Kosongkan()
        txtNamaPelanggan.Clear()
        txtNoWA.Clear()
        dtpTglAmbil.Value = Date.Today.AddDays(1)
        dtpJamAmbil.Value = Date.Today.AddHours(10)
        ComboBox1.SelectedIndex = -1
        ComboBox2.SelectedIndex = -1
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()

        If PictureBox1.Image IsNot Nothing AndAlso Not ReferenceEquals(PictureBox1.Image, gambarBawaan) Then
            PictureBox1.Image.Dispose()
        End If
        PictureBox1.Image = gambarBawaan
        PictureBox1.SizeMode = PictureBoxSizeMode.CenterImage
        lokasiReferensi = ""
        Label2.Text = "Upload Referensi (klik gambar)"
    End Sub

    ' No. WhatsApp: angka dan +, harga: hanya angka
    Private Sub txtNoWA_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNoWA.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "+"c Then e.Handled = True
    End Sub

    Private Sub TextBox3_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox3.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then e.Handled = True
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If MessageBox.Show("Kosongkan semua isian pesanan custom ini?", "Konfirmasi",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then Kosongkan()
    End Sub

    Private Sub Peringatan(pesan As String, kontrol As Control)
        MessageBox.Show(pesan, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        kontrol.Focus()
    End Sub

    ' Salin foto ke folder aplikasi agar tidak bergantung pada lokasi file asli pelanggan.
    ' Database menyimpan path file hasil salinan ini.
    Private Function SimpanFotoReferensiPermanen(pathAsal As String) As String
        If String.IsNullOrWhiteSpace(pathAsal) Then Return String.Empty
        If Not File.Exists(pathAsal) Then
            Throw New FileNotFoundException("File foto referensi tidak ditemukan.", pathAsal)
        End If

        Dim ekstensi As String = Path.GetExtension(pathAsal).ToLowerInvariant()
        If ekstensi <> ".jpg" AndAlso ekstensi <> ".jpeg" AndAlso
           ekstensi <> ".png" AndAlso ekstensi <> ".bmp" Then
            Throw New InvalidOperationException("Format foto referensi harus JPG, JPEG, PNG, atau BMP.")
        End If

        Dim folder As String = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "FitryHomeBakery", "ReferensiCustom")
        Directory.CreateDirectory(folder)

        Dim namaFile As String = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") & "_" &
                                 Guid.NewGuid().ToString("N") & ekstensi
        Dim tujuan As String = Path.Combine(folder, namaFile)
        File.Copy(pathAsal, tujuan, False)
        Return tujuan
    End Function

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtNamaPelanggan.Text.Trim() = "" Then Peringatan("Nama pelanggan harus diisi.", txtNamaPelanggan) : Return
        If txtNoWA.Text.Trim() = "" Then Peringatan("Nomor WhatsApp harus diisi.", txtNoWA) : Return
        If ComboBox1.SelectedIndex < 0 Then Peringatan("Pilih kategori pesanan.", ComboBox1) : Return
        If ComboBox2.SelectedIndex < 0 Then Peringatan("Pilih ukuran pesanan.", ComboBox2) : Return

        Dim harga As Decimal
        If Not Decimal.TryParse(TextBox3.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, harga) OrElse harga <= 0D Then
            Peringatan("Harga harus diisi dengan angka lebih dari 0.", TextBox3)
            Return
        End If
        If dtpTglAmbil.Value.Date < Date.Today Then Peringatan("Tanggal ambil tidak boleh sebelum hari ini.", dtpTglAmbil) : Return

        Dim nominal As Decimal? = DialogBantu.TanyaNominal(
            "Total " & Tema.Rupiah(harga) & "." & vbCrLf & "Masukkan nominal DP (angka saja, kosongkan jika belum ada DP):",
            "DP Pesanan Custom", harga, True)
        Dim dp As Decimal = If(nominal.HasValue, nominal.Value, 0D)

        Dim fotoUntukDatabase As String = String.Empty
        Try
            If Not String.IsNullOrWhiteSpace(lokasiReferensi) Then
                fotoUntukDatabase = SimpanFotoReferensiPermanen(lokasiReferensi)
            End If

            Dim idKategori As Integer = Convert.ToInt32(ComboBox1.SelectedValue)
            Dim idPesanan As Integer = PesananRepository.SimpanPesananCustom(
                txtNamaPelanggan.Text.Trim(),
                txtNoWA.Text.Trim(),
                Date.Today,
                dtpTglAmbil.Value.Date,
                dtpJamAmbil.Value.TimeOfDay,
                idKategori,
                ComboBox2.Text,
                TextBox1.Text.Trim(),
                TextBox2.Text.Trim(),
                fotoUntukDatabase,
                TextBox4.Text.Trim(),
                harga,
                dp,
                "Tunai"
            )

            MessageBox.Show("Pesanan custom #" & idPesanan.ToString() & " berhasil disimpan ke MariaDB.",
                            "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Kosongkan()
        Catch ex As Exception
            ' Jika transaksi database gagal, hapus salinan foto yang belum terpakai.
            If fotoUntukDatabase <> String.Empty AndAlso File.Exists(fotoUntukDatabase) Then
                Try
                    File.Delete(fotoUntukDatabase)
                Catch
                    ' Kegagalan pembersihan tidak boleh menutupi error utama.
                End Try
            End If

            MessageBox.Show("Pesanan custom gagal disimpan ke MariaDB:" & vbCrLf & ex.Message,
                            "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub pnlHeader_Paint(sender As Object, e As PaintEventArgs) Handles pnlHeader.Paint

    End Sub
End Class