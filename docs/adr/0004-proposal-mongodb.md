# 0004. Proposal dùng MongoDB

Trạng thái: Chấp nhận (phần lý do là suy đoán từ thiết kế, cần bạn xác nhận)

## Bối cảnh
Proposal là một aggregate gồm hồ sơ và danh sách insured member, luôn được đọc và ghi cùng nhau. Thông tin từng member có thể khác nhau theo gói bảo hiểm.

## Quyết định
ProposalApi lưu mỗi proposal là một document MongoDB (`proposaldb`), danh sách member nằm trong document. Các context còn lại dùng Postgres.

## Hệ quả
- Một aggregate là một document: ghi nguyên aggregate là một thao tác atomic, khớp với ranh giới aggregate của DDD.
- Dễ thay đổi cấu trúc dữ liệu member mà không cần migration.
- Hệ thống có hai loại database, tốn công vận hành hơn nhưng là dịp để học polyglot persistence.
