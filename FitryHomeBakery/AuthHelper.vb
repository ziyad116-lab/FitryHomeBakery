Imports MySqlConnector
Imports BCrypt.Net

Public Class AuthHelper

    Public Shared Function BuatHashPassword(plainPassword As String) As String
        Return BCrypt.Net.BCrypt.HashPassword(plainPassword, workFactor:=11)
    End Function

    Public Shared Function CekLogin(username As String, plainPassword As String, ByRef pesanError As String) As Boolean
        Dim query As String = "SELECT id_pengguna, nama_pengguna, password, role, status_akun FROM pengguna WHERE username = @user LIMIT 1"

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@user", username)

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If Not reader.Read() Then
                        pesanError = "Username tidak ditemukan!"
                        Return False
                    End If

                    Dim statusAkun As String = reader("status_akun").ToString().Trim()
                    If statusAkun <> "Aktif" Then
                        pesanError = "Akun Anda berstatus Tidak Aktif. Hubungi Owner."
                        Return False
                    End If

                    Dim hashDiDatabase As String = reader("password").ToString().Trim()
                    If Not BCrypt.Net.BCrypt.Verify(plainPassword, hashDiDatabase) Then
                        pesanError = "Password salah!"
                        Return False
                    End If

                    ' Simpan ke session
                    UserSession.CurrentUserId = Convert.ToInt32(reader("id_pengguna"))
                    UserSession.CurrentNama = reader("nama_pengguna").ToString()
                    UserSession.CurrentRole = reader("role").ToString()
                    Return True
                End Using
            End Using
        End Using
    End Function

End Class