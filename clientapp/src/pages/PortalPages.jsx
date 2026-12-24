/**
 * PortalPages.jsx — Cổng Tự phục vụ Khách hàng 100% React SPA (/portal, /portal/new-ticket, /portal/track)
 * và Trang Khảo sát hài lòng CSAT / NPS (/survey/:token).
 */
import React, { useEffect, useState } from 'react'
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { ArrowRight, Headphones } from 'lucide-react'
import { api, ET_PRIORITIES, ET_TYPES, fmtDateTime } from '../api'
import { Flash, Modal, StatusBadge } from '../components/UiKit'
import {
  VinaAppSwitcherButton,
  VinaLanguageSwitcher,
  VinaNotifBell,
  VinaRowDetailHost,
} from '../vinacore-ui'

function PortalShell({ title, subtitle, activePath, children }) {
  return (
    <div style={{ minHeight: '100vh', background: 'var(--bg)', display: 'flex', flexDirection: 'column' }}>
      <VinaRowDetailHost />
      <header className="cskh-topbar cskh-portal-topbar">
        <div className="cskh-topbar-left">
          <VinaAppSwitcherButton />
          <Link to="/portal" className="cskh-brand">
            <div className="cskh-brand-mark"><Headphones size={18} strokeWidth={1.85} aria-hidden="true" /></div>
            <div>
              <div className="cskh-brand-name">VinaCore CSKH · Cổng Hỗ trợ</div>
              <div className="cskh-brand-sub">Tự phục vụ Khách hàng 24/7</div>
            </div>
          </Link>
        </div>
        <nav className="cskh-portal-tabs">
          <Link to="/portal" className={`cskh-portal-tab ${activePath === '/portal' ? 'active' : ''}`} style={{ textDecoration: 'none' }}>Kho Tri thức</Link>
          <Link to="/portal/new-ticket" className={`cskh-portal-tab ${activePath === '/portal/new-ticket' ? 'active' : ''}`} style={{ textDecoration: 'none' }}>Gửi Yêu cầu mới</Link>
          <Link to="/portal/track" className={`cskh-portal-tab ${activePath === '/portal/track' ? 'active' : ''}`} style={{ textDecoration: 'none' }}>Tra cứu Phiếu</Link>
        </nav>
        <div className="cskh-top-right">
          <VinaNotifBell />
          <VinaLanguageSwitcher />
          <Link to="/" className="vc-tb-btn cskh-portal-agent-link">
            <span>Cổng Chuyên viên</span>
            <ArrowRight size={15} strokeWidth={1.85} aria-hidden="true" />
          </Link>
        </div>
      </header>
      <main style={{ flex: 1, maxWidth: 1120, width: '100%', margin: '0 auto', padding: '24px 20px 48px' }}>
        <div style={{ marginBottom: 18 }}>
          <h1 style={{ margin: 0, fontSize: 22, fontWeight: 800, color: 'var(--text)' }}>{title}</h1>
          {subtitle && <div className="muted" style={{ marginTop: 4 }}>{subtitle}</div>}
        </div>
        {children}
      </main>
    </div>
  )
}

