Imports MySql.Data.MySqlClient
Module MDBKoneksi
    'membuat variabel koneksi'
    Public DBKoneksi As MySqlConnection
    Public DA As MySqlDataAdapter
    Public DS As DataSet
    Public CMD As MySqlCommand
    Public DR As MySqlDataReader
    Public Hitung As Integer = 1
    Public Kode_Jurusan As String
    Public Kode_Semester As String
    Public KodeTahunAkademik As String
    Public Nomor As Integer
    Public Batas As Integer

    'membuat variable perintah sql'
    Public LokasiDatabase As String
    Public SQLInsert As String
    Public SQLUpdate As String
    Public SQLHapus As String
    Public Pesan As String
    Public PesanMKL As String
    Public pesanSmstr As String
    Public QUERY As String

    'membuat prosedur public koneksi database'

    Public Sub KoneksiDb()
        Try
            'Lokasi Database'
            LokasiDatabase = "Server=localhost;Uid=root;pwd='';Database=dbmatkul_24"
            DBKoneksi = New MySqlConnection(LokasiDatabase)

            If DBKoneksi.State = ConnectionState.Closed Then
                DBKoneksi.Open()
            End If
        Catch ex As Exception
            MsgBox("Koneksi Gagal", vbExclamation, "Koneksi Kedatabase Gagal")

        End Try
    End Sub
    Function Diskonek()
        DBKoneksi.Close()
        Return DBKoneksi
    End Function
End Module
