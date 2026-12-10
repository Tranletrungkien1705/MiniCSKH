/**
 * CallsConversationsPage.jsx — Quản lý Tổng đài, Nhật ký Cuộc gọi, CTI Screen-pop -> Auto-Ticket, Hội thoại đa kênh và Công việc SLA.
 */
import React, { useEffect, useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { api, exportRowsToCsv, fmtDateTime } from '../api'
import { Flash, Modal, PickerField, StatusBadge, clickableRowProps } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui/components/VinaPageExportContext'

/** Trang điều phối Tổng đài & Hội thoại đa kênh */
export default function CallsConversationsPage() {
  const [sp] = useSearchParams()
  const nav = useNavigate()
  const initTab = sp.get('tab') || 'calls'
  const initPhone = sp.get('phone') || ''
  const initName = sp.get('name') || ''
  const [tab, setTab] = useState(['calls', 'conversations', 'works'].includes(initTab) ? initTab : 'calls')

  useEffect(() => {
    const t = sp.get('tab')
    if (t && ['calls', 'conversations', 'works'].includes(t)) setTab(t)
  }, [sp])

  return (
    <div>
      <div className="row" style={{ justifyContent: 'space-between', marginBottom: 12 }}>
        <div className="tabs" style={{ marginBottom: 0 }}>
          <button type="button" className={`tab-btn ${tab === 'calls' ? 'active' : ''}`} onClick={() => setTab('calls')}>Tổng đài, Cuộc gọi & CTI Screen-pop</button>
          <button type="button" className={`tab-btn ${tab === 'conversations' ? 'active' : ''}`} onClick={() => setTab('conversations')}>Hội thoại đa kênh</button>
          <button type="button" className={`tab-btn ${tab === 'works' ? 'active' : ''}`} onClick={() => setTab('works')}>Công việc & SLA</button>
        </div>
        <button type="button" className="btn ghost sm" onClick={() => nav('/meeting')}>Mở Phòng họp Video & Chat →</button>
      </div>
      {tab === 'calls' && <CallsPanel initialPhone={initPhone} initialName={initName} />}
      {tab === 'conversations' && <ConversationsPanel />}
      {tab === 'works' && <WorksSlaPanel />}
    </div>
  )
}

function CallsPanel({ initialPhone = '', initialName = '' }) {
  const nav = useNavigate()
  const [rows, setRows] = useState([])
  const [callCalls, setCallCalls] = useState([])
  const [stats, setStats] = useState(null)
  const [pop, setPop] = useState(null)
  const [cust360, setCust360] = useState(null)
  const [ctiPhone, setCtiPhone] = useState(initialPhone || '0901234567')
  const [ctiName, setCtiName] = useState(initialName || '')
  const [ctiBusy, setCtiBusy] = useState(false)
  const [showLog, setShowLog] = useState(false)
  const [selectedCall, setSelectedCall] = useState(null)
  const [msg, setMsg] = useState(null)

  useEffect(() => {
    if (initialPhone) setCtiPhone(initialPhone)
    if (initialName) setCtiName(initialName)
  }, [initialPhone, initialName])

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 5000) }
  const load = () => {
    api.calls({}).then(r => setRows(r.items)).catch(() => {})
    api.callStats().then(setStats).catch(() => {})
    api.callCalls({ page: 1, pageSize: 20 }).then(r => setCallCalls(r.items)).catch(() => {})
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    label: 'Tổng đài & Nhật ký Cuộc gọi',
    onExcel: () => api.exportTableXlsx({
      title: 'LỊCH SỬ CUỘC GỌI TỔNG ĐÀI',
      sheetName: 'CallLogs',
      fileName: 'cuoc-goi-cskh.xlsx',
      columns: [
        { header: 'Hướng', key: 'dirText', width: 14 },
        { header: 'SĐT', key: 'phoneNumber', width: 16 },
        { header: 'Khách hàng', key: 'customerName', width: 26 },
        { header: 'Kết quả', key: 'outcomeText', width: 16 },
        { header: 'Thời lượng (s)', key: 'durationSeconds', width: 14 },
        { header: 'Ghi chú', key: 'note', width: 32 }
      ],
      rows
    }),
    onPdf: () => api.exportTablePdf({
      title: 'LỊCH SỬ CUỘC GỌI TỔNG ĐÀI',
      subtitle: `${rows.length} cuộc gọi`,
      fileName: 'cuoc-goi-cskh.pdf',
      columns: [
        { header: 'Hướng', key: 'dirText', width: 14 },
        { header: 'SĐT', key: 'phoneNumber', width: 16 },
        { header: 'Khách hàng', key: 'customerName', width: 26 },
        { header: 'Kết quả', key: 'outcomeText', width: 16 },
        { header: 'Ghi chú', key: 'note', width: 30 }
      ],
      rows
    })
  }, [rows])

  const triggerInbound = async (e) => {
    e?.preventDefault()
    const phone = ctiPhone.trim()
    if (!phone) {
      flash(false, 'Vui lòng nhập hoặc chọn số điện thoại khách hàng gọi đến.')
      return
    }
    setCtiBusy(true)
    setCust360(null)
    try {
      const r = await api.ctiInboundCall({ phone, name: ctiName.trim() || undefined })
      setPop(r)
      flash(true, `CTI Screen-pop: ${r.customerName} — ${r.ticketIsNew ? 'Tự động tạo Ticket mới' : 'Nối vào Ticket đang mở'} ${r.ticketCode}`)
      load()

      // Tra cứu thêm hồ sơ Khách hàng 360° theo SĐT nếu có trong MstCustomer
      try {
        const custRes = await api.customers({ phone, page: 1, pageSize: 5 })
        const matched = (custRes.items || [])[0]
        if (matched?.customerCode) {
          const detail360 = await api.customer360(matched.customerCode)
          setCust360(detail360)
        }
      } catch {}
    } catch (ex) {
      flash(false, ex.message)
    } finally {
      setCtiBusy(false)
    }
  }

  return (
    <>
      <div className="cti-hero">
        <div className="row" style={{ justifyContent: 'space-between', marginBottom: 10 }}>
          <div>
            <h2 className="card-title" style={{ color: 'var(--brand)' }}>
              Tiếp nhận Cuộc gọi Tổng đài (CTI Screen-Pop → Tự động tạo Ticket)
            </h2>
            <div className="muted">
              Nhập hoặc chọn SĐT khách hàng gọi đến → hệ thống nhận diện hồ sơ 360° và tự động tạo phiếu hỗ trợ / nối phiếu đang mở.
            </div>
          </div>
          <span className="badge primary">CTI Auto-Ticket</span>
        </div>

        <form onSubmit={triggerInbound} className="form-grid" style={{ alignItems: 'end' }}>
          <PickerField
            label="Số điện thoại khách hàng *"
            type="customer"
            name="ctiPhone"
            value={ctiPhone}
            onChange={setCtiPhone}
            onPickRow={r => {
              setCtiPhone(r.phone || '')
              setCtiName(r.customerName || '')
            }}
            placeholder="Nhập SĐT hoặc bấm Chọn..."
            required
          />
          <div>
            <label htmlFor="cti-customer-name">Tên khách hàng (tùy chọn)</label>
            <input
              id="cti-customer-name"
              value={ctiName}
              onChange={e => setCtiName(e.target.value)}
              placeholder="Tự nhận diện nếu KH đã có lịch sử..."
            />
          </div>
          <div className="row">
            <button type="submit" id="cti-inbound-btn" className="btn success" disabled={ctiBusy}>
              {ctiBusy ? 'Đang tiếp nhận...' : 'Nhận cuộc gọi & Tự tạo Ticket'}
            </button>
          </div>
        </form>

        <Flash msg={msg} onClose={() => setMsg(null)} />

        {pop && (
          <div className="cti-result" data-testid="cti-screenpop-result">
            <div className="row" style={{ justifyContent: 'space-between', marginBottom: 10 }}>
              <div className="row">
                <b style={{ fontSize: 15 }}>Screen-pop CTI: {pop.customerName}</b>
                <span className={`badge ${pop.ticketIsNew ? 'success' : 'info'}`}>
                  {pop.ticketIsNew ? 'Tự tạo phiếu từ cuộc gọi' : 'Nối vào ticket đang mở'}
                </span>
                <span className="badge primary mono" data-testid="cti-ticket-code">{pop.etTicketId || pop.ticketCode}</span>
                <span className="pill mono">Call #{pop.callId}</span>
              </div>
              <div className="row">
                <button
                  type="button"
                  id="cti-open-ticket-btn"
                  className="btn sm"
                  onClick={() => nav(pop.etTicketId
                    ? `/etickets?ticketId=${encodeURIComponent(pop.etTicketId)}`
                    : `/etickets?tab=legacy&legacyId=${pop.ticketId}&q=${encodeURIComponent(pop.ticketCode)}`)}
                >
                  Mở Ticket {pop.etTicketId || pop.ticketCode} trong #/etickets →
                </button>
                <button type="button" className="btn gray xs" onClick={() => setPop(null)}>Đóng</button>
              </div>
            </div>

            <div className="dl" style={{ marginBottom: cust360 || (pop.openTickets?.length > 0) ? 12 : 0 }}>
              <div className="dl-item">
                <span className="k">Mã Ticket tự động</span>
                <span className="v mono">{pop.etTicketId || pop.ticketCode} (#{pop.ticketId})</span>
              </div>
              <div className="dl-item">
                <span className="k">Lịch sử phiếu theo SĐT</span>
                <span className="v">{pop.historyCount} phiếu trước đó · {(pop.openTickets || []).length} phiếu đang mở</span>
              </div>
              {cust360?.customer && (
                <>
                  <div className="dl-item">
                    <span className="k">Hồ sơ Khách hàng 360°</span>
                    <span className="v">{cust360.customer.customerCode} — {cust360.customer.customerName}</span>
                  </div>
                  <div className="dl-item">
                    <span className="k">Tương tác 360°</span>
                    <span className="v">
                      {(cust360.etTickets || []).length} eTicket · {(cust360.tickets || []).length} Phiếu · {(cust360.calls || []).length} Cuộc gọi · {(cust360.conversations || []).length} Hội thoại
                    </span>
                  </div>
                </>
              )}
            </div>

            {pop.openTickets && pop.openTickets.length > 0 && (
              <div>
                <div className="muted" style={{ fontWeight: 600, marginBottom: 6 }}>Phiếu đang mở của khách hàng:</div>
                <div className="row">
                  {pop.openTickets.map(ot => (
                    <button
                      key={ot.id}
                      type="button"
                      className="btn ghost xs"
                      onClick={() => nav(`/etickets?tab=legacy&legacyId=${ot.id}&q=${encodeURIComponent(ot.code)}`)}
                    >
                      <span className="mono">{ot.code}</span> · {ot.subject} ({ot.status})
                    </button>
                  ))}
                </div>
              </div>
            )}
          </div>
        )}
      </div>

      <div className="card">
        <div className="card-header">
          <div>
            <h2 className="card-title">Lịch sử Cuộc gọi Tổng đài</h2>
            <div className="muted">Nhật ký cuộc gọi Inbound/Outbound & Ghi log cuộc gọi thủ công</div>
          </div>
          <div className="row">
            <button type="button" className="btn ghost sm" onClick={() => exportRowsToCsv('cuoc-goi.csv', rows)}>Xuất CSV</button>
            <button type="button" className="btn sm" onClick={() => setShowLog(true)}>+ Ghi cuộc gọi</button>
          </div>
        </div>

        {stats && (
          <div className="kpi-grid">
            <div className="kpi"><div className="l">Cuộc gọi hôm nay</div><div className="v">{stats.todayTotal}</div></div>
            <div className="kpi"><div className="l">Cuộc gọi nhỡ</div><div className="v" style={{ color: 'var(--danger)' }}>{stats.missed}</div></div>
            <div className="kpi"><div className="l">Thời lượng trung bình</div><div className="v">{stats.avgSeconds}s</div></div>
          </div>
        )}

      <div className="table-wrap" style={{ marginBottom: 16 }}>
        <table>
          <thead><tr><th>Hướng</th><th>SĐT</th><th>Khách hàng</th><th>Kết quả</th><th>Thời lượng</th><th>Ghi chú</th><th>Thời gian</th></tr></thead>
          <tbody>
            {rows.map(c => (
              <tr key={c.id} {...clickableRowProps(() => setSelectedCall({ kind: 'log', item: c }), `Xem chi tiết cuộc gọi ${c.phoneNumber}`)}>
                <td><span className="pill">{c.dirText}</span></td>
                <td className="mono">{c.phoneNumber}</td>
                <td><b>{c.customerName}</b></td>
                <td><StatusBadge value={c.outcomeText} /></td>
                <td>{c.durationSeconds}s</td>
                <td>{c.note || '—'}</td>
                <td>{fmtDateTime(c.startedAt)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {callCalls.length > 0 && (
        <>
          <div className="section-h"><span>Nhật ký Tổng đài chi tiết ({callCalls.length})</span></div>
          <div className="table-wrap">
            <table>
              <thead><tr><th>Mã cuộc gọi</th><th>Số gọi</th><th>Số nhận</th><th>Loại</th><th>Thời lượng</th><th>Trạng thái</th></tr></thead>
              <tbody>
                {callCalls.map(cc => (
                  <tr key={cc.callId || cc.id} {...clickableRowProps(() => setSelectedCall({ kind: 'cc', item: cc }), `Xem chi tiết cuộc gọi ${cc.callId}`)}>
                    <td className="mono">{cc.callId}</td><td className="mono">{cc.fromNumber}</td><td className="mono">{cc.toNumber}</td><td>{cc.callType}</td><td>{cc.talkTime}s</td><td>{cc.status}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}

      {selectedCall && (
        <CallDetailModal
          entry={selectedCall}
          onClose={() => setSelectedCall(null)}
          onAutoTicket={async (phone, name) => {
            try {
              const r = await api.ctiInboundCall({ phone, name })
              setPop(r)
              setSelectedCall(null)
              flash(true, `Đã tạo/liên kết Ticket ${r.ticketCode} cho SĐT ${phone}.`)
              load()
            } catch (e) {
              flash(false, e.message)
            }
          }}
        />
      )}

      {showLog && <LogCallModal onClose={() => setShowLog(false)} onSaved={() => { setShowLog(false); flash(true, 'Đã ghi log cuộc gọi.'); load() }} />}
      </div>
    </>
  )
}

function CallDetailModal({ entry, onClose, onAutoTicket }) {
  const nav = useNavigate()
  const isLog = entry.kind === 'log'
  const c = entry.item
  const phone = isLog ? c.phoneNumber : (c.fromNumber || c.toNumber || '')
  const custName = isLog ? c.customerName : ''

  return (
    <Modal
      title={isLog ? `Chi tiết Cuộc gọi #${c.id}` : `Chi tiết Nhật ký Tổng đài ${c.callId}`}
      size="wide"
      onClose={onClose}
      footer={
        <>
          {phone && (
            <button type="button" className="btn ghost sm" onClick={() => { onClose(); nav(`/customers?q=${encodeURIComponent(phone)}`) }}>
              Tìm Khách hàng
            </button>
          )}
          <button type="button" className="btn ghost sm" onClick={() => { onClose(); nav(`/meeting?room=${encodeURIComponent('call-' + (phone || c.id || 'room'))}`) }}>
            Mở Phòng họp Video
          </button>
          {phone && (
            <button type="button" className="btn success sm" onClick={() => onAutoTicket(phone, custName)}>
              Tự tạo / Nối Ticket từ SĐT →
            </button>
          )}
        </>
      }
    >
      {isLog ? (
        <div className="dl">
          <div className="dl-item"><span className="k">Hướng cuộc gọi</span><span className="v">{c.dirText}</span></div>
          <div className="dl-item"><span className="k">Số điện thoại</span><span className="v mono">{c.phoneNumber}</span></div>
          <div className="dl-item"><span className="k">Khách hàng</span><span className="v">{c.customerName || '—'}</span></div>
          <div className="dl-item"><span className="k">Kết quả</span><span className="v"><StatusBadge value={c.outcomeText} /></span></div>
          <div className="dl-item"><span className="k">Thời lượng</span><span className="v">{c.durationSeconds} giây</span></div>
          <div className="dl-item"><span className="k">Thời điểm</span><span className="v">{fmtDateTime(c.startedAt)}</span></div>
          <div className="dl-item" style={{ gridColumn: '1 / -1' }}><span className="k">Ghi chú</span><span className="v">{c.note || '—'}</span></div>
        </div>
      ) : (
        <div className="dl">
          <div className="dl-item"><span className="k">Mã cuộc gọi</span><span className="v mono">{c.callId}</span></div>
          <div className="dl-item"><span className="k">Số gọi</span><span className="v mono">{c.fromNumber || '—'}</span></div>
          <div className="dl-item"><span className="k">Số nhận</span><span className="v mono">{c.toNumber || '—'}</span></div>
          <div className="dl-item"><span className="k">Loại</span><span className="v">{c.callType || '—'}</span></div>
          <div className="dl-item"><span className="k">Thời lượng đàm thoại</span><span className="v">{c.talkTime ?? 0} giây</span></div>
          <div className="dl-item"><span className="k">Trạng thái</span><span className="v">{c.status || '—'}</span></div>
        </div>
      )}
    </Modal>
  )
}

function LogCallModal({ onClose, onSaved }) {
  const [f, setF] = useState({ direction: 0, outcome: 0, phoneNumber: '', customerName: '', durationSeconds: 120, note: '' })
  const [err, setErr] = useState('')
  const submit = async (e) => {
    e.preventDefault()
    try { await api.logCall({ ...f, direction: Number(f.direction), outcome: Number(f.outcome), durationSeconds: Number(f.durationSeconds) }); onSaved() }
    catch (ex) { setErr(ex.message) }
  }
  return (
    <Modal title="Ghi nhận Cuộc gọi CSKH" onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="call-form" className="btn">Lưu cuộc gọi</button>
      </>
    }>
      <form id="call-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>Hướng</label><select value={f.direction} onChange={e => setF({ ...f, direction: e.target.value })}><option value={0}>Gọi đến (Inbound)</option><option value={1}>Gọi ra (Outbound)</option></select></div>
          <div><label>Kết quả</label><select value={f.outcome} onChange={e => setF({ ...f, outcome: e.target.value })}><option value={0}>Đã nghe máy</option><option value={1}>Nhỡ (Missed)</option><option value={2}>Bận / Voicemail</option></select></div>
          <PickerField label="Khách hàng" type="customer" value={f.customerName} onChange={v => setF({ ...f, customerName: v })} onPickRow={r => setF(p => ({ ...p, customerName: r.customerName || '', phoneNumber: r.phone || '' }))} />
          <div><label>Số điện thoại *</label><input value={f.phoneNumber} onChange={e => setF({ ...f, phoneNumber: e.target.value })} required /></div>
          <div><label>Thời lượng (giây)</label><input type="number" value={f.durationSeconds} onChange={e => setF({ ...f, durationSeconds: e.target.value })} /></div>
          <div style={{ gridColumn: '1 / -1' }}><label>Ghi chú</label><textarea rows={2} value={f.note} onChange={e => setF({ ...f, note: e.target.value })} /></div>
        </div>
      </form>
    </Modal>
  )
}

function ConversationsPanel() {
  const nav = useNavigate()
  const [rows, setRows] = useState([])
  const [activeId, setActiveId] = useState(null)
  const [detail, setDetail] = useState(null)
  const [text, setText] = useState('')
  const [isNote, setIsNote] = useState(false)
  const [showNew, setShowNew] = useState(false)
  const [msg, setMsg] = useState(null)

  const loadList = () => api.conversations({}).then(r => {
    setRows(r.items)
    if (!activeId && r.items[0]) setActiveId(r.items[0].id)
  }).catch(() => {})
  useEffect(() => { loadList() }, [])
  useEffect(() => { if (activeId) api.conversationGet(activeId).then(setDetail).catch(() => {}) }, [activeId])

  useVinaPageExport({
    label: 'Hội thoại Đa kênh',
    onExcel: () => api.exportTableXlsx({
      title: 'DANH SÁCH HỘI THOẠI ĐA KÊNH CSKH',
      sheetName: 'HoiThoai',
      fileName: 'hoi-thoai-da-kenh.xlsx',
      columns: [
        { header: 'Mã HT', key: 'id', width: 10 },
        { header: 'Tiêu đề', key: 'title', width: 32 },
        { header: 'Khách hàng', key: 'customerName', width: 24 },
        { header: 'Phụ trách (PIC)', key: 'pic', width: 20 },
        { header: 'Tin nhắn cuối', key: 'lastMessageSumary', width: 36 }
      ],
      rows
    }),
    onPdf: () => api.exportTablePdf({
      title: 'DANH SÁCH HỘI THOẠI ĐA KÊNH CSKH',
      subtitle: `${rows.length} luồng hội thoại`,
      fileName: 'hoi-thoai-da-kenh.pdf',
      columns: [
        { header: 'Mã', key: 'id', width: 10 },
        { header: 'Tiêu đề', key: 'title', width: 28 },
        { header: 'Khách hàng', key: 'customerName', width: 22 },
        { header: 'Phụ trách', key: 'pic', width: 18 },
        { header: 'Tóm tắt', key: 'lastMessageSumary', width: 30 }
      ],
      rows
    })
  }, [rows])

  const send = async () => {
    if (!text.trim() || !activeId) return
    try {
      await api.conversationAddMsg(activeId, { body: text.trim(), isInternal: isNote, senderType: 'AGENT', senderName: 'Agent', channelId: detail?.channelId || 1 })
      setText('')
      const d = await api.conversationGet(activeId)
      setDetail(d); loadList()
    } catch (e) { setMsg({ ok: false, text: e.message }) }
  }

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">Hội thoại & Chat đa kênh</h2>
          <div className="muted">Quản lý luồng hội thoại khách hàng · Nhắn tin & Ghi chú nội bộ · Ghim tin nhắn</div>
        </div>
        <button type="button" className="btn sm" onClick={() => setShowNew(true)}>+ Tạo Hội thoại</button>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div style={{ display: 'grid', gridTemplateColumns: '320px 1fr', gap: 14 }}>
        <div className="table-wrap" style={{ maxHeight: 500, overflowY: 'auto' }}>
          <table>
            <tbody>
              {rows.map(c => (
                <tr key={c.id} {...clickableRowProps(() => setActiveId(c.id), `Mở hội thoại ${c.title || c.id}`)} style={{ cursor: 'pointer', ...(c.id === activeId ? { background: 'var(--brand-soft)' } : {}) }}>
                  <td>
                    <div><b>{c.title || `Hội thoại #${c.id}`}</b></div>
                    <div className="muted" style={{ fontSize: 12 }}>{c.customerName} · PIC: {c.pic || '—'}</div>
                    <div className="muted" style={{ fontSize: 11.5 }}>{c.lastMessageSumary || ''}</div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        <div style={{ border: '1px solid var(--border)', borderRadius: 8, padding: 12 }}>
          {!detail ? <div className="muted">Chọn 1 hội thoại để xem chi tiết.</div> : (
            <>
              <div className="row" style={{ marginBottom: 10 }}>
                <h3 style={{ margin: 0 }}>{detail.title}</h3>
                <span className="pill">{detail.customer?.name || detail.customerName}</span>
                <div className="sp" />
                <button
                  type="button"
                  className="btn ghost xs"
                  onClick={() => nav(`/etickets?createFor=${encodeURIComponent(detail.customer?.code || '')}&name=${encodeURIComponent(detail.customer?.name || detail.customerName || '')}`)}
                >
                  + Tạo eTicket
                </button>
                <button type="button" className="btn ghost xs" onClick={async () => { await api.conversationMarkRead(detail.id); loadList() }}>Đánh dấu đã đọc</button>
              </div>
              <div className="msg-list">
                {(detail.messages || []).map(m => (
                  <div key={m.id} className={`msg-item ${m.isInternal ? 'note' : ''} ${m.isPinned ? 'pinned' : ''}`}>
                    <div className="row">
                      <b>{m.senderName || m.senderType}</b>
                      {m.isInternal && <span className="pill">Nội bộ</span>}
                      <div className="sp" />
                      <button type="button" className="btn ghost xs" onClick={async () => {
                        await api.conversationPinMsg(detail.id, m.id)
                        setDetail(await api.conversationGet(detail.id))
                      }}>{m.isPinned ? 'Bỏ ghim' : 'Ghim'}</button>
                    </div>
                    <div>{m.body}</div>
                  </div>
                ))}
              </div>
              <div className="row">
                <input style={{ flex: 1 }} value={text} onChange={e => setText(e.target.value)} onKeyDown={e => e.key === 'Enter' && send()} placeholder="Nhập tin nhắn phản hồi hoặc ghi chú..." />
                <label className="row" style={{ margin: 0 }}><input type="checkbox" checked={isNote} onChange={e => setIsNote(e.target.checked)} /> Nội bộ</label>
                <button type="button" className="btn sm" onClick={send}>Gửi</button>
              </div>
            </>
          )}
        </div>
      </div>

      {showNew && <ConvCreateModal onClose={() => setShowNew(false)} onSaved={(id) => { setShowNew(false); setActiveId(id); loadList() }} />}
    </div>
  )
}

function ConvCreateModal({ onClose, onSaved }) {
  const defaultDeadline = () => {
    const d = new Date(Date.now() + 24 * 3600 * 1000)
    const pad = (n) => String(n).padStart(2, '0')
    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())} ${pad(d.getHours())}:${pad(d.getMinutes())}`
  }
  const [f, setF] = useState({
    title: '',
    customerName: '',
    customerPhone: '',
    channelId: 6,
    statusId: 1,
    priorityId: 2,
    deadline: defaultDeadline(),
    picId: 1
  })
  const [err, setErr] = useState('')
  const submit = async (e) => {
    e.preventDefault()
    setErr('')
    try {
      const r = await api.conversationCreate({
        ...f,
        channelId: Number(f.channelId),
        statusId: Number(f.statusId) || 1,
        priorityId: Number(f.priorityId) || 2,
        picId: Number(f.picId) || 1
      })
      onSaved(r.id)
    } catch (ex) {
      setErr(ex.message)
    }
  }
  return (
    <Modal title="Tạo Hội thoại mới" onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="conv-form" className="btn">Tạo hội thoại</button>
      </>
    }>
      <form id="conv-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div style={{ gridColumn: '1 / -1' }}><label>Tiêu đề *</label><input value={f.title} onChange={e => setF({ ...f, title: e.target.value })} placeholder="Nhập tiêu đề hội thoại..." required /></div>
          <PickerField label="Khách hàng" type="customer" value={f.customerName} onChange={v => setF({ ...f, customerName: v })} onPickRow={r => setF(p => ({ ...p, customerName: r.customerName || '', customerPhone: r.phone || '' }))} required />
          <div><label>Số điện thoại</label><input value={f.customerPhone} onChange={e => setF({ ...f, customerPhone: e.target.value })} placeholder="09xxxxxxxx" /></div>
          <div>
            <label>Trạng thái *</label>
            <select value={f.statusId} onChange={e => setF({ ...f, statusId: Number(e.target.value) })} required>
              <option value={1}>Mới tạo</option>
              <option value={2}>Đang xử lý</option>
              <option value={3}>Chờ phản hồi khách hàng</option>
              <option value={4}>Đã giải quyết</option>
              <option value={5}>Đã đóng</option>
            </select>
          </div>
          <div>
            <label>Kênh tiếp nhận</label>
            <select value={f.channelId} onChange={e => setF({ ...f, channelId: Number(e.target.value) })}>
              <option value={6}>Chat trực tuyến / Web</option>
              <option value={1}>Tổng đài Hotline</option>
              <option value={2}>Zalo OA</option>
              <option value={3}>Facebook</option>
              <option value={4}>Email</option>
            </select>
          </div>
          <div>
            <label>Mức ưu tiên</label>
            <select value={f.priorityId} onChange={e => setF({ ...f, priorityId: Number(e.target.value) })}>
              <option value={1}>Thấp</option>
              <option value={2}>Bình thường</option>
              <option value={3}>Cao</option>
              <option value={4}>Khẩn cấp</option>
            </select>
          </div>
          <div>
            <label>Hạn xử lý (SLA)</label>
            <input value={f.deadline} onChange={e => setF({ ...f, deadline: e.target.value })} placeholder="yyyy-MM-dd HH:mm" />
          </div>
        </div>
      </form>
    </Modal>
  )
}

function WorksSlaPanel() {
  const [works, setWorks] = useState([])
  const [slas, setSlas] = useState([])
  const [selectedWork, setSelectedWork] = useState(null)
  const [selectedSla, setSelectedSla] = useState(null)
  useEffect(() => {
    api.works({}).then(r => setWorks(r.items)).catch(() => {})
    api.slas().then(r => setSlas(r.items)).catch(() => {})
  }, [])

  useVinaPageExport({
    label: 'Công việc Xử lý & Cấu hình SLA',
    onExcel: () => api.exportTableXlsx({
      title: 'CÔNG VIỆC XỬ LÝ CSKH & SLA',
      sheetName: 'CongViecSLA',
      fileName: 'cong-viec-sla-cskh.xlsx',
      columns: [
        { header: 'Tên công việc', key: 'name', width: 34 },
        { header: 'Bắt đầu', key: 'start', width: 18 },
        { header: 'Kết thúc', key: 'end', width: 18 },
        { header: 'Hạn chót', key: 'deadline', width: 18 },
        { header: 'Trạng thái', key: 'statusDesc', width: 18 }
      ],
      rows: works.map(w => ({ ...w, statusDesc: w.statusDesc || w.status }))
    }),
    onPdf: () => api.exportTablePdf({
      title: 'CÔNG VIỆC XỬ LÝ CSKH & SLA',
      subtitle: `${works.length} công việc · ${slas.length} chính sách SLA`,
      fileName: 'cong-viec-sla-cskh.pdf',
      columns: [
        { header: 'Tên công việc', key: 'name', width: 34 },
        { header: 'Bắt đầu', key: 'start', width: 18 },
        { header: 'Kết thúc', key: 'end', width: 18 },
        { header: 'Trạng thái', key: 'statusDesc', width: 18 }
      ],
      rows: works.map(w => ({ ...w, statusDesc: w.statusDesc || w.status }))
    })
  }, [works, slas.length])

  return (
    <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 16 }}>
      <div className="card">
        <div className="card-header"><h3 className="card-title">Công việc xử lý CSKH ({works.length})</h3></div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>Tên công việc</th><th>Bắt đầu</th><th>Kết thúc</th><th>Trạng thái</th></tr></thead>
            <tbody>
              {works.map(w => (
                <tr key={w.id} {...clickableRowProps(() => setSelectedWork(w), `Xem công việc ${w.name}`)}>
                  <td><b>{w.name}</b></td><td className="mono">{w.start}</td><td className="mono">{w.end}</td><td>{w.statusDesc || w.status}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
      <div className="card">
        <div className="card-header"><h3 className="card-title">Cấu hình SLA ({slas.length})</h3></div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>Hạng</th><th>Mô tả</th><th>Phản hồi đầu</th><th>Xử lý</th><th>TT</th></tr></thead>
            <tbody>
              {slas.map(s => (
                <tr key={s.id} {...clickableRowProps(() => setSelectedSla(s), `Xem cấu hình SLA ${s.level}`)}>
                  <td><b>{s.level}</b></td><td>{s.description}</td><td>{s.firstResponseTimeDesc}</td><td>{s.resolutionTimeDesc}</td><td><StatusBadge value={String(s.isActive)} /></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>

      {selectedWork && (
        <Modal title={`Chi tiết Công việc — ${selectedWork.name}`} onClose={() => setSelectedWork(null)}>
          <div className="dl">
            <div className="dl-item"><span className="k">Tên công việc</span><span className="v">{selectedWork.name}</span></div>
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v">{selectedWork.statusDesc || selectedWork.status}</span></div>
            <div className="dl-item"><span className="k">Bắt đầu</span><span className="v mono">{selectedWork.start || '—'}</span></div>
            <div className="dl-item"><span className="k">Kết thúc</span><span className="v mono">{selectedWork.end || '—'}</span></div>
            <div className="dl-item"><span className="k">Hạn chót</span><span className="v mono">{selectedWork.deadline || '—'}</span></div>
            <div className="dl-item"><span className="k">Địa điểm</span><span className="v">{selectedWork.workPlace || '—'}</span></div>
            {selectedWork.description && (
              <div className="dl-item" style={{ gridColumn: '1 / -1' }}><span className="k">Mô tả</span><span className="v">{selectedWork.description}</span></div>
            )}
          </div>
        </Modal>
      )}

      {selectedSla && (
        <Modal title={`Chi tiết Cấu hình SLA — ${selectedSla.level}`} onClose={() => setSelectedSla(null)}>
          <div className="dl">
            <div className="dl-item"><span className="k">Hạng SLA</span><span className="v">{selectedSla.level}</span></div>
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={String(selectedSla.isActive)} /></span></div>
            <div className="dl-item"><span className="k">Phản hồi đầu</span><span className="v mono">{selectedSla.firstResponseTimeDesc || '—'}</span></div>
            <div className="dl-item"><span className="k">Phản hồi tiếp theo</span><span className="v mono">{selectedSla.everyResponseTimeDesc || '—'}</span></div>
            <div className="dl-item"><span className="k">Thời gian xử lý</span><span className="v mono">{selectedSla.resolutionTimeDesc || '—'}</span></div>
            <div className="dl-item" style={{ gridColumn: '1 / -1' }}><span className="k">Mô tả</span><span className="v">{selectedSla.description || '—'}</span></div>
          </div>
        </Modal>
      )}
    </div>
  )
}
