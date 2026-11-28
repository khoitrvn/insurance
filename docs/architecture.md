# Kiến trúc

Hệ thống back office bảo hiểm, chia thành microservice theo bounded context. Aspire điều phối toàn bộ, Dapr nối các service với nhau, Docker chạy hạ tầng.

## Context map

```
                 Angular (web, :4200)
                         │  /api/...
                         ▼
                 Gateway (YARP, :5080)
     ┌──────────────┬────┴─────────┬──────────────┐
     ▼              ▼              ▼              ▼
  Identity       Proposal     Underwriting      Policy
  (Postgres)     (MongoDB)     (Postgres)     (Postgres)
     │              │   event      ▲   event      ▲
     │ JWT          └──────────────┘──────────────┘
     ▼                 Dapr pub/sub (RabbitMQ)
 mọi service tự kiểm tra JWT bằng khóa chung
```

| Context | Project | Database | Prefix Gateway | Trách nhiệm | Chi tiết |
|---|---|---|---|---|---|
| Identity | `src/Services/IdentityApi` | Postgres `identitydb` | `/api/identity` | User, role, cấp JWT | [domain/identity.md](domain/identity.md) |
| Proposal | `src/Services/ProposalApi` | MongoDB `proposaldb` | `/api/proposals` | Hồ sơ yêu cầu bảo hiểm và danh sách member | [domain/proposal.md](domain/proposal.md) |
| Underwriting | `src/Services/UnderwritingApi` | Postgres `uwdb` | `/api/uw-cases` | Thẩm định (UW case), ra quyết định | [domain/underwriting.md](domain/underwriting.md) |
| Policy | `src/Services/PolicyApi` | Postgres `policydb` | `/api/policies` | Hợp đồng của từng member | [domain/policy.md](domain/policy.md) |

Quan hệ giữa các context (upstream → downstream):
- Identity → tất cả: cung cấp danh tính qua JWT (`member_id`, `role`). Các context khác chỉ lưu `member_id`, không sao chép dữ liệu user.
- Proposal → Underwriting: Proposal publish event, Underwriting mở UW case.
- Underwriting → Policy: Underwriting publish quyết định, Policy phát hành hợp đồng.
- Luồng end-to-end và danh mục event: [events.md](events.md).

## Nguyên tắc

1. **Database per service.** Không service nào đọc database của service khác ([ADR 0001](adr/0001-database-per-service.md)).
2. **Giao tiếp giữa service chỉ qua Dapr.** Pub/sub cho event (mặc định), service invocation chỉ khi thật sự cần câu trả lời đồng bộ ([ADR 0002](adr/0002-dapr-pubsub-rabbitmq.md)).
3. **Mọi request từ bên ngoài đi qua Gateway.** Mỗi service chỉ phục vụ prefix của mình. Thêm prefix mới phải thêm route và cluster trong `src/Gateway/appsettings.json`.
4. **Mỗi service tự kiểm tra JWT** bằng `builder.AddJwtAuth()`, không gọi Identity ([ADR 0003](adr/0003-jwt-validated-per-service.md)).

## Các file quan trọng

- `src/AppHost/AppHost.cs`: khai báo container (pg, mongo, rabbit), database, 4 service kèm Dapr sidecar, Gateway, Angular. Tên resource (`identity`, `proposal`, `underwriting`, `policy`) chính là tên service discovery mà Gateway dùng (`http://identity`...).
- `src/ServiceDefaults/Extensions.cs`: OpenTelemetry, health check (`/health`, `/alive`), service discovery, resilience cho HttpClient.
- `src/ServiceDefaults/JwtExtensions.cs`: `AddJwtAuth()`, issuer/audience `insurance`.
- `src/Gateway/appsettings.json`: route YARP.
- `dapr/components/pubsub.yaml`, `dapr/components/resiliency.yaml`: component dùng chung cho mọi sidecar.

## Khung Program.cs của một service

Thứ tự cố định: `AddServiceDefaults()` → `AddJwtAuth()` → đăng ký service (`AddDaprClient()`, DbContext...) → `Build()` → `MapDefaultEndpoints()` → `UseAuthentication()` → `UseAuthorization()` → endpoint. Dùng minimal API, không controller. Không thêm `UseHttpsRedirection()` (xem [troubleshooting.md](troubleshooting.md)).
