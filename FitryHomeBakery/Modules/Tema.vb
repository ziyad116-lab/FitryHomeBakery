Imports System.Drawing
Imports System.Globalization

Public Module Tema

    ' ----- aksen utama -----
    Public ReadOnly Aksen As Color = Color.FromArgb(197, 139, 104)       ' #C58B68
    Public ReadOnly TombolUtama As Color = Aksen
    Public ReadOnly TombolHover As Color = Color.FromArgb(174, 119, 88)  ' #AE7758
    Public ReadOnly TombolTekan As Color = Color.FromArgb(233, 216, 204) ' #E9D8CC
    Public ReadOnly CoklatAksen As Color = Aksen

    ' ----- warna tombol berdasarkan fungsi -----
    Public ReadOnly TombolSimpan As Color = Color.FromArgb(102, 134, 107)       ' #66866B
    Public ReadOnly TombolSimpanHover As Color = Color.FromArgb(85, 116, 90)    ' #55745A
    Public ReadOnly TombolSimpanTekan As Color = Color.FromArgb(220, 232, 220)  ' #DCE8DC

    Public ReadOnly TombolBatal As Color = Color.FromArgb(185, 111, 104)        ' #B96F68
    Public ReadOnly TombolBatalHover As Color = Color.FromArgb(164, 94, 88)     ' #A45E58
    Public ReadOnly TombolBatalTekan As Color = Color.FromArgb(240, 222, 219)   ' #F0DEDB

    ' ----- teks -----
    Public ReadOnly CoklatTua As Color = Color.FromArgb(81, 70, 62)       ' #51463E
    Public ReadOnly CoklatSedang As Color = Color.FromArgb(122, 104, 92) ' #7A685C
    Public ReadOnly TeksUtama As Color = Color.FromArgb(81, 70, 62)      ' #51463E
    Public ReadOnly TeksRedup As Color = Color.FromArgb(130, 119, 110)   ' #82776E
    Public ReadOnly TeksTerang As Color = Color.FromArgb(255, 252, 248)  ' #FFFCF8
    Public ReadOnly TeksBannerTerang As Color = Color.FromArgb(81, 70, 62)

    ' ----- latar -----
    Public ReadOnly Krem As Color = Color.FromArgb(247, 243, 237)        ' #F7F3ED
    Public ReadOnly Kartu As Color = Color.FromArgb(255, 252, 248)       ' #FFFCF8
    Public ReadOnly LatarSidebar As Color = Color.FromArgb(233, 222, 209) ' #E9DED1
    Public ReadOnly LatarSubMenu As Color = Color.FromArgb(241, 233, 225) ' #F1E9E1
    Public ReadOnly SubMenu As Color = LatarSubMenu
    Public ReadOnly CoklatHover As Color = Color.FromArgb(243, 229, 217) ' #F3E5D9
    Public ReadOnly Pasir As Color = Color.FromArgb(226, 215, 204)       ' #E2D7CC

    Public ReadOnly LatarTabelHeader As Color = Kartu
    Public ReadOnly TeksTabelHeader As Color = Color.FromArgb(118, 104, 95)
    Public ReadOnly GarisTabel As Color = Color.FromArgb(222, 213, 202)

    Private ReadOnly FontHeaderTabel As New Font("Segoe UI", 9.0F, FontStyle.Bold)

    ' ----- status -----
    Public ReadOnly Bahaya As Color = Color.FromArgb(164, 94, 88)
    Public ReadOnly Peringatan As Color = Color.FromArgb(168, 121, 69)
    Public ReadOnly Sukses As Color = Color.FromArgb(85, 116, 90)

    Public ReadOnly LatarSukses As Color = Color.FromArgb(229, 238, 229)
    Public ReadOnly LatarPeringatan As Color = Color.FromArgb(246, 236, 220)
    Public ReadOnly LatarBahaya As Color = Color.FromArgb(243, 228, 225)

    ''' <summary>Format rupiah seragam, contoh: Rp1.250.000</summary>
    Public Function Rupiah(nilai As Decimal) As String
        Return "Rp" & nilai.ToString("N0", New CultureInfo("id-ID"))
    End Function

    ' ============================================================
    '  PENERAPAN OTOMATIS
    '  Designer masih menyimpan warna lama (coklat gelap). Terapkan()
    '  menggantinya dengan palet di atas dan memilih warna teks yang
    '  kontras. Halaman yang dibuat belakangan ikut diwarnai otomatis.
    ' ============================================================
    Private Function K(r As Integer, g As Integer, b As Integer) As Integer
        Return Color.FromArgb(r, g, b).ToArgb()
    End Function

    Private Sub Isi(d As Dictionary(Of Integer, Color), kunci As Integer, nilai As Color)
        d(kunci) = nilai
    End Sub

    Private Sub IsiBersama(d As Dictionary(Of Integer, Color))
        Isi(d, K(233, 222, 211), LatarSidebar)
        Isi(d, K(248, 244, 238), Krem)
        Isi(d, K(117, 107, 101), TeksRedup)
        Isi(d, K(238, 228, 220), TeksBannerTerang)
        Isi(d, K(184, 111, 82), Aksen)
        Isi(d, K(176, 58, 46), Bahaya)
        Isi(d, K(180, 110, 0), Peringatan)
        Isi(d, K(6, 95, 70), Sukses)
        Isi(d, K(209, 250, 229), LatarSukses)
        Isi(d, K(255, 228, 214), LatarPeringatan)
        Isi(d, K(255, 224, 224), LatarBahaya)
    End Sub

    Private Function BuatPetaLatar() As Dictionary(Of Integer, Color)
        Dim d As New Dictionary(Of Integer, Color)
        IsiBersama(d)
        Isi(d, K(73, 51, 43), LatarSidebar)       ' sidebar, header, banner, kepala tabel lama
        Isi(d, K(121, 85, 72), TombolUtama)       ' menu aktif / tombol utama lama
        Isi(d, K(96, 68, 58), CoklatHover)
        Isi(d, K(58, 40, 34), LatarSubMenu)
        Isi(d, CoklatTua.ToArgb(), LatarSidebar)  ' bila kode memakai Tema.CoklatTua sebagai latar
        Isi(d, CoklatSedang.ToArgb(), TombolUtama)
        Return d
    End Function

    Private Function BuatPetaTeks() As Dictionary(Of Integer, Color)
        Dim d As New Dictionary(Of Integer, Color)
        IsiBersama(d)
        Isi(d, K(73, 51, 43), CoklatTua)
        Isi(d, K(121, 85, 72), CoklatSedang)
        Return d
    End Function

    Private ReadOnly petaLatar As Dictionary(Of Integer, Color) = BuatPetaLatar()
    Private ReadOnly petaTeks As Dictionary(Of Integer, Color) = BuatPetaTeks()

    Private Function Lin(v As Integer) As Double
        Dim s As Double = v / 255.0
        Return If(s <= 0.03928, s / 12.92, Math.Pow((s + 0.055) / 1.055, 2.4))
    End Function

    Private Function Cahaya(c As Color) As Double
        Return 0.2126 * Lin(c.R) + 0.7152 * Lin(c.G) + 0.0722 * Lin(c.B)
    End Function

    Private Function Kontras(a As Color, b As Color) As Double
        Dim la As Double = Cahaya(a)
        Dim lb As Double = Cahaya(b)
        Return (Math.Max(la, lb) + 0.05) / (Math.Min(la, lb) + 0.05)
    End Function

    ' teks terang atau gelap, mana yang lebih kontras di atas latar tertentu
    Private Function Terbaik(latar As Color) As Color
        Return If(Kontras(TeksTerang, latar) > Kontras(TeksUtama, latar), TeksTerang, TeksUtama)
    End Function

    Private Function GantiLatar(c As Color) As Color
        If c.IsEmpty Then Return c
        If c.ToArgb() = Color.White.ToArgb() Then Return Kartu
        Dim baru As Color
        If petaLatar.TryGetValue(c.ToArgb(), baru) Then Return baru
        Return c
    End Function

    Private Function PerbaikiTeks(fore As Color, latar As Color) As Color
        If fore.IsEmpty Then Return fore
        Dim hasil As Color = fore
        Dim baru As Color
        If hasil.ToArgb() = Color.White.ToArgb() Then
            hasil = TeksTerang
        ElseIf hasil.ToArgb() = Color.Black.ToArgb() Then
            hasil = TeksUtama
        ElseIf petaTeks.TryGetValue(hasil.ToArgb(), baru) Then
            hasil = baru
        End If
        If Kontras(hasil, latar) < 3.0 Then hasil = Terbaik(latar)
        Return hasil
    End Function

    Private Function LatarEfektif(c As Control) As Color
        Dim p As Control = c
        Do While p IsNot Nothing
            If p.BackColor.A = 255 Then Return p.BackColor
            p = p.Parent
        Loop
        Return Krem
    End Function

    Private Function EhNetral(c As Color) As Boolean
        Dim k As Integer = c.ToArgb()
        Return k = TeksUtama.ToArgb() OrElse k = TeksTerang.ToArgb() OrElse
               k = Color.White.ToArgb() OrElse k = Color.Black.ToArgb()
    End Function

    Private Function LatarTema(c As Color) As Boolean
        Dim k As Integer = c.ToArgb()
        Return k = TombolUtama.ToArgb() OrElse k = LatarSidebar.ToArgb() OrElse
               k = LatarSubMenu.ToArgb() OrElse k = Pasir.ToArgb() OrElse
               k = Kartu.ToArgb() OrElse k = Krem.ToArgb()
    End Function

    Private Sub AturWarnaTombolAksi(b As Button)

        Dim nama As String = b.Name.ToLowerInvariant()

        Dim warna As Color
        Dim hover As Color
        Dim tekan As Color
        Dim cocok As Boolean = True

        If nama.Contains("simpan") OrElse
       nama.Contains("save") OrElse
       nama.Contains("tambah") OrElse
       nama.Contains("konfirmasi") Then

            warna = TombolSimpan
            hover = TombolSimpanHover
            tekan = TombolSimpanTekan

        ElseIf nama.Contains("batal") OrElse
           nama.Contains("cancel") OrElse
           nama.Contains("hapus") OrElse
           nama.Contains("delete") Then

            warna = TombolBatal
            hover = TombolBatalHover
            tekan = TombolBatalTekan

        Else
            cocok = False
        End If

        If Not cocok Then Return

        b.UseVisualStyleBackColor = False
        b.FlatStyle = FlatStyle.Flat
        b.FlatAppearance.BorderSize = 0

        b.BackColor = warna
        b.ForeColor = TeksTerang

        b.FlatAppearance.MouseOverBackColor = hover
        b.FlatAppearance.MouseDownBackColor = tekan

    End Sub
    ''' <summary>
    ''' Panggil sekali di awal FormMain_Load:  Tema.Terapkan(Me)
    ''' </summary>
    Public Sub Terapkan(akar As Control)
        TerapkanKe(akar)
        PasangPemantau(akar)
    End Sub

    Private Sub PasangPemantau(wadah As Control)
        RemoveHandler wadah.ControlAdded, AddressOf KontrolDitambah
        AddHandler wadah.ControlAdded, AddressOf KontrolDitambah
        For Each anak As Control In wadah.Controls
            PasangPemantau(anak)
        Next
    End Sub

    Private Sub KontrolDitambah(sender As Object, e As ControlEventArgs)
        TerapkanKe(e.Control)
        PasangPemantau(e.Control)
    End Sub

    ' Tombol: teks otomatis berganti terang/gelap saat latarnya berubah
    ' (mis. menu sidebar yang menjadi aktif berlatar oranye).
    Private Sub SesuaikanTombol(b As Button)
        Dim bg As Color = b.BackColor
        If bg.A <> 255 Then Return
        If EhNetral(b.ForeColor) Then
            Dim t As Color = Terbaik(bg)
            If t <> b.ForeColor Then b.ForeColor = t
        End If
        If LatarTema(bg) Then
            Dim aksen As Boolean = (bg.ToArgb() = TombolUtama.ToArgb())
            b.FlatAppearance.MouseOverBackColor = If(aksen, TombolHover, CoklatHover)
            ' tanpa ini, Windows menggelapkan latar tombol saat diklik (oranye jadi kecoklatan)
            b.FlatAppearance.MouseDownBackColor = If(aksen, TombolHover, TombolTekan)
        End If
    End Sub

    ' ----- header: judul halaman rata tengah vertikal, sejajar tepi kartu -----
    Private Function CariAnak(induk As Control, nama As String) As Control
        For Each a As Control In induk.Controls
            If a.Name = nama Then Return a
        Next
        Return Nothing
    End Function

    Private Sub SiapkanHeader(p As Control)
        RemoveHandler p.SizeChanged, AddressOf HeaderBerubah
        AddHandler p.SizeChanged, AddressOf HeaderBerubah
        HeaderBerubah(p, EventArgs.Empty)
    End Sub

    Private Sub HeaderBerubah(sender As Object, e As EventArgs)
        Dim p As Control = DirectCast(sender, Control)
        Dim lbl As Control = CariAnak(p, "lblJudulHalaman")
        If lbl Is Nothing Then Return
        Dim s As Single = p.DeviceDpi / 96.0F
        lbl.Left = CInt(24 * s)
        lbl.Top = Math.Max(0, (p.Height - lbl.Height) \ 2)
    End Sub

    ' ----- keterangan Beranda: dibuat sama seperti keterangan di halaman lain -----
    ' (teks abu di atas latar halaman, tanpa blok warna)
    Private Sub SiapkanBanner(p As Control)
        p.BackColor = Krem
        Dim lbl As Control = CariAnak(p, "lblDeskripsiDashboard")
        If lbl IsNot Nothing Then
            lbl.BackColor = Color.Transparent
            lbl.ForeColor = TeksRedup
        End If
    End Sub

    ' Pemantau "hidup": setiap kali ada kode yang mengubah warna sebuah kontrol
    ' (mis. mengisi warna lama dari kode, bukan dari Designer), warnanya langsung
    ' dikoreksi lagi, sehingga tidak ada kedipan warna coklat.
    Private Function TeksDikecualikan(c As Control) As Boolean
        Return c.Name = "lblNamaUsaha" OrElse c.Name = "lblDeskripsiDashboard"
    End Function

    Private Sub LatarBerubah(sender As Object, e As EventArgs)
        Dim c As Control = DirectCast(sender, Control)
        Dim lat As Color = GantiLatar(c.BackColor)
        If lat <> c.BackColor Then c.BackColor = lat
        If TypeOf c Is Button Then SesuaikanTombol(DirectCast(c, Button))
    End Sub

    Private Sub TeksBerubah(sender As Object, e As EventArgs)
        Dim c As Control = DirectCast(sender, Control)
        If TeksDikecualikan(c) Then Return
        Dim tek As Color = PerbaikiTeks(c.ForeColor, LatarEfektif(c))
        If tek <> c.ForeColor Then c.ForeColor = tek
    End Sub

    Private Sub TerapkanKe(c As Control)
        Dim lat As Color = GantiLatar(c.BackColor)
        If lat <> c.BackColor Then c.BackColor = lat

        ' penegasan peran tertentu (bisa juga diatur langsung di Designer)
        Select Case c.Name
            Case "pnlHeader"
                c.BackColor = Krem        ' judul halaman menyatu dengan latar
                SiapkanHeader(c)
            Case "pnlBannerBeranda"
                SiapkanBanner(c)          ' keterangan Beranda = gaya halaman lain
        End Select

        Dim tek As Color = PerbaikiTeks(c.ForeColor, LatarEfektif(c))
        If tek <> c.ForeColor Then c.ForeColor = tek
        Select Case c.Name
            Case "lblNamaUsaha" : c.ForeColor = TombolUtama
            Case "lblDeskripsiDashboard" : c.ForeColor = TeksRedup
        End Select

        RemoveHandler c.BackColorChanged, AddressOf LatarBerubah
        AddHandler c.BackColorChanged, AddressOf LatarBerubah
        RemoveHandler c.ForeColorChanged, AddressOf TeksBerubah
        AddHandler c.ForeColorChanged, AddressOf TeksBerubah

        If TypeOf c Is Button Then
            Dim b As Button = DirectCast(c, Button)
            b.FlatAppearance.MouseOverBackColor = GantiLatar(b.FlatAppearance.MouseOverBackColor)
            b.FlatAppearance.MouseDownBackColor = GantiLatar(b.FlatAppearance.MouseDownBackColor)
            Dim bc As Color = GantiLatar(b.FlatAppearance.BorderColor)
            If bc <> b.FlatAppearance.BorderColor Then b.FlatAppearance.BorderColor = bc
            Dim cc As Color = GantiLatar(b.FlatAppearance.CheckedBackColor)
            If cc <> b.FlatAppearance.CheckedBackColor Then b.FlatAppearance.CheckedBackColor = cc
            SesuaikanTombol(b)
            AturWarnaTombolAksi(b)
        ElseIf TypeOf c Is DataGridView Then
            TerapkanGrid(DirectCast(c, DataGridView))
            Return
        End If

        For Each anak As Control In c.Controls
            TerapkanKe(anak)
        Next
    End Sub

    Private Sub TerapkanGaya(s As DataGridViewCellStyle, dasar As Color)
        If s Is Nothing Then Return
        Dim lat As Color = GantiLatar(s.BackColor)
        If lat <> s.BackColor Then s.BackColor = lat
        Dim bg As Color = If(s.BackColor.IsEmpty, dasar, s.BackColor)

        Dim tek As Color = PerbaikiTeks(s.ForeColor, bg)
        If tek <> s.ForeColor Then s.ForeColor = tek

        Dim selLat As Color = GantiLatar(s.SelectionBackColor)
        If selLat <> s.SelectionBackColor Then s.SelectionBackColor = selLat
        Dim sbg As Color = If(s.SelectionBackColor.IsEmpty, bg, s.SelectionBackColor)

        Dim selTek As Color = PerbaikiTeks(s.SelectionForeColor, sbg)
        If selTek <> s.SelectionForeColor Then s.SelectionForeColor = selTek
    End Sub

    ' judul kolom mengikuti perataan isinya (angka rata kanan, judulnya ikut rata kanan)
    Private Sub SelaraskanHeader(g As DataGridView)
        For Each kol As DataGridViewColumn In g.Columns
            Dim a As DataGridViewContentAlignment = kol.DefaultCellStyle.Alignment
            If a <> DataGridViewContentAlignment.NotSet Then kol.HeaderCell.Style.Alignment = a
        Next
    End Sub

    Private Sub GridTerikat(sender As Object, e As DataGridViewBindingCompleteEventArgs)
        SelaraskanHeader(DirectCast(sender, DataGridView))
    End Sub

    Private Sub GambarGarisHeader(sender As Object, e As PaintEventArgs)
        Dim g As DataGridView = DirectCast(sender, DataGridView)
        If Not g.ColumnHeadersVisible Then Return
        Dim y As Integer = g.ColumnHeadersHeight - 1
        Using pena As New Pen(GarisTabel)
            e.Graphics.DrawLine(pena, 0, y, g.ClientSize.Width, y)
        End Using
    End Sub

    Private Sub TerapkanGrid(g As DataGridView)
        g.BackgroundColor = GantiLatar(g.BackgroundColor)
        g.GridColor = GantiLatar(g.GridColor)
        TerapkanGaya(g.DefaultCellStyle, g.BackgroundColor)
        TerapkanGaya(g.AlternatingRowsDefaultCellStyle, g.BackgroundColor)
        TerapkanGaya(g.RowsDefaultCellStyle, g.BackgroundColor)
        TerapkanGaya(g.RowHeadersDefaultCellStyle, g.BackgroundColor)
        TerapkanGaya(g.ColumnHeadersDefaultCellStyle, g.BackgroundColor)
        ' kepala tabel: putih bersih, teks abu kecil, garis tipis di bawahnya (seperti referensi)
        g.EnableHeadersVisualStyles = False
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        With g.ColumnHeadersDefaultCellStyle
            .BackColor = LatarTabelHeader
            .ForeColor = TeksTabelHeader
            .SelectionBackColor = LatarTabelHeader
            .SelectionForeColor = TeksTabelHeader
            .Font = FontHeaderTabel
        End With
        ' baris terpilih: tint oranye lembut, bukan abu-abu
        g.DefaultCellStyle.SelectionBackColor = CoklatHover
        g.DefaultCellStyle.SelectionForeColor = TeksUtama
        RemoveHandler g.Paint, AddressOf GambarGarisHeader
        AddHandler g.Paint, AddressOf GambarGarisHeader
        RemoveHandler g.DataBindingComplete, AddressOf GridTerikat
        AddHandler g.DataBindingComplete, AddressOf GridTerikat
        SelaraskanHeader(g)
        For Each kol As DataGridViewColumn In g.Columns
            If kol.HasDefaultCellStyle Then TerapkanGaya(kol.DefaultCellStyle, g.BackgroundColor)
        Next
    End Sub

    ' ============================================================
    '  TITLE BAR WINDOWS (Windows 11)
    '  Panggil sekali di FormMain_Load:  Tema.TerapkanJudul(Me)
    ' ============================================================
    Private Declare Function DwmSetWindowAttribute Lib "dwmapi.dll" (hwnd As IntPtr, attr As Integer, ByRef nilai As Integer, ukuran As Integer) As Integer

    Private Function Bgr(c As Color) As Integer
        Return CInt(c.R) Or (CInt(c.G) << 8) Or (CInt(c.B) << 16)
    End Function

    Public Sub TerapkanJudul(f As Form)
        Try
            Dim latar As Integer = Bgr(LatarSidebar)
            Dim teks As Integer = Bgr(TeksUtama)
            DwmSetWindowAttribute(f.Handle, 35, latar, 4)   ' warna title bar
            DwmSetWindowAttribute(f.Handle, 36, teks, 4)    ' warna teks title bar
            DwmSetWindowAttribute(f.Handle, 34, latar, 4)   ' warna garis tepi
        Catch
            ' Windows lama: diabaikan
        End Try
    End Sub
End Module