# Mã nguồn ScrewGuard v1.4 RC1

[Trang chính](../../../README.md) · [Biên dịch và cài thử](../../../docs/build.md) · [Kiểm tra tại trạm](../../../docs/validation.md)

| Thành phần | Điểm bắt đầu |
|---|---|
| Khởi động giao diện | [Program.cs](Launcher/Program.cs) |
| Quyền chạy theo SN, khóa máy và cảnh báo trạm | [ScanGate.cs](ScrewGuard/ScanGate.cs) |
| Thông báo Anh–Việt và phản hồi MES | [Notices.cs](ScrewGuard/Notices.cs) |
| Liên kết sự kiện giao diện | [Launch.cs](ScrewGuard/Launch.cs) |
| Báo cáo theo SN và Control Limit | [Results.cs](ScrewGuard/Results.cs) |
| Tích hợp với đúng phiên bản ScrewUI | [BuildUI.cs](Tools/BuildUI.cs) |
| Biên dịch trên Windows | [Build.ps1](Build.ps1) |
| Mô phỏng | [Tests](Tests/) |

Thư mục cha giữ nguyên tên v1.3 để dùng các thư viện của hãng làm đầu vào. Dùng kết quả mới trong `dist` khi cài thử RC1.
