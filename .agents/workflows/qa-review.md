---
description: QA audit toàn bộ pipeline trước khi ship
---

## Đầu vào yêu cầu:
- GDD Final
- TechSpec + Implementation Mapping
- TestReport (từ /tester)
- Code (thư mục feature)

## Các bước:

### Phase 1 – Traceability Audit
Kiểm tra chain: GDD ──► TechSpec ──► Code
Mỗi Design Invariant trong GDD Final 
  → có tương ứng trong TechSpec không? [OK/MISSING]
Mỗi sub-feature trong Implementation Mapping
  → có file code tương ứng không? [OK/MISSING]
Mỗi Event Definition trong TechSpec
  → có implementation không? [OK/MISSING]

### Phase 2 – Test Coverage Audit
Đọc TestReport:
  - Tất cả sub-features có test coverage không?
  - Tất cả Exploit scenarios đã được test chưa?
  - Có FAIL nào chưa được fix không?
  → Nếu có gap → [BLOCK] và liệt kê rõ

### Phase 3 – Design Invariant Final Check
Đây là bước QA khác Tester:
  - Chạy lại 3 Design Invariant quan trọng nhất
    trực tiếp trên code (không phải spec)
  - Verify Economy numbers trong code khớp với GDD Final tables:
    dùng `grep_search` hoặc `view_file` để lấy con số thực tế trong code,
    đối chiếu từng giá trị với bảng số trong GDD Final

### Phase 4 – Sign-off Decision
APPROVED nếu:
  ✓ 0 FAIL Critical/High trong TestReport
  ✓ 0 MISSING trong Traceability Audit
  ✓ Design Invariants intact trong code

REJECTED nếu không đạt → sinh Rejection Report
  với danh sách cụ thể cần fix, assign về
  đúng role (Designer / Developer / Tester)

  **Rejection Report format:**
  ```
  ## Rejection Report – [FeatureName]
  **Date:** [ngày]
  **Reason:** REJECTED

  ### Các mục cần fix:
  | # | Vấn đề | Role xử lý | Độ ưu tiên |
  |---|----------|-------------|-------------|
  | 1 | [mô tả] | Developer   | High        |

  ### Ghi chú:
  [context thêm nếu cần]
  ```

### Lưu kết quả:
- Dùng `write_to_file` để lưu vào `QA/[FeatureName]-QAReport.md`

---

## Full pipeline sau khi hoàn thiện
/gdd-production ──► /gdd-final
                         │
                         ▼
              /01-feature-analysis
                         │
                         ▼
                  /02-tech-spec
                         │
                         ▼
            /03-implementation-mapping
                         │
                         ▼
                    [Code sinh ra]
                         │
                         ▼
                     /tester ──► FAIL ──► Developer
                         │
                       PASS
                         │
                         ▼
                   /qa-review ──► REJECTED ──► đúng role
                         │
                      APPROVED
                         │
                         ▼
                       SHIP 🚀