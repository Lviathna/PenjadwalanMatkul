<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmLapDosenPengampuMataKuliah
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.LbTahunAkademik = New System.Windows.Forms.Label()
        Me.LbNmDsn = New System.Windows.Forms.Label()
        Me.LbNidnDsn = New System.Windows.Forms.Label()
        Me.TextKdDsn = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.BtnCetakDsnPengampu = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.CmbTahunAkademik = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.CmbNmSemester = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.CmbNamaProdi = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.BtnBatal = New System.Windows.Forms.Button()
        Me.BtnCetakTahunAkademik = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CrystalReportViewer3 = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        Me.Panel1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightSkyBlue
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Controls.Add(Me.BtnCetakDsnPengampu)
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Controls.Add(Me.BtnBatal)
        Me.Panel1.Controls.Add(Me.BtnCetakTahunAkademik)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 42)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(999, 184)
        Me.Panel1.TabIndex = 10
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.LbTahunAkademik)
        Me.GroupBox2.Controls.Add(Me.LbNmDsn)
        Me.GroupBox2.Controls.Add(Me.LbNidnDsn)
        Me.GroupBox2.Controls.Add(Me.TextKdDsn)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Location = New System.Drawing.Point(11, 91)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox2.Size = New System.Drawing.Size(532, 85)
        Me.GroupBox2.TabIndex = 21
        Me.GroupBox2.TabStop = False
        '
        'LbTahunAkademik
        '
        Me.LbTahunAkademik.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.LbTahunAkademik.Location = New System.Drawing.Point(386, 45)
        Me.LbTahunAkademik.Name = "LbTahunAkademik"
        Me.LbTahunAkademik.Size = New System.Drawing.Size(141, 25)
        Me.LbTahunAkademik.TabIndex = 25
        '
        'LbNmDsn
        '
        Me.LbNmDsn.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.LbNmDsn.Location = New System.Drawing.Point(386, 13)
        Me.LbNmDsn.Name = "LbNmDsn"
        Me.LbNmDsn.Size = New System.Drawing.Size(141, 25)
        Me.LbNmDsn.TabIndex = 24
        '
        'LbNidnDsn
        '
        Me.LbNidnDsn.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.LbNidnDsn.Location = New System.Drawing.Point(127, 46)
        Me.LbNidnDsn.Name = "LbNidnDsn"
        Me.LbNidnDsn.Size = New System.Drawing.Size(140, 25)
        Me.LbNidnDsn.TabIndex = 23
        '
        'TextKdDsn
        '
        Me.TextKdDsn.Location = New System.Drawing.Point(127, 13)
        Me.TextKdDsn.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TextKdDsn.Multiline = True
        Me.TextKdDsn.Name = "TextKdDsn"
        Me.TextKdDsn.Size = New System.Drawing.Size(140, 26)
        Me.TextKdDsn.TabIndex = 22
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(272, 50)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(119, 19)
        Me.Label8.TabIndex = 19
        Me.Label8.Text = "Tahun Akademik"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(272, 18)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(96, 19)
        Me.Label5.TabIndex = 18
        Me.Label5.Text = "Nama Dosen"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(13, 50)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(98, 19)
        Me.Label6.TabIndex = 17
        Me.Label6.Text = "NIDN Dosen"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(13, 18)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(94, 19)
        Me.Label7.TabIndex = 15
        Me.Label7.Text = "Kode Dosen"
        '
        'BtnCetakDsnPengampu
        '
        Me.BtnCetakDsnPengampu.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.BtnCetakDsnPengampu.BackColor = System.Drawing.Color.RoyalBlue
        Me.BtnCetakDsnPengampu.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnCetakDsnPengampu.ForeColor = System.Drawing.Color.White
        Me.BtnCetakDsnPengampu.Location = New System.Drawing.Point(572, 109)
        Me.BtnCetakDsnPengampu.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.BtnCetakDsnPengampu.Name = "BtnCetakDsnPengampu"
        Me.BtnCetakDsnPengampu.Size = New System.Drawing.Size(137, 52)
        Me.BtnCetakDsnPengampu.TabIndex = 16
        Me.BtnCetakDsnPengampu.Text = "&CETAK DOSEN PENGAMPU"
        Me.BtnCetakDsnPengampu.UseVisualStyleBackColor = False
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.LightSkyBlue
        Me.GroupBox1.Controls.Add(Me.CmbTahunAkademik)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.CmbNmSemester)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.CmbNamaProdi)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(11, 2)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.GroupBox1.Size = New System.Drawing.Size(978, 84)
        Me.GroupBox1.TabIndex = 15
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Filter Data"
        '
        'CmbTahunAkademik
        '
        Me.CmbTahunAkademik.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CmbTahunAkademik.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbTahunAkademik.FormattingEnabled = True
        Me.CmbTahunAkademik.Location = New System.Drawing.Point(386, 50)
        Me.CmbTahunAkademik.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.CmbTahunAkademik.Name = "CmbTahunAkademik"
        Me.CmbTahunAkademik.Size = New System.Drawing.Size(176, 27)
        Me.CmbTahunAkademik.TabIndex = 20
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(272, 54)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(119, 19)
        Me.Label4.TabIndex = 19
        Me.Label4.Text = "Tahun Akademik"
        '
        'CmbNmSemester
        '
        Me.CmbNmSemester.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CmbNmSemester.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbNmSemester.FormattingEnabled = True
        Me.CmbNmSemester.Location = New System.Drawing.Point(127, 50)
        Me.CmbNmSemester.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.CmbNmSemester.Name = "CmbNmSemester"
        Me.CmbNmSemester.Size = New System.Drawing.Size(140, 27)
        Me.CmbNmSemester.TabIndex = 18
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(13, 54)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(116, 19)
        Me.Label3.TabIndex = 17
        Me.Label3.Text = "Nama Semester"
        '
        'CmbNamaProdi
        '
        Me.CmbNamaProdi.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.CmbNamaProdi.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbNamaProdi.FormattingEnabled = True
        Me.CmbNamaProdi.Location = New System.Drawing.Point(127, 20)
        Me.CmbNamaProdi.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.CmbNamaProdi.Name = "CmbNamaProdi"
        Me.CmbNamaProdi.Size = New System.Drawing.Size(434, 27)
        Me.CmbNamaProdi.TabIndex = 16
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(13, 26)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(90, 19)
        Me.Label2.TabIndex = 15
        Me.Label2.Text = "Nama Prodi"
        '
        'BtnBatal
        '
        Me.BtnBatal.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.BtnBatal.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnBatal.Location = New System.Drawing.Point(876, 109)
        Me.BtnBatal.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.BtnBatal.Name = "BtnBatal"
        Me.BtnBatal.Size = New System.Drawing.Size(108, 52)
        Me.BtnBatal.TabIndex = 10
        Me.BtnBatal.Text = "&BATAL"
        Me.BtnBatal.UseVisualStyleBackColor = True
        '
        'BtnCetakTahunAkademik
        '
        Me.BtnCetakTahunAkademik.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.BtnCetakTahunAkademik.BackColor = System.Drawing.Color.RoyalBlue
        Me.BtnCetakTahunAkademik.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnCetakTahunAkademik.ForeColor = System.Drawing.Color.White
        Me.BtnCetakTahunAkademik.Location = New System.Drawing.Point(714, 109)
        Me.BtnCetakTahunAkademik.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.BtnCetakTahunAkademik.Name = "BtnCetakTahunAkademik"
        Me.BtnCetakTahunAkademik.Size = New System.Drawing.Size(156, 52)
        Me.BtnCetakTahunAkademik.TabIndex = 9
        Me.BtnCetakTahunAkademik.Text = "&CETAK DATA TAHUN AKADEMIK"
        Me.BtnCetakTahunAkademik.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.RoyalBlue
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(999, 42)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = ":: CETAK DOSEN PENGAMPU ::"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'CrystalReportViewer3
        '
        Me.CrystalReportViewer3.ActiveViewIndex = -1
        Me.CrystalReportViewer3.AutoSize = True
        Me.CrystalReportViewer3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CrystalReportViewer3.Cursor = System.Windows.Forms.Cursors.Default
        Me.CrystalReportViewer3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.CrystalReportViewer3.Location = New System.Drawing.Point(0, 226)
        Me.CrystalReportViewer3.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.CrystalReportViewer3.Name = "CrystalReportViewer3"
        Me.CrystalReportViewer3.ShowGroupTreeButton = False
        Me.CrystalReportViewer3.ShowLogo = False
        Me.CrystalReportViewer3.ShowParameterPanelButton = False
        Me.CrystalReportViewer3.Size = New System.Drawing.Size(999, 340)
        Me.CrystalReportViewer3.TabIndex = 13
        Me.CrystalReportViewer3.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
        '
        'FrmLapDosenPengampuMataKuliah
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(999, 566)
        Me.ControlBox = False
        Me.Controls.Add(Me.CrystalReportViewer3)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label1)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "FrmLapDosenPengampuMataKuliah"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "ForLapDosenPengampuMataKuliah"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents BtnCetakTahunAkademik As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents CrystalReportViewer3 As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents CmbTahunAkademik As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents CmbNmSemester As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents CmbNamaProdi As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents BtnCetakDsnPengampu As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents TextKdDsn As TextBox
    Friend WithEvents LbNidnDsn As Label
    Friend WithEvents LbTahunAkademik As Label
    Friend WithEvents LbNmDsn As Label
    Friend WithEvents BtnBatal As Button
End Class
