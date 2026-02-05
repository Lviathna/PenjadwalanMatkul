Imports MySql.Data.MySqlClient

Public Class FormDosenPengampu
    Private isloading As Boolean = True
    Private bsPengampu As New BindingSource()
    Private totalData As Integer = 0
    Private barisPerHalaman As Integer = 10
    Private halamanAktif As Integer = 1
    Private totalHalaman As Integer = 1

    Private Sub FormDosenPengampu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        isloading = True
        BindingNavigator1.CountItemFormat = "Halaman dari {0}"

        Call TampilkanNamaProdi()
        If CbNmSemester.Items.Count = 0 Then
            CbNmSemester.Items.AddRange(New Object() {"GANJIL", "GENAP"})
        End If

        If CbEntries.Items.Count = 0 Then
            CbEntries.Items.AddRange(New Object() {"10", "15", "25", "50"})
            CbEntries.SelectedIndex = 0
        End If

        Call TampilkanDataPengampu()
        Call AturGrid()
        isloading = False
    End Sub

    Sub AturGrid()
        If DataGridView1.Columns.Count = 0 Then Exit Sub
        With DataGridView1
            .RowHeadersVisible = True
            .RowHeadersWidth = 50
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            If .Columns.Count >= 11 Then
                .Columns(0).Width = 70  ' KODE
                .Columns(1).Width = 80  ' NIK
                .Columns(2).Width = 100 ' NIDN
                .Columns(3).Width = 150 ' NAMA DOSEN
                .Columns(4).Width = 100 ' KODE MATAKULIAH
                .Columns(5).Width = 200 ' NAMA MATAKULIAH
                .Columns(10).Width = 80 ' KELAS
            End If
        End With
    End Sub

    Sub TampilkanDataPengampu()
        Dim tempLoading As Boolean = isloading
        isloading = True
        Try
            Call KoneksiDb()

            Dim kdProdi As String = If(CbNmJurusan.SelectedValue Is Nothing, "", CbNmJurusan.SelectedValue.ToString())
            Dim nmSemesterKet As String = CbNmSemester.Text
            Dim offset As Integer = (halamanAktif - 1) * barisPerHalaman

            ' --- 1. HITUNG TOTAL DATA ---
            Dim sqlCount As String = "SELECT COUNT(*) FROM tbl_dosenpengampu_matkul pm " &
                                     "JOIN tbl_dosen d ON pm.Kd_Dosen = d.Kd_Dosen " &
                                     "JOIN tbl_matakuliah m ON pm.Kd_Matkul = m.Kd_Matkul " &
                                     "WHERE 1=1 "

            If kdProdi <> "" And kdProdi <> "ALL" Then sqlCount &= " AND d.Kd_Prodi = @KdProdi "
            If nmSemesterKet <> "" Then sqlCount &= " AND (CASE WHEN m.Semester_Matkul % 2 = 0 THEN 'GENAP' ELSE 'GANJIL' END) = @NmSemester "

            Using cmdCount As New MySqlCommand(sqlCount, DBKoneksi)
                If kdProdi <> "" And kdProdi <> "ALL" Then cmdCount.Parameters.AddWithValue("@KdProdi", kdProdi)
                If nmSemesterKet <> "" Then cmdCount.Parameters.AddWithValue("@NmSemester", nmSemesterKet.ToUpper())
                totalData = Convert.ToInt32(cmdCount.ExecuteScalar())
            End Using

            ' --- 2. HITUNG HALAMAN ---
            totalHalaman = Math.Ceiling(totalData / barisPerHalaman)
            If totalHalaman <= 0 Then totalHalaman = 1
            If halamanAktif > totalHalaman Then halamanAktif = totalHalaman

            ' --- 3. QUERY UTAMA ---
            Dim sql As String = "SELECT pm.Kd_Pengampu AS 'KODE', d.Kd_Dosen AS 'NIK', d.NIDN_Dosen AS 'NIDN', d.Nm_Dosen AS 'NAMA DOSEN', " &
                                "pm.Kd_Matkul AS 'KODE MATAKULIAH', m.Nm_Matkul AS 'NAMA MATAKULIAH', " &
                                "m.Sks_Matkul AS 'SKS', m.Teori_Matkul AS 'SKS TEORI', m.Praktek_Matkul AS 'SKS PRAKTEK', " &
                                "m.Semester_Matkul AS 'SEMESTER', pm.Nama_Kelas AS 'KELAS', pm.Tahun_Akademik AS 'TAHUN AKADEMIK', " &
                                "IF(m.Semester_Matkul % 2 = 0, 'GENAP', 'GANJIL') AS 'NAMA SEMESTER' " &
                                "FROM tbl_dosenpengampu_matkul pm " &
                                "JOIN tbl_dosen d ON pm.Kd_Dosen = d.Kd_Dosen " &
                                "JOIN tbl_matakuliah m ON pm.Kd_Matkul = m.Kd_Matkul " &
                                "WHERE 1=1 "

            If kdProdi <> "" And kdProdi <> "ALL" Then sql &= " AND d.Kd_Prodi = @KdProdi "
            If nmSemesterKet <> "" Then sql &= " AND (CASE WHEN m.Semester_Matkul % 2 = 0 THEN 'GENAP' ELSE 'GANJIL' END) = @NmSemester "

            sql &= " ORDER BY pm.Kd_Pengampu ASC LIMIT @Limit OFFSET @Offset"

            Using CMD As New MySqlCommand(sql, DBKoneksi)
                CMD.Parameters.AddWithValue("@Limit", barisPerHalaman)
                CMD.Parameters.AddWithValue("@Offset", offset)
                If kdProdi <> "" And kdProdi <> "ALL" Then CMD.Parameters.AddWithValue("@KdProdi", kdProdi)
                If nmSemesterKet <> "" Then CMD.Parameters.AddWithValue("@NmSemester", nmSemesterKet.ToUpper())

                Using DA As New MySqlDataAdapter(CMD)
                    Dim DT As New DataTable
                    DA.Fill(DT)
                    DataGridView1.DataSource = DT

                    lbtotalbaris.Text = totalData.ToString()
                    lbJumlahHal.Text = totalHalaman.ToString()
                    lbBarisEntri.Text = DT.Rows.Count.ToString()
                End Using
            End Using

            ' --- 4. SINKRONISASI BINDING NAVIGATOR ---
            Dim dummyDT As New DataTable
            For i = 1 To totalHalaman : dummyDT.Rows.Add() : Next

            bsPengampu.DataSource = dummyDT
            BindingNavigator1.BindingSource = bsPengampu
            bsPengampu.Position = halamanAktif - 1

        Catch ex As Exception
            MsgBox("Gagal memuat data: " & ex.Message, vbCritical)
        Finally
            isloading = tempLoading
        End Try
    End Sub

    Sub TampilkanNamaProdi()
        Try
            Call KoneksiDb()
            Dim sql As String = "SELECT Kd_Prodi, Nm_Prodi FROM tb_prodi ORDER BY Nm_Prodi ASC"

            Using DA As New MySqlDataAdapter(sql, DBKoneksi)
                Dim DT As New DataTable
                DA.Fill(DT)

                Dim row As DataRow = DT.NewRow()
                row("Kd_Prodi") = ""
                row("Nm_Prodi") = "-- Pilih Jurusan --"
                DT.Rows.InsertAt(row, 0)

                CbNmJurusan.DataSource = DT
                CbNmJurusan.DisplayMember = "Nm_Prodi"
                CbNmJurusan.ValueMember = "Kd_Prodi"

                CbNmJurusan.SelectedIndex = 0
            End Using
        Catch ex As Exception
            MsgBox("Gagal memuat data jurusan: " & ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub BindingNavigatorMoveNextItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveNextItem.Click
        If halamanAktif < totalHalaman Then
            halamanAktif += 1
            TampilkanDataPengampu()
        End If
    End Sub

    Private Sub BindingNavigatorMovePreviousItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMovePreviousItem.Click
        If halamanAktif > 1 Then
            halamanAktif -= 1
            TampilkanDataPengampu()
        End If
    End Sub

    Private Sub BindingNavigatorMoveFirstItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveFirstItem.Click
        halamanAktif = 1
        TampilkanDataPengampu()
    End Sub

    Private Sub BindingNavigatorMoveLastItem_Click(sender As Object, e As EventArgs) Handles BindingNavigatorMoveLastItem.Click
        halamanAktif = totalHalaman
        TampilkanDataPengampu()
    End Sub

    Private Sub CbEntries_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbEntries.SelectedIndexChanged
        If Not isloading Then
            barisPerHalaman = Val(CbEntries.Text)
            halamanAktif = 1
            Call TampilkanDataPengampu()
        End If
    End Sub

    Private Sub CbNmJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbNmJurusan.SelectedIndexChanged
        If Not isloading Then
            halamanAktif = 1
            Call TampilkanDataPengampu()
        End If
    End Sub

    Private Sub TxtKodeDosen_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtKodeDosen.KeyDown
        If e.KeyCode = Keys.Enter Then
            Try
                Call KoneksiDb()
                Dim sql As String = "SELECT NIDN_Dosen, Nm_Dosen FROM tbl_dosen WHERE Kd_Dosen = @kode"
                Using CMD As New MySqlCommand(sql, DBKoneksi)
                    CMD.Parameters.AddWithValue("@kode", TxtKodeDosen.Text)
                    Using DR As MySqlDataReader = CMD.ExecuteReader
                        If DR.Read Then
                            LbNidn.Text = DR("NIDN_Dosen").ToString()
                            LbNmDosen.Text = DR("Nm_Dosen").ToString()
                        Else
                            MsgBox("Data Dosen tidak ditemukan!", vbExclamation)
                            LbNidn.Text = ""
                            LbNmDosen.Text = ""
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Sub CbNmSemester_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CbNmSemester.SelectedIndexChanged
        If Not isloading Then
            halamanAktif = 1
            Call TampilkanDataPengampu()
        End If
    End Sub

    Private Sub DataGridView1_RowPostPaint(sender As Object, e As DataGridViewRowPostPaintEventArgs) Handles DataGridView1.RowPostPaint
        Dim nomorUrut As String = ((halamanAktif - 1) * barisPerHalaman + (e.RowIndex + 1)).ToString()
        Dim flags As TextFormatFlags = TextFormatFlags.VerticalCenter Or TextFormatFlags.Right
        Dim bounds As New Rectangle(e.RowBounds.Left, e.RowBounds.Top, DataGridView1.RowHeadersWidth - 4, e.RowBounds.Height)

        TextRenderer.DrawText(e.Graphics, nomorUrut, DataGridView1.RowHeadersDefaultCellStyle.Font, bounds, DataGridView1.RowHeadersDefaultCellStyle.ForeColor, flags)
    End Sub

    Private Sub BtnBatal_Click(sender As Object, e As EventArgs) Handles BtnBatal.Click
        If MsgBox("Apakah Anda yakin ingin keluar dari form ini?", vbQuestion + vbYesNo, "Konfirmasi") = vbYes Then
            Me.Close()
        End If
    End Sub

    Private Sub BtnTambah_Click(sender As Object, e As EventArgs) Handles BtnTambah.Click
        ' 1. Validasi: Pastikan Prodi dan Semester sudah dipilih
        If CbNmJurusan.SelectedIndex <= 0 Then
            MsgBox("Silahkan pilih Jurusan/Prodi terlebih dahulu!", vbExclamation, "Peringatan")
            CbNmJurusan.Focus()
            Exit Sub
        End If

        If CbNmSemester.Text = "" Then
            MsgBox("Silahkan pilih Semester terlebih dahulu!", vbExclamation, "Peringatan")
            CbNmSemester.Focus()
            Exit Sub
        End If


        ' 2. Konfirmasi
        Dim tanya As DialogResult = MessageBox.Show("Apakah data pengampu matakuliah mau ditambah?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If tanya = DialogResult.Yes Then
            Dim frmBio As New FormBioPengampuMatakuliah

            ' 2. Kirim data
            frmBio.ProdiTerpilih = CbNmJurusan.SelectedValue.ToString()
            frmBio.SemesterTerpilih = CbNmSemester.Text

            ' 3. Atur status tombol dan kontrol
            frmBio.BtnHapus.Enabled = False
            frmBio.BtnHapus.BackColor = Color.Red
            frmBio.CbNamaSemester.Enabled = False
            frmBio.CbNmaJurusan.Enabled = False

            ' 4. GUNAKAN ShowDialog() untuk mengunci form di belakangnya
            frmBio.ShowDialog()

            ' 5. REFRESH
            Call TampilkanDataPengampu()
            MsgBox("Data Grid Berhasil Diperbarui!", vbInformation)
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If CbNmJurusan.SelectedIndex <= 0 Or CbNmSemester.Text = "" Then
            MsgBox("Silahkan pilih Jurusan dan Semester terlebih dahulu pada filter di atas!", vbExclamation, "Peringatan")
            Exit Sub
        End If
        If e.RowIndex >= 0 Then
            Try
                Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
                Dim frmBio As New FormBioPengampuMatakuliah

                frmBio.IsEditMode = True
                frmBio.Edit_KdPengampu = row.Cells(0).Value.ToString()
                frmBio.Edit_KdDosen = row.Cells(1).Value.ToString()
                frmBio.Edit_KdMatkul = row.Cells(4).Value.ToString()

                ' Ambil data Kelas 
                frmBio.Edit_Kelas = row.Cells(10).Value.ToString().Trim()
                frmBio.Edit_TA = row.Cells(11).Value.ToString()

                ' 5. Kirim data filter ke variabel Public di FormBio
                frmBio.ProdiTerpilih = CbNmJurusan.SelectedValue.ToString()
                frmBio.SemesterTerpilih = CbNmSemester.Text

                ' 6. Kunci inputan filter di form tujuan agar tidak diubah
                frmBio.CbNmaJurusan.Enabled = False
                frmBio.CbNamaSemester.Enabled = False

                ' 7. Tampilkan Form
                frmBio.ShowDialog()

                ' 8. Refresh Grid setelah form biodata ditutup
                Call TampilkanDataPengampu()

            Catch ex As Exception
                MsgBox("Gagal memuat data edit: " & ex.Message, vbCritical)
            End Try
        End If
    End Sub
End Class