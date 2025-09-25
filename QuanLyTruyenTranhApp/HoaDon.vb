Imports System.Data.SqlClient

Public Class HoaDon
    ' Chuỗi kết nối
    Dim connStr As String = "Data Source=ZU-BEO-NE;Initial Catalog=QuanLyTruyenTranh;Integrated Security=True"
    Dim conn As New SqlConnection(connStr)
    Private Function ResizeImage(img As Image, w As Integer, h As Integer) As Image
        Dim bmp As New Bitmap(w, h)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.DrawImage(img, 0, 0, w, h)
        End Using
        Return bmp
    End Function
    Private Sub HoaDon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        Label1.Image = ResizeImage(My.Resources.HoaDon_icon, 50, 50)
        Label1.ImageAlign = ContentAlignment.MiddleLeft
        Label1.TextAlign = ContentAlignment.MiddleRight
        Label1.Padding = New Padding(5, 0, 0, 0)
    End Sub

    ' Load dữ liệu lên DataGridView
    Private Sub LoadData()
        Try
            Dim sql As String = "SELECT HD.MaHD, HD.NgayLap, KH.TenKH, T.TenTruyen, HD.SoLuong, T.GiaBan, HD.TongTien " &
                                "FROM HoaDon HD " &
                                "INNER JOIN KhachHang KH ON HD.MaKH = KH.MaKH " &
                                "INNER JOIN Truyen T ON HD.MaTruyen = T.MaTruyen"
            Dim da As New SqlDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvHoaDon.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi LoadData: " & ex.Message)
        End Try
    End Sub

    ' Load ComboBox Khách hàng và Truyện
    Private Sub LoadComboBox()
        Try
            ' Khách hàng
            Dim dtKH As New DataTable()
            Dim sqlKH As String = "SELECT MaKH, TenKH FROM KhachHang"
            Dim daKH As New SqlDataAdapter(sqlKH, conn)
            daKH.Fill(dtKH)
            cboKhachHang.DataSource = dtKH
            cboKhachHang.DisplayMember = "TenKH"
            cboKhachHang.ValueMember = "MaKH"

            ' Truyện
            Dim dtTr As New DataTable()
            Dim sqlTr As String = "SELECT MaTruyen, TenTruyen, GiaBan FROM Truyen"
            Dim daTr As New SqlDataAdapter(sqlTr, conn)
            daTr.Fill(dtTr)
            cboTruyen.DataSource = dtTr
            cboTruyen.DisplayMember = "TenTruyen"
            cboTruyen.ValueMember = "MaTruyen"
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi LoadComboBox: " & ex.Message)
        End Try
    End Sub

    ' Tính tổng tiền
    Private Sub CalculateTotal()
        If cboTruyen.SelectedValue Is Nothing OrElse String.IsNullOrEmpty(txtSoLuong.Text) Then
            txtTongTien.Text = ""
            Return
        End If

        Dim gia As Decimal = CDec(CType(cboTruyen.SelectedItem, DataRowView)("GiaBan"))
        Dim sl As Integer = 0
        If Integer.TryParse(txtSoLuong.Text, sl) Then
            txtTongTien.Text = (gia * sl).ToString("N0")
        Else
            txtTongTien.Text = ""
        End If
    End Sub

    ' Load Form
    Private Sub frmHoaDon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtMaHD.ReadOnly = True
        txtTongTien.ReadOnly = True
        LoadComboBox()
        LoadData()
    End Sub

    ' Nút Thêm
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        If cboKhachHang.SelectedValue Is Nothing Or cboTruyen.SelectedValue Is Nothing OrElse String.IsNullOrEmpty(txtSoLuong.Text) Then
            MessageBox.Show("⚠️ Vui lòng nhập đầy đủ thông tin!")
            Return
        End If

        Try
            Dim sql As String = "INSERT INTO HoaDon (NgayLap, MaKH, MaTruyen, SoLuong, TongTien) " &
                                "VALUES (@NgayLap, @MaKH, @MaTruyen, @SoLuong, @TongTien)"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@NgayLap", dtpNgayLap.Value.Date)
                cmd.Parameters.AddWithValue("@MaKH", cboKhachHang.SelectedValue)
                cmd.Parameters.AddWithValue("@MaTruyen", cboTruyen.SelectedValue)
                cmd.Parameters.AddWithValue("@SoLuong", Integer.Parse(txtSoLuong.Text))
                cmd.Parameters.AddWithValue("@TongTien", Decimal.Parse(txtTongTien.Text.Replace(",", "")))

                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using

            MessageBox.Show("✅ Thêm hóa đơn thành công!")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi thêm hóa đơn: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' Nút Sửa
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If String.IsNullOrEmpty(txtMaHD.Text) Then
            MessageBox.Show("⚠️ Vui lòng chọn hóa đơn cần sửa!")
            Return
        End If

        Try
            Dim sql As String = "UPDATE HoaDon SET NgayLap=@NgayLap, MaKH=@MaKH, MaTruyen=@MaTruyen, SoLuong=@SoLuong, TongTien=@TongTien " &
                                "WHERE MaHD=@MaHD"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@NgayLap", dtpNgayLap.Value.Date)
                cmd.Parameters.AddWithValue("@MaKH", cboKhachHang.SelectedValue)
                cmd.Parameters.AddWithValue("@MaTruyen", cboTruyen.SelectedValue)
                cmd.Parameters.AddWithValue("@SoLuong", Integer.Parse(txtSoLuong.Text))
                cmd.Parameters.AddWithValue("@TongTien", Decimal.Parse(txtTongTien.Text.Replace(",", "")))
                cmd.Parameters.AddWithValue("@MaHD", Integer.Parse(txtMaHD.Text))

                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using

            MessageBox.Show("✅ Cập nhật hóa đơn thành công!")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi sửa hóa đơn: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' Nút Xóa
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If String.IsNullOrEmpty(txtMaHD.Text) Then
            MessageBox.Show("⚠️ Vui lòng chọn hóa đơn cần xóa!")
            Return
        End If

        If MessageBox.Show("Bạn có chắc muốn xóa hóa đơn này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Try
            Dim sql As String = "DELETE FROM HoaDon WHERE MaHD=@MaHD"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MaHD", Integer.Parse(txtMaHD.Text))
                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using

            MessageBox.Show("✅ Xóa hóa đơn thành công!")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("❌ Lỗi xóa hóa đơn: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    ' Khi click DataGridView
    Private Sub dgvHoaDon_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHoaDon.CellClick
        If e.RowIndex >= 0 Then
            Dim row = dgvHoaDon.Rows(e.RowIndex)
            txtMaHD.Text = row.Cells("MaHD").Value.ToString()
            dtpNgayLap.Value = CDate(row.Cells("NgayLap").Value)
            cboKhachHang.SelectedIndex = cboKhachHang.FindString(row.Cells("TenKH").Value.ToString())
            cboTruyen.SelectedIndex = cboTruyen.FindString(row.Cells("TenTruyen").Value.ToString())
            txtSoLuong.Text = row.Cells("SoLuong").Value.ToString()
            txtTongTien.Text = row.Cells("TongTien").Value.ToString()
        End If
    End Sub

    ' Khi thay đổi số lượng hoặc chọn truyện → tính tổng tiền
    Private Sub txtSoLuong_TextChanged(sender As Object, e As EventArgs) Handles txtSoLuong.TextChanged
        CalculateTotal()
    End Sub

    Private Sub cboTruyen_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTruyen.SelectedIndexChanged
        CalculateTotal()
    End Sub

    ' Nút Thoát
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub
End Class