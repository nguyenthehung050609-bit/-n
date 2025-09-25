Imports System.Data.SqlClient
Imports System.Reflection.Emit

Public Class DoanhThu
    Dim connStr As String = "Data Source=ZU-BEO-NE;Initial Catalog=QuanLyTruyenTranh;Integrated Security=True"
    Dim conn As SqlConnection
    Dim da As SqlDataAdapter
    Dim dt As DataTable
    Private Function ResizeImage(img As Image, w As Integer, h As Integer) As Image
        Dim bmp As New Bitmap(w, h)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.DrawImage(img, 0, 0, w, h)
        End Using
        Return bmp
    End Function
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        conn = New SqlConnection(connStr)
        LoadDoanhThuNgay()
        Label1.Image = ResizeImage(My.Resources.DoanhThu_icon, 50, 50)
        Label1.ImageAlign = ContentAlignment.MiddleLeft
        Label1.TextAlign = ContentAlignment.MiddleRight
        Label1.Padding = New Padding(5, 0, 0, 0)
    End Sub
    ' 🔹 Thống kê doanh thu theo ngày
    Private Sub LoadDoanhThuNgay()
        Try
            conn.Open()
            da = New SqlDataAdapter("SELECT * FROM vw_DoanhThuNgay", conn)
            dt = New DataTable()
            da.Fill(dt)
            dgvDoanhThu.DataSource = dt
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Lỗi load doanh thu ngày: " & ex.Message)
        End Try
    End Sub

    ' 🔹 Thống kê doanh thu theo tháng
    Private Sub LoadDoanhThuThang()
        Try
            conn.Open()
            da = New SqlDataAdapter("SELECT * FROM vw_DoanhThuThang", conn)
            dt = New DataTable()
            da.Fill(dt)
            dgvDoanhThu.DataSource = dt
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Lỗi load doanh thu tháng: " & ex.Message)
        End Try
    End Sub

    ' 🔹 Nút xem doanh thu ngày
    Private Sub btnNgay_Click(sender As Object, e As EventArgs) Handles btnNgay.Click
        LoadDoanhThuNgay()
    End Sub

    ' 🔹 Nút xem doanh thu tháng
    Private Sub btnThang_Click(sender As Object, e As EventArgs) Handles btnThang.Click
        LoadDoanhThuThang()
    End Sub

    ' 🔹 Thoát form
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub
End Class