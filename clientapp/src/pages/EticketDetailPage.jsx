/**
 * EticketDetailPage.jsx — Không gian xử lý eTicket Đa kênh 3 cột (3-Pane Agent Workspace) chuẩn SkyCS.
 * - Tuyến đường: /etickets/new (Tạo phiếu toàn trang) & /etickets/:ticketId (Chi tiết 3-Pane).
 * - Thay thế hoàn toàn EticketDetailModal (~850 dòng), EticketCreateModal và mọi popup lồng trong modal.
 * - Left Pane: Thông tin phiếu, SLA Stepper, phân công, người theo dõi (EtTicketFollower), nhãn (Tags), sửa trực tiếp.
 * - Center Pane: Luồng trao đổi đa kênh (EtTicketMessage), tệp đính kèm (EtTicketAttachFile hỗ trợ Click-to-Zoom),
 *   trình soạn thảo Ghi chú nội bộ vs Phản hồi công khai (Zalo / Email / Call / Chat / SMS).
 * - Right Pane: Thẻ Khách hàng 360° liên kết (chuyển thẳng sang /customers/:code), eTicket gần đây & đánh giá CSAT.
 */
import React, { useEffect, useMemo, useRef, useState } from 'react'
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import {
  ArrowLeft,
  Calculator,
  CheckCircle2,
  Clock,
  Download,
  ExternalLink,
  FileText,
  GitMerge,
  Mail,
  MessageSquare,
  Paperclip,
  Phone,
  Pin,
  Plus,
  Printer,
  Save,
  Scissors,
  Send,
  Star,
  Tag,
  Trash2,
  User,
  Users,
  X,
  ZoomIn,
} from 'lucide-react'
import {
  api,
  deadlineStr,
  ET_CHANNELS,
  ET_PRIORITIES,
  ET_SOURCES,
  ET_TYPES,
  fmtDateTime,
} from '../api'
import { Flash, PickerField, PopupPickerModal, StatusBadge, getPropCI } from '../components/UiKit'
import { openVinaMediaZoom } from '../vinacore-ui/components/VinaTopbarHub'
import { useVinaPageExport } from '../vinacore-ui/components/VinaPageExportContext'

const ET_WORKFLOW_STEPS = ['Mới tạo', 'Đang xử lý', 'Chờ KH / Pause', 'Đã giải quyết', 'Đóng']

const CANNED_REPLIES = [
  { label: 'Đã tiếp nhận', text: 'VinaCore CSKH đã tiếp nhận yêu cầu của Quý khách và đang chuyển bộ phận chuyên môn kiểm tra.' },
  { label: 'Đang kiểm tra kỹ thuật', text: 'Đội ngũ kỹ thuật đang đối chiếu log hệ thống và sẽ phản hồi kết quả trong khung thời gian SLA cam kết.' },
  { label: 'Mời KH xác nhận', text: 'Yêu cầu của Quý khách đã được xử lý xong. Quý khách vui lòng kiểm tra lại và xác nhận giúp CSKH nhé.' },
]

function resolveEtStepIndex(status) {
  const s = String(status || '').toUpperCase()
  if (s === 'NEW' || s === 'OPEN' || s === 'ASSIGNED') return 0
  if (s === 'PROCESSING' || s === 'ESCALATED' || s === 'REOPENED') return 1
  if (s === 'ONHOLD' || s === 'ONHOLD_CUSTOMER' || s === 'ONHOLD_3RD' || s === 'PENDING') return 2
  if (s === 'SOLVED') return 3
  if (s === 'CLOSED' || s === 'CANCEL' || s === 'CANCELLED') return 4
  return 0
}

function SkyTicketStatusPill({ status }) {
  const s = String(status || '').toUpperCase()
  let cls = 'open'
  let label = 'Tiếp nhận'
  if (s === 'NEW') { cls = 'open'; label = 'Mới tạo' }
  else if (s === 'OPEN' || s === 'ASSIGNED') { cls = 'open'; label = 'Tiếp nhận' }
  else if (s === 'PROCESSING') { cls = 'processing'; label = 'Đang xử lý' }
  else if (s.startsWith('ONHOLD') || s === 'PENDING') { cls = 'onhold'; label = 'Chờ xử lý' }
  else if (s === 'ESCALATED' || s === 'REOPENED') { cls = 'escalated'; label = s === 'ESCALATED' ? 'Leo thang' : 'Mở lại' }
  else if (s === 'SOLVED') { cls = 'solved'; label = 'Đã giải quyết' }
  else if (s === 'CLOSED' || s.startsWith('CANCEL')) { cls = 'closed'; label = s === 'CLOSED' ? 'Đã đóng' : 'Đã hủy' }
  else if (status) { label = String(status) }
  return <span className={`sky-status-pill ${cls}`}>{label}</span>
}

function computeSlaCountdown(ticket, wf, nowTick) {
  if (!ticket) return { label: '—', tone: '' }
  const st = String(ticket.ticketStatus || '').toUpperCase()
  if (st === 'CLOSED' || st === 'SOLVED' || st.startsWith('CANCEL')) {
    return { label: st === 'SOLVED' ? 'Hoàn tất SLA' : 'Đã đóng SLA', tone: '' }
  }
  if (wf?.isPaused || st.startsWith('ONHOLD') || st === 'PENDING') {
    return { label: `Tạm dừng SLA (${wf?.slaPausedMinutes || ticket.slaPausedMinutes || 0}p)`, tone: 'paused' }
  }
  const raw = ticket.resolutionDueUtc || ticket.ticketDeadline
  if (!raw) return { label: 'Chưa thiết lập hạn SLA', tone: '' }
  const parsed = new Date(String(raw).replace(' ', 'T'))
  if (Number.isNaN(parsed.getTime())) return { label: `Hạn: ${raw}`, tone: '' }

  const diffMin = Math.round((parsed.getTime() - nowTick) / 60000)
  const absMin = Math.abs(diffMin)
  const h = Math.floor(absMin / 60)
  const m = absMin % 60
  const dur = h > 0 ? `${h}g ${m}p` : `${m} phút`

  if (diffMin < 0 || ticket.flagOutOfDate) {
    return { label: `Quá hạn SLA ${dur}`, tone: 'danger' }
  }
  if (diffMin <= 120 || String(wf?.slaWarningLevel || ticket.slaWarningLevel || '').toUpperCase() === 'WARN_75') {
    return { label: `Còn ${dur} (Sắp đến hạn)`, tone: 'warn' }
  }
  return { label: `Còn ${dur} · Đúng hạn SLA`, tone: '' }
}

function isPreviewableImage(att) {
  const path = String(att?.filePath || '')
  const type = String(att?.fileType || '').toLowerCase()
  const name = String(att?.fileName || '').toLowerCase()
  if (path.startsWith('data:image/')) return true
  if (['png', 'jpg', 'jpeg', 'gif', 'webp', 'svg', 'image'].includes(type)) return true
  return /\.(png|jpe?g|gif|webp|svg)(\?|\s|$)/i.test(name) || /\.(png|jpe?g|gif|webp|svg)(\?|\s|$)/i.test(path)
}

function isPreviewableAudio(att) {
  const path = String(att?.filePath || '')
  const type = String(att?.fileType || '').toLowerCase()
  const name = String(att?.fileName || '').toLowerCase()
  if (['mp3', 'wav', 'ogg', 'm4a', 'audio'].includes(type)) return true
  return /\.(mp3|wav|ogg|m4a)(\?|\s|$)/i.test(name) || /\.(mp3|wav|ogg|m4a)(\?|\s|$)/i.test(path)
}

