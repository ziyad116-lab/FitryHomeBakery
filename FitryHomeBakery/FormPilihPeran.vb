Imports System.IO
Imports System.Drawing

Public Class FormPilihPeran

    Private ReadOnly _daftarKartu As New List(Of KartuPeran)
    Private _peranTerpilih As String = ""

    Private Sub FormPilihPeran_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Tema.Terapkan(Me)
        Tema.TerapkanJudul(Me)

        Me.Text = "Fitry Homebakery - Pilih Peran"
        Me.BackColor = Tema.Krem
        pnlBranding.BackColor = Tema.LatarSidebar
        pnlForm.BackColor = Tema.Krem

        SiapkanBranding()
        SiapkanTeks()

        ' Urutan kartu = urutan tampil dari atas ke bawah.
        TambahKartu("Owner", "O", "Saya Owner", "Melihat laporan dan mengelola seluruh data toko.")
        TambahKartu("Karyawan", "K", "Saya Karyawan", "Mencatat transaksi dan melayani pesanan.")
        TambahKartu("Admin", "A", "Saya Admin", "Mengelola akun pengguna dan pengaturan sistem.")

        With btnLanjutkan
            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderSize = 0
            .UseVisualStyleBackColor = False
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            .Text = "LANJUTKAN"
        End With
        PerbaruiTombol()

        RemoveHandler pnlForm.Resize, AddressOf TataLetakBerubah
        AddHandler pnlForm.Resize, AddressOf TataLetakBerubah

        RemoveHandler pnlBranding.Resize, AddressOf PosisiBrandingBerubah
        AddHandler pnlBranding.Resize, AddressOf PosisiBrandingBerubah

        AturTataLetak()

        Me.AcceptButton = btnLanjutkan

    End Sub

    ' ============================================================
    ' KARTU PERAN
    ' ============================================================
    Private Sub TambahKartu(peran As String, inisial As String, judul As String, deskripsi As String)

        Dim kartu As New KartuPeran() With {
            .Peran = peran,
            .Inisial = inisial,
            .Judul = judul,
            .Deskripsi = deskripsi,
            .BackColor = Tema.Krem
        }

        AddHandler kartu.Dipilih, AddressOf KartuDipilih
        pnlForm.Controls.Add(kartu)
        _daftarKartu.Add(kartu)

    End Sub

    Private Sub KartuDipilih(kartu As KartuPeran)

        _peranTerpilih = kartu.Peran

        For Each k As KartuPeran In _daftarKartu
            k.Terpilih = (k Is kartu)
        Next

        PerbaruiTombol()

    End Sub

    ' Tombol terlihat "mati" (pudar) sampai ada peran yang dipilih.
    Private Sub PerbaruiTombol()

        With btnLanjutkan
            If String.IsNullOrEmpty(_peranTerpilih) Then
                Dim pudar As Color = Color.FromArgb(226, 208, 194)
                .BackColor = pudar
                .ForeColor = Tema.TeksRedup
                .FlatAppearance.MouseOverBackColor = pudar
                .FlatAppearance.MouseDownBackColor = pudar
                .Cursor = Cursors.Default
            Else
                .BackColor = Tema.Aksen
                .ForeColor = Tema.TeksUtama
                .FlatAppearance.MouseOverBackColor = Tema.TombolHover
                .FlatAppearance.MouseDownBackColor = Tema.TombolTekan
                .Cursor = Cursors.Hand
            End If
        End With

    End Sub

    Private Sub btnLanjutkan_Click(sender As Object, e As EventArgs) Handles btnLanjutkan.Click

        If String.IsNullOrEmpty(_peranTerpilih) Then
            MessageBox.Show(
                "Silakan pilih peran Anda terlebih dahulu.",
                "Peringatan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )
            Exit Sub
        End If

        Dim halamanLogin As New FormLogin(_peranTerpilih)
        halamanLogin.StartPosition = FormStartPosition.Manual
        halamanLogin.Location = Me.Location

        Me.Hide()
        halamanLogin.Show()

    End Sub

    ' Dipanggil dari FormLogin ("Ganti peran") atau dari FormMain saat logout.
    Public Sub TampilUlang()

        _peranTerpilih = ""
        For Each k As KartuPeran In _daftarKartu
            k.Terpilih = False
        Next
        PerbaruiTombol()

        Me.Show()
        Me.Activate()

    End Sub

    ' ============================================================
    ' TEKS
    ' ============================================================
    Private Sub SiapkanTeks()

        With lblJudul
            .Text = "Selamat Datang"
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
            .ForeColor = Tema.CoklatTua
            .BackColor = Color.Transparent
        End With

        With lblPetunjuk
            .Text = "Pilih peran Anda untuk melanjutkan."
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
            .ForeColor = Tema.TeksRedup
            .BackColor = Color.Transparent
            .TextAlign = ContentAlignment.MiddleCenter
        End With

    End Sub

    ' ============================================================
    ' BRANDING KIRI (sama dengan FormLogin)
    ' ============================================================
    Private Sub SiapkanBranding()

        Dim lokasiLogo As String = Path.Combine(
            Application.StartupPath,
            "Resources",
            "LogoFitryHomeBakery.png"
        )

        If File.Exists(lokasiLogo) Then

            If picLogo.Image IsNot Nothing Then
                picLogo.Image.Dispose()
                picLogo.Image = Nothing
            End If

            Using gambar As Image = Image.FromFile(lokasiLogo)
                picLogo.Image = New Bitmap(gambar)
            End Using

            picLogo.Visible = True
            lblBrand.Visible = False
            AturPosisiLogo()
            picLogo.BringToFront()

        Else
            picLogo.Visible = False
            lblBrand.Visible = True

            With lblBrand
                .AutoSize = False
                .Width = Math.Max(250, pnlBranding.ClientSize.Width - 40)
                .Height = 42
                .Font = New Font("Segoe UI", 19.0F, FontStyle.Bold)
                .ForeColor = Tema.CoklatTua
                .BackColor = Color.Transparent
                .TextAlign = ContentAlignment.MiddleCenter
                .Text = "FITRY HOMEBAKERY"
            End With

            AturPosisiBranding()
        End If

    End Sub

    Private Sub AturPosisiLogo()
        If picLogo Is Nothing Then Return
        picLogo.Left = (pnlBranding.ClientSize.Width - picLogo.Width) \ 2
        picLogo.Top = (pnlBranding.ClientSize.Height - picLogo.Height) \ 2
    End Sub

    Private Sub AturPosisiBranding()
        If lblBrand.Visible Then
            lblBrand.Left = (pnlBranding.ClientSize.Width - lblBrand.Width) \ 2
            lblBrand.Top = (pnlBranding.ClientSize.Height - 82) \ 2
        End If
    End Sub

    Private Sub PosisiBrandingBerubah(sender As Object, e As EventArgs)
        AturPosisiLogo()
        AturPosisiBranding()
    End Sub

    ' ============================================================
    ' TATA LETAK
    ' ============================================================
    Private Sub AturTataLetak()

        If pnlForm Is Nothing OrElse lblJudul Is Nothing Then Return

        Dim lebarPanel As Integer = pnlForm.ClientSize.Width
        Dim tinggiPanel As Integer = pnlForm.ClientSize.Height

        Dim lebarKonten As Integer = Math.Min(360, Math.Max(260, lebarPanel - 60))
        Dim kiri As Integer = (lebarPanel - lebarKonten) \ 2
        Dim tinggiKonten As Integer = 380
        Dim atas As Integer = Math.Max(12, (tinggiPanel - tinggiKonten) \ 2)

        lblJudul.AutoSize = True
        lblJudul.Left = (lebarPanel - lblJudul.Width) \ 2
        lblJudul.Top = atas

        lblPetunjuk.Left = kiri
        lblPetunjuk.Top = atas + 52
        lblPetunjuk.Width = lebarKonten

        For i As Integer = 0 To _daftarKartu.Count - 1
            With _daftarKartu(i)
                .Left = kiri
                .Top = atas + 92 + i * 78
                .Width = lebarKonten
                .Height = 68
            End With
        Next

        btnLanjutkan.Left = kiri
        btnLanjutkan.Top = atas + 334
        btnLanjutkan.Width = lebarKonten
        btnLanjutkan.Height = 46

    End Sub

    Private Sub TataLetakBerubah(sender As Object, e As EventArgs)
        AturTataLetak()
    End Sub

    ' Form ini adalah form awal aplikasi: menutupnya (tombol X) = keluar aplikasi.
    Private Sub FormPilihPeran_FormClosed(
        sender As Object,
        e As FormClosedEventArgs
    ) Handles Me.FormClosed

        Application.Exit()

    End Sub

End Class
