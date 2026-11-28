# Architecture Decision Records

Mỗi quyết định thiết kế quan trọng là một file `NNNN-ten-ngan.md`, gồm: Bối cảnh, Quyết định, Hệ quả. Không sửa ADR đã chấp nhận; muốn đổi thì viết ADR mới và đánh dấu ADR cũ là "Bị thay thế bởi NNNN".

Các ADR 0001 đến 0004 được viết lại từ code và doc thiết kế hiện có (28/11/2026). Lý do nào là suy đoán thì có ghi rõ; bạn sửa lại cho đúng ý mình.

| Số | Quyết định | Trạng thái |
|---|---|---|
| [0001](0001-database-per-service.md) | Mỗi service một database | Chấp nhận |
| [0002](0002-dapr-pubsub-rabbitmq.md) | Giao tiếp giữa service qua Dapr, pub/sub bằng RabbitMQ | Chấp nhận |
| [0003](0003-jwt-validated-per-service.md) | Mỗi service tự kiểm tra JWT bằng khóa chung | Chấp nhận |
| [0004](0004-proposal-mongodb.md) | Proposal dùng MongoDB | Chấp nhận (lý do cần bạn xác nhận) |
