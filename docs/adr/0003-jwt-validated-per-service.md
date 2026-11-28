# 0003. Mỗi service tự kiểm tra JWT bằng khóa chung

Trạng thái: Chấp nhận

## Bối cảnh
Mọi service cần biết ai đang gọi và có role gì. Gọi Identity ở mỗi request sẽ tạo phụ thuộc đồng bộ và một điểm lỗi chung.

## Quyết định
- IdentityApi cấp JWT ký HS256. Khóa `Jwt:Key` là user-secret `Parameters:jwt-key` của AppHost, truyền cho mọi service qua biến `Jwt__Key`.
- Mỗi service gọi `builder.AddJwtAuth()` (ServiceDefaults) để tự kiểm tra token. Gateway không kiểm tra token, chỉ chuyển tiếp.
- Claim tên ngắn: `sub`, `email`, `member_id`, `role`.

## Hệ quả
- Không gọi Identity lúc chạy; Identity sập thì token cũ vẫn dùng được đến khi hết hạn (8 giờ).
- Không thu hồi token tức thời được. Đổi role chỉ có hiệu lực ở token mới.
- Mọi service giữ khóa ký, nên service nào cũng có thể tự tạo token. Chấp nhận được cho bản học; bản thật nên dùng khóa bất đối xứng (RS256) hoặc một identity provider.
