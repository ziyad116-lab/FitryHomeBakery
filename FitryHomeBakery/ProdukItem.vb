Option Strict On
Option Explicit On

Public Class ProdukItem
    Public Property Id As Integer
    Public Property IdKategori As Integer
    Public Property Kode As String = ""
    Public Property Nama As String = ""
    Public Property Kategori As String = ""
    Public Property Harga As Decimal
    Public Property Deskripsi As String = ""
    Public Property Status As String = "Tersedia"
    Public Property LokasiFoto As String = ""
End Class
