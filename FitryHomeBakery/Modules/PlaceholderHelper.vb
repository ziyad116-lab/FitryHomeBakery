Imports System.Runtime.InteropServices
Imports System.Windows.Forms

Public Module PlaceholderHelper

    ' Pesan Windows untuk menampilkan placeholder pada TextBox
    Private Const EM_SETCUEBANNER As Integer = &H1501

    ' Windows API
    <DllImport("user32.dll",
        CharSet:=CharSet.Unicode,
        EntryPoint:="SendMessageW",
        SetLastError:=True)>
    Private Function SendMessage(
        hWnd As IntPtr,
        msg As Integer,
        wParam As IntPtr,
        lParam As String
    ) As IntPtr
    End Function

    ' ============================================================
    '  MEMASANG PLACEHOLDER PADA TEXTBOX
    ' ============================================================
    Public Sub SetPlaceholder(
        txt As TextBox,
        pesan As String,
        Optional tampilSaatFokus As Boolean = False)

        If txt Is Nothing OrElse txt.IsDisposed Then Return

        ' Memasang event agar placeholder tetap diterapkan
        ' ketika handle TextBox dibuat ulang.
        AddHandler txt.HandleCreated,
            Sub(sender As Object, e As EventArgs)
                If Not txt.IsDisposed Then
                    TerapkanPlaceholder(txt, pesan, tampilSaatFokus)
                End If
            End Sub

        ' Jika handle sudah tersedia, langsung terapkan.
        If txt.IsHandleCreated Then
            TerapkanPlaceholder(txt, pesan, tampilSaatFokus)
        End If

    End Sub

    ' ============================================================
    '  MENERAPKAN PLACEHOLDER
    ' ============================================================
    Private Sub TerapkanPlaceholder(
        txt As TextBox,
        pesan As String,
        tampilSaatFokus As Boolean)

        SendMessage(
            txt.Handle,
            EM_SETCUEBANNER,
            If(tampilSaatFokus, New IntPtr(1), IntPtr.Zero),
            pesan)

    End Sub

End Module