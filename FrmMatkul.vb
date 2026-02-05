Imports MySql.Data.MySqlClient

Public Class FrmMatkul
    Dim PosisiHalaman As Integer = 0
    Dim JumlahBarisPerHalaman As Integer = 10
    Dim TotalBaris As Integer = 0
    Dim IsLoading As Boolean = True
    Dim IsDataReady As Boolean = False

    Private Sub FrmMatkul_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        IsLoading = True

        ' Isi ComboBox Kategori Semester
        CbKatSemester.Items.Clear()
        CbKatSemester.Items.AddRange(New Object() {"ALL", "Ganjil", "Genap"})
        CbKatSemester.SelectedIndex = 0

        ' Kosongkan ComboBox Angka Semester di awal
        CbAngkaSemester.Items.Clear()
        CbAngkaSemester.Items.Add("ALL")
        CbAngkaSemester.SelectedIndex = 0

        Call TampilkanProdi()
        IsLoading = False
        Call TampilkanDataMatkul()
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

            CbJurusan.DataSource = DT
            CbJurusan.DisplayMember = "Nm_Prodi"
            CbJurusan.ValueMember = "Kd_Prodi"
        Catch ex As Exception
            MsgBox("Gagal muat prodi: " & ex.Message)
        End Try
    End Sub

    Sub AturGridMatkul()
        With DataGridView1
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            ' Kolom NO
            .Columns(0).HeaderText = "NO"
            .Columns(0).Width = 40
            .Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' Kolom Data (Sesuai database tbl_matakuliah)
            .Columns("Kd_Matkul").HeaderText = "KODE"
            .Columns("Nm_Matkul").HeaderText = "NAMA MATAKULIAH"
            .Columns("Sks_Matkul").HeaderText = "SKS"
            .Columns("Teori_Matkul").HeaderText = "SKS TEORI"
            .Columns("Praktek_Matkul").HeaderText = "SKS PRAKTIKUM"
            .Columns("Semester_Matkul").HeaderText = "SEMESTER"
            .Columns("Nama_Semester").HeaderText = "NAMA SEMESTER"

            ' Pengaturan tampilan lainnya
            .Columns("Nm_Matkul").Width = 200
            .Columns("Sks_Matkul").Width = 40
            .Columns("Teori_Matkul").Width = 80
            .Columns("Praktek_Matkul").Width = 120
            .Columns("Semester_Matkul").Width = 90

            .RowHeadersVisible = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AllowUserToAddRows = False
        End With
    End Sub

    Sub TampilkanDataMatkul()
        If IsLoading Then Exit Sub
        Try
            Call KoneksiDb()
            Dim prodi As String = CbJurusan.SelectedValue.ToString()
            Dim semester As String = CbAngkaSemester.Text
            Dim cari As String = "%" & TxtCari.Text & "%"

            ' Query JOIN untuk menghubungkan Prodi ke Mata Kuliah melalui Dosen Pengampu
            Dim sql As String = "SELECT DISTINCT m.Kd_Matkul, m.Nm_Matkul, m.Sks_Matkul, m.Teori_Matkul, m.Praktek_Matkul, m.Semester_Matkul, " &
                           "CASE WHEN m.Semester_Matkul % 2 = 1 THEN 'GANJIL' ELSE 'GENAP' END AS Nama_Semester " &
                           "FROM tbl_matakuliah m " &
                           "LEFT JOIN tbl_dosenpengampu_matkul dp ON m.Kd_Matkul = dp.Kd_Matkul " &
                           "LEFT JOIN tbl_dosen d ON dp.Kd_Dosen = d.Kd_Dosen " &
                           "WHERE (d.Kd_Prodi = @prodi OR @prodi = 'ALL') " &
                           "AND (m.Semester_Matkul = @sem OR @sem = 'ALL') " &
                           "AND (m.Nm_Matkul LIKE @cari) " &
                           "ORDER BY m.Semester_Matkul ASC, m.Kd_Matkul ASC LIMIT @limit OFFSET @offset"

            Dim CMD As New MySqlCommand(sql, DBKoneksi)
            CMD.Parameters.AddWithValue("@prodi", prodi)
            CMD.Parameters.AddWithValue("@sem", semester)
            CMD.Parameters.AddWithValue("@cari", cari)
            CMD.Parameters.AddWithValue("@limit", JumlahBarisPerHalaman)
            CMD.Parameters.AddWithValue("@offset", PosisiHalaman * JumlahBarisPerHalaman)

            Dim DA As New MySqlDataAdapter(CMD)
            Dim DT As New DataTable
            DA.Fill(DT)

            ' Tambahkan Kolom NO untuk DataGridView
            Dim DTFinal As New DataTable
            DTFinal.Columns.Add("NO", GetType(Integer))
            DTFinal.Merge(DT)

            For i As Integer = 0 To DTFinal.Rows.Count - 1
                DTFinal.Rows(i)("NO") = (PosisiHalaman * JumlahBarisPerHalaman) + i + 1
            Next

            DataGridView1.DataSource = DTFinal
            Call AturGridMatkul()

            ' Hitung Total Baris untuk validasi data kosong (Gunakan JOIN yang sama)
            Dim sqlTotal As String = "SELECT COUNT(DISTINCT m.Kd_Matkul) FROM tbl_matakuliah m " &
                                 "LEFT JOIN tbl_dosenpengampu_matkul dp ON m.Kd_Matkul = dp.Kd_Matkul " &
                                 "LEFT JOIN tbl_dosen d ON dp.Kd_Dosen = d.Kd_Dosen " &
                                 "WHERE (d.Kd_Prodi = @prodi OR @prodi = 'ALL') " &
                                 "AND (m.Semester_Matkul = @sem OR @sem = 'ALL') AND (m.Nm_Matkul LIKE @cari)"
            Dim cmdTotal As New MySqlCommand(sqlTotal, DBKoneksi)
            cmdTotal.Parameters.AddWithValue("@prodi", prodi)
            cmdTotal.Parameters.AddWithValue("@sem", semester)
            cmdTotal.Parameters.AddWithValue("@cari", cari)
            TotalBaris = Convert.ToInt32(cmdTotal.ExecuteScalar)

            Call UpdateFooter()
        Catch ex As Exception
            MsgBox("Gagal filter relasi: " & ex.Message)
        End Try
    End Sub

    ' --- PROSEDUR BARU UNTUK VALIDASI OTOMATIS ---
    Private Sub CekDataDanValidasi()
        If IsLoading Then Exit Sub

        ' 1. Tarik data dari database (Update TotalBaris)
        PosisiHalaman = 0
        Call TampilkanDataMatkul()

        ' 2. Jika bukan "ALL"
        If CbJurusan.SelectedValue IsNot Nothing AndAlso CbJurusan.SelectedValue.ToString() <> "ALL" Then

            ' 3. Jika Semester BELUM dipilih (Masih "ALL" atau Index 0)
            If CbKatSemester.SelectedIndex <= 0 OrElse CbAngkaSemester.SelectedIndex <= 0 Then
                ' Jangan munculkan pesan data kosong, cukup informasikan pilih semester
                ' (Ini akan muncul saat User klik Prodi tapi belum klik Semester)
                Exit Sub
            End If

            ' 4. Jika Semester SUDAH dipilih tapi DATA TETAP 0
            If TotalBaris = 0 Then
                Dim pesan As String = "Data mata kuliah untuk prodi '" & CbJurusan.Text &
                                     "' pada " & CbKatSemester.Text & " semester " & CbAngkaSemester.Text &
                                     " masih kosong. Tambah data baru?"

                Dim konfirmasi As DialogResult = MessageBox.Show(pesan, "Data Kosong",
                                                 MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If konfirmasi = DialogResult.Yes Then
                    ' Panggil BtnTambah secara programmatik karena validasinya sudah sama
                    Call BtnTambah_Click(Nothing, Nothing)
                End If
            End If
        End If
    End Sub

    Private Sub CbJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbJurusan.SelectedIndexChanged
        Call CekDataDanValidasi()
    End Sub

    Sub UpdateFooter()
        Dim totalHal As Integer = Math.Ceiling(TotalBaris / JumlahBarisPerHalaman)
        If totalHal <= 0 Then totalHal = 0

        LbBarishHal.Text = TotalBaris.ToString()
        LbJumlahHal.Text = totalHal.ToString()
        LbJumlahBarisEntires.Text = DataGridView1.Rows.Count.ToString()

        LbJumlahBarisEntires.Text = DataGridView1.Rows.Count.ToString()

        ' Sinkronisasi Binding Navigator
        If TotalBaris = 0 Then
            BindingNavigatorPositionItem.Text = "0"
        Else
            BindingNavigatorPositionItem.Text = (PosisiHalaman + 1).ToString()
        End If

        BindingNavigatorCountItem.Text = "of " & totalHal.ToString()
    End Sub

    Private Sub CbKatSemester_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbKatSemester.SelectedIndexChanged
        ' Cegah eksekusi saat loading
        If IsLoading Then Exit Sub

        CbAngkaSemester.Items.Clear()
        CbAngkaSemester.Items.Add("ALL")

        If CbKatSemester.Text = "Ganjil" Then
            ' Jika Ganjil: 1, 3, 5, 7
            CbAngkaSemester.Items.AddRange(New Object() {"1", "3", "5", "7"})
        ElseIf CbKatSemester.Text = "Genap" Then
            ' Jika Genap: 2, 4, 6, 8
            CbAngkaSemester.Items.AddRange(New Object() {"2", "4", "6", "8"})
        End If

        ' Reset ke pilihan "ALL" setiap kali kategori berubah
        CbAngkaSemester.SelectedIndex = 0

        ' Jalankan filter data
        PosisiHalaman = 0
        Call CekDataDanValidasi()
    End Sub

    Private Sub CbAngkaSemester_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbAngkaSemester.SelectedIndexChanged
        Call CekDataDanValidasi()
    End Sub

    Private Sub BindingNavigatorMoveFirstItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveFirstItem.Click
        PosisiHalaman = 0
        Call TampilkanDataMatkul()
    End Sub

    Private Sub BindingNavigatorMovePreviousItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMovePreviousItem.Click
        If PosisiHalaman > 0 Then
            PosisiHalaman -= 1
            Call TampilkanDataMatkul()
        End If
    End Sub

    Private Sub BindingNavigatorMoveNextItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveNextItem.Click
        Dim totalHal As Integer = Math.Ceiling(TotalBaris / JumlahBarisPerHalaman)
        If PosisiHalaman < totalHal - 1 Then
            PosisiHalaman += 1
            Call TampilkanDataMatkul()
        End If
    End Sub

    Private Sub BindingNavigatorMoveLastItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveLastItem.Click
        Dim totalHal As Integer = Math.Ceiling(TotalBaris / JumlahBarisPerHalaman)
        If totalHal > 0 Then
            PosisiHalaman = totalHal - 1
            Call TampilkanDataMatkul()
        End If
    End Sub

    Private Sub BindingNavigatorPositionItem_KeyDown(sender As Object, e As KeyEventArgs) Handles BindingNavigatorPositionItem.KeyDown
        If e.KeyCode = Keys.Enter Then
            Dim targetHal As Integer
            If Integer.TryParse(BindingNavigatorPositionItem.Text, targetHal) Then
                Dim totalHal As Integer = Math.Ceiling(TotalBaris / JumlahBarisPerHalaman)
                If targetHal > 0 And targetHal <= totalHal Then
                    PosisiHalaman = targetHal - 1
                    Call TampilkanDataMatkul()
                Else
                    BindingNavigatorPositionItem.Text = (PosisiHalaman + 1).ToString()
                End If
            End If
        End If
    End Sub

    Private Sub BtnCari_Click(sender As Object, e As EventArgs) Handles BtnCari.Click
        ' 2. Jika validasi lolos, jalankan pencarian
        ' Reset posisi halaman ke nol agar pencarian dimulai dari awal
        PosisiHalaman = 0

        ' Panggil prosedur tampil data yang sudah menggunakan filter cari
        Call TampilkanDataMatkul()

        ' 3. Beri informasi jika data tidak ditemukan
        '
        If TotalBaris > 0 Then
            IsDataReady = True
        Else
            IsDataReady = False
            MessageBox.Show("Data mata kuliah '" & TxtCari.Text & "' tidak ditemukan.",
                            "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            TxtCari.Clear()

            ' Reset posisi halaman ke awal
            PosisiHalaman = 0

            ' Panggil ulang TampilkanDataMatkul() 
            ' Karena TxtCari sudah kosong, maka query akan otomatis 
            ' hanya memfilter berdasarkan CbJurusan (Prodi) saja.
            Call TampilkanDataMatkul()

            ' Fokuskan kembali ke textbox cari untuk input baru
            TxtCari.Focus()
        End If
    End Sub

    Private Sub TxtCari_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtCari.KeyDown
        If e.KeyCode = Keys.Enter Then
            ' Memicu klik pada tombol cari secara otomatis
            BtnCari.PerformClick()

            ' Menghilangkan suara 'beep' windows saat tekan enter
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub BtnTambah_Click(sender As Object, e As EventArgs) Handles BtnTambah.Click
        ' 1. Validasi: Wajib pilih filter spesifik
        If CbJurusan.SelectedIndex <= 0 OrElse CbJurusan.SelectedValue.ToString() = "ALL" Then
            MessageBox.Show("Silakan pilih Program Studi terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If CbKatSemester.SelectedIndex <= 0 OrElse CbKatSemester.Text = "ALL" Then
            MessageBox.Show("Silakan pilih Kategori Semester!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If CbAngkaSemester.SelectedIndex <= 0 OrElse CbAngkaSemester.Text = "ALL" Then
            MessageBox.Show("Silakan pilih Angka Semester!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2. Buka FormBioMatkul dan kirim parameter lengkap
        Dim frm As New FormBioMatkul
        frm.IsEditMode = False
        frm.ProdiTerpilih = CbJurusan.SelectedValue.ToString() ' Mengirim Kode (misal: P01)
        frm.NmProdiTerpilih = CbJurusan.Text.ToUpper()        ' Mengirim Nama untuk Inisial TRPL
        frm.KatSemesterTerpilih = CbKatSemester.Text         ' Mengirim Ganjil/Genap
        frm.AngkaSemesterTerpilih = CbAngkaSemester.Text     ' Mengirim Angka 1, 2, dst

        If frm.ShowDialog() = DialogResult.OK Then
            Call TampilkanDataMatkul()
        End If
    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        ' 1. Validasi Header
        If e.RowIndex < 0 Then Exit Sub

        ' 2. Validasi status Cari
        If Not IsDataReady Then
            MessageBox.Show("Silakan Cari Data Terlebih Dahulu Untuk Melakukan Edit.", "Akses Terkunci", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 3. Ambil Row
        Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
        If row.Cells("Kd_Matkul").Value Is Nothing Then Exit Sub

        ' 4. Inisialisasi Form
        Dim frm As New FormBioMatkul
        frm.IsEditMode = True

        frm.SksTerpilih = row.Cells("Sks_Matkul").Value.ToString()
        frm.TextTeoriMatkulTerpilih = row.Cells("Teori_Matkul").Value.ToString()
        frm.TextPraktekMatkulTerpilih = row.Cells("Praktek_Matkul").Value.ToString()

        ' --- PENGIRIMAN DATA ---
        ' Simpan data ke variabel Public di FormBio dulu agar aman
        frm.ProdiTerpilih = CbJurusan.SelectedValue.ToString()
        frm.NmProdiTerpilih = CbJurusan.Text
        frm.KatSemesterTerpilih = row.Cells("Nama_Semester").Value.ToString()
        frm.AngkaSemesterTerpilih = row.Cells("Semester_Matkul").Value.ToString()

        ' Mengisi identitas ke objek langsung
        frm.lbKodeMatkul.Text = row.Cells("Kd_Matkul").Value.ToString()
        frm.TextNamaMatkul.Text = row.Cells("Nm_Matkul").Value.ToString()


        ' Sinkronisasi ComboBox Semester
        frm.CmbNmSemesterMatkul.Text = row.Cells("Nama_Semester").Value.ToString()
        frm.CmbSemester.Text = row.Cells("Semester_Matkul").Value.ToString()

        ' 5. Tampilkan Form
        If frm.ShowDialog() = DialogResult.OK Then
            Call TampilkanDataMatkul()
        End If
    End Sub

    Private Sub BtnBatal_Click(sender As Object, e As EventArgs) Handles BtnBatal.Click
        Me.Close()
    End Sub
End Class