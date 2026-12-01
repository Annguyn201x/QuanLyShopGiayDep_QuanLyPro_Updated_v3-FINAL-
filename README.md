# HỆ THỐNG QUẢN LÝ & ĐIỀU HÀNH SHOP GIÀY DÉP (MANAGER-CENTRIC)
## Đề Tài Số 10 - Ứng Dụng Windows Forms (.NET Framework 4.8 / C#)

### 1. Định hướng thiết kế dành cho Chủ shop / Người quản lý
Phiên bản này được tái cấu trúc toàn diện từ góc nhìn **Quản lý cửa hàng & Vận hành kho (POS + Inventory + Mini-CRM)** thay vì giao diện giỏ hàng của người mua:
- **Khởi động vào Trung tâm Điều hành (`UserControlDashboard`)**: Hiển thị ngay 4 chỉ số sống còn của chủ shop (*Doanh thu thực thu*, *Lợi nhuận gộp*, *Tổng tồn kho & Giá trị vốn*, *Cảnh báo mã hàng sắp hết cần nhập gấp*) cùng bảng ưu tiên nhập kho và nhật ký giao dịch.
- **Quản lý Kho & Định giá tập trung (`Form1` - Kho Sản Phẩm)**: Bảng quản lý chi tiết từng mã SKU hiển thị rõ *Giá nhập, Giá bán, % Giảm giá, Giá thực bán, Lãi gộp/đôi*, tích hợp nút **📦 Nhập Kho bổ sung** (có ghi nhận `LichSuKho`) và **🏷️ Giảm Giá Loạt** cho nhiều mã giày cùng lúc.
- **Nghiệp vụ Bán hàng & Cập nhật Hóa đơn đầy đủ (`UserControlOrders` & `FormOrderCreate`)**: Đáp ứng trọn vẹn 3 thao tác *Thêm – Cập nhật – Xóa* thông tin bán hàng; tra cứu nhanh khách hàng theo SĐT, hiển thị hạng VIP và lợi nhuận ước tính ngay trên phiếu bán; cho phép chuyển trạng thái *Đã thanh toán / Chờ xử lý / Đã hủy* để tự động hoàn/trừ tồn kho.
- **Mini-CRM Phân tích Khách hàng (`UserControlCustomers`)**: Tự động phân hạng (*👑 Khách VIP*, *⭐ Thân thiết*, *Khách thường*), thống kê tần suất mua, tổng chi tiêu, lần mua gần nhất và phân tích **Size hay đi / dòng giày ưa chuộng** của từng khách.
- **Cấu hình Chính sách Quản lý (`UserControlStoreSettings`)**: Chủ shop tự thiết lập *Ngưỡng cảnh báo tồn kho thấp*, *Mức chi tiêu lên hạng VIP* và *Quy tắc giảm giá tự động theo số lượng mua* (mốc 3, 5, 10 đôi).

### 2. Đối chiếu 8 yêu cầu của Đề tài số 10
1. **Thêm, cập nhật, xóa thông tin loại giày dép**: Tab *Thể Loại* (`UserControlCategories`).
2. **Thêm, cập nhật, xóa thông tin mã giày dép**: Tab *Sản Phẩm* (`Form1` + `FormProductEdit`), bổ sung Nhập kho & Giảm giá hàng loạt.
3. **Thêm, cập nhật, xóa thông tin bán hàng**: Tab *Đơn Hàng* (`UserControlOrders` + `FormOrderCreate`), hỗ trợ Cập nhật trạng thái/chiết khấu, Hoàn kho khi hủy, Xóa đơn và Xuất hóa đơn Excel/HTML.
4. **Liệt kê danh mục mã giày dép theo từng thể loại**: Tab *Thể Loại*, bộ lọc ở tab *Sản Phẩm* và tab *Báo Cáo*.
5. **Liệt kê danh mục mã giày dép theo giá bán, tỉ lệ giảm giá**: Tab *Báo Cáo* (`UserControlReports`) và hộp thoại *Lọc Chi Tiết*.
6. **Xem danh sách những khách hàng đã mua hàng**: Tab *Khách Hàng* (`UserControlCustomers`) kèm phân hạng VIP và tổng chi tiêu.
7. **Xem danh sách những mặt hàng một khách hàng đã mua**: Bảng chi tiết bên dưới khi chọn khách hàng tại tab *Khách Hàng* + nút phân tích Size/gu mua sắm.
8. **Tìm thông tin dựa trên: mã, giá, thông tin giảm giá, số lượng tồn, size**: Hộp thoại *Lọc Chi Tiết* (`FormAdvancedFilter`).
