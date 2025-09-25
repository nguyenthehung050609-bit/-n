<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DoanhThu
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
        Me.btnNgay = New System.Windows.Forms.Button()
        Me.btnThang = New System.Windows.Forms.Button()
        Me.btnThoat = New System.Windows.Forms.Button()
        Me.dgvDoanhThu = New System.Windows.Forms.DataGridView()
        CType(Me.dgvDoanhThu, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 25.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(217, 31)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(462, 51)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "     Quản Lý Doanh Thu"
        '
        'btnNgay
        '
        Me.btnNgay.BackColor = System.Drawing.Color.SkyBlue
        Me.btnNgay.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNgay.Location = New System.Drawing.Point(23, 123)
        Me.btnNgay.Name = "btnNgay"
        Me.btnNgay.Size = New System.Drawing.Size(343, 78)
        Me.btnNgay.TabIndex = 1
        Me.btnNgay.Text = "Doanh Thu Theo Ngày"
        Me.btnNgay.UseVisualStyleBackColor = False
        '
        'btnThang
        '
        Me.btnThang.BackColor = System.Drawing.Color.SkyBlue
        Me.btnThang.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThang.Location = New System.Drawing.Point(402, 123)
        Me.btnThang.Name = "btnThang"
        Me.btnThang.Size = New System.Drawing.Size(348, 78)
        Me.btnThang.TabIndex = 2
        Me.btnThang.Text = "Doanh Thu Theo Tháng"
        Me.btnThang.UseVisualStyleBackColor = False
        '
        'btnThoat
        '
        Me.btnThoat.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnThoat.Font = New System.Drawing.Font("Microsoft Sans Serif", 19.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThoat.Location = New System.Drawing.Point(248, 233)
        Me.btnThoat.Name = "btnThoat"
        Me.btnThoat.Size = New System.Drawing.Size(315, 78)
        Me.btnThoat.TabIndex = 3
        Me.btnThoat.Text = "Thoát"
        Me.btnThoat.UseVisualStyleBackColor = False
        '
        'dgvDoanhThu
        '
        Me.dgvDoanhThu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDoanhThu.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.dgvDoanhThu.Location = New System.Drawing.Point(0, 337)
        Me.dgvDoanhThu.Name = "dgvDoanhThu"
        Me.dgvDoanhThu.RowHeadersWidth = 51
        Me.dgvDoanhThu.RowTemplate.Height = 24
        Me.dgvDoanhThu.Size = New System.Drawing.Size(800, 150)
        Me.dgvDoanhThu.TabIndex = 4
        '
        'DoanhThu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.QuanLyTruyenTranhApp.My.Resources.Resources.NenDoanhThu_icon
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(800, 487)
        Me.Controls.Add(Me.dgvDoanhThu)
        Me.Controls.Add(Me.btnThoat)
        Me.Controls.Add(Me.btnThang)
        Me.Controls.Add(Me.btnNgay)
        Me.Controls.Add(Me.Label1)
        Me.Name = "DoanhThu"
        Me.Text = "Form1"
        CType(Me.dgvDoanhThu, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnNgay As Button
    Friend WithEvents btnThang As Button
    Friend WithEvents btnThoat As Button
    Friend WithEvents dgvDoanhThu As DataGridView
End Class
