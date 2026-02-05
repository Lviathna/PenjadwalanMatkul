<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormBioPengampuMatakuliah
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.BtnKeluar = New System.Windows.Forms.Button()
        Me.BtnHapus = New System.Windows.Forms.Button()
        Me.BtnSimpan = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.LbSemester = New System.Windows.Forms.Label()
        Me.LbSksPraktek = New System.Windows.Forms.Label()
        Me.LbSksTeori = New System.Windows.Forms.Label()
        Me.LbSks = New System.Windows.Forms.Label()
        Me.LbNamaMatkul = New System.Windows.Forms.Label()
        Me.LbNamaDosen = New System.Windows.Forms.Label()
        Me.LbNidn = New System.Windows.Forms.Label()
        Me.TxtTahunAkademik = New System.Windows.Forms.TextBox()
        Me.CbKelas = New System.Windows.Forms.ComboBox()
        Me.CbNamaSemester = New System.Windows.Forms.ComboBox()
        Me.BtnCariKdMatkul = New System.Windows.Forms.Button()
        Me.TxtKdMatkul = New System.Windows.Forms.TextBox()
        Me.BtnCariNomorIdent = New System.Windows.Forms.Button()
        Me.TxtNmrIdentitas = New System.Windows.Forms.TextBox()
        Me.CbNmaJurusan = New System.Windows.Forms.ComboBox()
        Me.LbKodePengampu = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.RoyalBlue
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(800, 64)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "DATA DOSEN PENGAMPU"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.RoyalBlue
        Me.Panel1.Controls.Add(Me.BtnKeluar)
        Me.Panel1.Controls.Add(Me.BtnHapus)
        Me.Panel1.Controls.Add(Me.BtnSimpan)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 676)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(800, 82)
        Me.Panel1.TabIndex = 1
        '
        'BtnKeluar
        '
        Me.BtnKeluar.BackColor = System.Drawing.Color.LightSkyBlue
        Me.BtnKeluar.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnKeluar.Location = New System.Drawing.Point(597, 14)
        Me.BtnKeluar.Name = "BtnKeluar"
        Me.BtnKeluar.Size = New System.Drawing.Size(145, 56)
        Me.BtnKeluar.TabIndex = 4
        Me.BtnKeluar.Text = "Keluar"
        Me.BtnKeluar.UseVisualStyleBackColor = False
        '
        'BtnHapus
        '
        Me.BtnHapus.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnHapus.Location = New System.Drawing.Point(331, 14)
        Me.BtnHapus.Name = "BtnHapus"
        Me.BtnHapus.Size = New System.Drawing.Size(145, 56)
        Me.BtnHapus.TabIndex = 3
        Me.BtnHapus.Text = "Hapus"
        Me.BtnHapus.UseVisualStyleBackColor = True
        '
        'BtnSimpan
        '
        Me.BtnSimpan.BackColor = System.Drawing.Color.LightSkyBlue
        Me.BtnSimpan.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnSimpan.ForeColor = System.Drawing.Color.Black
        Me.BtnSimpan.Location = New System.Drawing.Point(70, 14)
        Me.BtnSimpan.Name = "BtnSimpan"
        Me.BtnSimpan.Size = New System.Drawing.Size(145, 56)
        Me.BtnSimpan.TabIndex = 2
        Me.BtnSimpan.Text = "Simpan"
        Me.BtnSimpan.UseVisualStyleBackColor = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.LightSkyBlue
        Me.Panel2.Controls.Add(Me.LbSemester)
        Me.Panel2.Controls.Add(Me.LbSksPraktek)
        Me.Panel2.Controls.Add(Me.LbSksTeori)
        Me.Panel2.Controls.Add(Me.LbSks)
        Me.Panel2.Controls.Add(Me.LbNamaMatkul)
        Me.Panel2.Controls.Add(Me.LbNamaDosen)
        Me.Panel2.Controls.Add(Me.LbNidn)
        Me.Panel2.Controls.Add(Me.TxtTahunAkademik)
        Me.Panel2.Controls.Add(Me.CbKelas)
        Me.Panel2.Controls.Add(Me.CbNamaSemester)
        Me.Panel2.Controls.Add(Me.BtnCariKdMatkul)
        Me.Panel2.Controls.Add(Me.TxtKdMatkul)
        Me.Panel2.Controls.Add(Me.BtnCariNomorIdent)
        Me.Panel2.Controls.Add(Me.TxtNmrIdentitas)
        Me.Panel2.Controls.Add(Me.CbNmaJurusan)
        Me.Panel2.Controls.Add(Me.LbKodePengampu)
        Me.Panel2.Controls.Add(Me.Label15)
        Me.Panel2.Controls.Add(Me.Label14)
        Me.Panel2.Controls.Add(Me.Label13)
        Me.Panel2.Controls.Add(Me.Label12)
        Me.Panel2.Controls.Add(Me.Label11)
        Me.Panel2.Controls.Add(Me.Label10)
        Me.Panel2.Controls.Add(Me.Label9)
        Me.Panel2.Controls.Add(Me.Label8)
        Me.Panel2.Controls.Add(Me.Label7)
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 64)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(800, 612)
        Me.Panel2.TabIndex = 2
        '
        'LbSemester
        '
        Me.LbSemester.BackColor = System.Drawing.Color.White
        Me.LbSemester.Location = New System.Drawing.Point(249, 434)
        Me.LbSemester.Name = "LbSemester"
        Me.LbSemester.Size = New System.Drawing.Size(73, 23)
        Me.LbSemester.TabIndex = 39
        Me.LbSemester.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LbSksPraktek
        '
        Me.LbSksPraktek.BackColor = System.Drawing.Color.White
        Me.LbSksPraktek.Location = New System.Drawing.Point(249, 386)
        Me.LbSksPraktek.Name = "LbSksPraktek"
        Me.LbSksPraktek.Size = New System.Drawing.Size(71, 23)
        Me.LbSksPraktek.TabIndex = 38
        Me.LbSksPraktek.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LbSksTeori
        '
        Me.LbSksTeori.BackColor = System.Drawing.Color.White
        Me.LbSksTeori.Location = New System.Drawing.Point(249, 339)
        Me.LbSksTeori.Name = "LbSksTeori"
        Me.LbSksTeori.Size = New System.Drawing.Size(71, 23)
        Me.LbSksTeori.TabIndex = 37
        Me.LbSksTeori.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LbSks
        '
        Me.LbSks.BackColor = System.Drawing.Color.White
        Me.LbSks.Location = New System.Drawing.Point(249, 296)
        Me.LbSks.Name = "LbSks"
        Me.LbSks.Size = New System.Drawing.Size(71, 23)
        Me.LbSks.TabIndex = 36
        Me.LbSks.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LbNamaMatkul
        '
        Me.LbNamaMatkul.BackColor = System.Drawing.Color.White
        Me.LbNamaMatkul.Location = New System.Drawing.Point(249, 251)
        Me.LbNamaMatkul.Name = "LbNamaMatkul"
        Me.LbNamaMatkul.Size = New System.Drawing.Size(271, 23)
        Me.LbNamaMatkul.TabIndex = 35
        Me.LbNamaMatkul.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LbNamaDosen
        '
        Me.LbNamaDosen.BackColor = System.Drawing.Color.White
        Me.LbNamaDosen.Location = New System.Drawing.Point(249, 167)
        Me.LbNamaDosen.Name = "LbNamaDosen"
        Me.LbNamaDosen.Size = New System.Drawing.Size(271, 23)
        Me.LbNamaDosen.TabIndex = 34
        Me.LbNamaDosen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LbNidn
        '
        Me.LbNidn.BackColor = System.Drawing.Color.White
        Me.LbNidn.Location = New System.Drawing.Point(249, 128)
        Me.LbNidn.Name = "LbNidn"
        Me.LbNidn.Size = New System.Drawing.Size(128, 23)
        Me.LbNidn.TabIndex = 33
        Me.LbNidn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'TxtTahunAkademik
        '
        Me.TxtTahunAkademik.Location = New System.Drawing.Point(247, 559)
        Me.TxtTahunAkademik.Name = "TxtTahunAkademik"
        Me.TxtTahunAkademik.Size = New System.Drawing.Size(203, 22)
        Me.TxtTahunAkademik.TabIndex = 32
        '
        'CbKelas
        '
        Me.CbKelas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbKelas.FormattingEnabled = True
        Me.CbKelas.Location = New System.Drawing.Point(247, 513)
        Me.CbKelas.Name = "CbKelas"
        Me.CbKelas.Size = New System.Drawing.Size(125, 24)
        Me.CbKelas.TabIndex = 31
        '
        'CbNamaSemester
        '
        Me.CbNamaSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbNamaSemester.FormattingEnabled = True
        Me.CbNamaSemester.Location = New System.Drawing.Point(247, 471)
        Me.CbNamaSemester.Name = "CbNamaSemester"
        Me.CbNamaSemester.Size = New System.Drawing.Size(125, 24)
        Me.CbNamaSemester.TabIndex = 29
        '
        'BtnCariKdMatkul
        '
        Me.BtnCariKdMatkul.BackColor = System.Drawing.Color.RoyalBlue
        Me.BtnCariKdMatkul.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnCariKdMatkul.ForeColor = System.Drawing.Color.White
        Me.BtnCariKdMatkul.Location = New System.Drawing.Point(405, 202)
        Me.BtnCariKdMatkul.Name = "BtnCariKdMatkul"
        Me.BtnCariKdMatkul.Size = New System.Drawing.Size(151, 34)
        Me.BtnCariKdMatkul.TabIndex = 24
        Me.BtnCariKdMatkul.Text = "Cari Kode Matkul"
        Me.BtnCariKdMatkul.UseVisualStyleBackColor = False
        '
        'TxtKdMatkul
        '
        Me.TxtKdMatkul.Location = New System.Drawing.Point(250, 207)
        Me.TxtKdMatkul.Name = "TxtKdMatkul"
        Me.TxtKdMatkul.Size = New System.Drawing.Size(125, 22)
        Me.TxtKdMatkul.TabIndex = 23
        '
        'BtnCariNomorIdent
        '
        Me.BtnCariNomorIdent.BackColor = System.Drawing.Color.RoyalBlue
        Me.BtnCariNomorIdent.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnCariNomorIdent.ForeColor = System.Drawing.Color.White
        Me.BtnCariNomorIdent.Location = New System.Drawing.Point(375, 83)
        Me.BtnCariNomorIdent.Name = "BtnCariNomorIdent"
        Me.BtnCariNomorIdent.Size = New System.Drawing.Size(181, 34)
        Me.BtnCariNomorIdent.TabIndex = 20
        Me.BtnCariNomorIdent.Text = "Cari Nomor Identitas"
        Me.BtnCariNomorIdent.UseVisualStyleBackColor = False
        '
        'TxtNmrIdentitas
        '
        Me.TxtNmrIdentitas.Location = New System.Drawing.Point(249, 88)
        Me.TxtNmrIdentitas.Name = "TxtNmrIdentitas"
        Me.TxtNmrIdentitas.Size = New System.Drawing.Size(92, 22)
        Me.TxtNmrIdentitas.TabIndex = 19
        '
        'CbNmaJurusan
        '
        Me.CbNmaJurusan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CbNmaJurusan.FormattingEnabled = True
        Me.CbNmaJurusan.Location = New System.Drawing.Point(247, 48)
        Me.CbNmaJurusan.Name = "CbNmaJurusan"
        Me.CbNmaJurusan.Size = New System.Drawing.Size(268, 24)
        Me.CbNmaJurusan.TabIndex = 18
        '
        'LbKodePengampu
        '
        Me.LbKodePengampu.BackColor = System.Drawing.Color.White
        Me.LbKodePengampu.Location = New System.Drawing.Point(249, 15)
        Me.LbKodePengampu.Name = "LbKodePengampu"
        Me.LbKodePengampu.Size = New System.Drawing.Size(136, 23)
        Me.LbKodePengampu.TabIndex = 17
        Me.LbKodePengampu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(12, 562)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(119, 19)
        Me.Label15.TabIndex = 16
        Me.Label15.Text = "Tahun Akademik"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(12, 518)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(48, 19)
        Me.Label14.TabIndex = 15
        Me.Label14.Text = "Kelas"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(12, 476)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(108, 19)
        Me.Label13.TabIndex = 14
        Me.Label13.Text = "Nama Smester"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(12, 434)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(73, 19)
        Me.Label12.TabIndex = 13
        Me.Label12.Text = "Semester"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(12, 390)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(95, 19)
        Me.Label11.TabIndex = 12
        Me.Label11.Text = "SKS Praktek"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(12, 343)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(79, 19)
        Me.Label10.TabIndex = 11
        Me.Label10.Text = "SKS Teori"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(12, 300)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(39, 19)
        Me.Label9.TabIndex = 10
        Me.Label9.Text = "SKS"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(12, 255)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(127, 19)
        Me.Label8.TabIndex = 9
        Me.Label8.Text = "Nama Matakuliah"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(12, 210)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(125, 19)
        Me.Label7.TabIndex = 8
        Me.Label7.Text = "Kode Matakuliah"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(12, 171)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(96, 19)
        Me.Label6.TabIndex = 7
        Me.Label6.Text = "Nama Dosen"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(12, 132)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(50, 19)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "NIDN"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(12, 91)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(120, 19)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Nomor Identitas"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(12, 53)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(60, 19)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Jurusan"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(120, 19)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Kode Pengampu"
        '
        'FormBioPengampuMatakuliah
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 758)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FormBioPengampuMatakuliah"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "FormBioPengampuMatakuliah"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents BtnKeluar As Button
    Friend WithEvents BtnHapus As Button
    Friend WithEvents BtnSimpan As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents TxtTahunAkademik As TextBox
    Friend WithEvents CbKelas As ComboBox
    Friend WithEvents CbNamaSemester As ComboBox
    Friend WithEvents BtnCariKdMatkul As Button
    Friend WithEvents TxtKdMatkul As TextBox
    Friend WithEvents BtnCariNomorIdent As Button
    Friend WithEvents TxtNmrIdentitas As TextBox
    Friend WithEvents CbNmaJurusan As ComboBox
    Friend WithEvents LbKodePengampu As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents LbSemester As Label
    Friend WithEvents LbSksPraktek As Label
    Friend WithEvents LbSksTeori As Label
    Friend WithEvents LbSks As Label
    Friend WithEvents LbNamaMatkul As Label
    Friend WithEvents LbNamaDosen As Label
    Friend WithEvents LbNidn As Label
End Class
