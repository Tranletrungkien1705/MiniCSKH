/**
 * CallsConversationsPage.jsx — Quản lý Tổng đài, Nhật ký Cuộc gọi, CTI Screen-pop, Hội thoại đa kênh và Công việc SLA.
 */
import React, { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { api, exportRowsToCsv, fmtDateTime } from '../api'
import { Flash, Modal, PickerField, StatusBadge } from '../components/UiKit'

/** Trang điều phối Tổng đài & Hội thoại đa kênh */
export default function CallsConversationsPage() {
  const [sp] = useSearchParams()
  const initTab = sp.get('tab') || 'calls'
  const [tab, setTab] = useState(['calls', 'conversations', 'works'].includes(initTab) ? initTab : 'calls')

  return (
    <div>
      <div className="tabs">
        <button type="button" className={`tab-btn ${tab === 'calls' ? 'active' : ''}`} onClick={() => setTab('calls')}>Tổng đài, Cuộc gọi & CTI Screen-pop</button>
        <button type="button" className={`tab-btn ${tab === 'conversations' ? 'active' : ''}`} onClick={() => setTab('conversations')}>Hội thoại đa kênh</button>
        <button type="button" className={`tab-btn ${tab === 'works' ? 'active' : ''}`} onClick={() => setTab('works')}>Công việc & SLA</button>
      </div>
      {tab === 'calls' && <CallsPanel />}
      {tab === 'conversations' && <ConversationsPanel />}
      {tab === 'works' && <WorksSlaPanel />}
    </div>
  )
}

function CallsPanel() {
  const [rows, setRows] = useState([])
  const [callCalls, setCallCalls] = useState([])
  const [stats, setStats] = useState(null)
  const [pop, setPop] = useState(null)
  const [ctiPhone, setCtiPhone] = useState('0901234567')
  const [showLog, setShowLog] = useState(false)
  const [msg, setMsg] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }
  const load = () => {
    api.calls({}).then(r => setRows(r.items)).catch(() => {})
    api.callStats().then(setStats).catch(() => {})
    api.callCalls({ page: 1, pageSize: 20 }).then(r => setCallCalls(r.items)).catch(() => {})
  }
  useEffect(() => { load() }, [])

  const triggerInbound = async () => {
    if (!ctiPhone.trim()) return
    try {
      const r = await api.inboundCall({ phone: ctiPhone.trim() })
      setPop(r)
      flash(true, `CTI Screen-pop: ${r.customerName} — Ticket ${r.ticketCode}`)
      load()
    } catch (e) { flash(false, e.message) }
  }

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">Lịch sử Cuộc gọi Tổng đài & CTI Screen-pop</h2>
          <div className="muted">Giả lập cuộc gọi đến tự động nhận diện khách & nối/tạo ticket · Ghi log cuộc gọi</div>
        </div>
        <div className="row">
          <input style={{ width: 150 }} value={ctiPhone} onChange={e => setCtiPhone(e.target.value)} placeholder="SĐT gọi đến..." />
          <button type="button" className="btn success sm" onClick={triggerInbound}>Cuộc gọi đến (CTI)</button>
          <button type="button" className="btn ghost sm" onClick={() => exportRowsToCsv('cuoc-goi.csv', rows)}>Xuất CSV</button>
          <button type="button" className="btn sm" onClick={() => setShowLog(true)}>+ Ghi cuộc gọi</button>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />

      {pop && (
        <div className="card" style={{ borderLeft: '4px solid var(--primary)', background: '#faf5ff' }}>
          <div className="row">
            <b>Screen-pop CTI: {pop.customerName}</b>
            <span className="pill">{pop.ticketIsNew ? 'Tạo ticket mới' : 'Nối vào ticket mở'}: {pop.ticketCode}</span>
            <div className="sp" />
            <button type="button" className="btn gray xs" onClick={() => setPop(null)}>Đóng</button>
          </div>
          <div className="muted" style={{ marginTop: 4 }}>Lịch sử phiếu: {pop.historyCount}</div>
        </div>
      )}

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
              <tr key={c.id}>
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
          <div className="section-h"><span>Dữ liệu Tổng đài Call_Call ({callCalls.length})</span></div>
          <div className="table-wrap">
            <table>
              <thead><tr><th>CallId</th><th>Số gọi</th><th>Số nhận</th><th>Loại</th><th>Thời lượng</th><th>Trạng thái</th></tr></thead>
              <tbody>
                {callCalls.map(cc => (
                  <tr key={cc.callId || cc.id}><td className="mono">{cc.callId}</td><td className="mono">{cc.fromNumber}</td><td className="mono">{cc.toNumber}</td><td>{cc.callType}</td><td>{cc.talkTime}s</td><td>{cc.status}</td></tr>
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}

      {showLog && <LogCallModal onClose={() => setShowLog(false)} onSaved={() => { setShowLog(false); flash(true, 'Đã ghi log cuộc gọi.'); load() }} />}
    </div>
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
          <h2 className="card-title">Hội thoại & Chat đa kênh (SkyCS Conversation)</h2>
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
                <tr key={c.id} className="clickable" style={c.id === activeId ? { background: '#f5f3ff' } : undefined} onClick={() => setActiveId(c.id)}>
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
  const [f, setF] = useState({ title: '', customerName: '', customerPhone: '', channelId: 6 })
  const [err, setErr] = useState('')
  const submit = async (e) => {
    e.preventDefault()
    try { const r = await api.conversationCreate({ ...f, channelId: Number(f.channelId) }); onSaved(r.id) }
    catch (ex) { setErr(ex.message) }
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
          <div style={{ gridColumn: '1 / -1' }}><label>Tiêu đề *</label><input value={f.title} onChange={e => setF({ ...f, title: e.target.value })} required /></div>
          <PickerField label="Khách hàng *" type="customer" value={f.customerName} onChange={v => setF({ ...f, customerName: v })} onPickRow={r => setF(p => ({ ...p, customerName: r.customerName || '', customerPhone: r.phone || '' }))} required />
          <div><label>SĐT</label><input value={f.customerPhone} onChange={e => setF({ ...f, customerPhone: e.target.value })} /></div>
        </div>
      </form>
    </Modal>
  )
}

function WorksSlaPanel() {
  const [works, setWorks] = useState([])
  const [slas, setSlas] = useState([])
  useEffect(() => {
    api.works({}).then(r => setWorks(r.items)).catch(() => {})
    api.slas().then(r => setSlas(r.items)).catch(() => {})
  }, [])

  return (
    <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 16 }}>
      <div className="card">
        <div className="card-header"><h3 className="card-title">Công việc CSKH (Work — {works.length})</h3></div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>Tên công việc</th><th>Bắt đầu</th><th>Kết thúc</th><th>Trạng thái</th></tr></thead>
            <tbody>
              {works.map(w => <tr key={w.id}><td>{w.name}</td><td className="mono">{w.start}</td><td className="mono">{w.end}</td><td>{w.statusDesc || w.status}</td></tr>)}
            </tbody>
          </table>
        </div>
      </div>
      <div className="card">
        <div className="card-header"><h3 className="card-title">Cấu hình SLA SkyCS ({slas.length})</h3></div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>Hạng</th><th>Mô tả</th><th>Phản hồi đầu</th><th>Xử lý</th><th>TT</th></tr></thead>
            <tbody>
              {slas.map(s => <tr key={s.id}><td><b>{s.level}</b></td><td>{s.description}</td><td>{s.firstResponseTimeDesc}</td><td>{s.resolutionTimeDesc}</td><td><StatusBadge value={String(s.isActive)} /></td></tr>)}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  )
}