export function PortalHomePage({ mode = 'kb' }) {
  const nav = useNavigate()
  const [sp] = useSearchParams()
  const [q, setQ] = useState(sp.get('q') || '')
  const [articles, setArticles] = useState([])
  const [viewPost, setViewPost] = useState(null)
  const [loading, setLoading] = useState(false)
  const [err, setErr] = useState('')

  // New Ticket form state
  const [form, setForm] = useState({
    customerName: '',
    customerPhone: '',
    customerEmail: '',
    ticketType: 'SUPPORT',
    priority: 'NORMAL',
    subject: '',
    description: ''
  })
  const [submitting, setSubmitting] = useState(false)
  const [createdInfo, setCreatedInfo] = useState(null)

  const loadKb = async (kw = q) => {
    setLoading(true); setErr('')
    try {
      const r = await api.portalKb(kw)
      setArticles(r.items || [])
    } catch (e) { setErr(e.message) }
    finally { setLoading(false) }
  }

  useEffect(() => {
    if (mode === 'kb') loadKb(sp.get('q') || '')
  }, [mode])

  const submitTicket = async (e) => {
    e.preventDefault()
    setSubmitting(true); setErr(''); setCreatedInfo(null)
    try {
      const r = await api.portalCreateTicket(form)
      setCreatedInfo(r)
      setForm({ customerName: '', customerPhone: '', customerEmail: '', ticketType: 'SUPPORT', priority: 'NORMAL', subject: '', description: '' })
    } catch (ex) { setErr(ex.message) }
    finally { setSubmitting(false) }
  }

  if (mode === 'new-ticket') {
    return (
      <PortalShell
        title="Gửi Yêu cầu Hỗ trợ Trực tuyến"
        subtitle="Tự động phân bổ phòng ban chuyên trách và cam kết thời hạn xử lý SLA theo giờ làm việc"
        activePath="/portal/new-ticket"
      >
        <Flash msg={err ? { ok: false, text: err } : null} onClose={() => setErr('')} />
        {createdInfo && (
          <div className="card" style={{ borderColor: 'var(--ok-border)', background: 'var(--ok-bg)' }}>
            <h3 style={{ margin: '0 0 6px', color: '#065f46' }}>Đã tiếp nhận phiếu hỗ trợ thành công!</h3>
            <div>Mã phiếu của bạn: <b className="mono">{createdInfo.ticketID}</b> · Hạn SLA dự kiến: <b className="mono">{createdInfo.ticketDeadline}</b></div>
            <div className="muted" style={{ marginTop: 4 }}>Phụ trách: {createdInfo.departmentName} ({createdInfo.agentName})</div>
            <div className="row" style={{ marginTop: 12 }}>
              <button type="button" className="btn sm" onClick={() => nav(`/portal/track?ticketId=${encodeURIComponent(createdInfo.ticketID)}`)}>
                Theo dõi tiến độ phiếu này →
              </button>
            </div>
          </div>
        )}
        <div className="card">
          <form onSubmit={submitTicket}>
            <div className="form-grid">
              <div><label>Họ tên / Công ty *</label><input required value={form.customerName} onChange={e => setForm({ ...form, customerName: e.target.value })} placeholder="Nguyễn Văn A" /></div>
              <div><label>Số điện thoại</label><input value={form.customerPhone} onChange={e => setForm({ ...form, customerPhone: e.target.value })} placeholder="0901234567" /></div>
              <div><label>Email</label><input type="email" value={form.customerEmail} onChange={e => setForm({ ...form, customerEmail: e.target.value })} placeholder="khachhang@congty.vn" /></div>
              <div>
                <label>Phân loại yêu cầu</label>
                <select value={form.ticketType} onChange={e => setForm({ ...form, ticketType: e.target.value })}>
                  {ET_TYPES.map(t => <option key={t.code} value={t.code}>{t.name}</option>)}
                </select>
              </div>
              <div>
                <label>Mức độ ưu tiên</label>
                <select value={form.priority} onChange={e => setForm({ ...form, priority: e.target.value })}>
                  {ET_PRIORITIES.map(p => <option key={p} value={p}>{p}</option>)}
                </select>
              </div>
              <div style={{ gridColumn: '1 / -1' }}>
                <label>Tiêu đề yêu cầu *</label>
                <input required value={form.subject} onChange={e => setForm({ ...form, subject: e.target.value })} placeholder="Tóm tắt ngắn gọn vấn đề cần hỗ trợ..." />
              </div>
              <div style={{ gridColumn: '1 / -1' }}>
                <label>Mô tả chi tiết</label>
                <textarea rows={5} value={form.description} onChange={e => setForm({ ...form, description: e.target.value })} placeholder="Mô tả chi tiết tình trạng, mã đơn hàng/hóa đơn hoặc các bước đã thử..." />
              </div>
            </div>
            <div className="row" style={{ marginTop: 14 }}>
              <button type="submit" className="btn" disabled={submitting}>{submitting ? 'Đang gửi yêu cầu...' : 'Gửi Yêu cầu Hỗ trợ'}</button>
              <Link to="/portal/track" className="btn ghost">Tra cứu phiếu đã gửi</Link>
            </div>
          </form>
        </div>
      </PortalShell>
    )
  }

  return (
    <PortalShell
      title="Trung tâm Hướng dẫn & Tự phục vụ Khách hàng"
      subtitle="Tra cứu nhanh hướng dẫn nghiệp vụ, chính sách bảo hành hoặc gửi phiếu hỗ trợ trực tiếp"
      activePath="/portal"
    >
      <Flash msg={err ? { ok: false, text: err } : null} onClose={() => setErr('')} />
      <div className="card">
        <div className="filter-bar" style={{ marginBottom: 0 }}>
          <div className="f-item" style={{ flex: 1 }}>
            <label>Tìm kiếm bài viết hướng dẫn</label>
            <input value={q} onChange={e => setQ(e.target.value)} onKeyDown={e => e.key === 'Enter' && loadKb(q)} placeholder="Nhập từ khóa: hóa đơn, bảo hành, chữ ký số, SLA..." />
          </div>
          <button type="button" className="btn sm" onClick={() => loadKb(q)}>Tìm kiếm</button>
          <button type="button" className="btn ghost sm" onClick={() => nav('/portal/new-ticket')}>+ Gửi Yêu cầu mới</button>
          <button type="button" className="btn ghost sm" onClick={() => nav('/portal/track')}>Tra cứu Phiếu</button>
        </div>
      </div>

      {loading ? <div className="card muted center">Đang tải kho tri thức...</div> : (
        <div className="kpi-grid" style={{ gridTemplateColumns: 'repeat(auto-fill, minmax(310px, 1fr))' }}>
          {articles.length === 0 && <div className="card muted center" style={{ gridColumn: '1 / -1' }}>Không tìm thấy bài viết phù hợp.</div>}
          {articles.map(a => (
            <div key={a.postId} className="card" style={{ cursor: 'pointer', marginBottom: 0 }} onClick={() => api.portalKbDetail(a.postId).then(setViewPost).catch(e => setErr(e.message))}>
              <div className="row" style={{ justifyContent: 'space-between', marginBottom: 8 }}>
                <span className="pill">{a.categoryCode}</span>
                <span className="muted" style={{ fontSize: 11.5 }}>{a.viewCount} lượt xem</span>
              </div>
              <h3 style={{ margin: '0 0 6px', fontSize: 15, fontWeight: 700, color: 'var(--brand)' }}>{a.title}</h3>
              <div className="muted" style={{ fontSize: 12.5 }}>{a.summary || (a.content || '').slice(0, 110)}</div>
            </div>
          ))}
        </div>
      )}

      {viewPost && (
        <Modal title={viewPost.title} size="wide" onClose={() => setViewPost(null)}>
          <div className="muted" style={{ marginBottom: 10 }}>
            Danh mục: <b>{viewPost.categoryCode}</b> · Lượt xem: <b>{viewPost.viewCount}</b> · Cập nhật: {fmtDateTime(viewPost.modifiedDate || viewPost.createdDate)}
          </div>
          {viewPost.summary && <div className="card" style={{ background: '#f8fafc', padding: 12 }}>{viewPost.summary}</div>}
          <div style={{ whiteSpace: 'pre-wrap', lineHeight: 1.7 }}>{viewPost.content}</div>
        </Modal>
      )}
    </PortalShell>
  )
}

