Option Strict On
Option Explicit On

Imports System.Data
Imports System.Windows.Forms
Imports System.Globalization
Imports System.Linq
Imports MySqlConnector

Public Class UcLaporanPenjualan

    Private sedangMuat As Boolean = True
    Private sedangAturTanggal As Boolean = False
    Private laporanAktif As RptLaporanPenjualan
    Private dataLaporanAktif As DataSet

    Private ReadOnly budayaId As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

    ' ============================================================
    ' MODEL DATA LAPORAN
    ' ============================================================

    Private Class FilterProdukItem
        Public Property Jenis As String = "Semua"
        Public Property IdProduk As Integer = 0
        Public Property IdKategori As Integer = 0
        Public Property NamaTampilan As String = "Semua Produk"

        Public Overrides Function ToString() As String
            Return NamaTampilan
        End Function
    End Class

    Private Class LaporanPesanan
        Public Property IdPesanan As Integer
        Public Property NomorPesanan As String = ""
        Public Property TanggalPesan As DateTime
        Public Property TanggalAmbil As DateTime
        Public Property JamAmbil As String = ""
        Public Property NamaPelanggan As String = ""
        Public Property NoWA As String = ""
        Public Property Alamat As String = ""
        Public Property Status As String = ""
        Public Property Catatan As String = ""
        Public Property TotalHargaAsli As Decimal
        Public Property DibayarAsli As Decimal

        ' Nilai yang ditampilkan pada laporan setelah filter diterapkan.
        Public Property TotalTagihan As Decimal
        Public Property Dibayar As Decimal
        Public Property Sisa As Decimal
        Public Property Jenis As String = ""
        Public Property Produk As String = ""
        Public Property Jumlah As Integer
        Public Property StatusPembayaran As String = ""
    End Class

    Private Class LaporanItem
        Public Property IdPesanan As Integer
        Public Property IdItem As Integer
        Public Property Jenis As String = ""
        Public Property IdProduk As Integer
        Public Property IdKategori As Integer
        Public Property KategoriProduk As String = ""
        Public Property NamaProduk As String = ""
        Public Property Ukuran As String = ""
        Public Property WarnaTema As String = ""
        Public Property Tulisan As String = ""
        Public Property CatatanProduk As String = ""
        Public Property Jumlah As Integer
        Public Property HargaSatuan As Decimal
        Public Property Subtotal As Decimal
    End Class

    ' ============================================================
    ' LOAD DAN INISIALISASI FILTER
    ' ============================================================

    Private menataFilter As Boolean

    Private Sub TataFilterRingkas(sender As Object, e As EventArgs)
        If menataFilter OrElse Me.IsDisposed OrElse Me.Disposing Then Return
        Dim lebar As Integer = pnlFilter.ClientSize.Width
        If lebar <= 0 Then Return

        menataFilter = True
        Me.SuspendLayout()
        pnlFilter.SuspendLayout()
        Try
            Dim labelFilter As Label() = {lblPeriode, lblDari, lblSampai, lblDasar,
                                          lblProduk, lblJenis, lblStatus}
            Dim isian As Control() = {cmbPeriode, dtpDari, dtpSampai, cmbDasar,
                                      cmbProduk, cmbJenis, cmbStatus}
            Dim unit As Integer = Math.Max(1, lblPeriode.PreferredSize.Height)
            Dim tepi As Integer = unit
            Dim sela As Integer = Math.Max(6, unit \ 2)
            Dim jarak As Integer = Math.Max(2, unit \ 8)
            Dim tinggiLabel As Integer = 0
            Dim tinggiInput As Integer = 0
            Dim minimum As Integer = TextRenderer.MeasureText("Mingguan", cmbPeriode.Font).Width + 2 * unit
            minimum = Math.Max(minimum, TextRenderer.MeasureText("Tanggal Ambil", cmbDasar.Font).Width + 2 * unit)
            minimum = Math.Max(minimum, TextRenderer.MeasureText("Siap Diambil", cmbStatus.Font).Width + 2 * unit)
            minimum = Math.Max(minimum, TextRenderer.MeasureText("Semua Jenis", cmbJenis.Font).Width + 2 * unit)
            minimum = Math.Max(minimum, TextRenderer.MeasureText("Semua Produk", cmbProduk.Font).Width + 2 * unit)
            minimum = Math.Max(minimum, TextRenderer.MeasureText("00/00/0000", dtpDari.Font).Width + 3 * unit)
            For i As Integer = 0 To isian.Length - 1
                tinggiLabel = Math.Max(tinggiLabel, labelFilter(i).PreferredSize.Height)
                tinggiInput = Math.Max(tinggiInput, isian(i).Height)
                minimum = Math.Max(minimum, labelFilter(i).PreferredSize.Width + sela)
            Next
            Dim ruang As Integer = Math.Max(1, lebar - 2 * tepi)
            Dim kolom As Integer = Math.Max(1, Math.Min(4, (ruang + sela) \ (minimum + sela)))
            Dim langkah As Integer = (ruang + sela) \ kolom
            Dim tinggiBaris As Integer = tinggiLabel + jarak + tinggiInput + sela
            For i As Integer = 0 To isian.Length - 1
                Dim x As Integer = tepi + (i Mod kolom) * langkah
                Dim y As Integer = sela + (i \ kolom) * tinggiBaris
                Dim w As Integer = Math.Max(1, langkah - sela)
                labelFilter(i).Location = New System.Drawing.Point(x, y)
                isian(i).SetBounds(x, y + tinggiLabel + jarak, w, isian(i).Height)
            Next
            Dim posisi As Integer = isian.Length
            Dim kiri As Integer = tepi + (posisi Mod kolom) * langkah
            Dim atas As Integer = sela + (posisi \ kolom) * tinggiBaris
            Dim sisa As Integer = Math.Max(1, lebar - tepi - kiri)
            Dim tinggiCek As Integer = Math.Max(tinggiInput,
                TextRenderer.MeasureText(chkSertakanBatal.Text, chkSertakanBatal.Font,
                    New System.Drawing.Size(Math.Max(1, sisa - 2 * unit), Integer.MaxValue),
                    TextFormatFlags.WordBreak).Height + jarak * 2)
            If posisi Mod kolom <> 0 Then
                atas += Math.Max(0, tinggiBaris - sela - tinggiCek)
            End If
            chkSertakanBatal.SetBounds(kiri, atas, sisa, tinggiCek)
            pnlFilter.Height = atas + tinggiCek + sela
            pnlReportHost.Padding = New Padding(tepi, sela, tepi, sela)
            cmbProduk.DropDownWidth = Math.Max(cmbProduk.Width, minimum * 2)
        Finally
            pnlFilter.ResumeLayout(True)
            Me.ResumeLayout(True)
            menataFilter = False
        End Try
    End Sub

    Private Sub UcLaporanPenjualan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Me.DesignMode Then Return

        RemoveHandler pnlFilter.SizeChanged, AddressOf TataFilterRingkas
        AddHandler pnlFilter.SizeChanged, AddressOf TataFilterRingkas
        TataFilterRingkas(Me, EventArgs.Empty)

        sedangMuat = True

        cmbPeriode.Items.Clear()
        cmbPeriode.Items.AddRange(New Object() {
            "Harian", "Mingguan", "Bulanan", "Tahunan", "Kustom"
        })

        cmbDasar.Items.Clear()
        cmbDasar.Items.AddRange(New Object() {"Tanggal Pesan", "Tanggal Ambil"})

        cmbJenis.Items.Clear()
        cmbJenis.Items.AddRange(New Object() {"Semua Jenis", "Reguler", "Custom"})

        cmbStatus.Items.Clear()
        cmbStatus.Items.AddRange(New Object() {
            "Semua Status", "Menunggu", "Diproses",
            "Siap Diambil", "Selesai", "Dibatalkan"
        })

        cmbPeriode.SelectedItem = "Bulanan"
        cmbDasar.SelectedIndex = 0
        cmbJenis.SelectedIndex = 0
        cmbStatus.SelectedIndex = 0

        Try
            MuatFilterProduk()
            TerapkanPeriode()
            sedangMuat = False
            MuatLaporan()
        Catch ex As Exception
            sedangMuat = False
            MessageBox.Show(
                "Halaman laporan gagal disiapkan." & vbCrLf & vbCrLf & ex.Message,
                "Kesalahan Laporan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        End Try
    End Sub

    ' Produk reguler diambil dari produk_roti.
    ' Pilihan custom diambil dari kategori_roti karena custom_pesanan
    ' menyimpan id_kategori, bukan id_produk.
    Private Sub MuatFilterProduk()
        cmbProduk.BeginUpdate()
        Try
            cmbProduk.Items.Clear()
            cmbProduk.Items.Add(New FilterProdukItem With {
                .Jenis = "Semua",
                .NamaTampilan = "Semua Produk"
            })

            Using conn As MySqlConnection = Koneksi.GetConnection()
                conn.Open()

                Const sqlReguler As String =
                    "SELECT id_produk, nama_roti " &
                    "FROM produk_roti ORDER BY nama_roti"

                Using cmd As New MySqlCommand(sqlReguler, conn)
                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        While rd.Read()
                            cmbProduk.Items.Add(New FilterProdukItem With {
                                .Jenis = "Reguler",
                                .IdProduk = Convert.ToInt32(rd("id_produk")),
                                .NamaTampilan = rd("nama_roti").ToString()
                            })
                        End While
                    End Using
                End Using

                Const sqlKategori As String =
                    "SELECT id_kategori, nama_kategori " &
                    "FROM kategori_roti ORDER BY nama_kategori"

                Using cmd As New MySqlCommand(sqlKategori, conn)
                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        While rd.Read()
                            cmbProduk.Items.Add(New FilterProdukItem With {
                                .Jenis = "Custom",
                                .IdKategori = Convert.ToInt32(rd("id_kategori")),
                                .NamaTampilan = "Custom - " & rd("nama_kategori").ToString()
                            })
                        End While
                    End Using
                End Using
            End Using

            If cmbProduk.Items.Count > 0 Then cmbProduk.SelectedIndex = 0
        Finally
            cmbProduk.EndUpdate()
        End Try
    End Sub

    ' ============================================================
    ' PERIODE DAN FILTER
    ' ============================================================

    Private Sub TerapkanPeriode()
        Dim hariIni As Date = Date.Today
        Dim dari As Date = hariIni
        Dim sampai As Date = hariIni

        Select Case cmbPeriode.Text

            Case "Harian"
                ' Mengambil transaksi hari ini.
                dari = hariIni
                sampai = hariIni

            Case "Mingguan"
                ' Senin pada minggu berjalan sampai hari ini.
                dari = hariIni.AddDays(-((CInt(hariIni.DayOfWeek) + 6) Mod 7))
                sampai = hariIni

            Case "Bulanan"
                ' Tanggal pertama pada bulan berjalan sampai hari ini.
                dari = New Date(hariIni.Year, hariIni.Month, 1)
                sampai = hariIni

            Case "Tahunan"
                ' Tanggal 1 Januari pada tahun berjalan sampai hari ini.
                dari = New Date(hariIni.Year, 1, 1)
                sampai = hariIni

            Case "Kustom"
                ' Tanggal ditentukan secara manual oleh pengguna.
                Return

            Case Else
                Return

        End Select

        sedangAturTanggal = True

        Try
            dtpDari.Value = dari
            dtpSampai.Value = sampai
        Finally
            sedangAturTanggal = False
        End Try

    End Sub

    ' Tampilkan rentang aktual pada field Ringkasan.Periode di Crystal Reports.
    Private Function FormatRentangTanggal(dari As Date, sampai As Date) As String
        If dari.Date = sampai.Date Then
            Return dari.ToString("d MMMM yyyy", budayaId)
        End If

        If dari.Year = sampai.Year AndAlso dari.Month = sampai.Month Then
            Return dari.ToString("%d", budayaId) & "–" &
                   sampai.ToString("d MMMM yyyy", budayaId)
        End If

        If dari.Year = sampai.Year Then
            Return dari.ToString("d MMMM", budayaId) & " – " &
                   sampai.ToString("d MMMM yyyy", budayaId)
        End If

        Return dari.ToString("d MMMM yyyy", budayaId) & " – " &
               sampai.ToString("d MMMM yyyy", budayaId)
    End Function

    Private Sub cmbPeriode_SelectedIndexChanged(
        sender As Object, e As EventArgs
    ) Handles cmbPeriode.SelectedIndexChanged

        If sedangMuat OrElse sedangAturTanggal Then Return

        TerapkanPeriode()
        MuatLaporan()
    End Sub

    Private Sub TanggalDiubah(
        sender As Object, e As EventArgs
    ) Handles dtpDari.ValueChanged, dtpSampai.ValueChanged

        If sedangMuat OrElse sedangAturTanggal Then Return

        sedangAturTanggal = True
        Try
            cmbPeriode.SelectedItem = "Kustom"
        Finally
            sedangAturTanggal = False
        End Try

        MuatLaporan()
    End Sub

    Private Sub FilterBerubah(
        sender As Object, e As EventArgs
    ) Handles cmbDasar.SelectedIndexChanged,
              cmbJenis.SelectedIndexChanged,
              cmbStatus.SelectedIndexChanged,
              cmbProduk.SelectedIndexChanged,
              chkSertakanBatal.CheckedChanged

        If sedangMuat Then Return
        MuatLaporan()
    End Sub

    ' ============================================================
    ' MUAT DATA DAN TAMPILKAN CRYSTAL REPORT
    ' ============================================================

    Private Sub MuatLaporan()
        If sedangMuat OrElse Me.IsDisposed Then Return

        If dtpDari.Value.Date > dtpSampai.Value.Date Then
            LepasLaporanAktif()
            MessageBox.Show(
                "Tanggal 'Dari' tidak boleh lebih besar dari tanggal 'Sampai'.",
                "Validasi Periode",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )
            Return
        End If

        Try
            Dim dataLaporan As DataSet = AmbilDataLaporan()
            TampilkanLaporan(dataLaporan)
        Catch ex As Exception
            LepasLaporanAktif()
            MessageBox.Show(
                "Gagal memuat laporan dari database MariaDB atau Crystal Reports." &
                vbCrLf & vbCrLf & ex.Message,
                "Kesalahan Laporan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        End Try
    End Sub

    Private Function AmbilDataLaporan() As DataSet
        Dim daftarPesanan As New List(Of LaporanPesanan)
        Dim daftarPesananTerpilih As New List(Of LaporanPesanan)
        Dim daftarItemTerpilih As New List(Of LaporanItem)

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()

            daftarPesanan = AmbilDaftarPesanan(conn)
            Dim itemPerPesanan As Dictionary(Of Integer, List(Of LaporanItem)) =
                AmbilItemPesanan(conn, daftarPesanan)

            Dim jenisFilter As String =
                If(cmbJenis.SelectedIndex > 0, cmbJenis.Text, String.Empty)
            Dim produkFilter As FilterProdukItem =
                TryCast(cmbProduk.SelectedItem, FilterProdukItem)

            Dim semuaJenisDanProduk As Boolean =
                String.IsNullOrEmpty(jenisFilter) AndAlso
                (produkFilter Is Nothing OrElse produkFilter.Jenis = "Semua")

            For Each pesanan As LaporanPesanan In daftarPesanan
                If Not itemPerPesanan.ContainsKey(pesanan.IdPesanan) Then Continue For

                Dim semuaItem As List(Of LaporanItem) = itemPerPesanan(pesanan.IdPesanan)
                Dim itemTerpilih As IEnumerable(Of LaporanItem) = semuaItem

                If Not String.IsNullOrEmpty(jenisFilter) Then
                    itemTerpilih = itemTerpilih.Where(
                        Function(x) String.Equals(x.Jenis, jenisFilter, StringComparison.OrdinalIgnoreCase)
                    )
                End If

                If produkFilter IsNot Nothing AndAlso produkFilter.Jenis <> "Semua" Then
                    If produkFilter.Jenis = "Reguler" Then
                        itemTerpilih = itemTerpilih.Where(
                            Function(x) x.Jenis = "Reguler" AndAlso x.IdProduk = produkFilter.IdProduk
                        )
                    ElseIf produkFilter.Jenis = "Custom" Then
                        itemTerpilih = itemTerpilih.Where(
                            Function(x) x.Jenis = "Custom" AndAlso x.IdKategori = produkFilter.IdKategori
                        )
                    End If
                End If

                Dim itemList As List(Of LaporanItem) = itemTerpilih.ToList()
                If itemList.Count = 0 Then Continue For

                Dim subtotalSemua As Decimal = semuaItem.Sum(Function(x) x.Subtotal)
                Dim subtotalTerpilih As Decimal = itemList.Sum(Function(x) x.Subtotal)
                If subtotalSemua <= 0D Then Continue For

                Dim totalTagihanAsli As Decimal =
                    If(pesanan.TotalHargaAsli > 0D, pesanan.TotalHargaAsli, subtotalSemua)
                Dim totalDibayarAsli As Decimal =
                    Math.Min(Math.Max(pesanan.DibayarAsli, 0D), totalTagihanAsli)

                Dim totalTagihanLaporan As Decimal
                Dim totalDibayarLaporan As Decimal

                If semuaJenisDanProduk Then
                    totalTagihanLaporan = totalTagihanAsli
                    totalDibayarLaporan = totalDibayarAsli
                Else
                    ' Saat laporan difilter ke jenis/produk tertentu, pembayaran
                    ' dialokasikan proporsional berdasarkan subtotal item terpilih.
                    totalTagihanLaporan = subtotalTerpilih
                    totalDibayarLaporan = Math.Round(
                        totalDibayarAsli * (subtotalTerpilih / subtotalSemua), 2
                    )
                    totalDibayarLaporan = Math.Min(totalDibayarLaporan, totalTagihanLaporan)
                End If

                Dim sisaLaporan As Decimal =
                    Math.Max(totalTagihanLaporan - totalDibayarLaporan, 0D)

                Dim statusPembayaran As String
                If totalTagihanLaporan <= 0D OrElse totalDibayarLaporan <= 0D Then
                    statusPembayaran = "Belum Dibayar"
                ElseIf totalDibayarLaporan >= totalTagihanLaporan Then
                    statusPembayaran = "Lunas"
                Else
                    statusPembayaran = "DP"
                End If

                Dim laporan As New LaporanPesanan With {
                    .IdPesanan = pesanan.IdPesanan,
                    .NomorPesanan = pesanan.NomorPesanan,
                    .TanggalPesan = pesanan.TanggalPesan,
                    .TanggalAmbil = pesanan.TanggalAmbil,
                    .JamAmbil = pesanan.JamAmbil,
                    .NamaPelanggan = pesanan.NamaPelanggan,
                    .NoWA = pesanan.NoWA,
                    .Alamat = pesanan.Alamat,
                    .Status = pesanan.Status,
                    .Catatan = String.Join(" | ", itemList.
                        Select(Function(x) x.CatatanProduk).
                        Where(Function(x) Not String.IsNullOrWhiteSpace(x)).
                        Distinct()),
                    .TotalHargaAsli = pesanan.TotalHargaAsli,
                    .DibayarAsli = pesanan.DibayarAsli,
                    .TotalTagihan = totalTagihanLaporan,
                    .Dibayar = totalDibayarLaporan,
                    .Sisa = sisaLaporan,
                    .Jenis = String.Join(", ", itemList.Select(Function(x) x.Jenis).Distinct()),
                    .Produk = String.Join(", ", itemList.Select(Function(x) x.NamaProduk).Distinct()),
                    .Jumlah = itemList.Sum(Function(x) x.Jumlah),
                    .StatusPembayaran = statusPembayaran
                }

                daftarPesananTerpilih.Add(laporan)
                daftarItemTerpilih.AddRange(itemList)
            Next
        End Using

        Return BuatDataSetLaporan(daftarPesananTerpilih, daftarItemTerpilih)
    End Function

    ' ============================================================
    ' QUERY PESANAN DARI MARIADB
    ' ============================================================

    Private Function AmbilDaftarPesanan(conn As MySqlConnection) As List(Of LaporanPesanan)
        Dim hasil As New List(Of LaporanPesanan)

        Dim kolomTanggal As String =
            If(cmbDasar.SelectedIndex = 1, "p.tanggal_ambil", "p.tanggal_pesan")

        Dim statusFilter As String =
            If(cmbStatus.SelectedIndex > 0, cmbStatus.Text, String.Empty)

        Dim sql As String =
            "SELECT p.id_pesanan, p.tanggal_pesan, p.tanggal_ambil, " &
            "p.jam_ambil, p.status_pesanan, p.total_harga, " &
            "pl.nama_pelanggan, pl.no_hp, pl.alamat, " &
            "COALESCE((SELECT SUM(pb.jumlah_bayar) " &
            "FROM pembayaran pb WHERE pb.id_pesanan = p.id_pesanan), 0) AS total_dibayar " &
            "FROM pesanan p " &
            "INNER JOIN pelanggan pl ON pl.id_pelanggan = p.id_pelanggan " &
            "WHERE " & kolomTanggal & " >= @dari " &
            "AND " & kolomTanggal & " < @sampaiEksklusif "

        If statusFilter <> String.Empty Then
            sql &= "AND p.status_pesanan = @status "
        ElseIf Not chkSertakanBatal.Checked Then
            sql &= "AND p.status_pesanan <> 'Dibatalkan' "
        End If

        sql &= "ORDER BY " & kolomTanggal & ", p.id_pesanan"

        Using cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.Add("@dari", MySqlDbType.DateTime).Value = dtpDari.Value.Date
            cmd.Parameters.Add("@sampaiEksklusif", MySqlDbType.DateTime).Value =
                dtpSampai.Value.Date.AddDays(1)

            If statusFilter <> String.Empty Then
                cmd.Parameters.AddWithValue("@status", statusFilter)
            End If

            cmd.CommandTimeout = 60

            Using rd As MySqlDataReader = cmd.ExecuteReader()
                While rd.Read()
                    Dim id As Integer = Convert.ToInt32(rd("id_pesanan"))
                    hasil.Add(New LaporanPesanan With {
                        .IdPesanan = id,
                        .NomorPesanan = id.ToString(CultureInfo.InvariantCulture),
                        .TanggalPesan = Convert.ToDateTime(rd("tanggal_pesan")),
                        .TanggalAmbil = Convert.ToDateTime(rd("tanggal_ambil")),
                        .JamAmbil = BacaTeks(rd, "jam_ambil"),
                        .NamaPelanggan = BacaTeks(rd, "nama_pelanggan"),
                        .NoWA = BacaTeks(rd, "no_hp"),
                        .Alamat = BacaTeks(rd, "alamat"),
                        .Status = BacaTeks(rd, "status_pesanan"),
                        .TotalHargaAsli = Convert.ToDecimal(rd("total_harga")),
                        .DibayarAsli = Convert.ToDecimal(rd("total_dibayar"))
                    })
                End While
            End Using
        End Using

        Return hasil
    End Function

    ' Ambil seluruh detail untuk daftar pesanan dalam batch agar tidak menjalankan
    ' satu query terpisah untuk setiap pesanan (menghindari pola N+1 query).
    Private Function AmbilItemPesanan(
        conn As MySqlConnection,
        daftarPesanan As List(Of LaporanPesanan)
    ) As Dictionary(Of Integer, List(Of LaporanItem))

        Dim hasil As New Dictionary(Of Integer, List(Of LaporanItem))
        If daftarPesanan.Count = 0 Then Return hasil

        Const ukuranBatch As Integer = 400

        For awal As Integer = 0 To daftarPesanan.Count - 1 Step ukuranBatch
            Dim batch As List(Of LaporanPesanan) =
                daftarPesanan.Skip(awal).Take(ukuranBatch).ToList()

            Dim parameterIds As New List(Of String)
            For i As Integer = 0 To batch.Count - 1
                parameterIds.Add("@id" & i.ToString(CultureInfo.InvariantCulture))
            Next

            Dim daftarParameter As String = String.Join(",", parameterIds)

            Dim sql As String =
                "SELECT dp.id_detail AS id_item, dp.id_pesanan, 'Reguler' AS jenis, " &
                "pr.id_produk, pr.id_kategori, COALESCE(kr.nama_kategori, '') AS kategori_produk, " &
                "pr.nama_roti AS nama_produk, '' AS ukuran, '' AS warna_tema, " &
                "'' AS tulisan, '' AS catatan_produk, dp.jumlah, " &
                "dp.harga_satuan, dp.subtotal " &
                "FROM detail_pesanan dp " &
                "INNER JOIN produk_roti pr ON pr.id_produk = dp.id_produk " &
                "LEFT JOIN kategori_roti kr ON kr.id_kategori = pr.id_kategori " &
                "WHERE dp.id_pesanan IN (" & daftarParameter & ") " &
                "UNION ALL " &
                "SELECT cp.id_custom AS id_item, cp.id_pesanan, 'Custom' AS jenis, " &
                "0 AS id_produk, cp.id_kategori, kr.nama_kategori AS kategori_produk, " &
                "CONCAT('Pesanan Custom - ', kr.nama_kategori) AS nama_produk, " &
                "cp.ukuran, COALESCE(cp.warna_tema, '') AS warna_tema, " &
                "COALESCE(cp.tulisan, '') AS tulisan, " &
                "COALESCE(cp.notes_pelanggan, '') AS catatan_produk, " &
                "1 AS jumlah, cp.estimasi_harga AS harga_satuan, " &
                "cp.estimasi_harga AS subtotal " &
                "FROM custom_pesanan cp " &
                "INNER JOIN kategori_roti kr ON kr.id_kategori = cp.id_kategori " &
                "WHERE cp.id_pesanan IN (" & daftarParameter & ") " &
                "ORDER BY id_pesanan, jenis, nama_produk"

            Using cmd As New MySqlCommand(sql, conn)
                For i As Integer = 0 To batch.Count - 1
                    cmd.Parameters.AddWithValue(parameterIds(i), batch(i).IdPesanan)
                Next

                cmd.CommandTimeout = 60

                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        Dim idPesanan As Integer = Convert.ToInt32(rd("id_pesanan"))
                        Dim item As New LaporanItem With {
                            .IdPesanan = idPesanan,
                            .IdItem = Convert.ToInt32(rd("id_item")),
                            .Jenis = BacaTeks(rd, "jenis"),
                            .IdProduk = Convert.ToInt32(rd("id_produk")),
                            .IdKategori = Convert.ToInt32(rd("id_kategori")),
                            .KategoriProduk = BacaTeks(rd, "kategori_produk"),
                            .NamaProduk = BacaTeks(rd, "nama_produk"),
                            .Ukuran = BacaTeks(rd, "ukuran"),
                            .WarnaTema = BacaTeks(rd, "warna_tema"),
                            .Tulisan = BacaTeks(rd, "tulisan"),
                            .CatatanProduk = BacaTeks(rd, "catatan_produk"),
                            .Jumlah = Convert.ToInt32(rd("jumlah")),
                            .HargaSatuan = Convert.ToDecimal(rd("harga_satuan")),
                            .Subtotal = Convert.ToDecimal(rd("subtotal"))
                        }

                        If Not hasil.ContainsKey(idPesanan) Then
                            hasil.Add(idPesanan, New List(Of LaporanItem))
                        End If

                        hasil(idPesanan).Add(item)
                    End While
                End Using
            End Using
        Next

        Return hasil
    End Function

    Private Function BacaTeks(rd As MySqlDataReader, namaKolom As String) As String
        Dim ordinal As Integer = rd.GetOrdinal(namaKolom)
        If rd.IsDBNull(ordinal) Then Return String.Empty
        Return Convert.ToString(rd.GetValue(ordinal), CultureInfo.InvariantCulture)
    End Function

    ' ============================================================
    ' BENTUK DATASET UNTUK CRYSTAL REPORTS
    ' ============================================================

    Private Function BuatDataSetLaporan(
        daftarPesanan As List(Of LaporanPesanan),
        daftarItem As List(Of LaporanItem)
    ) As DataSet

        Dim ds As New DataSet("DsLaporanPenjualan")
        ds.Locale = budayaId

        Dim dtRingkasan As DataTable = BuatTabelRingkasan()
        Dim dtPesanan As DataTable = BuatTabelPesanan()
        Dim dtDetail As DataTable = BuatTabelDetailPesanan()

        ds.Tables.Add(dtRingkasan)
        ds.Tables.Add(dtPesanan)
        ds.Tables.Add(dtDetail)

        Dim totalPenjualan As Decimal = daftarPesanan.Sum(Function(x) x.TotalTagihan)
        Dim totalDiterima As Decimal = daftarPesanan.Sum(Function(x) x.Dibayar)
        Dim sisaTagihan As Decimal = daftarPesanan.Sum(Function(x) x.Sisa)
        Dim jumlahItem As Integer = daftarItem.Sum(Function(x) x.Jumlah)

        Dim ringkasan As DataRow = dtRingkasan.NewRow()
        ringkasan("KunciRingkasan") = 1
        ringkasan("NamaUsaha") = "Fitry Homebakery"
        ringkasan("JudulLaporan") = "LAPORAN PENJUALAN"
        ringkasan("TanggalDari") = dtpDari.Value.Date
        ringkasan("TanggalSampai") = dtpSampai.Value.Date
        ringkasan("Berdasarkan") = cmbDasar.Text
        ringkasan("Periode") = FormatRentangTanggal(
            dtpDari.Value.Date, dtpSampai.Value.Date)
        ringkasan("FilterProduk") = If(cmbProduk.SelectedItem Is Nothing, "Semua Produk", cmbProduk.Text)
        ringkasan("FilterJenis") = cmbJenis.Text
        ringkasan("FilterStatus") = cmbStatus.Text
        ringkasan("SertakanDibatalkan") = chkSertakanBatal.Checked
        ringkasan("TanggalCetak") = DateTime.Now
        ringkasan("JumlahPesanan") = daftarPesanan.Count
        ringkasan("JumlahItem") = jumlahItem
        ringkasan("TotalPenjualan") = totalPenjualan
        ringkasan("TotalDiterima") = totalDiterima
        ringkasan("SisaTagihan") = sisaTagihan
        ringkasan("RataRataPesanan") =
            If(daftarPesanan.Count = 0, 0D, totalPenjualan / daftarPesanan.Count)
        dtRingkasan.Rows.Add(ringkasan)

        For Each p As LaporanPesanan In daftarPesanan
            Dim row As DataRow = dtPesanan.NewRow()
            row("KunciRingkasan") = 1
            row("IdPesanan") = p.IdPesanan
            row("NomorPesanan") = p.NomorPesanan
            row("TanggalPesan") = p.TanggalPesan
            row("TanggalAmbil") = p.TanggalAmbil
            row("JamAmbil") = p.JamAmbil
            row("NamaPelanggan") = p.NamaPelanggan
            row("NoWA") = p.NoWA
            row("Alamat") = p.Alamat
            row("StatusPesanan") = p.Status
            row("StatusPembayaran") = p.StatusPembayaran
            row("JenisPesanan") = p.Jenis
            row("DaftarProduk") = p.Produk
            row("JumlahItem") = p.Jumlah
            row("TotalTagihan") = p.TotalTagihan
            row("TotalDibayar") = p.Dibayar
            row("SisaTagihan") = p.Sisa
            row("CatatanPesanan") = p.Catatan
            dtPesanan.Rows.Add(row)
        Next

        Dim nomorBaris As Integer = 1
        For Each item As LaporanItem In daftarItem
            Dim row As DataRow = dtDetail.NewRow()
            row("IdBaris") = nomorBaris
            row("IdPesanan") = item.IdPesanan
            row("IdItem") = item.IdItem
            row("JenisProduk") = item.Jenis
            row("IdProduk") = item.IdProduk
            row("IdKategori") = item.IdKategori
            row("KategoriProduk") = item.KategoriProduk
            row("NamaProduk") = item.NamaProduk
            row("Ukuran") = item.Ukuran
            row("WarnaTema") = item.WarnaTema
            row("Tulisan") = item.Tulisan
            row("CatatanProduk") = item.CatatanProduk
            row("Jumlah") = item.Jumlah
            row("HargaSatuan") = item.HargaSatuan
            row("Subtotal") = item.Subtotal
            dtDetail.Rows.Add(row)
            nomorBaris += 1
        Next

        ' Hubungan tabel yang juga disediakan di DsLaporanPenjualan.xsd:
        ' Ringkasan (1) -> Pesanan (banyak) -> DetailPesanan (banyak).
        ds.Relations.Add(
            "Ringkasan_Pesanan",
            dtRingkasan.Columns("KunciRingkasan"),
            dtPesanan.Columns("KunciRingkasan"),
            True
        )

        ds.Relations.Add(
            "Pesanan_DetailPesanan",
            dtPesanan.Columns("IdPesanan"),
            dtDetail.Columns("IdPesanan"),
            True
        )

        Return ds
    End Function

    Private Function BuatTabelRingkasan() As DataTable
        Dim dt As New DataTable("Ringkasan")
        TambahKolom(dt, "KunciRingkasan", GetType(Integer))
        TambahKolom(dt, "NamaUsaha", GetType(String))
        TambahKolom(dt, "JudulLaporan", GetType(String))
        TambahKolom(dt, "TanggalDari", GetType(DateTime))
        TambahKolom(dt, "TanggalSampai", GetType(DateTime))
        TambahKolom(dt, "Berdasarkan", GetType(String))
        TambahKolom(dt, "Periode", GetType(String))
        TambahKolom(dt, "FilterProduk", GetType(String))
        TambahKolom(dt, "FilterJenis", GetType(String))
        TambahKolom(dt, "FilterStatus", GetType(String))
        TambahKolom(dt, "SertakanDibatalkan", GetType(Boolean))
        TambahKolom(dt, "TanggalCetak", GetType(DateTime))
        TambahKolom(dt, "JumlahPesanan", GetType(Integer))
        TambahKolom(dt, "JumlahItem", GetType(Integer))
        TambahKolom(dt, "TotalPenjualan", GetType(Decimal))
        TambahKolom(dt, "TotalDiterima", GetType(Decimal))
        TambahKolom(dt, "SisaTagihan", GetType(Decimal))
        TambahKolom(dt, "RataRataPesanan", GetType(Decimal))
        dt.PrimaryKey = New DataColumn() {dt.Columns("KunciRingkasan")}
        Return dt
    End Function

    Private Function BuatTabelPesanan() As DataTable
        Dim dt As New DataTable("Pesanan")
        TambahKolom(dt, "KunciRingkasan", GetType(Integer))
        TambahKolom(dt, "IdPesanan", GetType(Integer))
        TambahKolom(dt, "NomorPesanan", GetType(String))
        TambahKolom(dt, "TanggalPesan", GetType(DateTime))
        TambahKolom(dt, "TanggalAmbil", GetType(DateTime))
        TambahKolom(dt, "JamAmbil", GetType(String))
        TambahKolom(dt, "NamaPelanggan", GetType(String))
        TambahKolom(dt, "NoWA", GetType(String))
        TambahKolom(dt, "Alamat", GetType(String))
        TambahKolom(dt, "StatusPesanan", GetType(String))
        TambahKolom(dt, "StatusPembayaran", GetType(String))
        TambahKolom(dt, "JenisPesanan", GetType(String))
        TambahKolom(dt, "DaftarProduk", GetType(String))
        TambahKolom(dt, "JumlahItem", GetType(Integer))
        TambahKolom(dt, "TotalTagihan", GetType(Decimal))
        TambahKolom(dt, "TotalDibayar", GetType(Decimal))
        TambahKolom(dt, "SisaTagihan", GetType(Decimal))
        TambahKolom(dt, "CatatanPesanan", GetType(String))
        dt.PrimaryKey = New DataColumn() {dt.Columns("IdPesanan")}
        Return dt
    End Function

    Private Function BuatTabelDetailPesanan() As DataTable
        Dim dt As New DataTable("DetailPesanan")
        TambahKolom(dt, "IdBaris", GetType(Integer))
        TambahKolom(dt, "IdPesanan", GetType(Integer))
        TambahKolom(dt, "IdItem", GetType(Integer))
        TambahKolom(dt, "JenisProduk", GetType(String))
        TambahKolom(dt, "IdProduk", GetType(Integer))
        TambahKolom(dt, "IdKategori", GetType(Integer))
        TambahKolom(dt, "KategoriProduk", GetType(String))
        TambahKolom(dt, "NamaProduk", GetType(String))
        TambahKolom(dt, "Ukuran", GetType(String))
        TambahKolom(dt, "WarnaTema", GetType(String))
        TambahKolom(dt, "Tulisan", GetType(String))
        TambahKolom(dt, "CatatanProduk", GetType(String))
        TambahKolom(dt, "Jumlah", GetType(Integer))
        TambahKolom(dt, "HargaSatuan", GetType(Decimal))
        TambahKolom(dt, "Subtotal", GetType(Decimal))
        dt.PrimaryKey = New DataColumn() {dt.Columns("IdBaris")}
        Return dt
    End Function

    Private Sub TambahKolom(dt As DataTable, nama As String, tipe As Type)
        Dim kolom As DataColumn = dt.Columns.Add(nama, tipe)
        kolom.AllowDBNull = False
    End Sub

    ' ============================================================
    ' CRYSTAL REPORT VIEWER
    ' ============================================================

    Private Sub TampilkanLaporan(data As DataSet)
        LepasLaporanAktif()

        Dim reportBaru As New RptLaporanPenjualan()
        Try
            reportBaru.SetDataSource(data)
            CrystalReportViewer1.ReportSource = reportBaru
            CrystalReportViewer1.RefreshReport()
            laporanAktif = reportBaru
            dataLaporanAktif = data
        Catch
            reportBaru.Close()
            reportBaru.Dispose()
            Throw
        End Try
    End Sub

    Private Sub LepasLaporanAktif()
        Try
            CrystalReportViewer1.ReportSource = Nothing
        Catch
            ' Abaikan kegagalan melepas report ketika viewer sedang ditutup.
        End Try

        If laporanAktif IsNot Nothing Then
            Try
                laporanAktif.Close()
            Catch
            End Try

            laporanAktif.Dispose()
            laporanAktif = Nothing
        End If

        dataLaporanAktif = Nothing
    End Sub

    Private Sub UcLaporanPenjualan_Disposed(
        sender As Object, e As EventArgs
    ) Handles MyBase.Disposed
        LepasLaporanAktif()
    End Sub

End Class