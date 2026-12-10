/**
 * UiKit.jsx — Thư viện thành phần UI nghiệp vụ dùng chung (Flash, StatusBadge, Modal, Pager, PopupPickerModal, PickerField).
 */
import React, { useEffect, useRef, useState } from 'react'
import { lookups } from '../api'

/** Thông báo trạng thái thao tác (Thành công / Lỗi) */
export function Flash({ msg, onClose }) {
  if (!msg) return null
  return (
    <div className={`flash ${msg.ok ? 'ok' : 'err'}`} role="alert">
      <span>{msg.text}</span>
      {onClose && <button type="button" className="btn xs gray" onClick={onClose}>×</button>}
    </div>
  )
}

export function StatusBadge({ value }) {
  const v = String(value ?? '').toUpperCase()
  const map = {
    NEW: ['info', 'Mới (NEW)'],
    OPEN: ['primary', 'Đang mở (OPEN)'],
    ASSIGNED: ['info', 'Đã phân công'],
    PROCESSING: ['warning', 'Đang xử lý'],
    ONHOLD: ['warning', 'Tạm giữ (ONHOLD)'],
    ONHOLD_CUSTOMER: ['warning', 'Chờ KH phản hồi'],
    ONHOLD_3RD: ['warning', 'Chờ đối tác L3'],
    PENDING: ['warning', 'Chờ xử lý'],
    ESCALATED: ['danger', 'Leo thang L2'],
    REOPENED: ['danger', 'Mở lại (REOPEN)'],
    SOLVED: ['success', 'Đã giải quyết'],
    CLOSED: ['dark', 'Đã đóng'],
    CANCEL: ['secondary', 'Đã hủy'],
    CANCELLED: ['secondary', 'Đã hủy'],
    WARN_75: ['warning', 'Cảnh báo 75% SLA'],
    ESCALATED_90: ['danger', 'Leo thang 90% SLA'],
    BREACH_100: ['danger', 'Vi phạm 100% SLA'],
    RESPONDED: ['success', 'Đã phản hồi'],
    LOW: ['secondary', 'Thấp'],
    NORMAL: ['info', 'Bình thường'],
    HIGH: ['warning', 'Cao'],
    URGENT: ['danger', 'Khẩn cấp'],
    APPROVE: ['success', 'Đã duyệt'],
    APPROVED: ['success', 'Đã duyệt'],
    SENT: ['success', 'Đã gửi'],
    SURVEYED: ['success', 'Đã khảo sát'],
    DRAFT: ['warning', 'Nháp'],
    RUNNING: ['success', 'Đang chạy'],
    '1': ['success', 'Hoạt động (1)'],
    '0': ['danger', 'Ngưng (0)'],
    TRUE: ['success', 'Có'],
    FALSE: ['secondary', 'Không'],
  }
  const [css, text] = map[v] || ['secondary', value === null || value === undefined || value === '' ? '—' : String(value)]
  return <span className={`badge ${css}`}>{text}</span>
}

/** Props dùng chung giúp hàng bảng mở chi tiết bằng nhấp đúp chuột (hoặc Enter/Space); single=true: nhấp đơn (dùng cho hộp chọn) */
export function clickableRowProps(onOpen, label, single = false) {
  return {
    className: 'clickable',
    tabIndex: 0,
    'aria-label': label,
    title: single ? undefined : 'Nhấp đúp để xem chi tiết',
    style: { cursor: 'pointer' },
    [single ? 'onClick' : 'onDoubleClick']: onOpen,
    onKeyDown: (e) => {
      if (e.key === 'Enter' || e.key === ' ') {
        e.preventDefault()
        onOpen()
      }
    }
  }
}

