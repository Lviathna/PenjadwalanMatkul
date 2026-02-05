Imports MySql.Data.MySqlClient

Public Class FrmDosen
    Dim PosisiHalaman As Integer = 0
    Dim JumlahBarisPerHalaman As Integer = 10
    Dim TotalBaris As Integer = 0
    Dim IsLoading As Boolean = True

    Private Sub FrmDosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        IsLoading = True

        ' Inisialisasi ComboBox Pagination
        CbEntries.Items.Clear()
        CbEntries.Items.AddRange(New Object() {"10", "20", "25", "30"})
        CbEntries.SelectedIndex = 0

        ' Muat Data
        Call TampilkanProdi()

        IsLoading = False
        Call TampilkanDataDosen()
    End Sub

    Sub TampilkanProdi()
        Try
            Call KoneksiDb()
            Dim DA As New MySqlDataAdapter("SELECT Kd_Prodi, Nm_Prodi FROM tb_prodi ORDER BY Nm_Prodi ASC", DBKoneksi)
            Dim DT As New DataTable
            DA.Fill(DT)

            Dim dr As DataRow = DT.NewRow()
            dr("Kd_Prodi") = "ALL"
            dr("Nm_Prodi") = "ALL"
            DT.Rows.InsertAt(dr, 0)

            CbNamaJurusan.DataSource = DT
            CbNamaJurusan.DisplayMember = "Nm_Prodi"
            CbNamaJurusan.ValueMember = "Kd_Prodi"
        Catch ex As Exception
            MsgBox("Gagal muat prodi: " & ex.Message)
        End Try
    End Sub

    Sub AturGrid()
        With DataGridView1
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .Columns(0).Width = 40   ' NO
            .Columns(1).HeaderText = "KODE DOSEN"
            .Columns(2).HeaderText = "NIDN"
            .Columns(3).HeaderText = "NAMA LENGKAP"
            .Columns(4).HeaderText = "L/P"
            .Columns(5).HeaderText = "ALAMAT"
            .Columns(6).HeaderText = "NO TELEPON"
            .RowHeadersVisible = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
        End With
    End Sub

    Sub UpdateFooter()
        Dim totalHal As Integer = Math.Ceiling(TotalBaris / JumlahBarisPerHalaman)
        If totalHal = 0 Then totalHal = 1

        lbbarishal.Text = TotalBaris.ToString()
        lbJumlahHal.Text = totalHal.ToString()
        lbJumlahEntries.Text = DataGridView1.Rows.Count.ToString()

        ' Jika data 0, posisi halaman juga harus 0 (bukan 1)
        If TotalBaris = 0 Then
            BindingNavigatorPositionItem.Text = "0"
        Else
            BindingNavigatorPositionItem.Text = (PosisiHalaman + 1).ToString()
        End If

        BindingNavigatorCountItem.Text = "of " & totalHal.ToString()
    End Sub

    Sub TampilkanDataDosen()
        If IsLoading Then Exit Sub
        Try
            Call KoneksiDb()
            Dim prodi As String = CbNamaJurusan.SelectedValue.ToString()
            Dim cari As String = "%" & TxtCariNama.Text & "%"

            ' 1. Hitung Total Data untuk Pagination
            Dim sqlTotal As String = "SELECT COUNT(*) FROM tbl_dosen WHERE (Kd_Prodi = @prodi OR @prodi = 'ALL') AND (Nm_Dosen LIKE @cari)"
            Dim cmdTotal As New MySqlCommand(sqlTotal, DBKoneksi)
            cmdTotal.Parameters.AddWithValue("@prodi", prodi)
            cmdTotal.Parameters.AddWithValue("@cari", cari)
            TotalBaris = Convert.ToInt32(cmdTotal.ExecuteScalar)

            ' 2. Query Data dengan Limit & Offset
            Dim sql As String = "SELECT Kd_Dosen, NIDN_Dosen, Nm_Dosen, Jk_Dosen, Notlp_Dosen, Email_Dosen " &
                               "FROM tbl_dosen WHERE (Kd_Prodi = @prodi OR @prodi = 'ALL') AND (Nm_Dosen LIKE @cari) " &
                               "LIMIT @limit OFFSET @offset"

            Dim CMD As New MySqlCommand(sql, DBKoneksi)
            CMD.Parameters.AddWithValue("@prodi", prodi)
            CMD.Parameters.AddWithValue("@cari", cari)
            CMD.Parameters.AddWithValue("@limit", JumlahBarisPerHalaman)
            CMD.Parameters.AddWithValue("@offset", PosisiHalaman * JumlahBarisPerHalaman)

            Dim DA As New MySqlDataAdapter(CMD)
            Dim DT As New DataTable
            DA.Fill(DT)

            ' Penomoran Otomatis
            Dim DTFinal As New DataTable
            DTFinal.Columns.Add("NO", GetType(Integer))
            DTFinal.Merge(DT)
            For i As Integer = 0 To DTFinal.Rows.Count - 1
                DTFinal.Rows(i)("NO") = (PosisiHalaman * JumlahBarisPerHalaman) + i + 1
            Next

            DataGridView1.DataSource = DTFinal
            Call AturGrid()
            Call UpdateFooter()
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub CbNamaJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbNamaJurusan.SelectedIndexChanged
        ' 1. Hindari eksekusi saat form sedang proses loading awal
        If IsLoading Then Exit Sub

        ' 2. Cek apakah ada item yang dipilih dan bukan "ALL"
        If CbNamaJurusan.SelectedValue IsNot Nothing AndAlso CbNamaJurusan.SelectedValue.ToString() <> "ALL" Then
            Dim kodeFull As String = CbNamaJurusan.SelectedValue.ToString()

            ' 3. Mengambil 2 karakter terakhir (Tetap 2 digit)
            ' Jika kode prodi adalah "PR001", maka hasil adalah "01"
            lbKodeJurusan.Text = Microsoft.VisualBasic.Strings.Right(kodeFull, 2)

            ' 4. Reset halaman dan muat data untuk menghitung TotalBaris
            PosisiHalaman = 0
            Call TampilkanDataDosen()

            ' 5. VALIDASI DATA KOSONG: Muncul otomatis saat pilih Prodi jika data tidak ada
            If TotalBaris = 0 Then
                Dim pesan As String = "Data dosen pada prodi '" & CbNamaJurusan.Text & "' masih kosong." & vbCrLf &
                                 "Apakah Anda ingin menambah data dosen baru untuk prodi ini?"

                Dim konfirmasi As DialogResult = MessageBox.Show(pesan, "Data Kosong",
                                             MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                ' Jika user klik YES, buka Form Bio Dosen mode tambah
                If konfirmasi = DialogResult.Yes Then
                    Call BukaFormTambahDosen()
                End If
            End If
        Else
            ' Jika "ALL" atau kosong, set default ke "00"
            lbKodeJurusan.Text = "00"
            PosisiHalaman = 0
            Call TampilkanDataDosen()
        End If
    End Sub

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        If CbNamaJurusan.SelectedIndex <= 0 Then
            MessageBox.Show("Pilih Prodi terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        PosisiHalaman = 0
        Call TampilkanDataDosen()
    End Sub

    Private Sub BtnTambahData_Click(sender As Object, e As EventArgs) Handles BtnTambahData.Click
        ' Validasi dasar: Harus pilih prodi spesifik
        If CbNamaJurusan.SelectedIndex <= 0 Or CbNamaJurusan.SelectedValue.ToString() = "ALL" Then
            MessageBox.Show("Silakan pilih Program Studi terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Langsung buka form tambah
        Call BukaFormTambahDosen()
    End Sub

    Private Sub BukaFormTambahDosen()
        Dim frm As New FormBioDosen
        frm.IsEditMode = False
        frm.ProdiTerpilih = CbNamaJurusan.SelectedValue.ToString()
        frm.ShowDialog()

        ' Refresh grid setelah input data baru
        Call TampilkanDataDosen()
    End Sub

    Private Sub BindingNavigatorMoveFirstItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveFirstItem.Click
        ' Set posisi ke 0 (Halaman 1)
        PosisiHalaman = 0
        Call TampilkanDataDosen()
    End Sub

    Private Sub BindingNavigatorMovePreviousItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMovePreviousItem.Click
        ' Cek jika posisi lebih besar dari 0 agar tidak minus
        If PosisiHalaman > 0 Then
            PosisiHalaman -= 1
            Call TampilkanDataDosen()
        End If
    End Sub

    Private Sub BindingNavigatorMoveNextItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveNextItem.Click
        ' Hitung apakah masih ada data di halaman berikutnya
        If (PosisiHalaman + 1) * JumlahBarisPerHalaman < TotalBaris Then
            PosisiHalaman += 1
            Call TampilkanDataDosen()
        Else
            MessageBox.Show("Anda sudah berada di halaman terakhir.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub BindingNavigatorMoveLastItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveLastItem.Click
        ' Hitung indeks halaman terakhir
        Dim maxHalaman As Integer = Math.Ceiling(TotalBaris / JumlahBarisPerHalaman) - 1

        If maxHalaman < 0 Then maxHalaman = 0

        If PosisiHalaman < maxHalaman Then
            PosisiHalaman = maxHalaman
            Call TampilkanDataDosen()
        End If
    End Sub

    Private Sub DataGridView1_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridView1.CellMouseDoubleClick
        ' 1. Validasi: Pastikan Prodi sudah dipilih (Bukan "ALL" atau index 0)
        If CbNamaJurusan.SelectedIndex <= 0 Or CbNamaJurusan.SelectedValue.ToString() = "ALL" Then
            MessageBox.Show("Silakan pilih Program Studi terlebih dahulu!", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            CbNamaJurusan.Focus()
            Exit Sub
        End If

        ' 2. Validasi: Pastikan User sudah mengetik nama di kotak pencarian
        If String.IsNullOrWhiteSpace(TxtCariNama.Text) Then
            MessageBox.Show("Silakan ketik nama dosen di kolom pencarian dan klik 'Cari' sebelum melakukan edit!", "Pencarian Diperlukan", MessageBoxButtons.OK, MessageBoxIcon.Information)
            TxtCariNama.Focus()
            Exit Sub
        End If

        ' 3. Validasi: Pastikan baris yang diklik valid (bukan header) dan data tidak kosong
        If e.RowIndex >= 0 Then
            ' Ambil ID (Kode Dosen atau NIK) dari kolom index 1
            Dim idTerpilih As String = DataGridView1.Rows(e.RowIndex).Cells(1).Value?.ToString()

            If Not String.IsNullOrEmpty(idTerpilih) Then
                ' Buka Form Biografi dalam Mode Edit
                Dim frm As New FormBioDosen
                frm.IsEditMode = True
                frm.ID_Terpilih = idTerpilih
                frm.ProdiTerpilih = CbNamaJurusan.SelectedValue.ToString() ' Kirim kode prodi yang aktif

                frm.ShowDialog()

                ' Refresh grid setelah kembali dari form edit
                TxtCariNama.Clear() ' Membersihkan textbox pencarian
                PosisiHalaman = 0
                Call TampilkanDataDosen()
            End If
        End If
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        Me.Close()
    End Sub
End Class

