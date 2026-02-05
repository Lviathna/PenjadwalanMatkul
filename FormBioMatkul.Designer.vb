<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormBioMatkul
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.lbKodeMatkul = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.BtnKeluar = New System.Windows.Forms.Button()
        Me.BtnHapus = New System.Windows.Forms.Button()
        Me.BtnSimpan = New System.Windows.Forms.Button()
        Me.LbHasilTeoriPraktek = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.LbPraktekMatkul = New System.Windows.Forms.Label()
        Me.TextPraktekMatkul = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.LbTeoriMatkul = New System.Windows.Forms.Label()
        Me.CmbSks = New System.Windows.Forms.ComboBox()
        Me.CmbNmSemesterMatkul = New System.Windows.Forms.ComboBox()
        Me.TextTeoriMatkul = New System.Windows.Forms.TextBox()
        Me.TextNamaMatkul = New System.Windows.Forms.TextBox()
        Me.CmbNmJurusanMatkul = New System.Windows.Forms.ComboBox()
        Me.CmbSemester = New System.Windows.Forms.ComboBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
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
        Me.Label1.Size = New System.Drawing.Size(800, 79)
        Me.Label1.TabIndex = 32
        Me.Label1.Text = "DATA MASTER MATAKULIAH"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'GroupBox3
        '
        Me.GroupBox3.BackColor = System.Drawing.Color.LightSkyBlue
        Me.GroupBox3.Controls.Add(Me.lbKodeMatkul)
        Me.GroupBox3.Controls.Add(Me.GroupBox2)
        Me.GroupBox3.Controls.Add(Me.LbHasilTeoriPraktek)
        Me.GroupBox3.Controls.Add(Me.Label4)
        Me.GroupBox3.Controls.Add(Me.LbPraktekMatkul)
        Me.GroupBox3.Controls.Add(Me.TextPraktekMatkul)
        Me.GroupBox3.Controls.Add(Me.Label3)
        Me.GroupBox3.Controls.Add(Me.LbTeoriMatkul)
        Me.GroupBox3.Controls.Add(Me.CmbSks)
        Me.GroupBox3.Controls.Add(Me.CmbNmSemesterMatkul)
        Me.GroupBox3.Controls.Add(Me.TextTeoriMatkul)
        Me.GroupBox3.Controls.Add(Me.TextNamaMatkul)
        Me.GroupBox3.Controls.Add(Me.CmbNmJurusanMatkul)
        Me.GroupBox3.Controls.Add(Me.CmbSemester)
        Me.GroupBox3.Controls.Add(Me.Label11)
        Me.GroupBox3.Controls.Add(Me.Label12)
        Me.GroupBox3.Controls.Add(Me.Label13)
        Me.GroupBox3.Controls.Add(Me.Label14)
        Me.GroupBox3.Controls.Add(Me.Label15)
        Me.GroupBox3.Controls.Add(Me.Label17)
        Me.GroupBox3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox3.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(0, 79)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox3.Size = New System.Drawing.Size(800, 508)
        Me.GroupBox3.TabIndex = 34
        Me.GroupBox3.TabStop = False
        '
        'lbKodeMatkul
        '
        Me.lbKodeMatkul.BackColor = System.Drawing.Color.White
        Me.lbKodeMatkul.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbKodeMatkul.Location = New System.Drawing.Point(142, 90)
        Me.lbKodeMatkul.Name = "lbKodeMatkul"
        Me.lbKodeMatkul.Size = New System.Drawing.Size(161, 30)
        Me.lbKodeMatkul.TabIndex = 31
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.RoyalBlue
        Me.GroupBox2.Controls.Add(Me.BtnKeluar)
        Me.GroupBox2.Controls.Add(Me.BtnHapus)
        Me.GroupBox2.Controls.Add(Me.BtnSimpan)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.GroupBox2.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(3, 406)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox2.Size = New System.Drawing.Size(794, 100)
        Me.GroupBox2.TabIndex = 30
        Me.GroupBox2.TabStop = False
        '
        'BtnKeluar
        '
        Me.BtnKeluar.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnKeluar.Location = New System.Drawing.Point(526, 25)
        Me.BtnKeluar.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.BtnKeluar.Name = "BtnKeluar"
        Me.BtnKeluar.Size = New System.Drawing.Size(132, 50)
        Me.BtnKeluar.TabIndex = 2
        Me.BtnKeluar.Text = "Keluar"
        Me.BtnKeluar.UseVisualStyleBackColor = True
        '
        'BtnHapus
        '
        Me.BtnHapus.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnHapus.Location = New System.Drawing.Point(321, 25)
        Me.BtnHapus.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.BtnHapus.Name = "BtnHapus"
        Me.BtnHapus.Size = New System.Drawing.Size(143, 50)
        Me.BtnHapus.TabIndex = 1
        Me.BtnHapus.Text = "Hapus"
        Me.BtnHapus.UseVisualStyleBackColor = True
        '
        'BtnSimpan
        '
        Me.BtnSimpan.BackColor = System.Drawing.Color.LightSkyBlue
        Me.BtnSimpan.Cursor = System.Windows.Forms.Cursors.Default
        Me.BtnSimpan.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnSimpan.Location = New System.Drawing.Point(142, 25)
        Me.BtnSimpan.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.BtnSimpan.Name = "BtnSimpan"
        Me.BtnSimpan.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.BtnSimpan.Size = New System.Drawing.Size(138, 50)
        Me.BtnSimpan.TabIndex = 0
        Me.BtnSimpan.Text = "Simpan"
        Me.BtnSimpan.UseVisualStyleBackColor = False
        '
        'LbHasilTeoriPraktek
        '
        Me.LbHasilTeoriPraktek.BackColor = System.Drawing.Color.RoyalBlue
        Me.LbHasilTeoriPraktek.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbHasilTeoriPraktek.ForeColor = System.Drawing.Color.White
        Me.LbHasilTeoriPraktek.Location = New System.Drawing.Point(536, 258)
        Me.LbHasilTeoriPraktek.Name = "LbHasilTeoriPraktek"
        Me.LbHasilTeoriPraktek.Size = New System.Drawing.Size(74, 21)
        Me.LbHasilTeoriPraktek.TabIndex = 29
        Me.LbHasilTeoriPraktek.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(10, 62)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(116, 19)
        Me.Label4.TabIndex = 28
        Me.Label4.Text = "Nama Semester"
        '
        'LbPraktekMatkul
        '
        Me.LbPraktekMatkul.BackColor = System.Drawing.Color.RoyalBlue
        Me.LbPraktekMatkul.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbPraktekMatkul.ForeColor = System.Drawing.Color.White
        Me.LbPraktekMatkul.Location = New System.Drawing.Point(459, 258)
        Me.LbPraktekMatkul.Name = "LbPraktekMatkul"
        Me.LbPraktekMatkul.Size = New System.Drawing.Size(71, 21)
        Me.LbPraktekMatkul.TabIndex = 26
        Me.LbPraktekMatkul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TextPraktekMatkul
        '
        Me.TextPraktekMatkul.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextPraktekMatkul.Location = New System.Drawing.Point(408, 258)
        Me.TextPraktekMatkul.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TextPraktekMatkul.Name = "TextPraktekMatkul"
        Me.TextPraktekMatkul.Size = New System.Drawing.Size(42, 27)
        Me.TextPraktekMatkul.TabIndex = 27
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Cursor = System.Windows.Forms.Cursors.No
        Me.Label3.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(291, 261)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(113, 19)
        Me.Label3.TabIndex = 25
        Me.Label3.Text = "Praktek Matkul"
        '
        'LbTeoriMatkul
        '
        Me.LbTeoriMatkul.BackColor = System.Drawing.Color.RoyalBlue
        Me.LbTeoriMatkul.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbTeoriMatkul.ForeColor = System.Drawing.Color.White
        Me.LbTeoriMatkul.Location = New System.Drawing.Point(206, 261)
        Me.LbTeoriMatkul.Name = "LbTeoriMatkul"
        Me.LbTeoriMatkul.Size = New System.Drawing.Size(61, 21)
        Me.LbTeoriMatkul.TabIndex = 15
        Me.LbTeoriMatkul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'CmbSks
        '
        Me.CmbSks.BackColor = System.Drawing.Color.White
        Me.CmbSks.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbSks.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmbSks.FormattingEnabled = True
        Me.CmbSks.Location = New System.Drawing.Point(142, 231)
        Me.CmbSks.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.CmbSks.Name = "CmbSks"
        Me.CmbSks.Size = New System.Drawing.Size(78, 24)
        Me.CmbSks.TabIndex = 24
        '
        'CmbNmSemesterMatkul
        '
        Me.CmbNmSemesterMatkul.BackColor = System.Drawing.Color.White
        Me.CmbNmSemesterMatkul.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbNmSemesterMatkul.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmbNmSemesterMatkul.FormattingEnabled = True
        Me.CmbNmSemesterMatkul.Location = New System.Drawing.Point(142, 59)
        Me.CmbNmSemesterMatkul.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.CmbNmSemesterMatkul.Name = "CmbNmSemesterMatkul"
        Me.CmbNmSemesterMatkul.Size = New System.Drawing.Size(161, 24)
        Me.CmbNmSemesterMatkul.TabIndex = 23
        '
        'TextTeoriMatkul
        '
        Me.TextTeoriMatkul.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextTeoriMatkul.Location = New System.Drawing.Point(142, 261)
        Me.TextTeoriMatkul.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TextTeoriMatkul.Name = "TextTeoriMatkul"
        Me.TextTeoriMatkul.Size = New System.Drawing.Size(59, 27)
        Me.TextTeoriMatkul.TabIndex = 22
        '
        'TextNamaMatkul
        '
        Me.TextNamaMatkul.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextNamaMatkul.Location = New System.Drawing.Point(142, 127)
        Me.TextNamaMatkul.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TextNamaMatkul.Multiline = True
        Me.TextNamaMatkul.Name = "TextNamaMatkul"
        Me.TextNamaMatkul.Size = New System.Drawing.Size(290, 66)
        Me.TextNamaMatkul.TabIndex = 20
        '
        'CmbNmJurusanMatkul
        '
        Me.CmbNmJurusanMatkul.BackColor = System.Drawing.Color.White
        Me.CmbNmJurusanMatkul.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbNmJurusanMatkul.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmbNmJurusanMatkul.FormattingEnabled = True
        Me.CmbNmJurusanMatkul.Location = New System.Drawing.Point(142, 26)
        Me.CmbNmJurusanMatkul.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.CmbNmJurusanMatkul.Name = "CmbNmJurusanMatkul"
        Me.CmbNmJurusanMatkul.Size = New System.Drawing.Size(352, 24)
        Me.CmbNmJurusanMatkul.TabIndex = 12
        '
        'CmbSemester
        '
        Me.CmbSemester.BackColor = System.Drawing.Color.White
        Me.CmbSemester.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmbSemester.FormattingEnabled = True
        Me.CmbSemester.Location = New System.Drawing.Point(142, 199)
        Me.CmbSemester.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.CmbSemester.Name = "CmbSemester"
        Me.CmbSemester.Size = New System.Drawing.Size(78, 24)
        Me.CmbSemester.TabIndex = 3
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Cursor = System.Windows.Forms.Cursors.No
        Me.Label11.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(10, 263)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(97, 19)
        Me.Label11.TabIndex = 8
        Me.Label11.Text = "Teori Matkul"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(10, 231)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(39, 19)
        Me.Label12.TabIndex = 7
        Me.Label12.Text = "SKS"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(10, 134)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(100, 19)
        Me.Label13.TabIndex = 6
        Me.Label13.Text = "Nama Matkul"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(10, 95)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(98, 19)
        Me.Label14.TabIndex = 5
        Me.Label14.Text = "Kode Matkul"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(10, 202)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(73, 19)
        Me.Label15.TabIndex = 4
        Me.Label15.Text = "Semester"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(10, 29)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(103, 19)
        Me.Label17.TabIndex = 0
        Me.Label17.Text = "Nama Jurusan"
        '
        'FormBioMatkul
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 587)
        Me.ControlBox = False
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FormBioMatkul"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "FormBioMatkul"
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents LbHasilTeoriPraktek As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents LbPraktekMatkul As Label
    Friend WithEvents TextPraktekMatkul As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents LbTeoriMatkul As Label
    Friend WithEvents CmbSks As ComboBox
    Friend WithEvents CmbNmSemesterMatkul As ComboBox
    Friend WithEvents TextTeoriMatkul As TextBox
    Friend WithEvents TextNamaMatkul As TextBox
    Friend WithEvents CmbNmJurusanMatkul As ComboBox
    Friend WithEvents CmbSemester As ComboBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents BtnKeluar As Button
    Friend WithEvents BtnHapus As Button
    Friend WithEvents BtnSimpan As Button
    Friend WithEvents lbKodeMatkul As Label
End Class
