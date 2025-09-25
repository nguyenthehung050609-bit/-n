Imports System.Data
Imports System.Data.SqlClient

Public Class Truyen
    Dim connStr As String = "Data Source=ZU-BEO-NE;Initial Catalog=QuanLyTruyenTranh;Integrated Security=True"
    Dim bs As New BindingSource()
    Private Function ResizeImage(img As Image, w As Integer, h As Integer) As Image
        Dim bmp As New Bitmap(w, h)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.DrawImage(img, 0, 0, w, h)
        End Using
        Return bmp
    End Function
    Private Sub Truyen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        Label7.Image = ResizeImage(My.Resources.Truyen_icon, 50, 50)
        Label7.ImageAlign = ContentAlignment.MiddleLeft
        Label7.TextAlign = ContentAlignment.MiddleRight
        Label7.Padding = New Padding(5, 0, 0, 0)
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        FormatDataGridView()
    End Sub

    ' Hàm load dữ liệu và bind vào dgv
    Private Sub LoadData()
        Dim dt As New DataTable()
        Using con As New SqlConnection(connStr)
            Using da As New SqlDataAdapter("SELECT MaTruyen, TenTruyen, TheLoai, TacGia, GiaBan, SoLuong FROM Truyen", con)
                da.Fill(dt)
            End Using
        End Using

        bs.DataSource = dt
        dgvTruyen.DataSource = bs
    End Sub

    ' Format giao diện DataGridView (header, ẩn cột, kiểu dữ liệu, màu xen kẽ...)
    Private Sub FormatDataGridView()
        With dgvTruyen
            .ReadOnly = True
            .AllowUserToAddRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            If .Columns.Contains("MaTruyen") Then
                .Columns("MaTruyen").HeaderText = "Mã"
                .Columns("MaTruyen").Visible = True  ' ẩn ID nếu muốn
            End If
            If .Columns.Contains("TenTruyen") Then .Columns("TenTruyen").HeaderText = "Tên truyện"
            If .Columns.Contains("TheLoai") Then .Columns("TheLoai").HeaderText = "Thể loại"
            If .Columns.Contains("TacGia") Then .Columns("TacGia").HeaderText = "Tác giả"
            If .Columns.Contains("GiaBan") Then
                .Columns("GiaBan").HeaderText = "Giá bán"
                .Columns("GiaBan").DefaultCellStyle.Format = "N0" ' hoặc "C0" nếu muốn currency
                .Columns("GiaBan").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If
            If .Columns.Contains("SoLuong") Then
                .Columns("SoLuong").HeaderText = "Số lượng"
                .Columns("SoLuong").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End If

            ' Xen kẽ màu nền (tuỳ chọn)
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255)
            .RowTemplate.Height = 28
        End With
    End Sub

    ' Khi click 1 dòng, đưa dữ liệu lên textbox
    Private Sub dgvTruyen_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTruyen.CellClick
        If dgvTruyen.CurrentRow Is Nothing Then Return
        Try
            txtMaTruyen.Text = dgvTruyen.CurrentRow.Cells("MaTruyen").Value.ToString()
            txtTenTruyen.Text = dgvTruyen.CurrentRow.Cells("TenTruyen").Value.ToString()
            txtTheLoai.Text = dgvTruyen.CurrentRow.Cells("TheLoai").Value.ToString()
            txtTacGia.Text = dgvTruyen.CurrentRow.Cells("TacGia").Value.ToString()
            txtGiaBan.Text = dgvTruyen.CurrentRow.Cells("GiaBan").Value.ToString()
            txtSoLuong.Text = dgvTruyen.CurrentRow.Cells("SoLuong").Value.ToString()
        Catch ex As Exception
            ' trường hợp ô null
        End Try
    End Sub

    ' Nút Thêm  — lưu ý: không chèn MaTruyen vì là IDENTITY
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        ' Validate cơ bản
        If String.IsNullOrWhiteSpace(txtTenTruyen.Text) Then
            MessageBox.Show("Nhập tên truyện")
            Return
        End If

        Dim sql As String = "INSERT INTO Truyen (TenTruyen, TheLoai, TacGia, GiaBan, SoLuong) VALUES (@ten,@loai,@tg,@gia,@sl)"
        Using con As New SqlConnection(connStr)
            Using cmd As New SqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@ten", txtTenTruyen.Text)
                cmd.Parameters.AddWithValue("@loai", txtTheLoai.Text)
                cmd.Parameters.AddWithValue("@tg", txtTacGia.Text)
                cmd.Parameters.AddWithValue("@gia", If(String.IsNullOrWhiteSpace(txtGiaBan.Text), 0D, Decimal.Parse(txtGiaBan.Text)))
                cmd.Parameters.AddWithValue("@sl", If(String.IsNullOrWhiteSpace(txtSoLuong.Text), 0, Integer.Parse(txtSoLuong.Text)))
                con.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using

        LoadData()
        MessageBox.Show("Thêm thành công!")
    End Sub

    ' Nút Sửa 
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If String.IsNullOrWhiteSpace(txtMaTruyen.Text) Then
            MessageBox.Show("Chọn truyện cần sửa")
            Return
        End If

        Dim sql As String = "UPDATE Truyen SET TenTruyen=@ten, TheLoai=@loai, TacGia=@tg, GiaBan=@gia, SoLuong=@sl WHERE MaTruyen=@ma"
        Using con As New SqlConnection(connStr)
            Using cmd As New SqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@ten", txtTenTruyen.Text)
                cmd.Parameters.AddWithValue("@loai", txtTheLoai.Text)
                cmd.Parameters.AddWithValue("@tg", txtTacGia.Text)
                cmd.Parameters.AddWithValue("@gia", If(String.IsNullOrWhiteSpace(txtGiaBan.Text), 0D, Decimal.Parse(txtGiaBan.Text)))
                cmd.Parameters.AddWithValue("@sl", If(String.IsNullOrWhiteSpace(txtSoLuong.Text), 0, Integer.Parse(txtSoLuong.Text)))
                cmd.Parameters.AddWithValue("@ma", Integer.Parse(txtMaTruyen.Text))
                con.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using

        LoadData()
        MessageBox.Show("Sửa thành công!")
    End Sub

    ' Nút Xóa 
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If String.IsNullOrWhiteSpace(txtMaTruyen.Text) Then
            MessageBox.Show("Chọn truyện cần xóa")
            Return
        End If

        If MessageBox.Show("Bạn chắc muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo) <> DialogResult.Yes Then
            Return
        End If

        Dim sql As String = "DELETE FROM Truyen WHERE MaTruyen=@ma"
        Using con As New SqlConnection(connStr)
            Using cmd As New SqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@ma", Integer.Parse(txtMaTruyen.Text))
                con.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using

        LoadData()
        MessageBox.Show("Xóa thành công!")
    End Sub

    ' Nút Tải lại
    Private Sub btnTaiLai_Click(sender As Object, e As EventArgs) Handles btnTaiLai.Click
        LoadData()
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub txtTheLoai_TextChanged(sender As Object, e As EventArgs) Handles txtTheLoai.TextChanged

    End Sub

    Private Sub dgvTruyen_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTruyen.CellContentClick

    End Sub
    ' 🔹 Thoát form
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click

    End Sub
End Class
