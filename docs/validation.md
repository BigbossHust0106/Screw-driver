[Trang chính](../README.md) · [Cài thử](build.md) · [Hướng dẫn OP](operator.md)

# Kiểm tra tại trạm · v1.4 RC1

**Kết quả mô phỏng** — 42 phép thử báo cáo, giới hạn lực và quét mã, 19 phép thử mật khẩu và đăng xuất, 29 phép thử launcher và giao diện. Tổng cộng **90 đạt, 0 lỗi**. Chưa có kết quả trên máy thật.

## Phiếu xác nhận của ME và QA

Ghi mã máy, phiên bản bộ điều khiển, trạm MES, ngày thử, người thử và bằng chứng vào hồ sơ nội bộ. Không đưa SN thật hoặc thông tin đăng nhập lên GitHub.

| Hạng mục | Kết quả cần quan sát | Thực tế |
|---|---|---|
| Khởi động và chờ SN | Máy bị khóa trước lần quét đầu tiên, kể cả sau Reload hoặc chọn lại sản phẩm. | Chưa thử |
| Sau khi tắt Enable Scan trong chế độ After scan | Không tự bắt đầu chu trình. | Chưa thử |
| MES trả FALSE và Route Error | Cảnh báo song ngữ. Không đóng được bằng Esc, Alt+F4 hoặc mật khẩu sai. | Chưa thử |
| Xác nhận bằng mật khẩu đúng | Cảnh báo đóng, máy vẫn khóa và chờ quét mới. | Chưa thử |
| SN hợp lệ | MES chấp nhận đúng SN. Một lần quét chỉ cho phép một chu trình. | Chưa thử |
| OK, PASS, NG và UN | OK xanh dương cho một vít, PASS xanh lá cho cả sản phẩm. NG và UN giữ nguyên. | Chưa thử |
| Kết thúc hoặc hủy chu trình | Máy khóa lại, không dùng lại quyền của SN cũ. | Chưa thử |
| Mất kết nối và kết nối lại | Kiểm tra trạng thái thực của máy khi mất mạng. Sau khi kết nối lại phải quét mới. | Chưa thử |
| Cảnh báo Control Limit | Nội dung Anh–Việt rõ ràng, xác nhận bằng mật khẩu cấu hình. | Chưa thử |

## Hai điểm cần xác minh

- **Phản hồi MES** — Khi bật MES, RC1 chấp nhận trạng thái đầu tiên là `TRUE` hoặc `TRUE^…`. Kiểm tra bằng một phản hồi thành công thực tế đã ẩn dữ liệu nhạy cảm. Nếu định dạng khác, giữ máy ở trạng thái thử và điều chỉnh bộ đọc phản hồi.
- **Khóa máy thực tế** — Đối chiếu lệnh và giá trị đọc lại ở thanh ghi 3927 với hành vi của thiết bị. Khi mất kết nối, phần mềm không thể bảo đảm bộ điều khiển nhận lệnh khóa. Nếu máy chạy trước khi quét, dừng thử và yêu cầu nhà cung cấp xác nhận cơ chế cho phép chạy.

Chỉ đánh giá trên thiết bị thử có kiểm soát. Chưa dùng kết quả mô phỏng để phê duyệt sản xuất.
