Public Class FormLogin

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Hanya mengatur tampilan UI saat form pertama kali dibuka
        pnlBranding.BackColor = ColorTranslator.FromHtml("#CF6811")
        pnlForm.BackColor = ColorTranslator.FromHtml("#FAF6F2")
        btnLogin.BackColor = ColorTranslator.FromHtml("#CF6811")
        btnLogin.ForeColor = Color.White

        Me.AcceptButton = btnLogin
        txtUsername.Focus()
    End Sub

    Private Sub pnlBranding_Paint(sender As Object, e As PaintEventArgs) Handles pnlBranding.Paint

    End Sub

    Private Sub chkShowPass_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPass.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPass.Checked
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim usernameInput As String = txtUsername.Text.Trim()
        Dim passwordInput As String = txtPassword.Text

        ' Validasi input kosong
        If String.IsNullOrEmpty(usernameInput) OrElse String.IsNullOrEmpty(passwordInput) Then
            MessageBox.Show("Username dan password wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
                MessageBox.Show(pesanError, "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPassword.Clear()
                txtPassword.Focus()
            End If

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan koneksi database: " & ex.Message, "Error Sistem", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            AturStatusLoading(False)
        End Try
    End Sub

    Private Sub AturStatusLoading(isLoading As Boolean)
        btnLogin.Enabled = Not isLoading
        btnLogin.Text = If(isLoading, "MEMPROSES...", "MASUK")
    End Sub

    Private Sub FormLogin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub

End Class