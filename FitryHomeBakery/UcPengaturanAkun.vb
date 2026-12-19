Imports System.ComponentModel
Imports MySqlConnector

Public Class UcPengaturanAkun

    Private selectedId As Integer = 0
    Private isBusy As Boolean = False

    ' Placeholder visual untuk kolom input (tidak menjadi nilai TextBox).
    Private placeholderSudahDipasang As Boolean = False
    Private placeholderNama As Label
    Private placeholderUsername As Label
    Private placeholderPassword As Label

    ' ================= TAMPILAN =================
    Private ReadOnly warnaUtama As Color = Tema.Aksen
    Private ReadOnly warnaCoklat As Color = Tema.CoklatTua
    Private ReadOnly warnaLatar As Color = Tema.Krem
    Private ReadOnly warnaPasir As Color = Tema.Pasir
    Private ReadOnly warnaTeksRedup As Color = Tema.TeksRedup

    Private Sub TerapkanTampilan()
        Me.BackColor = warnaLatar
        Dim fonIsi As New Font("Segoe UI", 10.5F)
        Dim fonLabel As New Font("Segoe UI", 9.5F, FontStyle.Bold)

        For Each l As Label In New Label() {lblNama, lblUsername, lblPassword, lblRole}
            l.Font = fonLabel
            l.ForeColor = warnaCoklat
            l.AutoSize = True
        Next
        lblNama.Location = New Point(24, 24)
        lblUsername.Location = New Point(324, 24)
        lblPassword.Location = New Point(564, 24)
        lblRole.Location = New Point(804, 24)

        For Each t As TextBox In New TextBox() {txtNama, txtUsername, txtPassword}
            t.Font = fonIsi
            t.BorderStyle = BorderStyle.FixedSingle
            t.BackColor = Tema.Kartu
            t.ForeColor = warnaCoklat
        Next
        txtNama.SetBounds(24, 48, 280, 30)
        txtUsername.SetBounds(324, 48, 220, 30)
        txtPassword.SetBounds(564, 48, 220, 30)
        txtPassword.UseSystemPasswordChar = True

        cmbRole.Font = fonIsi
        cmbRole.FlatStyle = FlatStyle.Flat
        cmbRole.BackColor = Tema.Kartu
        cmbRole.ForeColor = warnaCoklat
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRole.SetBounds(804, 48, 150, 30)

        chkAktif.Font = fonIsi
        chkAktif.ForeColor = warnaCoklat
        chkAktif.AutoSize = True
        chkAktif.Location = New Point(24, 92)

        GayaTombol(btnSimpan, "Simpan", New Rectangle(24, 128, 120, 40))
        GayaTombol(btnUbah, "Ubah", New Rectangle(154, 128, 100, 40))
        GayaTombol(btnResetPass, "Reset Password", New Rectangle(264, 128, 160, 40))
        GayaTombol(btnBatal, "Batal", New Rectangle(434, 128, 100, 40))

        With dgvUsers
            .BorderStyle = BorderStyle.None
            .BackgroundColor = Tema.Kartu
            .EnableHeadersVisualStyles = False
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            .ColumnHeadersHeight = 42
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            .ColumnHeadersDefaultCellStyle.BackColor = Tema.LatarTabelHeader
            .ColumnHeadersDefaultCellStyle.ForeColor = Tema.TeksTabelHeader
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Tema.LatarTabelHeader
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Tema.TeksTabelHeader
            .ColumnHeadersDefaultCellStyle.Padding = New Padding(8, 0, 0, 0)
            .DefaultCellStyle.Font = fonIsi
            .DefaultCellStyle.ForeColor = Tema.TeksUtama
            .DefaultCellStyle.BackColor = Tema.Kartu
            .DefaultCellStyle.SelectionBackColor = Tema.CoklatHover
            .DefaultCellStyle.SelectionForeColor = Tema.TeksUtama
            .DefaultCellStyle.Padding = New Padding(8, 0, 0, 0)
            .AlternatingRowsDefaultCellStyle.BackColor = Tema.Krem
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .GridColor = Tema.GarisTabel
            .RowTemplate.Height = 38
            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .AllowUserToResizeRows = False
            .ReadOnly = True
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left
        End With
        UkuranTabel()
    End Sub

    ' ================= PLACEHOLDER INPUT =================
    Private Sub PasangPlaceholder()
        If placeholderSudahDipasang Then Return

        placeholderNama = BuatLabelPlaceholder(txtNama, "Masukkan nama lengkap")
        placeholderUsername = BuatLabelPlaceholder(txtUsername, "Masukkan username")
        placeholderPassword = BuatLabelPlaceholder(txtPassword, "Masukkan password")

        placeholderSudahDipasang = True
    End Sub

    Private Function BuatLabelPlaceholder(kotak As TextBox, teks As String) As Label
        Dim lbl As New Label()
        With lbl
            .AutoSize = False
            .Text = teks
            .Font = kotak.Font
            .ForeColor = warnaTeksRedup
            .BackColor = kotak.BackColor
            .TextAlign = ContentAlignment.MiddleLeft
            .Location = New Point(kotak.Left + 4, kotak.Top + 2)
            .Size = New Size(Math.Max(0, kotak.Width - 8), Math.Max(0, kotak.Height - 4))
            .Cursor = Cursors.IBeam
            .TabStop = False
        End With

        AddHandler kotak.TextChanged, Sub(sender, e) PerbaruiPlaceholder(kotak, lbl)
        AddHandler kotak.EnabledChanged, Sub(sender, e) PerbaruiPlaceholder(kotak, lbl)
        AddHandler lbl.Click, Sub(sender, e)
                                  If kotak.Enabled Then kotak.Focus()
                              End Sub

        Me.Controls.Add(lbl)
        PerbaruiPlaceholder(kotak, lbl)
        lbl.BringToFront()
        Return lbl
    End Function

    Private Sub PerbaruiPlaceholder(kotak As TextBox, lbl As Label)
        ' Placeholder hanya terlihat ketika kolom aktif dan belum berisi teks.
        lbl.Visible = kotak.Enabled AndAlso String.IsNullOrEmpty(kotak.Text)
        If lbl.Visible Then lbl.BringToFront()
    End Sub

    Private Sub GayaTombol(b As Button, teks As String, area As Rectangle)
        b.Text = teks
        b.Bounds = area
        b.FlatStyle = FlatStyle.Flat
        b.FlatAppearance.BorderSize = 0
        b.UseVisualStyleBackColor = False
        b.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        b.Cursor = Cursors.Hand
        WarnaTombol(b)
        AddHandler b.EnabledChanged, Sub(s, e) WarnaTombol(b)
    End Sub

    Private Sub WarnaTombol(b As Button)
        If Not b.Enabled Then
            b.BackColor = warnaPasir
            b.ForeColor = warnaTeksRedup
            b.FlatAppearance.MouseOverBackColor = warnaPasir
            b.FlatAppearance.MouseDownBackColor = warnaPasir
        ElseIf String.Equals(b.Name, "btnSimpan", StringComparison.OrdinalIgnoreCase) Then
            b.BackColor = Tema.TombolSimpan
            b.ForeColor = Tema.TeksTerang
            b.FlatAppearance.MouseOverBackColor = Tema.TombolSimpanHover
            b.FlatAppearance.MouseDownBackColor = Tema.TombolSimpanTekan
        ElseIf String.Equals(b.Name, "btnBatal", StringComparison.OrdinalIgnoreCase) Then
            b.BackColor = Tema.TombolBatal
            b.ForeColor = Tema.TeksTerang
            b.FlatAppearance.MouseOverBackColor = Tema.TombolBatalHover
            b.FlatAppearance.MouseDownBackColor = Tema.TombolBatalTekan
        Else
            b.BackColor = warnaUtama
            b.ForeColor = Tema.TeksTerang
            b.FlatAppearance.MouseOverBackColor = Tema.TombolHover
            b.FlatAppearance.MouseDownBackColor = Tema.TombolTekan
        End If
    End Sub

    Private Sub UkuranTabel()
        Dim atas As Integer = 192
        dgvUsers.SetBounds(24, atas, Math.Max(300, Me.ClientSize.Width - 48), Math.Max(150, Me.ClientSize.Height - atas - 24))
    End Sub

    Private Sub UcPengaturanAkun_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If LicenseManager.UsageMode = LicenseUsageMode.Designtime Then Return
        UkuranTabel()
    End Sub

    ' ================= LOAD =================
    Private Sub UcPengaturanAkun_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If LicenseManager.UsageMode = LicenseUsageMode.Designtime Then Return

        TerapkanTampilan()
        PasangPlaceholder()

        ' Sesuai enum('Owner','Kasir','Admin') di tabel pengguna
        cmbRole.Items.Clear()
        cmbRole.Items.Add("Owner")
        cmbRole.Items.Add("Kasir")
        cmbRole.Items.Add("Admin")
        cmbRole.SelectedIndex = 1

        LoadData()
        ResetForm()
    End Sub

    ' ================= DATA =================
    Private Sub LoadData()
        Try
            Using conn = Koneksi.GetConnection()
                conn.Open()
                Dim sql As String = "SELECT id_pengguna, nama_pengguna, username, role, status_akun FROM pengguna ORDER BY id_pengguna"
                Using cmd As New MySqlCommand(sql, conn)
                    Using rd = cmd.ExecuteReader()
                        Dim dt As New DataTable()
                        dt.Load(rd)
                        dgvUsers.DataSource = dt
                    End Using
                End Using
            End Using

            If dgvUsers.Columns.Contains("id_pengguna") Then dgvUsers.Columns("id_pengguna").Visible = False
            If dgvUsers.Columns.Contains("nama_pengguna") Then dgvUsers.Columns("nama_pengguna").HeaderText = "Nama Lengkap"
            If dgvUsers.Columns.Contains("username") Then dgvUsers.Columns("username").HeaderText = "Username"
            If dgvUsers.Columns.Contains("role") Then dgvUsers.Columns("role").HeaderText = "Role"
            If dgvUsers.Columns.Contains("status_akun") Then dgvUsers.Columns("status_akun").HeaderText = "Status Akun"
            dgvUsers.ClearSelection()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data akun: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ResetForm()
        selectedId = 0
        txtNama.Clear()
        txtUsername.Clear()
        txtPassword.Clear()
        cmbRole.SelectedIndex = 1
        chkAktif.Checked = True

        txtPassword.Enabled = True
        btnSimpan.Enabled = True
        btnUbah.Enabled = False
        btnResetPass.Enabled = False
        dgvUsers.ClearSelection()
        txtNama.Focus()
    End Sub

    Private Function UsernameSudahAda(username As String, excludeId As Integer) As Boolean
        Using conn = Koneksi.GetConnection()
            conn.Open()
            Dim sql As String = "SELECT COUNT(*) FROM pengguna WHERE username = @u AND id_pengguna <> @id"
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@u", username)
                cmd.Parameters.AddWithValue("@id", excludeId)
                Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
            End Using
        End Using
    End Function

    Private Function JumlahOwnerAktifLain(excludeId As Integer) As Integer
        Using conn = Koneksi.GetConnection()
            conn.Open()
            Dim sql As String = "SELECT COUNT(*) FROM pengguna WHERE role = 'Owner' AND status_akun = 'Aktif' AND id_pengguna <> @id"
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", excludeId)
                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using
    End Function

    ' ================= PILIH BARIS =================
    Private Sub dgvUsers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsers.CellClick
        If e.RowIndex < 0 Then Return
        Dim row = dgvUsers.Rows(e.RowIndex)

        selectedId = Convert.ToInt32(row.Cells("id_pengguna").Value)
        txtNama.Text = Convert.ToString(row.Cells("nama_pengguna").Value)
        txtUsername.Text = Convert.ToString(row.Cells("username").Value)
        cmbRole.SelectedItem = Convert.ToString(row.Cells("role").Value)
        chkAktif.Checked = (Convert.ToString(row.Cells("status_akun").Value) = "Aktif")

        txtPassword.Clear()
        txtPassword.Enabled = False
        btnSimpan.Enabled = False
        btnUbah.Enabled = True
        btnResetPass.Enabled = True
    End Sub

    ' ================= TAMBAH =================
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If isBusy Then Return
        isBusy = True
        btnSimpan.Enabled = False

        Try
            Dim nama = txtNama.Text.Trim()
            Dim username = txtUsername.Text.Trim()
            Dim password = txtPassword.Text

            If nama = "" OrElse username = "" OrElse password = "" Then
                MessageBox.Show("Nama, username, dan password wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If password.Length < 5 Then
                MessageBox.Show("Password minimal 5 karakter.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If UsernameSudahAda(username, 0) Then
                MessageBox.Show("Username sudah dipakai. Pilih username lain.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim hash As String = AuthHelper.BuatHashPassword(password)
            Dim statusStr As String = If(chkAktif.Checked, "Aktif", "Tidak Aktif")

            Using conn = Koneksi.GetConnection()
                conn.Open()
                Dim sql As String = "INSERT INTO pengguna (nama_pengguna, username, password, role, status_akun) VALUES (@n, @u, @p, @r, @s)"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@n", nama)
                    cmd.Parameters.AddWithValue("@u", username)
                    cmd.Parameters.AddWithValue("@p", hash)
                    cmd.Parameters.AddWithValue("@r", cmbRole.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@s", statusStr)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Akun berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadData()
            ResetForm()
        Catch ex As Exception
            MessageBox.Show("Gagal menambah akun: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            isBusy = False
            btnSimpan.Enabled = (selectedId = 0)
        End Try
    End Sub

    ' ================= UBAH =================
    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If isBusy Then Return
        isBusy = True
        btnUbah.Enabled = False

        Try
            If selectedId = 0 Then
                MessageBox.Show("Pilih akun di tabel dulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim nama = txtNama.Text.Trim()
            Dim username = txtUsername.Text.Trim()
            If nama = "" OrElse username = "" Then
                MessageBox.Show("Nama dan username wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If UsernameSudahAda(username, selectedId) Then
                MessageBox.Show("Username sudah dipakai akun lain.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim tetapOwnerAktif As Boolean = (cmbRole.SelectedItem.ToString() = "Owner" AndAlso chkAktif.Checked)
            If Not tetapOwnerAktif AndAlso JumlahOwnerAktifLain(selectedId) = 0 Then
                MessageBox.Show("Harus ada minimal satu akun Owner yang aktif. Perubahan dibatalkan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If MessageBox.Show("Simpan perubahan data akun '" & username & "'?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                Return
            End If

            Dim statusStr As String = If(chkAktif.Checked, "Aktif", "Tidak Aktif")

            Using conn = Koneksi.GetConnection()
                conn.Open()
                Dim sql As String = "UPDATE pengguna SET nama_pengguna=@n, username=@u, role=@r, status_akun=@s WHERE id_pengguna=@id"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@n", nama)
                    cmd.Parameters.AddWithValue("@u", username)
                    cmd.Parameters.AddWithValue("@r", cmbRole.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@s", statusStr)
                    cmd.Parameters.AddWithValue("@id", selectedId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Data akun berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadData()
            ResetForm()
        Catch ex As Exception
            MessageBox.Show("Gagal mengubah akun: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            isBusy = False
            btnUbah.Enabled = (selectedId <> 0)
        End Try
    End Sub

    ' ================= RESET PASSWORD =================
    Private Sub btnResetPass_Click(sender As Object, e As EventArgs) Handles btnResetPass.Click
        If isBusy Then Return
        isBusy = True
        btnResetPass.Enabled = False

        Try
            If selectedId = 0 Then
                MessageBox.Show("Pilih akun di tabel dulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim passBaru As String = InputBox("Masukkan password baru untuk akun '" & txtUsername.Text & "':", "Reset Password")
            If passBaru = "" Then Return

            If passBaru.Length < 5 Then
                MessageBox.Show("Password minimal 5 karakter.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If MessageBox.Show("Yakin reset password akun '" & txtUsername.Text & "'? Password lama tidak bisa dikembalikan.", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then
                Return
            End If

            Dim hash As String = AuthHelper.BuatHashPassword(passBaru)

            Using conn = Koneksi.GetConnection()
                conn.Open()
                Dim sql As String = "UPDATE pengguna SET password=@p WHERE id_pengguna=@id"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@p", hash)
                    cmd.Parameters.AddWithValue("@id", selectedId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Password berhasil direset.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ResetForm()
        Catch ex As Exception
            MessageBox.Show("Gagal reset password: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            isBusy = False
            btnResetPass.Enabled = (selectedId <> 0)
        End Try
    End Sub

    ' ================= BATAL =================
    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        ResetForm()
    End Sub

End Class