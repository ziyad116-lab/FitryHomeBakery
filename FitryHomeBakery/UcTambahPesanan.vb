Public Class UcTambahPesanan

    ' Satu baris produk di katalog
    Private Class BarisProduk
        Public Produk As KatalogProduk
        Public Panel As TableLayoutPanel
        Public LblQty As Label
        Public BtnMin As Button
        Public BtnPlus As Button
    End Class

    ' Sumber data produk
    Private ReadOnly sumberProduk As IKatalogProdukSumber = New KatalogProdukDatabase()
    Private ReadOnly daftarProduk As New List(Of KatalogProduk)
    Private ReadOnly qtyProduk As New Dictionary(Of Integer, Integer)
    Private ReadOnly daftarBaris As New List(Of BarisProduk)

    Private tampilanSudahDiatur As Boolean = False
    Private sedangMemuat As Boolean = False

    ' Pengelola dropdown saran pencarian produk.
    Private saranCari As SaranPencarian

    ' Font
    Private ReadOnly fonNama As New Font("Segoe UI Semibold", 9.5F)
    Private ReadOnly fonBiasa As New Font("Segoe UI", 9.5F)
    Private ReadOnly fonHarga As New Font("Segoe UI", 9.5F, FontStyle.Bold)
    Private ReadOnly fonStatus As New Font("Segoe UI", 8.5F, FontStyle.Bold)
    Private ReadOnly fonTombol As New Font("Segoe UI", 10.0F, FontStyle.Bold)
    Private ReadOnly fonKeranjang As New Font("Segoe UI", 9.5F)

    Private ReadOnly warnaHijau As Color = Tema.Sukses
    Private ReadOnly warnaMerah As Color = Tema.Bahaya
    Private ReadOnly warnaTombolAktif As Color = Tema.Aksen
    Private ReadOnly warnaTombolMati As Color = Tema.Pasir

    ' Skala ukuran sesuai DPI layar
    Private Function Px(nilai As Integer) As Integer
        Return CInt(nilai * Me.DeviceDpi / 96.0)
    End Function

    Private Sub BersihkanFont(sender As Object, e As EventArgs) Handles Me.Disposed
        fonNama.Dispose()
        fonBiasa.Dispose()
        fonHarga.Dispose()
        fonStatus.Dispose()
        fonTombol.Dispose()
        fonKeranjang.Dispose()
    End Sub

    Private Sub AturTampilan(sender As Object, e As EventArgs) Handles MyBase.Load
        If Me.DesignMode OrElse tampilanSudahDiatur Then Return

        tampilanSudahDiatur = True

        Try
            AturTampilanInti()
        Catch ex As Exception
            Me.ResumeLayout(True)

            MessageBox.Show("Halaman Tambah Pesanan gagal disiapkan:" &
                            vbCrLf & vbCrLf & ex.ToString(),
                            "Kesalahan",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    ' Kerangka layout sudah ada di Designer
    Private Sub AturTampilanInti()
        Me.SuspendLayout()

        ' Buang baris contoh untuk pratinjau Designer
        flpDaftar.Controls.Remove(tlpBarisContoh)
        tlpBarisContoh.Dispose()

        lblIdPesanan.ForeColor = Tema.CoklatSedang
        lblTidakAda.ForeColor = Tema.TeksRedup

        ' Katalog
        daftarProduk.AddRange(sumberProduk.AmbilSemua())

        sedangMemuat = True

        cmbKategori.Items.Clear()
        cmbKategori.Items.Add("Semua Kategori")

        For Each kat In daftarProduk.Select(Function(p) p.Kategori).Distinct()
            cmbKategori.Items.Add(kat)
        Next

        cmbKategori.SelectedIndex = 0
        sedangMemuat = False

        ' Saran otomatis seperti pada halaman Manajemen Produk.
        ' Handler saran dipasang sebelum handler filter agar daftar saran
        ' diperbarui lebih dahulu ketika teks pencarian berubah.
        If saranCari Is Nothing Then
            saranCari = New SaranPencarian(
                txtCari,
                Function() daftarProduk.Select(Function(p) p.Nama)
            )
        End If

        TerapkanKolomKatalog(tlpJudulKatalog)

        pnlJudulKatalog.Padding = New Padding(
            flpDaftar.Padding.Left,
            0,
            flpDaftar.Padding.Right + SystemInformation.VerticalScrollBarWidth,
            0
        )

        ' Membuat baris katalog
        flpDaftar.SuspendLayout()

        For Each p In daftarProduk
            Dim b As BarisProduk = BuatBarisProduk(p)

            daftarBaris.Add(b)
            flpDaftar.Controls.Add(b.Panel)
        Next

        flpDaftar.ResumeLayout(False)

        AddHandler txtCari.TextChanged, AddressOf FilterBerubah
        AddHandler cmbKategori.SelectedIndexChanged, AddressOf FilterBerubah
        AddHandler flpDaftar.SizeChanged,
            Sub(s, ev) SesuaikanLebarBaris()

        ' Keranjang
        AddHandler FlowLayoutPanel1.SizeChanged, AddressOf SesuaikanTotal
        AddHandler flpKeranjang.SizeChanged,
    Sub(s, ev) SesuaikanLebarKeranjang()

        ' Ukuran layout
        Dim lebarKanan As Integer = Px(360)
        Dim tinggiPanel8 As Integer = Panel8.Height

        Panel8.Dock = DockStyle.Fill
        Panel8.Margin = New Padding(16, 8, 8, 8)
        Panel7.Margin = New Padding(8)

        Dim tlp As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 2,
            .BackColor = Me.BackColor
        }
        tlp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlp.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, lebarKanan))
        tlp.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        tlp.RowStyles.Add(New RowStyle(SizeType.Absolute, tinggiPanel8 + Panel8.Margin.Vertical))

        tlp.Controls.Add(pnlKatalog, 0, 0)
        tlp.Controls.Add(Panel8, 0, 1)
        tlp.Controls.Add(Panel7, 1, 0)
        tlp.SetRowSpan(Panel7, 2)
        pnlKatalog.Dock = DockStyle.Fill
        Panel7.Dock = DockStyle.Fill

        Me.Controls.Add(tlp)
        tlp.BringToFront()

        ' ===== 4. LABEL ID PESANAN (di samping judul "Data Pelanggan") =====
        lblIdPesanan = New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold),
            .ForeColor = Tema.CoklatSedang,
            .Location = New Point(Label20.Right + 40, Label20.Top + 4)
        }
        Panel8.Controls.Add(lblIdPesanan)

        ' ===== 5. ISIAN DATA PELANGGAN =====
        PlaceholderHelper.SetPlaceholder(TextBox1, "Nama pelanggan")
        PlaceholderHelper.SetPlaceholder(TextBox2, "Nomor WhatsApp")
        PlaceholderHelper.SetPlaceholder(txtCari, "Cari nama produk...")
        ComboBox1.Items.AddRange(New Object() {"Belum Bayar", "DP", "Lunas"})
        SetelAwalForm()

        TerapkanTemaVisual()

        Me.ResumeLayout(True)

        SesuaikanLebarBaris()
        PerbaruiKeranjang()
        MuatIdPesanan()
    End Sub

    ' ============================================================
    ' TEMA VISUAL
    ' ============================================================

    Private Sub TerapkanTemaVisual()
        Me.BackColor = Tema.Krem
        tlpUtama.BackColor = Tema.Krem

        pnlHeader.BackColor = Tema.Krem
        lblDeskripsiHalaman.BackColor = Color.Transparent
        lblDeskripsiHalaman.ForeColor = Tema.TeksRedup

        pnlKatalog.BackColor = Tema.Krem
        Label1.BackColor = Tema.Krem
        Label1.ForeColor = Tema.CoklatTua
        flpDaftar.BackColor = Tema.Krem
        tlpFilter.BackColor = Tema.Krem

        txtCari.BackColor = Tema.Kartu
        txtCari.ForeColor = Tema.TeksUtama
        cmbKategori.BackColor = Tema.Kartu
        cmbKategori.ForeColor = Tema.TeksUtama

        ' Header katalog mengikuti palet header tabel Tema.vb.
        pnlJudulKatalog.BackColor = Tema.LatarTabelHeader
        tlpJudulKatalog.BackColor = Tema.LatarTabelHeader

        For Each lbl As Label In New Label() {
            lblJudulNama, lblJudulKategori, lblJudulHarga,
            lblJudulStatus, lblJudulJumlah
        }
            lbl.ForeColor = Tema.TeksTabelHeader
            lbl.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        Next

        Panel7.BackColor = Tema.Kartu
        Label8.BackColor = Tema.Kartu
        Label8.ForeColor = Tema.CoklatTua
        pnlIsiKeranjang.BackColor = Tema.Kartu
        flpKeranjang.BackColor = Tema.Kartu
        pnlJudulKeranjang.BackColor = Tema.LatarTabelHeader
        tlpJudulKeranjang.BackColor = Tema.LatarTabelHeader

        ' Header tabel keranjang menggunakan gaya yang sama dengan katalog.
        For Each lbl As Label In New Label() {
            lblJudulProduk, lblJudulQty, lblJudulSubtotal
        }
            lbl.ForeColor = Tema.TeksTabelHeader
            lbl.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        Next

        RemoveHandler pnlJudulKatalog.Paint, AddressOf GambarGarisHeaderTabel
        AddHandler pnlJudulKatalog.Paint, AddressOf GambarGarisHeaderTabel
        RemoveHandler pnlJudulKeranjang.Paint, AddressOf GambarGarisHeaderTabel
        AddHandler pnlJudulKeranjang.Paint, AddressOf GambarGarisHeaderTabel

        FlowLayoutPanel1.BackColor = Tema.Aksen
        FlowLayoutPanel1.ForeColor = Tema.TeksTerang
        Label18.BackColor = Tema.Aksen
        Label18.ForeColor = Tema.TeksTerang
        Label19.BackColor = Tema.Aksen
        Label19.ForeColor = Tema.TeksTerang

        Panel8.BackColor = Tema.Kartu
        Label20.ForeColor = Tema.CoklatTua

        For Each lbl As Label In New Label() {
            Label21, Label22, Label23, Label25, Label26, lblJamAmbil
        }
            lbl.ForeColor = Tema.CoklatSedang
        Next

        lblIdPesanan.ForeColor = Tema.CoklatSedang
        lblTidakAda.ForeColor = Tema.TeksRedup

        For Each kontrol As Control In New Control() {
            TextBox1, TextBox2, ComboBox1,
            DateTimePicker1, DateTimePicker2, dtpJamAmbil
        }
            kontrol.BackColor = Tema.Kartu
            kontrol.ForeColor = Tema.TeksUtama
        Next

        btnBatal.BackColor = Tema.TombolBatal
        btnBatal.ForeColor = Tema.TeksTerang
        btnBatal.FlatStyle = FlatStyle.Flat
        btnBatal.FlatAppearance.BorderSize = 0
        btnBatal.FlatAppearance.MouseOverBackColor = Tema.TombolBatalHover
        btnBatal.FlatAppearance.MouseDownBackColor = Tema.TombolBatalTekan
        btnBatal.UseVisualStyleBackColor = False

        btnSimpan.BackColor = Tema.TombolSimpan
        btnSimpan.ForeColor = Tema.TeksTerang
        btnSimpan.FlatStyle = FlatStyle.Flat
        btnSimpan.FlatAppearance.BorderSize = 0
        btnSimpan.FlatAppearance.MouseOverBackColor = Tema.TombolSimpanHover
        btnSimpan.FlatAppearance.MouseDownBackColor = Tema.TombolSimpanTekan
        btnSimpan.UseVisualStyleBackColor = False
    End Sub

    Private Sub GambarGarisHeaderTabel(sender As Object, e As PaintEventArgs)
        Dim panelHeader As Control = DirectCast(sender, Control)

        Using pena As New Pen(Tema.GarisTabel)
            Dim y As Integer = panelHeader.ClientSize.Height - 1
            e.Graphics.DrawLine(pena, 0, y, panelHeader.ClientSize.Width, y)
        End Using
    End Sub

    ' ============================================================
    ' KATALOG PRODUK
    ' ============================================================

    Private Sub TerapkanKolomKatalog(t As TableLayoutPanel)
        t.SuspendLayout()

        t.ColumnStyles.Clear()

        t.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, Px(100)))
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, Px(95)))
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, Px(115)))
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, Px(36)))
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, Px(44)))
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, Px(36)))

        t.ResumeLayout(True)
    End Sub

    Private Function BuatTombol(teks As String) As Button
        Dim b As New Button With {
            .Text = teks,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(Px(2), Px(7), Px(2), Px(7)),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = warnaTombolAktif,
            .ForeColor = Tema.TeksTerang,
            .Font = fonTombol,
            .Cursor = Cursors.Hand,
            .UseVisualStyleBackColor = False
        }

        b.FlatAppearance.BorderSize = 0
        b.FlatAppearance.MouseOverBackColor = Tema.TombolHover
        b.FlatAppearance.MouseDownBackColor = Tema.TombolTekan

        Return b
    End Function

    Private Function BuatBarisProduk(p As KatalogProduk) As BarisProduk
        Dim b As New BarisProduk With {
            .Produk = p
        }

        Dim t As New TableLayoutPanel With {
            .ColumnCount = 7,
            .RowCount = 1,
            .Height = Px(44),
            .Margin = New Padding(0, 0, 0, Px(6)),
            .BackColor = Tema.Kartu
        }

        t.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        TerapkanKolomKatalog(t)

        b.Panel = t

        Dim lblNama = BuatSel(
            p.Nama,
            ContentAlignment.MiddleLeft,
            fonNama,
            Tema.CoklatTua
        )

        lblNama.Padding = New Padding(Px(10), 0, 0, 0)

        Dim lblKat = BuatSel(
            p.Kategori,
            ContentAlignment.MiddleLeft,
            fonBiasa,
            Tema.CoklatSedang
        )

        Dim lblHrg = BuatSel(
            Tema.Rupiah(p.Harga),
            ContentAlignment.MiddleLeft,
            fonHarga,
            Tema.Aksen
        )

        Dim lblStatus As New Label With {
            .Text = If(p.Tersedia, "Tersedia", "Tidak Tersedia"),
            .Dock = DockStyle.Fill,
            .Margin = New Padding(Px(4), Px(10), Px(4), Px(10)),
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = fonStatus,
            .ForeColor = Tema.TeksTerang,
            .BackColor = If(p.Tersedia, warnaHijau, warnaMerah)
        }

        b.BtnMin = BuatTombol("-")
        b.BtnPlus = BuatTombol("+")

        b.LblQty = BuatSel(
            "0",
            ContentAlignment.MiddleCenter,
            fonHarga,
            Tema.CoklatTua
        )

        t.Controls.Add(lblNama, 0, 0)
        t.Controls.Add(lblKat, 1, 0)
        t.Controls.Add(lblHrg, 2, 0)
        t.Controls.Add(lblStatus, 3, 0)
        t.Controls.Add(b.BtnMin, 4, 0)
        t.Controls.Add(b.LblQty, 5, 0)
        t.Controls.Add(b.BtnPlus, 6, 0)

        AddHandler b.BtnPlus.Click, Sub(s, ev) UbahQty(b, 1)
        AddHandler b.BtnMin.Click, Sub(s, ev) UbahQty(b, -1)

        AturTombol(b)

        Return b
    End Function

    Private Function AmbilQty(idProduk As Integer) As Integer
        Dim q As Integer = 0

        If qtyProduk.TryGetValue(idProduk, q) Then
            Return q
        End If

        Return 0
    End Function

    Private Sub AturTombol(b As BarisProduk)
        Dim q As Integer = AmbilQty(b.Produk.Id)

        b.LblQty.Text = q.ToString()

        b.BtnMin.Enabled = q > 0

        b.BtnMin.BackColor = If(
            b.BtnMin.Enabled,
            warnaTombolAktif,
            warnaTombolMati
        )
        b.BtnMin.ForeColor = If(b.BtnMin.Enabled, Tema.TeksTerang, Tema.TeksRedup)
        b.BtnMin.FlatAppearance.MouseOverBackColor = If(
            b.BtnMin.Enabled, Tema.TombolHover, Tema.Pasir
        )
        b.BtnMin.FlatAppearance.MouseDownBackColor = If(
            b.BtnMin.Enabled, Tema.TombolTekan, Tema.Pasir
        )

        b.BtnPlus.Enabled = b.Produk.Tersedia

        b.BtnPlus.BackColor = If(
            b.BtnPlus.Enabled,
            warnaTombolAktif,
            warnaTombolMati
        )
        b.BtnPlus.ForeColor = If(b.BtnPlus.Enabled, Tema.TeksTerang, Tema.TeksRedup)
        b.BtnPlus.FlatAppearance.MouseOverBackColor = If(
            b.BtnPlus.Enabled, Tema.TombolHover, Tema.Pasir
        )
        b.BtnPlus.FlatAppearance.MouseDownBackColor = If(
            b.BtnPlus.Enabled, Tema.TombolTekan, Tema.Pasir
        )
    End Sub

    Private Sub UbahQty(b As BarisProduk, selisih As Integer)
        If selisih > 0 AndAlso Not b.Produk.Tersedia Then Return

        Dim q As Integer = Math.Max(
            0,
            AmbilQty(b.Produk.Id) + selisih
        )

        qtyProduk(b.Produk.Id) = q

        AturTombol(b)
        PerbaruiKeranjang()
    End Sub

    ' ============================================================
    ' FILTER PRODUK
    ' ============================================================

    Private Sub FilterBerubah(sender As Object, e As EventArgs)
        If sedangMemuat Then Return

        TerapkanFilter()
    End Sub

    Private Sub TerapkanFilter()
        Dim kata As String = txtCari.Text.Trim()

        Dim semuaKategori As Boolean =
            (cmbKategori.SelectedIndex <= 0)

        Dim kategori As String =
            If(semuaKategori, "", cmbKategori.Text)

        Dim jumlahTampil As Integer = 0

        flpDaftar.SuspendLayout()

        For Each b In daftarBaris

            Dim cocokNama As Boolean =
                (kata = "") OrElse
                b.Produk.Nama.IndexOf(
                    kata,
                    StringComparison.CurrentCultureIgnoreCase
                ) >= 0

            Dim cocokKategori As Boolean =
                semuaKategori OrElse
                String.Equals(
                    b.Produk.Kategori,
                    kategori,
                    StringComparison.CurrentCultureIgnoreCase
                )

            Dim tampil As Boolean =
                cocokNama AndAlso cocokKategori

            b.Panel.Visible = tampil

            If tampil Then
                jumlahTampil += 1
            End If
        Next

        lblTidakAda.Visible = (jumlahTampil = 0)

        flpDaftar.ResumeLayout(True)
    End Sub

    Private Sub SesuaikanLebarBaris()
        Dim lebar As Integer =
            flpDaftar.Width -
            flpDaftar.Padding.Horizontal -
            SystemInformation.VerticalScrollBarWidth

        If lebar < Px(300) Then
            lebar = Px(300)
        End If

        flpDaftar.SuspendLayout()

        For Each b In daftarBaris
            b.Panel.Width = lebar
        Next

        lblTidakAda.Width = lebar

        flpDaftar.ResumeLayout(True)
    End Sub

    ' ============================================================
    ' KERANJANG
    ' ============================================================

    Private Function BuatSel(
        teks As String,
        rata As ContentAlignment,
        fon As Font,
        warna As Color
    ) As Label

        Return New Label With {
            .Text = teks,
            .Dock = DockStyle.Fill,
            .TextAlign = rata,
            .AutoEllipsis = True,
            .Font = fon,
            .ForeColor = warna,
            .Margin = New Padding(0)
        }
    End Function

    Private Function BuatBarisKeranjang(
        nama As String,
        qty As String,
        subtotal As String,
        lebar As Integer
    ) As TableLayoutPanel

        Dim baris As New TableLayoutPanel With {
            .ColumnCount = 3,
            .RowCount = 1,
            .Height = 32,
            .Width = lebar,
            .Margin = New Padding(0),
            .BackColor = Tema.Kartu
        }

        baris.ColumnStyles.Add(
            New ColumnStyle(SizeType.Percent, 50.0F)
        )

        baris.ColumnStyles.Add(
            New ColumnStyle(SizeType.Percent, 15.0F)
        )

        baris.ColumnStyles.Add(
            New ColumnStyle(SizeType.Percent, 35.0F)
        )

        baris.RowStyles.Add(
            New RowStyle(SizeType.Percent, 100.0F)
        )

        baris.Controls.Add(
            BuatSel(nama, ContentAlignment.MiddleLeft, fonKeranjang, Tema.CoklatTua),
            0, 0
        )

        baris.Controls.Add(
            BuatSel(qty, ContentAlignment.MiddleCenter, fonKeranjang, Tema.CoklatTua),
            1, 0
        )

        baris.Controls.Add(
            BuatSel(subtotal, ContentAlignment.MiddleRight, fonKeranjang, Tema.CoklatTua),
            2, 0
        )

        Return baris
    End Function

    Private Sub PerbaruiKeranjang()
        flpKeranjang.SuspendLayout()

        Dim lama As List(Of Control) =
            flpKeranjang.Controls.Cast(Of Control)().ToList()

        flpKeranjang.Controls.Clear()

        For Each c In lama
            c.Dispose()
        Next

        Dim lebar As Integer =
            Math.Max(
                100,
                flpKeranjang.ClientSize.Width -
                flpKeranjang.Padding.Horizontal
            )

        Dim total As Decimal = 0D
        Dim adaItem As Boolean = False

        For Each p In daftarProduk

            Dim q As Integer = AmbilQty(p.Id)

            If q > 0 Then

                Dim subtotal As Decimal = p.Harga * q

                total += subtotal
                adaItem = True

                flpKeranjang.Controls.Add(
                    BuatBarisKeranjang(
                        p.Nama,
                        "x" & q.ToString(),
                        Tema.Rupiah(subtotal),
                        lebar
                    )
                )
            End If
        Next

        If Not adaItem Then

            flpKeranjang.Controls.Add(New Label With {
                .Text = "Keranjang masih kosong." &
                        vbCrLf &
                        "Atur jumlah produk di katalog.",
                .AutoSize = False,
                .Width = lebar,
                .Height = 60,
                .TextAlign = ContentAlignment.MiddleCenter,
                .ForeColor = Tema.TeksRedup,
                .BackColor = Tema.Kartu
            })

        End If

        Label19.Text = Tema.Rupiah(total)

        flpKeranjang.ResumeLayout()
    End Sub

    Private Sub SesuaikanLebarKeranjang()
        Dim lebar As Integer =
            Math.Max(
                100,
                flpKeranjang.ClientSize.Width -
                flpKeranjang.Padding.Horizontal
            )

        flpKeranjang.SuspendLayout()

        For Each c As Control In flpKeranjang.Controls
            c.Width = lebar
        Next

        flpKeranjang.ResumeLayout()
    End Sub

    Private Sub SesuaikanTotal(sender As Object, e As EventArgs)
        Dim sisa As Integer =
            FlowLayoutPanel1.ClientSize.Width -
            Label18.Width -
            Label18.Margin.Horizontal -
            Label19.Margin.Horizontal - 4

        If sisa > 50 Then
            Label19.Width = sisa
        End If
    End Sub

    Private Function KumpulkanItem() As List(Of ItemKeranjang)
        Dim hasil As New List(Of ItemKeranjang)

        For Each p In daftarProduk

            Dim q As Integer = AmbilQty(p.Id)

            If q > 0 Then

                hasil.Add(
                    New ItemKeranjang With {
                        .IdProduk = p.Id,
                        .Nama = p.Nama,
                        .Harga = p.Harga,
                        .Qty = q
                    }
                )

            End If
        Next

        Return hasil
    End Function

    ' ============================================================
    ' ID PESANAN OTOMATIS
    ' ============================================================

    Private Sub MuatIdPesanan()
        ' ID dibuat oleh AUTO_INCREMENT MariaDB ketika pesanan benar-benar disimpan.
        lblIdPesanan.Text = "No. Pesanan: otomatis saat disimpan"
    End Sub

    ' ============================================================
    ' FORM
    ' ============================================================

    Private Sub SetelAwalForm()
        TextBox1.Clear()
        TextBox2.Clear()

        ComboBox1.SelectedIndex = 0

        DateTimePicker1.Value = Date.Today
        DateTimePicker2.Value = Date.Today.AddDays(1)

        dtpJamAmbil.Value = Date.Today.AddHours(10)

        sedangMemuat = True

        txtCari.Clear()

        If cmbKategori.Items.Count > 0 Then
            cmbKategori.SelectedIndex = 0
        End If

        sedangMemuat = False

        qtyProduk.Clear()

        For Each b In daftarBaris
            AturTombol(b)
        Next

        TerapkanFilter()
    End Sub

    ' Nomor WhatsApp: hanya angka dan tanda +
    Private Sub TextBox2_KeyPress(
        sender As Object,
        e As KeyPressEventArgs
    ) Handles TextBox2.KeyPress

        If Not Char.IsControl(e.KeyChar) AndAlso
           Not Char.IsDigit(e.KeyChar) AndAlso
           e.KeyChar <> "+"c Then

            e.Handled = True
        End If

    End Sub

    Private Sub btnBatal_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnBatal.Click

        SetelAwalForm()
        PerbaruiKeranjang()

    End Sub

    Private Sub btnSimpan_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSimpan.Click

        If TextBox1.Text.Trim() = "" Then

            MessageBox.Show(
                "Nama pelanggan harus diisi.",
                "Validasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            TextBox1.Focus()
            Return

        End If

        If TextBox2.Text.Trim() = "" Then

            MessageBox.Show(
                "Nomor WhatsApp harus diisi.",
                "Validasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            TextBox2.Focus()
            Return

        End If

        Dim items As List(Of ItemKeranjang) =
            KumpulkanItem()

        If items.Count = 0 Then

            MessageBox.Show(
                "Pilih minimal satu produk di katalog (atur jumlahnya).",
                "Validasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Return

        End If

        If DateTimePicker2.Value.Date <
           DateTimePicker1.Value.Date Then

            MessageBox.Show(
                "Tanggal ambil tidak boleh sebelum tanggal pesan.",
                "Validasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            DateTimePicker2.Focus()
            Return

        End If

        Dim total As Decimal =
            items.Sum(Function(i) i.Subtotal)

        Dim dp As Decimal = 0D

        Select Case ComboBox1.Text

            Case "Lunas"
                dp = total

            Case "DP"

                Dim nominal As Decimal? =
                    DialogBantu.TanyaNominal(
                        "Total tagihan " &
                        Tema.Rupiah(total) &
                        "." & vbCrLf &
                        "Masukkan nominal DP (angka saja):",
                        "DP Pesanan",
                        total,
                        False
                    )

                If Not nominal.HasValue OrElse
                   nominal.Value <= 0D Then

                    Return

                End If

                dp = nominal.Value

        End Select

        Try
            Dim idPesanan As Integer = PesananRepository.SimpanPesananReguler(
                TextBox1.Text.Trim(),
                TextBox2.Text.Trim(),
                DateTimePicker1.Value.Date,
                DateTimePicker2.Value.Date,
                dtpJamAmbil.Value.TimeOfDay,
                items,
                dp,
                "Tunai"
            )

            MessageBox.Show(
                "Pesanan #" & idPesanan.ToString() & " berhasil disimpan ke MariaDB." &
                vbCrLf & "Total: " & Tema.Rupiah(total) &
                If(dp > 0D, vbCrLf & "Dibayar: " & Tema.Rupiah(dp), ""),
                "Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

            SetelAwalForm()
            PerbaruiKeranjang()
            MuatIdPesanan()
        Catch ex As Exception
            MessageBox.Show(
                "Pesanan gagal disimpan ke MariaDB:" & vbCrLf & ex.Message,
                "Kesalahan Database",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        End Try

    End Sub

    Private Sub pnlHeader_Paint(
        sender As Object,
        e As PaintEventArgs
    ) Handles pnlHeader.Paint

    End Sub

End Class