function resolveAttachUrls(att) {
  const raw = String(att?.filePath || '').trim()
  const name = String(att?.fileName || '').trim()
  if (!raw) return { viewUrl: '', downloadUrl: '' }
  if (raw.startsWith('data:')) return { viewUrl: raw, downloadUrl: raw }
  if (raw.startsWith('/api/v1/files/') || raw.includes('/edge/media/')) {
    const sep = raw.includes('?') ? '&' : '?'
    const namePart = name ? `&name=${encodeURIComponent(name)}` : ''
    return { viewUrl: raw, downloadUrl: `${raw}${sep}download=1${namePart}` }
  }
  if (/^https?:\/\//i.test(raw)) return { viewUrl: raw, downloadUrl: raw }
  const q = new URLSearchParams()
  q.set('path', raw)
  if (name) q.set('name', name)
  return {
    viewUrl: `/api/v1/files/by-path?${q.toString()}`,
    downloadUrl: `/api/v1/files/by-path?${q.toString()}&download=1`,
  }
}

function getInitials(name = '') {
  const parts = String(name || 'KH').trim().split(/\s+/).filter(Boolean)
  if (parts.length === 0) return 'KH'
  if (parts.length === 1) return parts[0].slice(0, 2).toUpperCase()
  return (parts[0][0] + parts[parts.length - 1][0]).toUpperCase()
}

export default function EticketDetailPage({ currentUser, mode = 'detail' }) {
  const { ticketId } = useParams()
  const isCreate = mode === 'create' || !ticketId || ticketId === 'new'
  return isCreate ? (
    <EticketCreateWorkspace currentUser={currentUser} />
  ) : (
    <EticketThreePaneWorkspace ticketId={decodeURIComponent(ticketId)} currentUser={currentUser} />
  )
}

/* ============================================================================
   1. FULL-PAGE CREATE ETICKET (/etickets/new)
   ============================================================================ */
function EticketCreateWorkspace({ currentUser }) {
  const nav = useNavigate()
  const [sp] = useSearchParams()
  const initCustCode = sp.get('createFor') || 'KH0001'
  const initCustName = sp.get('name') || (sp.get('createFor') ? '' : 'Cửa hàng Minh Anh')
  const initCustPhone = sp.get('phone') || ''
  const initCustEmail = sp.get('email') || (sp.get('createFor') ? '' : 'minhanh@shop.vn')

  const [form, setForm] = useState({
    ticketName: '',
    ticketDetail: '',
    ticketType: 'SUPPORT',
    ticketPriority: 'HIGH',
    ticketStatus: 'OPEN',
    receptionChannel: 'PORTAL',
    contactChannel: 'CALL',
    ticketSource: 'AGENT',
    customerCodeSys: initCustCode,
    customerCode: initCustCode,
    customerName: initCustName,
    customerPhoneNo: initCustPhone,
    customerEmail: initCustEmail,
    departmentCode: 'CSKH',
    departmentName: 'Phòng Tiếp nhận & Tổng đài',
    agentCode: currentUser?.email || 'ha@cskh.vn',
    agentName: currentUser?.userName || 'Nguyễn Thu Hà',
    slaid: '1',
    ticketDeadline: deadlineStr(24),
    tags: '',
  })
  const [followers, setFollowers] = useState([])
  const [attachFiles, setAttachFiles] = useState([])
  const [followerPickOpen, setFollowerPickOpen] = useState(false)
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  useVinaPageExport({ screenKey: 'eticket-create', title: 'Tạo phiếu eTicket mới' })

  const submit = async (e) => {
    e.preventDefault()
    setErr('')
    if (!form.ticketName.trim()) return setErr('Vui lòng nhập Tiêu đề Ticket.')
    if (!form.customerCodeSys.trim()) return setErr('Vui lòng chọn hoặc nhập Mã khách hàng.')
    setSaving(true)
    try {
      const payload = {
        ...form,
        ticketName: form.ticketName.trim(),
        slaid: form.slaid ? Number(form.slaid) : null,
        ticketPhoneNo: form.customerPhoneNo,
        followers: followers
          .filter((f) => f.agentCode?.trim())
          .map((f) => ({
            agentCode: f.agentCode.trim(),
            agentName: f.agentName,
            followType: f.followType || 'FOLLOWER',
          })),
        attachFiles: attachFiles
          .filter((a) => a.fileName?.trim())
          .map((a, idx) => ({
            idx: idx + 1,
            fileName: a.fileName.trim(),
            filePath: a.filePath?.trim() || `/uploads/${a.fileName.trim()}`,
            fileType: a.fileType || 'DOCUMENT',
            fileSize: Number(a.fileSize) || 1024,
          })),
      }
      const res = await api.eticketCreate(payload)
      const createdId = res?.data?.ticketID
      if (createdId) {
        nav(`/etickets/${encodeURIComponent(createdId)}`, { replace: true })
      } else {
        nav('/etickets')
      }
    } catch (ex) {
      setErr(ex.message)
    } finally {
      setSaving(false)
    }
  }

  return (
    <div className="et-shell">
      <div className="fp-header">
        <div className="fp-header-top">
          <div className="fp-breadcrumb-row">
            <Link to="/etickets" className="fp-back-btn">
              <ArrowLeft size={14} strokeWidth={2} />
              <span>Quay lại danh sách</span>
            </Link>
            <nav className="fp-crumbs" aria-label="Breadcrumb">
              <Link to="/">MiniCSKH</Link>
              <span>/</span>
              <Link to="/etickets">eTicket</Link>
              <span>/</span>
              <span className="fp-crumb-cur">Tạo phiếu mới</span>
            </nav>
          </div>
          <div className="fp-actions">
            <button type="button" className="btn gray sm" onClick={() => nav('/etickets')}>
              Hủy
            </button>
            <button type="submit" form="et-create-full-form" className="btn sm" disabled={saving}>
              <Plus size={14} strokeWidth={2.2} />
              <span>{saving ? 'Đang tạo...' : 'Tạo phiếu eTicket'}</span>
            </button>
          </div>
        </div>
        <div className="fp-title-row">
          <h1 className="fp-title-h1">Tạo mới Phiếu hỗ trợ eTicket Đa kênh</h1>
        </div>
      </div>

      <div className="fp-form-wrap">
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <form id="et-create-full-form" onSubmit={submit}>
          <div className="c360-grid-2">
            <div className="card">
              <div className="card-header">
                <h2 className="card-title">1. Thông tin Yêu cầu &amp; Nội dung</h2>
              </div>
              <div className="form-grid">
                <div style={{ gridColumn: '1 / -1' }}>
                  <label htmlFor="et-name">Tiêu đề phiếu hỗ trợ *</label>
                  <input
                    id="et-name"
                    name="ticketName"
                    value={form.ticketName}
                    onChange={(e) => setForm({ ...form, ticketName: e.target.value })}
                    placeholder="Ví dụ: Hỗ trợ xuất lại hóa đơn điện tử tháng 12..."
                    required
                    autoFocus
                  />
                </div>
                <div>
                  <label>Loại eTicket *</label>
                  <select
                    name="ticketType"
                    value={form.ticketType}
                    onChange={(e) => setForm({ ...form, ticketType: e.target.value })}
                  >
                    {ET_TYPES.map((t) => (
                      <option key={t.code} value={t.code}>
                        {t.name} ({t.code})
                      </option>
                    ))}
                  </select>
                </div>
                <div>
                  <label>Mức ưu tiên *</label>
                  <select
                    name="ticketPriority"
                    value={form.ticketPriority}
                    onChange={(e) => setForm({ ...form, ticketPriority: e.target.value })}
                  >
                    {ET_PRIORITIES.map((p) => (
                      <option key={p} value={p}>{p}</option>
                    ))}
                  </select>
                </div>
                <div>
                  <label>Kênh tiếp nhận</label>
                  <select
                    name="receptionChannel"
                    value={form.receptionChannel}
                    onChange={(e) => setForm({ ...form, receptionChannel: e.target.value })}
                  >
                    {ET_CHANNELS.map((c) => (
                      <option key={c} value={c}>{c}</option>
                    ))}
                  </select>
                </div>
                <div>
                  <label>Nguồn tạo</label>
                  <select
                    name="ticketSource"
                    value={form.ticketSource}
                    onChange={(e) => setForm({ ...form, ticketSource: e.target.value })}
                  >
                    {ET_SOURCES.map((s) => (
                      <option key={s} value={s}>{s}</option>
                    ))}
                  </select>
                </div>
                <div style={{ gridColumn: '1 / -1' }}>
                  <label>Nhãn phân loại (phân tách bằng dấu phẩy)</label>
                  <input
                    name="tags"
                    value={form.tags}
                    onChange={(e) => setForm({ ...form, tags: e.target.value })}
                    placeholder="hoa-don, vip, gap..."
                  />
                </div>
                <div style={{ gridColumn: '1 / -1' }}>
                  <label>Nội dung chi tiết (TicketDetail)</label>
                  <textarea
                    name="ticketDetail"
                    rows={5}
                    value={form.ticketDetail}
                    onChange={(e) => setForm({ ...form, ticketDetail: e.target.value })}
                    placeholder="Mô tả chi tiết yêu cầu của khách hàng..."
                  />
                </div>
              </div>
            </div>

            <div className="card">
              <div className="card-header">
                <h2 className="card-title">2. Khách hàng, Phân công &amp; SLA</h2>
              </div>
              <div className="form-grid">
                <PickerField
                  label="Khách hàng *"
                  type="customer"
                  name="customerCodeSys"
                  value={form.customerCodeSys}
                  onChange={(v) => setForm({ ...form, customerCodeSys: v, customerCode: v })}
                  onPickRow={(row) =>
                    setForm((f) => ({
                      ...f,
                      customerCodeSys: row.customerCode,
                      customerCode: row.customerCode,
                      customerName: row.customerName || '',
                      customerPhoneNo: row.phone || '',
                      customerEmail: row.email || '',
                    }))
                  }
                  required
                />
                <div>
                  <label>Tên khách hàng</label>
                  <input
                    name="customerName"
                    value={form.customerName}
                    onChange={(e) => setForm({ ...form, customerName: e.target.value })}
                  />
                </div>
                <div>
                  <label>SĐT khách hàng</label>
                  <input
                    name="customerPhoneNo"
                    value={form.customerPhoneNo}
                    onChange={(e) => setForm({ ...form, customerPhoneNo: e.target.value })}
                  />
                </div>
                <div>
                  <label>Email khách hàng</label>
                  <input
                    name="customerEmail"
                    value={form.customerEmail}
                    onChange={(e) => setForm({ ...form, customerEmail: e.target.value })}
                  />
                </div>
                <PickerField
                  label="Phòng ban xử lý *"
                  type="department"
                  name="departmentCode"
                  value={form.departmentCode}
                  onChange={(v) => setForm({ ...form, departmentCode: v })}
                  onPickRow={(row) =>
                    setForm((f) => ({
                      ...f,
                      departmentCode: row.departmentCode,
                      departmentName: row.departmentName || '',
                    }))
                  }
                  required
                />
                <PickerField
                  label="Nhân viên phụ trách *"
                  type="sysUser"
                  name="agentCode"
                  value={form.agentCode}
                  onChange={(v) => setForm({ ...form, agentCode: v })}
                  onPickRow={(row) =>
                    setForm((f) => ({ ...f, agentCode: row.userCode, agentName: row.userName || '' }))
                  }
                  required
                />
                <PickerField
                  label="SLA áp dụng (ID)"
                  type="sla"
                  name="slaid"
                  value={form.slaid}
                  onChange={(v) => setForm({ ...form, slaid: v })}
                  onPickRow={(row) => setForm((f) => ({ ...f, slaid: String(row.id || ''), ticketDeadline: 'AUTO' }))}
                />
                <div>
                  <label>Hạn xử lý (TicketDeadline) *</label>
                  <input
                    name="ticketDeadline"
                    value={form.ticketDeadline}
                    onChange={(e) => setForm({ ...form, ticketDeadline: e.target.value })}
                    required
                  />
                </div>
              </div>
            </div>
          </div>

          <div className="c360-grid-2">
            <div className="card">
              <div className="card-header">
                <h2 className="card-title">3. Người theo dõi (ET_TicketFollower)</h2>
                <div className="row">
                  <button type="button" className="btn ghost xs" onClick={() => setFollowerPickOpen(true)}>
                    + Chọn nhân viên
                  </button>
                  <button
                    type="button"
                    className="btn gray xs"
                    onClick={() => setFollowers([...followers, { agentCode: '', agentName: '', followType: 'FOLLOWER' }])}
                  >
                    + Dòng trống
                  </button>
                </div>
              </div>
              <div className="table-wrap" data-no-row-detail="true">
                <table>
                  <thead>
                    <tr>
                      <th>Mã nhân viên</th>
                      <th>Tên nhân viên</th>
                      <th>Vai trò</th>
                      <th style={{ width: 52 }}>Xóa</th>
                    </tr>
                  </thead>
                  <tbody>
                    {followers.length === 0 && (
                      <tr>
                        <td colSpan={4} className="muted center">Chưa chọn người theo dõi thêm.</td>
                      </tr>
                    )}
                    {followers.map((fl, i) => (
                      <tr key={i}>
                        <td>
                          <input
                            value={fl.agentCode}
                            onChange={(e) =>
                              setFollowers(followers.map((x, idx) => (idx === i ? { ...x, agentCode: e.target.value } : x)))
                            }
                          />
                        </td>
                        <td>
                          <input
                            value={fl.agentName}
                            onChange={(e) =>
                              setFollowers(followers.map((x, idx) => (idx === i ? { ...x, agentName: e.target.value } : x)))
                            }
                          />
                        </td>
                        <td>
                          <select
                            value={fl.followType}
                            onChange={(e) =>
                              setFollowers(followers.map((x, idx) => (idx === i ? { ...x, followType: e.target.value } : x)))
                            }
                          >
                            <option value="FOLLOWER">FOLLOWER</option>
                            <option value="CC">CC</option>
                          </select>
                        </td>
                        <td>
                          <button
                            type="button"
                            className="btn danger xs"
                            onClick={() => setFollowers(followers.filter((_, idx) => idx !== i))}
                          >
                            ×
                          </button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>

            <div className="card">
              <div className="card-header">
                <h2 className="card-title">4. Tài liệu đính kèm (ET_TicketAttachFile)</h2>
                <button
                  type="button"
                  className="btn ghost xs"
                  onClick={() => setAttachFiles([...attachFiles, { fileName: '', filePath: '', fileType: 'PDF' }])}
                >
                  + Thêm tệp
                </button>
              </div>
              <div className="table-wrap" data-no-row-detail="true">
                <table>
                  <thead>
                    <tr>
                      <th>Tên tệp</th>
                      <th>Đường dẫn / URL</th>
                      <th>Loại</th>
                      <th style={{ width: 52 }}>Xóa</th>
                    </tr>
                  </thead>
                  <tbody>
                    {attachFiles.length === 0 && (
                      <tr>
                        <td colSpan={4} className="muted center">Chưa có tệp đính kèm.</td>
                      </tr>
                    )}
                    {attachFiles.map((af, i) => (
                      <tr key={i}>
                        <td>
                          <input
                            placeholder="bien-ban.pdf"
                            value={af.fileName}
                            onChange={(e) =>
                              setAttachFiles(attachFiles.map((x, idx) => (idx === i ? { ...x, fileName: e.target.value } : x)))
                            }
                          />
                        </td>
                        <td>
                          <input
                            placeholder="/files/bien-ban.pdf"
                            value={af.filePath}
                            onChange={(e) =>
                              setAttachFiles(attachFiles.map((x, idx) => (idx === i ? { ...x, filePath: e.target.value } : x)))
                            }
                          />
                        </td>
                        <td>
                          <input
                            style={{ width: 82 }}
                            value={af.fileType}
                            onChange={(e) =>
                              setAttachFiles(attachFiles.map((x, idx) => (idx === i ? { ...x, fileType: e.target.value } : x)))
                            }
                          />
                        </td>
                        <td>
                          <button
                            type="button"
                            className="btn danger xs"
                            onClick={() => setAttachFiles(attachFiles.filter((_, idx) => idx !== i))}
                          >
                            ×
                          </button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          </div>
        </form>
      </div>

      {followerPickOpen && (
        <PopupPickerModal
          type="sysUser"
          multi
          onClose={() => setFollowerPickOpen(false)}
          onSelect={(arr) => {
            const added = arr.map((u) => ({
              agentCode: getPropCI(u, 'userCode') || '',
              agentName: getPropCI(u, 'userName') || '',
              followType: 'FOLLOWER',
            }))
            setFollowers((prev) => [...prev, ...added])
          }}
        />
      )}
    </div>
  )
}

/* ============================================================================
   2. FULL-PAGE 3-PANE ETICKET WORKSPACE (/etickets/:ticketId)
   ============================================================================ */
function EticketThreePaneWorkspace({ ticketId, currentUser }) {
  const nav = useNavigate()
  const [t, setT] = useState(null)
  const [wf, setWf] = useState(null)
  const [cust360, setCust360] = useState(null)
  const [loading, setLoading] = useState(true)
  const [msg, setMsg] = useState(null)
  const [nowTick, setNowTick] = useState(() => Date.now())

  // Inline editable ticket metadata (Left Pane)
  const [meta, setMeta] = useState({
    ticketName: '',
    ticketType: 'SUPPORT',
    ticketPriority: 'NORMAL',
    receptionChannel: 'PORTAL',
    ticketSource: 'AGENT',
    departmentCode: '',
    agentCode: '',
    agentName: '',
    ticketDeadline: '',
    remindWork: '',
    tags: '',
  })
  const [metaDirty, setMetaDirty] = useState(false)
  const [savingMeta, setSavingMeta] = useState(false)
  const [tagInput, setTagInput] = useState('')

  // Center Pane: Messages, Attachments, Split, Composer
  const [threadFilter, setThreadFilter] = useState('ALL') // ALL | PUBLIC | NOTE | PINNED
  const [composerMode, setComposerMode] = useState('PUBLIC') // NOTE | PUBLIC
  const [publicChannel, setPublicChannel] = useState('ZALO') // ZALO | EMAIL | CALL | CHAT | SMS
  const [isIncoming, setIsIncoming] = useState(false)
  const [msgText, setMsgText] = useState('')
  const [sendingMsg, setSendingMsg] = useState(false)
  const [selectedMsgs, setSelectedMsgs] = useState([])
  const [splitOpen, setSplitOpen] = useState(false)
  const [splitName, setSplitName] = useState('')

  // Attachments inline add
  const [showAttachForm, setShowAttachForm] = useState(false)
  const [attachDraft, setAttachDraft] = useState({ fileName: '', filePath: '', fileType: 'PNG', fileSize: 1024 })
  const fileInputRef = useRef(null)

  // Inline transition panel (no nested modal!)
  const [pendingTransition, setPendingTransition] = useState(null)

  // Pickers (top-level page pickers — zero modal-in-modal)
  const [followerPick, setFollowerPick] = useState(false)
  const [assignPick, setAssignPick] = useState(false)
  const [mergePick, setMergePick] = useState(false)

  // Quick CSAT note save in Right Pane
  const [evalDraft, setEvalDraft] = useState('')

  useEffect(() => {
    const timer = window.setInterval(() => setNowTick(Date.now()), 30000)
    return () => window.clearInterval(timer)
  }, [])

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) window.setTimeout(() => setMsg(null), 4500)
  }

  const load = async () => {
    setLoading(true)
    try {
      const [d, w] = await Promise.all([
        api.eticketGet(ticketId),
        api.eticketWorkflow(ticketId).catch(() => null),
      ])
      setT(d)
      setWf(w)
      setMeta({
        ticketName: d.ticketName || '',
        ticketType: d.ticketType || 'SUPPORT',
        ticketPriority: d.ticketPriority || 'NORMAL',
        receptionChannel: d.receptionChannel || 'PORTAL',
        ticketSource: d.ticketSource || 'AGENT',
        departmentCode: d.departmentCode || '',
        agentCode: d.agentCode || '',
        agentName: d.agentName || '',
        ticketDeadline: d.ticketDeadline || '',
        remindWork: d.remindWork || '',
        tags: d.tags || '',
      })
      setMetaDirty(false)
      setEvalDraft(d.ticketEvaluate || '')
      setSplitName(`${d.ticketName || ticketId} (Tách)`)

      const custCode = d.customerCode || d.customerCodeSys
      if (custCode) {
        api.customer360(custCode).then(setCust360).catch(() => setCust360(null))
      } else {
        setCust360(null)
      }
    } catch (e) {
      setMsg({ ok: false, text: e.message })
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    setSelectedMsgs([])
    setPendingTransition(null)
    setSplitOpen(false)
    load()
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [ticketId])

  useVinaPageExport({
    screenKey: `eticket-detail-${ticketId}`,
    title: t ? `${t.ticketID} — ${t.ticketName}` : `Chi tiết eTicket ${ticketId}`,
    onExportPdf: () => api.exportTicketSlipPdf(ticketId),
  })

  const runAction = async (fn, okText) => {
    try {
      await fn()
      flash(true, okText)
      await load()
    } catch (e) {
      flash(false, e.message)
    }
  }

  const saveMeta = async (e) => {
    if (e) e.preventDefault()
    if (!meta.ticketName.trim()) {
      flash(false, 'Tiêu đề phiếu không được để trống.')
      return
    }
    setSavingMeta(true)
    try {
      await api.eticketUpdate(ticketId, {
        ticketName: meta.ticketName.trim(),
        ticketType: meta.ticketType,
        ticketPriority: meta.ticketPriority,
        receptionChannel: meta.receptionChannel,
        ticketSource: meta.ticketSource,
        departmentCode: meta.departmentCode,
        agentCode: meta.agentCode,
        agentName: meta.agentName,
        ticketDeadline: meta.ticketDeadline,
        remindWork: meta.remindWork,
        tags: meta.tags,
      })
      flash(true, 'Đã lưu cập nhật thông tin eTicket.')
      await load()
    } catch (ex) {
      flash(false, ex.message)
    } finally {
      setSavingMeta(false)
    }
  }

  const tagList = useMemo(
    () =>
      String(meta.tags || '')
        .split(',')
        .map((s) => s.trim())
        .filter(Boolean),
    [meta.tags]
  )

  const addTag = () => {
    const clean = tagInput.trim()
    if (!clean) return
    if (tagList.some((x) => x.toLowerCase() === clean.toLowerCase())) {
      setTagInput('')
      return
    }
    const nextTags = [...tagList, clean].join(', ')
    setMeta((m) => ({ ...m, tags: nextTags }))
    setMetaDirty(true)
    setTagInput('')
  }

  const removeTag = (val) => {
    const nextTags = tagList.filter((x) => x !== val).join(', ')
    setMeta((m) => ({ ...m, tags: nextTags }))
    setMetaDirty(true)
  }

  const startTransition = (targetStatus) => {
    if (targetStatus === 'SOLVED') {
      const firstCode = wf?.resolutionCodes?.[0]?.resolutionCode || 'RES_FIXED_CONFIG'
      const firstCat = wf?.resolutionCodes?.[0]?.rootCauseCategory || 'USER_GUIDE'
      setPendingTransition({ targetStatus, resolutionCode: firstCode, rootCauseCode: firstCat, reason: '' })
      return
    }
    if (['ONHOLD', 'ONHOLD_CUSTOMER', 'ONHOLD_3RD', 'ESCALATED', 'REOPENED', 'CANCEL', 'CANCELLED'].includes(targetStatus)) {
      setPendingTransition({ targetStatus, resolutionCode: '', rootCauseCode: '', reason: '' })
      return
    }
    runAction(() => api.eticketTransition(ticketId, { targetStatus }), `Đã chuyển trạng thái sang ${targetStatus}.`)
  }

  const confirmTransition = async () => {
    if (!pendingTransition) return
    const payload = { ...pendingTransition }
    setPendingTransition(null)
    await runAction(
      () => api.eticketTransition(ticketId, payload),
      `Đã chuyển ${ticketId} sang ${payload.targetStatus}.`
    )
  }

  const sendMessage = async () => {
    if (!msgText.trim() || sendingMsg) return
    setSendingMsg(true)
    try {
      const convType = composerMode === 'NOTE' ? 'NOTE' : publicChannel
      await api.eticketAddMsg(ticketId, {
        convMessageType: convType,
        channelId: convType,
        detail: msgText.trim(),
        isIncoming: composerMode === 'NOTE' ? false : isIncoming,
        agentName: currentUser?.userName || 'Chuyên viên CSKH',
      })
      setMsgText('')
      flash(true, composerMode === 'NOTE' ? 'Đã lưu ghi chú nội bộ.' : `Đã gửi phản hồi qua kênh ${publicChannel}.`)
      await load()
    } catch (e) {
      flash(false, e.message)
    } finally {
      setSendingMsg(false)
    }
  }

  const handleAttachFilePick = async (e) => {
    const f = e.target.files?.[0]
    if (!f) return
    const ext = (f.name.split('.').pop() || 'FILE').toUpperCase()
    try {
      const fd = new FormData()
      fd.append('file', f)
      const res = await fetch('/api/v1/files/upload', { method: 'POST', body: fd, credentials: 'same-origin' })
      const data = await res.json().catch(() => ({}))
      if (res.ok && data.ok && data.url) {
        setAttachDraft({
          fileName: data.fileName || f.name,
          filePath: data.url,
          fileType: ext,
          fileSize: data.sizeBytes || f.size,
        })
        const where = data.storage === 'cloudflare-r2' ? 'Cloudflare R2 CDN' : 'máy chủ'
        flash(true, `Đã lưu tệp "${data.fileName || f.name}" lên ${where} — nhấn Lưu tệp đính kèm.`)
        return
      }
      flash(false, data.error || 'Không tải được tệp lên máy chủ.')
    } catch {
      if (f.type.startsWith('image/') && f.size <= 1500000) {
        const reader = new FileReader()
        reader.onload = () => {
          setAttachDraft({
            fileName: f.name,
            filePath: String(reader.result || ''),
            fileType: ext,
            fileSize: f.size,
          })
        }
        reader.readAsDataURL(f)
      } else {
        flash(false, 'Lỗi kết nối khi tải tệp lên máy chủ.')
      }
    }
  }

  const submitAttach = async (e) => {
    e.preventDefault()
    if (!attachDraft.fileName.trim()) {
      flash(false, 'Vui lòng nhập hoặc chọn tệp đính kèm.')
      return
    }
    await runAction(
      () =>
        api.eticketAddAttach(ticketId, {
          fileName: attachDraft.fileName.trim(),
          filePath: attachDraft.filePath.trim() || `/uploads/${attachDraft.fileName.trim()}`,
          fileType: attachDraft.fileType || 'FILE',
          fileSize: Number(attachDraft.fileSize) || 1024,
        }),
      `Đã đính kèm tệp ${attachDraft.fileName.trim()}.`
    )
    setAttachDraft({ fileName: '', filePath: '', fileType: 'PNG', fileSize: 1024 })
    setShowAttachForm(false)
  }

  const slaInfo = useMemo(() => computeSlaCountdown(t, wf, nowTick), [t, wf, nowTick])

  const filteredMessages = useMemo(() => {
    const list = t?.messages || []
    if (threadFilter === 'NOTE') return list.filter((m) => String(m.convMessageType || '').toUpperCase() === 'NOTE')
    if (threadFilter === 'PUBLIC') return list.filter((m) => String(m.convMessageType || '').toUpperCase() !== 'NOTE')
    if (threadFilter === 'PINNED') return list.filter((m) => Boolean(m.isPin))
    return list
  }, [t?.messages, threadFilter])

  const linkedCustCode = cust360?.customer?.customerCode || t?.customerCode || t?.customerCodeSys || ''
  const linkedCustName = cust360?.customer?.customerName || t?.customerName || linkedCustCode || 'Khách hàng'
  const recentTickets = (cust360?.etTickets || []).slice(0, 6)

  return (
    <div className="et-shell">
      {/* ── TOP HEADER BAR: Breadcrumb + Back + SLA Countdown + Quick Transitions + Print A4 ── */}
      <div className="fp-header">
        <div className="fp-header-top">
          <div className="fp-breadcrumb-row">
            <Link to="/etickets" className="fp-back-btn">
              <ArrowLeft size={14} strokeWidth={2} />
              <span>Quay lại danh sách</span>
            </Link>
            <nav className="fp-crumbs" aria-label="Breadcrumb">
              <Link to="/">MiniCSKH</Link>
              <span>/</span>
              <Link to="/etickets">eTicket</Link>
              <span>/</span>
              <span className="fp-crumb-cur mono">{t?.ticketID || ticketId}</span>
            </nav>
          </div>

          <div className="fp-actions">
            <span className={`fp-sla-chip ${slaInfo.tone}`} title={`Hạn SLA: ${t?.ticketDeadline || '—'}`}>
              <Clock size={13} strokeWidth={2.1} />
              <span>{slaInfo.label}</span>
            </span>

            <button
              type="button"
              className="btn ghost sm"
              onClick={() => api.exportTicketSlipPdf(ticketId).catch((e) => flash(false, e.message))}
              title="Xem trước & In phiếu eTicket chuẩn A4"
            >
              <Printer size={14} strokeWidth={1.9} />
              <span>In phiếu A4</span>
            </button>
            <button
              type="button"
              className="btn ghost sm"
              onClick={() => runAction(() => api.eticketCalcSla(ticketId, t?.slaid), 'Đã tính lại thời gian xử lý SLA.')}
            >
              <Calculator size={14} strokeWidth={1.9} />
              <span>Tính SLA</span>
            </button>
            <button type="button" className="btn ghost sm" onClick={() => setMergePick(true)}>
              <GitMerge size={14} strokeWidth={1.9} />
              <span>Gộp phiếu</span>
            </button>
            <button
              type="button"
              className="btn danger sm"
              onClick={async () => {
                if (!window.confirm(`Xóa phiếu eTicket ${ticketId}?`)) return
                try {
                  await api.eticketDelete(ticketId, true)
                  nav('/etickets')
                } catch (e) {
                  flash(false, e.message)
                }
              }}
            >
              <Trash2 size={14} strokeWidth={1.9} />
              <span>Xóa</span>
            </button>
          </div>
        </div>

        <div className="fp-title-row">
          <div className="fp-title-main">
            <span className="mono" style={{ fontWeight: 800, color: '#00703c', fontSize: 15 }}>
              {t?.ticketID || ticketId}
            </span>
            <h1 className="fp-title-h1">{t?.ticketName || (loading ? 'Đang tải phiếu eTicket...' : ticketId)}</h1>
            {t && <SkyTicketStatusPill status={t.ticketStatus} />}
            {t && <StatusBadge value={t.ticketPriority} />}
            {t?.ticketType && <span className="pill">{t.ticketType}</span>}
          </div>
        </div>

        {/* Quick Status Transitions */}
        {wf?.allowedNextStatuses?.length > 0 && (
          <div className="fp-transitions-bar">
            <span className="fp-transitions-label">Chuyển trạng thái nhanh:</span>
            {wf.allowedNextStatuses.map((st) => (
              <button
                key={st}
                type="button"
                className={`btn xs ${
                  st === 'SOLVED'
                    ? 'success'
                    : st === 'ESCALATED' || st === 'REOPENED'
                    ? 'warning'
                    : st.startsWith('CANCEL')
                    ? 'danger'
                    : 'ghost'
                }`}
                onClick={() => startTransition(st)}
              >
                → {st}
              </button>
            ))}
            {t?.surveyToken && (
              <a
                className="btn ghost xs"
                style={{ marginLeft: 'auto' }}
                href={`/#/survey/${t.surveyToken}`}
                target="_blank"
                rel="noreferrer"
              >
                Khảo sát CSAT/NPS <ExternalLink size={12} />
              </a>
            )}
          </div>
        )}

        {/* Inline Transition Confirmation Panel (zero nested popups) */}
        {pendingTransition && (
          <div className="et-inline-panel">
            <div className="row" style={{ justifyContent: 'space-between', marginBottom: 8 }}>
              <strong style={{ color: '#00703c', fontSize: 13 }}>
                Xác nhận chuyển {ticketId} → {pendingTransition.targetStatus}
              </strong>
              <button type="button" className="btn ghost xs" onClick={() => setPendingTransition(null)}>
                <X size={13} /> Đóng
              </button>
            </div>
            {pendingTransition.targetStatus === 'SOLVED' && (
              <div className="form-grid" style={{ marginBottom: 10 }}>
                <div>
                  <label>Mã giải pháp (ResolutionCode) *</label>
                  <select
                    value={pendingTransition.resolutionCode}
                    onChange={(e) => {
                      const rc = (wf?.resolutionCodes || []).find((x) => x.resolutionCode === e.target.value)
                      setPendingTransition({
                        ...pendingTransition,
                        resolutionCode: e.target.value,
                        rootCauseCode: rc?.rootCauseCategory || pendingTransition.rootCauseCode,
                      })
                    }}
                  >
                    {(wf?.resolutionCodes || []).map((r) => (
                      <option key={r.resolutionCode} value={r.resolutionCode}>
                        {r.resolutionCode} — {r.resolutionName}
                      </option>
                    ))}
                  </select>
                </div>
                <div>
                  <label>Mã nguyên nhân gốc (RootCauseCode) *</label>
                  <input
                    value={pendingTransition.rootCauseCode}
                    onChange={(e) =>
                      setPendingTransition({ ...pendingTransition, rootCauseCode: e.target.value })
                    }
                  />
                </div>
              </div>
            )}
            <div className="row" style={{ alignItems: 'flex-end' }}>
              <div style={{ flex: 1, minWidth: 240 }}>
                <label>
                  Ghi chú / Lý do chuyển trạng thái{' '}
                  {['REOPENED', 'CANCEL', 'CANCELLED'].includes(pendingTransition.targetStatus) ? '*' : ''}
                </label>
                <input
                  value={pendingTransition.reason}
                  onChange={(e) => setPendingTransition({ ...pendingTransition, reason: e.target.value })}
                  placeholder="Nhập lý do xử lý..."
                />
              </div>
              <button type="button" className="btn sm" onClick={confirmTransition}>
                <CheckCircle2 size={14} /> Xác nhận chuyển
              </button>
            </div>
          </div>
        )}
      </div>

      {msg && (
        <div style={{ padding: '10px 18px 0' }}>
          <Flash msg={msg} onClose={() => setMsg(null)} />
        </div>
      )}

      {!t && loading ? (
        <div className="c360-body">
          <div className="card">
            <div className="skel" style={{ width: '40%', height: 20, marginBottom: 12 }} />
            <div className="skel" style={{ width: '100%', height: 120 }} />
          </div>
        </div>
      ) : !t ? (
        <div className="c360-body">
          <div className="card center" style={{ padding: 36 }}>
            <p className="muted" style={{ marginBottom: 12 }}>Không tìm thấy phiếu eTicket <b>{ticketId}</b>.</p>
            <Link to="/etickets" className="btn sm">← Về danh sách eTicket</Link>
          </div>
        </div>
      ) : (
        /* ── 3-PANE AGENT WORKSPACE ── */
        <div className="et-3pane">
          {/* ── LEFT PANE: Ticket Metadata, SLA Stepper, Assignee, Followers, Tags ── */}
          <aside className="et-pane et-pane-left" aria-label="Thông tin phiếu eTicket">
            <div className="et-card">
              <div className="et-card-head">
                <span>Tiến trình SLA</span>
                <span className="mono" style={{ fontSize: 11.5, color: '#00703c' }}>
                  Hạng {t.slaLevel || 'A'}
                </span>
              </div>
              <div className="et-vstepper" aria-label="Các bước quy trình xử lý SLA">
                {ET_WORKFLOW_STEPS.map((label, idx) => {
                  const cur = resolveEtStepIndex(t.ticketStatus)
                  const state = idx < cur ? 'done' : idx === cur ? 'active' : ''
                  return (
                    <div key={label} className={`et-vstep ${state}`}>
                      <span className="et-vstep-dot">{idx < cur ? '✓' : idx + 1}</span>
                      <span className="et-vstep-label">{label}</span>
                    </div>
                  )
                })}
              </div>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 6, fontSize: 12 }}>
                <div className="dl-item" style={{ padding: '6px 8px' }}>
                  <span className="k">Phản hồi đầu</span>
                  <span className="v mono">{t.firstResTime || 0}p</span>
                </div>
                <div className="dl-item" style={{ padding: '6px 8px' }}>
                  <span className="k">Xử lý thực tế</span>
                  <span className="v mono">{t.processTime || 0}p</span>
                </div>
              </div>
            </div>

            <form className="et-card" onSubmit={saveMeta}>
              <div className="et-card-head">
                <span>Thuộc tính &amp; Phân công</span>
                {metaDirty && (
                  <button type="submit" className="btn xs" disabled={savingMeta}>
                    <Save size={12} /> {savingMeta ? 'Đang lưu...' : 'Lưu'}
                  </button>
                )}
              </div>

              <div className="et-field-stack">
                <div>
                  <label>Tiêu đề eTicket</label>
                  <input
                    value={meta.ticketName}
                    onChange={(e) => {
                      setMeta({ ...meta, ticketName: e.target.value })
                      setMetaDirty(true)
                    }}
                  />
                </div>
                <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 8 }}>
                  <div>
                    <label>Loại phiếu</label>
                    <select
                      value={meta.ticketType}
                      onChange={(e) => {
                        setMeta({ ...meta, ticketType: e.target.value })
                        setMetaDirty(true)
                      }}
                    >
                      {ET_TYPES.map((tp) => (
                        <option key={tp.code} value={tp.code}>{tp.name}</option>
                      ))}
                    </select>
                  </div>
                  <div>
                    <label>Mức ưu tiên</label>
                    <select
                      value={meta.ticketPriority}
                      onChange={(e) => {
                        setMeta({ ...meta, ticketPriority: e.target.value })
                        setMetaDirty(true)
                      }}
                    >
                      {ET_PRIORITIES.map((p) => (
                        <option key={p} value={p}>{p}</option>
                      ))}
                    </select>
                  </div>
                </div>

                <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 8 }}>
                  <div>
                    <label>Kênh tiếp nhận</label>
                    <select
                      value={meta.receptionChannel}
                      onChange={(e) => {
                        setMeta({ ...meta, receptionChannel: e.target.value })
                        setMetaDirty(true)
                      }}
                    >
                      {ET_CHANNELS.map((c) => (
                        <option key={c} value={c}>{c}</option>
                      ))}
                    </select>
                  </div>
                  <div>
                    <label>Nguồn tạo</label>
                    <select
                      value={meta.ticketSource}
                      onChange={(e) => {
                        setMeta({ ...meta, ticketSource: e.target.value })
                        setMetaDirty(true)
                      }}
                    >
                      {ET_SOURCES.map((s) => (
                        <option key={s} value={s}>{s}</option>
                      ))}
                    </select>
                  </div>
                </div>

                <div>
                  <label>Phòng ban xử lý</label>
                  <input
                    value={meta.departmentCode}
                    onChange={(e) => {
                      setMeta({ ...meta, departmentCode: e.target.value })
                      setMetaDirty(true)
                    }}
                  />
                </div>

                <div>
                  <div className="row" style={{ justifyContent: 'space-between', marginBottom: 2 }}>
                    <label style={{ margin: 0 }}>Chuyên viên phụ trách</label>
                    <button type="button" className="sky-link-xs" onClick={() => setAssignPick(true)}>
                      Chọn lại
                    </button>
                  </div>
                  <input
                    value={meta.agentName || meta.agentCode}
                    readOnly
                    style={{ background: '#f9fafb', cursor: 'pointer' }}
                    onClick={() => setAssignPick(true)}
                  />
                </div>

                <div>
                  <label>Hạn xử lý SLA</label>
                  <input
                    className="mono"
                    value={meta.ticketDeadline}
                    onChange={(e) => {
                      setMeta({ ...meta, ticketDeadline: e.target.value })
                      setMetaDirty(true)
                    }}
                  />
                </div>

                <div>
                  <label>Nhắc việc (RemindWork)</label>
                  <input
                    value={meta.remindWork}
                    placeholder="Ghi chú nhắc việc nội bộ..."
                    onChange={(e) => {
                      setMeta({ ...meta, remindWork: e.target.value })
                      setMetaDirty(true)
                    }}
                  />
                </div>

                {/* Tags */}
                <div>
                  <label>
                    <Tag size={11} style={{ verticalAlign: -1, marginRight: 4 }} />
                    Nhãn phân loại ({tagList.length})
                  </label>
                  <div className="row" style={{ gap: 5, marginBottom: 6 }}>
                    {tagList.length === 0 && <span className="muted" style={{ fontSize: 11.5 }}>Chưa gắn nhãn.</span>}
                    {tagList.map((tg) => (
                      <span key={tg} className="badge primary">
                        #{tg}
                        <button
                          type="button"
                          onClick={() => removeTag(tg)}
                          style={{ border: 'none', background: 'none', color: 'inherit', cursor: 'pointer', padding: 0, marginLeft: 3 }}
                          aria-label={`Gỡ nhãn ${tg}`}
                        >
                          ×
                        </button>
                      </span>
                    ))}
                  </div>
                  <div className="row" style={{ gap: 5 }}>
                    <input
                      style={{ flex: 1 }}
                      value={tagInput}
                      onChange={(e) => setTagInput(e.target.value)}
                      onKeyDown={(e) => {
                        if (e.key === 'Enter') {
                          e.preventDefault()
                          addTag()
                        }
                      }}
                      placeholder="Thêm nhãn..."
                    />
                    <button type="button" className="btn ghost xs" onClick={addTag}>
                      + Thêm
                    </button>
                  </div>
                </div>

                <button type="submit" className="btn sm" disabled={savingMeta || !metaDirty} style={{ width: '100%' }}>
                  <Save size={14} /> {savingMeta ? 'Đang lưu...' : metaDirty ? 'Lưu thay đổi phiếu' : 'Đã đồng bộ'}
                </button>
              </div>
            </form>

            {/* Followers */}
            <div className="et-card">
              <div className="et-card-head">
                <span>
                  <Users size={13} style={{ verticalAlign: -2, marginRight: 5 }} />
                  Người theo dõi ({t.followers?.length || 0})
                </span>
                <button type="button" className="btn ghost xs" onClick={() => setFollowerPick(true)}>
                  + Thêm
                </button>
              </div>
              <div className="row" style={{ gap: 6 }}>
                {(t.followers || []).length === 0 && (
                  <span className="muted" style={{ fontSize: 12 }}>Chưa có người theo dõi phối hợp.</span>
                )}
                {(t.followers || []).map((f) => (
                  <span key={f.id} className="pill">
                    {f.agentName || f.agentCode} ({f.followType})
                    <button
                      type="button"
                      style={{ border: 'none', background: 'none', cursor: 'pointer', color: 'var(--danger)', padding: 0, marginLeft: 3 }}
                      onClick={() => runAction(() => api.eticketDelFollower(ticketId, f.id), 'Đã gỡ người theo dõi.')}
                      aria-label={`Gỡ ${f.agentName || f.agentCode}`}
                    >
                      ×
                    </button>
                  </span>
                ))}
              </div>
            </div>

            {(t.resolutionCode || t.rootCauseCode) && (
              <div className="et-card">
                <div className="et-card-head">
                  <span>Giải pháp &amp; Nguyên nhân gốc</span>
                </div>
                <div style={{ fontSize: 12.5, display: 'grid', gap: 6 }}>
                  <div><span className="muted">Mã giải pháp:</span> <b className="mono">{t.resolutionCode || '—'}</b></div>
                  <div><span className="muted">Nguyên nhân gốc:</span> <b className="mono">{t.rootCauseCode || '—'}</b></div>
                </div>
              </div>
            )}
          </aside>

          {/* ── CENTER PANE: Description, Attachments (Click-to-Zoom), Message Thread & Rich Composer ── */}
          <section className="et-pane et-pane-center" aria-label="Luồng trao đổi đa kênh">
            {/* Ticket Description */}
            <div className="et-card">
              <div className="et-card-head">
                <span>Nội dung yêu cầu ban đầu</span>
                <span className="muted mono" style={{ fontSize: 11.5 }}>
                  Tạo lúc: {t.createDTimeUTC || '—'} · bởi {t.createBy || 'system'}
                </span>
              </div>
              <div style={{ fontSize: 13, color: '#1f2937', whiteSpace: 'pre-wrap', lineHeight: 1.55 }}>
                {t.ticketDetail || 'Không có mô tả chi tiết bổ sung.'}
              </div>
            </div>

            {/* Attachments with Click-to-Zoom */}
            <div className="et-card">
              <div className="et-card-head">
                <span>
                  <Paperclip size={13} style={{ verticalAlign: -2, marginRight: 5 }} />
                  Tệp đính kèm ({t.attachFiles?.length || 0})
                </span>
                <button
                  type="button"
                  className="btn ghost xs"
                  onClick={() => setShowAttachForm((v) => !v)}
                >
                  <Plus size={12} /> {showAttachForm ? 'Đóng' : 'Đính kèm tệp'}
                </button>
              </div>

              {showAttachForm && (
                <form onSubmit={submitAttach} className="et-inline-panel" style={{ marginBottom: 10, marginTop: 0 }}>
                  <div className="form-grid" style={{ marginBottom: 8 }}>
                    <div>
                      <label>Chọn ảnh/tệp từ máy (hỗ trợ Zoom ảnh)</label>
                      <input ref={fileInputRef} type="file" onChange={handleAttachFilePick} />
                    </div>
                    <div>
                      <label>Tên tệp *</label>
                      <input
                        value={attachDraft.fileName}
                        onChange={(e) => setAttachDraft({ ...attachDraft, fileName: e.target.value })}
                        placeholder="chup-man-hinh.png"
                        required
                      />
                    </div>
                    <div>
                      <label>Đường dẫn / URL</label>
                      <input
                        value={attachDraft.filePath}
                        onChange={(e) => setAttachDraft({ ...attachDraft, filePath: e.target.value })}
                        placeholder="/uploads/chup-man-hinh.png"
                      />
                    </div>
                    <div>
                      <label>Loại tệp</label>
                      <input
                        value={attachDraft.fileType}
                        onChange={(e) => setAttachDraft({ ...attachDraft, fileType: e.target.value })}
                        placeholder="PNG / PDF"
                      />
                    </div>
                  </div>
                  <div className="row" style={{ justifyContent: 'flex-end' }}>
                    <button type="button" className="btn gray xs" onClick={() => setShowAttachForm(false)}>Hủy</button>
                    <button type="submit" className="btn xs">Lưu tệp đính kèm</button>
                  </div>
                </form>
              )}

              {(t.attachFiles || []).length === 0 ? (
                <div className="muted" style={{ fontSize: 12.5 }}>
                  Chưa có tệp đính kèm. Nhấn &ldquo;Đính kèm tệp&rdquo; để thêm ảnh chụp màn hình hoặc tài liệu đối chiếu.
                </div>
              ) : (
                <div className="et-attach-grid">
                  {(t.attachFiles || []).map((af) => {
                    const isImg = isPreviewableImage(af)
                    const isAudio = isPreviewableAudio(af)
                    const { viewUrl, downloadUrl } = resolveAttachUrls(af)
                    return (
                      <div key={af.id} className="et-attach-item">
                        {isImg ? (
                          <img
                            src={viewUrl}
                            alt={af.fileName}
                            data-zoomable="1"
                            data-zoom-title={af.fileName}
                            data-zoom-subtitle={`eTicket ${t.ticketID} · ${af.fileType || 'IMG'}`}
                            className="et-attach-thumb"
                            onClick={() =>
                              openVinaMediaZoom({
                                src: viewUrl,
                                title: af.fileName,
                                subtitle: `eTicket ${t.ticketID}`,
                                kind: 'image',
                              })
                            }
                          />
                        ) : isAudio ? (
                          <div style={{ padding: '6px 4px', borderRadius: 8, background: '#ffffff', border: '1px solid var(--border)' }}>
                            <audio controls src={viewUrl} style={{ width: '100%', height: 32 }} />
                          </div>
                        ) : (
                          <a
                            href={viewUrl}
                            target="_blank"
                            rel="noreferrer"
                            title={`Mở xem tệp ${af.fileName}`}
                            style={{
                              height: 54,
                              borderRadius: 8,
                              background: '#ffffff',
                              border: '1px solid var(--border)',
                              display: 'flex',
                              alignItems: 'center',
                              justifyContent: 'center',
                              gap: 6,
                              color: '#00703c',
                              fontWeight: 700,
                              fontSize: 12,
                              textDecoration: 'none',
                            }}
                          >
                            <FileText size={16} />
                            <span>{af.fileType || 'FILE'} · Xem</span>
                          </a>
                        )}
                        <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', gap: 6 }}>
                          <span
                            title={af.fileName}
                            style={{ fontSize: 12, fontWeight: 600, overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}
                          >
                            {af.fileName}
                          </span>
                          <div className="row" style={{ gap: 4, flexWrap: 'nowrap' }}>
                            {isImg ? (
                              <button
                                type="button"
                                className="sky-row-ico"
                                title="Phóng to ảnh"
                                onClick={() =>
                                  openVinaMediaZoom({
                                    src: viewUrl,
                                    title: af.fileName,
                                    subtitle: `eTicket ${t.ticketID}`,
                                    kind: 'image',
                                  })
                                }
                              >
                                <ZoomIn size={13} />
                              </button>
                            ) : viewUrl ? (
                              <a
                                href={viewUrl}
                                target="_blank"
                                rel="noreferrer"
                                className="sky-row-ico"
                                title="Mở xem tệp ở tab mới"
                              >
                                <ExternalLink size={13} />
                              </a>
                            ) : null}
                            {downloadUrl && (
                              <a
                                href={downloadUrl}
                                download={af.fileName || true}
                                className="sky-row-ico"
                                title="Tải tệp xuống"
                              >
                                <Download size={13} />
                              </a>
                            )}
                            <button
                              type="button"
                              className="sky-row-ico danger"
                              title="Xóa tệp đính kèm"
                              onClick={() => runAction(() => api.eticketDelAttach(ticketId, af.id), 'Đã xóa tệp đính kèm.')}
                            >
                              <Trash2 size={13} />
                            </button>
                          </div>
                        </div>
                      </div>
                    )
                  })}
                </div>
              )}
            </div>

            {/* Message Thread */}
            <div className="et-card" style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
              <div className="et-thread-bar">
                <div className="row" style={{ gap: 8 }}>
                  <strong style={{ fontSize: 13 }}>
                    <MessageSquare size={14} style={{ verticalAlign: -2, marginRight: 5, color: '#00703c' }} />
                    Luồng trao đổi đa kênh ({t.messages?.length || 0})
                  </strong>
                  <div className="sky-seg" role="tablist" aria-label="Lọc luồng trao đổi">
                    {[
                      { k: 'ALL', l: 'Tất cả' },
                      { k: 'PUBLIC', l: 'Phản hồi KH' },
                      { k: 'NOTE', l: 'Ghi chú nội bộ' },
                      { k: 'PINNED', l: 'Đã ghim' },
                    ].map((tabItem) => (
                      <button
                        key={tabItem.k}
                        type="button"
                        className={`sky-seg-btn ${threadFilter === tabItem.k ? 'active' : ''}`}
                        onClick={() => setThreadFilter(tabItem.k)}
                      >
                        {tabItem.l}
                      </button>
                    ))}
                  </div>
                </div>

                {selectedMsgs.length > 0 && (
                  <button
                    type="button"
                    className="btn warning xs"
                    onClick={() => setSplitOpen((v) => !v)}
                  >
                    <Scissors size={12} /> Tách {selectedMsgs.length} tin sang Ticket mới
                  </button>
                )}
              </div>

              {splitOpen && selectedMsgs.length > 0 && (
                <div className="et-inline-panel" style={{ marginTop: 0 }}>
                  <div className="row" style={{ alignItems: 'flex-end' }}>
                    <div style={{ flex: 1, minWidth: 220 }}>
                      <label>Tiêu đề phiếu eTicket tách mới *</label>
                      <input
                        value={splitName}
                        onChange={(e) => setSplitName(e.target.value)}
                        placeholder="Nhập tiêu đề phiếu tách..."
                      />
                    </div>
                    <button type="button" className="btn gray sm" onClick={() => setSplitOpen(false)}>Hủy</button>
                    <button
                      type="button"
                      className="btn sm"
                      disabled={!splitName.trim()}
                      onClick={async () => {
                        const title = splitName.trim()
                        setSplitOpen(false)
                        await runAction(
                          () => api.eticketSplit(ticketId, selectedMsgs, title),
                          'Đã tách tin nhắn sang phiếu eTicket mới!'
                        )
                        setSelectedMsgs([])
                      }}
                    >
                      Xác nhận tách
                    </button>
                  </div>
                </div>
              )}

              <div className="et-thread-list">
                {filteredMessages.length === 0 && (
                  <div className="muted center" style={{ padding: 20 }}>
                    Chưa có nội dung trao đổi trong bộ lọc này.
                  </div>
                )}
                {filteredMessages.map((m) => {
                  const isNote = String(m.convMessageType || '').toUpperCase() === 'NOTE'
                  const isOut = !isNote && !m.isIncoming
                  return (
                    <div
                      key={m.id}
                      className={`et-msg-card ${isNote ? 'is-note' : isOut ? 'is-outgoing' : ''} ${m.isPin ? 'is-pinned' : ''}`}
                    >
                      <div className="et-msg-head">
                        <input
                          type="checkbox"
                          checked={selectedMsgs.includes(m.id)}
                          onChange={(e) =>
                            setSelectedMsgs((prev) =>
                              e.target.checked ? [...prev, m.id] : prev.filter((x) => x !== m.id)
                            )
                          }
                          title="Chọn tin để tách phiếu"
                        />
                        <b>{m.agentName || m.userId || (m.isIncoming ? linkedCustName : 'Hệ thống')}</b>
                        <span className={`badge ${isNote ? 'warning' : m.isIncoming ? 'info' : 'primary'}`}>
                          {isNote ? 'Ghi chú nội bộ' : `${m.convMessageType || 'CHAT'} · ${m.isIncoming ? 'Khách gửi' : 'CSKH trả lời'}`}
                        </span>
                        {m.isPin && <span className="badge primary">Đã ghim</span>}
                        <span className="muted mono" style={{ fontSize: 11.5 }}>
                          {m.createDTimeUTC || m.msgDTime || ''}
                        </span>
                        <div className="sp" />
                        <button
                          type="button"
                          className="btn ghost xs"
                          onClick={() => runAction(() => api.eticketPinMsg(ticketId, m.id), 'Đã cập nhật ghim tin nhắn.')}
                        >
                          <Pin size={11} /> {m.isPin ? 'Bỏ ghim' : 'Ghim'}
                        </button>
                      </div>
                      <div className="et-msg-body">{m.detail}</div>
                    </div>
                  )
                })}
              </div>
            </div>

            {/* Rich Reply Composer: Internal Note vs Public Reply (Zalo / Email / Call / Chat / SMS) */}
            <div className="et-composer">
              <div className="et-composer-tabs">
                <div className="sky-seg" role="tablist" aria-label="Chế độ soạn thảo">
                  <button
                    type="button"
                    className={`sky-seg-btn ${composerMode === 'PUBLIC' ? 'active' : ''}`}
                    onClick={() => setComposerMode('PUBLIC')}
                  >
                    Phản hồi công khai
                  </button>
                  <button
                    type="button"
                    className={`sky-seg-btn ${composerMode === 'NOTE' ? 'active' : ''}`}
                    onClick={() => setComposerMode('NOTE')}
                  >
                    Ghi chú nội bộ (NOTE)
                  </button>
                </div>

                {composerMode === 'PUBLIC' && (
                  <div className="row" style={{ gap: 8 }}>
                    <select
                      aria-label="Kênh phản hồi công khai"
                      style={{ width: 120, height: 28, padding: '0 8px', fontSize: 12 }}
                      value={publicChannel}
                      onChange={(e) => setPublicChannel(e.target.value)}
                    >
                      <option value="ZALO">Zalo OA</option>
                      <option value="EMAIL">Email</option>
                      <option value="CALL">Nhật ký Cuộc gọi</option>
                      <option value="CHAT">Live Chat</option>
                      <option value="SMS">SMS</option>
                    </select>
                    <label className="row" style={{ margin: 0, fontSize: 12, whiteSpace: 'nowrap' }}>
                      <input
                        type="checkbox"
                        checked={isIncoming}
                        onChange={(e) => setIsIncoming(e.target.checked)}
                      />
                      <span>Ghi nhận tin khách gửi</span>
                    </label>
                  </div>
                )}
              </div>

              <div className="et-composer-body">
                <div className="et-canned-row">
                  <span className="muted" style={{ fontSize: 11.5 }}>Mẫu nhanh:</span>
                  {CANNED_REPLIES.map((tpl) => (
                    <button
                      key={tpl.label}
                      type="button"
                      className="et-canned-chip"
                      onClick={() => setMsgText((prev) => (prev ? `${prev}\n${tpl.text}` : tpl.text))}
                    >
                      + {tpl.label}
                    </button>
                  ))}
                </div>

                <textarea
                  rows={3}
                  value={msgText}
                  onChange={(e) => setMsgText(e.target.value)}
                  onKeyDown={(e) => {
                    if ((e.ctrlKey || e.metaKey) && e.key === 'Enter') {
                      e.preventDefault()
                      sendMessage()
                    }
                  }}
                  placeholder={
                    composerMode === 'NOTE'
                      ? 'Nhập ghi chú nội bộ cho đội xử lý (khách hàng không nhìn thấy)...'
                      : `Nhập nội dung phản hồi qua kênh ${publicChannel} (Ctrl+Enter để gửi)...`
                  }
                  style={{ background: composerMode === 'NOTE' ? '#fefce8' : '#ffffff' }}
                />

                <div className="et-composer-foot">
                  <span className="muted" style={{ fontSize: 11.5 }}>
                    {composerMode === 'NOTE'
                      ? 'Ghi chú nội bộ chỉ hiển thị với chuyên viên CSKH.'
                      : `Gửi đi với danh nghĩa ${currentUser?.userName || 'Chuyên viên CSKH'} qua kênh ${publicChannel}.`}
                  </span>
                  <button
                    type="button"
                    className={`btn sm ${composerMode === 'NOTE' ? 'warning' : ''}`}
                    disabled={sendingMsg || !msgText.trim()}
                    onClick={sendMessage}
                  >
                    <Send size={13} />
                    <span>{sendingMsg ? 'Đang gửi...' : composerMode === 'NOTE' ? 'Lưu ghi chú nội bộ' : `Gửi qua ${publicChannel}`}</span>
                  </button>
                </div>
              </div>
            </div>
          </section>

          {/* ── RIGHT PANE: Linked Customer 360 Summary, Recent Tickets & CSAT Rating ── */}
          <aside className="et-pane et-pane-right" aria-label="Hồ sơ Khách hàng 360 liên kết">
            <div className="et-card">
              <div className="et-card-head">
                <span>
                  <User size={13} style={{ verticalAlign: -2, marginRight: 5, color: '#00703c' }} />
                  Khách hàng 360°
                </span>
                {linkedCustCode && (
                  <Link
                    to={`/customers/${encodeURIComponent(linkedCustCode)}`}
                    className="sky-link-xs"
                    style={{ display: 'inline-flex', alignItems: 'center', gap: 3, textDecoration: 'none' }}
                  >
                    Mở 360° <ExternalLink size={11} />
                  </Link>
                )}
              </div>

              <div className="et-cust-hero">
                <div className="et-cust-avatar" aria-hidden="true">{getInitials(linkedCustName)}</div>
                <div style={{ minWidth: 0 }}>
                  {linkedCustCode ? (
                    <Link
                      to={`/customers/${encodeURIComponent(linkedCustCode)}`}
                      style={{ fontWeight: 700, fontSize: 13.5, color: '#00703c', textDecoration: 'none', display: 'block' }}
                    >
                      {linkedCustName}
                    </Link>
                  ) : (
                    <div style={{ fontWeight: 700, fontSize: 13.5 }}>{linkedCustName}</div>
                  )}
                  <div className="muted mono" style={{ fontSize: 11.5 }}>{linkedCustCode || 'Chưa gắn mã KH'}</div>
                </div>
              </div>

              <div style={{ display: 'flex', flexDirection: 'column', gap: 6, fontSize: 12.5, marginBottom: 10 }}>
                <div className="row" style={{ gap: 6 }}>
                  <Phone size={13} color="#6b7280" />
                  <span className="mono">{cust360?.customer?.phone || t.customerPhoneNo || '—'}</span>
                </div>
                <div className="row" style={{ gap: 6 }}>
                  <Mail size={13} color="#6b7280" />
                  <span style={{ wordBreak: 'break-all' }}>{cust360?.customer?.email || t.customerEmail || '—'}</span>
                </div>
                {cust360?.customer?.address && (
                  <div className="muted" style={{ fontSize: 12 }}>{cust360.customer.address}</div>
                )}
              </div>

              <div className="row" style={{ gap: 6 }}>
                {linkedCustCode && (
                  <Link
                    to={`/customers/${encodeURIComponent(linkedCustCode)}`}
                    className="btn sm"
                    style={{ flex: 1 }}
                  >
                    Xem Hồ sơ 360°
                  </Link>
                )}
                <button
                  type="button"
                  className="btn ghost sm"
                  onClick={() => {
                    const params = new URLSearchParams({
                      createFor: linkedCustCode,
                      name: linkedCustName,
                      phone: cust360?.customer?.phone || t.customerPhoneNo || '',
                      email: cust360?.customer?.email || t.customerEmail || '',
                    })
                    nav(`/etickets/new?${params.toString()}`)
                  }}
                >
                  + eTicket
                </button>
              </div>
            </div>

            {/* Recent Tickets of Linked Customer */}
            <div className="et-card">
              <div className="et-card-head">
                <span>eTicket gần đây ({cust360?.etTickets?.length || 0})</span>
              </div>
              <div style={{ display: 'flex', flexDirection: 'column', gap: 7 }}>
                {recentTickets.length === 0 && (
                  <div className="muted" style={{ fontSize: 12 }}>Chưa có eTicket khác của khách hàng này.</div>
                )}
                {recentTickets.map((rt) => {
                  const isCur = rt.ticketID === t.ticketID
                  return (
                    <Link
                      key={rt.ticketID}
                      to={`/etickets/${encodeURIComponent(rt.ticketID)}`}
                      className={`et-recent-ticket ${isCur ? 'is-current' : ''}`}
                    >
                      <div className="row" style={{ justifyContent: 'space-between', marginBottom: 3 }}>
                        <span className="mono" style={{ fontSize: 12, fontWeight: 700, color: '#00703c' }}>
                          {rt.ticketID}
                        </span>
                        <StatusBadge value={rt.ticketStatus} />
                      </div>
                      <div style={{ fontSize: 12.5, fontWeight: 500, color: '#111827', overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>
                        {rt.ticketName}
                      </div>
                      <div className="muted mono" style={{ fontSize: 11, marginTop: 2 }}>
                        Hạn: {rt.ticketDeadline ? String(rt.ticketDeadline).slice(0, 16) : '—'}
                      </div>
                    </Link>
                  )
                })}
              </div>
            </div>

            {/* CSAT Rating & Survey */}
            <div className="et-card">
              <div className="et-card-head">
                <span>
                  <Star size={13} style={{ verticalAlign: -2, marginRight: 5, color: '#d97706' }} />
                  Đánh giá CSAT / Hài lòng
                </span>
              </div>
              <div style={{ display: 'flex', flexDirection: 'column', gap: 8 }}>
                <div className="dl-item" style={{ padding: '8px 10px' }}>
                  <span className="k">Kết quả đánh giá hiện tại</span>
                  <span className="v">{t.ticketEvaluate || 'Chưa có đánh giá'}</span>
                </div>
                <div className="row" style={{ gap: 5 }}>
                  {['5★ Rất hài lòng', '4★ Hài lòng', '3★ Bình thường', '2★ Chưa hài lòng'].map((opt) => (
                    <button
                      key={opt}
                      type="button"
                      className={`et-canned-chip ${evalDraft === opt ? 'active' : ''}`}
                      style={evalDraft === opt ? { borderColor: '#00703c', color: '#00703c', background: '#ecfdf5' } : undefined}
                      onClick={() => setEvalDraft(opt)}
                    >
                      {opt}
                    </button>
                  ))}
                </div>
                <div className="row" style={{ gap: 6 }}>
                  <input
                    style={{ flex: 1 }}
                    value={evalDraft}
                    onChange={(e) => setEvalDraft(e.target.value)}
                    placeholder="Ghi nhận phản hồi CSAT..."
                  />
                  <button
                    type="button"
                    className="btn ghost xs"
                    onClick={() =>
                      runAction(
                        () => api.eticketUpdate(ticketId, { ticketEvaluate: evalDraft }),
                        'Đã cập nhật đánh giá CSAT.'
                      )
                    }
                  >
                    Lưu
                  </button>
                </div>
                {t.surveyToken && (
                  <a
                    href={`/#/survey/${t.surveyToken}`}
                    target="_blank"
                    rel="noreferrer"
                    className="btn ghost sm"
                    style={{ width: '100%' }}
                  >
                    Mở biểu mẫu khảo sát công khai <ExternalLink size={13} />
                  </a>
                )}
              </div>
            </div>
          </aside>
        </div>
      )}

      {/* Top-level Page Pickers (Zero nested modal-in-modal) */}
      {followerPick && (
        <PopupPickerModal
          type="sysUser"
          onClose={() => setFollowerPick(false)}
          onSelect={(u) =>
            runAction(
              () =>
                api.eticketAddFollower(ticketId, {
                  agentCode: getPropCI(u, 'userCode'),
                  agentName: getPropCI(u, 'userName'),
                  followType: 'FOLLOWER',
                }),
              'Đã thêm người theo dõi.'
            )
          }
        />
      )}

      {assignPick && (
        <PopupPickerModal
          type="sysUser"
          title={`Phân công chuyên viên xử lý ${ticketId}`}
          onClose={() => setAssignPick(false)}
          onSelect={(u) => {
            const agentCode = getPropCI(u, 'userCode')
            const agentName = getPropCI(u, 'userName')
            const departmentCode = getPropCI(u, 'departmentCode') || t?.departmentCode
            runAction(
              () => api.eticketUpdate(ticketId, { agentCode, agentName, departmentCode }),
              `Đã phân công chuyên viên ${agentName || agentCode}.`
            )
          }}
        />
      )}

      {mergePick && (
        <PopupPickerModal
          type="eticket"
          multi
          title={`Chọn các eTicket nguồn để gộp vào ${ticketId}`}
          onClose={() => setMergePick(false)}
          onSelect={(arr) => {
            const ids = arr.map((x) => getPropCI(x, 'ticketID')).filter((x) => x && x !== ticketId)
            if (ids.length > 0) {
              runAction(() => api.eticketMerge(ticketId, ids), `Đã gộp ${ids.length} phiếu vào ${ticketId}.`)
            }
          }}
        />
      )}
    </div>
  )
}
