Imports System.Collections.Generic
Imports System.Linq

' ============================================================
'  MODEL PRODUK KATALOG (tanpa stok numerik: hanya Tersedia / Tidak)
' ============================================================
Public Class KatalogProduk
    Public Property Id As Integer
    Public Property Nama As String = ""
    Public Property Kategori As String = ""
    Public Property Harga As Decimal
    Public Property Tersedia As Boolean = True

    Public Sub New()
    End Sub

    Public Sub New(id As Integer, nama As String, kategori As String, harga As Decimal, tersedia As Boolean)
        Me.Id = id
        Me.Nama = nama
        Me.Kategori = kategori
        Me.Harga = harga
        Me.Tersedia = tersedia
    End Sub
End Class

' ============================================================
'  SUMBER DATA PRODUK
'  Nanti cukup buat class lain yang Implements IKatalogProdukSumber
'  (mis. KatalogProdukDatabase) lalu ganti 1 baris di UcTambahPesanan.
' ============================================================
Public Interface IKatalogProdukSumber
    Function AmbilSemua() As List(Of KatalogProduk)
End Interface

Public Class KatalogProdukDummy
    Implements IKatalogProdukSumber

    Public Function AmbilSemua() As List(Of KatalogProduk) Implements IKatalogProdukSumber.AmbilSemua
        Return New List(Of KatalogProduk) From {
            New KatalogProduk(1, "Bolen Pisang", "Bolen", 5000D, True),
            New KatalogProduk(2, "Donat", "Donat", 4000D, True),
            New KatalogProduk(3, "Brownies", "Brownies", 35000D, True),
            New KatalogProduk(4, "Asinan Kiamboy", "Asinan", 20000D, True),
            New KatalogProduk(5, "Bolu Ketan Hitam", "Bolu", 20000D, False),
            New KatalogProduk(6, "Pizza Mini", "Pizza", 20000D, True)
        }
    End Function
End Class

' ============================================================
'  PENYIMPANAN PESANAN SEMENTARA (in-memory, hilang saat aplikasi ditutup)
'  Terpisah dari DataStore sehingga tidak mengganggu bagian lain.
' ============================================================
Public Class ItemPesananSementara
    Public Property ProdukId As Integer
    Public Property Nama As String = ""
    Public Property Harga As Decimal
    Public Property Qty As Integer

    Public ReadOnly Property Subtotal As Decimal
        Get
            Return Harga * Qty
        End Get
    End Property
End Class

Public Class PesananSementara
    Public Property Nomor As String = ""
    Public Property NamaPelanggan As String = ""
    Public Property NoWhatsApp As String = ""
    Public Property TanggalPesan As Date
    Public Property TanggalAmbil As Date
    Public Property JamAmbil As String = ""
    Public Property StatusPembayaran As String = ""
    Public Property Dibayar As Decimal
    Public Property Items As New List(Of ItemPesananSementara)

    Public ReadOnly Property Total As Decimal
        Get
            Return Items.Sum(Function(i) i.Subtotal)
        End Get
    End Property
End Class

Public NotInheritable Class PesananSementaraStore
    Private Shared ReadOnly daftar As New List(Of PesananSementara)

    Private Sub New()
    End Sub

    ' Nomor berikutnya (belum terpakai sampai Simpan dipanggil)
    Public Shared Function BuatNomorBerikutnya() As String
        Return "PSN-" & (daftar.Count + 1).ToString("000")
    End Function

    Public Shared Function Simpan(nama As String, noWa As String,
                                  tglPesan As Date, tglAmbil As Date, jamAmbil As String,
                                  statusBayar As String, dibayar As Decimal,
                                  items As List(Of ItemPesananSementara)) As PesananSementara
        Dim p As New PesananSementara With {
            .Nomor = BuatNomorBerikutnya(),
            .NamaPelanggan = nama,
            .NoWhatsApp = noWa,
            .TanggalPesan = tglPesan,
            .TanggalAmbil = tglAmbil,
            .JamAmbil = jamAmbil,
            .StatusPembayaran = statusBayar,
            .Dibayar = dibayar,
            .Items = New List(Of ItemPesananSementara)(items)
        }
        daftar.Add(p)
        Return p
    End Function

    Public Shared Function Semua() As IReadOnlyList(Of PesananSementara)
        Return daftar.AsReadOnly()
    End Function
End Class