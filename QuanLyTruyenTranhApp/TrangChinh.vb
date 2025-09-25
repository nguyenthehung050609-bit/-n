Public Class TrangChinh
    Private Function ResizeImage(img As Image, w As Integer, h As Integer) As Image
        Dim bmp As New Bitmap(w, h)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.DrawImage(img, 0, 0, w, h)
        End Using
        Return bmp
    End Function
    Private Sub TrangChinh_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Icon cho các nút
        btnTruyen.Image = ResizeImage(My.Resources.Truyen_icon, 32, 32)
        btnTruyen.ImageAlign = ContentAlignment.MiddleLeft
        btnTruyen.TextAlign = ContentAlignment.MiddleRight
        btnTruyen.TextImageRelation = TextImageRelation.ImageBeforeText

        btnKhachHang.Image = ResizeImage(My.Resources.KhachHang_icon, 32, 32)
        btnKhachHang.ImageAlign = ContentAlignment.MiddleLeft
        btnKhachHang.TextAlign = ContentAlignment.MiddleRight
        btnKhachHang.TextImageRelation = TextImageRelation.ImageBeforeText

        btnHoaDon.Image = ResizeImage(My.Resources.HoaDon_icon, 32, 32)
        btnHoaDon.ImageAlign = ContentAlignment.MiddleLeft
        btnHoaDon.TextAlign = ContentAlignment.MiddleRight
        btnHoaDon.TextImageRelation = TextImageRelation.ImageBeforeText

        btnNhanVien.Image = ResizeImage(My.Resources.NhanVien_icon, 32, 32)
        btnNhanVien.ImageAlign = ContentAlignment.MiddleLeft
        btnNhanVien.TextAlign = ContentAlignment.MiddleRight
        btnNhanVien.TextImageRelation = TextImageRelation.ImageBeforeText

        btnDoanhThu.Image = ResizeImage(My.Resources.DoanhThu_icon, 32, 32)
        btnDoanhThu.ImageAlign = ContentAlignment.MiddleLeft
        btnDoanhThu.TextAlign = ContentAlignment.MiddleRight
        btnDoanhThu.TextImageRelation = TextImageRelation.ImageBeforeText

        btnThoat.Image = ResizeImage(My.Resources.Thoat_icon, 32, 32)
        btnThoat.ImageAlign = ContentAlignment.MiddleLeft
        btnThoat.TextAlign = ContentAlignment.MiddleRight
        btnThoat.TextImageRelation = TextImageRelation.ImageBeforeText
    End Sub

    ' Khi nhấn nút Quản lý Truyện
    Private Sub btnTruyen_Click(sender As Object, e As EventArgs) Handles btnTruyen.Click
        Dim f As New Truyen() ' form quản lý truyện
        f.ShowDialog() ' mở dạng modal
    End Sub

    ' Khi nhấn nút Quản lý Khách Hàng
    Private Sub btnKhachHang_Click(sender As Object, e As EventArgs) Handles btnKhachHang.Click
        Dim f As New KhachHang() ' form quản lý khách hàng
        f.ShowDialog()
    End Sub

    ' Khi nhấn nút Quản lý Hóa Đơn
    Private Sub btnHoaDon_Click(sender As Object, e As EventArgs) Handles btnHoaDon.Click
        Dim f As New HoaDon() ' form quản lý hóa đơn
        f.ShowDialog()
    End Sub
    ' Khi nhấn nút Quản Lý Nhân Viên
    Private Sub btnNhanVien_Click(sender As Object, e As EventArgs) Handles btnNhanVien.Click
        Dim f As New NhanVien() ' form quản lý nhân viên
        f.ShowDialog()
    End Sub
    ' Khi nhấn nút Quản Lý Doanh Thu
    Private Sub btnDoanhThu_Click(sender As Object, e As EventArgs) Handles btnDoanhThu.Click
        Dim f As New DoanhThu() ' form quản lý doanh thu
        f.ShowDialog()
    End Sub
    ' Khi nhấn nút Thoát
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close() ' đóng form menu
    End Sub

    Private Sub btnThoat_Click_1(sender As Object, e As EventArgs) Handles btnThoat.Click

    End Sub
End Class