export function Modal({ title, onClose, size = '', top = false, footer, children }) {
  const downOnBackdrop = useRef(false)
  useEffect(() => {
    const onKey = (e) => {
      if (e.key === 'Escape') onClose?.()
    }
    window.addEventListener('keydown', onKey)
    return () => window.removeEventListener('keydown', onKey)
  }, [onClose])

  return (
    <div
      className={`modal-bg ${top ? 'top' : ''}`}
      onMouseDown={e => { downOnBackdrop.current = e.target === e.currentTarget }}
      onClick={e => {
        if (downOnBackdrop.current && e.target === e.currentTarget) onClose?.()
        downOnBackdrop.current = false
      }}
      role="dialog"
      aria-modal="true"
      aria-label={title}
    >
      <div className={`modal ${size}`} onClick={e => e.stopPropagation()}>
        <div className="modal-head">
          <h2>{title}</h2>
          <button type="button" className="btn gray sm" onClick={onClose}>Đóng</button>
        </div>
        <div className="modal-body">{children}</div>
        {footer && <div className="modal-foot">{footer}</div>}
      </div>
    </div>
  )
}

export function Pager({ page, pageSize = 15, total, onPage, onPageSize }) {
  const size = Number(pageSize) || 15
  const pages = Math.max(1, Math.ceil((total || 0) / size))
  return (
    <div className="pager">
      <span>Trang <b>{page} / {pages}</b> · Tổng <b>{total || 0}</b> bản ghi</span>
      <div className="row" style={{ gap: 8 }}>
        {onPageSize && (
          <label className="row" style={{ margin: 0, gap: 5, fontSize: 12 }}>
            <span>Hiển thị</span>
            <select
              aria-label="Số dòng trên trang"
              style={{ width: 74, padding: '4px 6px', fontSize: 12 }}
              value={size}
              onChange={e => onPageSize(Number(e.target.value))}
            >
              <option value={15}>15</option>
              <option value={25}>25</option>
              <option value={50}>50</option>
            </select>
            <span>dòng/trang</span>
          </label>
        )}
        <button type="button" className="btn sm gray" disabled={page <= 1} onClick={() => onPage(page - 1)}>← Trước</button>
        <button type="button" className="btn sm gray" disabled={page >= pages} onClick={() => onPage(page + 1)}>Sau →</button>
      </div>
    </div>
  )
}

export function getPropCI(obj, key) {
  if (!obj || !key) return undefined
  if (obj[key] !== undefined) return obj[key]
  const low = key.toLowerCase()
  for (const k of Object.keys(obj)) {
    if (k.toLowerCase() === low) return obj[k]
  }
  return undefined
}

