/**
 * CallsConversationsPage.jsx — Quản lý Tổng đài, Nhật ký Cuộc gọi, CTI Screen-pop -> Auto-Ticket, Hội thoại đa kênh và Công việc SLA.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { PhoneCall } from 'lucide-react'
import { api, exportRowsToCsv, fmtDateTime } from '../api'
import { Flash, Modal, PickerField, StatusBadge, clickableRowProps } from '../components/UiKit'
import { SkyCsSplitWorkspace, SkyField } from '../components/SkyCsWorkspace'
import { useVinaPageExport } from '../vinacore-ui/components/VinaPageExportContext'

/** Trang điều phối Tổng đài & Hội thoại đa kênh theo chuẩn SkyCS */
export default function CallsConversationsPage() {
  const [sp, setSp] = useSearchParams()
  const nav = useNavigate()
  const initTab = sp.get('tab') || 'calls'
  const initPhone = sp.get('phone') || ''
  const initName = sp.get('name') || ''
  const [tab, setTab] = useState(['calls', 'conversations', 'works'].includes(initTab) ? initTab : 'calls')

  useEffect(() => {
    const t = sp.get('tab')
    if (t && ['calls', 'conversations', 'works'].includes(t)) setTab(t)
  }, [sp])

  const switchTab = (next) => {
    setTab(next)
    const nextSp = new URLSearchParams(sp)
    nextSp.set('tab', next)
    setSp(nextSp, { replace: true })
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', flex: 1 }}>
      {tab === 'calls' && <CallsPanel initialPhone={initPhone} initialName={initName} activeTab={tab} onSwitchTab={switchTab} />}
      {tab !== 'calls' && (
        <>
          <div className="sky-status-tabs" role="tablist">
            <button type="button" className={`sky-status-tab ${tab === 'calls' ? 'active' : ''}`} onClick={() => switchTab('calls')}>
              Tổng đài &amp; Cuộc gọi
            </button>
            <button type="button" className={`sky-status-tab ${tab === 'conversations' ? 'active' : ''}`} onClick={() => switchTab('conversations')}>
              Hội thoại đa kênh
            </button>
            <button type="button" className={`sky-status-tab ${tab === 'works' ? 'active' : ''}`} onClick={() => switchTab('works')}>
              Công việc &amp; SLA
            </button>
            <button
              type="button"
              className="sky-status-tab"
              style={{ marginLeft: 'auto', color: '#8e53b0' }}
              onClick={() => nav('/meeting')}
            >
              Phòng họp Video →
            </button>
          </div>
          <div style={{ padding: '16px 20px 68px' }}>
            {tab === 'conversations' && <ConversationsPanel />}
            {tab === 'works' && <WorksSlaPanel />}
          </div>
        </>
      )}
    </div>
  )
}

