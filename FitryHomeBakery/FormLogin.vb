
Imports System.IO
Imports System.Drawing

Public Class FormLogin

    Private picLogo As PictureBox

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' ----- Background -----
        Me.BackColor = Tema.Krem
        pnlBranding.BackColor = Tema.LatarSidebar
        pnlForm.BackColor = Tema.Krem

        ' ----- Hilangkan tulisan lama di panel kiri -----
        Label1.Visible = False
        Label2.Visible = False

        ' ----- Logo -----
        Dim lokasiLogo As String = Path.Combine(
            Application.StartupPath,
            "Resources",
            "LogoFitryHomeBakery.png"
        )

        If File.Exists(lokasiLogo) Then

            picLogo = New PictureBox With {
                .Name = "picLogo",
                .Size = New Size(180, 180),
                .SizeMode = PictureBoxSizeMode.Zoom,
                .BackColor = Color.Transparent
            }

            Using gambar As Image = Image.FromFile(lokasiLogo)
                picLogo.Image = New Bitmap(gambar)
            End Using

            pnlBranding.Controls.Add(picLogo)

            ' Posisi logo tepat di tengah panel
            AturPosisiLogo()

            ' Logo tetap di tengah jika ukuran form berubah
            AddHandler pnlBranding.Resize, AddressOf PosisiLogoBerubah

            picLogo.BringToFront()

        Else
            MessageBox.Show(
                "File logo tidak ditemukan: " & lokasiLogo,
                "Logo Tidak Ditemukan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )
        End If

        ' ----- Tombol Login -----
        With btnLogin
            .BackColor = Tema.Aksen
            .ForeColor = Tema.TeksTerang
            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderSize = 0
            .FlatAppearance.MouseOverBackColor = Tema.TombolHover
            .FlatAppearance.MouseDownBackColor = Tema.TombolTekan
            .UseVisualStyleBackColor = False
        End With

        ' ----- TextBox -----
        txtUsername.BackColor = Tema.Kartu
        txtUsername.ForeColor = Tema.TeksUtama

        txtPassword.BackColor = Tema.Kartu
        txtPassword.ForeColor = Tema.TeksUtama

        ' Samakan ukuran kedua TextBox
        txtPassword.Width = txtUsername.Width

        ' ----- Checkbox -----
        chkShowPass.BackColor = pnlForm.BackColor
        chkShowPass.ForeColor = Tema.CoklatSedang

        txtPassword.UseSystemPasswordChar = Not chkShowPass.Checked

        ' ----- Placeholder -----
        PlaceholderHelper.SetPlaceholder(txtUsername, "Username")
        PlaceholderHelper.SetPlaceholder(txtPassword, "Password")

        Me.AcceptButton = btnLogin
        txtUsername.Focus()

    End Sub

    ' Mengatur posisi logo di tengah panel
    Private Sub AturPosisiLogo()

        If picLogo Is Nothing Then Return

        picLogo.Left = (pnlBranding.ClientSize.Width - picLogo.Width) \ 2
        picLogo.Top = (pnlBranding.ClientSize.Height - picLogo.Height) \ 2

    End Sub

    Private Sub PosisiLogoBerubah(sender As Object, e As EventArgs)
        AturPosisiLogo()
    End Sub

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