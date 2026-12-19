Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Linq
Imports System.Windows.Forms
Imports System.Data
Imports System.Globalization

Public Class FormMain

    Private logoutIcon As Bitmap

    Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Tema.Terapkan(Me)
        Tema.TerapkanJudul(Me)
        AturTampilanNavigasi()
        btnBeranda.BackColor = Tema.TombolUtama
        AturTampilanLogout()

        dgvPesananMendatang.RowTemplate.Height = 35
        dgvPesananMendatang.RowHeadersVisible = False
        dgvPesananMendatang.AllowUserToAddRows = False
        dgvPesananMendatang.AllowUserToDeleteRows = False
        dgvPesananMendatang.ReadOnly = True
        dgvPesananMendatang.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPesananMendatang.MultiSelect = False
        dgvProdukTerlaris.RowHeadersVisible = False
        dgvProdukTerlaris.AllowUserToAddRows = False
        dgvProdukTerlaris.AllowUserToDeleteRows = False
        dgvProdukTerlaris.ReadOnly = True
        dgvProdukTerlaris.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvProdukTerlaris.MultiSelect = False
        cmbPeriodePenjualan.SelectedIndex = 2

    End Sub

    ' Ikon logout digambar langsung agar tidak membutuhkan file gambar tambahan.
    Private Function BuatIkonLogout() As Bitmap
        Dim ikon As New Bitmap(22, 22)

        Using g As Graphics = Graphics.FromImage(ikon)
            g.SmoothingMode = SmoothingMode.AntiAlias

            Using pena As New Pen(Tema.TeksTerang, 2.0F)
                pena.StartCap = Drawing2D.LineCap.Round
                pena.EndCap = Drawing2D.LineCap.Round

                ' Bentuk pintu.
                g.DrawLine(pena, 4, 2, 12, 2)
                g.DrawLine(pena, 4, 2, 4, 20)
                g.DrawLine(pena, 4, 20, 12, 20)
                g.DrawLine(pena, 12, 2, 12, 7)
                g.DrawLine(pena, 12, 15, 12, 20)

                ' Panah keluar.
                g.DrawLine(pena, 8, 11, 19, 11)
                g.DrawLine(pena, 15, 7, 19, 11)
                g.DrawLine(pena, 15, 15, 19, 11)
            End Using
        End Using

        Return ikon
    End Function

    Private Sub AturTampilanLogout()

        If logoutIcon IsNot Nothing Then logoutIcon.Dispose()
        logoutIcon = BuatIkonLogout()

        With btnLogout
            .Text = "Logout"
            .Image = logoutIcon
            .ImageAlign = ContentAlignment.MiddleLeft
            .TextImageRelation = TextImageRelation.ImageBeforeText
            .TextAlign = ContentAlignment.MiddleLeft
            .Padding = New Padding(18, 0, 8, 0)
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
            .Left = 16
            .Width = Math.Max(120, pnlSidebar.ClientSize.Width - 32)
            .BackColor = Tema.TombolBatal
            .ForeColor = Tema.TeksTerang
            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderSize = 0
            .FlatAppearance.MouseOverBackColor = Tema.TombolBatalHover
            .FlatAppearance.MouseDownBackColor = Tema.TombolBatalHover
            .UseVisualStyleBackColor = False
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            .Cursor = Cursors.Hand
        End With

    End Sub

    Private Sub AturTampilanNavigasi()

        pnlSidebar.BackColor = Tema.LatarSidebar
        pnlHeader.BackColor = Tema.Krem
        pnlContent.BackColor = Tema.Krem

        lblNamaUsaha.ForeColor = Tema.Aksen
        lblJudulHalaman.ForeColor = Tema.TeksUtama

        Dim semuaTombol As Button() = {
            btnBeranda, btnMenuPesanan, btnTambahPesanan, btnDataPesanan,
            btnCustomPesanan, btnPembayaran, btnDataProduk, btnLaporan,
            btnPengaturanAkun
        }

        For Each tombol As Button In semuaTombol
            Dim isSubMenu As Boolean =
                tombol Is btnTambahPesanan OrElse
                tombol Is btnDataPesanan OrElse
                tombol Is btnCustomPesanan

            With tombol
                .FlatStyle = FlatStyle.Flat
                .FlatAppearance.BorderSize = 0
                .UseVisualStyleBackColor = False
                .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
                .ForeColor = Tema.TeksUtama
                .TextAlign = ContentAlignment.MiddleLeft
                .Padding = New Padding(12, 0, 8, 0)
                .BackColor = If(isSubMenu, Tema.LatarSubMenu, Tema.LatarSidebar)
                .FlatAppearance.MouseOverBackColor = Tema.CoklatHover
                .FlatAppearance.MouseDownBackColor = Tema.TombolTekan
                .Cursor = Cursors.Hand
            End With
        Next

    End Sub

    Private Sub FormMain_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
        If logoutIcon IsNot Nothing Then
            logoutIcon.Dispose()
            logoutIcon = Nothing
        End If
    End Sub

    ' ===== Warna tombol sidebar =====
    Private ReadOnly warnaNormal As Color = Tema.LatarSidebar
    Private ReadOnly warnaAktif As Color = Tema.TombolUtama

    Private pnlBeranda As Panel
    Private halamanAktif As UserControl
    Private daftarTombol As List(Of Button)
    Private subPesananTerbuka As Boolean = False
    Private ReadOnly warnaSubMenu As Color = Tema.LatarSubMenu

    ' Nama berbeda dari FormMain_Load lama, jadi tidak bentrok
    Private Sub SiapkanNavigasi(sender As Object, e As EventArgs) Handles MyBase.Load
        daftarTombol = New List(Of Button) From {
        btnBeranda, btnTambahPesanan, btnDataPesanan,
        btnCustomPesanan, btnPembayaran, btnDataProduk, btnLaporan,
        btnPengaturanAkun
}

        AturTampilanNavigasi()

        ' Bungkus isi dashboard ke dalam pnlBeranda
        pnlBeranda = New Panel With {
            .Dock = DockStyle.Fill,
            .AutoScroll = True,
            .BackColor = pnlContent.BackColor,
            .Padding = pnlContent.Padding,
            .AutoScrollMargin = pnlContent.AutoScrollMargin
        }

        Dim isiDashboard = pnlContent.Controls.Cast(Of Control)().ToList()
        pnlContent.SuspendLayout()
        For Each c In isiDashboard
            pnlBeranda.Controls.Add(c)
        Next
        pnlContent.Padding = New Padding(0)
        pnlContent.AutoScroll = False
        pnlContent.Controls.Add(pnlBeranda)
        pnlContent.ResumeLayout()

        ' Panel dashboard dilebarkan mengikuti jendela (tidak memakai Anchor, supaya tidak meluber)
        For Each p In New Panel() {pnlPesananMendatang, pnlRingkasanPenjualan, pnlProdukTerlaris}
            p.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        Next
        AddHandler pnlBeranda.SizeChanged, AddressOf RapikanBeranda
        AddHandler pnlGrafikPenjualan.SizeChanged, Sub(s, ev) pnlGrafikPenjualan.Invalidate()
        AktifkanDoubleBuffer(pnlGrafikPenjualan)
        For Each b In New Panel() {pnlBatangPenjualan1, pnlBatangPenjualan2, pnlBatangPenjualan3, pnlBatangPenjualan4}
            b.Visible = False   ' batang contoh diganti grafik yang digambar dari data
        Next
        RapikanBeranda(Nothing, EventArgs.Empty)

        ' === PENGATURAN HAK AKSES ROLE ===
        Dim role As String = UserSession.CurrentRole.Trim().ToLower()
        Dim isOwner As Boolean = (role = "owner")
        Dim isAdmin As Boolean = (role = "admin")

        ' Admin hanya mengelola akun; Owner & Karyawan memakai menu operasional.
        Dim menuOperasional As Boolean = Not isAdmin

        btnBeranda.Visible = menuOperasional
        btnMenuPesanan.Visible = menuOperasional
        btnPembayaran.Visible = menuOperasional

        ' Hanya Owner
        btnDataProduk.Visible = isOwner
        btnLaporan.Visible = isOwner

        ' Hanya Admin (tambahkan "OrElse isOwner" bila Owner juga boleh)
        btnPengaturanAkun.Visible = isAdmin

        If isAdmin Then
            ' Admin langsung masuk ke Pengaturan Akun (Beranda tidak dimuat).
            TampilkanHalaman(New UcPengaturanAkun(), "Pengaturan Akun", btnPengaturanAkun)
            AturPosisiMenu()
            btnPengaturanAkun.Top = btnBeranda.Top   ' rapatkan ke atas
        Else
            ' Halaman awal Owner & Karyawan: Beranda
            TampilkanHalaman(Nothing, "Beranda", btnBeranda)
            AturPosisiMenu()
        End If
    End Sub

    Private Sub RapikanBeranda(sender As Object, e As EventArgs)
        If pnlBeranda Is Nothing Then Return
        Dim lebar As Integer = Math.Max(400, pnlBeranda.ClientSize.Width - 48)
        For Each p In New Panel() {pnlPesananMendatang, pnlRingkasanPenjualan, pnlProdukTerlaris}
            p.Left = 24
            p.Width = lebar
        Next
    End Sub

    Private Sub AktifkanDoubleBuffer(kontrol As Control)
        GetType(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance Or System.Reflection.BindingFlags.NonPublic).
            SetValue(kontrol, True, Nothing)
    End Sub

    ' halaman = Nothing berarti tampilkan Beranda
    Private Sub TampilkanHalaman(halaman As UserControl, judul As String, tombol As Button)
        pnlContent.SuspendLayout()

        If halamanAktif IsNot Nothing Then
            pnlContent.Controls.Remove(halamanAktif)
            halamanAktif.Dispose()
            halamanAktif = Nothing
        End If

        If halaman Is Nothing Then
            MuatBeranda()
            pnlBeranda.Visible = True
        Else
            pnlBeranda.Visible = False
            halaman.Dock = DockStyle.Fill
            pnlContent.Controls.Add(halaman)
            halaman.BringToFront()
            halamanAktif = halaman
        End If

        lblJudulHalaman.Text = judul

        For Each b In daftarTombol
            Dim isSub As Boolean = (b Is btnTambahPesanan OrElse b Is btnDataPesanan OrElse b Is btnCustomPesanan)
            Dim dasar As Color = If(isSub, warnaSubMenu, warnaNormal)
            b.BackColor = If(b Is tombol, warnaAktif, dasar)
        Next

        pnlContent.ResumeLayout()
    End Sub


    ' ============================================================
    '  BERANDA: DATA DIBACA LANGSUNG DARI REPOSITORY MARIADB
    ' ============================================================
    Private dtDashboardPesanan As DataTable
    Private dataGrafik As New List(Of KeyValuePair(Of String, Decimal))

    Private Sub MuatBeranda()
        Try
            dtDashboardPesanan = PesananRepository.AmbilRingkasanPesanan()
        Catch ex As Exception
            MessageBox.Show("Dashboard gagal mengambil data dari MariaDB:" & vbCrLf & ex.Message,
                            "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        Dim hariIni As Date = Date.Today
        Dim besok As Date = hariIni.AddDays(1)
        Dim aktif As List(Of DataRow) = dtDashboardPesanan.Rows.Cast(Of DataRow)().
            Where(Function(r) r("Status").ToString() <> "Dibatalkan").ToList()

        ' ----- kartu ringkasan -----
        lblAngkaPesananHariIni.Text = aktif.Where(Function(r) CDate(r("TanggalPesan")).Date = hariIni).Count().ToString()
        lblAngkaPesananBesok.Text = aktif.Where(Function(r) CDate(r("TanggalAmbil")).Date = besok).Count().ToString()
        lblAngkaBelumSelesai.Text = aktif.Where(Function(r) PesananRepository.BelumSelesai(r("Status").ToString())).Count().ToString()
        lblAngkaBelumLunas.Text = aktif.Where(Function(r) Convert.ToDecimal(r("SisaTagihan")) > 0D).Count().ToString()

        ' ----- pesanan mendatang -----
        dgvPesananMendatang.Rows.Clear()
        Dim mendatang As List(Of DataRow) = aktif.
            Where(Function(r) PesananRepository.BelumSelesai(r("Status").ToString()) AndAlso CDate(r("TanggalAmbil")).Date >= hariIni).
            OrderBy(Function(r) CDate(r("TanggalAmbil")).Date).
            ThenBy(Function(r) r("JamAmbil").ToString()).
            Take(10).ToList()

        For Each r As DataRow In mendatang
            dgvPesananMendatang.Rows.Add(
                r("NomorPesanan").ToString(), r("NamaPelanggan").ToString(), r("Produk").ToString(),
                Convert.ToInt32(r("Jumlah")), CDate(r("TanggalAmbil")).ToString("dd/MM/yyyy"),
                r("JamAmbil").ToString(), r("Status").ToString())
        Next
        dgvPesananMendatang.Visible = mendatang.Count > 0
        lblBelumAdaPesanan.Visible = mendatang.Count = 0
        dgvPesananMendatang.ClearSelection()

        ' ----- produk terlaris dari detail pesanan reguler -----
        Try
            Dim terlaris As DataTable = PesananRepository.AmbilProdukTerlaris()
            dgvProdukTerlaris.Rows.Clear()
            For i As Integer = 0 To terlaris.Rows.Count - 1
                dgvProdukTerlaris.Rows.Add(i + 1, terlaris.Rows(i)("NamaProduk").ToString(),
                                           Convert.ToInt32(terlaris.Rows(i)("Qty")))
            Next
            dgvProdukTerlaris.Visible = terlaris.Rows.Count > 0
            lblBelumAdaProduk.Visible = terlaris.Rows.Count = 0
            dgvProdukTerlaris.ClearSelection()
        Catch ex As Exception
            MessageBox.Show("Data produk terlaris gagal dimuat:" & vbCrLf & ex.Message,
                            "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

        PerbaruiPenjualan()
    End Sub

    ' warna status pada tabel pesanan mendatang
    Private Sub dgvPesananMendatang_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvPesananMendatang.CellFormatting
        If e.RowIndex < 0 OrElse e.ColumnIndex <> StatusPesanan.Index OrElse e.Value Is Nothing Then Return
        Select Case e.Value.ToString()
            Case "Siap Diambil"
                e.CellStyle.BackColor = Tema.LatarSukses
                e.CellStyle.ForeColor = Tema.Sukses
            Case Else
                e.CellStyle.BackColor = Tema.LatarPeringatan
                e.CellStyle.ForeColor = Tema.CoklatAksen
        End Select
        e.CellStyle.SelectionBackColor = e.CellStyle.BackColor
        e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor
    End Sub

    ' ============================================================
    '  RINGKASAN & GRAFIK PENJUALAN
    ' ============================================================
    Private Sub cmbPeriodePenjualan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPeriodePenjualan.SelectedIndexChanged
        PerbaruiPenjualan()
    End Sub

    Private Sub PerbaruiPenjualan()
        Dim periode As String = If(cmbPeriodePenjualan.SelectedItem Is Nothing, "Bulan Ini", cmbPeriodePenjualan.SelectedItem.ToString())
        Try
            dataGrafik = HitungGrafik(periode)
            lblNominalPenjualan.Text = Tema.Rupiah(dataGrafik.Sum(Function(k) k.Value))
            lblPeriodePenjualan.Text = "Akumulasi penjualan " & periode.ToLower()
        Catch ex As Exception
            dataGrafik = New List(Of KeyValuePair(Of String, Decimal))()
            lblNominalPenjualan.Text = Tema.Rupiah(0D)
            lblPeriodePenjualan.Text = "Data penjualan tidak dapat dimuat"
        End Try
        pnlGrafikPenjualan.Invalidate()
    End Sub

    Private Function Jumlahkan(dari As Date, sampai As Date, Optional jenis As String = "") As Decimal
        Return PesananRepository.HitungPenjualan(dari, sampai, jenis)
    End Function

    Private Function HitungGrafik(periode As String) As List(Of KeyValuePair(Of String, Decimal))
        Dim hasil As New List(Of KeyValuePair(Of String, Decimal))
        Dim h As Date = Date.Today
        Select Case periode
            Case "Hari Ini"
                hasil.Add(New KeyValuePair(Of String, Decimal)("Reguler", Jumlahkan(h, h, "Reguler")))
                hasil.Add(New KeyValuePair(Of String, Decimal)("Custom", Jumlahkan(h, h, "Custom")))
            Case "Minggu Ini"
                Dim senin As Date = h.AddDays(-((CInt(h.DayOfWeek) + 6) Mod 7))
                Dim nama As String() = {"Sen", "Sel", "Rab", "Kam", "Jum", "Sab", "Min"}
                For i As Integer = 0 To 6
                    hasil.Add(New KeyValuePair(Of String, Decimal)(nama(i), Jumlahkan(senin.AddDays(i), senin.AddDays(i))))
                Next
            Case "Bulan Ini", "Bulan Lalu"
                Dim awal As New Date(h.Year, h.Month, 1)
                If periode = "Bulan Lalu" Then awal = awal.AddMonths(-1)
                Dim akhir As Date = awal.AddMonths(1).AddDays(-1)
                hasil.Add(New KeyValuePair(Of String, Decimal)("Mgg 1", Jumlahkan(awal, awal.AddDays(6))))
                hasil.Add(New KeyValuePair(Of String, Decimal)("Mgg 2", Jumlahkan(awal.AddDays(7), awal.AddDays(13))))
                hasil.Add(New KeyValuePair(Of String, Decimal)("Mgg 3", Jumlahkan(awal.AddDays(14), awal.AddDays(20))))
                hasil.Add(New KeyValuePair(Of String, Decimal)("Mgg 4", Jumlahkan(awal.AddDays(21), akhir)))
            Case "Tahun Ini"
                Dim bulan As String() = {"Jan", "Feb", "Mar", "Apr", "Mei", "Jun", "Jul", "Agu", "Sep", "Okt", "Nov", "Des"}
                For i As Integer = 1 To 12
                    Dim awal As New Date(h.Year, i, 1)
                    hasil.Add(New KeyValuePair(Of String, Decimal)(bulan(i - 1), Jumlahkan(awal, awal.AddMonths(1).AddDays(-1))))
                Next
        End Select
        Return hasil
    End Function

    Private Function FormatSingkat(nilai As Decimal) As String
        Dim id As CultureInfo = CultureInfo.GetCultureInfo("id-ID")
        If nilai >= 1000000D Then Return (nilai / 1000000D).ToString("0.#", id) & " jt"
        If nilai >= 1000D Then Return (nilai / 1000D).ToString("0", id) & " rb"
        Return nilai.ToString("0", id)
    End Function

    Private Sub pnlGrafikPenjualan_Paint(sender As Object, e As PaintEventArgs) Handles pnlGrafikPenjualan.Paint
        Dim g As Graphics = e.Graphics
        Dim skala As Single = pnlGrafikPenjualan.DeviceDpi / 96.0F
        Dim atas As Integer = lblKeteranganGrafik.Bottom + CInt(34 * skala)
        Dim area As New Rectangle(CInt(24 * skala), atas,
                                  pnlGrafikPenjualan.ClientSize.Width - CInt(48 * skala),
                                  pnlGrafikPenjualan.ClientSize.Height - atas - CInt(32 * skala))
        If area.Height < 30 OrElse area.Width < 60 Then Return

        Using fon As New Font("Segoe UI", 9.0F)
            Dim maks As Decimal = If(dataGrafik.Count = 0, 0D, dataGrafik.Max(Function(k) k.Value))
            If maks <= 0D Then
                TextRenderer.DrawText(g, "Belum ada data penjualan pada periode ini.", fon, area, Tema.TeksRedup,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                Return
            End If

            Using garis As New Pen(Tema.Pasir, 1.0F)
                g.DrawLine(garis, area.Left, area.Bottom, area.Right, area.Bottom)
            End Using

            Dim slot As Single = area.Width / CSng(dataGrafik.Count)
            Dim lebarBatang As Single = Math.Min(64.0F * skala, slot * 0.55F)
            Dim tinggiMaks As Single = area.Height - 24.0F * skala

            Using kuas As New SolidBrush(Tema.CoklatAksen)
                For i As Integer = 0 To dataGrafik.Count - 1
                    Dim nilai As Decimal = dataGrafik(i).Value
                    Dim tinggi As Single = CSng(nilai / maks) * tinggiMaks
                    Dim x As Single = area.Left + i * slot + (slot - lebarBatang) / 2.0F
                    Dim y As Single = area.Bottom - tinggi

                    If nilai > 0D Then
                        g.FillRectangle(kuas, x, y, lebarBatang, tinggi)
                        TextRenderer.DrawText(g, FormatSingkat(nilai), fon,
                            New Rectangle(CInt(x - 24 * skala), CInt(y - 22 * skala), CInt(lebarBatang + 48 * skala), CInt(20 * skala)),
                            Tema.CoklatTua, TextFormatFlags.HorizontalCenter Or TextFormatFlags.Bottom)
                    End If
                    TextRenderer.DrawText(g, dataGrafik(i).Key, fon,
                        New Rectangle(CInt(area.Left + i * slot), area.Bottom + CInt(5 * skala), CInt(slot), CInt(22 * skala)),
                        Tema.TeksRedup, TextFormatFlags.HorizontalCenter Or TextFormatFlags.Top)
                Next
            End Using
        End Using
    End Sub

    ' ===== Klik tombol sidebar =====
    Private Sub btnBeranda_Click(sender As Object, e As EventArgs) Handles btnBeranda.Click
        TampilkanHalaman(Nothing, "Beranda", btnBeranda)
    End Sub

    Private Sub btnTambahPesanan_Click(sender As Object, e As EventArgs) Handles btnTambahPesanan.Click
        TampilkanHalaman(New UcTambahPesanan(), "Tambah Pesanan", btnTambahPesanan)
    End Sub

    Private Sub btnDataPesanan_Click(sender As Object, e As EventArgs) Handles btnDataPesanan.Click
        TampilkanHalaman(New UcDataPesanan(), "Data Pesanan", btnDataPesanan)
    End Sub

    Private Sub btnCustomPesanan_Click(sender As Object, e As EventArgs) Handles btnCustomPesanan.Click
        TampilkanHalaman(New UcCustomPesanan(), "Custom Pesanan", btnCustomPesanan)
    End Sub

    Private Sub btnDataProduk_Click(sender As Object, e As EventArgs) Handles btnDataProduk.Click
        TampilkanHalaman(New UcManajemenProduk(), "Manajemen Produk", btnDataProduk)
    End Sub

    Private Sub btnPembayaran_Click(sender As Object, e As EventArgs) Handles btnPembayaran.Click
        TampilkanHalaman(New UcPelunasan(), "Pelunasan", btnPembayaran)
    End Sub

    Private Sub btnLaporan_Click(sender As Object, e As EventArgs) Handles btnLaporan.Click
        TampilkanHalaman(New UcLaporanPenjualan(), "Laporan Penjualan", btnLaporan)
    End Sub
    Private Sub btnPengaturanAkun_Click(sender As Object, e As EventArgs) Handles btnPengaturanAkun.Click
        TampilkanHalaman(New UcPengaturanAkun(), "Pengaturan Akun", btnPengaturanAkun)
    End Sub
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If MessageBox.Show("Yakin ingin logout?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

        ' 1. Reset session
        UserSession.CurrentUserId = 0
        UserSession.CurrentNama = ""
        UserSession.CurrentRole = ""

        ' 2. Kembali ke layar pilih peran
        FormPilihPeran.TampilUlang()

        ' 3. Hancurkan FormMain tanpa memicu FormClosed (Application.Exit)
        Me.Dispose()
    End Sub

    Private Sub FormMain_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub
    Private Sub pnlHeader_Paint(sender As Object, e As PaintEventArgs) Handles pnlHeader.Paint

    End Sub

    Private Sub btnMenuPesanan_Click(sender As Object, e As EventArgs) Handles btnMenuPesanan.Click
        subPesananTerbuka = Not subPesananTerbuka
        AturPosisiMenu()
    End Sub

    Private Sub AturPosisiMenu()
        Dim jarak As Integer = btnBeranda.Height + CInt(btnBeranda.Height * 0.13)
        Dim y As Integer = btnMenuPesanan.Top + jarak

        btnMenuPesanan.Text = If(subPesananTerbuka, "Pesanan   ▲", "Pesanan   ▼")

        For Each subBtn As Button In New Button() {btnTambahPesanan, btnDataPesanan, btnCustomPesanan}
            subBtn.Visible = subPesananTerbuka
            If subPesananTerbuka Then
                subBtn.Top = y
                y += subBtn.Height + 4
            End If
        Next

        If subPesananTerbuka Then y += 4

        ' Susun menu bawah HANYA yang Visible = True agar Pelunasan otomatis rapat
        For Each menuBawah As Button In New Button() {btnDataProduk, btnPembayaran, btnLaporan, btnPengaturanAkun}
            If menuBawah.Visible Then
                menuBawah.Top = y
                y += jarak
            End If
        Next
    End Sub

    Private Sub lblRingkasanAktivitas_Click(sender As Object, e As EventArgs) Handles lblRingkasanAktivitas.Click

    End Sub

    Private Sub pnlPesananHariIni_Paint(sender As Object, e As PaintEventArgs) Handles pnlPesananHariIni.Paint

    End Sub
End Class