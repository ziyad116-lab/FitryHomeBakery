Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms

Public Class FrmDetailPesanan

    Private ReadOnly nomor As String
    Private ReadOnly daftarItem As List(Of ItemKeranjang)
    Private ReadOnly daftarNud As New List(Of NumericUpDown)
    Private ReadOnly daftarSubtotal As New List(Of Label)
    Private ReadOnly gambarThumbnail As New List(Of Image)
    Private ReadOnly bisaUbah As Boolean
    Private ReadOnly totalDibayar As Decimal

    Private lblJudulReferensi As Label
    Private flpReferensi As FlowLayoutPanel

    ' Wadah layout dibuat lewat kode agar galeri, total, dan tombol
    ' tidak saling menimpa pada ukuran layar / DPI yang berbeda.
    Private pnlLayoutUtama As TableLayoutPanel
    Private pnlLayoutKonten As TableLayoutPanel
    Private pnlInfoPesanan As Panel
    Private pnlGaleri As Panel
    Private pnlFooter As Panel

    Public Sub New(nomorPesanan As String)
        InitializeComponent()

        nomor = nomorPesanan
        Dim idPesanan As Integer
        If Not Integer.TryParse(nomor, idPesanan) Then
            Throw New ArgumentException("Nomor pesanan tidak valid.")
        End If

        Dim dt As DataTable = PesananRepository.AmbilRingkasanPesanan(idPesanan)
        If dt.Rows.Count = 0 Then
            Throw New InvalidOperationException("Pesanan tidak ditemukan di MariaDB.")
        End If

        Dim baris As DataRow = dt.Rows(0)
        Dim status As String = baris("Status").ToString()
        Dim jenis As String = baris("Jenis").ToString()

        daftarItem = PesananRepository.AmbilItemPesanan(idPesanan)
        totalDibayar = PesananRepository.HitungTotalDibayar(idPesanan)
        Dim daftarFoto As List(Of String) = PesananRepository.AmbilFotoReferensiPesanan(idPesanan)

        ' Editor jumlah hanya untuk pesanan reguler murni.
        bisaUbah = PesananRepository.BelumSelesai(status) AndAlso jenis = "Reguler"

        Text = "Detail Pesanan " & nomor
        lblJudul.Text = "Detail Pesanan " & nomor
        lblPelanggan.Text = baris("NamaPelanggan").ToString() & "  (" & baris("NoWA").ToString() & ")"
        lblTanggal.Text = CDate(baris("TanggalAmbil")).ToString("dd/MM/yyyy") & "  " & baris("JamAmbil").ToString()
        lblStatus.Text = status
        lblJenis.Text = jenis
        lblCatatan.Text = If(baris("Catatan").ToString() = "", "-", baris("Catatan").ToString())

        TerapkanTemaDetail()
        SiapkanGaleriReferensi()
        BangunTabelItem()

        Dim tampilkanGaleri As Boolean = (jenis = "Custom" OrElse jenis = "Reguler + Custom" OrElse daftarFoto.Count > 0)
        TampilkanFotoReferensi(daftarFoto, tampilkanGaleri)
        AturLayout(tampilkanGaleri)

        btnTutup.Text = If(bisaUbah, "Batal", "Tutup")
        btnSimpan.Visible = bisaUbah
        lblInfoSelesai.Visible = Not bisaUbah
        If jenis = "Custom" OrElse jenis = "Reguler + Custom" Then
            lblInfoSelesai.Text = "Pesanan custom/campuran tidak dapat diubah melalui editor jumlah produk reguler."
        ElseIf status = "Selesai" OrElse status = "Dibatalkan" Then
            lblInfoSelesai.Text = "Pesanan yang selesai atau dibatalkan tidak dapat diubah."
        End If

        ' Gaya tombol Batal merah; tombol Tutup tetap netral.
        TerapkanGayaTombolTutup()

        AddHandler Me.FormClosed, AddressOf LepasGambarThumbnail
        HitungUlang(Nothing, EventArgs.Empty)
    End Sub

    Private Sub FrmDetailPesanan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Terapkan tema setelah seluruh kontrol dinamis selesai dibuat.
        Tema.Terapkan(Me)
        Tema.TerapkanJudul(Me)

        ' Ukuran normal dibatasi agar tetap aman pada monitor dengan scaling tinggi.
        ' Maksimalkan ke area kerja Windows agar footer dan tombol selalu terlihat.
        WindowState = FormWindowState.Maximized
    End Sub

    Private Sub TerapkanTemaDetail()
        BackColor = Tema.Krem
        pnlJudul.BackColor = Tema.LatarSidebar
        lblJudul.ForeColor = Tema.TeksUtama

        For Each lbl As Label In New Label() {
            lblPelangganJudul, lblTanggalJudul, lblStatusJudul,
            lblJenisJudul, lblCatatanJudul
        }
            lbl.ForeColor = Tema.CoklatSedang
            lbl.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        Next

        For Each lbl As Label In New Label() {
            lblPelanggan, lblTanggal, lblStatus, lblJenis, lblCatatan
        }
            lbl.ForeColor = Tema.TeksUtama
        Next

        pnlItem.BackColor = Tema.Kartu
        tblItem.BackColor = Tema.Kartu
        tblItem.ForeColor = Tema.TeksUtama

        lblTotal.ForeColor = Tema.TeksUtama
        lblSisa.ForeColor = Tema.Peringatan

        btnSimpan.UseVisualStyleBackColor = False
        btnSimpan.BackColor = Tema.TombolSimpan
        btnSimpan.ForeColor = Tema.TeksTerang
        btnSimpan.FlatStyle = FlatStyle.Flat
        btnSimpan.FlatAppearance.BorderSize = 0
        btnSimpan.FlatAppearance.MouseOverBackColor = Tema.TombolSimpanHover
        btnSimpan.FlatAppearance.MouseDownBackColor = Tema.TombolSimpanTekan

        ' Tombol Tutup/Batal bersifat netral karena tidak menghapus data.
        btnTutup.UseVisualStyleBackColor = False
        btnTutup.BackColor = Tema.LatarSidebar
        btnTutup.ForeColor = Tema.TeksUtama
        btnTutup.FlatStyle = FlatStyle.Flat
        btnTutup.FlatAppearance.BorderSize = 0
        btnTutup.FlatAppearance.MouseOverBackColor = Tema.CoklatHover
        btnTutup.FlatAppearance.MouseDownBackColor = Tema.Pasir
        lblInfoSelesai.ForeColor = Tema.TeksRedup
    End Sub

    Private Sub TerapkanGayaTombolTutup()
        btnTutup.UseVisualStyleBackColor = False
        btnTutup.FlatStyle = FlatStyle.Flat
        btnTutup.FlatAppearance.BorderSize = 0

        If String.Equals(btnTutup.Text, "Batal", StringComparison.OrdinalIgnoreCase) Then
            btnTutup.BackColor = Tema.TombolBatal
            btnTutup.ForeColor = Tema.TeksTerang
            btnTutup.FlatAppearance.MouseOverBackColor = Tema.TombolBatalHover
            btnTutup.FlatAppearance.MouseDownBackColor = Tema.TombolBatalTekan
        Else
            btnTutup.BackColor = Tema.LatarSidebar
            btnTutup.ForeColor = Tema.TeksUtama
            btnTutup.FlatAppearance.MouseOverBackColor = Tema.CoklatHover
            btnTutup.FlatAppearance.MouseDownBackColor = Tema.Pasir
        End If
    End Sub

    Private Sub SiapkanGaleriReferensi()
        lblJudulReferensi = New Label With {
            .Name = "lblJudulReferensi",
            .Text = "Foto Referensi Pelanggan",
            .AutoSize = False,
            .Height = 26,
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
            .ForeColor = Tema.CoklatSedang,
            .BackColor = Color.Transparent,
            .TextAlign = ContentAlignment.MiddleLeft
        }

        flpReferensi = New FlowLayoutPanel With {
            .Name = "flpReferensi",
            .AutoScroll = True,
            .WrapContents = False,
            .FlowDirection = FlowDirection.LeftToRight,
            .BackColor = Tema.Kartu,
            .BorderStyle = BorderStyle.FixedSingle,
            .Padding = New Padding(6),
            .Margin = New Padding(0)
        }

        Controls.Add(lblJudulReferensi)
        Controls.Add(flpReferensi)
    End Sub

    Private Sub BangunTabelItem()
        tblItem.SuspendLayout()
        tblItem.Controls.Clear()
        tblItem.ColumnStyles.Clear()
        tblItem.RowStyles.Clear()

        tblItem.ColumnCount = 4
        tblItem.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 42.0F))
        tblItem.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 18.0F))
        tblItem.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 16.0F))
        tblItem.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 24.0F))
        tblItem.RowCount = 0
        tblItem.AutoSize = False
        tblItem.AutoSizeMode = AutoSizeMode.GrowAndShrink
        tblItem.Margin = New Padding(0)
        tblItem.Padding = New Padding(0)

        TambahSel(tblItem, "Produk", 0, True, ContentAlignment.MiddleLeft)
        TambahSel(tblItem, "Harga", 1, True, ContentAlignment.MiddleRight)
        TambahSel(tblItem, "Jumlah", 2, True, ContentAlignment.MiddleCenter)
        TambahSel(tblItem, "Subtotal", 3, True, ContentAlignment.MiddleRight)

        For i As Integer = 0 To daftarItem.Count - 1
            Dim it As ItemKeranjang = daftarItem(i)
            TambahSel(tblItem, it.Nama, 0, False, ContentAlignment.MiddleLeft)
            TambahSel(tblItem, Tema.Rupiah(it.Harga), 1, False, ContentAlignment.MiddleRight)

            Dim nud As New NumericUpDown With {
                .Minimum = 0,
                .Maximum = 99,
                .Value = Math.Min(99, Math.Max(0, it.Qty)),
                .Width = 82,
                .TextAlign = HorizontalAlignment.Center,
                .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
                .BackColor = Tema.Kartu,
                .ForeColor = Tema.TeksUtama,
                .BorderStyle = BorderStyle.FixedSingle,
                .Enabled = bisaUbah,
                .Anchor = AnchorStyles.None,
                .Margin = New Padding(3)
            }
            AddHandler nud.ValueChanged, AddressOf HitungUlang
            daftarNud.Add(nud)
            tblItem.Controls.Add(nud, 2, i + 1)

            Dim lblSub As Label = TambahSel(tblItem, Tema.Rupiah(it.Subtotal), 3, False, ContentAlignment.MiddleRight)
            daftarSubtotal.Add(lblSub)
        Next

        tblItem.Height = Math.Max(38, (daftarItem.Count + 1) * 38)
        tblItem.ResumeLayout(True)
    End Sub

    Private Function TambahSel(tbl As TableLayoutPanel, teks As String, kolom As Integer,
                               header As Boolean, rata As ContentAlignment) As Label
        Dim sel As New Label With {
            .Text = teks,
            .AutoSize = False,
            .Height = 38,
            .Dock = DockStyle.Fill,
            .TextAlign = rata,
            .AutoEllipsis = True,
            .Margin = New Padding(0),
            .Padding = New Padding(8, 0, 8, 0),
            .Font = New Font("Segoe UI", 9.5F, If(header, FontStyle.Bold, FontStyle.Regular)),
            .ForeColor = If(header, Tema.CoklatTua, Tema.TeksUtama),
            .BackColor = If(header, Tema.LatarSidebar, Tema.Kartu)
        }
        tbl.Controls.Add(sel, kolom, tbl.RowCount)
        If kolom = 3 Then
            tbl.RowStyles.Add(New RowStyle(SizeType.Absolute, 38.0F))
            tbl.RowCount += 1
        End If
        Return sel
    End Function

    Private Sub TampilkanFotoReferensi(daftarFoto As List(Of String), tampilkan As Boolean)
        lblJudulReferensi.Visible = tampilkan
        flpReferensi.Visible = tampilkan
        If Not tampilkan Then Return

        flpReferensi.Controls.Clear()
        If daftarFoto Is Nothing OrElse daftarFoto.Count = 0 Then
            Dim kosong As New Label With {
                .Text = "Belum ada foto referensi untuk pesanan ini.",
                .AutoSize = False,
                .Width = 400,
                .Height = 42,
                .TextAlign = ContentAlignment.MiddleLeft,
                .Font = New Font("Segoe UI", 9.5F),
                .ForeColor = Tema.TeksRedup,
                .BackColor = Tema.Kartu,
                .Padding = New Padding(8)
            }
            flpReferensi.Controls.Add(kosong)
            Return
        End If

        For i As Integer = 0 To daftarFoto.Count - 1
            Dim pathFoto As String = CariLokasiFoto(daftarFoto(i))
            Dim kartu As New Panel With {
                .Width = 224,
                .Height = 168,
                .BackColor = Tema.Kartu,
                .BorderStyle = BorderStyle.FixedSingle,
                .Padding = New Padding(6),
                .Margin = New Padding(4)
            }

            If pathFoto <> String.Empty Then
                Dim pb As New PictureBox With {
                    .Width = 210,
                    .Height = 128,
                    .Location = New Point(6, 6),
                    .SizeMode = PictureBoxSizeMode.Zoom,
                    .BackColor = Tema.LatarSubMenu,
                    .Cursor = Cursors.Hand,
                    .Tag = pathFoto
                }
                Dim thumbnail As Image = BacaGambarTanpaLock(pathFoto)
                If thumbnail IsNot Nothing Then
                    pb.Image = thumbnail
                    gambarThumbnail.Add(thumbnail)
                    AddHandler pb.Click, AddressOf FotoReferensiDiklik
                Else
                    pb.Cursor = Cursors.Default
                End If
                kartu.Controls.Add(pb)

                If pb.Image Is Nothing Then
                    Dim tidakAda As New Label With {
                        .Text = "Foto tidak dapat dibuka",
                        .Location = New Point(8, 42),
                        .Size = New Size(204, 42),
                        .TextAlign = ContentAlignment.MiddleCenter,
                        .ForeColor = Tema.Bahaya,
                        .BackColor = Tema.Kartu,
                        .Font = New Font("Segoe UI", 8.5F)
                    }
                    kartu.Controls.Add(tidakAda)
                End If
            Else
                Dim tidakAda As New Label With {
                    .Text = "File foto tidak ditemukan",
                    .Location = New Point(8, 42),
                    .Size = New Size(204, 48),
                    .TextAlign = ContentAlignment.MiddleCenter,
                    .ForeColor = Tema.Peringatan,
                    .BackColor = Tema.Kartu,
                    .Font = New Font("Segoe UI", 8.5F)
                }
                kartu.Controls.Add(tidakAda)
            End If

            Dim keterangan As New Label With {
                .Text = "Referensi " & (i + 1).ToString(),
                .Location = New Point(6, 138),
                .Size = New Size(210, 22),
                .TextAlign = ContentAlignment.MiddleCenter,
                .ForeColor = Tema.CoklatSedang,
                .BackColor = Color.Transparent,
                .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
            }
            kartu.Controls.Add(keterangan)
            flpReferensi.Controls.Add(kartu)
        Next
    End Sub

    Private Function CariLokasiFoto(lokasi As String) As String
        If String.IsNullOrWhiteSpace(lokasi) Then Return String.Empty

        Try
            If Path.IsPathRooted(lokasi) Then
                Return If(File.Exists(lokasi), lokasi, String.Empty)
            End If

            Dim folderData As String = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "FitryHomeBakery", "ReferensiCustom")

            Dim kandidat As String() = {
                Path.Combine(folderData, lokasi),
                Path.Combine(Application.StartupPath, lokasi),
                Path.Combine(Application.StartupPath, "ReferensiCustom", lokasi),
                Path.Combine(Application.StartupPath, "Uploads", "ReferensiCustom", lokasi)
            }

            For Each path As String In kandidat
                If File.Exists(path) Then Return path
            Next
        Catch
            ' Path yang tidak valid dianggap tidak tersedia.
        End Try

        Return String.Empty
    End Function

    Private Function BacaGambarTanpaLock(lokasi As String) As Image
        Try
            Using fs As New FileStream(lokasi, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)
                Using sumber As Image = Image.FromStream(fs)
                    Return New Bitmap(sumber)
                End Using
            End Using
        Catch
            Return Nothing
        End Try
    End Function

    Private Sub FotoReferensiDiklik(sender As Object, e As EventArgs)
        Dim pb As PictureBox = TryCast(sender, PictureBox)
        If pb Is Nothing OrElse pb.Tag Is Nothing Then Return

        Dim pathFoto As String = pb.Tag.ToString()
        Dim gambarBesar As Image = BacaGambarTanpaLock(pathFoto)
        If gambarBesar Is Nothing Then
            MessageBox.Show("Foto referensi tidak dapat dibuka. Periksa kembali file foto tersebut.",
                            "Foto Referensi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using frm As New Form()
            frm.Text = "Foto Referensi Pesanan " & nomor
            frm.StartPosition = FormStartPosition.CenterParent
            frm.Size = New Size(900, 700)
            frm.MinimumSize = New Size(500, 400)
            frm.BackColor = Tema.Krem
            frm.FormBorderStyle = FormBorderStyle.Sizable
            frm.WindowState = FormWindowState.Maximized
            Tema.TerapkanJudul(frm)

            Dim pbBesar As New PictureBox With {
                .Dock = DockStyle.Fill,
                .BackColor = Tema.Krem,
                .SizeMode = PictureBoxSizeMode.Zoom,
                .Image = gambarBesar
            }
            frm.Controls.Add(pbBesar)

            Try
                frm.ShowDialog(Me)
            Finally
                pbBesar.Image = Nothing
                gambarBesar.Dispose()
            End Try
        End Using
    End Sub

    Private Sub AturLayout(tampilkanGaleri As Boolean)
        SuspendLayout()

        ' Ukuran normal dibuat lebih pendek agar aman pada DPI tinggi.
        ' Saat dibuka, form dimaksimalkan ke area kerja layar, bukan melewati taskbar.
        ClientSize = New Size(920, 600)
        MinimumSize = New Size(760, 480)
        FormBorderStyle = FormBorderStyle.Sizable
        MaximizeBox = True

        ' ----- panel informasi pesanan -----
        pnlInfoPesanan = New Panel With {
            .Name = "pnlInfoPesanan",
            .Dock = DockStyle.Fill,
            .BackColor = Tema.Krem,
            .Margin = New Padding(0)
        }

        SiapkanBarisInfo(lblPelangganJudul, lblPelanggan, 4, 24)
        SiapkanBarisInfo(lblTanggalJudul, lblTanggal, 30, 24)
        SiapkanBarisInfo(lblStatusJudul, lblStatus, 56, 24)
        SiapkanBarisInfo(lblJenisJudul, lblJenis, 82, 24)
        SiapkanBarisInfo(lblCatatanJudul, lblCatatan, 108, 30)

        pnlInfoPesanan.Controls.AddRange(New Control() {
            lblPelangganJudul, lblPelanggan,
            lblTanggalJudul, lblTanggal,
            lblStatusJudul, lblStatus,
            lblJenisJudul, lblJenis,
            lblCatatanJudul, lblCatatan
        })
        AddHandler pnlInfoPesanan.SizeChanged, AddressOf InfoPesananSizeChanged

        ' ----- area tabel item -----
        pnlItem.Dock = DockStyle.Fill
        pnlItem.AutoScroll = True
        pnlItem.BackColor = Tema.Kartu
        pnlItem.BorderStyle = BorderStyle.FixedSingle
        pnlItem.Padding = New Padding(0)
        tblItem.Dock = DockStyle.Top
        tblItem.Margin = New Padding(0)

        ' ----- area galeri foto -----
        pnlGaleri = New Panel With {
            .Name = "pnlGaleriReferensi",
            .Dock = DockStyle.Fill,
            .BackColor = Tema.Krem,
            .Margin = New Padding(0),
            .Visible = tampilkanGaleri
        }
        lblJudulReferensi.Dock = DockStyle.Top
        lblJudulReferensi.Height = 28
        lblJudulReferensi.Margin = New Padding(0)
        flpReferensi.Dock = DockStyle.Fill
        flpReferensi.Margin = New Padding(0)
        flpReferensi.WrapContents = False
        flpReferensi.AutoScroll = True
        flpReferensi.BackColor = Tema.Kartu
        pnlGaleri.Controls.Add(flpReferensi)
        pnlGaleri.Controls.Add(lblJudulReferensi)

        ' ----- konten utama: informasi tetap, tabel mengisi ruang yang tersisa -----
        ' Jangan aktifkan AutoScroll pada TableLayoutPanel induk. Scroll cukup
        ' dilakukan di pnlItem dan flpReferensi agar tinggi panel anak tidak
        ' terkunci pada ukuran minimum dan menyisakan ruang kosong yang besar.
        pnlLayoutKonten = New TableLayoutPanel With {
            .Name = "pnlLayoutKonten",
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .Padding = New Padding(24, 8, 24, 8),
            .BackColor = Tema.Krem,
            .Margin = New Padding(0),
            .AutoScroll = False
        }
        pnlLayoutKonten.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        pnlLayoutKonten.RowStyles.Add(New RowStyle(SizeType.Absolute, 144.0F))

        If tampilkanGaleri Then
            ' Bagi ruang konten yang tersisa untuk tabel dan galeri.
            ' Keduanya punya scroll internal jika isi melebihi ruang tersedia.
            pnlLayoutKonten.RowStyles.Add(New RowStyle(SizeType.Percent, 48.0F))
            pnlLayoutKonten.RowStyles.Add(New RowStyle(SizeType.Percent, 52.0F))
        Else
            ' Untuk pesanan tanpa foto, tabel memakai seluruh tinggi yang tersisa.
            pnlLayoutKonten.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            pnlLayoutKonten.RowStyles.Add(New RowStyle(SizeType.Absolute, 0.0F))
        End If

        pnlLayoutKonten.Controls.Add(pnlInfoPesanan, 0, 0)
        pnlLayoutKonten.Controls.Add(pnlItem, 0, 1)
        pnlLayoutKonten.Controls.Add(pnlGaleri, 0, 2)

        ' ----- footer tetap terlihat: total, pembayaran, info, dan tombol -----
        pnlFooter = New Panel With {
            .Name = "pnlFooterDetail",
            .Dock = DockStyle.Fill,
            .BackColor = Tema.Krem,
            .Padding = New Padding(24, 6, 24, 6),
            .Margin = New Padding(0)
        }

        Dim tblFooter As New TableLayoutPanel With {
            .Name = "tblFooterDetail",
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Tema.Krem,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        tblFooter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tblFooter.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
        tblFooter.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        Dim tblRingkasan As New TableLayoutPanel With {
            .Name = "tblRingkasanFooter",
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .BackColor = Tema.Krem,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        tblRingkasan.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tblRingkasan.RowStyles.Add(New RowStyle(SizeType.Percent, 55.0F))
        tblRingkasan.RowStyles.Add(New RowStyle(SizeType.Percent, 45.0F))

        lblTotal.AutoSize = False
        lblTotal.Dock = DockStyle.Fill
        lblTotal.Margin = New Padding(0)
        lblTotal.TextAlign = ContentAlignment.MiddleRight
        lblTotal.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)

        lblSisa.AutoSize = False
        lblSisa.Dock = DockStyle.Fill
        lblSisa.Margin = New Padding(0)
        lblSisa.TextAlign = ContentAlignment.MiddleRight
        lblSisa.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)

        tblRingkasan.Controls.Add(lblTotal, 0, 0)
        tblRingkasan.Controls.Add(lblSisa, 0, 1)

        Dim tblAksi As New TableLayoutPanel With {
            .Name = "tblAksiFooter",
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .BackColor = Tema.Krem,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        tblAksi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tblAksi.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 300.0F))
        tblAksi.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        lblInfoSelesai.AutoSize = False
        lblInfoSelesai.Dock = DockStyle.Fill
        lblInfoSelesai.Margin = New Padding(0, 0, 12, 0)
        lblInfoSelesai.TextAlign = ContentAlignment.MiddleLeft
        lblInfoSelesai.Visible = Not bisaUbah

        Dim flpTombol As New FlowLayoutPanel With {
            .Name = "flpTombolFooter",
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.RightToLeft,
            .WrapContents = False,
            .AutoScroll = False,
            .BackColor = Tema.Krem,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }

        btnSimpan.Size = New Size(160, 38)
        btnTutup.Size = New Size(120, 38)
        btnSimpan.Margin = New Padding(4, 4, 0, 4)
        btnTutup.Margin = New Padding(4, 4, 0, 4)

        ' FlowDirection RightToLeft: tombol Tutup/Batal berada paling kanan.
        flpTombol.Controls.Add(btnTutup)
        flpTombol.Controls.Add(btnSimpan)

        tblAksi.Controls.Add(lblInfoSelesai, 0, 0)
        tblAksi.Controls.Add(flpTombol, 1, 0)

        tblFooter.Controls.Add(tblRingkasan, 0, 0)
        tblFooter.Controls.Add(tblAksi, 0, 1)
        pnlFooter.Controls.Add(tblFooter)

        ' ----- root layout: header / konten / footer -----
        pnlLayoutUtama = New TableLayoutPanel With {
            .Name = "pnlLayoutUtamaDetail",
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Tema.Krem,
            .Padding = New Padding(0),
            .Margin = New Padding(0)
        }
        pnlLayoutUtama.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        pnlLayoutUtama.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0F))
        pnlLayoutUtama.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        pnlLayoutUtama.RowStyles.Add(New RowStyle(SizeType.Absolute, 112.0F))

        pnlJudul.Dock = DockStyle.Fill
        pnlLayoutUtama.Controls.Add(pnlJudul, 0, 0)
        pnlLayoutUtama.Controls.Add(pnlLayoutKonten, 0, 1)
        pnlLayoutUtama.Controls.Add(pnlFooter, 0, 2)

        ' Kontrol yang sudah dibuat dipindahkan ke wadah layout baru.
        Controls.Clear()
        Controls.Add(pnlLayoutUtama)

        ResumeLayout(True)
        InfoPesananSizeChanged(pnlInfoPesanan, EventArgs.Empty)
    End Sub

    Private Sub SiapkanBarisInfo(judul As Label, isi As Label, posisiY As Integer, tinggi As Integer)
        judul.AutoSize = False
        judul.Location = New Point(0, posisiY)
        judul.Size = New Size(132, tinggi)
        judul.TextAlign = ContentAlignment.MiddleLeft
        judul.Anchor = AnchorStyles.Top Or AnchorStyles.Left

        isi.AutoSize = False
        isi.Location = New Point(150, posisiY)
        isi.Size = New Size(600, tinggi)
        isi.TextAlign = ContentAlignment.MiddleLeft
        isi.AutoEllipsis = True
        isi.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
    End Sub

    Private Sub InfoPesananSizeChanged(sender As Object, e As EventArgs)
        If pnlInfoPesanan Is Nothing Then Return
        Dim lebarIsi As Integer = Math.Max(160, pnlInfoPesanan.ClientSize.Width - 150)
        For Each lbl As Label In New Label() {lblPelanggan, lblTanggal, lblStatus, lblJenis, lblCatatan}
            lbl.Width = lebarIsi
        Next
    End Sub

    Private Sub HitungUlang(sender As Object, e As EventArgs)
        Dim total As Decimal = 0D
        For i As Integer = 0 To daftarItem.Count - 1
            Dim sub1 As Decimal = daftarItem(i).Harga * CInt(daftarNud(i).Value)
            daftarSubtotal(i).Text = Tema.Rupiah(sub1)
            total += sub1
        Next

        lblTotal.Text = "Total: " & Tema.Rupiah(total)
        If totalDibayar >= total Then
            lblSisa.Text = "Dibayar " & Tema.Rupiah(totalDibayar) & "  -  Lunas"
            lblSisa.ForeColor = Tema.Sukses
        Else
            lblSisa.Text = "Dibayar " & Tema.Rupiah(totalDibayar) & "  -  Sisa " & Tema.Rupiah(Math.Max(total - totalDibayar, 0D))
            lblSisa.ForeColor = Tema.Peringatan
        End If
    End Sub

    Private Sub SaatSimpan(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Dim baru As New List(Of ItemKeranjang)
        For i As Integer = 0 To daftarItem.Count - 1
            Dim q As Integer = CInt(daftarNud(i).Value)
            If q > 0 Then
                baru.Add(New ItemKeranjang With {
                    .IdProduk = daftarItem(i).IdProduk,
                    .Nama = daftarItem(i).Nama,
                    .Harga = daftarItem(i).Harga,
                    .Qty = q
                })
            End If
        Next

        If baru.Count = 0 Then
            MessageBox.Show("Pesanan harus punya minimal satu item." & vbCrLf &
                            "Untuk membatalkan pesanan, ubah statusnya menjadi Dibatalkan.",
                            "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            PesananRepository.UbahItemPesanan(Convert.ToInt32(nomor), baru)
            DialogResult = DialogResult.OK
            Close()
        Catch ex As Exception
            MessageBox.Show("Perubahan detail pesanan gagal disimpan:" & vbCrLf & ex.Message,
                            "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LepasGambarThumbnail(sender As Object, e As FormClosedEventArgs)
        For Each gambar As Image In gambarThumbnail
            If gambar IsNot Nothing Then gambar.Dispose()
        Next
        gambarThumbnail.Clear()
    End Sub

    Private Sub lblJudul_Click(sender As Object, e As EventArgs) Handles lblJudul.Click

    End Sub

    Private Sub pnlJudul_Paint(sender As Object, e As PaintEventArgs) Handles pnlJudul.Paint

    End Sub
End Class