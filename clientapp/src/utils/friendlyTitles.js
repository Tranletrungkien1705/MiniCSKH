/**
 * Chuyển tiêu đề phân hệ danh mục sang tiếng Việt thân thiện, bỏ hậu tố mã kỹ thuật.
 */
export function formatFriendlyCatalogTitle(raw = '') {
  let s = String(raw || '').trim()
  if (!s) return ''
  s = s.replace(/\s*\((?:Mst|ET|Cpn|Rpt|Sys|Prd|OS|MD|WH|CCQ|Ser|Sv|KB|Call|Inos|Car|User)[A-Za-z0-9_.*-\s]*\)\s*/g, ' ').trim()
  const dict = [
    [/\bAudio Analysis Type Search\b/gi, 'Tiêu chí Phân tích Âm thanh Cuộc gọi'],
    [/\bAudio Analysis Dtl\b/gi, 'Chi tiết Phân tích Âm thanh AI'],
    [/\bAttach Survey File Biz Files\b/gi, 'Tệp đính kèm Khảo sát'],
    [/\bAttach Survey File Custom Fields\b/gi, 'Trường tùy biến Khảo sát'],
    [/\bCustomer Default Tiket\b/gi, 'Phiếu mặc định theo Khách hàng'],
    [/\bCustomer Dynamic Field\b/gi, 'Trường mở rộng Hồ sơ Khách hàng'],
    [/\bCustomer Hist\b/gi, 'Lịch sử biến động Khách hàng'],
    [/\bCustomer In Area\b/gi, 'Phân bổ Khách hàng theo Khu vực'],
    [/\bCustomer In Customer V20\b/gi, 'Quan hệ Liên kết Khách hàng'],
    [/\bCustomer In Group\b/gi, 'Phân nhóm Khách hàng'],
    [/\bCustomer In Partner Type\b/gi, 'Khách hàng theo Loại đối tác'],
    [/\bCustomer Contact\b/gi, 'Danh bạ Người liên hệ Khách hàng'],
    [/\bCustomer Phone\b/gi, 'Danh bạ Số điện thoại Khách hàng'],
    [/\bCustomer Email\b/gi, 'Danh bạ Email Khách hàng'],
    [/\bCustomer Gov ?ID\b/gi, 'Giấy tờ định danh CCCD / MST'],
    [/\bCustomer User Manager\b/gi, 'Nhân sự Phụ trách Khách hàng'],
    [/\bCustomer Zalo User Follower\b/gi, 'Khách hàng theo dõi Zalo OA'],
    [/\bCustomer Source Image\b/gi, 'Hình ảnh Nguồn Khách hàng'],
    [/\bCustomer Type Image\b/gi, 'Hình ảnh Phân loại Khách hàng'],
    [/\bTicket Priority\b/gi, 'Mức ưu tiên eTicket'],
    [/\bTicket Status\b/gi, 'Trạng thái xử lý eTicket'],
    [/\bTicket Type\b/gi, 'Phân loại eTicket'],
    [/\bTicket Source\b/gi, 'Nguồn tiếp nhận eTicket'],
    [/\bTicket Custom Type\b/gi, 'Loại phiếu tùy biến'],
    [/\bTicket Deadline\b/gi, 'Hạn xử lý & SLA eTicket'],
    [/\bTicket Rated\b/gi, 'Đánh giá chất lượng eTicket'],
    [/\bTicket Remind Work\b/gi, 'Nhắc việc xử lý eTicket'],
    [/\bCampaign Type\b/gi, 'Loại Chiến dịch CSKH'],
    [/\bCampaign Status\b/gi, 'Trạng thái Chiến dịch'],
    [/\bCampaign Agent\b/gi, 'Tổng đài viên tham gia Chiến dịch'],
    [/\bSurvey Question\b/gi, 'Bộ câu hỏi Khảo sát'],
    [/\bSurvey Form\b/gi, 'Biểu mẫu Khảo sát'],
    [/\bCall Queue\b/gi, 'Hàng đợi Tổng đài'],
    [/\bCall Record\b/gi, 'Bản ghi âm Cuộc gọi'],
    [/\bCall Biz Ref\b/gi, 'Liên kết Nghiệp vụ Cuộc gọi'],
    [/\bCall Talk Time\b/gi, 'Tiêu chuẩn Thời lượng Cuộc gọi'],
    [/\bSound Improve\b/gi, 'Cải thiện chất lượng Âm thanh'],
    [/\bBulletin Type\b/gi, 'Loại Bản tin & Thông báo'],
    [/\bCate Share Type\b/gi, 'Phạm vi Chia sẻ Danh mục'],
    [/\bParam Private\b/gi, 'Tham số Riêng tổ chức'],
    [/\bKB Post\b/gi, 'Bài viết Kho tri thức'],
    [/\bKB Category\b/gi, 'Chuyên mục Kho tri thức'],
    [/\bChannel Call\b/gi, 'Cấu hình Kênh Tổng đài'],
    [/\bChannel Type\b/gi, 'Loại Kênh tương tác'],
    [/\bColumn Config\b/gi, 'Cấu hình Cột hiển thị'],
    [/\bCurrency Ex\b/gi, 'Tỷ giá Ngoại tệ'],
    [/\bPayment Term\b/gi, 'Điều khoản Thanh toán'],
    [/\bVAT Rate\b/gi, 'Thuế suất GTGT (VAT)'],
    [/\bGov ID Type\b/gi, 'Loại Giấy tờ định danh'],
    [/\bZalo OA\b/gi, 'Cấu hình Zalo Official Account'],
    [/\bZalo Template\b/gi, 'Mẫu tin Zalo ZNS'],
    [/\bUser Owner Customer\b/gi, 'Chuyên viên Sở hữu Khách hàng'],
  ]
  for (const [rx, rep] of dict) s = s.replace(rx, rep)
  return s.replace(/\s{2,}/g, ' ').trim()
}