export function PortalTrackPage() {
  const [sp] = useSearchParams()
  const [ticketID, setTicketID] = useState(sp.get('ticketId') || '')
  const [verify, setVerify] = useState('')
  const [result, setResult] = useState(null)
  const [replyText, setReplyText] = useState('')
  const [msg, setMsg] = useState(null)
  const [loading, setLoading] = useState(false)

  const search = async (e) => {
    if (e) e.preventDefault()
    setLoading(true); setMsg(null)
    try {
      const r = await api.portalTrackTicket({ ticketID, verifyPhoneOrEmail: verify })
      setResult(r)
    } catch (ex) { setMsg({ ok: false, text: ex.message }); setResult(null) }
    finally { setLoading(false) }
  }

  const sendReply = async () => {
    if (!replyText.trim()) return
    try {
      await api.portalReplyTicket(result.ticket.ticketID, replyText.trim(), verify)
      setReplyText('')
      setMsg({ ok: true, text: 'Đã gửi phản hồi bổ sung tới chuyên viên!' })
      await search()
    } catch (ex) { setMsg({ ok: false, text: ex.message }) }
  }

  const confirmSolved = async () => {
    try {
      await api.portalConfirmClosed(result.ticket.ticketID, verify)
      setMsg({ ok: true, text: 'Cảm ơn quý khách đã xác nhận hoàn tất!' })
      await search()
    } catch (ex) { setMsg({ ok: false, text: ex.message }) }
  }

  return (
    <PortalShell
      title="Tra cứu Tiến độ Phiếu hỗ trợ"
      subtitle="Nhập Mã phiếu (ET...) và SĐT (hoặc 4 số cuối) / Email để theo dõi trạng thái xử lý thời gian thực"
      activePath="/portal/track"
    >
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="card">
        <form onSubmit={search} className="filter-bar" style={{ marginBottom: 0 }}>
          <div className="f-item">
            <label>Mã phiếu (TicketID) *</label>
            <input required value={ticketID} onChange={e => setTicketID(e.target.value)} placeholder="VD: ET26120001" />
          </div>
          <div className="f-item">
            <label>SĐT (hoặc 4 số cuối) / Email xác thực *</label>
            <input required value={verify} onChange={e => setVerify(e.target.value)} placeholder="0901234567 hoặc 4567" />
          </div>
          <button type="submit" className="btn sm" disabled={loading}>{loading ? 'Đang tra cứu...' : 'Tra cứu phiếu'}</button>
        </form>
      </div>

      {result?.ticket && (
        <div className="card">
          <div className="card-header">
            <div>
              <h2 className="card-title">{result.ticket.ticketID} — {result.ticket.ticketName}</h2>
              <div className="muted">Phụ trách: {result.ticket.departmentName} · {result.ticket.agentName} · Hạn SLA: <span className="mono">{result.ticket.ticketDeadline}</span></div>
            </div>
            <div className="row">
              <StatusBadge value={result.ticket.ticketStatus} />
              <StatusBadge value={result.ticket.ticketPriority} />
              {result.ticket.ticketStatus === 'SOLVED' && (
                <button type="button" className="btn success sm" onClick={confirmSolved}>Xác nhận đã giải quyết xong</button>
              )}
              {result.ticket.surveyToken && (
                <Link to={`/survey/${result.ticket.surveyToken}`} className="btn ghost sm">Đánh giá hài lòng ★</Link>
              )}
            </div>
          </div>

          {result.ticket.ticketDetail && (
            <div className="card" style={{ background: '#f8fafc', padding: 12 }}><b>Nội dung yêu cầu:</b> {result.ticket.ticketDetail}</div>
          )}

          <div className="section-h"><span>Lịch sử trao đổi ({result.messages?.length || 0})</span></div>
          <div className="msg-list">
            {(result.messages || []).length === 0 && <div className="muted">Chưa có phản hồi công khai.</div>}
            {(result.messages || []).map(m => (
              <div key={m.id} className={`msg-item ${m.isIncoming ? '' : 'pinned'}`}>
                <div className="row" style={{ marginBottom: 4 }}>
                  <b>{m.isIncoming ? (result.ticket.customerName || 'Khách hàng') : (m.agentName || 'Chuyên viên CSKH')}</b>
                  <span className="pill">{m.convMessageType}</span>
                  <span className="muted" style={{ fontSize: 11.5 }}>{m.createDTimeUTC}</span>
                </div>
                <div>{m.detail}</div>
              </div>
            ))}
          </div>

          {result.ticket.ticketStatus !== 'CLOSED' && (
            <div className="row" style={{ marginTop: 12 }}>
              <input style={{ flex: 1 }} value={replyText} onChange={e => setReplyText(e.target.value)} placeholder="Nhập thông tin bổ sung hoặc phản hồi lại chuyên viên..." />
              <button type="button" className="btn sm" onClick={sendReply}>Gửi phản hồi</button>
            </div>
          )}
        </div>
      )}
    </PortalShell>
  )
}

