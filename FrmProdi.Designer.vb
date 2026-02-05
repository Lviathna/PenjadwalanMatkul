<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProdi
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
        Me.TxtNmProdi = New System.Windows.Forms.TextBox()
        Me.TxtKdProdi = New System.Windows.Forms.TextBox()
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
        Me.DataGridProdi = New System.Windows.Forms.DataGridView()
        Me.TxtCariProdi = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.InptDta.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.DataGridProdi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'InptDta
        '
        Me.InptDta.BackColor = System.Drawing.Color.LightSkyBlue
        Me.InptDta.Controls.Add(Me.TxtNmProdi)
        Me.InptDta.Controls.Add(Me.TxtKdProdi)
        Me.InptDta.Controls.Add(Me.Label3)
        Me.InptDta.Controls.Add(Me.Label2)
        Me.InptDta.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.InptDta.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.InptDta.Location = New System.Drawing.Point(4, 68)
        Me.InptDta.Name = "InptDta"
        Me.InptDta.Size = New System.Drawing.Size(549, 276)
        Me.InptDta.TabIndex = 5
        Me.InptDta.TabStop = False
        Me.InptDta.Text = "INPUT DATA"
        '
        'TxtNmProdi
        '
        Me.TxtNmProdi.Location = New System.Drawing.Point(151, 101)
        Me.TxtNmProdi.Name = "TxtNmProdi"
        Me.TxtNmProdi.Size = New System.Drawing.Size(327, 27)
        Me.TxtNmProdi.TabIndex = 3
        '
        'TxtKdProdi
        '
        Me.TxtKdProdi.Location = New System.Drawing.Point(151, 58)
        Me.TxtKdProdi.Name = "TxtKdProdi"
        Me.TxtKdProdi.Size = New System.Drawing.Size(95, 27)
        Me.TxtKdProdi.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(37, 96)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(120, 31)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Nama Prodi"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(37, 52)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(147, 32)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Kode Prodi"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LbJudul
        '
        Me.LbJudul.BackColor = System.Drawing.Color.RoyalBlue
        Me.LbJudul.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbJudul.ForeColor = System.Drawing.SystemColors.Control
        Me.LbJudul.Location = New System.Drawing.Point(-12, 5)
        Me.LbJudul.Name = "LbJudul"
        Me.LbJudul.Size = New System.Drawing.Size(553, 53)
        Me.LbJudul.TabIndex = 4
        Me.LbJudul.Text = "Tambah Prodi"
        Me.LbJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightSkyBlue
        Me.Panel1.Controls.Add(Me.BtnKeluar)
        Me.Panel1.Controls.Add(Me.BtnTambah)
        Me.Panel1.Controls.Add(Me.BtnHapus)
        Me.Panel1.Controls.Add(Me.BtnSimpan)
        Me.Panel1.Location = New System.Drawing.Point(1, 344)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(549, 76)
        Me.Panel1.TabIndex = 6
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
        Me.GroupBox1.Controls.Add(Me.DataGridProdi)
        Me.GroupBox1.Controls.Add(Me.TxtCariProdi)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(547, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(597, 426)
        Me.GroupBox1.TabIndex = 7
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
        'DataGridProdi
        '
        Me.DataGridProdi.AllowUserToAddRows = False
        Me.DataGridProdi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridProdi.Location = New System.Drawing.Point(25, 68)
        Me.DataGridProdi.Name = "DataGridProdi"
        Me.DataGridProdi.RowHeadersWidth = 51
        Me.DataGridProdi.RowTemplate.Height = 24
        Me.DataGridProdi.Size = New System.Drawing.Size(545, 345)
        Me.DataGridProdi.TabIndex = 4
        '
        'TxtCariProdi
        '
        Me.TxtCariProdi.Location = New System.Drawing.Point(129, 30)
        Me.TxtCariProdi.Name = "TxtCariProdi"
        Me.TxtCariProdi.Size = New System.Drawing.Size(196, 27)
        Me.TxtCariProdi.TabIndex = 3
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
        'FrmProdi
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSkyBlue
        Me.ClientSize = New System.Drawing.Size(1144, 425)
        Me.ControlBox = False
        Me.Controls.Add(Me.InptDta)
        Me.Controls.Add(Me.LbJudul)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "FrmProdi"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmProdi"
        Me.InptDta.ResumeLayout(False)
        Me.InptDta.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.DataGridProdi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents InptDta As GroupBox
    Friend WithEvents TxtNmProdi As TextBox
    Friend WithEvents TxtKdProdi As TextBox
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
    Friend WithEvents DataGridProdi As DataGridView
    Friend WithEvents TxtCariProdi As TextBox
    Friend WithEvents Label4 As Label
End Class
