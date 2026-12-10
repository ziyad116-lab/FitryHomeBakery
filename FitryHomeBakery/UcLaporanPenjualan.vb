Imports System.Globalization
Imports System.IO
Imports ClosedXML.Excel

''' <summary>
''' Laporan penjualan: pilih periode (atau rentang tanggal bebas), lihat ringkasannya,
''' lalu unduh sebagai file Excel (.xlsx) untuk dianalisis lebih lanjut.
''' Membutuhkan paket NuGet ClosedXML.
''' </summary>
Public Class UcLaporanPenjualan

    Private sedangMuat As Boolean = True
    Private sedangAturTanggal As Boolean = False
    Private hasil As New List(Of DataRow)
    Private ReadOnly budayaId As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

    ' ============================================================
    '  LOAD
    ' ============================================================
    Private Sub UcLaporanPenjualan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Me.DesignMode Then Return

        cmbPeriode.Items.AddRange(New Object() {"Hari Ini", "Minggu Ini", "Bulan Ini", "Bulan Lalu", "3 Bulan Terakhir", "Tahun Ini", "Kustom"})
        cmbDasar.Items.AddRange(New Object() {"Tanggal Pesan", "Tanggal Ambil"})
        cmbJenis.Items.AddRange(New Object() {"Semua Jenis", "Reguler", "Custom"})
        cmbStatus.Items.Add("Semua Status")
        cmbStatus.Items.AddRange(DataStore.DaftarStatus.Cast(Of Object)().ToArray())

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

            For Each k In New String() {"colTglPesan", "colTglAmbil", "colJumlah", "colStatus"}
                .Columns(k).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            Next
            For Each k In New String() {"colTotal", "colDibayar", "colSisa"}
                .Columns(k).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            Next
            .Columns("colStatus").DefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        End With
    End Sub

    ' ============================================================
    '  PERIODE & FILTER
    ' ============================================================
    Private Sub TerapkanPeriode()
        Dim h As Date = Date.Today
        Dim dari As Date = h
        Dim sampai As Date = h
        Select Case cmbPeriode.Text
            Case "Hari Ini"
                ' hari ini saja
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
                Return   ' Kustom: tanggal dibiarkan seperti yang dipilih pengguna
        End Select
        sedangAturTanggal = True
        dtpDari.Value = dari
        dtpSampai.Value = sampai
        sedangAturTanggal = False
    End Sub

    Private Sub cmbPeriode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPeriode.SelectedIndexChanged
        If sedangMuat OrElse sedangAturTanggal Then Return
        TerapkanPeriode()
        MuatLaporan()
    End Sub

    Private Sub TanggalDiubah(sender As Object, e As EventArgs) Handles dtpDari.ValueChanged, dtpSampai.ValueChanged
        If sedangMuat OrElse sedangAturTanggal Then Return
        sedangAturTanggal = True
        cmbPeriode.SelectedIndex = cmbPeriode.Items.Count - 1   ' Kustom
        sedangAturTanggal = False
        MuatLaporan()
    End Sub

    Private Sub FilterBerubah(sender As Object, e As EventArgs) Handles cmbDasar.SelectedIndexChanged, cmbJenis.SelectedIndexChanged, cmbStatus.SelectedIndexChanged, chkSertakanBatal.CheckedChanged
        MuatLaporan()
    End Sub

    Private Function AmbilData() As List(Of DataRow)
        Dim dari As Date = dtpDari.Value.Date
        Dim sampai As Date = dtpSampai.Value.Date
        Dim kolomTgl As String = If(cmbDasar.SelectedIndex = 1, "TanggalAmbil", "TanggalPesan")
        Dim jenis As String = If(cmbJenis.SelectedIndex > 0, cmbJenis.Text, "")
        Dim status As String = If(cmbStatus.SelectedIndex > 0, cmbStatus.Text, "")

        Dim hasilBaru As New List(Of DataRow)
        If dari > sampai Then Return hasilBaru

        For Each r As DataRow In DataStore.Pesanan.Rows
            Dim tgl As Date = CDate(r(kolomTgl)).Date
            If tgl < dari OrElse tgl > sampai Then Continue For
            If jenis <> "" AndAlso r("Jenis").ToString() <> jenis Then Continue For
            Dim st As String = r("Status").ToString()
            If status <> "" AndAlso st <> status Then Continue For
            If Not chkSertakanBatal.Checked AndAlso st = "Dibatalkan" AndAlso status <> "Dibatalkan" Then Continue For
            hasilBaru.Add(r)
        Next

        Return hasilBaru.
            OrderBy(Function(x) CDate(x(kolomTgl)).Date).
            ThenBy(Function(x) x("NomorPesanan").ToString()).ToList()
    End Function

    ' ============================================================
    '  TAMPILKAN DI LAYAR
    ' ============================================================
    Private Sub MuatLaporan()
        If sedangMuat Then Return
        hasil = AmbilData()

        dgvLaporan.Rows.Clear()
        Dim total As Decimal = 0D
        Dim diterima As Decimal = 0D
        Dim sisaTotal As Decimal = 0D

        For Each r In hasil
            Dim nomor As String = r("NomorPesanan").ToString()
            Dim tot As Decimal = CDec(r("TotalTagihan"))
            Dim dibayar As Decimal = DataStore.HitungDibayar(nomor)
            Dim sisa As Decimal = Math.Max(tot - dibayar, 0D)

            total += tot
            diterima += Math.Min(dibayar, tot)
            sisaTotal += sisa

            dgvLaporan.Rows.Add(
                nomor,
                CDate(r("TanggalPesan")).ToString("dd/MM/yyyy"),
                CDate(r("TanggalAmbil")).ToString("dd/MM/yyyy"),
                r("NamaPelanggan").ToString(), r("Produk").ToString(), CInt(r("Jumlah")),
                Tema.Rupiah(tot), Tema.Rupiah(dibayar), Tema.Rupiah(sisa), r("Status").ToString())
        Next
        dgvLaporan.ClearSelection()

        lblNilaiTotalPenjualan.Text = Tema.Rupiah(total)
        lblNilaiJumlahPesanan.Text = hasil.Count.ToString()
        lblNilaiTotalDiterima.Text = Tema.Rupiah(diterima)
        lblNilaiSisaTagihan.Text = Tema.Rupiah(sisaTotal)

        If dtpDari.Value.Date > dtpSampai.Value.Date Then
            lblInfoData.Text = "Tanggal 'Dari' tidak boleh lebih besar dari tanggal 'Sampai'."
            lblInfoData.ForeColor = Tema.Bahaya
        Else
            lblInfoData.Text = "Menampilkan " & hasil.Count.ToString() & " pesanan  |  " &
                dtpDari.Value.ToString("dd/MM/yyyy") & " s.d. " & dtpSampai.Value.ToString("dd/MM/yyyy") &
                "  |  berdasarkan " & cmbDasar.Text.ToLower()
            lblInfoData.ForeColor = Tema.TeksRedup
        End If
    End Sub

    Private Sub dgvLaporan_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvLaporan.CellFormatting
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
    '  UNDUH EXCEL
    ' ============================================================
    Private Sub btnUnduhExcel_Click(sender As Object, e As EventArgs) Handles btnUnduhExcel.Click
        If dtpDari.Value.Date > dtpSampai.Value.Date Then
            MessageBox.Show("Tanggal 'Dari' tidak boleh lebih besar dari tanggal 'Sampai'.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If hasil.Count = 0 Then
            MessageBox.Show("Tidak ada pesanan pada periode dan filter ini, jadi belum ada yang bisa diunduh.",
                            "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using dlg As New SaveFileDialog With {
            .Title = "Simpan Laporan Penjualan",
            .Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            .FileName = "Laporan Penjualan " & dtpDari.Value.ToString("yyyy-MM-dd") & " sd " & dtpSampai.Value.ToString("yyyy-MM-dd") & ".xlsx",
            .InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            .OverwritePrompt = True
        }
            If dlg.ShowDialog(Me.FindForm()) <> DialogResult.OK Then Return

            Try
                BuatExcel(dlg.FileName)
            Catch ex As IOException
                MessageBox.Show("File tidak bisa disimpan. Kalau file dengan nama itu sedang terbuka di Excel, tutup dulu lalu coba lagi." &
                                vbCrLf & vbCrLf & ex.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            Catch ex As Exception
                MessageBox.Show("Laporan gagal dibuat: " & ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End Try

            If MessageBox.Show("Laporan berhasil disimpan." & vbCrLf & dlg.FileName & vbCrLf & vbCrLf & "Buka sekarang?",
                               "Berhasil", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                Try
                    Process.Start(New ProcessStartInfo(dlg.FileName) With {.UseShellExecute = True})
                Catch
                    MessageBox.Show("File tersimpan, tetapi tidak bisa dibuka otomatis. Buka manual dari lokasi di atas.", "Info",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Try
            End If
        End Using
    End Sub

    Private Sub BuatExcel(lokasi As String)
        Using wb As New XLWorkbook()
            Dim wsRingkasan As IXLWorksheet = wb.Worksheets.Add("Ringkasan")
            Dim wsDetail As IXLWorksheet = wb.Worksheets.Add("Detail Pesanan")
            Dim wsProduk As IXLWorksheet = wb.Worksheets.Add("Per Produk")
            Dim wsTanggal As IXLWorksheet = wb.Worksheets.Add("Per Tanggal")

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
        rentang.Style.Fill.BackgroundColor = XLColor.FromColor(Tema.Aksen)
        rentang.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
        rentang.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center
    End Sub

    ' ---------- Sheet 1: Detail Pesanan (satu baris per pesanan, siap difilter / pivot) ----------
    Private Sub IsiDetail(ws As IXLWorksheet)
        Dim judul As String() = {"No. Pesanan", "Tgl Pesan", "Tgl Ambil", "Jam Ambil", "Pelanggan", "No. WhatsApp",
                                 "Jenis", "Produk", "Jumlah", "Total Tagihan (Rp)", "Dibayar (Rp)", "Sisa (Rp)",
                                 "Status", "Status Pembayaran", "Catatan"}
        For i As Integer = 0 To judul.Length - 1
            ws.Cell(1, i + 1).Value = judul(i)
        Next
        GayaHeader(ws.Range(1, 1, 1, judul.Length))

        Dim baris As Integer = 2
        For Each r In hasil
            Dim nomor As String = r("NomorPesanan").ToString()
            Dim tot As Decimal = CDec(r("TotalTagihan"))
            Dim dibayar As Decimal = DataStore.HitungDibayar(nomor)

            ws.Cell(baris, 1).Value = nomor
            ws.Cell(baris, 2).Value = CDate(r("TanggalPesan")).Date
            ws.Cell(baris, 3).Value = CDate(r("TanggalAmbil")).Date
            ws.Cell(baris, 4).Value = r("JamAmbil").ToString()
            ws.Cell(baris, 5).Value = r("NamaPelanggan").ToString()
            ws.Cell(baris, 6).Value = r("NoWA").ToString()
            ws.Cell(baris, 7).Value = r("Jenis").ToString()
            ws.Cell(baris, 8).Value = r("Produk").ToString()
            ws.Cell(baris, 9).Value = CInt(r("Jumlah"))
            ws.Cell(baris, 10).Value = tot
            ws.Cell(baris, 11).Value = dibayar
            ws.Cell(baris, 12).FormulaA1 = "MAX(J" & baris & "-K" & baris & ",0)"
            ws.Cell(baris, 13).Value = r("Status").ToString()
            ws.Cell(baris, 14).Value = DataStore.StatusPembayaran(nomor)
            ws.Cell(baris, 15).Value = r("Catatan").ToString()
            baris += 1
        Next

        Dim terakhir As Integer = baris - 1
        ws.Range(2, 2, terakhir, 3).Style.DateFormat.Format = "dd/mm/yyyy"
        ws.Range(2, 9, terakhir, 12).Style.NumberFormat.Format = "#,##0"
        ws.Range(1, 1, terakhir, judul.Length).SetAutoFilter()
        ws.SheetView.FreezeRows(1)
        ws.Columns().AdjustToContents()
        ws.Column(8).Width = 45
        ws.Column(15).Width = 40
    End Sub

    ' ---------- Sheet 2: Ringkasan (angka dihitung dengan rumus dari sheet Detail Pesanan) ----------
    Private Sub IsiRingkasan(ws As IXLWorksheet)
        Dim terakhir As Integer = hasil.Count + 1
        Dim d As String = "'Detail Pesanan'!"

        ws.Cell("A1").Value = "Laporan Penjualan Fitry Homebakery"
        ws.Cell("A1").Style.Font.Bold = True
        ws.Cell("A1").Style.Font.FontSize = 16

        ws.Cell("A3").Value = "Periode"
        ws.Cell("B3").Value = dtpDari.Value.ToString("dd/MM/yyyy") & " s.d. " & dtpSampai.Value.ToString("dd/MM/yyyy")
        ws.Cell("A4").Value = "Berdasarkan"
        ws.Cell("B4").Value = cmbDasar.Text
        ws.Cell("A5").Value = "Jenis pesanan"
        ws.Cell("B5").Value = cmbJenis.Text
        ws.Cell("A6").Value = "Status pesanan"
        ws.Cell("B6").Value = cmbStatus.Text & If(chkSertakanBatal.Checked, " (termasuk dibatalkan)", "")
        ws.Cell("A7").Value = "Dibuat pada"
        ws.Cell("B7").Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
        ws.Range("A3:A7").Style.Font.Bold = True
        ws.Range("A3:B7").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left

        ws.Cell("A9").Value = "Ringkasan"
        ws.Cell("B9").Value = "Nilai"
        GayaHeader(ws.Range("A9:B9"))

        ws.Cell("A10").Value = "Total Penjualan (Rp)"
        ws.Cell("B10").FormulaA1 = "SUM(" & d & "J2:J" & terakhir & ")"
        ws.Cell("A11").Value = "Jumlah Pesanan"
        ws.Cell("B11").FormulaA1 = "COUNTA(" & d & "A2:A" & terakhir & ")"
        ws.Cell("A12").Value = "Jumlah Item Terjual"
        ws.Cell("B12").FormulaA1 = "SUM(" & d & "I2:I" & terakhir & ")"
        ws.Cell("A13").Value = "Rata-rata per Pesanan (Rp)"
        ws.Cell("B13").FormulaA1 = "IF(B11=0,0,B10/B11)"
        ws.Cell("A14").Value = "Total Diterima (Rp)"
        ws.Cell("B14").FormulaA1 = "B10-B15"
        ws.Cell("A15").Value = "Sisa Tagihan (Rp)"
        ws.Cell("B15").FormulaA1 = "SUM(" & d & "L2:L" & terakhir & ")"
        ws.Range("B10:B15").Style.NumberFormat.Format = "#,##0"
        ws.Range("A10:A15").Style.Font.Bold = True

        ws.Cell("A17").Value = "Catatan: angka di sheet ini memakai rumus yang mengacu ke sheet 'Detail Pesanan'. " &
                               "Gunakan sheet 'Per Produk' dan 'Per Tanggal' untuk analisis lebih lanjut (grafik, pivot table, dll.)."
        ws.Cell("A17").Style.Font.Italic = True
        ws.Cell("A17").Style.Font.FontColor = XLColor.Gray

        ws.Column(1).Width = 30
        ws.Column(2).Width = 38
    End Sub

    ' ---------- Sheet 3: Per Produk ----------
    Private Sub IsiPerProduk(ws As IXLWorksheet)
        Dim nomorSet As New HashSet(Of String)(hasil.Select(Function(r) r("NomorPesanan").ToString()))
        Dim data = DataStore.ItemPesanan.Rows.Cast(Of DataRow)().
            Where(Function(r) nomorSet.Contains(r("NomorPesanan").ToString())).
            GroupBy(Function(r) r("NamaProduk").ToString()).
            Select(Function(g) New With {
                .Nama = g.Key,
                .Qty = g.Sum(Function(x) CInt(x("Qty"))),
                .Omzet = g.Sum(Function(x) CDec(x("Harga")) * CInt(x("Qty")))
            }).
            OrderByDescending(Function(a) a.Omzet).ToList()

        ws.Cell(1, 1).Value = "Produk"
        ws.Cell(1, 2).Value = "Jumlah Terjual"
        ws.Cell(1, 3).Value = "Penjualan (Rp)"
        ws.Cell(1, 4).Value = "Persentase"
        GayaHeader(ws.Range(1, 1, 1, 4))

        Dim baris As Integer = 2
        For Each p In data
            ws.Cell(baris, 1).Value = p.Nama
            ws.Cell(baris, 2).Value = p.Qty
            ws.Cell(baris, 3).Value = p.Omzet
            baris += 1
        Next
        Dim terakhir As Integer = Math.Max(baris - 1, 2)
        For r As Integer = 2 To baris - 1
            ws.Cell(r, 4).FormulaA1 = "IF(SUM(C$2:C$" & terakhir & ")=0,0,C" & r & "/SUM(C$2:C$" & terakhir & "))"
        Next
        ws.Range(2, 2, terakhir, 3).Style.NumberFormat.Format = "#,##0"
        ws.Range(2, 4, terakhir, 4).Style.NumberFormat.Format = "0.0%"
        If baris > 2 Then ws.Range(1, 1, terakhir, 4).SetAutoFilter()
        ws.SheetView.FreezeRows(1)
        ws.Columns().AdjustToContents()
    End Sub

    ' ---------- Sheet 4: Per Tanggal (cocok untuk grafik tren) ----------
    Private Sub IsiPerTanggal(ws As IXLWorksheet)
        Dim dari As Date = dtpDari.Value.Date
        Dim sampai As Date = dtpSampai.Value.Date
        Dim kolomTgl As String = If(cmbDasar.SelectedIndex = 1, "TanggalAmbil", "TanggalPesan")

        Dim jumlahPerHari As New Dictionary(Of Date, Integer)
        Dim omzetPerHari As New Dictionary(Of Date, Decimal)
        For Each r In hasil
            Dim tgl As Date = CDate(r(kolomTgl)).Date
            If Not jumlahPerHari.ContainsKey(tgl) Then
                jumlahPerHari(tgl) = 0
                omzetPerHari(tgl) = 0D
            End If
            jumlahPerHari(tgl) += 1
            omzetPerHari(tgl) += CDec(r("TotalTagihan"))
        Next

        ws.Cell(1, 1).Value = "Tanggal"
        ws.Cell(1, 2).Value = "Hari"
        ws.Cell(1, 3).Value = "Jumlah Pesanan"
        ws.Cell(1, 4).Value = "Penjualan (Rp)"
        GayaHeader(ws.Range(1, 1, 1, 4))

        ' rentang pendek: semua hari ditampilkan (termasuk 0), supaya grafik tren utuh
        Dim tanggalList As List(Of Date)
        If (sampai - dari).TotalDays <= 400 Then
            tanggalList = Enumerable.Range(0, CInt((sampai - dari).TotalDays) + 1).Select(Function(i) dari.AddDays(i)).ToList()
        Else
            tanggalList = jumlahPerHari.Keys.OrderBy(Function(x) x).ToList()
        End If

        Dim baris As Integer = 2
        For Each tgl In tanggalList
            ws.Cell(baris, 1).Value = tgl
            ws.Cell(baris, 2).Value = tgl.ToString("dddd", budayaId)
            ws.Cell(baris, 3).Value = If(jumlahPerHari.ContainsKey(tgl), jumlahPerHari(tgl), 0)
            ws.Cell(baris, 4).Value = If(omzetPerHari.ContainsKey(tgl), omzetPerHari(tgl), 0D)
            baris += 1
        Next
        Dim terakhir As Integer = Math.Max(baris - 1, 2)
        ws.Range(2, 1, terakhir, 1).Style.DateFormat.Format = "dd/mm/yyyy"
        ws.Range(2, 3, terakhir, 4).Style.NumberFormat.Format = "#,##0"
        If baris > 2 Then ws.Range(1, 1, terakhir, 4).SetAutoFilter()
        ws.SheetView.FreezeRows(1)
        ws.Columns().AdjustToContents()
    End Sub

End Class