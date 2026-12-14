[Trang chính](README.md) · [Bảng kiểm ME và QA](docs/validation.md)

# Lịch sử thay đổi

## v1.4 RC2 · 14/12/2026 · Đang thử nghiệm

- Dùng mutex để kiểm tra bản Guard chạy trùng. Hiển thị trạng thái khởi động trong tiến trình riêng và ghi thời gian theo từng bước vào Logs/Startup.log.
- Đưa việc kiểm tra khóa máy khi rảnh và khi kết nối lại sang tác vụ nền. Mỗi lần chỉ có một tác vụ. Chặn quét nếu chưa xác nhận xong.
- Giữ trình tự khởi tạo phần cứng của hãng. Việc kết nối ban đầu vẫn có thể chậm. Chưa xác định nguyên nhân trên máy công ty.

## v1.4 RC1 · 14/12/2026 · Đang thử nghiệm

- Yêu cầu mật khẩu cấu hình khi MES từ chối SN hoặc khi không nhận diện được sản phẩm. Sau khi xác nhận, OP phải quét lại.
- Trong chế độ After scan, kiểm tra quyền chạy tại các điểm bật máy, chặn khởi động không qua quét và thu hồi quyền khi kết thúc chu trình hoặc phát hiện mất kết nối.
- Đổi OK của từng vít sang xanh dương. Giữ PASS toàn sản phẩm màu xanh lá.
- Bổ sung tiếng Anh và tiếng Việt cho các cảnh báo và hộp thoại đã tích hợp. Chi tiết động do MES hoặc hãng trả về, cửa sổ cấu hình độc lập và nút hệ điều hành có thể còn ngôn ngữ gốc.
- Thêm công cụ biên dịch bản giao diện riêng, giữ nguyên tệp thực thi của hãng.

## v1.3 · Bản gốc trong kho

Bổ sung chỉnh sửa vị trí vít, chọn tác vụ khi thêm vít và đối chiếu tác vụ dự kiến với tác vụ thực tế. Xem [hướng dẫn v1.3](ML2%20PCBA_ScrewGuard_v1.3/ML2%20PCBA_ScrewGuard_v1.3/HUONG_DAN_ScrewGuard.md).
