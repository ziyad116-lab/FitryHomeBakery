Option Strict On
Option Explicit On

Imports System.Collections.Generic
Imports MySqlConnector

' Item kategori untuk ComboBox: yang tampil = nama, yang disimpan ke database = Id.
Public Class KategoriItem
    Public Property Id As Integer
    Public Property Nama As String = ""

    Public Overrides Function ToString() As String
        Return Nama
    End Function
End Class

' Semua operasi tabel produk_roti dipusatkan di repository ini.
Public Module ProdukRepository

    Public Function AmbilKategori() As List(Of KategoriItem)
        Dim hasil As New List(Of KategoriItem)
        Const sql As String =
            "SELECT id_kategori, nama_kategori FROM kategori_roti ORDER BY nama_kategori"

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        hasil.Add(New KategoriItem With {
                            .Id = rd.GetInt32(0),
                            .Nama = rd.GetString(1)
                        })
                    End While
                End Using
            End Using
        End Using
        Return hasil
    End Function

    Public Function AmbilProduk() As List(Of ProdukItem)
        Dim hasil As New List(Of ProdukItem)
        Const sql As String =
            "SELECT p.id_produk, p.id_kategori, IFNULL(k.nama_kategori, '-'), " &
            "p.nama_roti, p.harga, p.deskripsi, p.status_produk " &
            "FROM produk_roti p " &
            "LEFT JOIN kategori_roti k ON k.id_kategori = p.id_kategori " &
            "ORDER BY p.nama_roti"

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        Dim id As Integer = rd.GetInt32(0)
                        hasil.Add(New ProdukItem With {
                            .Id = id,
                            .Kode = "PRD" & id.ToString("000"),
                            .IdKategori = rd.GetInt32(1),
                            .Kategori = rd.GetString(2),
                            .Nama = rd.GetString(3),
                            .Harga = rd.GetDecimal(4),
                            .Deskripsi = If(rd.IsDBNull(5), "", rd.GetString(5)),
                            .Status = If(rd.IsDBNull(6), "Tersedia", rd.GetString(6))
                        })
                    End While
                End Using
            End Using
        End Using
        Return hasil
    End Function

    Public Function TambahProduk(p As ProdukItem) As Integer
        Const sql As String =
            "INSERT INTO produk_roti (id_kategori, nama_roti, harga, deskripsi, status_produk) " &
            "VALUES (@id_kategori, @nama_roti, @harga, @deskripsi, @status_produk)"

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                IsiParameter(cmd, p)
                cmd.ExecuteNonQuery()
                Return CInt(cmd.LastInsertedId)
            End Using
        End Using
    End Function

    Public Function UbahProduk(p As ProdukItem) As Boolean
        Const sql As String =
            "UPDATE produk_roti SET id_kategori = @id_kategori, nama_roti = @nama_roti, " &
            "harga = @harga, deskripsi = @deskripsi, status_produk = @status_produk " &
            "WHERE id_produk = @id_produk"

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                IsiParameter(cmd, p)
                cmd.Parameters.AddWithValue("@id_produk", p.Id)

                Dim jumlahBerubah As Integer = cmd.ExecuteNonQuery()
                If jumlahBerubah > 0 Then Return True

                ' Nilai bisa saja sama persis; pastikan produk dengan ID tersebut masih ada.
                Using cek As New MySqlCommand(
                    "SELECT COUNT(*) FROM produk_roti WHERE id_produk = @id_produk", conn)
                    cek.Parameters.AddWithValue("@id_produk", p.Id)
                    Return Convert.ToInt32(cek.ExecuteScalar()) > 0
                End Using
            End Using
        End Using
    End Function

    Public Function HapusProduk(idProduk As Integer) As Boolean
        Const sql As String = "DELETE FROM produk_roti WHERE id_produk = @id_produk"

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id_produk", idProduk)
                Return cmd.ExecuteNonQuery() > 0
            End Using
        End Using
    End Function

    Private Sub IsiParameter(cmd As MySqlCommand, p As ProdukItem)
        Dim deskripsi As Object = DBNull.Value
        If Not String.IsNullOrWhiteSpace(p.Deskripsi) Then
            deskripsi = p.Deskripsi.Trim()
        End If

        cmd.Parameters.AddWithValue("@id_kategori", p.IdKategori)
        cmd.Parameters.AddWithValue("@nama_roti", p.Nama)
        cmd.Parameters.AddWithValue("@harga", p.Harga)
        cmd.Parameters.AddWithValue("@deskripsi", deskripsi)
        cmd.Parameters.AddWithValue("@status_produk", p.Status)
    End Sub

End Module