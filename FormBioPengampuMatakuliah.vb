Imports MySql.Data.MySqlClient

Public Class FormBioPengampuMatakuliah
    Public IsEditMode As Boolean = False
    Public ProdiTerpilih As String
    Public SemesterTerpilih As String
    Public Edit_KdPengampu As String
    Public Edit_KdDosen As String
    Public Edit_KdMatkul As String
    Public Edit_Kelas As String
    Public Edit_TA As String

    Sub TampilkanJurusan()
        Try
            Call KoneksiDb()
            Dim sql As String = "SELECT Kd_Prodi, Nm_Prodi FROM tb_prodi ORDER BY Nm_Prodi ASC"

            Using DA As New MySqlDataAdapter(sql, DBKoneksi)
                Dim DT As New DataTable
                DA.Fill(DT)

                CbNmaJurusan.DataSource = DT
                CbNmaJurusan.DisplayMember = "Nm_Prodi"
                CbNmaJurusan.ValueMember = "Kd_Prodi"

            End Using
        Catch ex As Exception
            MsgBox("Gagal memuat data jurusan: " & ex.Message, vbCritical)
        End Try
    End Sub

    ' --- 1. VALIDASI CARI DOSEN BERDASARKAN JURUSAN ---
    Private Sub BtnCariNomorIdent_Click(sender As Object, e As EventArgs) Handles BtnCariNomorIdent.Click
        If CbNmaJurusan.SelectedValue Is Nothing Then
            MsgBox("Pilih Jurusan terlebih dahulu!", vbExclamation)
            Exit Sub
        End If

        Try
            Call KoneksiDb()
            Dim sql As String = "SELECT NIDN_Dosen, Nm_Dosen FROM tbl_dosen " &
                                "WHERE Kd_Dosen = @kd AND Kd_Prodi = @prodi"
            Using CMD As New MySqlCommand(sql, DBKoneksi)
                CMD.Parameters.AddWithValue("@kd", TxtNmrIdentitas.Text.Trim)
                CMD.Parameters.AddWithValue("@prodi", CbNmaJurusan.SelectedValue.ToString())

                Using DR As MySqlDataReader = CMD.ExecuteReader
                    If DR.Read Then
                        LbNidn.Text = DR("NIDN_Dosen").ToString()
                        LbNamaDosen.Text = DR("Nm_Dosen").ToString()
                    Else
                        MsgBox("Dosen tidak ditemukan di Jurusan ini!", vbExclamation)
                        LbNidn.Text = ""
                        LbNamaDosen.Text = ""
                    End If
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub BtnCariKdMatkul_Click(sender As Object, e As EventArgs) Handles BtnCariKdMatkul.Click
        Try
            Call KoneksiDb()
            Dim sql As String = "SELECT Nm_Matkul, Sks_Matkul, Teori_Matkul, Praktek_Matkul, Semester_Matkul FROM tbl_matakuliah WHERE Kd_Matkul = @kd"
            Using CMD As New MySqlCommand(sql, DBKoneksi)
                CMD.Parameters.AddWithValue("@kd", TxtKdMatkul.Text.Trim)
                Using DR As MySqlDataReader = CMD.ExecuteReader
                    If DR.Read Then
                        LbNamaMatkul.Text = DR("Nm_Matkul").ToString()
                        LbSks.Text = DR("Sks_Matkul").ToString()
                        LbSksTeori.Text = DR("Teori_Matkul").ToString()
                        LbSksPraktek.Text = DR("Praktek_Matkul").ToString()
                        LbSemester.Text = DR("Semester_Matkul").ToString()
                    Else
                        MsgBox("Kode Matakuliah tidak ditemukan!", vbExclamation)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click
        ' 1. Validasi kelengkapan input
        If LbKodePengampu.Text = "" Or TxtNmrIdentitas.Text = "" Or TxtKdMatkul.Text = "" Or CbKelas.Text = "" Then
            MsgBox("Semua kolom wajib diisi!", vbCritical)
            Exit Sub
        End If

        Try
            Call KoneksiDb()

            ' 2. VALIDASI: Cek apakah Mata Kuliah ini sudah diampu dosen lain di kelas yang sama
            Dim sqlCek As String = "SELECT COUNT(*) FROM tbl_dosenpengampu_matkul " &
                             "WHERE Kd_Matkul=@kdM AND Nama_Kelas=@kelas AND Kd_Pengampu <> @kdP"

            Using cmdCek As New MySqlCommand(sqlCek, DBKoneksi)
                cmdCek.Parameters.AddWithValue("@kdM", TxtKdMatkul.Text)
                cmdCek.Parameters.AddWithValue("@kelas", CbKelas.Text)
                cmdCek.Parameters.AddWithValue("@kdP", LbKodePengampu.Text)

                Dim jumlahPengampu As Integer = Convert.ToInt32(cmdCek.ExecuteScalar())

                If jumlahPengampu > 0 Then
                    MsgBox("Mata Kuliah ini sudah ada dosen pengampunya di kelas " & CbKelas.Text & "!" & vbCrLf &
                       "Satu mata kuliah hanya boleh diampu oleh satu dosen per kelas.", vbExclamation, "Mata Kuliah Sudah Terisi")
                    Exit Sub ' Gagalkan penyimpanan
                End If
            End Using

            ' 3. PROSES SIMPAN / UPDATE
            Dim sql As String = ""
            If IsEditMode Then
                sql = "UPDATE tbl_dosenpengampu_matkul SET Kd_Dosen=@kdD, Kd_Matkul=@kdM, Nama_Kelas=@kelas, Tahun_Akademik=@ta WHERE Kd_Pengampu=@kdP"
            Else
                sql = "INSERT INTO tbl_dosenpengampu_matkul (Kd_Pengampu, Kd_Dosen, Kd_Matkul, Nama_Kelas, Tahun_Akademik) VALUES (@kdP, @kdD, @kdM, @kelas, @ta)"
            End If

            Using CMD As New MySqlCommand(sql, DBKoneksi)
                CMD.Parameters.AddWithValue("@kdP", LbKodePengampu.Text)
                CMD.Parameters.AddWithValue("@kdD", TxtNmrIdentitas.Text)
                CMD.Parameters.AddWithValue("@kdM", TxtKdMatkul.Text)
                CMD.Parameters.AddWithValue("@kelas", CbKelas.Text)
                CMD.Parameters.AddWithValue("@ta", TxtTahunAkademik.Text)

                CMD.ExecuteNonQuery()
                MsgBox("Data berhasil disimpan!", vbInformation)

                Me.DialogResult = DialogResult.OK
                Me.Close()
            End Using

        Catch ex As Exception
            MsgBox("Gagal menyimpan: " & ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub FormBioPengampuMatakuliah_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call TampilkanJurusan()

        If CbNamaSemester.Items.Count = 0 Then
            CbNamaSemester.Items.AddRange(New Object() {"GANJIL", "GENAP"})
        End If

        If Not String.IsNullOrEmpty(ProdiTerpilih) Then
            CbNmaJurusan.SelectedValue = ProdiTerpilih
        End If

        If Not String.IsNullOrEmpty(SemesterTerpilih) Then
            CbNamaSemester.Text = SemesterTerpilih
        End If

        If CbKelas.Items.Count = 0 Then
            CbKelas.Items.Clear()
            CbKelas.Items.Add("Reguler")
            CbKelas.Items.Add("Karyawan")
        End If

        If IsEditMode = True Then
            ' MODE EDIT
            LbKodePengampu.Text = Edit_KdPengampu
            TxtNmrIdentitas.Text = Edit_KdDosen
            TxtKdMatkul.Text = Edit_KdMatkul
            CbKelas.Text = Edit_Kelas
            TxtTahunAkademik.Text = Edit_TA

            ' Set ComboBox sesuai filter form utama
            CbNmaJurusan.SelectedValue = ProdiTerpilih
            CbNamaSemester.Text = SemesterTerpilih

            ' Panggil fungsi cari otomatis agar Nama Dosen & Matkul muncul
            Call BtnCariNomorIdent_Click(Nothing, Nothing)
            Call BtnCariKdMatkul_Click(Nothing, Nothing)

            ' Ubah teks tombol
            BtnSimpan.Text = "Update"
            BtnHapus.Enabled = True
        Else
            ' MODE TAMBAH
            Call OtomatisKode()
            CbNmaJurusan.SelectedValue = ProdiTerpilih
            CbNamaSemester.Text = SemesterTerpilih
            BtnSimpan.Text = "Simpan"
            BtnHapus.Enabled = False
        End If
    End Sub

    Sub OtomatisKode()
        Try
            Call KoneksiDb()
            Dim sql As String = "SELECT Kd_Pengampu FROM tbl_dosenpengampu_matkul ORDER BY Kd_Pengampu DESC LIMIT 1"
            Dim CMD As New MySqlCommand(sql, DBKoneksi)

            Using DR As MySqlDataReader = CMD.ExecuteReader
                If DR.Read() Then
                    Dim kodeTerakhir As String = Microsoft.VisualBasic.Strings.Right(DR("Kd_Pengampu").ToString, 4)
                    Dim hitung As Integer = Val(kodeTerakhir) + 1
                    LbKodePengampu.Text = "PMK" & hitung.ToString("D4")
                Else
                    LbKodePengampu.Text = "PMK0001"
                End If
            End Using
        Catch ex As Exception
            MsgBox("Gagal membuat kode otomatis: " & ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        Me.Close()
    End Sub

    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles BtnHapus.Click
        If LbKodePengampu.Text = "" Or LbKodePengampu.Text = "-" Then
            MsgBox("Tidak ada data yang dipilih untuk dihapus!", vbExclamation)
            Exit Sub
        End If

        ' 2. Konfirmasi Penghapusan
        Dim konfirmasi As DialogResult
        konfirmasi = MessageBox.Show("Apakah Anda yakin ingin menghapus data pengampu: " & LbKodePengampu.Text & "?" & vbCrLf &
                                     "Dosen: " & LbNamaDosen.Text, "Konfirmasi Hapus",
                                     MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        ' 3. Eksekusi Hapus jika pilih Yes
        If konfirmasi = DialogResult.Yes Then
            Try
                Call KoneksiDb()
                Dim sql As String = "DELETE FROM tbl_dosenpengampu_matkul WHERE Kd_Pengampu = @kd"

                Using CMD As New MySqlCommand(sql, DBKoneksi)
                    CMD.Parameters.AddWithValue("@kd", LbKodePengampu.Text)

                    CMD.ExecuteNonQuery()

                    MsgBox("Data berhasil dihapus!", vbInformation, "Sukses")

                    ' Tutup form agar kembali ke form utama dan grid melakukan refresh
                    Me.Close()
                End Using
            Catch ex As Exception
                MsgBox("Gagal menghapus data: " & ex.Message, vbCritical)
            End Try
        End If
    End Sub
End Class