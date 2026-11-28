# Các lỗi đã gặp

## Quy tắc rút ra (đừng tái phạm)

- **Không dùng `app.UseHttpsRedirection()`** ở bất kỳ service nào. Gateway trả nguyên 307 về client, client theo redirect sang https và mất header `Authorization`. Sidecar Dapr cũng gọi service bằng http. Kiểm tra: `Select-String -Path src/Services/*/Program.cs -Pattern "UseHttpsRedirection"` phải không ra dòng nào.
- **Ghim package ASP.NET Core ở 10.0.x** (`--version 10.0.0`). Bản mới nhất trên NuGet (11.x) chỉ chạy trên net11.0.
- **Aspire 17:** khai báo project bằng `builder.AddDotnetProject("name", "../Services/X/X.csproj")` (đường dẫn tính từ `src/AppHost`). `AddProject<Projects.X>` và lớp `Projects.*` không còn. App JS dùng `AddJavaScriptApp` (bản cũ: `AddNpmApp`).
- **Mật khẩu database trong AppHost là parameter cố định.** Với `WithDataVolume`, nếu để Aspire random password thì lần chạy thứ hai lỗi đăng nhập vì volume giữ password cũ.
- `dapr/components/pubsub.yaml` dùng `localhost:5672` vì sidecar chạy trên host. Giữ port RabbitMQ cố định.
- Sidecar chỉ nạp component, `resiliency.yaml` và danh sách subscription lúc khởi động: sửa xong phải chạy lại `aspire run`.
- File proxy Angular phải tên `proxy.conf.json` (không phải `proxy.config.json`).
- **File `.ps1` chỉ dùng tiếng Anh.** Windows PowerShell 5.1 đọc sai UTF-8 không BOM.

## Bảng lỗi

| Triệu chứng | Nguyên nhân | Cách sửa |
|---|---|---|
| `Could not find project or directory AppHost.csproj` khi `dotnet sln add` | `Get-ChildItem` chỉ truyền tên file | Dùng `.FullName` |
| `NU1202`: JwtBearer 11.0.0 không tương thích net10.0 | `dotnet add package` lấy bản mới nhất | Ghim `--version 10.0.0` |
| `CS0234`: `Projects.IdentityApi` không tồn tại | Aspire 17 bỏ `AddProject` và `Projects.*` | Thêm `Aspire.Hosting.Dotnet`, dùng `AddDotnetProject` |
| `aspire` không được nhận diện | Chưa cài Aspire CLI | Chạy script cài, mở terminal mới |
| `fork/exec ...daprd.exe: cannot find the path` | Chưa `dapr init` | `dapr init` (Docker đang chạy), chạy lại `aspire run` |
| Service trả Unauthorized dù token đúng | Còn `UseHttpsRedirection()` | Xóa dòng đó |
| Event không tới subscriber | Sidecar lỗi, hoặc chưa restart sau khi sửa component | Xem log `proposal-dapr`, `underwriting-dapr`; chạy lại `aspire run` |
| Script `.ps1` lỗi ký tự | Có tiếng Việt, PowerShell 5.1 đọc sai | Chỉ dùng tiếng Anh trong `.ps1` |
