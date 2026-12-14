Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms

Partial Public Class FrmProduk

    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property DataProduk As New ProdukItem()

    ' Nothing = mode Tambah, terisi = mode Edit.
    Private produkAsal As ProdukItem
    Private Shared ReadOnly budayaId As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(produkYangDiedit As ProdukItem)
        Me.New()
        produkAsal = produkYangDiedit
    End Sub

    Private Sub FrmProduk_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If DesignMode Then Return

        ' Form dialog berdiri sendiri, jadi terapkan tema di sini juga.
        Tema.Terapkan(Me)
        Tema.TerapkanJudul(Me)

        MuatKategori()

        If produkAsal Is Nothing Then
            Text = "Tambah Produk"
            lblJudulFormProduk.Text = "Tambah Produk"
            btnSimpanProduk.Text = "Simpan"
            If cmbStatusProduk.Items.Count > 0 Then cmbStatusProduk.SelectedIndex = 0
        Else
            Text = "Edit Produk"
            lblJudulFormProduk.Text = "Edit Produk"
            btnSimpanProduk.Text = "Simpan Perubahan"

            txtNamaProduk.Text = produkAsal.Nama
            txtHargaProduk.Text = produkAsal.Harga.ToString("0.##", budayaId)
            txtDeskripsiProduk.Text = produkAsal.Deskripsi

            For Each obj As Object In cmbKategoriProduk.Items
                Dim k As KategoriItem = TryCast(obj, KategoriItem)
                If k IsNot Nothing AndAlso k.Id = produkAsal.IdKategori Then
                    cmbKategoriProduk.SelectedItem = obj
                    Exit For
                End If
            Next

            Dim urutanStatus As Integer = cmbStatusProduk.Items.IndexOf(produkAsal.Status)
            cmbStatusProduk.SelectedIndex = If(urutanStatus >= 0, urutanStatus, 0)
        End If
    End Sub

    Private Sub MuatKategori()
        Try
            cmbKategoriProduk.Items.Clear()
            For Each k In ProdukRepository.AmbilKategori()
                cmbKategoriProduk.Items.Add(k)
            Next
        Catch ex As Exception
            MessageBox.Show("Daftar kategori tidak dapat dimuat." & vbCrLf & ex.Message,
                            "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Menerima 45000, 45.000, 45000,50, atau Rp45.000.
    Private Function BacaHarga(teks As String, ByRef harga As Decimal) As Boolean
        Dim bersih As String = teks.Trim().Replace(" ", "")

        ' Menghapus awalan Rp tanpa membedakan huruf besar/kecil.
        If bersih.StartsWith("Rp", StringComparison.OrdinalIgnoreCase) Then
            bersih = bersih.Substring(2)
        End If

        If bersih = "" Then Return False

        Return Decimal.TryParse(
        bersih,
        NumberStyles.AllowThousands Or NumberStyles.AllowDecimalPoint,
        budayaId,
        harga
    )
    End Function


    Private Sub btnSimpanProduk_Click(sender As Object, e As EventArgs) Handles btnSimpanProduk.Click
        Dim harga As Decimal

        If txtNamaProduk.Text.Trim() = "" Then
            MessageBox.Show("Nama produk harus diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNamaProduk.Focus()
            Return
        End If

        Dim kategoriDipilih As KategoriItem = TryCast(cmbKategoriProduk.SelectedItem, KategoriItem)
        If kategoriDipilih Is Nothing Then
            MessageBox.Show("Kategori harus dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbKategoriProduk.Focus()
            Return
        End If

        If Not BacaHarga(txtHargaProduk.Text, harga) OrElse harga < 0D Then
            MessageBox.Show("Masukkan harga berupa angka yang benar, contoh: 45000.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHargaProduk.Focus()
            Return
        End If

        harga = Math.Round(harga, 2)
        If harga > 99999999D Then
            MessageBox.Show("Harga terlalu besar (maksimal 99.999.999).", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHargaProduk.Focus()
            Return
        End If

        If cmbStatusProduk.SelectedIndex < 0 Then
            MessageBox.Show("Status produk harus dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbStatusProduk.Focus()
            Return
        End If

        Dim item As New ProdukItem With {
            .Id = If(produkAsal Is Nothing, 0, produkAsal.Id),
            .IdKategori = kategoriDipilih.Id,
            .Kategori = kategoriDipilih.Nama,
            .Nama = txtNamaProduk.Text.Trim(),
            .Harga = harga,
            .Deskripsi = txtDeskripsiProduk.Text.Trim(),
            .Status = cmbStatusProduk.Text
        }

        Dim berhasil As Boolean = False
        btnSimpanProduk.Enabled = False

        Try
            If produkAsal Is Nothing Then
                item.Id = ProdukRepository.TambahProduk(item)
                berhasil = True
            ElseIf ProdukRepository.UbahProduk(item) Then
                berhasil = True
            Else
                MessageBox.Show("Produk tidak ditemukan di database (mungkin sudah dihapus).",
                                "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("Produk gagal disimpan." & vbCrLf & ex.Message,
                            "Kesalahan Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            btnSimpanProduk.Enabled = True
        End Try

        If Not berhasil Then Return

        item.Kode = "PRD" & item.Id.ToString("000")
        DataProduk = item
        Me.DialogResult = DialogResult.OK
    End Sub

    Private Sub btnBatalProduk_Click(sender As Object, e As EventArgs) Handles btnBatalProduk.Click
        Me.DialogResult = DialogResult.Cancel
    End Sub

End Class