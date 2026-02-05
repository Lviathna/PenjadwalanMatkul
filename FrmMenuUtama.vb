Public Class FrmMenuUtama
    Public CurrentLevel As String = ""
    Public CurrentUser As String = ""


    Private Sub FrmMenuUtama_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Saat pertama kali dibuka, semua menu non-login dinonaktifkan
        AktifkanMenu(False)
    End Sub

    ' Fungsi untuk mengatur hak akses menu
    Private Sub AktifkanMenu(isLogin As Boolean)
        DATAMASTERToolStripMenuItem.Enabled = isLogin
        DATATRANSAKSIToolStripMenuItem.Enabled = isLogin
        DATALAPORANToolStripMenuItem.Enabled = isLogin
        LogoutSystemToolStripMenuItem.Enabled = isLogin
        LoginSystemToolStripMenuItem.Enabled = Not isLogin
        ExitToolStripMenuItem.Enabled = Not isLogin
    End Sub

    ' Fungsi ini dipanggil dari FrmLogin setelah login berhasil
    Public Sub LoginBerhasil(level As String, namaUser As String)
        CurrentLevel = level
        CurrentUser = namaUser
        AktifkanMenu(True)

        ' Jika level Dosen, batasi akses
        If level = "Dosen" Then
            DATAMASTERToolStripMenuItem.Enabled = False
            DATATRANSAKSIToolStripMenuItem.Enabled = False

        End If
    End Sub

    ' Menu File > Login
    Private Sub LoginSystemToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LoginSystemToolStripMenuItem.Click
        ' Tampilkan login sebagai modal dialog
        Dim frmlogin As New FrmLogin()
        frmlogin.MdiParent = Nothing   ' jangan dijadikan child MDI
        frmlogin.ShowDialog(Me)        ' tampilkan modal, blok interaksi menu utama
    End Sub

    ' Menu File > Logout
    Private Sub LogoutSystemToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogoutSystemToolStripMenuItem.Click
        Dim result As DialogResult = MessageBox.Show("Yakin ingin logout?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            AktifkanMenu(False)
        End If
    End Sub

    ' Menu File > Exit
    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Me.Close()
    End Sub

    ' Menu Master > Prodi
    Private Sub DataProdiToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataProdiToolStripMenuItem.Click
        ' Tampilkan login sebagai modal dialog
        Dim frmprodi As New FrmProdi()
        frmprodi.MdiParent = Nothing   ' jangan dijadikan child MDI
        frmprodi.ShowDialog(Me)        ' tampilkan modal, blok interaksi menu utama
    End Sub

    '' Menu Master > Dosen
    Private Sub DataDosenToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataDosenToolStripMenuItem.Click
        Dim frmdosen As New FrmDosen()
        frmdosen.MdiParent = Nothing   ' jangan dijadikan child MDI
        frmdosen.ShowDialog(Me)
    End Sub


    '' Menu Master > Matakuliah
    Private Sub DataMatkulToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataMatkulToolStripMenuItem1.Click
        ' Tampilkan login sebagai modal dialog
        Dim frmmatkul As New FrmMatkul()
        frmmatkul.MdiParent = Nothing   ' jangan dijadikan child MDI
        frmmatkul.ShowDialog(Me)        ' tampilkan modal, blok interaksi menu utama
    End Sub

    '' Menu Master > Hari
    Private Sub DataHariToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataHariToolStripMenuItem.Click
        ' Tampilkan login sebagai modal dialog
        Dim frmhari As New FrmHari()
        frmhari.MdiParent = Nothing   ' jangan dijadikan child MDI
        frmhari.ShowDialog(Me)
    End Sub

    '' Menu Master > Ruangan
    Private Sub DataRuanganToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataRuanganToolStripMenuItem1.Click
        ' Tampilkan login sebagai modal dialog
        Dim frmruangan As New FrmRuangan()
        frmruangan.MdiParent = Nothing   ' jangan dijadikan child MDI
        frmruangan.ShowDialog(Me)
    End Sub

    '' Menu Transaksi > Pengampu
    Private Sub DataPengampuToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataPengampuToolStripMenuItem.Click
        Dim frmpengampu As New FormDosenPengampu()
        frmpengampu.MdiParent = Nothing   ' jangan dijadikan child MDI
        frmpengampu.ShowDialog(Me)
    End Sub

    '' Menu Transaksi > Jadwal
    Private Sub DataJadwakMatDosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DataJadwakMatDosToolStripMenuItem.Click
        Dim frmjadwal As New FormPenjadwalanMatkul()
        frmjadwal.MdiParent = Nothing   ' jangan dijadikan child MDI
        frmjadwal.ShowDialog(Me)
    End Sub

    Private Sub LaporanDataDosenToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LaporanDataDosenToolStripMenuItem.Click
        Dim frmlapdosen As New FrmLapDataDosen()
        frmlapdosen.MdiParent = Nothing   ' jangan dijadikan child MDI
        frmlapdosen.ShowDialog(Me)
    End Sub

    Private Sub LapDataMatkulPersemesterToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LapDataMatkulPersemesterToolStripMenuItem.Click
        Dim frmlapmatkul As New FrmLapDataMataKuliah()
        frmlapmatkul.MdiParent = Nothing   ' jangan dijadikan child MDI
        frmlapmatkul.ShowDialog(Me)
    End Sub

    Private Sub LapDataDosPemToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LapDataDosPemToolStripMenuItem.Click
        Dim frmlapdosenpengampu As New FrmLapDosenPengampuMataKuliah()
        frmlapdosenpengampu.MdiParent = Nothing   ' jangan dijadikan child MDI
        frmlapdosenpengampu.ShowDialog(Me)
    End Sub

    Private Sub LapJadwalMatkulToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LapJadwalMatkulToolStripMenuItem.Click
        Dim frmlapjadwalmatkul As New FrmLapdataPenjadwalanMatkul()
        frmlapjadwalmatkul.MdiParent = Nothing   ' jangan dijadikan child MDI
        frmlapjadwalmatkul.ShowDialog(Me)
    End Sub

    '' Menu Help > Tentang Aplikasi
    'Private Sub TentangAplikasiToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TentangAplikasiToolStripMenuItem.Click
    '    TentangAplikasi.MdiParent = Me
    '    TentangAplikasi.Show()
    'End Sub
End Class