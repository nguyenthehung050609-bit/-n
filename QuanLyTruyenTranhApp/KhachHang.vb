Imports System.Data.SqlClient

Public Class KhachHang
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

    ' 🔹 Load dữ liệu khi mở form
    Private Sub frmKhachHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        conn = New SqlConnection(connStr)
        LoadData()
        Label1.Image = ResizeImage(My.Resources.KhachHang_icon, 50, 50)
        Label1.ImageAlign = ContentAlignment.MiddleLeft
        Label1.TextAlign = ContentAlignment.MiddleRight
        Label1.Padding = New Padding(5, 0, 0, 0)
    End Sub

    ' 🔹 Hàm load dữ liệu khách hàng
    Private Sub LoadData()
        Try
            conn.Open()
            da = New SqlDataAdapter("SELECT * FROM KhachHang", conn)
            dt = New DataTable()
            da.Fill(dt)
            dgvKhachHang.DataSource = dt
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Lỗi load dữ liệu: " & ex.Message)
        End Try
    End Sub

    ' 🔹 Click vào dòng trong DataGridView → đưa dữ liệu lên TextBox
    Private Sub dgvKhachHang_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKhachHang.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvKhachHang.Rows(e.RowIndex)
            txtMaKH.Text = row.Cells("MaKH").Value.ToString()
            txtTenKH.Text = row.Cells("TenKH").Value.ToString()
            txtSDT.Text = row.Cells("SDT").Value.ToString()
            txtDiaChi.Text = row.Cells("DiaChi").Value.ToString()
        End If
    End Sub

    ' 🔹 Thêm khách hàng
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            conn.Open()
            Dim sql As String = "INSERT INTO KhachHang (TenKH, SDT, DiaChi) VALUES (@TenKH, @SDT, @DiaChi)"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@TenKH", txtTenKH.Text)
            cmd.Parameters.AddWithValue("@SDT", txtSDT.Text)
            cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)
            cmd.ExecuteNonQuery()
            conn.Close()
            LoadData()
            MessageBox.Show("✅ Thêm khách hàng thành công!")
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi thêm khách hàng: " & ex.Message)
        End Try
    End Sub

    ' 🔹 Sửa khách hàng
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            conn.Open()
            Dim sql As String = "UPDATE KhachHang SET TenKH=@TenKH, SDT=@SDT, DiaChi=@DiaChi WHERE MaKH=@MaKH"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text)
            cmd.Parameters.AddWithValue("@TenKH", txtTenKH.Text)
            cmd.Parameters.AddWithValue("@SDT", txtSDT.Text)
            cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)
            cmd.ExecuteNonQuery()
            conn.Close()
            LoadData()
            MessageBox.Show("✅ Sửa khách hàng thành công!")
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi sửa khách hàng: " & ex.Message)
        End Try
    End Sub

    ' 🔹 Xóa khách hàng
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If txtMaKH.Text = "" Then
            MessageBox.Show("⚠️ Vui lòng chọn khách hàng cần xóa!")
            Return
        End If

        Try
            conn.Open()
            Dim sql As String = "DELETE FROM KhachHang WHERE MaKH=@MaKH"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text)
            cmd.ExecuteNonQuery()
            conn.Close()
            LoadData()
            MessageBox.Show("✅ Xóa khách hàng thành công!")
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi xóa khách hàng: " & ex.Message)
        End Try
    End Sub

    ' 🔹 Thoát form
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub
End Class