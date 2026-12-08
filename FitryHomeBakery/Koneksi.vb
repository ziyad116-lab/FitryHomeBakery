
Imports MySqlConnector

Module Koneksi

    Private ReadOnly connectionString As String =
        "Server=localhost;" &
        "Port=3306;" &
        "Database=fitry_homebakery;" &
        "User ID=fitry_app;" &
        "Password=fitryhomebakery1;" &
        "SslMode=None;"

    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(connectionString)
    End Function

End Module