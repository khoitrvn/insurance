# Tiến độ

Cập nhật lần cuối: 28/11/2026.

## Đã xong và kiểm chứng

- Docker + Aspire chạy Postgres, MongoDB, RabbitMQ và 4 service, mỗi service có sidecar Dapr.
- Gateway (YARP) chuyển tiếp 4 prefix, port cố định 5080. Angular gọi `/api/...` qua proxy.
- Pub/sub proposal → underwriting qua RabbitMQ, có retry (3 lần, cách 5 giây) và dead letter topic.
- IdentityApi: login trả JWT, `/me`, Admin xem, tạo user và đổi role. Dùng `EnsureCreated`, chưa có migrations.
- ProposalApi, UnderwritingApi, PolicyApi tự kiểm tra JWT; phân quyền đã thử qua Gateway.
- Repo đã chuyển hết comment trong code và script sang tiếng Anh.

## Việc làm tiếp

1. Chốt thiết kế domain cho Proposal, Underwriting, Policy (các file trong `docs/domain/` đang là đề xuất).
2. Chuyển lớp `Roles` sang ServiceDefaults để mọi service dùng chung (UnderwritingApi đang viết cứng chuỗi).
3. Code ProposalApi (MongoDB): tạo proposal, thêm member, submit → publish event.
4. Code UnderwritingApi: nhận event, tạo UW case (chống trùng), underwriter ra quyết định → publish event.
5. Code PolicyApi: nhận quyết định, phát hành policy cho member, member xem policy của mình.
6. Angular: 4 trang (chưa làm; app vẫn là khung CLI mặc định).
7. Thêm project test (hiện chưa có).
8. Dọn dẹp: xóa `/ping`, `/secure-ping`, `POST /api/proposals/test-publish`, `/` "Hello World!" ở Gateway, và các file `*.http` còn mẫu `/weatherforecast`.
9. IdentityApi chuyển sang EF migrations khi schema bắt đầu đổi.
