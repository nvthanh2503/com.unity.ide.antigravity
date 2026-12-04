# Unity Antigravity Editor Integration

Plugin tích hợp Antigravity Editor với Unity, hỗ trợ IntelliSense, debugging và tự động tạo project files.

## Tính năng

- 🔍 Tự động phát hiện Antigravity installation trên Windows, macOS và Linux
- 📝 Tạo file `.csproj` và `.sln` cho IntelliSense
- 🐛 Hỗ trợ debugging Unity projects
- ⚙️ Tự động cấu hình workspace (`.vscode/settings.json`, `launch.json`, `extensions.json`)
- 🔄 Đồng bộ project files khi có thay đổi
- 🧪 Tích hợp Unity Test Framework
- ⚡ **Tự động cài đặt Rules & 53 Skills chuyên sâu cho Antigravity AI (`.agent/`)** vào project root
- 🛡️ Giữ nguyên trạng thái fullscreen của Antigravity khi mở script từ Unity bằng cách tái sử dụng cửa sổ hiện tại

## Tự động cài đặt Rules & Skills cho Antigravity AI (`.agent/`)

Package đi kèm bộ **Rules chuẩn và 53 Skills chuyên sâu cho Unity AI Game Studio** (Game Design, Tech Art, C# Architecture, DTN Framework V2, Ads/IAP/Firebase/Tracking, On-Demand Asset Encryption, XAPK-to-Unity Production Rebuild, Level Design, QA Audit, VFX Audio, Game Balancer, LiveOps, UA Marketing, Superpowers).

- ⚡ **Tự động kích hoạt khi mở Project:** Ngay khi mở Unity hoặc compile domain reload, package sẽ tự động kiểm tra và copy các Rules & Skills mặc định vào thư mục `<ProjectRoot>/.agent/` nếu chưa có.
- 🛡️ **An toàn tuyệt đối (Không ghi đè file của bạn):** Khi phát hiện file đã tồn tại và được chỉnh sửa, package giữ nguyên 100% nội dung tùy biến của bạn, chỉ bổ sung các Rules/Skills còn thiếu.
- 🎯 **Quy chuẩn phổ quát (Universal Game Standards):** Chỉ bao gồm các quy tắc kiến trúc C# sạch, phân quyền AI Studio và kỹ năng tổng quát cho mọi thể loại game Unity; loại bỏ các quy tắc cục bộ/đặc thù của từng tựa game riêng biệt.
- 🛠️ **Menu thao tác nhanh trong Unity (`Tools` → `Antigravity`):**
  - **`Install or Update Default Rules & Skills`**: Kiểm tra và nạp bổ sung các Rules/Skills mới nhất vào `.agent/`.
  - **`Force Re-install All Rules & Skills (Overwrite)`**: Khôi phục lại toàn bộ Rules & Skills gốc từ package nếu cần reset.
  - **`Open .agent Folder`**: Mở trực tiếp thư mục `.agent` trong File Explorer.
  - **`Toggle Auto-Provision on Project Open`**: Bật/tắt tính năng tự động cài đặt khi mở project.

## Cài đặt nhanh

✅ **Antigravity có thể cùng tồn tại với Windsurf** - Không cần gỡ package cũ!

1. Mở Unity → **Window** → **Package Manager**
2. Click **"+"** → **"Add package from git URL..."**
3. Nhập: `https://github.com/nvthanh2503/com.unity.ide.antigravity.git`
4. Click **"Add"**
5. Chọn editor trong **Edit** → **Preferences** → **External Tools**

Xem [INSTALLATION.md](INSTALLATION.md) để biết thêm chi tiết.
Gặp vấn đề? Xem [TROUBLESHOOTING.md](TROUBLESHOOTING.md).

## Cập nhật từ Git trong Unity

Sau khi repository đã có commit mới, mở **Window** → **Package Manager**, chọn **Antigravity Editor**, rồi dùng nút update/refresh nếu Unity hiển thị. Nếu Unity vẫn giữ cache bản cũ, hãy remove package và add lại cùng Git URL: `https://github.com/nvthanh2503/com.unity.ide.antigravity.git`.

Nếu project vẫn khóa revision cũ, đóng Unity và xóa entry `com.unity.ide.antigravity` trong `Packages/packages-lock.json`, sau đó mở lại Unity để Package Manager resolve lại bản Git mới.

## Cấu hình

Sau khi cài đặt:
1. **Edit** → **Preferences** → **External Tools**
2. Chọn **Antigravity** trong dropdown **External Script Editor**
3. Click **"Regenerate project files"**

![Package Add](PackageImage.png)

## Yêu cầu

- Unity 2019.4 trở lên
- Antigravity Editor

## Kiểm tra phát hiện Antigravity (Windows)

Nếu Unity không tự động phát hiện Antigravity, chạy script test:

```powershell
powershell -ExecutionPolicy Bypass -File test-antigravity-detection.ps1
```

Script sẽ quét tất cả ổ đĩa và hiển thị vị trí Antigravity được tìm thấy.

## Mở file từ Unity

Khi double-click script trong Unity, package sẽ mở file trong Antigravity bằng cửa sổ project hiện tại (`--reuse-window`) và nhảy đúng dòng/cột (`-g`). Cách này tránh việc Antigravity bị launch lại hoặc thoát khỏi fullscreen/window state hiện có.

## Đóng góp

Contributions are welcome! Please feel free to submit a Pull Request.

## License

MIT License - xem [LICENSE.md](LICENSE.md) để biết thêm chi tiết.