function CallsPanel({ initialPhone = '', initialName = '', activeTab = 'calls', onSwitchTab }) {
  const nav = useNavigate()
  const [rows, setRows] = useState([])
  const [callCalls, setCallCalls] = useState([])
  const [stats, setStats] = useState(null)
  const [pop, setPop] = useState(null)
  const [cust360, setCust360] = useState(null)
  const [ctiPhone, setCtiPhone] = useState(initialPhone || '')
  const [ctiName, setCtiName] = useState(initialName || '')
  const [ctiBusy, setCtiBusy] = useState(false)
  const [showLog, setShowLog] = useState(false)
  const [selectedCall, setSelectedCall] = useState(null)
  const [msg, setMsg] = useState(null)
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [draft, setDraft] = useState({ phone: '', customer: '', direction: '', outcome: '' })
  const [applied, setApplied] = useState({ phone: '', customer: '', direction: '', outcome: '' })

  useEffect(() => {
    if (initialPhone) setCtiPhone(initialPhone)
    if (initialName) setCtiName(initialName)
  }, [initialPhone, initialName])

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 5000) }
  const load = () => {
    api.calls({}).then(r => setRows(r.items || [])).catch((e) => flash(false, e?.message || 'Không tải được lịch sử cuộc gọi.'))
    api.callStats().then(setStats).catch((e) => flash(false, e?.message || 'Không tải được thống kê cuộc gọi.'))
    api.callCalls({ page: 1, pageSize: 20 }).then(r => setCallCalls(r.items || [])).catch((e) => flash(false, e?.message || 'Không tải được nhật ký Call_Call.'))
  }
  useEffect(() => { load() }, [])

  const filteredRows = useMemo(() => {
    return rows.filter(c => {
      if (applied.phone && !String(c.phoneNumber || '').toLowerCase().includes(applied.phone.toLowerCase())) return false
      if (applied.customer && !String(c.customerName || '').toLowerCase().includes(applied.customer.toLowerCase())) return false
      if (applied.direction && !String(c.dirText || '').toLowerCase().includes(applied.direction.toLowerCase())) return false
      if (applied.outcome && !String(c.outcomeText || '').toLowerCase().includes(applied.outcome.toLowerCase())) return false
      return true
    })
  }, [rows, applied])

  const pagedRows = useMemo(() => filteredRows.slice((page - 1) * pageSize, page * pageSize), [filteredRows, page, pageSize])

  useVinaPageExport({
    screenKey: 'calls',
    title: 'Tổng đài & Hội thoại',
    primaryAction: { label: 'Ghi cuộc gọi', onClick: () => setShowLog(true) },
    onExportCsv: () => exportRowsToCsv('cuoc-goi.csv', filteredRows),
    onExportExcel: () => api.exportTableXlsx({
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
      rows: filteredRows
    }),
    onExportPdf: () => api.exportTablePdf({
      title: 'LỊCH SỬ CUỘC GỌI TỔNG ĐÀI',
      subtitle: `${filteredRows.length} cuộc gọi`,
      fileName: 'cuoc-goi-cskh.pdf',
      columns: [
        { header: 'Hướng', key: 'dirText', width: 14 },
        { header: 'SĐT', key: 'phoneNumber', width: 16 },
        { header: 'Khách hàng', key: 'customerName', width: 26 },
        { header: 'Kết quả', key: 'outcomeText', width: 16 },
        { header: 'Ghi chú', key: 'note', width: 30 }
      ],
      rows: filteredRows
    })
  })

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
      } catch (err) { console.warn('[VinaCore]', err?.message || err); }
    } catch (ex) {
      flash(false, ex.message)
    } finally {
      setCtiBusy(false)
    }
  }

  return (
    <>
      <SkyCsSplitWorkspace
        filterTitle="Tìm kiếm"
        statusTabs={[
          { key: 'calls', label: 'Tổng đài & Cuộc gọi', count: rows.length },
          { key: 'conversations', label: 'Hội thoại đa kênh' },
          { key: 'works', label: 'Công việc & SLA' },
        ]}
        activeStatusTab={activeTab}
        onStatusTabChange={(k) => onSwitchTab(k)}
        onSearch={() => { setPage(1); setApplied({ ...draft }) }}
        onReset={() => {
          const empty = { phone: '', customer: '', direction: '', outcome: '' }
          setDraft(empty); setApplied(empty); setPage(1)
        }}
        page={page}
        pageSize={pageSize}
        total={filteredRows.length}
        onPage={setPage}
        onPageSize={(ps) => { setPageSize(ps); setPage(1) }}
        toolbarLeft={
          stats ? (
            <span className="muted" style={{ fontSize: 12 }}>
              Hôm nay: <b>{stats.todayTotal}</b> · Nhỡ: <b style={{ color: 'var(--err)' }}>{stats.missed}</b> · TB: <b>{stats.avgSeconds}s</b>
            </span>
          ) : null
        }
        banner={
          <>
            {msg && <Flash msg={msg} onClose={() => setMsg(null)} />}
            <div className="cti-hero" style={{ marginBottom: 8 }}>
              <form onSubmit={triggerInbound} className="row" style={{ gap: 8, alignItems: 'flex-end' }}>
                <div style={{ flex: '1 1 220px', minWidth: 180 }}>
                  <PickerField
                    label="CTI Screen-Pop · SĐT gọi đến *"
                    type="customer"
                    name="ctiPhone"
                    value={ctiPhone}
                    onChange={setCtiPhone}
                    onPickRow={r => { setCtiPhone(r.phone || ''); setCtiName(r.customerName || '') }}
                    placeholder="Nhập SĐT hoặc bấm Chọn..."
                    required
                  />
                </div>
                <div style={{ flex: '1 1 180px', minWidth: 160 }}>
                  <label htmlFor="cti-customer-name">Tên khách hàng</label>
                  <input
                    id="cti-customer-name"
                    value={ctiName}
                    onChange={e => setCtiName(e.target.value)}
                    placeholder="Tự nhận diện nếu có..."
                  />
                </div>
                <button type="submit" id="cti-inbound-btn" className="btn sm" disabled={ctiBusy}>
                  <PhoneCall size={14} /> {ctiBusy ? 'Đang tiếp nhận...' : 'Nhận cuộc gọi & Auto-Ticket'}
                </button>
              </form>

              {pop && (
                <div className="cti-result" data-testid="cti-screenpop-result">
                  <div className="row" style={{ justifyContent: 'space-between', marginBottom: 8 }}>
                    <div className="row">
                      <b>Screen-pop: {pop.customerName}</b>
                      <span className={`badge ${pop.ticketIsNew ? 'success' : 'info'}`}>
                        {pop.ticketIsNew ? 'Tự tạo phiếu mới' : 'Nối phiếu đang mở'}
                      </span>
                      <span className="badge primary mono" data-testid="cti-ticket-code">{pop.etTicketId || pop.ticketCode}</span>
                      <span className="pill mono">Call #{pop.callId}</span>
                    </div>
                    <div className="row">
                      <button
                        type="button"
                        id="cti-open-ticket-btn"
                        className="btn xs"
                        onClick={() => nav(pop.etTicketId
                          ? `/etickets?ticketId=${encodeURIComponent(pop.etTicketId)}`
                          : `/etickets?tab=legacy&legacyId=${pop.ticketId}&q=${encodeURIComponent(pop.ticketCode)}`)}
                      >
                        Mở Ticket {pop.etTicketId || pop.ticketCode} →
                      </button>
                      <button type="button" className="btn gray xs" onClick={() => setPop(null)}>Đóng</button>
                    </div>
                  </div>
                  {cust360?.customer && (
                    <div className="muted" style={{ fontSize: 12 }}>
                      Hồ sơ 360°: <b>{cust360.customer.customerCode} — {cust360.customer.customerName}</b> · {(cust360.etTickets || []).length} eTicket · {(cust360.calls || []).length} Cuộc gọi
                    </div>
                  )}
                </div>
              )}
            </div>
          </>
        }
        filterFields={
          <>
            <SkyField label="Số điện thoại">
              <input value={draft.phone} onChange={e => setDraft({ ...draft, phone: e.target.value })} placeholder="Nhập" />
            </SkyField>
            <SkyField label="Khách hàng">
              <input value={draft.customer} onChange={e => setDraft({ ...draft, customer: e.target.value })} placeholder="Nhập" />
            </SkyField>
            <SkyField label="Hướng gọi">
              <select value={draft.direction} onChange={e => setDraft({ ...draft, direction: e.target.value })}>
                <option value="">Chọn</option>
                <option value="Inbound">Gọi đến (Inbound)</option>
                <option value="Outbound">Gọi ra (Outbound)</option>
              </select>
            </SkyField>
            <SkyField label="Kết quả">
              <input value={draft.outcome} onChange={e => setDraft({ ...draft, outcome: e.target.value })} placeholder="Nhập" />
            </SkyField>
          </>
        }
      >
        <table className="sky-grid">
          <thead>
            <tr>
              <th className="sky-col-stt-cell">STT</th>
              <th>Hướng</th>
              <th>Số điện thoại</th>
              <th>Khách hàng</th>
              <th>Kết quả</th>
              <th>Thời lượng</th>
              <th>Ghi chú</th>
              <th>Thời gian</th>
            </tr>
          </thead>
          <tbody>
            {pagedRows.length === 0 && (
              <tr><td colSpan={8} className="center muted" style={{ padding: 28 }}>Chưa có cuộc gọi phù hợp.</td></tr>
            )}
            {pagedRows.map((c, idx) => (
              <tr key={c.id} {...clickableRowProps(() => setSelectedCall({ kind: 'log', item: c }), `Xem chi tiết cuộc gọi ${c.phoneNumber}`)}>
                <td className="sky-col-stt-cell">{(page - 1) * pageSize + idx + 1}</td>
                <td><span className="pill">{c.dirText}</span></td>
                <td className="mono">
                  <button type="button" className="sky-id-link mono" onClick={e => { e.stopPropagation(); setSelectedCall({ kind: 'log', item: c }) }}>
                    {c.phoneNumber}
                  </button>
                </td>
                <td>{c.customerName}</td>
                <td><StatusBadge value={c.outcomeText} /></td>
                <td className="mono">{c.durationSeconds}s</td>
                <td className="sky-cell-truncate">{c.note || ''}</td>
                <td className="mono">{fmtDateTime(c.startedAt)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </SkyCsSplitWorkspace>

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
  }).catch((e) => setMsg({ ok: false, text: e?.message || 'Không tải được danh sách hội thoại.' }))
  useEffect(() => { loadList() }, [])
  useEffect(() => {
    if (activeId) {
      api.conversationGet(activeId).then(setDetail).catch((e) => setMsg({ ok: false, text: e?.message || 'Không tải được chi tiết hội thoại.' }))
    }
  }, [activeId])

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
    api.works({}).then(r => setWorks(r.items)).catch((e) => console.warn('Không tải được danh sách công việc:', e?.message || e))
    api.slas().then(r => setSlas(r.items)).catch((e) => console.warn('Không tải được cấu hình SLA:', e?.message || e))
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
