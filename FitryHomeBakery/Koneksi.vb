
Imports MySqlConnector

Module Koneksi

    Private ReadOnly connectionString As String =
        "Server=localhost;" &
        "Port=3308;" &
        "Database=fitry_homebakery;" &
        "User ID=fitry_owner;" &
        "Password=fitry_app;" &
        "SslMode=None;"

    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(connectionString)
    End Function

    Public Function TestConnection() As Boolean
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                MessageBox.Show(
                    "Koneksi ke database berhasil!" &
                    vbCrLf &
                    "Database: " & conn.Database,
                    "Tes Koneksi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                )

                Return True
            End Using

        Catch ex As Exception

            MessageBox.Show(
                "Koneksi database gagal!" &
                vbCrLf & ex.Message,
                "Tes Koneksi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

            Return False
        End Try
    End Function

End Module