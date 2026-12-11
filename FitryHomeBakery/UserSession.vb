Public Module UserSession
    Public CurrentUserId As Integer
    Public CurrentNama As String
    Public CurrentRole As String

    Public Sub ClearSession()
        CurrentUserId = 0
        CurrentNama = ""
        CurrentRole = ""
    End Sub
End Module