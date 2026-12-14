Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data
Imports System.Globalization

Public Class UcPelunasan

    Private ReadOnly budaya As New CultureInfo("id-ID")
    Private dtTagihan As DataTable
    Private dtTransaksi As DataTable
    Private saran As SaranPencarian
    Private sedangMuat As Boolean = True

    Private Sub UcPelunasan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If DesignMode Then Return

        colStatusPembayaran.DefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        cmbFilterPembayaran.SelectedIndex = 0
        saran = New SaranPencarian(txtCariPembayaran, AddressOf DaftarSaran)
        PlaceholderHelper.SetPlaceholder(txtCariPembayaran, "Cari nomor pesanan, nama pelanggan, atau ID pembayaran...")
        MuatDataPembayaran()
    End Sub

    Private Sub MuatDataPembayaran()
        Try
            sedangMuat = True
            dtTagihan = PesananRepository.AmbilRingkasanPesanan()
            dtTransaksi = PesananRepository.AmbilTransaksiPembayaran()
            sedangMuat = False
            TampilkanData()
        Catch ex As Exception
            sedangMuat = False
            MessageBox.Show("Data pembayaran gagal dimuat dari MariaDB:" & vbCrLf & ex.Message,
                            "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function DaftarSaran() As IEnumerable(Of String)
        Dim hasil As New List(Of String)
        If dtTagihan IsNot Nothing Then
            For Each r As DataRow In dtTagihan.Rows
                hasil.Add(r("NomorPesanan").ToString())
                hasil.Add(r("NamaPelanggan").ToString())
            Next
        End If
        If dtTransaksi IsNot Nothing Then
            For Each r As DataRow In dtTransaksi.Rows
                hasil.Add(r("IDPembayaran").ToString())
            Next
        End If
        Return hasil
    End Function

    Private Function Rp(nilai As Decimal) As String
        Return Tema.Rupiah(nilai)
    End Function

    Private Function HitungTotalDibayar(nomorPesanan As String) As Decimal
        If dtTransaksi Is Nothing OrElse dtTransaksi.Rows.Count = 0 Then Return 0D
        Dim hasil As Object = dtTransaksi.Compute(
            "SUM(Jumlah)",
            "NomorPesanan = '" & nomorPesanan.Replace("'", "''") & "'")
        If hasil Is Nothing OrElse IsDBNull(hasil) Then Return 0D
        Return Convert.ToDecimal(hasil)
    End Function

    Private Function IDTerakhir(nomorPesanan As String) As String
        If dtTransaksi Is Nothing Then Return "-"
        Dim baris() As DataRow = dtTransaksi.Select(
            "NomorPesanan = '" & nomorPesanan.Replace("'", "''") & "'",
            "IDPembayaran DESC")
        If baris.Length = 0 Then Return "-"
        Return baris(0)("IDPembayaran").ToString()
    End Function

    Private Sub TampilkanData()
        If dtTagihan Is Nothing OrElse dtTransaksi Is Nothing Then Return

        Dim kata As String = txtCariPembayaran.Text.Trim().ToLowerInvariant()
        Dim filter As String = cmbFilterPembayaran.Text
        Dim sumTagihan As Decimal = 0D
        Dim sumDiterima As Decimal = 0D

        dgvPembayaran.Rows.Clear()

        For Each r As DataRow In dtTagihan.Rows
            If r("Status").ToString() = "Dibatalkan" Then Continue For

            Dim nomor As String = r("NomorPesanan").ToString()
            Dim total As Decimal = Convert.ToDecimal(r("TotalTagihan"))
            Dim dibayar As Decimal = HitungTotalDibayar(nomor)
            Dim sisa As Decimal = Math.Max(total - dibayar, 0D)
            Dim status As String = If(sisa = 0D, "Lunas", "Belum Lunas")

            sumTagihan += total
            sumDiterima += dibayar

            If kata <> "" Then
                Dim cocok As Boolean = nomor.ToLowerInvariant().Contains(kata) OrElse
                    r("NamaPelanggan").ToString().ToLowerInvariant().Contains(kata) OrElse
                    IDTerakhir(nomor).ToLowerInvariant().Contains(kata)
                If Not cocok Then Continue For
            End If
            If filter <> "Semua Status" AndAlso status <> filter Then Continue For

            dgvPembayaran.Rows.Add(IDTerakhir(nomor), nomor, r("NamaPelanggan").ToString(),
                                   Rp(total), Rp(dibayar), Rp(sisa), status)
        Next

        lblNilaiTotalTagihan.Text = Rp(sumTagihan)
        lblNilaiTotalDiterima.Text = Rp(sumDiterima)
        lblNilaiSisaTagihan.Text = Rp(Math.Max(sumTagihan - sumDiterima, 0D))
        dgvPembayaran.ClearSelection()
    End Sub

    Private Sub btnCariPembayaran_Click(sender As Object, e As EventArgs) Handles btnCariPembayaran.Click
        TampilkanData()
    End Sub

    Private Sub txtCariPembayaran_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCariPembayaran.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            TampilkanData()
        End If
    End Sub

    Private Sub cmbFilterPembayaran_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterPembayaran.SelectedIndexChanged
        If Not sedangMuat Then TampilkanData()
    End Sub

    Private Sub txtCariPembayaran_TextChanged(sender As Object, e As EventArgs) Handles txtCariPembayaran.TextChanged
        If Not sedangMuat Then TampilkanData()
    End Sub

    Private Sub dgvPembayaran_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvPembayaran.CellFormatting
        If e.RowIndex < 0 OrElse e.ColumnIndex <> colStatusPembayaran.Index OrElse e.Value Is Nothing Then Return

        If e.Value.ToString() = "Lunas" Then
            e.CellStyle.BackColor = Tema.LatarSukses
            e.CellStyle.ForeColor = Tema.Sukses
        Else
            e.CellStyle.BackColor = Tema.LatarPeringatan
            e.CellStyle.ForeColor = Tema.CoklatAksen
        End If
        e.CellStyle.SelectionBackColor = e.CellStyle.BackColor
        e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor
    End Sub

    Private Sub btnCatatPembayaran_Click(sender As Object, e As EventArgs) Handles btnCatatPembayaran.Click
        If dtTagihan Is Nothing OrElse dtTransaksi Is Nothing Then
            MuatDataPembayaran()
            If dtTagihan Is Nothing OrElse dtTransaksi Is Nothing Then Return
        End If

        Using form As New FrmCatatPembayaran(dtTagihan, dtTransaksi, "")
            If form.ShowDialog(Me.FindForm()) = DialogResult.OK Then
                MuatDataPembayaran()
            End If
        End Using
    End Sub

End Class