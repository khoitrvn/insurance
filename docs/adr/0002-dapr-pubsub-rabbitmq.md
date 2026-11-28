# 0002. Giao tiếp giữa service qua Dapr, pub/sub bằng RabbitMQ

Trạng thái: Chấp nhận

## Bối cảnh
Các context cần báo cho nhau khi có việc xảy ra (proposal được submit, case có quyết định) mà không phụ thuộc chặt vào nhau.

## Quyết định
- Mỗi service có một Dapr sidecar (AppHost: `WithDaprSidecar`). Giao tiếp mặc định là pub/sub bất đồng bộ; service invocation chỉ dùng khi thật sự cần câu trả lời ngay.
- Broker là RabbitMQ, component `pubsub` trong `dapr/components/pubsub.yaml`.
- Retry: 3 lần, cách 5 giây (`dapr/components/resiliency.yaml`), sau đó đẩy sang topic `<topic>.dlq`.

## Hệ quả
- Code service chỉ biết Dapr API (`DaprClient`, `[Topic]`), có thể đổi broker bằng cách đổi component.
- Dapr giao ít nhất một lần: mọi handler phải idempotent.
- Mặc định component RabbitMQ không retry (`requeueInFailure` là false), nên bắt buộc phải có `resiliency.yaml`.
- Đã kiểm chứng 28/11/2026: handler trả 500 được gọi 4 lần rồi message vào DLQ.
