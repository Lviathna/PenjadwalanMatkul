Imports MySql.Data.MySqlClient

Public Class FormBioDosen
    Public IsEditMode As Boolean = False
    Public ID_Terpilih As String = ""
    Public ProdiTerpilih As String = "" '

    Sub BuatNIK()
        Try
            Call KoneksiDb()
            Dim sql As String = "SELECT Kd_Dosen FROM tbl_dosen ORDER BY Kd_Dosen DESC LIMIT 1"
            Dim cmd As New MySqlCommand(sql, DBKoneksi)
            Dim dr As MySqlDataReader = cmd.ExecuteReader

            dr.Read()
            If Not dr.HasRows Then
                lbNim.Text = "130001"
            Else
                ' Mengambil angka NIK terakhir dan ditambah 1
                Dim hitung As Long = Val(dr.Item("Kd_Dosen").ToString) + 1
                lbNim.Text = hitung.ToString
            End If
            dr.Close()
        Catch ex As Exception
            MsgBox("Gagal generate NIK: " & ex.Message)
        End Try
    End Sub

    Sub TampilkanProdi()
        Try
            Call KoneksiDb()

            ' Query mengambil Kode dan Nama Prodi
            Dim sql As String = "SELECT Kd_Prodi, Nm_Prodi FROM tb_prodi ORDER BY Nm_Prodi ASC"
            Dim DA As New MySqlDataAdapter(sql, DBKoneksi)
            Dim DT As New DataTable
            DA.Fill(DT)

            ' Konfigurasi ComboBox
            CmbProdi.DataSource = DT
            CmbProdi.DisplayMember = "Nm_Prodi"
            CmbProdi.ValueMember = "Kd_Prodi"

        Catch ex As Exception
            MsgBox("Gagal memuat daftar prodi: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Sub IsiComboJK()
        CbJenisKelamin.Items.Clear()
        CbJenisKelamin.Items.Add("Laki-laki")
        CbJenisKelamin.Items.Add("Perempuan")
    End Sub

    Sub LoadDataDosen(id As String)
        Try
            Call KoneksiDb()
            ' Query untuk mengambil detail dosen berdasarkan NIK (id)
            Dim sql As String = "SELECT * FROM tbl_dosen WHERE Kd_Dosen = @nik"
            Dim cmd As New MySqlCommand(sql, DBKoneksi)
            cmd.Parameters.AddWithValue("@nik", id)

            Dim dr As MySqlDataReader = cmd.ExecuteReader
            If dr.Read Then
                ' Mengisi Label dan TextBox
                lbNim.Text = dr("Kd_Dosen").ToString()
                TxtNIDN.Text = dr("NIDN_Dosen").ToString()
                TxtNama.Text = dr("Nm_Dosen").ToString()

                ' Mengisi Jenis Kelamin
                CbJenisKelamin.Text = dr("Jk_Dosen").ToString()

                ' Mengisi No Telp dan Email
                TxtNoTelp.Text = dr("Notlp_Dosen").ToString()
                TxtEmail.Text = dr("Email_Dosen").ToString()

                ' Mengisi Prodi (SelectedValue akan memicu event SelectedIndexChanged 
                ' sehingga lbKdProdi ikut terupdate otomatis)
                CmbProdi.SelectedValue = dr("Kd_Prodi").ToString()
            End If
            dr.Close()
        Catch ex As Exception
            MsgBox("Gagal memuat data dosen: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub FormBioDosen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call TampilkanProdi()
        Call IsiComboJK()

        If IsEditMode = False Then
            ' MODE TAMBAH
            Call BuatNIK()
            ' Set ComboBox sesuai prodi yang dipilih di Form Utama
            CmbProdi.SelectedValue = ProdiTerpilih
            CmbProdi.Enabled = False
            BtnHapus.Enabled = False
            BtnHapus.BackColor = Color.Red
        Else
            ' MODE EDIT
            Call LoadDataDosen(ID_Terpilih)
            BtnHapus.Enabled = True
            BtnHapus.BackColor = Color.Red
        End If
    End Sub

    Private Sub CmbProdi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbProdi.SelectedIndexChanged
        If CmbProdi.SelectedValue IsNot Nothing Then
            Dim kdFull As String = CmbProdi.SelectedValue.ToString
            LbkdProdi.Text = kdFull
        End If
    End Sub

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click
        If TxtNama.Text = "" Or CbJenisKelamin.SelectedIndex = -1 Then
            MsgBox("Mohon lengkapi Nama dan Jenis Kelamin!", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Try
            Call KoneksiDb()
            Dim sql As String
            If IsEditMode = False Then
                ' QUERY INSERT
                sql = "INSERT INTO tbl_dosen (Kd_Dosen, Kd_Prodi, NIDN_Dosen, Nm_Dosen, Jk_Dosen, Notlp_Dosen, Email_Dosen) " &
                      "VALUES (@nik, @prodi, @nidn, @nama, @jk, @telp, @email)"
            Else
                ' QUERY UPDATE
                sql = "UPDATE tbl_dosen SET NIDN_Dosen=@nidn, Nm_Dosen=@nama, Jk_Dosen=@jk, " &
                      "Notlp_Dosen=@telp, Email_Dosen=@email WHERE Kd_Dosen=@nik"
            End If

            Dim cmd As New MySqlCommand(sql, DBKoneksi)
            cmd.Parameters.AddWithValue("@nik", lbNim.Text)
            cmd.Parameters.AddWithValue("@prodi", CmbProdi.SelectedValue)
            cmd.Parameters.AddWithValue("@nidn", TxtNIDN.Text)
            cmd.Parameters.AddWithValue("@nama", TxtNama.Text)
            cmd.Parameters.AddWithValue("@jk", CbJenisKelamin.Text)
            cmd.Parameters.AddWithValue("@telp", TxtNoTelp.Text)
            cmd.Parameters.AddWithValue("@email", TxtEmail.Text)

            cmd.ExecuteNonQuery()
            MsgBox("Data Dosen Berhasil Disimpan!", MsgBoxStyle.Information)
            Me.Close()
        Catch ex As Exception
            MsgBox("Simpan Gagal: " & ex.Message)
        End Try
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        Me.Close()
    End Sub

    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles BtnHapus.Click
        If Not IsEditMode OrElse String.IsNullOrEmpty(lbNim.Text) Then
            MessageBox.Show("Data baru tidak dapat dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2. Konfirmasi penghapusan
        Dim tanya As DialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus data dosen: " & TxtNama.Text & "?" & vbCrLf &
                                                   "Data yang sudah dihapus tidak dapat dikembalikan.",
                                                   "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If tanya = DialogResult.Yes Then
            Try
                Call KoneksiDb()
                ' 3. Jalankan Query Delete
                Dim sql As String = "DELETE FROM tbl_dosen WHERE Kd_Dosen = @nik"

                Using cmd As New MySqlCommand(sql, DBKoneksi)
                    cmd.Parameters.AddWithValue("@nik", lbNim.Text)

                    Dim barisTerhapus As Integer = cmd.ExecuteNonQuery()

                    If barisTerhapus > 0 Then
                        MessageBox.Show("Data dosen berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        ' 4. Beri tanda sukses dan tutup form
                        Me.DialogResult = DialogResult.OK
                        Me.Close()
                    Else
                        MessageBox.Show("Gagal menghapus data. Data mungkin sudah tidak ada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

End Class