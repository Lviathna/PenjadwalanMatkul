<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRuangan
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
        Me.DataGridRuangan = New System.Windows.Forms.DataGridView()
        Me.InptDta = New System.Windows.Forms.GroupBox()
        Me.TxtKapRuangan = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TxtNmRuangan = New System.Windows.Forms.TextBox()
        Me.TxtKdRuangan = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.LbJudul = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.BtnKeluar = New System.Windows.Forms.Button()
        Me.BtnTambah = New System.Windows.Forms.Button()
        Me.BtnHapus = New System.Windows.Forms.Button()
        Me.BtnSimpan = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Btncari = New System.Windows.Forms.Button()
        Me.TxtCariRuangan = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        CType(Me.DataGridRuangan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.InptDta.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'DataGridRuangan
        '
        Me.DataGridRuangan.AllowUserToAddRows = False
        Me.DataGridRuangan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridRuangan.Location = New System.Drawing.Point(25, 68)
        Me.DataGridRuangan.Name = "DataGridRuangan"
        Me.DataGridRuangan.RowHeadersWidth = 51
        Me.DataGridRuangan.RowTemplate.Height = 24
        Me.DataGridRuangan.Size = New System.Drawing.Size(669, 345)
        Me.DataGridRuangan.TabIndex = 4
        '
        'InptDta
        '
        Me.InptDta.BackColor = System.Drawing.Color.LightSkyBlue
        Me.InptDta.Controls.Add(Me.TxtKapRuangan)
        Me.InptDta.Controls.Add(Me.Label1)
        Me.InptDta.Controls.Add(Me.TxtNmRuangan)
        Me.InptDta.Controls.Add(Me.TxtKdRuangan)
        Me.InptDta.Controls.Add(Me.Label3)
        Me.InptDta.Controls.Add(Me.Label2)
        Me.InptDta.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.InptDta.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.InptDta.Location = New System.Drawing.Point(22, 73)
        Me.InptDta.Name = "InptDta"
        Me.InptDta.Size = New System.Drawing.Size(549, 276)
        Me.InptDta.TabIndex = 9
        Me.InptDta.TabStop = False
        Me.InptDta.Text = "INPUT DATA"
        '
        'TxtKapRuangan
        '
        Me.TxtKapRuangan.Location = New System.Drawing.Point(211, 131)
        Me.TxtKapRuangan.Name = "TxtKapRuangan"
        Me.TxtKapRuangan.Size = New System.Drawing.Size(119, 27)
        Me.TxtKapRuangan.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(37, 126)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(196, 27)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Kapasitas Ruangan"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'TxtNmRuangan
        '
        Me.TxtNmRuangan.Location = New System.Drawing.Point(211, 92)
        Me.TxtNmRuangan.Name = "TxtNmRuangan"
        Me.TxtNmRuangan.Size = New System.Drawing.Size(291, 27)
        Me.TxtNmRuangan.TabIndex = 3
        '
        'TxtKdRuangan
        '
        Me.TxtKdRuangan.Location = New System.Drawing.Point(211, 52)
        Me.TxtKdRuangan.Name = "TxtKdRuangan"
        Me.TxtKdRuangan.Size = New System.Drawing.Size(119, 27)
        Me.TxtKdRuangan.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(37, 87)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(152, 27)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Nama Ruangan"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(37, 52)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(152, 22)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Kode Ruangan"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LbJudul
        '
        Me.LbJudul.BackColor = System.Drawing.Color.RoyalBlue
        Me.LbJudul.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbJudul.ForeColor = System.Drawing.SystemColors.Control
        Me.LbJudul.Location = New System.Drawing.Point(18, 10)
        Me.LbJudul.Name = "LbJudul"
        Me.LbJudul.Size = New System.Drawing.Size(553, 53)
        Me.LbJudul.TabIndex = 8
        Me.LbJudul.Text = "Tambah Ruangan"
        Me.LbJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightSkyBlue
        Me.Panel1.Controls.Add(Me.BtnKeluar)
        Me.Panel1.Controls.Add(Me.BtnTambah)
        Me.Panel1.Controls.Add(Me.BtnHapus)
        Me.Panel1.Controls.Add(Me.BtnSimpan)
        Me.Panel1.Location = New System.Drawing.Point(22, 355)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(549, 76)
        Me.Panel1.TabIndex = 10
        '
        'BtnKeluar
        '
        Me.BtnKeluar.BackColor = System.Drawing.Color.RoyalBlue
        Me.BtnKeluar.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnKeluar.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.BtnKeluar.Location = New System.Drawing.Point(406, 23)
        Me.BtnKeluar.Name = "BtnKeluar"
        Me.BtnKeluar.Size = New System.Drawing.Size(120, 40)
        Me.BtnKeluar.TabIndex = 6
        Me.BtnKeluar.Text = "Keluar"
        Me.BtnKeluar.UseVisualStyleBackColor = False
        '
        'BtnTambah
        '
        Me.BtnTambah.BackColor = System.Drawing.Color.RoyalBlue
        Me.BtnTambah.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnTambah.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.BtnTambah.Location = New System.Drawing.Point(280, 23)
        Me.BtnTambah.Name = "BtnTambah"
        Me.BtnTambah.Size = New System.Drawing.Size(120, 40)
        Me.BtnTambah.TabIndex = 5
        Me.BtnTambah.Text = "Tambah"
        Me.BtnTambah.UseVisualStyleBackColor = False
        '
        'BtnHapus
        '
        Me.BtnHapus.BackColor = System.Drawing.Color.RoyalBlue
        Me.BtnHapus.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnHapus.ForeColor = System.Drawing.Color.White
        Me.BtnHapus.Location = New System.Drawing.Point(154, 23)
        Me.BtnHapus.Name = "BtnHapus"
        Me.BtnHapus.Size = New System.Drawing.Size(120, 40)
        Me.BtnHapus.TabIndex = 4
        Me.BtnHapus.Text = "Hapus"
        Me.BtnHapus.UseVisualStyleBackColor = False
        '
        'BtnSimpan
        '
        Me.BtnSimpan.BackColor = System.Drawing.Color.RoyalBlue
        Me.BtnSimpan.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnSimpan.ForeColor = System.Drawing.Color.White
        Me.BtnSimpan.Location = New System.Drawing.Point(24, 23)
        Me.BtnSimpan.Name = "BtnSimpan"
        Me.BtnSimpan.Size = New System.Drawing.Size(120, 40)
        Me.BtnSimpan.TabIndex = 3
        Me.BtnSimpan.Text = "Simpan"
        Me.BtnSimpan.UseVisualStyleBackColor = False
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.LightSkyBlue
        Me.GroupBox1.Controls.Add(Me.Btncari)
        Me.GroupBox1.Controls.Add(Me.DataGridRuangan)
        Me.GroupBox1.Controls.Add(Me.TxtCariRuangan)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(577, 5)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(716, 426)
        Me.GroupBox1.TabIndex = 11
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Cari Data"
        '
        'Btncari
        '
        Me.Btncari.BackColor = System.Drawing.Color.RoyalBlue
        Me.Btncari.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btncari.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Btncari.Location = New System.Drawing.Point(360, 27)
        Me.Btncari.Name = "Btncari"
        Me.Btncari.Size = New System.Drawing.Size(100, 29)
        Me.Btncari.TabIndex = 7
        Me.Btncari.Text = "Cari"
        Me.Btncari.UseVisualStyleBackColor = False
        '
        'TxtCariRuangan
        '
        Me.TxtCariRuangan.Location = New System.Drawing.Point(129, 30)
        Me.TxtCariRuangan.Name = "TxtCariRuangan"
        Me.TxtCariRuangan.Size = New System.Drawing.Size(196, 27)
        Me.TxtCariRuangan.TabIndex = 3
        '
        'Label4
        '
        Me.Label4.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(22, 32)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(101, 18)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "Cari Prodi"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'FrmRuangan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSkyBlue
        Me.ClientSize = New System.Drawing.Size(1301, 450)
        Me.ControlBox = False
        Me.Controls.Add(Me.InptDta)
        Me.Controls.Add(Me.LbJudul)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "FrmRuangan"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmRuangan"
        CType(Me.DataGridRuangan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.InptDta.ResumeLayout(False)
        Me.InptDta.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents DataGridRuangan As DataGridView
    Friend WithEvents InptDta As GroupBox
    Friend WithEvents TxtNmRuangan As TextBox
    Friend WithEvents TxtKdRuangan As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents LbJudul As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents BtnKeluar As Button
    Friend WithEvents BtnTambah As Button
    Friend WithEvents BtnHapus As Button
    Friend WithEvents BtnSimpan As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Btncari As Button
    Friend WithEvents TxtCariRuangan As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtKapRuangan As TextBox
    Friend WithEvents Label1 As Label
End Class
