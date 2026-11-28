# Policy context

Trạng thái: **chưa có code nghiệp vụ.** Nội dung dưới đây là **đề xuất thiết kế**.

## Trách nhiệm

Phát hành và quản lý hợp đồng bảo hiểm (policy) cho từng member được chấp nhận.

## Ubiquitous language

| Thuật ngữ | Nghĩa |
|---|---|
| Policy | Hợp đồng bảo hiểm của một member |
| Policy number | Số hợp đồng, người dùng nhìn thấy (khác `Id` kỹ thuật) |
| Issue | Phát hành policy sau khi underwriting chấp nhận |

## Aggregate (đề xuất)

**Policy** (aggregate root, bảng Postgres)
- `Id`, `PolicyNumber` (unique), `MemberId`, `ProposalId`, `Plan`, `SumInsured`, `EffectiveDate`, `ExpiryDate`, `Status`

Trạng thái:
```
Active ──hết hạn──▶ Expired
   └──hủy──▶ Cancelled
```

## Quy tắc (đề xuất)

- Mỗi member được Accepted trong một proposal nhận đúng một policy. Unique (`ProposalId`, `MemberId`) để chống trùng event.
- Member chỉ xem được policy của mình (so `member_id` trong token). Admin xem tất cả.
- Policy không sửa sau khi phát hành; thay đổi là nghiệp vụ riêng (endorsement), để sau.

## Event

| Hướng | Event | Khi nào |
|---|---|---|
| Consume | `underwriting.case-decided` | Phát hành policy cho các member Accepted |
| Publish | `policy.issued` | Mỗi policy được phát hành |

Chi tiết payload: [../events.md](../events.md).

## API (đề xuất)

| Method | Đường dẫn | Quyền |
|---|---|---|
| GET | `/api/policies/mine` | Member |
| GET | `/api/policies/{id}` | Chủ policy hoặc Admin |
| GET | `/api/policies` | Admin |
| POST | `/api/policies/{id}/cancel` | Admin |

## Lưu trữ

Postgres `policydb`, EF Core.

## Câu hỏi mở

1. Policy cần `Plan`, `SumInsured` từ proposal: lấy từ payload `underwriting.case-decided` (Underwriting mang theo), hay Policy tự nghe thêm `proposal.uw-requested`?
2. Có tính phí (premium) và thanh toán không, hay ngoài phạm vi bản học?
