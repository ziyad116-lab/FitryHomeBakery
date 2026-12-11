
Imports System.Globalization
Imports System.IO
Imports ClosedXML.Excel
Imports MySqlConnector

Public Class UcLaporanPenjualan

    Private sedangMuat As Boolean = True
    Private sedangAturTanggal As Boolean = False

    Private hasil As New List(Of LaporanPesanan)
    Private daftarItem As New List(Of LaporanItem)
    Private ReadOnly budayaId As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

    Private Class LaporanPesanan
        Public Property IdPesanan As Integer
        Public Property NomorPesanan As String
        Public Property TanggalPesan As Date
        Public Property TanggalAmbil As Date
        Public Property JamAmbil As String
        Public Property NamaPelanggan As String
        Public Property NoWA As String
        Public Property Status As String
        Public Property Catatan As String
        Public Property TotalTagihan As Decimal
        Public Property TotalItem As Decimal
        Public Property Dibayar As Decimal
        Public Property Sisa As Decimal
        Public Property Jenis As String
        Public Property Produk As String
        Public Property Jumlah As Integer
        Public Property StatusPembayaran As String
    End Class

    Private Class LaporanItem
        Public Property IdPesanan As Integer
        Public Property Jenis As String
        Public Property NamaProduk As String
        Public Property Jumlah As Integer
        Public Property HargaSatuan As Decimal
        Public Property Subtotal As Decimal
    End Class

    ' ============================================================
    ' LOAD
    ' ============================================================

    Private Sub UcLaporanPenjualan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Me.DesignMode Then Return

        sedangMuat = True

        cmbPeriode.Items.Clear()
        cmbPeriode.Items.AddRange(New Object() {
            "Hari Ini", "Minggu Ini", "Bulan Ini", "Bulan Lalu",
            "3 Bulan Terakhir", "Tahun Ini", "Kustom"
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

        cmbPeriode.SelectedIndex = 2
        cmbDasar.SelectedIndex = 0
        cmbJenis.SelectedIndex = 0
        cmbStatus.SelectedIndex = 0

        SiapkanKolom()
        TerapkanPeriode()

        sedangMuat = False
        MuatLaporan()
    End Sub

    Private Sub SiapkanKolom()
        With dgvLaporan
            .Columns.Clear()

            .Columns.Add("colNomor", "No. Pesanan")
            .Columns.Add("colTglPesan", "Tgl Pesan")
            .Columns.Add("colTglAmbil", "Tgl Ambil")
            .Columns.Add("colPelanggan", "Pelanggan")
            .Columns.Add("colProduk", "Produk")
            .Columns.Add("colJumlah", "Jumlah")
            .Columns.Add("colTotal", "Total")
            .Columns.Add("colDibayar", "Dibayar")
            .Columns.Add("colSisa", "Sisa")
            .Columns.Add("colStatus", "Status")

            .Columns("colNomor").FillWeight = 80
            .Columns("colTglPesan").FillWeight = 80
            .Columns("colTglAmbil").FillWeight = 80
            .Columns("colPelanggan").FillWeight = 110
            .Columns("colProduk").FillWeight = 190
            .Columns("colJumlah").FillWeight = 55
            .Columns("colTotal").FillWeight = 90
            .Columns("colDibayar").FillWeight = 90
            .Columns("colSisa").FillWeight = 90
            .Columns("colStatus").FillWeight = 85

            For Each k In New String() {
                "colTglPesan", "colTglAmbil", "colJumlah", "colStatus"
            }
                .Columns(k).DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter
            Next

            For Each k In New String() {"colTotal", "colDibayar", "colSisa"}
                .Columns(k).DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight
            Next

            .Columns("colStatus").DefaultCellStyle.Font =
                New Font("Segoe UI", 9.0F, FontStyle.Bold)
        End With
    End Sub

    ' ============================================================
    ' PERIODE DAN FILTER
    ' ============================================================

    Private Sub TerapkanPeriode()
        Dim h As Date = Date.Today
        Dim dari As Date = h
        Dim sampai As Date = h

        Select Case cmbPeriode.Text
            Case "Hari Ini"

            Case "Minggu Ini"
                dari = h.AddDays(-((CInt(h.DayOfWeek) + 6) Mod 7))
                sampai = dari.AddDays(6)

            Case "Bulan Ini"
                dari = New Date(h.Year, h.Month, 1)
                sampai = dari.AddMonths(1).AddDays(-1)

            Case "Bulan Lalu"
                dari = New Date(h.Year, h.Month, 1).AddMonths(-1)
                sampai = dari.AddMonths(1).AddDays(-1)

            Case "3 Bulan Terakhir"
                dari = New Date(h.Year, h.Month, 1).AddMonths(-2)
                sampai = New Date(h.Year, h.Month, 1).AddMonths(1).AddDays(-1)

            Case "Tahun Ini"
                dari = New Date(h.Year, 1, 1)
                sampai = New Date(h.Year, 12, 31)

            Case Else
                Return
        End Select

        sedangAturTanggal = True
        dtpDari.Value = dari
        dtpSampai.Value = sampai
        sedangAturTanggal = False
    End Sub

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
        cmbPeriode.SelectedIndex = cmbPeriode.Items.Count - 1
        sedangAturTanggal = False

        MuatLaporan()
    End Sub

    Private Sub FilterBerubah(
        sender As Object, e As EventArgs
    ) Handles cmbDasar.SelectedIndexChanged,
              cmbJenis.SelectedIndexChanged,
              cmbStatus.SelectedIndexChanged,
              chkSertakanBatal.CheckedChanged

        If sedangMuat Then Return
        MuatLaporan()
    End Sub

    ' ============================================================
    ' AMBIL DATA LANGSUNG DARI MARIADB
    ' ============================================================

    Private Sub AmbilData()
        hasil.Clear()
        daftarItem.Clear()

        Dim dari As Date = dtpDari.Value.Date
        Dim sampai As Date = dtpSampai.Value.Date

        If dari > sampai Then Return

        Dim kolomTanggal As String =
            If(cmbDasar.SelectedIndex = 1, "p.tanggal_ambil", "p.tanggal_pesan")

        Dim jenisFilter As String =
            If(cmbJenis.SelectedIndex > 0, cmbJenis.Text, "")

        Dim statusFilter As String =
            If(cmbStatus.SelectedIndex > 0, cmbStatus.Text, "")

        Dim sqlPesanan As String =
            "SELECT p.id_pesanan, p.tanggal_pesan, p.tanggal_ambil, " &
            "p.jam_ambil, p.status_pesanan, p.total_harga, " &
            "pl.nama_pelanggan, pl.no_hp, " &
            "COALESCE((SELECT SUM(pb.jumlah_bayar) " &
            "FROM pembayaran pb WHERE pb.id_pesanan = p.id_pesanan), 0) AS dibayar " &
            "FROM pesanan p " &
            "INNER JOIN pelanggan pl ON pl.id_pelanggan = p.id_pelanggan " &
            "WHERE " & kolomTanggal & " >= @dari " &
            "AND " & kolomTanggal & " < @sampai "

        If statusFilter <> "" Then
            sqlPesanan &= "AND p.status_pesanan = @status "
        ElseIf Not chkSertakanBatal.Checked Then
            sqlPesanan &= "AND p.status_pesanan <> 'Dibatalkan' "
        End If

        sqlPesanan &= "ORDER BY " & kolomTanggal & ", p.id_pesanan"

        Using conn As MySqlConnection = Koneksi.GetConnection()
            conn.Open()

            Dim daftarPesanan As New List(Of LaporanPesanan)

            Using cmd As New MySqlCommand(sqlPesanan, conn)
                cmd.Parameters.AddWithValue("@dari", dari)
                cmd.Parameters.AddWithValue("@sampai", sampai.AddDays(1))

                If statusFilter <> "" Then
                    cmd.Parameters.AddWithValue("@status", statusFilter)
                End If

                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        Dim p As New LaporanPesanan With {
                            .IdPesanan = Convert.ToInt32(rd("id_pesanan")),
                            .NomorPesanan = rd("id_pesanan").ToString(),
                            .TanggalPesan = Convert.ToDateTime(rd("tanggal_pesan")),
                            .TanggalAmbil = Convert.ToDateTime(rd("tanggal_ambil")),
                            .JamAmbil = If(IsDBNull(rd("jam_ambil")), "", rd("jam_ambil").ToString()),
                            .NamaPelanggan = rd("nama_pelanggan").ToString(),
                            .NoWA = rd("no_hp").ToString(),
                            .Status = rd("status_pesanan").ToString(),
                            .TotalTagihan = Convert.ToDecimal(rd("total_harga")),
                            .Dibayar = Convert.ToDecimal(rd("dibayar"))
                        }

                        daftarPesanan.Add(p)
                    End While
                End Using
            End Using

            For Each p As LaporanPesanan In daftarPesanan
                Dim itemPesanan As New List(Of LaporanItem)

                Dim sqlItem As String =
                    "SELECT 'Reguler' AS jenis, pr.nama_roti AS nama_produk, " &
                    "dp.jumlah, dp.harga_satuan, dp.subtotal " &
                    "FROM detail_pesanan dp " &
                    "INNER JOIN produk_roti pr ON pr.id_produk = dp.id_produk " &
                    "WHERE dp.id_pesanan = @id " &
                    "UNION ALL " &
                    "SELECT 'Custom' AS jenis, " &
                    "CONCAT('Pesanan Custom - ', kr.nama_kategori) AS nama_produk, " &
                    "1 AS jumlah, cp.estimasi_harga AS harga_satuan, " &
                    "cp.estimasi_harga AS subtotal " &
                    "FROM custom_pesanan cp " &
                    "INNER JOIN kategori_roti kr ON kr.id_kategori = cp.id_kategori " &
                    "WHERE cp.id_pesanan = @id"

                Using cmdItem As New MySqlCommand(sqlItem, conn)
                    cmdItem.Parameters.AddWithValue("@id", p.IdPesanan)

                    Using rdItem As MySqlDataReader = cmdItem.ExecuteReader()
                        While rdItem.Read()
                            Dim item As New LaporanItem With {
                                .IdPesanan = p.IdPesanan,
                                .Jenis = rdItem("jenis").ToString(),
                                .NamaProduk = rdItem("nama_produk").ToString(),
                                .Jumlah = Convert.ToInt32(rdItem("jumlah")),
                                .HargaSatuan = Convert.ToDecimal(rdItem("harga_satuan")),
                                .Subtotal = Convert.ToDecimal(rdItem("subtotal"))
                            }

                            itemPesanan.Add(item)
                        End While
                    End Using
                End Using

                Dim itemTerpilih = itemPesanan.AsEnumerable()

                If jenisFilter <> "" Then
                    itemTerpilih = itemTerpilih.Where(
                        Function(x) x.Jenis = jenisFilter
                    )
                End If

                Dim itemList As List(Of LaporanItem) = itemTerpilih.ToList()

                If itemList.Count = 0 Then Continue For

                Dim subtotalJenis As Decimal =
                    itemList.Sum(Function(x) x.Subtotal)

                Dim subtotalSemua As Decimal =
                    itemPesanan.Sum(Function(x) x.Subtotal)

                If subtotalSemua <= 0D Then Continue For

                Dim totalDibayar As Decimal =
                    Math.Min(p.Dibayar, p.TotalTagihan)

                Dim proporsi As Decimal =
                    subtotalJenis / subtotalSemua

                p.TotalItem = subtotalJenis
                p.Dibayar = Math.Round(totalDibayar * proporsi, 2)
                p.TotalTagihan = subtotalJenis
                p.Sisa = Math.Max(p.TotalTagihan - p.Dibayar, 0D)

                p.Jenis = String.Join(", ",
                    itemList.Select(Function(x) x.Jenis).Distinct())

                p.Produk = String.Join(", ",
                    itemList.Select(Function(x) x.NamaProduk))

                p.Jumlah = itemList.Sum(Function(x) x.Jumlah)

                If totalDibayar >= Convert.ToDecimal(
                    daftarPesanan.First(Function(x) x.IdPesanan = p.IdPesanan).TotalTagihan
                ) Then
                    p.StatusPembayaran = "Lunas"
                ElseIf totalDibayar > 0D Then
                    p.StatusPembayaran = "DP"
                Else
                    p.StatusPembayaran = "Belum Dibayar"
                End If

                hasil.Add(p)
                daftarItem.AddRange(itemList)
            Next
        End Using
    End Sub

    ' ============================================================
    ' TAMPILKAN LAPORAN
    ' ============================================================

    Private Sub MuatLaporan()
        If sedangMuat Then Return

        Try
            AmbilData()

            dgvLaporan.Rows.Clear()

            Dim total As Decimal = 0D
            Dim diterima As Decimal = 0D
            Dim sisaTotal As Decimal = 0D

            For Each r As LaporanPesanan In hasil
                total += r.TotalTagihan
                diterima += r.Dibayar
                sisaTotal += r.Sisa

                dgvLaporan.Rows.Add(
                    r.NomorPesanan,
                    r.TanggalPesan.ToString("dd/MM/yyyy"),
                    r.TanggalAmbil.ToString("dd/MM/yyyy"),
                    r.NamaPelanggan,
                    r.Produk,
                    r.Jumlah,
                    Tema.Rupiah(r.TotalTagihan),
                    Tema.Rupiah(r.Dibayar),
                    Tema.Rupiah(r.Sisa),
                    r.Status
                )
            Next

            dgvLaporan.ClearSelection()

            lblNilaiTotalPenjualan.Text = Tema.Rupiah(total)
            lblNilaiJumlahPesanan.Text = hasil.Count.ToString()
            lblNilaiTotalDiterima.Text = Tema.Rupiah(diterima)
            lblNilaiSisaTagihan.Text = Tema.Rupiah(sisaTotal)

            If dtpDari.Value.Date > dtpSampai.Value.Date Then
                lblInfoData.Text =
                    "Tanggal 'Dari' tidak boleh lebih besar dari tanggal 'Sampai'."
                lblInfoData.ForeColor = Tema.Bahaya
            Else
                lblInfoData.Text =
                    "Menampilkan " & hasil.Count.ToString() & " pesanan  |  " &
                    dtpDari.Value.ToString("dd/MM/yyyy") & " s.d. " &
                    dtpSampai.Value.ToString("dd/MM/yyyy") &
                    "  |  berdasarkan " & cmbDasar.Text.ToLower()

                lblInfoData.ForeColor = Tema.TeksRedup
            End If

        Catch ex As Exception
            MessageBox.Show(
                "Gagal memuat laporan dari database MariaDB." &
                vbCrLf & vbCrLf & ex.Message,
                "Kesalahan Database",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        End Try
    End Sub

    Private Sub dgvLaporan_CellFormatting(
        sender As Object, e As DataGridViewCellFormattingEventArgs
    ) Handles dgvLaporan.CellFormatting

        If e.RowIndex < 0 OrElse e.Value Is Nothing Then Return
        If dgvLaporan.Columns(e.ColumnIndex).Name <> "colStatus" Then Return

        Select Case e.Value.ToString()
            Case "Selesai", "Siap Diambil"
                e.CellStyle.BackColor = Tema.LatarSukses
                e.CellStyle.ForeColor = Tema.Sukses

            Case "Dibatalkan"
                e.CellStyle.BackColor = Tema.LatarBahaya
                e.CellStyle.ForeColor = Tema.Bahaya

            Case Else
                e.CellStyle.BackColor = Tema.LatarPeringatan
                e.CellStyle.ForeColor = Tema.CoklatAksen
        End Select

        e.CellStyle.SelectionBackColor = e.CellStyle.BackColor
        e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor
    End Sub

    ' ============================================================
    ' EXPORT EXCEL
    ' ============================================================

    Private Sub btnUnduhExcel_Click(
        sender As Object, e As EventArgs
    ) Handles btnUnduhExcel.Click

        If dtpDari.Value.Date > dtpSampai.Value.Date Then
            MessageBox.Show(
                "Tanggal 'Dari' tidak boleh lebih besar dari tanggal 'Sampai'.",
                "Validasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )
            Return
        End If

        If hasil.Count = 0 Then
            MessageBox.Show(
                "Tidak ada pesanan pada periode dan filter ini, jadi belum ada yang bisa diunduh.",
                "Info",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )
            Return
        End If

        Using dlg As New SaveFileDialog With {
            .Title = "Simpan Laporan Penjualan",
            .Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            .FileName = "Laporan Penjualan " &
                dtpDari.Value.ToString("yyyy-MM-dd") & " sd " &
                dtpSampai.Value.ToString("yyyy-MM-dd") & ".xlsx",
            .InitialDirectory = Environment.GetFolderPath(
                Environment.SpecialFolder.MyDocuments),
            .OverwritePrompt = True
        }

            If dlg.ShowDialog(Me.FindForm()) <> DialogResult.OK Then Return

            Try
                BuatExcel(dlg.FileName)

            Catch ex As IOException
                MessageBox.Show(
                    "File tidak bisa disimpan. Kalau file dengan nama itu sedang terbuka di Excel, tutup dulu lalu coba lagi." &
                    vbCrLf & vbCrLf & ex.Message,
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                )
                Return

            Catch ex As Exception
                MessageBox.Show(
                    "Laporan gagal dibuat: " & ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                )
                Return
            End Try

            If MessageBox.Show(
                "Laporan berhasil disimpan." & vbCrLf &
                dlg.FileName & vbCrLf & vbCrLf & "Buka sekarang?",
                "Berhasil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information
            ) = DialogResult.Yes Then

                Try
                    Process.Start(
                        New ProcessStartInfo(dlg.FileName) With {
                            .UseShellExecute = True
                        }
                    )
                Catch
                    MessageBox.Show(
                        "File tersimpan, tetapi tidak bisa dibuka otomatis.",
                        "Info",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    )
                End Try
            End If
        End Using
    End Sub

    Private Sub BuatExcel(lokasi As String)
        Using wb As New XLWorkbook()
            Dim wsRingkasan = wb.Worksheets.Add("Ringkasan")
            Dim wsDetail = wb.Worksheets.Add("Detail Pesanan")
            Dim wsProduk = wb.Worksheets.Add("Per Produk")
            Dim wsTanggal = wb.Worksheets.Add("Per Tanggal")

            IsiDetail(wsDetail)
            IsiRingkasan(wsRingkasan)
            IsiPerProduk(wsProduk)
            IsiPerTanggal(wsTanggal)

            wb.SaveAs(lokasi)
        End Using
    End Sub

    Private Sub GayaHeader(rentang As IXLRange)
        rentang.Style.Font.Bold = True
        rentang.Style.Font.FontColor = XLColor.White
        rentang.Style.Fill.BackgroundColor = XLColor.FromHtml("#49332B")
        rentang.Style.Alignment.Horizontal =
            XLAlignmentHorizontalValues.Center
        rentang.Style.Alignment.Vertical =
            XLAlignmentVerticalValues.Center
    End Sub

    ' ============================================================
    ' SHEET DETAIL PESANAN
    ' ============================================================

    Private Sub IsiDetail(ws As IXLWorksheet)
        Dim judul As String() = {
            "No. Pesanan", "Tgl Pesan", "Tgl Ambil", "Jam Ambil",
            "Pelanggan", "No. WhatsApp", "Jenis", "Produk",
            "Jumlah", "Total Tagihan (Rp)", "Dibayar (Rp)",
            "Sisa (Rp)", "Status", "Status Pembayaran"
        }

        For i As Integer = 0 To judul.Length - 1
            ws.Cell(1, i + 1).Value = judul(i)
        Next

        GayaHeader(ws.Range(1, 1, 1, judul.Length))

        Dim baris As Integer = 2

        For Each r As LaporanPesanan In hasil
            ws.Cell(baris, 1).Value = r.NomorPesanan
            ws.Cell(baris, 2).Value = r.TanggalPesan
            ws.Cell(baris, 3).Value = r.TanggalAmbil
            ws.Cell(baris, 4).Value = r.JamAmbil
            ws.Cell(baris, 5).Value = r.NamaPelanggan
            ws.Cell(baris, 6).Value = r.NoWA
            ws.Cell(baris, 7).Value = r.Jenis
            ws.Cell(baris, 8).Value = r.Produk
            ws.Cell(baris, 9).Value = r.Jumlah
            ws.Cell(baris, 10).Value = r.TotalTagihan
            ws.Cell(baris, 11).Value = r.Dibayar
            ws.Cell(baris, 12).Value = r.Sisa
            ws.Cell(baris, 13).Value = r.Status
            ws.Cell(baris, 14).Value = r.StatusPembayaran

            baris += 1
        Next

        Dim terakhir As Integer = baris - 1

        If terakhir >= 2 Then
            ws.Range(2, 2, terakhir, 3).Style.DateFormat.Format = "dd/mm/yyyy"
            ws.Range(2, 9, terakhir, 12).Style.NumberFormat.Format = "#,##0"
            ws.Range(1, 1, terakhir, judul.Length).SetAutoFilter()
        End If

        ws.SheetView.FreezeRows(1)
        ws.Columns().AdjustToContents()
        ws.Column(8).Width = 45
    End Sub

    ' ============================================================
    ' SHEET RINGKASAN
    ' ============================================================

    Private Sub IsiRingkasan(ws As IXLWorksheet)
        Dim total As Decimal = hasil.Sum(Function(x) x.TotalTagihan)
        Dim dibayar As Decimal = hasil.Sum(Function(x) x.Dibayar)
        Dim sisa As Decimal = hasil.Sum(Function(x) x.Sisa)
        Dim jumlahItem As Integer = hasil.Sum(Function(x) x.Jumlah)

        ws.Cell("A1").Value = "Laporan Penjualan Fitry Homebakery"
        ws.Cell("A1").Style.Font.Bold = True
        ws.Cell("A1").Style.Font.FontSize = 16

        ws.Cell("A3").Value = "Periode"
        ws.Cell("B3").Value =
            dtpDari.Value.ToString("dd/MM/yyyy") & " s.d. " &
            dtpSampai.Value.ToString("dd/MM/yyyy")

        ws.Cell("A4").Value = "Berdasarkan"
        ws.Cell("B4").Value = cmbDasar.Text

        ws.Cell("A5").Value = "Jenis pesanan"
        ws.Cell("B5").Value = cmbJenis.Text

        ws.Cell("A6").Value = "Status pesanan"
        ws.Cell("B6").Value = cmbStatus.Text

        ws.Cell("A7").Value = "Dibuat pada"
        ws.Cell("B7").Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm")

        ws.Range("A3:A7").Style.Font.Bold = True

        ws.Cell("A9").Value = "Ringkasan"
        ws.Cell("B9").Value = "Nilai"
        GayaHeader(ws.Range("A9:B9"))

        ws.Cell("A10").Value = "Total Penjualan (Rp)"
        ws.Cell("B10").Value = total

        ws.Cell("A11").Value = "Jumlah Pesanan"
        ws.Cell("B11").Value = hasil.Count

        ws.Cell("A12").Value = "Jumlah Item Terjual"
        ws.Cell("B12").Value = jumlahItem

        ws.Cell("A13").Value = "Rata-rata per Pesanan (Rp)"
        ws.Cell("B13").Value =
            If(hasil.Count = 0, 0D, total / hasil.Count)

        ws.Cell("A14").Value = "Total Diterima (Rp)"
        ws.Cell("B14").Value = dibayar

        ws.Cell("A15").Value = "Sisa Tagihan (Rp)"
        ws.Cell("B15").Value = sisa

        ws.Range("B10:B15").Style.NumberFormat.Format = "#,##0"
        ws.Range("A10:A15").Style.Font.Bold = True

        ws.Cell("A17").Value =
            "Catatan: data pada laporan ini diambil langsung dari MariaDB. " &
            "Pembayaran pada filter jenis dialokasikan secara proporsional " &
            "berdasarkan nilai item."

        ws.Cell("A17").Style.Font.Italic = True
        ws.Cell("A17").Style.Font.FontColor = XLColor.Gray

        ws.Column(1).Width = 35
        ws.Column(2).Width = 45
    End Sub

    ' ============================================================
    ' SHEET PER PRODUK
    ' ============================================================

    Private Sub IsiPerProduk(ws As IXLWorksheet)
        Dim data = daftarItem.
            GroupBy(Function(x) New With {
                Key .Jenis = x.Jenis,
                Key .Nama = x.NamaProduk
            }).
            Select(Function(g) New With {
                .Jenis = g.Key.Jenis,
                .Nama = g.Key.Nama,
                .Qty = g.Sum(Function(x) x.Jumlah),
                .Omzet = g.Sum(Function(x) x.Subtotal)
            }).
            OrderByDescending(Function(x) x.Omzet).ToList()

        ws.Cell(1, 1).Value = "Jenis"
        ws.Cell(1, 2).Value = "Produk"
        ws.Cell(1, 3).Value = "Jumlah Terjual"
        ws.Cell(1, 4).Value = "Penjualan (Rp)"
        ws.Cell(1, 5).Value = "Persentase"

        GayaHeader(ws.Range(1, 1, 1, 5))

        Dim baris As Integer = 2
        Dim totalOmzet As Decimal = data.Sum(Function(x) x.Omzet)

        For Each p In data
            ws.Cell(baris, 1).Value = p.Jenis
            ws.Cell(baris, 2).Value = p.Nama
            ws.Cell(baris, 3).Value = p.Qty
            ws.Cell(baris, 4).Value = p.Omzet

            ws.Cell(baris, 5).Value =
                If(totalOmzet = 0D, 0D, p.Omzet / totalOmzet)

            baris += 1
        Next

        Dim terakhir As Integer = baris - 1

        If terakhir >= 2 Then
            ws.Range(2, 3, terakhir, 4).Style.NumberFormat.Format = "#,##0"
            ws.Range(2, 5, terakhir, 5).Style.NumberFormat.Format = "0.0%"
            ws.Range(1, 1, terakhir, 5).SetAutoFilter()
        End If

        ws.SheetView.FreezeRows(1)
        ws.Columns().AdjustToContents()
    End Sub

    ' ============================================================
    ' SHEET PER TANGGAL
    ' ============================================================

    Private Sub IsiPerTanggal(ws As IXLWorksheet)
        Dim dari As Date = dtpDari.Value.Date
        Dim sampai As Date = dtpSampai.Value.Date

        Dim kolomTanggal As Func(Of LaporanPesanan, Date) =
            If(cmbDasar.SelectedIndex = 1,
               Function(x) x.TanggalAmbil.Date,
               Function(x) x.TanggalPesan.Date)

        Dim jumlahPerHari As New Dictionary(Of Date, Integer)
        Dim omzetPerHari As New Dictionary(Of Date, Decimal)

        For Each r In hasil
            Dim tgl As Date = kolomTanggal(r)

            If Not jumlahPerHari.ContainsKey(tgl) Then
                jumlahPerHari(tgl) = 0
                omzetPerHari(tgl) = 0D
            End If

            jumlahPerHari(tgl) += 1
            omzetPerHari(tgl) += r.TotalTagihan
        Next

        ws.Cell(1, 1).Value = "Tanggal"
        ws.Cell(1, 2).Value = "Hari"
        ws.Cell(1, 3).Value = "Jumlah Pesanan"
        ws.Cell(1, 4).Value = "Penjualan (Rp)"

        GayaHeader(ws.Range(1, 1, 1, 4))

        Dim tanggalList As List(Of Date)

        If (sampai - dari).TotalDays <= 400 Then
            tanggalList = Enumerable.Range(
                0, CInt((sampai - dari).TotalDays) + 1
            ).Select(Function(i) dari.AddDays(i)).ToList()
        Else
            tanggalList = jumlahPerHari.Keys.OrderBy(
                Function(x) x
            ).ToList()
        End If

        Dim baris As Integer = 2

        For Each tgl In tanggalList
            ws.Cell(baris, 1).Value = tgl
            ws.Cell(baris, 2).Value = tgl.ToString("dddd", budayaId)

            ws.Cell(baris, 3).Value =
                If(jumlahPerHari.ContainsKey(tgl), jumlahPerHari(tgl), 0)

            ws.Cell(baris, 4).Value =
                If(omzetPerHari.ContainsKey(tgl), omzetPerHari(tgl), 0D)

            baris += 1
        Next

        Dim terakhir As Integer = baris - 1

        If terakhir >= 2 Then
            ws.Range(2, 1, terakhir, 1).Style.DateFormat.Format = "dd/mm/yyyy"
            ws.Range(2, 3, terakhir, 4).Style.NumberFormat.Format = "#,##0"
            ws.Range(1, 1, terakhir, 4).SetAutoFilter()
        End If

        ws.SheetView.FreezeRows(1)
        ws.Columns().AdjustToContents()
    End Sub

End Class