export const PICKER_CONFIGS = {
  customer: {
    title: 'Chọn Khách hàng',
    fetch: lookups.customers,
    keyField: 'customerCode',
    labelField: 'customerName',
    cols: [
      { k: 'customerCode', l: 'Mã KH' },
      { k: 'customerName', l: 'Tên khách hàng' },
      { k: 'phone', l: 'SĐT' },
      { k: 'email', l: 'Email' },
      { k: 'address', l: 'Địa chỉ' },
    ]
  },
  sysUser: {
    title: 'Chọn Chuyên viên phụ trách',
    fetch: lookups.sysUsers,
    keyField: 'userCode',
    labelField: 'userName',
    cols: [
      { k: 'userCode', l: 'Mã chuyên viên' },
      { k: 'userName', l: 'Họ tên' },
      { k: 'departmentCode', l: 'Phòng ban' },
      { k: 'position', l: 'Chức vụ' },
      { k: 'phoneNo', l: 'SĐT' },
    ]
  },
  department: {
    title: 'Chọn Phòng ban',
    fetch: lookups.departments,
    keyField: 'departmentCode',
    labelField: 'departmentName',
    cols: [
      { k: 'departmentCode', l: 'Mã PB' },
      { k: 'departmentName', l: 'Tên phòng ban' },
      { k: 'parentCode', l: 'PB cha' },
      { k: 'statusText', l: 'TT' },
    ]
  },
  sla: {
    title: 'Chọn Cấu hình SLA',
    fetch: lookups.slas,
    keyField: 'slaid',
    labelField: 'slaLevel',
    cols: [
      { k: 'id', l: 'ID' },
      { k: 'slaid', l: 'Mã SLA' },
      { k: 'slaLevel', l: 'Hạng SLA' },
      { k: 'firstResTime', l: 'Phản hồi đầu (p)' },
      { k: 'resolutionTime', l: 'Xử lý xong (p)' },
    ]
  },
  ticketType: {
    title: 'Chọn Loại phiếu hỗ trợ',
    fetch: lookups.ticketTypes,
    keyField: 'ticketType',
    labelField: 'agentTicketTypeName',
    cols: [
      { k: 'ticketType', l: 'Mã loại' },
      { k: 'agentTicketTypeName', l: 'Tên nội bộ' },
      { k: 'customerTicketTypeName', l: 'Tên hiển thị KH' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  campaign: {
    title: 'Chọn Chiến dịch CSKH',
    fetch: lookups.campaigns,
    keyField: 'campaignCode',
    labelField: 'campaignName',
    cols: [
      { k: 'campaignCode', l: 'Mã CD' },
      { k: 'campaignName', l: 'Tên chiến dịch' },
      { k: 'campaignType', l: 'Loại' },
      { k: 'statusText', l: 'TT' },
    ]
  },
  surveyForm: {
    title: 'Chọn Mẫu khảo sát',
    fetch: lookups.surveyForms,
    keyField: 'frmSurveyCode',
    labelField: 'frmSurveyName',
    cols: [
      { k: 'frmSurveyCode', l: 'Mã mẫu' },
      { k: 'frmSurveyName', l: 'Tên mẫu khảo sát' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  tag: {
    title: 'Chọn Nhãn phân loại',
    fetch: lookups.tags,
    keyField: 'tagCode',
    labelField: 'tagName',
    cols: [
      { k: 'tagCode', l: 'Mã Tag' },
      { k: 'tagName', l: 'Tên nhãn' },
      { k: 'tagType', l: 'Loại' },
    ]
  },
  kbCategory: {
    title: 'Chọn Danh mục Tri thức',
    fetch: lookups.kbCategories,
    keyField: 'categoryCode',
    labelField: 'categoryName',
    cols: [
      { k: 'categoryCode', l: 'Mã DM' },
      { k: 'categoryName', l: 'Tên danh mục' },
      { k: 'flagActive', l: 'TT' },
    ]
  },
  province: {
    title: 'Chọn Tỉnh / Thành phố',
    fetch: lookups.provinces,
    keyField: 'provinceCode',
    labelField: 'provinceName',
    cols: [
      { k: 'provinceCode', l: 'Mã tỉnh' },
      { k: 'provinceName', l: 'Tên tỉnh/TP' },
      { k: 'areaCode', l: 'Vùng' },
    ]
  },
  dealer: {
    title: 'Chọn Đại lý / Đối tác',
    fetch: lookups.dealers,
    keyField: 'dlCode',
    labelField: 'dlName',
    cols: [
      { k: 'dlCode', l: 'Mã ĐL' },
      { k: 'dlName', l: 'Tên đại lý' },
      { k: 'provinceCode', l: 'Tỉnh' },
      { k: 'dlPhoneNo', l: 'SĐT' },
    ]
  },
  eticket: {
    title: 'Chọn Phiếu hỗ trợ eTicket',
    fetch: lookups.etickets,
    keyField: 'ticketID',
    labelField: 'ticketName',
    cols: [
      { k: 'ticketID', l: 'Mã Ticket' },
      { k: 'ticketName', l: 'Tiêu đề' },
      { k: 'customerName', l: 'Khách hàng' },
      { k: 'ticketStatus', l: 'Trạng thái' },
      { k: 'agentName', l: 'Chuyên viên' },
    ]
  }
}

export function PopupPickerModal({ type, multi = false, onSelect, onClose, title }) {
  const cfg = PICKER_CONFIGS[type]
  const [q, setQ] = useState('')
  const [rows, setRows] = useState([])
  const [loading, setLoading] = useState(true)
  const [err, setErr] = useState('')
  const [picked, setPicked] = useState({})

  const load = async (kw = q) => {
    if (!cfg) return
    setLoading(true); setErr('')
    try {
      const r = await cfg.fetch(kw)
      setRows(r.items || [])
    } catch (e) { setErr(e.message) }
    finally { setLoading(false) }
  }
  useEffect(() => { load('') }, [type])

  const toggle = (row) => {
    const k = String(getPropCI(row, cfg.keyField) ?? '')
    setPicked(prev => {
      const next = { ...prev }
      if (next[k]) delete next[k]
      else next[k] = row
      return next
    })
  }

  const confirmMulti = () => {
    const arr = Object.values(picked)
    if (arr.length > 0) onSelect(arr)
    onClose()
  }

  return (
    <Modal
      title={title || cfg?.title || 'Chọn dữ liệu'}
      size="wide"
      top
      onClose={onClose}
      footer={multi ? (
        <>
          <span className="muted" style={{ marginRight: 'auto' }}>Đã chọn: <b>{Object.keys(picked).length}</b> dòng</span>
          <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
          <button type="button" className="btn" disabled={Object.keys(picked).length === 0} onClick={confirmMulti}>
            Áp dụng ({Object.keys(picked).length})
          </button>
        </>
      ) : null}
    >
      <div className="toolbar">
        <input
          style={{ flex: 1 }}
          placeholder="Nhập mã / tên để lọc nhanh..."
          value={q}
          onChange={e => setQ(e.target.value)}
          onKeyDown={e => e.key === 'Enter' && load(q)}
          autoFocus
        />
        <button type="button" className="btn sm" onClick={() => load(q)}>Tìm kiếm</button>
      </div>
      {err && <Flash msg={{ ok: false, text: err }} />}
      <div className="table-wrap" style={{ maxHeight: 420, overflowY: 'auto' }}>
        <table>
          <thead>
            <tr>
              {multi && <th style={{ width: 38 }}>Chọn</th>}
              {cfg.cols.map(c => <th key={c.k}>{c.l}</th>)}
              {!multi && <th style={{ width: 76 }}>Thao tác</th>}
            </tr>
          </thead>
          <tbody>
            {loading && rows.length === 0 && <tr><td colSpan={cfg.cols.length + 1} className="muted center" style={{ padding: 18 }}>Đang tải dữ liệu...</td></tr>}
            {!loading && rows.length === 0 && <tr><td colSpan={cfg.cols.length + 1} className="muted center" style={{ padding: 18 }}>Không có dữ liệu phù hợp.</td></tr>}
            {rows.map((row, idx) => {
              const kv = String(getPropCI(row, cfg.keyField) ?? idx)
              const isSel = Boolean(picked[kv])
              return (
                <tr key={kv + '_' + idx} {...clickableRowProps(() => multi ? toggle(row) : (onSelect(row), onClose()), `Chọn ${kv}`, true)}>
                  {multi && <td className="center"><input type="checkbox" checked={isSel} onChange={() => toggle(row)} onClick={e => e.stopPropagation()} /></td>}
                  {cfg.cols.map(c => <td key={c.k} className={c.k === cfg.keyField ? 'mono' : ''}>{String(getPropCI(row, c.k) ?? '—')}</td>)}
                  {!multi && (
                    <td>
                      <button type="button" className="btn xs" onClick={e => { e.stopPropagation(); onSelect(row); onClose() }}>Chọn</button>
                    </td>
                  )}
                </tr>
              )
            })}
          </tbody>
        </table>
      </div>
    </Modal>
  )
}

export function PickerField({ label, type, value, onChange, onPickRow, placeholder, required, readOnly, name }) {
  const [open, setOpen] = useState(false)
  const cfg = PICKER_CONFIGS[type]
  return (
    <div>
      {label && <label>{String(label).replace(/\s*\*+\s*$/, '')}{required && <span style={{ color: 'var(--danger)' }}> *</span>}</label>}
      <div className="picker-box">
        <input
          name={name}
          value={value ?? ''}
          onChange={e => onChange(e.target.value)}
          placeholder={placeholder || `Nhập hoặc chọn ${label || type}...`}
          readOnly={readOnly}
          required={required}
        />
        <button type="button" className="btn ghost sm" title={`Mở popup chọn ${cfg?.title || type}`} onClick={() => setOpen(true)}>
          Chọn
        </button>
      </div>
      {open && (
        <PopupPickerModal
          type={type}
          onClose={() => setOpen(false)}
          onSelect={(row) => {
            const val = getPropCI(row, cfg.keyField) ?? ''
            onChange(String(val))
            if (onPickRow) onPickRow(row)
          }}
        />
      )}
    </div>
  )
}
