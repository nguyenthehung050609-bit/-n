Imports System.Data.SqlClient

Public Class NhanVien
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
    Private Sub NhanVien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        conn = New SqlConnection(connStr)
        LoadData()
        Label1.Image = ResizeImage(My.Resources.NhanVien_icon, 50, 50)
        Label1.ImageAlign = ContentAlignment.MiddleLeft
        Label1.TextAlign = ContentAlignment.MiddleRight
        Label1.Padding = New Padding(5, 0, 0, 0)
    End Sub
    ' 🔹 Hàm load dữ liệu nhân viên
    Private Sub LoadData()
        Try
            conn.Open()
            da = New SqlDataAdapter("SELECT * FROM NhanVien", conn)
            dt = New DataTable()
            da.Fill(dt)
            dgvNhanVien.DataSource = dt
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Lỗi load dữ liệu: " & ex.Message)
        End Try
    End Sub

    ' 🔹 Click vào dòng trong DataGridView → đưa dữ liệu lên TextBox
    Private Sub dgvNhanVien_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvNhanVien.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvNhanVien.Rows(e.RowIndex)
            txtMaNV.Text = row.Cells("MaNV").Value.ToString()
            txtTenNV.Text = row.Cells("TenNV").Value.ToString()
            txtSDT.Text = row.Cells("SDT").Value.ToString()
            txtChucVu.Text = row.Cells("ChucVu").Value.ToString()
        End If
    End Sub

    ' 🔹 Thêm nhân viên
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            conn.Open()
            Dim sql As String = "INSERT INTO NhanVien (TenNV, SDT, ChucVu) VALUES (@TenNV, @SDT, @ChucVu)"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text)
            cmd.Parameters.AddWithValue("@SDT", txtSDT.Text)
            cmd.Parameters.AddWithValue("@ChucVu", txtChucVu.Text)
            cmd.ExecuteNonQuery()
            conn.Close()
            LoadData()
            MessageBox.Show("✅ Thêm nhân viên thành công!")
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi thêm nhân viên: " & ex.Message)
        End Try
    End Sub

    ' 🔹 Sửa nhân viên
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            conn.Open()
            Dim sql As String = "UPDATE NhanVien SET TenNV=@TenNV, SDT=@SDT, ChucVu=@ChucVu WHERE MaNV=@MaNV"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text)
            cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text)
            cmd.Parameters.AddWithValue("@SDT", txtSDT.Text)
            cmd.Parameters.AddWithValue("@ChucVu", txtChucVu.Text)
            cmd.ExecuteNonQuery()
            conn.Close()
            LoadData()
            MessageBox.Show("✅ Sửa nhân viên thành công!")
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi sửa nhân viên: " & ex.Message)
        End Try
    End Sub

    ' 🔹 Xóa nhân viên
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If txtMaNV.Text = "" Then
            MessageBox.Show("⚠️ Vui lòng chọn nhân viên cần xóa!")
            Return
        End If

        Try
            conn.Open()
            Dim sql As String = "DELETE FROM NhanVien WHERE MaNV=@MaNV"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text)
            cmd.ExecuteNonQuery()
            conn.Close()
            LoadData()
            MessageBox.Show("✅ Xóa nhân viên thành công!")
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi xóa nhân viên: " & ex.Message)
        End Try
    End Sub

    ' 🔹 Thoát form
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub
End Class