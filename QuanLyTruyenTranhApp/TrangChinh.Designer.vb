<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class TrangChinh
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
        Me.btnTruyen = New System.Windows.Forms.Button()
        Me.btnKhachHang = New System.Windows.Forms.Button()
        Me.btnHoaDon = New System.Windows.Forms.Button()
        Me.btnNhanVien = New System.Windows.Forms.Button()
        Me.btnDoanhThu = New System.Windows.Forms.Button()
        Me.btnThoat = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(313, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(275, 91)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "MENU"
        '
        'btnTruyen
        '
        Me.btnTruyen.BackColor = System.Drawing.Color.Aqua
        Me.btnTruyen.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTruyen.Location = New System.Drawing.Point(39, 174)
        Me.btnTruyen.Name = "btnTruyen"
        Me.btnTruyen.Size = New System.Drawing.Size(362, 70)
        Me.btnTruyen.TabIndex = 1
        Me.btnTruyen.Text = "Quản Lý Truyện"
        Me.btnTruyen.UseVisualStyleBackColor = False
        '
        'btnKhachHang
        '
        Me.btnKhachHang.BackColor = System.Drawing.Color.Aqua
        Me.btnKhachHang.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnKhachHang.Location = New System.Drawing.Point(39, 291)
        Me.btnKhachHang.Name = "btnKhachHang"
        Me.btnKhachHang.Size = New System.Drawing.Size(362, 70)
        Me.btnKhachHang.TabIndex = 2
        Me.btnKhachHang.Text = "Quản Lý Khách Hàng"
        Me.btnKhachHang.UseVisualStyleBackColor = False
        '
        'btnHoaDon
        '
        Me.btnHoaDon.BackColor = System.Drawing.Color.Aqua
        Me.btnHoaDon.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHoaDon.Location = New System.Drawing.Point(39, 404)
        Me.btnHoaDon.Name = "btnHoaDon"
        Me.btnHoaDon.Size = New System.Drawing.Size(362, 70)
        Me.btnHoaDon.TabIndex = 3
        Me.btnHoaDon.Text = "Quản Lý Hóa Đơn"
        Me.btnHoaDon.UseVisualStyleBackColor = False
        '
        'btnNhanVien
        '
        Me.btnNhanVien.BackColor = System.Drawing.Color.Aqua
        Me.btnNhanVien.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNhanVien.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnNhanVien.Location = New System.Drawing.Point(475, 173)
        Me.btnNhanVien.Name = "btnNhanVien"
        Me.btnNhanVien.Size = New System.Drawing.Size(357, 70)
        Me.btnNhanVien.TabIndex = 4
        Me.btnNhanVien.Text = "Quản Lý Nhân Viên"
        Me.btnNhanVien.UseVisualStyleBackColor = False
        '
        'btnDoanhThu
        '
        Me.btnDoanhThu.BackColor = System.Drawing.Color.Aqua
        Me.btnDoanhThu.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDoanhThu.Location = New System.Drawing.Point(475, 291)
        Me.btnDoanhThu.Name = "btnDoanhThu"
        Me.btnDoanhThu.Size = New System.Drawing.Size(357, 70)
        Me.btnDoanhThu.TabIndex = 5
        Me.btnDoanhThu.Text = "Quản Lý Doanh Thu"
        Me.btnDoanhThu.UseVisualStyleBackColor = False
        '
        'btnThoat
        '
        Me.btnThoat.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnThoat.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThoat.Location = New System.Drawing.Point(475, 404)
        Me.btnThoat.Name = "btnThoat"
        Me.btnThoat.Size = New System.Drawing.Size(357, 70)
        Me.btnThoat.TabIndex = 6
        Me.btnThoat.Text = "Thoát"
        Me.btnThoat.UseVisualStyleBackColor = False
        '
        'TrangChinh
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(890, 498)
        Me.Controls.Add(Me.btnThoat)
        Me.Controls.Add(Me.btnDoanhThu)
        Me.Controls.Add(Me.btnNhanVien)
        Me.Controls.Add(Me.btnHoaDon)
        Me.Controls.Add(Me.btnKhachHang)
        Me.Controls.Add(Me.btnTruyen)
        Me.Controls.Add(Me.Label1)
        Me.Name = "TrangChinh"
        Me.Text = "TrangChinh"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnTruyen As Button
    Friend WithEvents btnKhachHang As Button
    Friend WithEvents btnHoaDon As Button
    Friend WithEvents btnNhanVien As Button
    Friend WithEvents btnDoanhThu As Button
    Friend WithEvents btnThoat As Button
End Class
