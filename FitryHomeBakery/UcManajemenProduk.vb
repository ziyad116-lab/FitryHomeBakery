Option Strict On
Option Explicit On

Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms
Imports MySqlConnector

Partial Public Class UcManajemenProduk

    Private produk As New List(Of ProdukItem)
    Private sedangMemuat As Boolean = False
    Private lblKolomAksi As Label

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub UcManajemenProduk_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If DesignMode Then Return

        Tema.Terapkan(Me)

        ' Judul kolom "Aksi" dibuat lewat kode supaya file Designer tidak perlu diubah
        lblKolomAksi = New Label With {
            .AutoSize = True,
            .Text = "Aksi",
            .Font = lblKolomStatus.Font,
            .ForeColor = lblKolomStatus.ForeColor,
            .Top = lblKolomStatus.Top
        }
        pnlKartuDaftar.Controls.Add(lblKolomAksi)

        AddHandler pnlKartuDaftar.Resize, AddressOf JadwalkanTampilUlang
        saran = New SaranPencarian(txtCariProduk, AddressOf DaftarSaran)
        PlaceholderHelper.SetPlaceholder(txtCariProduk, "Cari nama, kode, atau kategori produk...")
        MuatUlangData()
    End Sub

    ' Mengambil data terbaru dari database, lalu menampilkannya.
    ' Teks pencarian dan pilihan filter kategori tetap dipertahankan.
    Private Sub MuatUlangData()
        Try
            produk = ProdukRepository.AmbilProduk()
            MuatFilterKategori()
        Catch ex As Exception
            MessageBox.Show("Data produk tidak dapat dimuat dari database." & vbCrLf & ex.Message,
                            "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        TampilkanProduk()
    End Sub

    Private Sub MuatFilterKategori()
        Dim pilihanSebelumnya As String = "Semua Kategori"
        If cmbFilterKategori.SelectedItem IsNot Nothing Then pilihanSebelumnya = cmbFilterKategori.SelectedItem.ToString()

        sedangMemuat = True
        Try
            cmbFilterKategori.Items.Clear()
            cmbFilterKategori.Items.Add("Semua Kategori")
            For Each k In ProdukRepository.AmbilKategori()
                cmbFilterKategori.Items.Add(k.Nama)
            Next
            Dim urutan As Integer = cmbFilterKategori.Items.IndexOf(pilihanSebelumnya)
            cmbFilterKategori.SelectedIndex = If(urutan >= 0, urutan, 0)
        Finally
            sedangMemuat = False
        End Try
    End Sub

    ' Saran pencarian: nama, kode, dan kategori produk (yang MENGANDUNG teks yang diketik)
    Private saran As SaranPencarian
    Private Function DaftarSaran() As IEnumerable(Of String)
        Dim hasil As New List(Of String)
        For Each p In produk
            hasil.Add(p.Nama)
            hasil.Add(p.Kategori)
            hasil.Add(p.Kode)
        Next
        Return hasil
    End Function

    ' Susun ulang baris saat ukuran jendela berubah, supaya kolom tetap sejajar dengan judul kolom
    Private tampilUlangTerjadwal As Boolean = False
    Private Sub JadwalkanTampilUlang(sender As Object, e As EventArgs)
        If tampilUlangTerjadwal OrElse Not IsHandleCreated Then Return
        tampilUlangTerjadwal = True
        BeginInvoke(New Action(Sub()
                                   tampilUlangTerjadwal = False
                                   TampilkanProduk()
                               End Sub))
    End Sub

    ' Dipakai setelah klik Edit/Hapus: muat ulang SETELAH event klik selesai
    Private Sub JadwalkanMuatUlang()
        If Not IsHandleCreated Then Return
        BeginInvoke(New Action(AddressOf MuatUlangData))
    End Sub

    Private Sub txtCariProduk_TextChanged(sender As Object, e As EventArgs) Handles txtCariProduk.TextChanged
        TampilkanProduk()
    End Sub

    Private Sub cmbFilterKategori_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterKategori.SelectedIndexChanged
        If sedangMemuat Then Return
        TampilkanProduk()
    End Sub

    Private Sub btnTambahProduk_Click(sender As Object, e As EventArgs) Handles btnTambahProduk.Click
        Using frm As New FrmProduk()
            If frm.ShowDialog(Me.FindForm()) = DialogResult.OK Then
                MuatUlangData()
            End If
        End Using
    End Sub

    Private Sub EditProduk(item As ProdukItem)
        Using frm As New FrmProduk(item)
            If frm.ShowDialog(Me.FindForm()) = DialogResult.OK Then
                JadwalkanMuatUlang()
            End If
        End Using
    End Sub

    Private Sub HapusProduk(item As ProdukItem)
        Dim jawab As DialogResult = MessageBox.Show(
            "Hapus produk """ & item.Nama & """?" & vbCrLf & "Tindakan ini tidak dapat dibatalkan.",
            "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
        If jawab <> DialogResult.Yes Then Return

        Try
            If ProdukRepository.HapusProduk(item.Id) Then
                MessageBox.Show("Produk berhasil dihapus.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Produk sudah tidak ada di database.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As MySqlException When ex.Number = 1451 OrElse ex.Number = 1217
            ' Produk masih dipakai di detail_pesanan (foreign key): data transaksi TIDAK dihapus
            MessageBox.Show("Produk """ & item.Nama & """ tidak bisa dihapus karena sudah dipakai pada data pesanan." & vbCrLf & vbCrLf &
                            "Sebagai gantinya, ubah statusnya menjadi ""Tidak Tersedia"" lewat tombol Edit.",
                            "Produk Sedang Dipakai", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        Catch ex As Exception
            MessageBox.Show("Produk gagal dihapus." & vbCrLf & ex.Message,
                            "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        JadwalkanMuatUlang()
    End Sub

    Private Sub BersihkanBaris()
        Dim lama As List(Of Control) = pnlBarisProduk.Controls.Cast(Of Control)().ToList()
        pnlBarisProduk.Controls.Clear()
        For Each c In lama
            c.Dispose()
        Next
    End Sub

    Private Function BuatTombolAksi(teks As String, warna As Color, lebar As Integer, tinggi As Integer) As Button
        Dim b As New Button With {
            .Text = teks,
            .Name = If(teks = "Hapus", "btnHapusProduk", "btnEditProduk"),
            .Size = New Size(lebar, tinggi),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = Tema.Kartu,
            .ForeColor = warna,
            .Cursor = Cursors.Hand,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .UseVisualStyleBackColor = False
        }
        b.FlatAppearance.BorderColor = warna
        b.FlatAppearance.BorderSize = 1
        b.FlatAppearance.MouseOverBackColor = Tema.CoklatHover
        b.FlatAppearance.MouseDownBackColor = Tema.TombolTekan
        Return b
    End Function

    Private Sub TampilkanProduk()
        If pnlBarisProduk Is Nothing Then Return
        pnlBarisProduk.SuspendLayout()
        BersihkanBaris()

        Dim kata As String = txtCariProduk.Text.Trim().ToLowerInvariant()
        Dim kategori As String = If(cmbFilterKategori.SelectedItem Is Nothing, "Semua Kategori", cmbFilterKategori.SelectedItem.ToString())

        Dim hasil = produk.Where(Function(p) _
            (p.Nama.ToLowerInvariant().Contains(kata) OrElse
             p.Kode.ToLowerInvariant().Contains(kata) OrElse
             p.Kategori.ToLowerInvariant().Contains(kata)) AndAlso
            (kategori = "Semua Kategori" OrElse p.Kategori = kategori)).ToList()

        ' Ukuran tombol mengikuti skala layar (DPI)
        Dim f As Single = DeviceDpi / 96.0F
        Dim lebarTombol As Integer = CInt(60 * f)
        Dim tinggiTombol As Integer = CInt(26 * f)
        Dim jarakTombol As Integer = CInt(8 * f)
        Dim marginKanan As Integer = CInt(10 * f)
        Dim lebarAksi As Integer = lebarTombol * 2 + jarakTombol + marginKanan

        ' Posisi kolom dihitung dari lebar baris, lalu judul kolom disejajarkan ke posisi yang sama
        Dim lebarBaris As Integer = Math.Max(500, pnlBarisProduk.ClientSize.Width - 8)
        Dim kiriAksi As Integer = lebarBaris - lebarAksi
        Dim pusatHarga As Integer = kiriAksi \ 2
        Dim pusatStatus As Integer = kiriAksi - CInt(115 * f)
        lblKolomHarga.Left = pnlBarisProduk.Left + pusatHarga - lblKolomHarga.Width \ 2
        lblKolomStatus.Left = pnlBarisProduk.Left + pusatStatus - lblKolomStatus.Width \ 2
        If lblKolomAksi IsNot Nothing Then
            lblKolomAksi.Left = pnlBarisProduk.Left + kiriAksi + (lebarTombol * 2 + jarakTombol) \ 2 - lblKolomAksi.Width \ 2
        End If

        For Each p In hasil
            Dim item As ProdukItem = p

            Dim baris As New Panel With {
                .Width = lebarBaris,
                .Height = 104, .BackColor = Tema.Kartu, .Margin = New Padding(0)
            }

            Dim nama As New Label With {
                .Text = p.Nama, .AutoSize = True, .Location = New Point(0, 18),
                .Font = New Font("Segoe UI", 14.0F, FontStyle.Bold),
                .ForeColor = Tema.CoklatTua
            }
            Dim kategoriLabel As New Label With {
                .Text = p.Kategori, .AutoSize = True, .Location = New Point(0, 57),
                .Font = New Font("Segoe UI", 10.5F),
                .ForeColor = Tema.TeksRedup
            }
            Dim harga As New Label With {
                .Text = Tema.Rupiah(p.Harga),
                .Size = New Size(150, 35), .Location = New Point(pusatHarga - 75, 32),
                .TextAlign = ContentAlignment.MiddleCenter,
                .Font = New Font("Segoe UI", 10.5F),
                .ForeColor = Tema.CoklatTua
            }
            Dim tersedia As Boolean = (p.Status = "Tersedia")
            Dim status As New Label With {
                .Text = p.Status, .AutoSize = True,
                .Padding = New Padding(9, 4, 9, 4),
                .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
                .BackColor = If(tersedia, Tema.LatarSukses, Tema.LatarBahaya),
                .ForeColor = If(tersedia, Tema.Sukses, Tema.Bahaya)
            }
            status.Location = New Point(pusatStatus - status.Width \ 2, 34)

            Dim topTombol As Integer = (104 - tinggiTombol) \ 2
            Dim btnEdit As Button = BuatTombolAksi("Edit", Tema.CoklatAksen, lebarTombol, tinggiTombol)
            btnEdit.Location = New Point(kiriAksi, topTombol)
            AddHandler btnEdit.Click, Sub(s, ev) EditProduk(item)

            Dim btnHapus As Button = BuatTombolAksi("Hapus", Tema.Bahaya, lebarTombol, tinggiTombol)
            btnHapus.Location = New Point(kiriAksi + lebarTombol + jarakTombol, topTombol)
            AddHandler btnHapus.Click, Sub(s, ev) HapusProduk(item)

            Dim garis As New Panel With {.Dock = DockStyle.Bottom, .Height = 1, .BackColor = Tema.Pasir}
            baris.Controls.Add(nama)
            baris.Controls.Add(kategoriLabel)
            baris.Controls.Add(harga)
            baris.Controls.Add(status)
            baris.Controls.Add(btnEdit)
            baris.Controls.Add(btnHapus)
            baris.Controls.Add(garis)
            pnlBarisProduk.Controls.Add(baris)
        Next

        If hasil.Count = 0 Then
            pnlBarisProduk.Controls.Add(New Label With {
                .Text = If(produk.Count = 0, "Belum ada produk. Klik + Tambah Produk untuk menambahkan.", "Belum ada produk yang sesuai."),
                .AutoSize = True,
                .Padding = New Padding(8, 20, 8, 20), .ForeColor = Tema.TeksRedup
            })
        End If

        pnlBarisProduk.ResumeLayout()
    End Sub

End Class