<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmHari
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
        Me.InptDta = New System.Windows.Forms.GroupBox()
        Me.TxtNmHari = New System.Windows.Forms.TextBox()
        Me.TxtKdHari = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Btncari = New System.Windows.Forms.Button()
        Me.DataGridHari = New System.Windows.Forms.DataGridView()
        Me.TxtCariHari = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.LbJudul = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.BtnKeluar = New System.Windows.Forms.Button()
        Me.BtnTambah = New System.Windows.Forms.Button()
        Me.BtnHapus = New System.Windows.Forms.Button()
        Me.BtnSimpan = New System.Windows.Forms.Button()
        Me.InptDta.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.DataGridHari, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'InptDta
        '
        Me.InptDta.BackColor = System.Drawing.Color.LightSkyBlue
        Me.InptDta.Controls.Add(Me.TxtNmHari)
        Me.InptDta.Controls.Add(Me.TxtKdHari)
        Me.InptDta.Controls.Add(Me.Label3)
        Me.InptDta.Controls.Add(Me.Label2)
        Me.InptDta.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.InptDta.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.InptDta.Location = New System.Drawing.Point(12, 75)
        Me.InptDta.Name = "InptDta"
        Me.InptDta.Size = New System.Drawing.Size(549, 276)
        Me.InptDta.TabIndex = 9
        Me.InptDta.TabStop = False
        Me.InptDta.Text = "INPUT DATA"
        '
        'TxtNmHari
        '
        Me.TxtNmHari.Location = New System.Drawing.Point(179, 83)
        Me.TxtNmHari.Name = "TxtNmHari"
        Me.TxtNmHari.Size = New System.Drawing.Size(324, 27)
        Me.TxtNmHari.TabIndex = 3
        '
        'TxtKdHari
        '
        Me.TxtKdHari.Location = New System.Drawing.Point(179, 48)
        Me.TxtKdHari.Name = "TxtKdHari"
        Me.TxtKdHari.Size = New System.Drawing.Size(95, 27)
        Me.TxtKdHari.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(37, 87)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(122, 18)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Nama Prodi"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(37, 52)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(111, 18)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Kode Prodi"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Btncari)
        Me.GroupBox1.Controls.Add(Me.DataGridHari)
        Me.GroupBox1.Controls.Add(Me.TxtCariHari)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(571, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(597, 426)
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
        'DataGridHari
        '
        Me.DataGridHari.AllowUserToAddRows = False
        Me.DataGridHari.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridHari.Location = New System.Drawing.Point(25, 68)
        Me.DataGridHari.Name = "DataGridHari"
        Me.DataGridHari.RowHeadersWidth = 51
        Me.DataGridHari.RowTemplate.Height = 24
        Me.DataGridHari.Size = New System.Drawing.Size(545, 345)
        Me.DataGridHari.TabIndex = 4
        '
        'TxtCariHari
        '
        Me.TxtCariHari.Location = New System.Drawing.Point(129, 30)
        Me.TxtCariHari.Name = "TxtCariHari"
        Me.TxtCariHari.Size = New System.Drawing.Size(196, 27)
        Me.TxtCariHari.TabIndex = 3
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
        'LbJudul
        '
        Me.LbJudul.BackColor = System.Drawing.Color.RoyalBlue
        Me.LbJudul.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbJudul.ForeColor = System.Drawing.SystemColors.Control
        Me.LbJudul.Location = New System.Drawing.Point(12, 9)
        Me.LbJudul.Name = "LbJudul"
        Me.LbJudul.Size = New System.Drawing.Size(553, 53)
        Me.LbJudul.TabIndex = 8
        Me.LbJudul.Text = "Tambah Hari"
        Me.LbJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.BtnKeluar)
        Me.Panel1.Controls.Add(Me.BtnTambah)
        Me.Panel1.Controls.Add(Me.BtnHapus)
        Me.Panel1.Controls.Add(Me.BtnSimpan)
        Me.Panel1.Location = New System.Drawing.Point(12, 357)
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
        'FrmHari
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSkyBlue
        Me.ClientSize = New System.Drawing.Size(1183, 453)
        Me.ControlBox = False
        Me.Controls.Add(Me.InptDta)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.LbJudul)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "FrmHari"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmHari"
        Me.InptDta.ResumeLayout(False)
        Me.InptDta.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.DataGridHari, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents InptDta As GroupBox
    Friend WithEvents TxtNmHari As TextBox
    Friend WithEvents TxtKdHari As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Btncari As Button
    Friend WithEvents DataGridHari As DataGridView
    Friend WithEvents TxtCariHari As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents LbJudul As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents BtnKeluar As Button
    Friend WithEvents BtnTambah As Button
    Friend WithEvents BtnHapus As Button
    Friend WithEvents BtnSimpan As Button
End Class
