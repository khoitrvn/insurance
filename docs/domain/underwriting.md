# Underwriting context

Trạng thái: **chưa có code nghiệp vụ.** Đã có subscriber thử nhận `proposal.uw-requested` (chỉ ghi log). Nội dung dưới đây là **đề xuất thiết kế**.

## Trách nhiệm

Thẩm định rủi ro cho từng người được bảo hiểm trong proposal và ra quyết định.

## Ubiquitous language

| Thuật ngữ | Nghĩa |
|---|---|
| UW case | Hồ sơ thẩm định, mở cho một proposal |
| Underwriter | Người thẩm định (role `Underwriter`) |
| Decision | Kết quả thẩm định cho một insured member: Accepted hoặc Declined |

## Aggregate (đề xuất)

**UwCase** (aggregate root, bảng Postgres)
- `Id`, `ProposalId` (**unique**, dùng để chống trùng event), `AssignedUnderwriterId`, `Status`, `OpenedAt`, `DecidedAt`
- `Items`: mỗi insured member một dòng (`MemberId`, thông tin cần thẩm định, `Decision`, `Reason`)

Trạng thái:
```
Open ──assign──▶ InReview ──decide (đủ mọi member)──▶ Decided
```

## Quy tắc (đề xuất)

- Mỗi proposal chỉ có một UW case. Nhận lại cùng event (Dapr giao ít nhất một lần) thì bỏ qua và trả 200.
- Chỉ Underwriter hoặc Admin xem và xử lý case.
- Case chỉ chuyển sang `Decided` khi mọi member đều đã có quyết định. Decline phải kèm lý do.
- Dữ liệu cần để thẩm định lấy từ payload event (event-carried state transfer), không gọi ngược Proposal.

## Event

| Hướng | Event | Khi nào |
|---|---|---|
| Consume | `proposal.uw-requested` | Mở UW case |
| Publish | `underwriting.case-decided` | Case chuyển sang `Decided` |

Chi tiết payload: [../events.md](../events.md).

## API (đề xuất)

| Method | Đường dẫn | Quyền |
|---|---|---|
| GET | `/api/uw-cases?status=Open` | Underwriter, Admin |
| GET | `/api/uw-cases/{id}` | Underwriter, Admin |
| POST | `/api/uw-cases/{id}/assign` | Underwriter (nhận case về mình) |
| POST | `/api/uw-cases/{id}/items/{memberId}/decision` | Underwriter được giao |
| POST | `/api/uw-cases/{id}/complete` | Underwriter được giao |

Endpoint nhận event: `POST /events/uw-requested` (kèm DLQ `/events/uw-requested-dlq`), đã có trong `Program.cs`.

## Lưu trữ

Postgres `uwdb`, EF Core. Unique index trên `ProposalId`.

## Câu hỏi mở

1. Có cần thêm quyết định "chấp nhận có điều kiện" (tăng phí, loại trừ) hay chỉ Accepted/Declined?
2. Có quy tắc tự động (ví dụ tuổi > 65 thì luôn cần xem thủ công) không?
