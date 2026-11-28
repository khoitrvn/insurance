# Danh mục event

Mọi event đi qua Dapr pub/sub, component `pubsub` (RabbitMQ). Dapr bọc payload trong CloudEvents (có sẵn `id`, `source`, `type`, `time`).

## Quy ước

- Tên topic: `<context nguồn>.<việc đã xảy ra>`, viết thường, nối bằng `-`, thì quá khứ hoặc danh từ sự kiện. Ví dụ `underwriting.case-decided`.
- Dead letter: `<topic>.dlq`, mỗi subscriber có một endpoint nhận DLQ để ghi log.
- Payload là record C# riêng cho từng event, chứa đủ dữ liệu để bên nhận không phải gọi ngược bên gửi (event-carried state transfer).
- Khi đổi payload: chỉ thêm field (không xóa, không đổi nghĩa). Đổi lớn thì tạo topic mới có hậu tố `.v2`.
- Mọi handler phải **idempotent**: dùng unique key nghiệp vụ (ví dụ `ProposalId`) để bỏ qua bản trùng.

Cách viết publisher, subscriber, retry và mã trả về: xem phần Rules trong `CLAUDE.md` và `dapr/components/resiliency.yaml`.

## Luồng end-to-end (đề xuất)

```
Member            Proposal                Underwriting               Policy
  │ submit ─────▶ Submitted
  │               └─ proposal.uw-requested ─▶ mở UwCase (Open)
  │                                         Underwriter quyết định
  │               Completed ◀─ underwriting.case-decided ─▶ phát hành Policy
  │                                                        └─ policy.issued
  │ xem policy ─────────────────────────────────────────────▶ /api/policies/mine
```

## Danh sách

| Topic | Publisher | Subscriber | Trạng thái |
|---|---|---|---|
| `proposal.uw-requested` | Proposal | Underwriting | Đã chạy thử với payload tối giản |
| `underwriting.case-decided` | Underwriting | Proposal, Policy | Đề xuất |
| `policy.issued` | Policy | (chưa ai, sau này có thể là Notification) | Đề xuất |

### proposal.uw-requested

Hiện tại `POST /api/proposals/test-publish` gửi `{ ProposalId }`. Payload đề xuất:
```json
{
  "proposalId": "guid",
  "proposerMemberId": "guid",
  "submittedAt": "2026-11-28T09:00:00Z",
  "members": [
    { "memberId": "guid", "fullName": "string", "dateOfBirth": "1990-01-01", "plan": "string", "sumInsured": 100000000 }
  ]
}
```

### underwriting.case-decided

```json
{
  "caseId": "guid",
  "proposalId": "guid",
  "decidedAt": "2026-11-28T09:00:00Z",
  "decisions": [
    { "memberId": "guid", "decision": "Accepted | Declined", "reason": "string?", "plan": "string", "sumInsured": 100000000 }
  ]
}
```

### policy.issued

```json
{ "policyId": "guid", "policyNumber": "string", "memberId": "guid", "proposalId": "guid", "effectiveDate": "2026-12-01" }
```
