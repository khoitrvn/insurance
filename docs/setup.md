# Cài đặt và chạy

## Cài một lần trên máy

1. .NET SDK hỗ trợ `net10.0`.
2. Docker Desktop, trạng thái Running.
3. Node.js và Angular CLI: `npm i -g @angular/cli`.
4. Aspire CLI: `Invoke-Expression "& { $(Invoke-RestMethod https://aspire.dev/install.ps1) }"`, mở terminal mới, kiểm tra `aspire --version`.
5. Dapr CLI, thư mục chứa `dapr.exe` nằm trong PATH.
6. `dapr init` (Docker phải đang chạy). Hay bị quên nhất: thiếu bước này mọi sidecar chết vì không tìm thấy `daprd.exe`. Kiểm tra: `dapr --version` hiện cả CLI lẫn Runtime version.

Đặt secret JWT (một lần):
```
dotnet user-secrets set "Parameters:jwt-key" "<chuỗi ngẫu nhiên từ 32 ký tự>" --project src/AppHost
```

`init.ps1` là script dựng khung solution (chạy lại nhiều lần được). Chỉ cần khi dựng lại từ đầu.

## Chạy

```
aspire run          # ở thư mục gốc, chạy toàn bộ hệ thống
dotnet build src/AppHost
cd web; npm start   # chỉ Angular
cd web; npm test    # test Angular (Vitest)
```

Container hạ tầng đặt `ContainerLifetime.Persistent`, nên vẫn chạy sau Ctrl+C. Dừng hẳn bằng `docker stop`.

Kiểm tra sau khi chạy: container pg, mongo, rabbit Running; 4 service và Gateway Running, mỗi service có sidecar Dapr (có thể nằm trong hidden resources của dashboard); log sidecar không báo lỗi RabbitMQ.

## Port

| Thành phần | Port |
|---|---|
| Gateway | 5080 (cố định trong `src/Gateway/Properties/launchSettings.json`, không đặt trong AppHost) |
| Angular | 4200 (proxy `/api` → 5080 qua `web/proxy.conf.json`) |
| Postgres / pgAdmin | 5432 / 5050 |
| MongoDB / Mongo Express | 27017 / 8081 |
| RabbitMQ / Management | 5672 / 15672 (guest/guest) |

## Tài khoản dev

Do `src/Services/IdentityApi/DbSeeder.cs` tạo. Chỉ dùng cho dev.

| Email | Mật khẩu | Role |
|---|---|---|
| admin@insurance.local | Admin@123 | Admin |
| uw@insurance.local | Uw@12345 | Underwriter |
| member@insurance.local | Member@123 | Member |

## Thử nhanh

Luôn thử qua Gateway (5080), không gọi thẳng service.
- `test-identity-service.ps1`: login, `/me`, danh sách user, Forbidden và Unauthorized.
- `test-auth.ps1`: kiểm tra phân quyền ở proposal, uw-cases, policies.
- Pub/sub: `curl -X POST http://localhost:5080/api/proposals/test-publish`, rồi xem log underwriting có `UW received event`.
