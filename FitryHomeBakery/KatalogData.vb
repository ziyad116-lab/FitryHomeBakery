Imports System.Collections.Generic
Imports System.Data
Imports MySqlConnector

' Model produk yang dipakai oleh katalog dan form pemesanan.
Public Class KatalogProduk
    Public Property Id As Integer
    Public Property IdKategori As Integer
    Public Property Nama As String = ""
    Public Property Kategori As String = ""
    Public Property Harga As Decimal
    Public Property Tersedia As Boolean = True

    Public Sub New()
    End Sub

    Public Sub New(id As Integer, idKategori As Integer, nama As String,
                   kategori As String, harga As Decimal, tersedia As Boolean)
        Me.Id = id
        Me.IdKategori = idKategori
        Me.Nama = nama
        Me.Kategori = kategori
        Me.Harga = harga
        Me.Tersedia = tersedia
    End Sub
End Class

Public Interface IKatalogProdukSumber
    Function AmbilSemua() As List(Of KatalogProduk)
End Interface

' Semua operasi baca/tulis produk dan kategori menuju MariaDB.
Public Module KatalogProdukRepository

    Public Function AmbilKategori() As DataTable
        Dim hasil As New DataTable()
        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Const sql As String =
                "SELECT id_kategori, nama_kategori " &
                "FROM kategori_roti ORDER BY nama_kategori"
            Using cmd As New MySqlCommand(sql, conn)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(hasil)
                End Using
            End Using
        End Using
        Return hasil
    End Function

    Public Function AmbilSemua() As List(Of KatalogProduk)
        Dim hasil As New List(Of KatalogProduk)()
        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Const sql As String =
                "SELECT pr.id_produk, pr.id_kategori, pr.nama_roti, " &
                "kr.nama_kategori, pr.harga, pr.status_produk " &
                "FROM produk_roti pr " &
                "INNER JOIN kategori_roti kr ON kr.id_kategori = pr.id_kategori " &
                "ORDER BY kr.nama_kategori, pr.nama_roti"
            Using cmd As New MySqlCommand(sql, conn)
                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        hasil.Add(New KatalogProduk With {
                            .Id = Convert.ToInt32(rd("id_produk")),
                            .IdKategori = Convert.ToInt32(rd("id_kategori")),
                            .Nama = rd("nama_roti").ToString(),
                            .Kategori = rd("nama_kategori").ToString(),
                            .Harga = Convert.ToDecimal(rd("harga")),
                            .Tersedia = (rd("status_produk").ToString() = "Tersedia")
                        })
                    End While
                End Using
            End Using
        End Using
        Return hasil
    End Function

    Public Function TambahProduk(idKategori As Integer, nama As String,
                                 harga As Decimal, status As String) As Integer
        If idKategori <= 0 Then Throw New ArgumentException("Kategori produk belum dipilih.")
        If String.IsNullOrWhiteSpace(nama) Then Throw New ArgumentException("Nama produk wajib diisi.")
        If harga < 0D Then Throw New ArgumentException("Harga produk tidak boleh negatif.")
        If status <> "Tersedia" AndAlso status <> "Tidak Tersedia" Then
            Throw New ArgumentException("Status produk tidak valid.")
        End If

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Const sql As String =
                "INSERT INTO produk_roti (id_kategori, nama_roti, harga, status_produk) " &
                "VALUES (@kategori, @nama, @harga, @status)"
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@kategori", idKategori)
                cmd.Parameters.AddWithValue("@nama", nama.Trim())
                cmd.Parameters.AddWithValue("@harga", harga)
                cmd.Parameters.AddWithValue("@status", status)
                cmd.ExecuteNonQuery()
                Return Convert.ToInt32(cmd.LastInsertedId)
            End Using
        End Using
    End Function

End Module

' Adapter katalog untuk halaman Tambah Pesanan.
Public Class KatalogProdukDatabase
    Implements IKatalogProdukSumber

    Public Function AmbilSemua() As List(Of KatalogProduk) Implements IKatalogProdukSumber.AmbilSemua
        Return KatalogProdukRepository.AmbilSemua()
    End Function
End Class