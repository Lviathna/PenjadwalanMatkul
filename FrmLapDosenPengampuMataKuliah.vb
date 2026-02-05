Imports MySql.Data.MySqlClient
Imports CrystalDecisions.CrystalReports.Engine
Public Class FrmLapDosenPengampuMataKuliah
    Sub TampilkanNamaProdi()
        Call KoneksiDB()
        Dim DT As New DataTable
        Dim DA As New MySqlDataAdapter("SELECT Nm_Prodi FROM tb_prodi ORDER BY Kd_Prodi", DBKoneksi)
        DA.Fill(DT)
        CmbNamaProdi.DataSource = DT
        CmbNamaProdi.DisplayMember = "Nm_Prodi"
    End Sub

    Sub TampilkanTahun()
        Call KoneksiDB()
        Dim DT As New DataTable
        Dim DA As New MySqlDataAdapter("SELECT DISTINCT Tahun_Akademik FROM tbl_dosenpengampu_matkul", DBKoneksi)
        DA.Fill(DT)
        CmbTahunAkademik.DataSource = DT
        CmbTahunAkademik.DisplayMember = "Tahun_Akademik"
        CmbTahunAkademik.SelectedIndex = -1 ' Biarkan kosong dulu sampai dosen dipilih
    End Sub

    ' Event saat Form Load
    Private Sub FrmLapDosenPengampu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call TampilkanNamaProdi()
        Call TampilkanTahun()
        ' Set default semester jika perlu
        CmbNmSemester.Items.Clear()
        CmbNmSemester.Items.Add("GANJIL")
        CmbNmSemester.Items.Add("GENAP")
    End Sub

    ' --- TOMBOL 1: CETAK DOSEN PENGAMPU ---
    Private Sub BtnCetakDsnPengampu_Click(sender As Object, e As EventArgs) Handles BtnCetakDsnPengampu.Click
        ' 1. Validasi Input
        If TextKdDsn.Text = "" Or LbNmDsn.Text = "-" Then
            MsgBox("Pilih Dosen terlebih dahulu!", vbExclamation, "Peringatan")
            TextKdDsn.Focus()
            Exit Sub
        End If
        If CmbTahunAkademik.Text = "" Then
            MsgBox("Pilih Tahun Akademik!", vbExclamation, "Peringatan")
            CmbTahunAkademik.Focus()
            Exit Sub
        End If

        Try
            Call KoneksiDB()
            Dim LapDosen As New ReportDocument

            ' 2. Load File (Path Lu Udah Bener)
            Dim rptPath As String = "C:\Semester_3\Matkul Pak Halim\Visual Basic\Tugas\New folder\PenjadwalanMatkul\CryLapDataDosenPengampu.rpt"

            If Not IO.File.Exists(rptPath) Then
                MsgBox("File Report hilang!", vbCritical)
                Exit Sub
            End If
            LapDosen.Load(rptPath)

            ' 3. Ambil Data
            Dim DT As New DataTable
            Dim DA As New MySqlDataAdapter("SELECT * FROM v_laporan_dosen_pengampu", DBKoneksi)
            DA.Fill(DT)

            ' 4. Masukin Data ke Report
            DT.TableName = "v_laporan_dosen_pengampu1"
            LapDosen.DataSourceConnections.Clear()
            LapDosen.Database.Tables(0).SetDataSource(DT)

            ' --- 5. FORMULA YANG SUDAH DIPERBAIKI (CEK TANDA KUTIPNYA) ---
            Dim Formula As String = "{v_laporan_dosen_pengampu1.Kd_Dosen} = '" & TextKdDsn.Text & "' AND {v_laporan_dosen_pengampu1.Tahun_Akademik} = '" & CmbTahunAkademik.Text & "'"

            ' Filter Semester
            If CmbNmSemester.Text = "GANJIL" Then
                Formula &= " AND Remainder({v_laporan_dosen_pengampu1.Semester_Matkul}, 2) = 1"
            ElseIf CmbNmSemester.Text = "GENAP" Then
                Formula &= " AND Remainder({v_laporan_dosen_pengampu1.Semester_Matkul}, 2) = 0"
            End If

            ' 6. Tampilkan
            CrystalReportViewer3.SelectionFormula = Formula
            CrystalReportViewer3.ReportSource = LapDosen
            CrystalReportViewer3.RefreshReport()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub

    ' --- TOMBOL 2: CETAK DATA TAHUN AKADEMIK ---
    Private Sub BtnCetakTahunAkademik_Click(sender As Object, e As EventArgs) Handles BtnCetakTahunAkademik.Click
        If CmbNamaProdi.Text = "" Or CmbTahunAkademik.Text = "" Then
            MsgBox("Lengkapi Prodi dan Tahun!", vbExclamation)
            Exit Sub
        End If

        Try
            Call KoneksiDB()

            ' --- VALIDASI DATA DI DATABASE ---
            Dim DT As New DataTable
            ' Query disesuaikan dengan filter yang dipilih
            Dim SQL As String = "SELECT * FROM v_laporan_dosen_pengampu WHERE Nm_Prodi = '" & CmbNamaProdi.Text & "' AND Tahun_Akademik = '" & CmbTahunAkademik.Text & "'"

            ' Jika ada kode dosen, tambahkan ke pengecekan
            If TextKdDsn.Text.Trim() <> "" And LbNmDsn.Text <> "-" Then
                SQL &= " AND Kd_Dosen = '" & TextKdDsn.Text.Trim() & "'"
            End If

            Dim DA As New MySqlDataAdapter(SQL, DBKoneksi)
            DA.Fill(DT)

            ' Jika data zonk
            If DT.Rows.Count = 0 Then
                MsgBox("Tidak ada data pengampu untuk Prodi/Tahun ini!", vbInformation, "Data Kosong")
                CrystalReportViewer3.ReportSource = Nothing ' Bersihkan viewer
                Exit Sub
            End If

            ' --- JIKA DATA ADA, LANJUT CETAK ---
            Dim LapTahun As New ReportDocument
            LapTahun.Load("C:\Semester_3\Matkul Pak Halim\Visual Basic\Tugas\New folder\PenjadwalanMatkul\CryLapDataDosenPengampu.rpt")

            DT.TableName = "v_laporan_dosen_pengampu1"
            LapTahun.DataSourceConnections.Clear()
            LapTahun.Database.Tables(0).SetDataSource(DT)

            Dim Formula As String = "{v_laporan_dosen_pengampu1.Nm_Prodi} = '" & CmbNamaProdi.Text & "' AND {v_laporan_dosen_pengampu1.Tahun_Akademik} = '" & CmbTahunAkademik.Text & "'"

            If TextKdDsn.Text.Trim() <> "" And LbNmDsn.Text <> "-" Then
                Formula &= " AND {v_laporan_dosen_pengampu1.Kd_Dosen} = '" & TextKdDsn.Text.Trim() & "'"
            End If

            ' Filter Semester
            If CmbNmSemester.Text = "GANJIL" Then
                Formula &= " AND Remainder({v_laporan_dosen_pengampu1.Semester_Matkul}, 2) = 1"
            ElseIf CmbNmSemester.Text = "GENAP" Then
                Formula &= " AND Remainder({v_laporan_dosen_pengampu1.Semester_Matkul}, 2) = 0"
            End If

            CrystalReportViewer3.SelectionFormula = Formula
            CrystalReportViewer3.ReportSource = LapTahun
            CrystalReportViewer3.RefreshReport()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub BtnBatal_Click(sender As Object, e As EventArgs) Handles BtnBatal.Click
        Me.Close()
    End Sub

    Private Sub TextKdDsn_KeyDown(sender As Object, e As KeyEventArgs) Handles TextKdDsn.KeyDown
        If e.KeyCode = Keys.Enter Then
            ' --- 1. BERSIHKAN INPUT ---
            ' Trim() untuk hapus spasi di depan/belakang
            Dim kodeMurni As String = TextKdDsn.Text.Trim()

            ' Update balik ke textbox biar gak dobel/berantakan kelihatannya
            TextKdDsn.Text = kodeMurni

            If kodeMurni = "" Then Exit Sub

            Try
                Call KoneksiDB()
                ' Gunakan variabel kodeMurni di query agar lebih aman
                Dim SQL As String = "SELECT d.Nm_Dosen, d.Nidn_Dosen, p.Nm_Prodi, " &
                                "(SELECT Tahun_Akademik FROM tbl_dosenpengampu_matkul " &
                                " WHERE Kd_Dosen = d.Kd_Dosen ORDER BY Tahun_Akademik DESC LIMIT 1) as ThnTerakhir " &
                                "FROM tbl_dosen d " &
                                "INNER JOIN tb_prodi p ON d.Kd_Prodi = p.Kd_Prodi " &
                                "WHERE d.Kd_Dosen = '" & kodeMurni & "'"

                CMD = New MySqlCommand(SQL, DBKoneksi)
                DR = CMD.ExecuteReader

                If DR.Read Then
                    LbNmDsn.Text = DR("Nm_Dosen").ToString()
                    LbNidnDsn.Text = DR("Nidn_Dosen").ToString()

                    If Not IsDBNull(DR("ThnTerakhir")) Then
                        LbTahunAkademik.Text = DR("ThnTerakhir").ToString()
                        CmbTahunAkademik.Text = DR("ThnTerakhir").ToString()
                    Else
                        LbTahunAkademik.Text = "Belum Ada Data"
                    End If
                    CmbNamaProdi.Text = DR("Nm_Prodi").ToString()
                Else
                    MsgBox("Kode Dosen '" & kodeMurni & "' tidak ditemukan.", vbExclamation)
                    ' Reset label kalau gak ketemu biar gak salah cetak
                    LbNmDsn.Text = "-"
                    LbNidnDsn.Text = "-"
                    LbTahunAkademik.Text = "-"
                End If
                DR.Close()
            Catch ex As Exception
                MsgBox("Error Cari: " & ex.Message, vbCritical)
            End Try

            ' Menghilangkan suara 'Beep' saat tekan Enter
            e.SuppressKeyPress = True
        End If
    End Sub
End Class