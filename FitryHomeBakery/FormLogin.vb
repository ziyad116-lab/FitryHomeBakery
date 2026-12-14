Imports System.IO
Imports System.Drawing
Imports System.Runtime.InteropServices

Public Class FormLogin

    Private Const EM_SETMARGINS As Integer = &HD3
    Private Const EC_LEFTMARGIN As Integer = &H1

    <DllImport("user32.dll", CharSet:=CharSet.Auto)>
    Private Shared Function SendMessage(
        hWnd As IntPtr,
        msg As Integer,
        wParam As IntPtr,
        lParam As IntPtr
    ) As IntPtr
    End Function

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Terapkan palet warna utama aplikasi.
        Tema.Terapkan(Me)
        Tema.TerapkanJudul(Me)

        Me.Text = "Fitry Homebakery - Login"
        Me.BackColor = Tema.Krem
        pnlBranding.BackColor = Tema.LatarSidebar
        pnlForm.BackColor = Tema.Krem

        SiapkanBranding()
        SiapkanLabelLogin()

        ' Tata letak menyesuaikan ukuran panel saat form diubah ukurannya.
        RemoveHandler pnlForm.Resize, AddressOf TataLetakLoginBerubah
        AddHandler pnlForm.Resize, AddressOf TataLetakLoginBerubah

        RemoveHandler pnlBranding.Resize, AddressOf PosisiBrandingBerubah
        AddHandler pnlBranding.Resize, AddressOf PosisiBrandingBerubah

        AturTataLetakLogin()

        ' ----- Tombol Masuk -----
        With btnLogin
            .BackColor = Tema.Aksen
            .ForeColor = Tema.TeksUtama
            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderSize = 0
            .FlatAppearance.MouseOverBackColor = Tema.TombolHover
            .FlatAppearance.MouseDownBackColor = Tema.TombolTekan
            .UseVisualStyleBackColor = False
            .Cursor = Cursors.Hand
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            .Text = "MASUK"
        End With

        ' ----- TextBox -----
        With txtUsername
            .AutoSize = False
            .BackColor = Tema.Kartu
            .ForeColor = Tema.TeksUtama
            .BorderStyle = BorderStyle.FixedSingle
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Regular)
        End With

        With txtPassword
            .AutoSize = False
            .BackColor = Tema.Kartu
            .ForeColor = Tema.TeksUtama
            .BorderStyle = BorderStyle.FixedSingle
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Regular)
        End With

        ' ----- Checkbox -----
        With chkShowPass
            .BackColor = Tema.Krem
            .ForeColor = Tema.CoklatSedang
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
            .Cursor = Cursors.Hand
        End With

        txtPassword.UseSystemPasswordChar = Not chkShowPass.Checked

        ' Placeholder tetap digunakan.
        PlaceholderHelper.SetPlaceholder(txtUsername, "Masukkan username")
        PlaceholderHelper.SetPlaceholder(txtPassword, "Masukkan password")

        Me.AcceptButton = btnLogin
        txtUsername.Focus()

    End Sub

    ' ============================================================
    ' BRANDING KIRI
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

            ' Salin gambar agar file sumber tidak terkunci.
            Using gambar As Image = Image.FromFile(lokasiLogo)
                picLogo.Image = New Bitmap(gambar)
            End Using

            picLogo.Visible = True
            Label1.Visible = False
            AturPosisiLogo()
            picLogo.BringToFront()

        Else
            picLogo.Visible = False
            Label1.Visible = True

            With Label1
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
        If Label1.Visible Then
            Label1.Left = (pnlBranding.ClientSize.Width - Label1.Width) \ 2
            Label1.Top = (pnlBranding.ClientSize.Height - 82) \ 2
        End If
    End Sub

    Private Sub PosisiBrandingBerubah(sender As Object, e As EventArgs)
        AturPosisiLogo()
        AturPosisiBranding()
    End Sub

    ' ============================================================
    ' STYLE LABEL LOGIN (KOMPONEN SUDAH ADA DI DESIGNER)
    ' ============================================================
    Private Sub SiapkanLabelLogin()

        With lblUsername
            .Text = "Username"
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            .ForeColor = Tema.CoklatTua
            .BackColor = Color.Transparent
        End With

        With lblPassword
            .Text = "Password"
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            .ForeColor = Tema.CoklatTua
            .BackColor = Color.Transparent
        End With

        With lblPetunjukLogin
            .Text = "Masuk untuk mengelola pesanan dan data toko."
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
            .ForeColor = Tema.TeksRedup
            .BackColor = Color.Transparent
            .TextAlign = ContentAlignment.MiddleCenter
        End With

        With Label4
            .Text = "Selamat Datang"
            .Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
            .ForeColor = Tema.CoklatTua
            .BackColor = Color.Transparent
        End With

    End Sub

    ' ============================================================
    ' TATA LETAK LOGIN
    ' Lebar maksimum 280 agar kolom login lebih ringkas dan proporsional.
    ' ============================================================
    Private Sub AturTataLetakLogin()

        If pnlForm Is Nothing OrElse lblUsername Is Nothing Then Return

        Dim lebarPanel As Integer = pnlForm.ClientSize.Width
        Dim tinggiPanel As Integer = pnlForm.ClientSize.Height

        Dim lebarKonten As Integer = Math.Min(280, Math.Max(220, lebarPanel - 60))
        Dim kiri As Integer = (lebarPanel - lebarKonten) \ 2
        Dim tinggiKonten As Integer = 365
        Dim atas As Integer = Math.Max(24, (tinggiPanel - tinggiKonten) \ 2)

        Label4.AutoSize = True
        Label4.Left = (lebarPanel - Label4.Width) \ 2
        Label4.Top = atas

        lblPetunjukLogin.Left = kiri
        lblPetunjukLogin.Top = atas + 42
        lblPetunjukLogin.Width = lebarKonten

        lblUsername.Left = kiri
        lblUsername.Top = atas + 91

        txtUsername.Left = kiri
        txtUsername.Top = atas + 120
        txtUsername.Width = lebarKonten
        txtUsername.Height = 36
        AturJarakTeksInput(txtUsername, 8)

        lblPassword.Left = kiri
        lblPassword.Top = atas + 169

        txtPassword.Left = kiri
        txtPassword.Top = atas + 198
        txtPassword.Width = lebarKonten
        txtPassword.Height = 36
        AturJarakTeksInput(txtPassword, 8)

        chkShowPass.Left = kiri
        chkShowPass.Top = atas + 245

        btnLogin.Left = kiri
        btnLogin.Top = atas + 292
        btnLogin.Width = lebarKonten
        btnLogin.Height = 48

    End Sub

    Private Sub AturJarakTeksInput(kotak As TextBox, jarakKiri As Integer)
        If kotak Is Nothing OrElse Not kotak.IsHandleCreated Then Return

        ' Tambahkan jarak teks dari garis kiri tanpa mengubah ukuran kotak.
        SendMessage(
            kotak.Handle,
            EM_SETMARGINS,
            New IntPtr(EC_LEFTMARGIN),
            New IntPtr(jarakKiri)
        )
    End Sub

    Private Sub TataLetakLoginBerubah(sender As Object, e As EventArgs)
        AturTataLetakLogin()
    End Sub

    ' ============================================================
    ' EVENT LOGIN
    ' ============================================================
    Private Sub chkShowPass_CheckedChanged(
        sender As Object,
        e As EventArgs
    ) Handles chkShowPass.CheckedChanged

        txtPassword.UseSystemPasswordChar = Not chkShowPass.Checked

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        Dim usernameInput As String = txtUsername.Text.Trim()
        Dim passwordInput As String = txtPassword.Text

        If String.IsNullOrEmpty(usernameInput) OrElse
           String.IsNullOrEmpty(passwordInput) Then

            MessageBox.Show(
                "Username dan password wajib diisi!",
                "Peringatan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            txtUsername.Focus()
            Exit Sub
        End If

        AturStatusLoading(True)

        Try
            Dim pesanError As String = ""

            If AuthHelper.CekLogin(usernameInput, passwordInput, pesanError) Then

                txtUsername.Clear()
                txtPassword.Clear()

                Dim mainForm As New FormMain()
                mainForm.Show()
                Me.Hide()

            Else

                MessageBox.Show(
                    pesanError,
                    "Login Gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                )

                txtPassword.Clear()
                txtPassword.Focus()

            End If

        Catch ex As Exception

            MessageBox.Show(
                "Terjadi kesalahan koneksi database: " & ex.Message,
                "Error Sistem",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        Finally
            AturStatusLoading(False)
        End Try

    End Sub

    Private Sub AturStatusLoading(isLoading As Boolean)
        btnLogin.Enabled = Not isLoading
        btnLogin.Text = If(isLoading, "MEMPROSES...", "MASUK")
    End Sub

    Private Sub FormLogin_FormClosed(
        sender As Object,
        e As FormClosedEventArgs
    ) Handles Me.FormClosed

        Application.Exit()

    End Sub

End Class