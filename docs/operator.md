[Trang chính](../README.md) · [Kiểm tra tại trạm](validation.md)

# Hướng dẫn OP · v1.4 RC2

Áp dụng trên máy thử đã được ME cài RC2. Mở **ScrewUI_Guard.exe** và xác nhận đúng trạm, đúng sản phẩm trước khi quét.

| Màn hình | Ý nghĩa | OP cần làm |
|---|---|---|
| Chờ quét SN | Chưa có chu trình được phép chạy | Quét mã trên sản phẩm. Nếu máy vẫn chạy khi chưa quét, dừng sử dụng và báo ME. |
| **OK** màu xanh dương | Một vít đạt | Tiếp tục theo thứ tự trên màn hình. Chưa xác nhận sản phẩm hoàn tất. |
| **PASS** màu xanh lá | Toàn bộ sản phẩm đạt theo kết quả của chương trình | Chuyển sản phẩm theo hướng dẫn công đoạn. |
| **NG** hoặc **UN** | Chưa có kết quả đạt cho lần siết | Giữ sản phẩm tại trạm và xử lý theo hướng dẫn bất thường của line. |

## Khi MES báo sai trạm

1. Dừng thao tác. Đọc **Next station / Trạm cần đến** và **Current station / Trạm hiện tại** nếu MES trả về hai trường này.
2. Báo người phụ trách kiểm tra SN và lộ trình trên MES. Người được phân quyền nhập mật khẩu cấu hình để đóng cảnh báo.
3. Đưa sản phẩm đến đúng trạm theo kết quả kiểm tra. Quét lại SN khi đủ điều kiện.

**Nhập đúng mật khẩu chỉ đóng cảnh báo.** Thao tác này không chuyển trạm trên MES và không cho phép chạy lại SN vừa bị từ chối. Nếu thông báo cho biết lỗi kết nối, báo ME hoặc IT kiểm tra kết nối trước khi quét lại.
