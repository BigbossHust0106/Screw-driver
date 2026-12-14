[Trang chính](../README.md) · [Kiểm tra tại trạm](validation.md)

# Biên dịch và cài thử · v1.4 RC2

## Chuẩn bị

Dùng Windows, PowerShell, .NET SDK 8 và quyền tải các gói NuGet. Launcher chạy x86 và dự án Guard nhắm đến .NET Framework 4.5. Các lệnh sau chạy từ thư mục gốc của bản sao Git đã có nhánh RC2.

```powershell
git switch feature/screwguard-v1.4-rc2
$vendor = Join-Path $PWD 'ML2 PCBA_ScrewGuard_v1.3\ML2 PCBA_ScrewGuard_v1.3'
$src = Join-Path $vendor '_Source_ScrewGuard'
Get-FileHash (Join-Path $vendor 'ScrewUI.exe') -Algorithm SHA256
```

Mã SHA-256 đầu vào phải trùng `2b4bb58a511585b8a8e1bcda7d7ebb57daedcc09c64a9ca4d47400a3ee1b5412`. Nếu khác, dừng lại và kiểm tra phiên bản của hãng.

```powershell
& (Join-Path $src 'Build.ps1') -Vendor $vendor
```

Script tạo bản sao giao diện tích hợp Guard và xuất năm tệp vào `_Source_ScrewGuard\dist`. Chỉ sử dụng kết quả khi quá trình biên dịch hoàn tất không có lỗi. RC2 đã được biên dịch bằng Mono. Quy trình PowerShell trên Windows còn cần xác nhận.

## Cài thử

1. Đóng ứng dụng, sao lưu cả thư mục trạm rồi tạo bản sao riêng để thử. Giữ nguyên thư mục `AppSet` của trạm.
2. Chép **cùng lúc** năm tệp dưới đây từ `dist` vào bản sao thử, cạnh `ScrewUI.exe`.

   | Tệp | Vai trò |
   |---|---|
   | `ScrewUI_Guard.exe` | Khởi động Guard |
   | `ScrewGuard_Status.exe` | Hiển thị tiến trình khởi động |
   | `ScrewUI_Guard.exe.config` | Cấu hình .NET |
   | `ScrewGuard.dll` | Kiểm tra SN, quyền chạy, mật khẩu và báo cáo |
   | `ScrewUI.Guarded.bin` | Bản giao diện RC2 được launcher nạp |

3. Mở `ScrewUI_Guard.exe`. Kiểm tra mật khẩu chung trong **Develop → Password / Mật khẩu**. Không có mật khẩu mặc định.
4. Xác nhận **Enable Scan**, **Driver Enable → After scan**, trạng thái MES và tài khoản trạm. Kiểm tra trực tiếp trên ứng dụng vì khi khởi động ScrewUI đọc dữ liệu từ SQLite.
5. Hoàn thành [bảng kiểm](validation.md). Để khôi phục, đóng ứng dụng thử và quay lại toàn bộ thư mục v1.3 đã sao lưu.

Không đưa thư viện mô phỏng từ `Tests` vào thư mục vận hành. Các chương trình kiểm thử có thể tạo và xóa cấu hình trong thư mục chạy thử.
