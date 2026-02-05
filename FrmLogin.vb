Imports MySql.Data.MySqlClient

Public Class FrmLogin
    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Isi ComboBox Level User
        CmbLevel.Items.Clear()
        CmbLevel.Items.Add("Administrator")
        CmbLevel.Items.Add("Dosen")
        CmbLevel.SelectedIndex = -1
    End Sub

    Private Sub BtnLogin_Click(sender As Object, e As EventArgs) Handles BtnLogin.Click
        Call KoneksiDb()

        ' Validasi input kosong
        If TxtUser.Text = "" Then
            MsgBox("Nama User tidak boleh kosong", MsgBoxStyle.Exclamation, "Kosong!")
            TxtUser.Focus()
            Exit Sub
        ElseIf TxtPassword.Text = "" Then
            MsgBox("Password tidak boleh kosong", MsgBoxStyle.Exclamation, "Kosong!")
            TxtPassword.Focus()
            Exit Sub
        ElseIf CmbLevel.SelectedIndex = -1 Then
            MsgBox("Level User harus dipilih", MsgBoxStyle.Exclamation, "Kosong!")
            CmbLevel.Focus()
            Exit Sub
        End If

        ' Query dengan parameter termasuk level
        Dim query As String = "SELECT * FROM tb_user WHERE NmUser=@user AND PassUser=@pass AND LevelUser=@level"
        CMD = New MySqlCommand(query, DBKoneksi)
        CMD.Parameters.AddWithValue("@user", TxtUser.Text)
        CMD.Parameters.AddWithValue("@pass", TxtPassword.Text)
        CMD.Parameters.AddWithValue("@level", CmbLevel.Text)

        Using DR As MySqlDataReader = CMD.ExecuteReader()
            If DR.HasRows Then
                DR.Read()
                Dim level As String = DR("LevelUser").ToString()
                Dim nama As String = DR("NmUser").ToString()

                If level = "Administrator" Then
                    With FrmMenuUtama
                        Me.Close()
                        .Show()
                        .DATAMASTERToolStripMenuItem.Enabled = True
                        .HELPToolStripMenuItem.Enabled = True
                        .DATATRANSAKSIToolStripMenuItem.Enabled = True
                        .DATALAPORANToolStripMenuItem.Enabled = True
                        .LogoutSystemToolStripMenuItem.Enabled = True
                        .LoginSystemToolStripMenuItem.Enabled = False
                        .ExitToolStripMenuItem.Enabled = False
                    End With

                ElseIf level = "Dosen" Then
                    With FrmMenuUtama
                        Me.Close()
                        .Show()
                        .DATATRANSAKSIToolStripMenuItem.Enabled = True
                        .DATALAPORANToolStripMenuItem.Enabled = True
                        .HELPToolStripMenuItem.Enabled = True
                        .DATAMASTERToolStripMenuItem.Enabled = False
                        .LoginSystemToolStripMenuItem.Enabled = False
                        .LogoutSystemToolStripMenuItem.Enabled = True
                        .ExitToolStripMenuItem.Enabled = False
                    End With
                End If
            Else
                MsgBox("Login gagal. Periksa user/password/level.", vbCritical + vbOKOnly, "Warning")
                TxtUser.Text = ""
                TxtPassword.Text = ""
                CmbLevel.SelectedIndex = -1
                TxtUser.Focus()
            End If
        End Using
    End Sub

    Private Sub BtnBatal_Click(sender As Object, e As EventArgs) Handles BtnBatal.Click
        Me.Close()
    End Sub

    Private Sub CmbLevel_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbLevel.SelectedIndexChanged

    End Sub
End Class