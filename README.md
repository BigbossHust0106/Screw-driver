# ML2 PCBA · ScrewGuard

ScrewGuard hỗ trợ trạm bắt vít ML2 kiểm soát thay đổi thông số, theo dõi lực siết và lưu kết quả theo số serial (SN). Mở bằng **`ScrewUI_Guard.exe`**. Nếu mở trực tiếp `ScrewUI.exe`, các chức năng của Guard sẽ không hoạt động.

## Chọn phiên bản

| Phiên bản | Nội dung | Tài liệu |
|---|---|---|
| [v1.3 · main](https://github.com/BigbossHust0106/Screw-driver/tree/main) | Bộ chương trình gốc đã tải lên. Giữ nguyên tệp chạy và cấu hình. | [Cài đặt và vận hành v1.3](ML2%20PCBA_ScrewGuard_v1.3/ML2%20PCBA_ScrewGuard_v1.3/HUONG_DAN_ScrewGuard.md) |
| [v1.4 RC2 · nhánh thử nghiệm](https://github.com/BigbossHust0106/Screw-driver/tree/feature/screwguard-v1.4-rc2) | Mã nguồn đã sửa. Cần biên dịch trước khi thử trên thiết bị. | [Hướng dẫn biên dịch](docs/build.md) · [Kiểm tra tại trạm](docs/validation.md) |

> **Trạng thái RC2** — 93 kiểm thử mô phỏng đã đạt. Chưa xác nhận khóa máy trên bộ điều khiển thật hoặc định dạng phản hồi thành công của MES. Các tệp chạy sẵn trong thư mục v1.3 vẫn là v1.3 trên cả hai nhánh.

## Nếu chưa thấy giao diện máy

Mở gói RC2 đã giải nén trong một thư mục riêng. Chạy `00_START.cmd` một lần. Nếu sau 15 giây vẫn chờ, xem `Logs/Startup.log` hoặc `%TEMP%/ScrewGuard/Startup.log`. Sao lưu nhật ký trước khi mở lại. Chỉ gửi nhật ký cho bộ phận hỗ trợ nội bộ. Không mở thêm ScrewUI.exe.

## Tra cứu theo công việc

- **OP** — [Quét mã, đọc OK/PASS và xử lý sai trạm](docs/operator.md)
- **ME và QA** — [Kiểm tra trước khi đưa lên line](docs/validation.md)
- **IT** — [Biên dịch, cài thử và khôi phục](docs/build.md)
- **Quản lý phiên bản** — [Lịch sử thay đổi](CHANGELOG.md)

## Dữ liệu trạm

Không tải thêm mật khẩu, cấu hình xác thực, cơ sở dữ liệu máy, ảnh sản phẩm hoặc nhật ký MES lên kho công khai. Khi thử phiên bản mới, sao lưu toàn bộ thư mục trạm và giữ riêng cấu hình đang sử dụng. Không lấy `AppSet` trong kho để ghi đè lên máy sản xuất.
