
Imports MySqlConnector

Public Module PesananRepository

    Public Function CariAtauBuatPelanggan(
        conn As MySqlConnection,
        trans As MySqlTransaction,
        nama As String,
        noHP As String
    ) As Integer

        Dim idPelanggan As Integer = 0

        ' Cari pelanggan berdasarkan nomor HP
        Dim sqlCari As String =
            "SELECT id_pelanggan FROM pelanggan WHERE no_hp = @no_hp LIMIT 1"

        Using cmd As New MySqlCommand(sqlCari, conn, trans)
            cmd.Parameters.AddWithValue("@no_hp", noHP)

            Dim hasil = cmd.ExecuteScalar()

            If hasil IsNot Nothing AndAlso hasil IsNot DBNull.Value Then
                idPelanggan = Convert.ToInt32(hasil)

                ' Perbarui nama jika pelanggan sudah terdaftar
                Dim sqlUpdate As String =
                    "UPDATE pelanggan SET nama_pelanggan = @nama " &
                    "WHERE id_pelanggan = @id"

                Using cmdUpdate As New MySqlCommand(sqlUpdate, conn, trans)
                    cmdUpdate.Parameters.AddWithValue("@nama", nama)
                    cmdUpdate.Parameters.AddWithValue("@id", idPelanggan)
                    cmdUpdate.ExecuteNonQuery()
                End Using

                Return idPelanggan
            End If
        End Using

        ' Jika belum ada, tambahkan pelanggan baru
        Dim sqlTambah As String =
            "INSERT INTO pelanggan (nama_pelanggan, no_hp) " &
            "VALUES (@nama, @no_hp)"

        Using cmd As New MySqlCommand(sqlTambah, conn, trans)
            cmd.Parameters.AddWithValue("@nama", nama)
            cmd.Parameters.AddWithValue("@no_hp", noHP)
            cmd.ExecuteNonQuery()

            idPelanggan = Convert.ToInt32(cmd.LastInsertedId)
        End Using

        Return idPelanggan

    End Function


    Public Function SimpanPesananReguler(
        namaPelanggan As String,
        noHP As String,
        tanggalAmbil As Date,
        jamAmbil As TimeSpan,
        items As List(Of ItemKeranjang)
    ) As Integer

        If items Is Nothing OrElse items.Count = 0 Then
            Throw New Exception("Pesanan belum memiliki produk.")
        End If

        Using conn As MySqlConnection = GetConnection()
            conn.Open()

            Using trans As MySqlTransaction = conn.BeginTransaction()
                Try
                    ' 1. Cari atau buat pelanggan
                    Dim idPelanggan As Integer =
                        CariAtauBuatPelanggan(
                            conn, trans, namaPelanggan, noHP)

                    ' 2. Buat pesanan utama
                    Dim sqlPesanan As String =
                        "INSERT INTO pesanan " &
                        "(id_pelanggan, tanggal_ambil, jam_ambil, status_pesanan, total_harga) " &
                        "VALUES (@pelanggan, @tanggal, @jam, 'Menunggu', 0)"

                    Dim idPesanan As Integer

                    Using cmd As New MySqlCommand(sqlPesanan, conn, trans)
                        cmd.Parameters.AddWithValue("@pelanggan", idPelanggan)
                        cmd.Parameters.AddWithValue("@tanggal", tanggalAmbil.Date)
                        cmd.Parameters.AddWithValue("@jam", jamAmbil)

                        cmd.ExecuteNonQuery()
                        idPesanan = Convert.ToInt32(cmd.LastInsertedId)
                    End Using

                    ' 3. Simpan detail produk
                    Dim total As Decimal = 0

                    For Each item As ItemKeranjang In items

                        Dim subtotal As Decimal = item.Harga * item.Qty

                        Dim sqlDetail As String =
                            "INSERT INTO detail_pesanan " &
                            "(id_pesanan, id_produk, jumlah, harga_satuan, subtotal) " &
                            "VALUES (@pesanan, @produk, @jumlah, @harga, @subtotal)"

                        Using cmd As New MySqlCommand(sqlDetail, conn, trans)
                            cmd.Parameters.AddWithValue("@pesanan", idPesanan)
                            cmd.Parameters.AddWithValue("@produk", item.IdProduk)
                            cmd.Parameters.AddWithValue("@jumlah", item.Qty)
                            cmd.Parameters.AddWithValue("@harga", item.Harga)
                            cmd.Parameters.AddWithValue("@subtotal", subtotal)

                            cmd.ExecuteNonQuery()
                        End Using

                        total += subtotal
                    Next

                    ' 4. Perbarui total pesanan
                    Dim sqlTotal As String =
                        "UPDATE pesanan SET total_harga = @total " &
                        "WHERE id_pesanan = @pesanan"

                    Using cmd As New MySqlCommand(sqlTotal, conn, trans)
                        cmd.Parameters.AddWithValue("@total", total)
                        cmd.Parameters.AddWithValue("@pesanan", idPesanan)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' 5. Simpan semua perubahan
                    trans.Commit()

                    Return idPesanan

                Catch
                    trans.Rollback()
                    Throw
                End Try
            End Using
        End Using

    End Function

End Module