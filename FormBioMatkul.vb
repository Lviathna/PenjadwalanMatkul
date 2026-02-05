Imports MySql.Data.MySqlClient

Public Class FormBioMatkul
    ' Konstanta nilai per SKS
    Const NILAI_TEORI As Integer = 50
    Const NILAI_PRAKTEK As Integer = 170
    Public IsEditMode As Boolean = False
    Public ProdiTerpilih As String = ""
    Public NmProdiTerpilih As String = ""
    Public KatSemesterTerpilih As String = ""
    Public AngkaSemesterTerpilih As String = ""
    Public SksTerpilih As String = ""
    Public TextTeoriMatkulTerpilih As String = ""
    Public TextPraktekMatkulTerpilih As String = ""
    Dim IsDataLoading As Boolean = False

    Private Sub FormBioMatkul_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        IsDataLoading = True

        Call TampilkanProdi()
        Call InisialisasiSemester()

        ' Isi daftar SKS 1-20
        CmbSks.Items.Clear()
        For i As Integer = 1 To 20
            CmbSks.Items.Add(i.ToString())
        Next

        ' 2. PENANGANAN DATA BERDASARKAN MODE
        If IsEditMode Then
            ' --- MODE EDIT ---
            BtnSimpan.Text = "Update"
            BtnHapus.Enabled = True
            BtnHapus.BackColor = Color.Red

            CmbNmJurusanMatkul.SelectedValue = ProdiTerpilih
            CmbNmSemesterMatkul.Text = KatSemesterTerpilih
            CmbSemester.Text = AngkaSemesterTerpilih
            If Not String.IsNullOrEmpty(SksTerpilih) Then
                CmbSks.Text = SksTerpilih
            End If
            TextTeoriMatkul.Text = TextTeoriMatkulTerpilih
            TextPraktekMatkul.Text = TextPraktekMatkulTerpilih

            CmbNmJurusanMatkul.Enabled = False
            CmbNmSemesterMatkul.Enabled = False
            CmbSemester.Enabled = False

        Else
            ' --- MODE TAMBAH ---
            CmbNmJurusanMatkul.SelectedValue = ProdiTerpilih
            CmbNmSemesterMatkul.Text = KatSemesterTerpilih
            CmbSemester.Text = AngkaSemesterTerpilih

            CmbNmJurusanMatkul.Enabled = False
            CmbNmSemesterMatkul.Enabled = False
            CmbSemester.Enabled = False

            CmbSks.SelectedIndex = 0 ' Default 1 SKS
            TextTeoriMatkul.Text = "1"
            TextPraktekMatkul.Text = "0"

            Call GenerateKodeMatkul()
            BtnHapus.Enabled = False
            BtnHapus.BackColor = Color.Gray
        End If

        IsDataLoading = False
        Call UpdateLabelHasil()
    End Sub

    Private Sub UpdateLabelHasil()
        Dim vTeori As Integer = Val(TextTeoriMatkul.Text) * NILAI_TEORI
        Dim vPraktek As Integer = Val(TextPraktekMatkul.Text) * NILAI_PRAKTEK

        LbTeoriMatkul.Text = vTeori.ToString()
        LbPraktekMatkul.Text = vPraktek.ToString()
        LbHasilTeoriPraktek.Text = (vTeori + vPraktek).ToString()
    End Sub

    Sub TampilkanProdi()
        Try
            Call KoneksiDb()
            Dim DA As New MySqlDataAdapter("SELECT Kd_Prodi, Nm_Prodi FROM tb_prodi", DBKoneksi)
            Dim DT As New DataTable
            DA.Fill(DT)
            CmbNmJurusanMatkul.DataSource = DT
            CmbNmJurusanMatkul.DisplayMember = "Nm_Prodi"
            CmbNmJurusanMatkul.ValueMember = "Kd_Prodi"
        Catch ex As Exception
            MsgBox("Gagal muat prodi: " & ex.Message)
        End Try
    End Sub

    Sub InisialisasiSemester()
        ' Nama Semester harus berisi kategori Ganjil/Genap
        CmbNmSemesterMatkul.Items.Clear()
        CmbNmSemesterMatkul.Items.Add("Ganjil")
        CmbNmSemesterMatkul.Items.Add("Genap")

        ' Angka Semester berisi 1 sampai 8
        CmbSemester.Items.Clear()
        For i As Integer = 1 To 8
            CmbSemester.Items.Add(i.ToString)
        Next
    End Sub

    Private Sub GenerateKodeMatkul()
        ' Validasi: pastikan data dari form utama sudah diterima
        If String.IsNullOrEmpty(NmProdiTerpilih) OrElse String.IsNullOrEmpty(AngkaSemesterTerpilih) Then Exit Sub

        Try
            Call KoneksiDb()

            ' 1. Logika Inisial berdasarkan Nama Prodi
            Dim inisial As String = ""
            Select Case NmProdiTerpilih.ToUpper.Trim
                Case "TEKNOLOGI REKAYASA PERANGKAT LUNAK (D4)" : inisial = "TRPL"
                Case "TEKNOLOGI LISTRIK (D3)" : inisial = "TRE"
                Case "TEKNOLOGI REKAYASA MANUFACTUR (D4)" : inisial = "TRM"
                Case "TEKNOLOGI REKAYASA MEKATRONIKA (D4)" : inisial = "TRMIK"
                Case Else : inisial = "MKU"
            End Select

            ' 2. Gabungkan inisial dengan angka semester
            Dim prefix As String = inisial & AngkaSemesterTerpilih

            ' 3. Cari nomor urut terakhir
            Dim sql As String = "SELECT MAX(RIGHT(Kd_Matkul, 2)) FROM tbl_matakuliah WHERE Kd_Matkul LIKE @prefix"
            Dim cmd As New MySqlCommand(sql, DBKoneksi)
            cmd.Parameters.AddWithValue("@prefix", prefix & "%")

            Dim hasil As Object = cmd.ExecuteScalar()
            Dim nomorUrut As Integer = 1

            If hasil IsNot DBNull.Value AndAlso hasil IsNot Nothing Then
                nomorUrut = Convert.ToInt32(hasil) + 1
            End If

            lbKodeMatkul.Text = prefix & nomorUrut.ToString("00")

        Catch ex As Exception
            MsgBox("Gagal generate kode: " & ex.Message)
        End Try
    End Sub

    Private Sub CmbNmJurusanMatkul_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbNmJurusanMatkul.SelectedIndexChanged
        If Not IsEditMode Then Call GenerateKodeMatkul()
    End Sub

    Private Sub CmbNmSemesterMatkul_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbNmSemesterMatkul.SelectedIndexChanged
        If Not IsEditMode Then Call GenerateKodeMatkul()
    End Sub

    Private Sub CmbSks_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbSks.SelectedIndexChanged
        If IsDataLoading Then Exit Sub

        IsDataLoading = True
        TextTeoriMatkul.Text = CmbSks.Text
        TextPraktekMatkul.Text = "0"
        IsDataLoading = False

        UpdateLabelHasil()
    End Sub

    Private Sub TextTeoriMatkul_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextTeoriMatkul.KeyPress
        If Not Char.IsNumber(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub TextPraktekMatkul_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextPraktekMatkul.KeyPress
        If Not Char.IsNumber(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click
        If lbKodeMatkul.Text.Trim = "" Or TextNamaMatkul.Text.Trim = "" Then
            MessageBox.Show("Kode dan Nama Mata Kuliah wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Call KoneksiDb()
            Dim sql As String = ""

            If IsEditMode = False Then
                ' Insert
                sql = "INSERT INTO tbl_matakuliah (Kd_Matkul, Nm_Matkul, Sks_Matkul, Teori_Matkul, Praktek_Matkul, Semester_Matkul) " &
                      "VALUES (@kd, @nm, @sks, @teori, @praktek, @sem)"
            Else
                ' Update
                sql = "UPDATE tbl_matakuliah SET Nm_Matkul=@nm, Sks_Matkul=@sks, Teori_Matkul=@teori, " &
                      "Praktek_Matkul=@praktek, Semester_Matkul=@sem WHERE Kd_Matkul=@kd"
            End If

            Dim CMD As New MySqlCommand(sql, DBKoneksi)
            CMD.Parameters.AddWithValue("@kd", lbKodeMatkul.Text)
            CMD.Parameters.AddWithValue("@nm", TextNamaMatkul.Text)
            CMD.Parameters.AddWithValue("@sks", CmbSks.Text)
            CMD.Parameters.AddWithValue("@teori", TextTeoriMatkul.Text)
            CMD.Parameters.AddWithValue("@praktek", TextPraktekMatkul.Text)
            CMD.Parameters.AddWithValue("@sem", AngkaSemesterTerpilih)

            CMD.ExecuteNonQuery()

            MessageBox.Show("Data Mata Kuliah berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch ex As Exception
            MsgBox("Gagal menyimpan data: " & ex.Message)
        Finally

        End Try
    End Sub

    Private Sub TextTeoriMatkul_TextChanged(sender As Object, e As EventArgs) Handles TextTeoriMatkul.TextChanged
        If IsDataLoading Then Exit Sub

        Dim totalSks As Integer = Val(CmbSks.Text)
        Dim teori As Integer = Val(TextTeoriMatkul.Text)

        If teori > totalSks Then
            IsDataLoading = True
            TextTeoriMatkul.Text = totalSks.ToString()
            TextPraktekMatkul.Text = "0"
            IsDataLoading = False
        Else
            IsDataLoading = True
            TextPraktekMatkul.Text = (totalSks - teori).ToString()
            IsDataLoading = False
        End If
        UpdateLabelHasil()
    End Sub

    Private Sub TextPraktekMatkul_TextChanged(sender As Object, e As EventArgs) Handles TextPraktekMatkul.TextChanged
        If IsDataLoading Then Exit Sub

        Dim totalSks As Integer = Val(CmbSks.Text)
        Dim praktek As Integer = Val(TextPraktekMatkul.Text)

        If praktek > totalSks Then
            IsDataLoading = True
            TextPraktekMatkul.Text = totalSks.ToString()
            TextTeoriMatkul.Text = "0"
            IsDataLoading = False
        Else
            IsDataLoading = True
            TextTeoriMatkul.Text = (totalSks - praktek).ToString()
            IsDataLoading = False
        End If
        UpdateLabelHasil()
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        Me.Close()
    End Sub

    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles BtnHapus.Click
        ' Konfirmasi sebelum hapus
        Dim tanya As DialogResult = MessageBox.Show("Hapus mata kuliah ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If tanya = DialogResult.Yes Then
            Try
                Call KoneksiDb()
                Dim sql As String = "DELETE FROM tbl_matakuliah WHERE Kd_Matkul = @kd"
                Dim cmd As New MySqlCommand(sql, DBKoneksi)
                cmd.Parameters.AddWithValue("@kd", lbKodeMatkul.Text)
                cmd.ExecuteNonQuery()

                MessageBox.Show("Data berhasil dihapus", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.DialogResult = DialogResult.OK
                Me.Close()

            Catch ex As MySqlException
                If ex.Number = 1451 Then
                    MessageBox.Show("Data tidak bisa dihapus karena sudah terhubung dengan dosen pengampu.",
                                    "Gagal Hapus", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                Else
                    MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Try
        End If
    End Sub
End Class