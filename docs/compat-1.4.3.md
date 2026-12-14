# ScrewGuard 1.4.3 cho ML2

Nhánh này chỉ cập nhật mã nguồn và kiểm thử. Các binary trong Git vẫn là bản cũ. Khi đóng gói, giữ nguyên ScrewUI_Guard.exe, ScrewUI.exe và hai tệp .config của v1.3. Biên dịch riêng dự án ScrewGuard với thư viện gốc, thay ScrewGuard.dll. Dùng phiên bản assembly 1.3.0.0 để tương thích. Không sử dụng tệp .bin.

- Mở ScrewUI_Guard.exe từ thư mục giải nén mới.
- Hộp thoại gốc của hãng giữ nguyên. Khi quét tại Home có đăng nhập MES nhưng chu trình không khởi chạy, ScrewGuard yêu cầu mật khẩu sau thông báo của hãng. Quy tắc này có thể bao gồm cả lỗi kết nối.
- Kiểm tra OK xanh dương, PASS xanh lá và xác nhận phải quét lại sau lỗi.
- Kiểm tra khóa khi máy rảnh mỗi giây. Đây là kiểm tra định kỳ, chưa xác nhận khóa trên thiết bị thật. Kiểm tra trước quét, sau mã sai, sau khi hoàn thành và sau kết nối lại trước khi đưa vào sản xuất.
- Các bài kiểm thử dùng giao diện và bộ điều khiển mô phỏng. Cần xác nhận khởi động trên Windows tại trạm.
