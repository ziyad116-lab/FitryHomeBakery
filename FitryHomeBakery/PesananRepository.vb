Imports System.Collections.Generic
Imports System.Data
Imports System.Globalization
Imports System.Windows.Forms
Imports MySqlConnector

''' <summary>
''' Model satu item dalam keranjang. Bukan penyimpanan data; hanya objek sementara
''' sebelum item disimpan ke tabel detail_pesanan MariaDB.
''' </summary>
Public Class ItemKeranjang
    Public Property IdProduk As Integer
    Public Property Nama As String = String.Empty
    Public Property Harga As Decimal
    Public Property Qty As Integer

    Public ReadOnly Property Subtotal As Decimal
        Get
            Return Harga * Qty
        End Get
    End Property
End Class

Public Class ItemCustomKeranjang
    Public Property IdKategori As Integer
    Public Property Ukuran As String = String.Empty
    Public Property WarnaTema As String = String.Empty
    Public Property Tulisan As String = String.Empty
    Public Property FotoReferensi As String = String.Empty
    Public Property CatatanPelanggan As String = String.Empty
    Public Property EstimasiHarga As Decimal
End Class

''' <summary>
''' Satu pintu akses data pesanan dan pembayaran. Seluruh data permanen berada di MariaDB.
''' Tidak ada cache global maupun penyimpanan XML.
''' </summary>
Public Module PesananRepository

    Public ReadOnly DaftarStatus As String() = {
        "Menunggu", "Diproses", "Siap Diambil", "Selesai", "Dibatalkan"
    }

    Private Function MetodePembayaranValid(metode As String) As Boolean
        Return metode = "Tunai" OrElse metode = "Transfer" OrElse metode = "QRIS"
    End Function

    Public Function BelumSelesai(status As String) As Boolean
        Return status <> "Selesai" AndAlso status <> "Dibatalkan"
    End Function

    Public Function CariAtauBuatPelanggan(
        conn As MySqlConnection,
        trans As MySqlTransaction,
        nama As String,
        noHP As String
    ) As Integer

        If String.IsNullOrWhiteSpace(nama) Then Throw New ArgumentException("Nama pelanggan wajib diisi.")
        If String.IsNullOrWhiteSpace(noHP) Then Throw New ArgumentException("Nomor WhatsApp wajib diisi.")

        Const sqlCari As String =
            "SELECT id_pelanggan FROM pelanggan WHERE no_hp = @no_hp ORDER BY id_pelanggan LIMIT 1"
        Using cmd As New MySqlCommand(sqlCari, conn, trans)
            cmd.Parameters.AddWithValue("@no_hp", noHP.Trim())
            Dim hasil As Object = cmd.ExecuteScalar()
            If hasil IsNot Nothing AndAlso hasil IsNot DBNull.Value Then
                Dim idPelanggan As Integer = Convert.ToInt32(hasil)
                Const sqlUpdate As String =
                    "UPDATE pelanggan SET nama_pelanggan = @nama WHERE id_pelanggan = @id"
                Using cmdUpdate As New MySqlCommand(sqlUpdate, conn, trans)
                    cmdUpdate.Parameters.AddWithValue("@nama", nama.Trim())
                    cmdUpdate.Parameters.AddWithValue("@id", idPelanggan)
                    cmdUpdate.ExecuteNonQuery()
                End Using
                Return idPelanggan
            End If
        End Using

        Const sqlTambah As String =
            "INSERT INTO pelanggan (nama_pelanggan, no_hp) VALUES (@nama, @no_hp)"
        Using cmd As New MySqlCommand(sqlTambah, conn, trans)
            cmd.Parameters.AddWithValue("@nama", nama.Trim())
            cmd.Parameters.AddWithValue("@no_hp", noHP.Trim())
            cmd.ExecuteNonQuery()
            Return Convert.ToInt32(cmd.LastInsertedId)
        End Using
    End Function

    Private Sub SimpanPembayaranAwal(
        conn As MySqlConnection,
        trans As MySqlTransaction,
        idPesanan As Integer,
        jumlah As Decimal,
        total As Decimal,
        metode As String,
        tanggal As Date
    )
        If jumlah = 0D Then Return
        If jumlah < 0D OrElse jumlah > total Then
            Throw New ArgumentException("Nominal pembayaran awal tidak valid.")
        End If
        If Not MetodePembayaranValid(metode) Then
            Throw New ArgumentException("Metode pembayaran tidak valid.")
        End If

        Const sql As String =
            "INSERT INTO pembayaran " &
            "(id_pesanan, tanggal_bayar, jumlah_bayar, metode_pembayaran, status_pembayaran) " &
            "VALUES (@id_pesanan, @tanggal, @jumlah, @metode, @status)"
        Using cmd As New MySqlCommand(sql, conn, trans)
            cmd.Parameters.AddWithValue("@id_pesanan", idPesanan)
            cmd.Parameters.AddWithValue("@tanggal", tanggal)
            cmd.Parameters.AddWithValue("@jumlah", jumlah)
            cmd.Parameters.AddWithValue("@metode", metode)
            cmd.Parameters.AddWithValue("@status", If(jumlah >= total, "Lunas", "DP"))
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Function SimpanPesananReguler(
        namaPelanggan As String,
        noHP As String,
        tanggalPesan As Date,
        tanggalAmbil As Date,
        jamAmbil As TimeSpan,
        items As List(Of ItemKeranjang),
        Optional pembayaranAwal As Decimal = 0D,
        Optional metodePembayaran As String = "Tunai"
    ) As Integer

        If items Is Nothing OrElse items.Count = 0 Then
            Throw New ArgumentException("Pesanan belum memiliki produk.")
        End If
        If tanggalAmbil.Date < tanggalPesan.Date Then
            Throw New ArgumentException("Tanggal ambil tidak boleh sebelum tanggal pesan.")
        End If
        If items.Exists(Function(x) x Is Nothing OrElse x.IdProduk <= 0 OrElse x.Qty <= 0 OrElse x.Harga < 0D) Then
            Throw New ArgumentException("Ada produk atau jumlah pesanan yang tidak valid.")
        End If

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Using trans As MySqlTransaction = conn.BeginTransaction()
                Try
                    Dim idPelanggan As Integer = CariAtauBuatPelanggan(conn, trans, namaPelanggan, noHP)

                    Const sqlPesanan As String =
                        "INSERT INTO pesanan " &
                        "(id_pelanggan, tanggal_pesan, tanggal_ambil, jam_ambil, status_pesanan, total_harga) " &
                        "VALUES (@pelanggan, @tanggal_pesan, @tanggal_ambil, @jam, 'Menunggu', 0)"
                    Dim idPesanan As Integer
                    Using cmd As New MySqlCommand(sqlPesanan, conn, trans)
                        cmd.Parameters.AddWithValue("@pelanggan", idPelanggan)
                        cmd.Parameters.AddWithValue("@tanggal_pesan", tanggalPesan)
                        cmd.Parameters.AddWithValue("@tanggal_ambil", tanggalAmbil.Date)
                        cmd.Parameters.AddWithValue("@jam", jamAmbil)
                        cmd.ExecuteNonQuery()
                        idPesanan = Convert.ToInt32(cmd.LastInsertedId)
                    End Using

                    Dim total As Decimal = 0D
                    For Each item As ItemKeranjang In items
                        Dim hargaDatabase As Decimal
                        Dim statusProduk As String
                        Const sqlProduk As String =
                            "SELECT harga, status_produk FROM produk_roti WHERE id_produk = @id FOR UPDATE"
                        Using cmdProduk As New MySqlCommand(sqlProduk, conn, trans)
                            cmdProduk.Parameters.AddWithValue("@id", item.IdProduk)
                            Using rd As MySqlDataReader = cmdProduk.ExecuteReader()
                                If Not rd.Read() Then
                                    Throw New InvalidOperationException("Produk dengan ID " & item.IdProduk.ToString() & " tidak ditemukan.")
                                End If
                                hargaDatabase = Convert.ToDecimal(rd("harga"))
                                statusProduk = rd("status_produk").ToString()
                            End Using
                        End Using

                        If statusProduk <> "Tersedia" Then
                            Throw New InvalidOperationException("Produk '" & item.Nama & "' sedang tidak tersedia.")
                        End If
                        If hargaDatabase <> item.Harga Then
                            Throw New InvalidOperationException("Harga produk '" & item.Nama & "' sudah berubah di database. Muat ulang halaman pesanan sebelum menyimpan.")
                        End If

                        Dim subtotal As Decimal = hargaDatabase * item.Qty
                        Const sqlDetail As String =
                            "INSERT INTO detail_pesanan " &
                            "(id_pesanan, id_produk, jumlah, harga_satuan, subtotal) " &
                            "VALUES (@pesanan, @produk, @jumlah, @harga, @subtotal)"
                        Using cmdDetail As New MySqlCommand(sqlDetail, conn, trans)
                            cmdDetail.Parameters.AddWithValue("@pesanan", idPesanan)
                            cmdDetail.Parameters.AddWithValue("@produk", item.IdProduk)
                            cmdDetail.Parameters.AddWithValue("@jumlah", item.Qty)
                            cmdDetail.Parameters.AddWithValue("@harga", hargaDatabase)
                            cmdDetail.Parameters.AddWithValue("@subtotal", subtotal)
                            cmdDetail.ExecuteNonQuery()
                        End Using
                        total += subtotal
                    Next

                    If pembayaranAwal < 0D OrElse pembayaranAwal > total Then
                        Throw New ArgumentException("Nominal pembayaran awal tidak valid.")
                    End If

                    Const sqlTotal As String =
                        "UPDATE pesanan SET total_harga = @total WHERE id_pesanan = @pesanan"
                    Using cmdTotal As New MySqlCommand(sqlTotal, conn, trans)
                        cmdTotal.Parameters.AddWithValue("@total", total)
                        cmdTotal.Parameters.AddWithValue("@pesanan", idPesanan)
                        cmdTotal.ExecuteNonQuery()
                    End Using

                    SimpanPembayaranAwal(conn, trans, idPesanan, pembayaranAwal, total, metodePembayaran, tanggalPesan)
                    trans.Commit()
                    Return idPesanan
                Catch
                    Try
                        trans.Rollback()
                    Catch
                    End Try
                    Throw
                End Try
            End Using
        End Using
    End Function

    Public Function SimpanPesananCustom(
        namaPelanggan As String,
        noHP As String,
        tanggalPesan As Date,
        tanggalAmbil As Date,
        jamAmbil As TimeSpan,
        idKategori As Integer,
        ukuran As String,
        warnaTema As String,
        tulisan As String,
        fotoReferensi As String,
        catatanPelanggan As String,
        estimasiHarga As Decimal,
        Optional pembayaranAwal As Decimal = 0D,
        Optional metodePembayaran As String = "Tunai"
    ) As Integer

        If idKategori <= 0 Then Throw New ArgumentException("Kategori pesanan custom belum dipilih.")
        If String.IsNullOrWhiteSpace(ukuran) Then Throw New ArgumentException("Ukuran pesanan wajib diisi.")
        If estimasiHarga <= 0D Then Throw New ArgumentException("Estimasi harga harus lebih dari nol.")
        If tanggalAmbil.Date < tanggalPesan.Date Then Throw New ArgumentException("Tanggal ambil tidak boleh sebelum tanggal pesan.")
        If pembayaranAwal < 0D OrElse pembayaranAwal > estimasiHarga Then
            Throw New ArgumentException("Nominal pembayaran awal tidak valid.")
        End If

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Using trans As MySqlTransaction = conn.BeginTransaction()
                Try
                    Dim idPelanggan As Integer = CariAtauBuatPelanggan(conn, trans, namaPelanggan, noHP)

                    Const sqlPesanan As String =
                        "INSERT INTO pesanan " &
                        "(id_pelanggan, tanggal_pesan, tanggal_ambil, jam_ambil, status_pesanan, total_harga) " &
                        "VALUES (@pelanggan, @tanggal_pesan, @tanggal_ambil, @jam, 'Menunggu', @total)"
                    Dim idPesanan As Integer
                    Using cmd As New MySqlCommand(sqlPesanan, conn, trans)
                        cmd.Parameters.AddWithValue("@pelanggan", idPelanggan)
                        cmd.Parameters.AddWithValue("@tanggal_pesan", tanggalPesan)
                        cmd.Parameters.AddWithValue("@tanggal_ambil", tanggalAmbil.Date)
                        cmd.Parameters.AddWithValue("@jam", jamAmbil)
                        cmd.Parameters.AddWithValue("@total", estimasiHarga)
                        cmd.ExecuteNonQuery()
                        idPesanan = Convert.ToInt32(cmd.LastInsertedId)
                    End Using

                    Const sqlCustom As String =
                        "INSERT INTO custom_pesanan " &
                        "(id_pesanan, id_kategori, ukuran, warna_tema, tulisan, foto_referensi, notes_pelanggan, estimasi_harga) " &
                        "VALUES (@pesanan, @kategori, @ukuran, @warna, @tulisan, @foto, @catatan, @harga)"
                    Using cmdCustom As New MySqlCommand(sqlCustom, conn, trans)
                        cmdCustom.Parameters.AddWithValue("@pesanan", idPesanan)
                        cmdCustom.Parameters.AddWithValue("@kategori", idKategori)
                        cmdCustom.Parameters.AddWithValue("@ukuran", ukuran.Trim())
                        cmdCustom.Parameters.AddWithValue("@warna", If(String.IsNullOrWhiteSpace(warnaTema), CType(DBNull.Value, Object), warnaTema.Trim()))
                        cmdCustom.Parameters.AddWithValue("@tulisan", If(String.IsNullOrWhiteSpace(tulisan), CType(DBNull.Value, Object), tulisan.Trim()))
                        cmdCustom.Parameters.AddWithValue("@foto", If(String.IsNullOrWhiteSpace(fotoReferensi), CType(DBNull.Value, Object), fotoReferensi.Trim()))
                        cmdCustom.Parameters.AddWithValue("@catatan", If(String.IsNullOrWhiteSpace(catatanPelanggan), CType(DBNull.Value, Object), catatanPelanggan.Trim()))
                        cmdCustom.Parameters.AddWithValue("@harga", estimasiHarga)
                        cmdCustom.ExecuteNonQuery()
                    End Using

                    SimpanPembayaranAwal(conn, trans, idPesanan, pembayaranAwal, estimasiHarga, metodePembayaran, tanggalPesan)
                    trans.Commit()
                    Return idPesanan
                Catch
                    Try
                        trans.Rollback()
                    Catch
                    End Try
                    Throw
                End Try
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Membuat satu nomor pesanan yang dapat berisi item reguler dan custom sekaligus.
    ''' Metode ini menjadi jalur penyimpanan untuk form pesanan gabungan.
    ''' </summary>
    Public Function SimpanPesananGabungan(
        namaPelanggan As String,
        noHP As String,
        tanggalPesan As Date,
        tanggalAmbil As Date,
        jamAmbil As TimeSpan,
        itemReguler As List(Of ItemKeranjang),
        itemCustom As List(Of ItemCustomKeranjang),
        Optional pembayaranAwal As Decimal = 0D,
        Optional metodePembayaran As String = "Tunai"
    ) As Integer

        If itemReguler Is Nothing Then itemReguler = New List(Of ItemKeranjang)()
        If itemCustom Is Nothing Then itemCustom = New List(Of ItemCustomKeranjang)()
        If itemReguler.Count = 0 AndAlso itemCustom.Count = 0 Then
            Throw New ArgumentException("Pesanan harus memiliki minimal satu item reguler atau custom.")
        End If
        If tanggalAmbil.Date < tanggalPesan.Date Then
            Throw New ArgumentException("Tanggal ambil tidak boleh sebelum tanggal pesan.")
        End If
        If itemReguler.Exists(Function(x) x Is Nothing OrElse x.IdProduk <= 0 OrElse x.Qty <= 0 OrElse x.Harga < 0D) Then
            Throw New ArgumentException("Ada item reguler yang tidak valid.")
        End If
        If itemCustom.Exists(Function(x) x Is Nothing OrElse x.IdKategori <= 0 OrElse
                             String.IsNullOrWhiteSpace(x.Ukuran) OrElse x.EstimasiHarga <= 0D) Then
            Throw New ArgumentException("Ada item custom yang belum lengkap atau memiliki harga tidak valid.")
        End If

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Using trans As MySqlTransaction = conn.BeginTransaction()
                Try
                    Dim idPelanggan As Integer = CariAtauBuatPelanggan(conn, trans, namaPelanggan, noHP)
                    Const sqlPesanan As String =
                        "INSERT INTO pesanan (id_pelanggan, tanggal_pesan, tanggal_ambil, jam_ambil, status_pesanan, total_harga) " &
                        "VALUES (@pelanggan, @tanggal_pesan, @tanggal_ambil, @jam, 'Menunggu', 0)"
                    Dim idPesanan As Integer
                    Using cmd As New MySqlCommand(sqlPesanan, conn, trans)
                        cmd.Parameters.AddWithValue("@pelanggan", idPelanggan)
                        cmd.Parameters.AddWithValue("@tanggal_pesan", tanggalPesan)
                        cmd.Parameters.AddWithValue("@tanggal_ambil", tanggalAmbil.Date)
                        cmd.Parameters.AddWithValue("@jam", jamAmbil)
                        cmd.ExecuteNonQuery()
                        idPesanan = Convert.ToInt32(cmd.LastInsertedId)
                    End Using

                    Dim total As Decimal = 0D
                    For Each item As ItemKeranjang In itemReguler
                        Dim hargaDatabase As Decimal
                        Dim statusProduk As String
                        Const sqlProduk As String =
                            "SELECT harga, status_produk FROM produk_roti WHERE id_produk = @id FOR UPDATE"
                        Using cmdProduk As New MySqlCommand(sqlProduk, conn, trans)
                            cmdProduk.Parameters.AddWithValue("@id", item.IdProduk)
                            Using rd As MySqlDataReader = cmdProduk.ExecuteReader()
                                If Not rd.Read() Then Throw New InvalidOperationException("Produk dengan ID " & item.IdProduk.ToString() & " tidak ditemukan.")
                                hargaDatabase = Convert.ToDecimal(rd("harga"))
                                statusProduk = rd("status_produk").ToString()
                            End Using
                        End Using
                        If statusProduk <> "Tersedia" Then Throw New InvalidOperationException("Produk '" & item.Nama & "' sedang tidak tersedia.")
                        If hargaDatabase <> item.Harga Then Throw New InvalidOperationException("Harga produk '" & item.Nama & "' sudah berubah. Muat ulang katalog.")

                        Dim subtotal As Decimal = hargaDatabase * item.Qty
                        Const sqlDetail As String =
                            "INSERT INTO detail_pesanan (id_pesanan, id_produk, jumlah, harga_satuan, subtotal) " &
                            "VALUES (@pesanan, @produk, @jumlah, @harga, @subtotal)"
                        Using cmdDetail As New MySqlCommand(sqlDetail, conn, trans)
                            cmdDetail.Parameters.AddWithValue("@pesanan", idPesanan)
                            cmdDetail.Parameters.AddWithValue("@produk", item.IdProduk)
                            cmdDetail.Parameters.AddWithValue("@jumlah", item.Qty)
                            cmdDetail.Parameters.AddWithValue("@harga", hargaDatabase)
                            cmdDetail.Parameters.AddWithValue("@subtotal", subtotal)
                            cmdDetail.ExecuteNonQuery()
                        End Using
                        total += subtotal
                    Next

                    For Each item As ItemCustomKeranjang In itemCustom
                        Const sqlCustom As String =
                            "INSERT INTO custom_pesanan " &
                            "(id_pesanan, id_kategori, ukuran, warna_tema, tulisan, foto_referensi, notes_pelanggan, estimasi_harga) " &
                            "VALUES (@pesanan, @kategori, @ukuran, @warna, @tulisan, @foto, @catatan, @harga)"
                        Using cmdCustom As New MySqlCommand(sqlCustom, conn, trans)
                            cmdCustom.Parameters.AddWithValue("@pesanan", idPesanan)
                            cmdCustom.Parameters.AddWithValue("@kategori", item.IdKategori)
                            cmdCustom.Parameters.AddWithValue("@ukuran", item.Ukuran.Trim())
                            cmdCustom.Parameters.AddWithValue("@warna", If(String.IsNullOrWhiteSpace(item.WarnaTema), CType(DBNull.Value, Object), item.WarnaTema.Trim()))
                            cmdCustom.Parameters.AddWithValue("@tulisan", If(String.IsNullOrWhiteSpace(item.Tulisan), CType(DBNull.Value, Object), item.Tulisan.Trim()))
                            cmdCustom.Parameters.AddWithValue("@foto", If(String.IsNullOrWhiteSpace(item.FotoReferensi), CType(DBNull.Value, Object), item.FotoReferensi.Trim()))
                            cmdCustom.Parameters.AddWithValue("@catatan", If(String.IsNullOrWhiteSpace(item.CatatanPelanggan), CType(DBNull.Value, Object), item.CatatanPelanggan.Trim()))
                            cmdCustom.Parameters.AddWithValue("@harga", item.EstimasiHarga)
                            cmdCustom.ExecuteNonQuery()
                        End Using
                        total += item.EstimasiHarga
                    Next

                    If pembayaranAwal < 0D OrElse pembayaranAwal > total Then
                        Throw New ArgumentException("Nominal pembayaran awal tidak valid.")
                    End If
                    Const sqlTotal As String = "UPDATE pesanan SET total_harga = @total WHERE id_pesanan = @id"
                    Using cmdTotal As New MySqlCommand(sqlTotal, conn, trans)
                        cmdTotal.Parameters.AddWithValue("@total", total)
                        cmdTotal.Parameters.AddWithValue("@id", idPesanan)
                        cmdTotal.ExecuteNonQuery()
                    End Using

                    SimpanPembayaranAwal(conn, trans, idPesanan, pembayaranAwal, total, metodePembayaran, tanggalPesan)
                    trans.Commit()
                    Return idPesanan
                Catch
                    Try
                        trans.Rollback()
                    Catch
                    End Try
                    Throw
                End Try
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Mengembalikan satu baris ringkasan per pesanan langsung dari MariaDB.
    ''' Pesanan yang memiliki item reguler DAN custom akan ditandai "Reguler + Custom".
    ''' </summary>
    Public Function AmbilRingkasanPesanan(Optional idPesanan As Integer = 0) As DataTable
        Dim hasil As New DataTable("RingkasanPesanan")
        Const sql As String =
            "SELECT CAST(p.id_pesanan AS CHAR) AS NomorPesanan, " &
            "pl.nama_pelanggan AS NamaPelanggan, pl.no_hp AS NoWA, " &
            "CASE " &
            " WHEN EXISTS(SELECT 1 FROM detail_pesanan d1 WHERE d1.id_pesanan = p.id_pesanan) " &
            "  AND EXISTS(SELECT 1 FROM custom_pesanan c1 WHERE c1.id_pesanan = p.id_pesanan) THEN 'Reguler + Custom' " &
            " WHEN EXISTS(SELECT 1 FROM detail_pesanan d2 WHERE d2.id_pesanan = p.id_pesanan) THEN 'Reguler' " &
            " WHEN EXISTS(SELECT 1 FROM custom_pesanan c2 WHERE c2.id_pesanan = p.id_pesanan) THEN 'Custom' " &
            " ELSE 'Tanpa Detail' END AS Jenis, " &
            "CONCAT_WS(', ', " &
            " NULLIF((SELECT GROUP_CONCAT(CONCAT(pr.nama_roti, ' x', dp.jumlah) ORDER BY dp.id_detail SEPARATOR ', ') " &
            "  FROM detail_pesanan dp INNER JOIN produk_roti pr ON pr.id_produk = dp.id_produk " &
            "  WHERE dp.id_pesanan = p.id_pesanan), ''), " &
            " NULLIF((SELECT GROUP_CONCAT(CONCAT('Custom - ', kr.nama_kategori, ' (', cp.ukuran, ')') ORDER BY cp.id_custom SEPARATOR ', ') " &
            "  FROM custom_pesanan cp INNER JOIN kategori_roti kr ON kr.id_kategori = cp.id_kategori " &
            "  WHERE cp.id_pesanan = p.id_pesanan), '') " &
            ") AS Produk, " &
            "(COALESCE((SELECT SUM(dp2.jumlah) FROM detail_pesanan dp2 WHERE dp2.id_pesanan = p.id_pesanan), 0) + " &
            " COALESCE((SELECT COUNT(*) FROM custom_pesanan cp2 WHERE cp2.id_pesanan = p.id_pesanan), 0)) AS Jumlah, " &
            "p.total_harga AS TotalTagihan, p.tanggal_pesan AS TanggalPesan, p.tanggal_ambil AS TanggalAmbil, " &
            "COALESCE(DATE_FORMAT(p.jam_ambil, '%H:%i'), '') AS JamAmbil, p.status_pesanan AS Status, " &
            "COALESCE((SELECT GROUP_CONCAT(CONCAT_WS(' / ', NULLIF(cp3.warna_tema, ''), NULLIF(cp3.tulisan, ''), NULLIF(cp3.notes_pelanggan, '')) " &
            " ORDER BY cp3.id_custom SEPARATOR ' | ') FROM custom_pesanan cp3 WHERE cp3.id_pesanan = p.id_pesanan), '') AS Catatan, " &
            "COALESCE((SELECT GROUP_CONCAT(cp4.foto_referensi ORDER BY cp4.id_custom SEPARATOR ';') " &
            " FROM custom_pesanan cp4 WHERE cp4.id_pesanan = p.id_pesanan), '') AS Referensi, " &
            "COALESCE((SELECT SUM(pb.jumlah_bayar) FROM pembayaran pb WHERE pb.id_pesanan = p.id_pesanan), 0) AS Dibayar, " &
            "GREATEST(p.total_harga - COALESCE((SELECT SUM(pb2.jumlah_bayar) FROM pembayaran pb2 WHERE pb2.id_pesanan = p.id_pesanan), 0), 0) AS SisaTagihan, " &
            "CASE " &
            " WHEN p.total_harga <= COALESCE((SELECT SUM(pb3.jumlah_bayar) FROM pembayaran pb3 WHERE pb3.id_pesanan = p.id_pesanan), 0) THEN 'Lunas' " &
            " WHEN COALESCE((SELECT SUM(pb4.jumlah_bayar) FROM pembayaran pb4 WHERE pb4.id_pesanan = p.id_pesanan), 0) > 0 THEN 'DP' " &
            " ELSE 'Belum Dibayar' END AS StatusPembayaran " &
            "FROM pesanan p INNER JOIN pelanggan pl ON pl.id_pelanggan = p.id_pelanggan " &
            "WHERE (@id = 0 OR p.id_pesanan = @id) " &
            "ORDER BY p.tanggal_pesan DESC, p.id_pesanan DESC"

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idPesanan)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(hasil)
                End Using
            End Using
        End Using
        Return hasil
    End Function

    Public Function AmbilTransaksiPembayaran() As DataTable
        Dim hasil As New DataTable("TransaksiPembayaran")
        Const sql As String =
            "SELECT id_pembayaran AS IDPembayaran, CAST(id_pesanan AS CHAR) AS NomorPesanan, " &
            "jumlah_bayar AS Jumlah, metode_pembayaran AS Metode, tanggal_bayar AS Tanggal " &
            "FROM pembayaran ORDER BY id_pembayaran DESC"
        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(hasil)
                End Using
            End Using
        End Using
        Return hasil
    End Function

    ' Mengambil semua path foto referensi dari setiap item custom pada satu pesanan.
    ' Satu pesanan dapat memiliki lebih dari satu item custom, sehingga path dikembalikan sebagai List.
    Public Function AmbilFotoReferensiPesanan(idPesanan As Integer) As List(Of String)
        Dim hasil As New List(Of String)()
        Const sql As String =
            "SELECT foto_referensi FROM custom_pesanan " &
            "WHERE id_pesanan = @id " &
            "AND foto_referensi IS NOT NULL " &
            "AND TRIM(foto_referensi) <> '' " &
            "ORDER BY id_custom"

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idPesanan)
                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        If rd("foto_referensi") IsNot DBNull.Value Then
                            Dim lokasi As String = rd("foto_referensi").ToString().Trim()
                            If lokasi <> String.Empty Then hasil.Add(lokasi)
                        End If
                    End While
                End Using
            End Using
        End Using

        Return hasil
    End Function

    Public Function AmbilItemPesanan(idPesanan As Integer) As List(Of ItemKeranjang)
        Dim hasil As New List(Of ItemKeranjang)()
        Const sql As String =
            "SELECT x.IdProduk, x.Nama, x.Harga, x.Qty FROM (" &
            " SELECT dp.id_produk AS IdProduk, pr.nama_roti AS Nama, dp.harga_satuan AS Harga, " &
            "  dp.jumlah AS Qty, dp.id_detail AS Urutan, 0 AS UrutJenis " &
            " FROM detail_pesanan dp INNER JOIN produk_roti pr ON pr.id_produk = dp.id_produk " &
            " WHERE dp.id_pesanan = @id " &
            " UNION ALL " &
            " SELECT 0 AS IdProduk, CONCAT('Custom - ', kr.nama_kategori, ' (', cp.ukuran, ')') AS Nama, " &
            "  cp.estimasi_harga AS Harga, 1 AS Qty, cp.id_custom AS Urutan, 1 AS UrutJenis " &
            " FROM custom_pesanan cp INNER JOIN kategori_roti kr ON kr.id_kategori = cp.id_kategori " &
            " WHERE cp.id_pesanan = @id " &
            ") AS x ORDER BY x.UrutJenis, x.Urutan"

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idPesanan)
                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        hasil.Add(New ItemKeranjang With {
                            .IdProduk = Convert.ToInt32(rd("IdProduk")),
                            .Nama = rd("Nama").ToString(),
                            .Harga = Convert.ToDecimal(rd("Harga")),
                            .Qty = Convert.ToInt32(rd("Qty"))
                        })
                    End While
                End Using
            End Using
        End Using
        Return hasil
    End Function

    Public Function HitungTotalDibayar(idPesanan As Integer) As Decimal
        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Const sql As String =
                "SELECT COALESCE(SUM(jumlah_bayar), 0) FROM pembayaran WHERE id_pesanan = @id"
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idPesanan)
                Dim nilai As Object = cmd.ExecuteScalar()
                If nilai Is Nothing OrElse nilai Is DBNull.Value Then Return 0D
                Return Convert.ToDecimal(nilai)
            End Using
        End Using
    End Function

    Public Sub UbahStatusPesanan(idPesanan As Integer, statusBaru As String)
        If Array.IndexOf(DaftarStatus, statusBaru) < 0 Then
            Throw New ArgumentException("Status pesanan tidak valid.")
        End If
        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Const sqlCek As String = "SELECT COUNT(*) FROM pesanan WHERE id_pesanan = @id"
            Using cmdCek As New MySqlCommand(sqlCek, conn)
                cmdCek.Parameters.AddWithValue("@id", idPesanan)
                If Convert.ToInt32(cmdCek.ExecuteScalar()) = 0 Then
                    Throw New InvalidOperationException("Pesanan tidak ditemukan.")
                End If
            End Using

            Const sql As String = "UPDATE pesanan SET status_pesanan = @status WHERE id_pesanan = @id"
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@status", statusBaru)
                cmd.Parameters.AddWithValue("@id", idPesanan)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Sub UbahItemPesanan(idPesanan As Integer, items As List(Of ItemKeranjang))
        If items Is Nothing OrElse items.Count = 0 Then
            Throw New ArgumentException("Pesanan harus memiliki minimal satu produk.")
        End If
        If items.Exists(Function(x) x Is Nothing OrElse x.IdProduk <= 0 OrElse x.Qty <= 0 OrElse x.Harga < 0D) Then
            Throw New ArgumentException("Ada item pesanan yang tidak valid.")
        End If

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Using trans As MySqlTransaction = conn.BeginTransaction()
                Try
                    Const sqlCek As String =
                        "SELECT p.status_pesanan, " &
                        "EXISTS(SELECT 1 FROM custom_pesanan cp WHERE cp.id_pesanan = p.id_pesanan) AS is_custom, " &
                        "COALESCE((SELECT SUM(pb.jumlah_bayar) FROM pembayaran pb WHERE pb.id_pesanan = p.id_pesanan), 0) AS sudah_dibayar " &
                        "FROM pesanan p WHERE p.id_pesanan = @id FOR UPDATE"
                    Dim status As String = String.Empty
                    Dim adaCustom As Boolean = False
                    Dim sudahDibayar As Decimal = 0D
                    Using cmdCek As New MySqlCommand(sqlCek, conn, trans)
                        cmdCek.Parameters.AddWithValue("@id", idPesanan)
                        Using rd As MySqlDataReader = cmdCek.ExecuteReader()
                            If Not rd.Read() Then Throw New InvalidOperationException("Pesanan tidak ditemukan.")
                            status = rd("status_pesanan").ToString()
                            adaCustom = Convert.ToInt32(rd("is_custom")) = 1
                            sudahDibayar = Convert.ToDecimal(rd("sudah_dibayar"))
                        End Using
                    End Using

                    If adaCustom Then
                        Throw New InvalidOperationException("Pesanan yang memiliki item custom atau campuran tidak dapat diubah melalui editor produk reguler.")
                    End If
                    If status = "Selesai" OrElse status = "Dibatalkan" Then
                        Throw New InvalidOperationException("Pesanan yang selesai atau dibatalkan tidak dapat diubah.")
                    End If

                    Dim total As Decimal = items.Sum(Function(item) item.Harga * item.Qty)
                    If sudahDibayar > total Then
                        Throw New InvalidOperationException("Total baru tidak boleh lebih kecil daripada jumlah pembayaran yang sudah diterima.")
                    End If

                    Const sqlHapus As String = "DELETE FROM detail_pesanan WHERE id_pesanan = @id"
                    Using cmdHapus As New MySqlCommand(sqlHapus, conn, trans)
                        cmdHapus.Parameters.AddWithValue("@id", idPesanan)
                        cmdHapus.ExecuteNonQuery()
                    End Using

                    ' Tulis ulang detail setelah seluruh validasi lolos.
                    For Each item As ItemKeranjang In items
                        Dim subtotal As Decimal = item.Harga * item.Qty
                        Const sqlTambah As String =
                            "INSERT INTO detail_pesanan (id_pesanan, id_produk, jumlah, harga_satuan, subtotal) " &
                            "VALUES (@pesanan, @produk, @jumlah, @harga, @subtotal)"
                        Using cmdTambah As New MySqlCommand(sqlTambah, conn, trans)
                            cmdTambah.Parameters.AddWithValue("@pesanan", idPesanan)
                            cmdTambah.Parameters.AddWithValue("@produk", item.IdProduk)
                            cmdTambah.Parameters.AddWithValue("@jumlah", item.Qty)
                            cmdTambah.Parameters.AddWithValue("@harga", item.Harga)
                            cmdTambah.Parameters.AddWithValue("@subtotal", subtotal)
                            cmdTambah.ExecuteNonQuery()
                        End Using
                    Next

                    Const sqlUpdate As String = "UPDATE pesanan SET total_harga = @total WHERE id_pesanan = @id"
                    Using cmdUpdate As New MySqlCommand(sqlUpdate, conn, trans)
                        cmdUpdate.Parameters.AddWithValue("@total", total)
                        cmdUpdate.Parameters.AddWithValue("@id", idPesanan)
                        cmdUpdate.ExecuteNonQuery()
                    End Using

                    trans.Commit()
                Catch
                    Try
                        trans.Rollback()
                    Catch
                    End Try
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Public Sub CatatPembayaran(idPesanan As Integer, jumlah As Decimal,
                               metode As String, tanggal As Date)
        If jumlah <= 0D Then Throw New ArgumentException("Nominal pembayaran harus lebih dari nol.")
        If Not MetodePembayaranValid(metode) Then Throw New ArgumentException("Metode pembayaran tidak valid.")

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Using trans As MySqlTransaction = conn.BeginTransaction()
                Try
                    Const sqlPesanan As String =
                        "SELECT total_harga, status_pesanan FROM pesanan WHERE id_pesanan = @id FOR UPDATE"
                    Dim total As Decimal
                    Dim statusPesanan As String
                    Using cmdPesanan As New MySqlCommand(sqlPesanan, conn, trans)
                        cmdPesanan.Parameters.AddWithValue("@id", idPesanan)
                        Using rd As MySqlDataReader = cmdPesanan.ExecuteReader()
                            If Not rd.Read() Then Throw New InvalidOperationException("Pesanan tidak ditemukan.")
                            total = Convert.ToDecimal(rd("total_harga"))
                            statusPesanan = rd("status_pesanan").ToString()
                        End Using
                    End Using

                    If statusPesanan = "Dibatalkan" Then
                        Throw New InvalidOperationException("Pembayaran tidak dapat dicatat untuk pesanan yang dibatalkan.")
                    End If

                    Const sqlSudah As String =
                        "SELECT COALESCE(SUM(jumlah_bayar), 0) FROM pembayaran WHERE id_pesanan = @id"
                    Dim sudah As Decimal
                    Using cmdSudah As New MySqlCommand(sqlSudah, conn, trans)
                        cmdSudah.Parameters.AddWithValue("@id", idPesanan)
                        sudah = Convert.ToDecimal(cmdSudah.ExecuteScalar())
                    End Using

                    Dim sisa As Decimal = Math.Max(total - sudah, 0D)
                    If jumlah > sisa Then
                        Throw New InvalidOperationException("Nominal pembayaran melebihi sisa tagihan sebesar " & sisa.ToString("N0", CultureInfo.GetCultureInfo("id-ID")) & ".")
                    End If

                    Const sqlTambah As String =
                        "INSERT INTO pembayaran (id_pesanan, tanggal_bayar, jumlah_bayar, metode_pembayaran, status_pembayaran) " &
                        "VALUES (@id, @tanggal, @jumlah, @metode, @status)"
                    Using cmdTambah As New MySqlCommand(sqlTambah, conn, trans)
                        cmdTambah.Parameters.AddWithValue("@id", idPesanan)
                        cmdTambah.Parameters.AddWithValue("@tanggal", tanggal)
                        cmdTambah.Parameters.AddWithValue("@jumlah", jumlah)
                        cmdTambah.Parameters.AddWithValue("@metode", metode)
                        cmdTambah.Parameters.AddWithValue("@status", If(sudah + jumlah >= total, "Lunas", "DP"))
                        cmdTambah.ExecuteNonQuery()
                    End Using

                    trans.Commit()
                Catch
                    Try
                        trans.Rollback()
                    Catch
                    End Try
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Public Function AmbilProdukTerlaris() As DataTable
        Dim hasil As New DataTable("ProdukTerlaris")
        Const sql As String =
            "SELECT pr.nama_roti AS NamaProduk, SUM(dp.jumlah) AS Qty " &
            "FROM detail_pesanan dp " &
            "INNER JOIN pesanan p ON p.id_pesanan = dp.id_pesanan " &
            "INNER JOIN produk_roti pr ON pr.id_produk = dp.id_produk " &
            "WHERE p.status_pesanan <> 'Dibatalkan' " &
            "GROUP BY pr.id_produk, pr.nama_roti " &
            "ORDER BY Qty DESC, pr.nama_roti ASC LIMIT 5"
        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(hasil)
                End Using
            End Using
        End Using
        Return hasil
    End Function

    ''' <summary>
    ''' Penjualan per jenis mengambil subtotal item, sehingga satu pesanan yang
    ''' berisi reguler dan custom dapat terbagi ke dua kelompok tanpa menggandakan total.
    ''' </summary>
    Public Function HitungPenjualan(dari As Date, sampai As Date, Optional jenis As String = "") As Decimal
        Dim sql As String
        Select Case jenis
            Case "Reguler"
                sql = "SELECT COALESCE(SUM(dp.subtotal), 0) FROM pesanan p " &
                      "INNER JOIN detail_pesanan dp ON dp.id_pesanan = p.id_pesanan " &
                      "WHERE p.status_pesanan <> 'Dibatalkan' AND p.tanggal_pesan >= @dari AND p.tanggal_pesan < @sampai"
            Case "Custom"
                sql = "SELECT COALESCE(SUM(cp.estimasi_harga), 0) FROM pesanan p " &
                      "INNER JOIN custom_pesanan cp ON cp.id_pesanan = p.id_pesanan " &
                      "WHERE p.status_pesanan <> 'Dibatalkan' AND p.tanggal_pesan >= @dari AND p.tanggal_pesan < @sampai"
            Case Else
                sql = "SELECT COALESCE(SUM(p.total_harga), 0) FROM pesanan p " &
                      "WHERE p.status_pesanan <> 'Dibatalkan' AND p.tanggal_pesan >= @dari AND p.tanggal_pesan < @sampai"
        End Select

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@dari", dari.Date)
                cmd.Parameters.AddWithValue("@sampai", sampai.Date.AddDays(1))
                Dim nilai As Object = cmd.ExecuteScalar()
                If nilai Is Nothing OrElse nilai Is DBNull.Value Then Return 0D
                Return Convert.ToDecimal(nilai)
            End Using
        End Using
    End Function

End Module

''' <summary>Dialog helper nominal pembayaran yang dipisahkan dari modul penyimpanan lama.</summary>
Public Module DialogBantu

    Public Function TanyaNominal(pertanyaan As String, judul As String,
                                 maksimal As Decimal, bolehKosong As Boolean) As Decimal?
        Do
            Dim teks As String = Microsoft.VisualBasic.Interaction.InputBox(pertanyaan, judul, "")
            If teks Is Nothing OrElse (teks = "" AndAlso Not bolehKosong) Then Return Nothing
            If teks.Trim() = "" Then Return 0D

            Dim nilai As Decimal
            If Decimal.TryParse(teks.Trim(), NumberStyles.Number,
                                CultureInfo.GetCultureInfo("id-ID"), nilai) AndAlso
               nilai >= 0D AndAlso nilai <= maksimal Then
                Return nilai
            End If

            MessageBox.Show("Masukkan angka antara 0 dan " & Tema.Rupiah(maksimal) & ".",
                            "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Loop
    End Function

End Module