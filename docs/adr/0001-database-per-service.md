# 0001. Mỗi service một database

Trạng thái: Chấp nhận

## Bối cảnh
Mục tiêu là học microservice theo DDD: mỗi bounded context phải tự quyết định mô hình dữ liệu và triển khai độc lập.

## Quyết định
Mỗi service sở hữu database riêng: `identitydb`, `uwdb`, `policydb` (Postgres), `proposaldb` (MongoDB). Khai báo trong `src/AppHost/AppHost.cs`. Không service nào đọc hay ghi database của service khác, kể cả khi chung một server Postgres.

## Hệ quả
- Dữ liệu cần từ context khác phải đến qua event (lưu bản sao cục bộ) hoặc qua Dapr service invocation.
- Không có transaction xuyên service; tính nhất quán là eventual consistency.
- Báo cáo tổng hợp nhiều context phải xây read model riêng.
