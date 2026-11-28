# Identity context

Trạng thái: **đã code** (`src/Services/IdentityApi`). File này mô tả code hiện có.

## Trách nhiệm

Quản lý user và role, xác thực, cấp JWT. Các context khác không gọi Identity lúc chạy: họ chỉ đọc claim trong token.

## Ubiquitous language

| Thuật ngữ | Nghĩa | Trong code |
|---|---|---|
| User | Tài khoản đăng nhập | `AppUser` (kế thừa `IdentityUser`) |
| Member | Định danh của một người trong toàn hệ thống | `AppUser.MemberId` (Guid), claim `member_id` |
| Role | Nhóm quyền: Admin, Underwriter, Member | `Roles.cs` |

## Quy tắc

- Email là duy nhất (`RequireUniqueEmail`). Mật khẩu tối thiểu 6 ký tự.
- Mỗi user có đúng một role (đổi role thì xóa role cũ rồi gán role mới).
- `MemberId` sinh một lần lúc tạo user và không đổi. **Các context khác tham chiếu người dùng bằng `member_id`, không dùng `sub`.**
- Chỉ Admin được xem danh sách, tạo user, đổi role.

## JWT

HS256, issuer và audience `insurance`, hết hạn sau 8 giờ, ký bằng `Jwt:Key` (AppHost truyền vào qua `Jwt__Key`).
Claim dùng tên ngắn (`MapInboundClaims = false`): `sub` (user id), `email`, `member_id`, `role`.
Code: `TokenService.cs`, `src/ServiceDefaults/JwtExtensions.cs`.

## API

| Method | Đường dẫn | Quyền |
|---|---|---|
| POST | `/api/identity/login` | Ai cũng gọi được |
| GET | `/api/identity/me` | Đã đăng nhập |
| GET | `/api/identity/users` | Admin |
| POST | `/api/identity/users` | Admin |
| PUT | `/api/identity/users/{id}/role` | Admin |

## Event

Chưa publish event nào. Có thể cần sau này, ví dụ `identity.user-created` nếu context khác cần biết có member mới.

## Lưu trữ

Postgres `identitydb`, schema của ASP.NET Core Identity. Đang dùng `EnsureCreated` (chưa có migrations). Seed 3 role và 3 tài khoản dev trong `DbSeeder.cs`.
