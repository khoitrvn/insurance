# Proposal context

Trạng thái: **chưa có code nghiệp vụ.** Nội dung dưới đây là **đề xuất thiết kế**, cần bạn xác nhận hoặc sửa trước khi code. Các mục "Câu hỏi mở" là chỗ cần bạn quyết định.

## Trách nhiệm

Tiếp nhận hồ sơ yêu cầu bảo hiểm (proposal) cùng danh sách người được bảo hiểm, cho đến khi gửi đi thẩm định.

## Ubiquitous language

| Thuật ngữ | Nghĩa |
|---|---|
| Proposal | Hồ sơ yêu cầu bảo hiểm do một member lập |
| Proposer | Member lập proposal (lấy từ claim `member_id`) |
| Insured member | Một người được bảo hiểm trong proposal |
| Submit | Gửi proposal đi thẩm định; sau đó không sửa được nữa |

## Aggregate (đề xuất)

**Proposal** (aggregate root, một document MongoDB)
- `Id`, `ProposerMemberId`, `Status`, `CreatedAt`, `SubmittedAt`
- `Members`: danh sách `InsuredMember` (entity con): `MemberId` hoặc thông tin cá nhân, họ tên, ngày sinh, gói bảo hiểm (`Plan`), số tiền bảo hiểm (`SumInsured`)

Trạng thái:
```
Draft ──submit──▶ Submitted ──(UW nhận)──▶ UnderReview ──(có quyết định)──▶ Completed
  │
  └──withdraw──▶ Withdrawn
```

## Quy tắc (đề xuất)

- Chỉ sửa được khi ở `Draft`. Mọi thay đổi đi qua method của aggregate, không sửa field trực tiếp.
- Submit cần ít nhất một insured member, và mọi member có đủ thông tin bắt buộc.
- Chỉ proposer (hoặc Admin) xem và sửa proposal của mình.
- Submit lưu document và publish event trong cùng một thao tác logic (cân nhắc outbox, xem câu hỏi mở).

## Event

| Hướng | Event | Khi nào |
|---|---|---|
| Publish | `proposal.uw-requested` | Proposal được submit |
| Consume | `underwriting.case-decided` | Để chuyển proposal sang `Completed` |

Chi tiết payload: [../events.md](../events.md).

## API (đề xuất)

| Method | Đường dẫn | Quyền |
|---|---|---|
| POST | `/api/proposals` | Member |
| GET | `/api/proposals/mine` | Member |
| GET | `/api/proposals/{id}` | Proposer hoặc Admin |
| POST | `/api/proposals/{id}/members` | Proposer, khi `Draft` |
| DELETE | `/api/proposals/{id}/members/{memberId}` | Proposer, khi `Draft` |
| POST | `/api/proposals/{id}/submit` | Proposer |
| POST | `/api/proposals/{id}/withdraw` | Proposer, khi `Draft` |

## Lưu trữ

MongoDB `proposaldb`, collection `proposals`, một document cho mỗi proposal (cả danh sách member nằm trong document). Lý do chọn MongoDB: [../adr/0004-proposal-mongodb.md](../adr/0004-proposal-mongodb.md).

## Câu hỏi mở

1. Insured member có phải luôn là user đã có tài khoản (có `member_id`), hay có thể là người thân chưa có tài khoản?
2. Một proposal là cá nhân/gia đình hay hợp đồng nhóm (công ty mua cho nhân viên)?
3. Có cần outbox để bảo đảm "lưu xong thì chắc chắn publish" không, hay chấp nhận rủi ro ở bản học?