export function PublicSurveyPage() {
  const { token } = useParams()
  const [sv, setSv] = useState(null)
  const [csat, setCsat] = useState(5)
  const [nps, setNps] = useState(9)
  const [comment, setComment] = useState('')
  const [msg, setMsg] = useState(null)
  const [loading, setLoading] = useState(true)
  const [submitting, setSubmitting] = useState(false)

  useEffect(() => {
    setLoading(true)
    api.publicSurveyGet(token)
      .then(d => {
        setSv(d)
        if (d?.csatScore > 0) setCsat(d.csatScore)
        if (d?.npsScore >= 0) setNps(d.npsScore)
        if (d?.comment) setComment(d.comment)
      })
      .catch(e => setMsg({ ok: false, text: e.message }))
      .finally(() => setLoading(false))
  }, [token])

  const submit = async (e) => {
    e.preventDefault()
    setSubmitting(true); setMsg(null)
    try {
      const r = await api.publicSurveySubmit(token, { csatScore: csat, npsScore: nps, comment })
      setSv(r.survey)
      setMsg({
        ok: true,
        text: r.recoveryTicketID
          ? `Cảm ơn phản hồi của quý khách! Hệ thống đã tự động mở phiếu ưu tiên cao (${r.recoveryTicketID}) để Giám sát liên hệ khắc phục ngay.`
          : 'Cảm ơn quý khách đã hoàn tất đánh giá chất lượng dịch vụ!'
      })
    } catch (ex) { setMsg({ ok: false, text: ex.message }) }
    finally { setSubmitting(false) }
  }

  return (
    <PortalShell
      title="Khảo sát Mức độ Hài lòng Dịch vụ (CSAT & NPS)"
      subtitle="Ý kiến của quý khách giúp VinaCore CSKH nâng cao chất lượng hỗ trợ"
      activePath="/survey"
    >
      <Flash msg={msg} onClose={() => setMsg(null)} />
      {loading && <div className="card muted center">Đang tải thông tin khảo sát...</div>}
      {!loading && sv && (
        <div className="card">
          <div className="dl">
            <div className="dl-item"><span className="k">Mã phiếu eTicket</span><span className="v mono">{sv.ticketID}</span></div>
            <div className="dl-item"><span className="k">Nội dung hỗ trợ</span><span className="v">{sv.ticketName || 'Yêu cầu hỗ trợ CSKH'}</span></div>
            <div className="dl-item"><span className="k">Khách hàng</span><span className="v">{sv.customerName || 'Quý khách'}</span></div>
            <div className="dl-item"><span className="k">Chuyên viên xử lý</span><span className="v">{sv.agentName || 'Đội ngũ CSKH'}</span></div>
          </div>

          {sv.status === 'RESPONDED' ? (
            <div className="card" style={{ background: 'var(--ok-bg)', borderColor: 'var(--ok-border)' }}>
              <h3 style={{ margin: '0 0 6px', color: '#065f46' }}>Đã ghi nhận đánh giá của quý khách</h3>
              <div>CSAT: <b>{sv.csatScore} / 5 ★</b> · NPS: <b>{sv.npsScore} / 10</b></div>
              {sv.comment && <div style={{ marginTop: 6 }}>Nhận xét: “{sv.comment}”</div>}
              {sv.recoveryTicketID && (
                <div style={{ marginTop: 8, color: 'var(--err)', fontWeight: 600 }}>
                  Đã kích hoạt phiếu Cứu hộ Khách hàng khẩn cấp: <span className="mono">{sv.recoveryTicketID}</span>
                </div>
              )}
            </div>
          ) : (
            <form onSubmit={submit}>
              <div style={{ marginBottom: 16 }}>
                <label>1. Quý khách hài lòng ở mức nào với kết quả xử lý? (CSAT 1–5 sao)</label>
                <div className="row">
                  {[1, 2, 3, 4, 5].map(s => (
                    <button key={s} type="button" className={`btn ${csat === s ? '' : 'ghost'}`} onClick={() => setCsat(s)}>
                      {s} ★
                    </button>
                  ))}
                </div>
              </div>
              <div style={{ marginBottom: 16 }}>
                <label>2. Mức độ sẵn sàng giới thiệu dịch vụ của chúng tôi? (NPS 0–10 điểm)</label>
                <div className="row" style={{ flexWrap: 'wrap' }}>
                  {[0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10].map(n => (
                    <button key={n} type="button" className={`btn sm ${nps === n ? '' : 'ghost'}`} onClick={() => setNps(n)}>
                      {n}
                    </button>
                  ))}
                </div>
              </div>
              <div style={{ marginBottom: 16 }}>
                <label>3. Góp ý thêm của quý khách</label>
                <textarea rows={3} value={comment} onChange={e => setComment(e.target.value)} placeholder="Chia sẻ trải nghiệm của quý khách..." />
              </div>
              <button type="submit" className="btn" disabled={submitting}>{submitting ? 'Đang gửi...' : 'Gửi Đánh giá'}</button>
            </form>
          )}
        </div>
      )}
    </PortalShell>
  )
}
