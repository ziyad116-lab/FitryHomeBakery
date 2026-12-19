Imports System.Drawing.Drawing2D

' Kartu pilihan peran (dilukis sendiri): lingkaran inisial, judul, deskripsi, dan radio di kanan.
Public Class KartuPeran
    Inherits Panel

    Public Event Dipilih(sender As KartuPeran)

    Public Property Peran As String = ""
    Public Property Judul As String = ""
    Public Property Deskripsi As String = ""
    Public Property Inisial As String = ""

    Private _terpilih As Boolean = False
    Private _hover As Boolean = False

    Public Property Terpilih As Boolean
        Get
            Return _terpilih
        End Get
        Set(value As Boolean)
            _terpilih = value
            Invalidate()
        End Set
    End Property

    Public Sub New()
        SetStyle(
            ControlStyles.UserPaint Or
            ControlStyles.AllPaintingInWmPaint Or
            ControlStyles.OptimizedDoubleBuffer Or
            ControlStyles.ResizeRedraw,
            True
        )
        Cursor = Cursors.Hand
        Height = 68
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Tema.Krem))

        ' ----- Kotak kartu -----
        Dim rect As New Rectangle(1, 1, Width - 3, Height - 3)
        Dim warnaIsi As Color = If(_terpilih, Color.FromArgb(252, 241, 230), Tema.Kartu)
        Dim warnaBorder As Color =
            If(_terpilih, Tema.Aksen,
               If(_hover, Tema.CoklatSedang, Color.FromArgb(225, 212, 198)))
        Dim tebal As Single = If(_terpilih, 2.0F, 1.0F)

        Using path As GraphicsPath = BuatPathBulat(rect, 10)
            Using kuas As New SolidBrush(warnaIsi)
                g.FillPath(kuas, path)
            End Using
            Using pena As New Pen(warnaBorder, tebal)
                g.DrawPath(pena, path)
            End Using
        End Using

        ' ----- Lingkaran inisial -----
        Dim d As Integer = 44
        Dim ikon As New Rectangle(16, (Height - d) \ 2, d, d)
        Using kuas As New SolidBrush(If(_terpilih, Tema.Aksen, Color.FromArgb(240, 228, 215)))
            g.FillEllipse(kuas, ikon)
        End Using
        Using f As New Font("Segoe UI", 13.0F, FontStyle.Bold)
            TextRenderer.DrawText(
                g, Inisial, f, ikon, Tema.CoklatTua,
                TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding
            )
        End Using

        ' ----- Judul + deskripsi -----
        Dim kiriTeks As Integer = ikon.Right + 14
        Dim lebarTeks As Integer = Math.Max(40, Width - kiriTeks - 52)

        Using fj As New Font("Segoe UI", 10.5F, FontStyle.Bold)
            TextRenderer.DrawText(
                g, Judul, fj, New Rectangle(kiriTeks, 10, lebarTeks, 22), Tema.CoklatTua,
                TextFormatFlags.Left Or TextFormatFlags.NoPadding Or TextFormatFlags.EndEllipsis
            )
        End Using

        Using fd As New Font("Segoe UI", 8.5F, FontStyle.Regular)
            TextRenderer.DrawText(
                g, Deskripsi, fd, New Rectangle(kiriTeks, 33, lebarTeks, 30), Tema.TeksRedup,
                TextFormatFlags.Left Or TextFormatFlags.Top Or TextFormatFlags.WordBreak Or TextFormatFlags.NoPadding
            )
        End Using

        ' ----- Radio di kanan -----
        Dim dr As Integer = 20
        Dim radio As New Rectangle(Width - dr - 20, (Height - dr) \ 2, dr, dr)
        Using pena As New Pen(If(_terpilih, Tema.Aksen, Color.FromArgb(200, 185, 170)), 2.0F)
            g.DrawEllipse(pena, radio)
        End Using
        If _terpilih Then
            Using kuas As New SolidBrush(Tema.Aksen)
                g.FillEllipse(kuas, Rectangle.Inflate(radio, -5, -5))
            End Using
        End If

    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        _hover = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        _hover = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnClick(e As EventArgs)
        MyBase.OnClick(e)
        RaiseEvent Dipilih(Me)
    End Sub

    Private Shared Function BuatPathBulat(r As Rectangle, radius As Integer) As GraphicsPath
        Dim d As Integer = radius * 2
        Dim p As New GraphicsPath()
        p.AddArc(r.X, r.Y, d, d, 180, 90)
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        p.CloseFigure()
        Return p
    End Function

End Class
