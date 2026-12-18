/**
 * CampaignsSurveysPage.jsx — Quản lý Chiến dịch CSKH, Khảo sát hài lòng CSAT, Mẫu câu hỏi và Gửi tin Zalo OA / Email.
 */
import React, { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { Pencil, Trash2 } from 'lucide-react'
import { addDaysIso, api, exportRowsToCsv, fmtDate, todayIso, ET_TYPES } from '../api'
import { Flash, Modal, Pager, PickerField, PopupPickerModal, StatusBadge, clickableRowProps, getPropCI } from '../components/UiKit'
import { SkyCsSplitWorkspace, SkyField } from '../components/SkyCsWorkspace'
import { useVinaPageExport } from '../vinacore-ui/components/VinaPageExportContext'

/** Trang quản lý Chiến dịch CSKH & Khảo sát đa kênh chuẩn SkyCS */
export default function CampaignsSurveysPage() {
  const [sp, setSp] = useSearchParams()
  const initTab = sp.get('tab') || 'cpn'
  const [tab, setTab] = useState(['cpn', 'survey-ticket', 'forms', 'zalo'].includes(initTab) ? initTab : 'cpn')

  useEffect(() => {
    const t = sp.get('tab')
    if (t && ['cpn', 'survey-ticket', 'forms', 'zalo'].includes(t)) setTab(t)
  }, [sp])

  const switchTab = (next) => {
    setTab(next)
    const nextSp = new URLSearchParams(sp)
    nextSp.set('tab', next)
    setSp(nextSp, { replace: true })
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', flex: 1 }}>
      {tab === 'cpn' && <CpnCampaignPanel activeTab={tab} onSwitchTab={switchTab} />}
      {tab !== 'cpn' && (
        <>
          <div className="sky-status-tabs" role="tablist">
            <button type="button" className={`sky-status-tab ${tab === 'cpn' ? 'active' : ''}`} onClick={() => switchTab('cpn')}>Chiến dịch gọi / CSKH</button>
            <button type="button" className={`sky-status-tab ${tab === 'survey-ticket' ? 'active' : ''}`} onClick={() => switchTab('survey-ticket')}>Khảo sát eTicket</button>
            <button type="button" className={`sky-status-tab ${tab === 'forms' ? 'active' : ''}`} onClick={() => switchTab('forms')}>Mẫu Khảo sát &amp; CSAT</button>
            <button type="button" className={`sky-status-tab ${tab === 'zalo' ? 'active' : ''}`} onClick={() => switchTab('zalo')}>Zalo OA &amp; Email</button>
          </div>
          <div style={{ padding: '16px 20px 68px' }}>
            {tab === 'survey-ticket' && <SurveyTicketPanel />}
            {tab === 'forms' && <SurveyFormsPanel />}
            {tab === 'zalo' && <ZaloEmailPanel />}
          </div>
        </>
      )}
    </div>
  )
}

function CpnCampaignPanel({ activeTab = 'cpn', onSwitchTab }) {
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [draft, setDraft] = useState({ q: '', type: '', status: '' })
  const [applied, setApplied] = useState({ q: '', type: '', status: '' })
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const [detailCode, setDetailCode] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }

  const load = async (p = page, ps = pageSize, f = applied) => {
    setLoading(true)
    try {
      const r = await api.cpnCampaigns({ campaignName: f.q, page: p, pageSize: ps })
      let items = r.items || []
      if (f.type) items = items.filter(x => String(x.campaignType || '').toUpperCase() === f.type)
      if (f.status !== '') items = items.filter(x => String(x.status) === f.status)
      setRows(items)
      setTotal(f.type || f.status !== '' ? items.length : r.total)
    } catch (e) { flash(false, e.message) }
    finally { setLoading(false) }
  }
  useEffect(() => { load(page, pageSize, applied) }, [page, pageSize, applied])

  useVinaPageExport({
    screenKey: 'campaigns',
    title: 'Chiến dịch & Khảo sát',
    primaryAction: { label: 'Thêm mới', onClick: () => setShowCreate(true) },
    onExportCsv: () => exportRowsToCsv('chien-dich-cskh.csv', rows),
    onExportExcel: () => api.exportTableXlsx({
      title: 'CHIẾN DỊCH CSKH & GỌI RA',
      sheetName: 'CpnCampaign',
      fileName: 'chien-dich-cskh.xlsx',
      columns: [
        { header: 'Mã CD', key: 'campaignCode', width: 16 },
        { header: 'Tên chiến dịch', key: 'campaignName', width: 34 },
        { header: 'Loại', key: 'campaignType', width: 14 },
        { header: 'Bắt đầu', key: 'startDate', width: 16 },
        { header: 'Kết thúc', key: 'endDate', width: 16 },
        { header: 'Trạng thái', key: 'statusText', width: 14 }
      ],
      rows
    }),
    onExportPdf: () => api.exportTablePdf({
      title: 'CHIẾN DỊCH CSKH & GỌI RA',
      subtitle: `${rows.length} chiến dịch hiển thị`,
      fileName: 'chien-dich-cskh.pdf',
      columns: [
        { header: 'Mã CD', key: 'campaignCode', width: 16 },
        { header: 'Tên chiến dịch', key: 'campaignName', width: 36 },
        { header: 'Loại', key: 'campaignType', width: 14 },
        { header: 'Trạng thái', key: 'statusText', width: 16 }
      ],
      rows
    })
  })

  return (
    <>
      <SkyCsSplitWorkspace
        filterTitle="Tìm kiếm"
        searchBusy={loading}
        statusTabs={[
          { key: 'cpn', label: 'Chiến dịch gọi / CSKH', count: total },
          { key: 'survey-ticket', label: 'Khảo sát eTicket' },
          { key: 'forms', label: 'Mẫu Khảo sát & CSAT' },
          { key: 'zalo', label: 'Zalo OA & Email' },
        ]}
        activeStatusTab={activeTab}
        onStatusTabChange={(k) => onSwitchTab(k)}
        onSearch={() => { setPage(1); setApplied({ ...draft }) }}
        onReset={() => {
          const empty = { q: '', type: '', status: '' }
          setDraft(empty); setApplied(empty); setPage(1)
        }}
        page={page}
        pageSize={pageSize}
        total={total}
        onPage={setPage}
        onPageSize={(ps) => { setPageSize(ps); setPage(1) }}
        banner={msg ? <Flash msg={msg} onClose={() => setMsg(null)} /> : null}
        filterFields={
          <>
            <SkyField label="Tên chiến dịch">
              <input value={draft.q} onChange={e => setDraft({ ...draft, q: e.target.value })} placeholder="Nhập" />
            </SkyField>
            <SkyField label="Loại chiến dịch">
              <select value={draft.type} onChange={e => setDraft({ ...draft, type: e.target.value })}>
                <option value="">Chọn</option>
                <option value="CALL">Gọi ra CSKH (CALL)</option>
                <option value="SURVEY">Khảo sát (SURVEY)</option>
                <option value="ZALO">Zalo OA (ZALO)</option>
                <option value="EMAIL">Email (EMAIL)</option>
              </select>
            </SkyField>
            <SkyField label="Trạng thái">
              <select value={draft.status} onChange={e => setDraft({ ...draft, status: e.target.value })}>
                <option value="">Chọn</option>
                <option value="0">Nháp</option>
                <option value="1">Đang chạy</option>
                <option value="2">Tạm dừng</option>
              </select>
            </SkyField>
          </>
        }
      >
        <table className="sky-grid">
          <thead>
            <tr>
              <th className="sky-col-act-cell" aria-label="Thao tác" />
              <th className="sky-col-stt-cell">STT</th>
              <th>Mã chiến dịch</th>
              <th>Tên chiến dịch</th>
              <th>Loại</th>
              <th>Bắt đầu</th>
              <th>Kết thúc</th>
              <th>Trạng thái</th>
            </tr>
          </thead>
          <tbody>
            {rows.length === 0 && (
              <tr><td colSpan={8} className="muted center" style={{ padding: 28 }}>Chưa có chiến dịch phù hợp.</td></tr>
            )}
            {rows.map((c, idx) => (
              <tr key={c.campaignCode} {...clickableRowProps(() => setDetailCode(c.campaignCode), `Xem chiến dịch ${c.campaignName}`)}>
                <td className="sky-col-act-cell" onClick={e => e.stopPropagation()}>
                  <div className="sky-row-actions">
                    <button type="button" className="sky-row-ico" title="Phân bổ & Kết quả" onClick={() => setDetailCode(c.campaignCode)}>
                      <Pencil size={14} strokeWidth={1.9} />
                    </button>
                    <button
                      type="button"
                      className="sky-row-ico danger"
                      title="Xóa chiến dịch"
                      onClick={async () => {
                        if (!window.confirm(`Xóa chiến dịch ${c.campaignCode}?`)) return
                        await api.cpnCampaignDelete(c.campaignCode); flash(true, 'Đã xóa chiến dịch.'); load(page, pageSize, applied)
                      }}
                    >
                      <Trash2 size={14} strokeWidth={1.9} />
                    </button>
                  </div>
                </td>
                <td className="sky-col-stt-cell">{(page - 1) * pageSize + idx + 1}</td>
                <td className="mono">
                  <button type="button" className="sky-id-link mono" onClick={e => { e.stopPropagation(); setDetailCode(c.campaignCode) }}>
                    {c.campaignCode}
                  </button>
                </td>
                <td>
                  <button type="button" className="sky-id-link" onClick={e => { e.stopPropagation(); setDetailCode(c.campaignCode) }}>
                    {c.campaignName}
                  </button>
                </td>
                <td><span className="pill">{c.campaignType}</span></td>
                <td className="mono">{fmtDate(c.startDate)}</td>
                <td className="mono">{fmtDate(c.endDate)}</td>
                <td><span className="badge info">{c.statusText}</span></td>
              </tr>
            ))}
          </tbody>
        </table>
      </SkyCsSplitWorkspace>

      {showCreate && (
        <CpnCampaignCreateModal
          onClose={() => setShowCreate(false)}
          onSaved={() => { setShowCreate(false); flash(true, 'Đã tạo chiến dịch CSKH!'); load(1, pageSize, applied) }}
        />
      )}
      {detailCode && (
        <CpnCampaignDetailModal
          campaignCode={detailCode}
          onClose={() => setDetailCode(null)}
          onChanged={() => load(page, pageSize, applied)}
        />
      )}
    </>
  )
}

function CpnCampaignCreateModal({ onClose, onSaved }) {
  const [f, setF] = useState({
    campaignCode: `CPN${Date.now().toString().slice(-6)}`,
    campaignName: '',
    campaignType: 'CALL',
    startDate: todayIso(),
    endDate: addDaysIso(14),
    status: 1,
    description: ''
  })
  const [targets, setTargets] = useState([])
  const [pickCust, setPickCust] = useState(false)
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault()
    if (!f.campaignCode.trim() || !f.campaignName.trim()) return setErr('Cần mã và tên chiến dịch.')
    setSaving(true); setErr('')
    try {
      await api.cpnCampaignCreate({ ...f, status: Number(f.status) })
      for (const t of targets.filter(x => x.customerCode?.trim())) {
        await api.cpnCampaignAssign(f.campaignCode.trim(), {
          customerCode: t.customerCode.trim(),
          customerName: t.customerName,
          phone: t.phone,
          email: t.email,
          agentCode: t.agentCode || 'ha@cskh.vn'
        })
      }
      onSaved()
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal title="Tạo Chiến dịch CSKH" size="xl" onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="cpn-form" className="btn" disabled={saving}>{saving ? 'Đang lưu...' : 'Tạo chiến dịch'}</button>
      </>
    }>
      <form id="cpn-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>Mã chiến dịch *</label><input value={f.campaignCode} onChange={e => setF({ ...f, campaignCode: e.target.value })} required /></div>
          <div><label>Tên chiến dịch *</label><input value={f.campaignName} onChange={e => setF({ ...f, campaignName: e.target.value })} placeholder="VD: Chăm sóc khách hàng VIP Q4" required autoFocus /></div>
          <div><label>Loại</label>
            <select value={f.campaignType} onChange={e => setF({ ...f, campaignType: e.target.value })}>
              <option value="CALL">Gọi ra CSKH (CALL)</option>
              <option value="SURVEY">Khảo sát hài lòng (SURVEY)</option>
              <option value="ZALO">Zalo OA (ZALO)</option>
              <option value="EMAIL">Email CSKH (EMAIL)</option>
            </select>
          </div>
          <div><label>Trạng thái</label>
            <select value={f.status} onChange={e => setF({ ...f, status: Number(e.target.value) })}>
              <option value={0}>Nháp (0)</option><option value={1}>Đang chạy (1)</option><option value={2}>Tạm dừng (2)</option>
            </select>
          </div>
          <div><label>Từ ngày</label><input type="date" value={f.startDate} onChange={e => setF({ ...f, startDate: e.target.value })} /></div>
          <div><label>Đến ngày</label><input type="date" value={f.endDate} onChange={e => setF({ ...f, endDate: e.target.value })} /></div>
          <div style={{ gridColumn: '1 / -1' }}><label>Mô tả</label><textarea rows={2} value={f.description} onChange={e => setF({ ...f, description: e.target.value })} /></div>
        </div>

        <div className="section-h">
          <span>Danh sách Khách hàng mục tiêu & Agent phân công (đa dòng)</span>
          <button type="button" className="btn ghost xs" onClick={() => setPickCust(true)}>+ Chọn Khách hàng từ Popup</button>
        </div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>Mã KH</th><th>Tên khách hàng</th><th>SĐT</th><th>Agent phụ trách</th><th>Xóa</th></tr></thead>
            <tbody>
              {targets.length === 0 && <tr><td colSpan={5} className="muted center">Chưa chọn khách hàng (có thể phân bổ sau).</td></tr>}
              {targets.map((t, i) => (
                <tr key={i}>
                  <td className="mono">{t.customerCode}</td>
                  <td>{t.customerName}</td>
                  <td className="mono">{t.phone || '—'}</td>
                  <td><PickerField type="sysUser" value={t.agentCode} onChange={v => setTargets(targets.map((x, idx) => idx === i ? { ...x, agentCode: v } : x))} /></td>
                  <td><button type="button" className="btn danger xs" onClick={() => setTargets(targets.filter((_, idx) => idx !== i))}>×</button></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </form>

      {pickCust && (
        <PopupPickerModal
          type="customer"
          multi
          onClose={() => setPickCust(false)}
          onSelect={arr => {
            const added = arr.map(c => ({
              customerCode: getPropCI(c, 'customerCode'),
              customerName: getPropCI(c, 'customerName'),
              phone: getPropCI(c, 'phone') || '',
              email: getPropCI(c, 'email') || '',
              agentCode: 'ha@cskh.vn'
            }))
            setTargets(prev => [...prev, ...added])
          }}
        />
      )}
    </Modal>
  )
}

function CpnCampaignDetailModal({ campaignCode, onClose, onChanged }) {
  const [data, setData] = useState(null)
  const [pickCust, setPickCust] = useState(false)
  const [agentCode, setAgentCode] = useState('ha@cskh.vn')
  const [surveyModal, setSurveyModal] = useState(null)
  const [msg, setMsg] = useState(null)

  const load = () => api.cpnCampaignGet(campaignCode).then(setData).catch(e => setMsg({ ok: false, text: e.message }))
  useEffect(() => { load() }, [campaignCode])

  const submitSurvey = async (e) => {
    e.preventDefault()
    if (!surveyModal) return
    try {
      await api.cpnCampaignSurvey(campaignCode, surveyModal.customerCode, {
        callStatus: 1,
        surveyScore: surveyModal.score,
        surveyComment: surveyModal.note.trim() || 'Hỗ trợ nhiệt tình, nhanh chóng.'
      })
      setMsg({ ok: true, text: `Đã ghi nhận ${surveyModal.score} sao cho ${surveyModal.customerCode}.` })
      setSurveyModal(null)
      load(); onChanged()
    } catch (ex) { setMsg({ ok: false, text: ex.message }) }
  }

  const updateStatus = async (status) => {
    try {
      await api.cpnCampaignUpdate(campaignCode, { status })
      setMsg({ ok: true, text: status === 1 ? 'Đã khởi chạy chiến dịch!' : 'Đã tạm dừng chiến dịch.' })
      load(); onChanged()
    } catch (e) { setMsg({ ok: false, text: e.message }) }
  }

  return (
    <Modal
      title={`Chi tiết Chiến dịch — ${campaignCode}`}
      size="xl"
      onClose={onClose}
      footer={data?.campaign && (
        <>
          {data.campaign.status !== 1 && (
            <button type="button" className="btn success sm" onClick={() => updateStatus(1)}>Khởi chạy chiến dịch</button>
          )}
          {data.campaign.status === 1 && (
            <button type="button" className="btn warning sm" onClick={() => updateStatus(2)}>Tạm dừng</button>
          )}
          <button type="button" className="btn ghost sm" onClick={() => setPickCust(true)}>+ Phân bổ Khách hàng</button>
        </>
      )}
    >
      <Flash msg={msg} onClose={() => setMsg(null)} />
      {data && (
        <>
          <div className="dl">
            <div className="dl-item"><span className="k">Tên chiến dịch</span><span className="v">{data.campaign.campaignName}</span></div>
            <div className="dl-item"><span className="k">Tổng KH</span><span className="v">{data.stats.totalAssigned}</span></div>
            <div className="dl-item"><span className="k">Đã khảo sát</span><span className="v">{data.stats.surveyedCount}</span></div>
            <div className="dl-item"><span className="k">Điểm TB CSAT</span><span className="v">{data.stats.avgScore} / 5 ★</span></div>
          </div>

          <div className="section-h">
            <span>Khách hàng được phân bổ ({data.customers.length})</span>
            <div className="row">
              <div style={{ width: 220 }}><PickerField type="sysUser" value={agentCode} onChange={setAgentCode} placeholder="Agent mặc định..." /></div>
              <button type="button" className="btn sm" onClick={() => setPickCust(true)}>+ Phân bổ Khách hàng (Popup)</button>
            </div>
          </div>
          <div className="table-wrap">
            <table>
              <thead><tr><th>Mã KH</th><th>Khách hàng</th><th>SĐT</th><th>Agent</th><th>Trạng thái gọi</th><th>Điểm CSAT</th><th>Chấm điểm nhanh</th></tr></thead>
              <tbody>
                {data.customers.length === 0 && <tr><td colSpan={7} className="muted center">Chưa có khách hàng trong chiến dịch.</td></tr>}
                {data.customers.map(c => (
                  <tr key={c.id}>
                    <td className="mono">{c.customerCode}</td>
                    <td>{c.customerName}</td>
                    <td className="mono">{c.phone || '—'}</td>
                    <td>{c.agentName || c.agentCode || '—'}</td>
                    <td><span className="pill">{c.callStatusText}</span></td>
                    <td>{c.surveyScore ? <b>{c.surveyScore} ★</b> : '—'} <span className="muted">{c.surveyComment || ''}</span></td>
                    <td>
                      <div className="row">
                        {[1, 2, 3, 4, 5].map(s => (
                          <button
                            key={s}
                            type="button"
                            className="btn ghost xs"
                            onClick={() => setSurveyModal({
                              customerCode: c.customerCode,
                              customerName: c.customerName,
                              score: s,
                              note: 'Hỗ trợ nhiệt tình, nhanh chóng.'
                            })}
                          >{s}★</button>
                        ))}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}

      {surveyModal && (
        <Modal
          title={`Ghi nhận ý kiến khảo sát CSAT — ${surveyModal.customerName || surveyModal.customerCode}`}
          top
          onClose={() => setSurveyModal(null)}
          footer={
            <>
              <button type="button" className="btn gray" onClick={() => setSurveyModal(null)}>Hủy</button>
              <button type="submit" form="cpn-survey-modal-form" className="btn">Lưu đánh giá ({surveyModal.score}★)</button>
            </>
          }
        >
          <form id="cpn-survey-modal-form" onSubmit={submitSurvey}>
            <div style={{ marginBottom: 12 }}>
              <label>Điểm hài lòng (1 - 5 sao)</label>
              <div className="row">
                {[1, 2, 3, 4, 5].map(s => (
                  <button
                    key={s}
                    type="button"
                    className={`btn sm ${surveyModal.score === s ? '' : 'ghost'}`}
                    onClick={() => setSurveyModal({ ...surveyModal, score: s })}
                  >
                    {s} ★
                  </button>
                ))}
              </div>
            </div>
            <div>
              <label htmlFor="cpn-survey-note">Ý kiến nhận xét của khách hàng</label>
              <textarea
                id="cpn-survey-note"
                rows={3}
                value={surveyModal.note}
                onChange={e => setSurveyModal({ ...surveyModal, note: e.target.value })}
                autoFocus
              />
            </div>
          </form>
        </Modal>
      )}

      {pickCust && (
        <PopupPickerModal
          type="customer"
          multi
          onClose={() => setPickCust(false)}
          onSelect={async arr => {
            for (const c of arr) {
              await api.cpnCampaignAssign(campaignCode, {
                customerCode: getPropCI(c, 'customerCode'),
                customerName: getPropCI(c, 'customerName'),
                phone: getPropCI(c, 'phone'),
                email: getPropCI(c, 'email'),
                agentCode
              })
            }
            setMsg({ ok: true, text: `Đã phân bổ ${arr.length} khách hàng.` })
            load(); onChanged()
          }}
        />
      )}
    </Modal>
  )
}

function SurveyTicketPanel() {
  const [rows, setRows] = useState([])
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const [detailCode, setDetailCode] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }
  const load = () => api.surveyTickets({ page: 1, pageSize: 30 }).then(r => setRows(r.items)).catch(e => flash(false, e.message))
  useEffect(() => { load() }, [])

  useVinaPageExport({
    label: 'Chiến dịch Khảo sát eTicket',
    onExcel: () => api.exportTableXlsx({
      title: 'CHIẾN DỊCH KHẢO SÁT ETICKET',
      sheetName: 'SurveyTicket',
      fileName: 'khao-sat-eticket.xlsx',
      columns: [
        { header: 'Mã CDKS', key: 'cpnSvTicketCode', width: 16 },
        { header: 'Tên chiến dịch khảo sát', key: 'cpnSvTicketName', width: 34 },
        { header: 'Phạm vi', key: 'surveyScope', width: 16 },
        { header: 'Loại Ticket', key: 'ticketType', width: 16 },
        { header: 'Đã phản hồi', key: 'qtyRespond', width: 14 },
        { header: 'Đã gửi', key: 'qtySent', width: 12 },
        { header: 'Hài lòng (%)', key: 'satisfactionRate', width: 14 },
        { header: 'Trạng thái', key: 'cpnSvTKStatus', width: 14 }
      ],
      rows
    }),
    onPdf: () => api.exportTablePdf({
      title: 'CHIẾN DỊCH KHẢO SÁT ETICKET',
      subtitle: `${rows.length} chiến dịch khảo sát`,
      fileName: 'khao-sat-eticket.pdf',
      columns: [
        { header: 'Mã', key: 'cpnSvTicketCode', width: 15 },
        { header: 'Tên chiến dịch', key: 'cpnSvTicketName', width: 32 },
        { header: 'Phạm vi', key: 'surveyScope', width: 14 },
        { header: 'Hài lòng (%)', key: 'satisfactionRate', width: 14 },
        { header: 'Trạng thái', key: 'cpnSvTKStatus', width: 14 }
      ],
      rows
    })
  }, [rows])

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">Chiến dịch Khảo sát eTicket</h2>
          <div className="muted">Khảo sát chất lượng xử lý eTicket · Duyệt phát hành · Nhập câu trả lời đa câu hỏi</div>
        </div>
        <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo Chiến dịch Khảo sát</button>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã</th><th>Tên chiến dịch khảo sát</th><th>Phạm vi</th><th>Loại Ticket</th><th>Số phản hồi</th><th>Hài lòng</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.length === 0 && <tr><td colSpan={8} className="muted center" style={{ padding: 20 }}>Chưa có chiến dịch khảo sát.</td></tr>}
            {rows.map(r => (
              <tr key={r.cpnSvTicketCode} {...clickableRowProps(() => setDetailCode(r.cpnSvTicketCode), `Xem khảo sát ${r.cpnSvTicketName}`)}>
                <td className="mono"><b>{r.cpnSvTicketCode}</b></td>
                <td><b>{r.cpnSvTicketName}</b></td>
                <td>{r.surveyScope}</td>
                <td>{r.ticketType || 'Tất cả'}</td>
                <td>{r.qtyRespond ?? 0} / {r.qtySent ?? 0}</td>
                <td>{r.satisfactionRate ?? 0}%</td>
                <td><StatusBadge value={r.cpnSvTKStatus} /></td>
                <td>
                  <div className="row">
                    {r.cpnSvTKStatus !== 'APPROVE' && (
                      <button type="button" className="btn success xs" onClick={async e => {
                        e.stopPropagation()
                        await api.surveyTicketApprove(r.cpnSvTicketCode)
                        flash(true, `Đã duyệt ${r.cpnSvTicketCode}`); load()
                      }}>Duyệt</button>
                    )}
                    <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); setDetailCode(r.cpnSvTicketCode) }}>Nhập câu trả lời</button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {showCreate && <SurveyTicketCreateModal onClose={() => setShowCreate(false)} onSaved={() => { setShowCreate(false); flash(true, 'Đã tạo chiến dịch khảo sát!'); load() }} />}
      {detailCode && <SurveyTicketDetailModal code={detailCode} onClose={() => setDetailCode(null)} onChanged={load} />}
    </div>
  )
}

function SurveyTicketCreateModal({ onClose, onSaved }) {
  const [f, setF] = useState({
    cpnSvTicketCode: `SVT${Date.now().toString().slice(-6)}`,
    cpnSvTicketName: '',
    surveyScope: 'ALL',
    ticketType: 'SUPPORT',
    completeDate: addDaysIso(15)
  })
  const [err, setErr] = useState('')
  const submit = async (e) => {
    e.preventDefault()
    try { await api.surveyTicketCreate(f); onSaved() }
    catch (ex) { setErr(ex.message) }
  }
  return (
    <Modal title="Tạo Chiến dịch Khảo sát eTicket" onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="svt-form" className="btn">Tạo mới</button>
      </>
    }>
      <form id="svt-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>Mã chiến dịch *</label><input value={f.cpnSvTicketCode} onChange={e => setF({ ...f, cpnSvTicketCode: e.target.value })} required /></div>
          <div><label>Tên chiến dịch *</label><input value={f.cpnSvTicketName} onChange={e => setF({ ...f, cpnSvTicketName: e.target.value })} required autoFocus /></div>
          <div><label>Phạm vi</label><select value={f.surveyScope} onChange={e => setF({ ...f, surveyScope: e.target.value })}><option value="ALL">Tất cả (ALL)</option><option value="CLOSED">Ticket đã đóng</option></select></div>
          <div><label>Loại Ticket</label><select value={f.ticketType} onChange={e => setF({ ...f, ticketType: e.target.value })}>{ET_TYPES.map(t => <option key={t.code} value={t.code}>{t.name}</option>)}</select></div>
          <div><label>Hạn hoàn thành</label><input type="date" value={f.completeDate} onChange={e => setF({ ...f, completeDate: e.target.value })} /></div>
        </div>
      </form>
    </Modal>
  )
}

function SurveyTicketDetailModal({ code, onClose, onChanged }) {
  const [data, setData] = useState(null)
  const [ticketID, setTicketID] = useState('')
  const [answers, setAnswers] = useState([
    { colCode: 'Q1_CSAT', colCaption: 'Mức độ hài lòng chung (1-5)', colValue: '5' },
    { colCode: 'Q2_SPEED', colCaption: 'Tốc độ phản hồi của Agent', colValue: 'Nhanh chóng' },
    { colCode: 'Q3_COMMENT', colCaption: 'Góp ý thêm của khách hàng', colValue: '' },
  ])
  const [msg, setMsg] = useState(null)

  const load = () => api.surveyTicketGet(code).then(setData)
  useEffect(() => { load() }, [code])

  const submitAll = async (e) => {
    e.preventDefault()
    if (!ticketID.trim()) return setMsg({ ok: false, text: 'Vui lòng chọn TicketID từ Popup.' })
    try {
      for (const a of answers.filter(x => x.colCode?.trim() && x.colValue?.trim())) {
        await api.surveyTicketRespond(code, {
          ticketID: ticketID.trim(),
          colCode: a.colCode.trim(),
          colCaption: a.colCaption.trim(),
          colValue: a.colValue.trim()
        })
      }
      setMsg({ ok: true, text: `Đã lưu ${answers.length} câu trả lời khảo sát cho phiếu ${ticketID}.` })
      load(); onChanged()
    } catch (ex) { setMsg({ ok: false, text: ex.message }) }
  }

  return (
    <Modal title={`Khảo sát đa câu hỏi — ${code}`} size="xl" onClose={onClose}>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      {data && (
        <>
          <form onSubmit={submitAll} style={{ marginBottom: 16 }}>
            <div className="form-grid">
              <PickerField label="Phiếu eTicket được khảo sát" type="eticket" value={ticketID} onChange={setTicketID} required />
            </div>
            <div className="section-h">
              <span>Bộ câu hỏi khảo sát (đa dòng)</span>
              <button type="button" className="btn ghost xs" onClick={() => setAnswers([...answers, { colCode: `Q${answers.length + 1}`, colCaption: 'Câu hỏi mới', colValue: '' }])}>+ Thêm câu hỏi</button>
            </div>
            <div className="table-wrap" style={{ marginBottom: 10 }}>
              <table>
                <thead><tr><th>Mã câu</th><th>Nội dung câu hỏi</th><th>Giá trị trả lời</th><th>Xóa</th></tr></thead>
                <tbody>
                  {answers.map((a, i) => (
                    <tr key={i}>
                      <td><input style={{ width: 110 }} value={a.colCode} onChange={e => setAnswers(answers.map((x, idx) => idx === i ? { ...x, colCode: e.target.value } : x))} /></td>
                      <td><input value={a.colCaption} onChange={e => setAnswers(answers.map((x, idx) => idx === i ? { ...x, colCaption: e.target.value } : x))} /></td>
                      <td><input value={a.colValue} onChange={e => setAnswers(answers.map((x, idx) => idx === i ? { ...x, colValue: e.target.value } : x))} placeholder="Nhập câu trả lời..." /></td>
                      <td><button type="button" className="btn danger xs" onClick={() => setAnswers(answers.filter((_, idx) => idx !== i))}>×</button></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <button type="submit" className="btn sm">Ghi nhận bộ câu trả lời</button>
          </form>

          <div className="section-h"><span>Kết quả đã ghi nhận ({data.responses.length})</span></div>
          <div className="table-wrap">
            <table>
              <thead><tr><th>TicketID</th><th>Mã câu</th><th>Câu hỏi</th><th>Trả lời</th><th>Người trả lời</th></tr></thead>
              <tbody>
                {data.responses.map(r => (
                  <tr key={r.id}><td className="mono">{r.ticketID}</td><td className="mono">{r.colCode}</td><td>{r.colCaption}</td><td><b>{r.colValue}</b></td><td>{r.respondBy || '—'}</td></tr>
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}
    </Modal>
  )
}

function SurveyFormsPanel() {
  const [forms, setForms] = useState([])
  const [callSurveys, setCallSurveys] = useState([])
  const [csat, setCsat] = useState(null)
  const [showBuilder, setShowBuilder] = useState(false)
  const [detailForm, setDetailForm] = useState(null)
  const [detailCallSurvey, setDetailCallSurvey] = useState(null)
  const [msg, setMsg] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }
  const load = () => {
    api.surveyForms({ page: 1, pageSize: 30 }).then(r => setForms(r.items)).catch((e) => flash(false, e?.message || 'Không tải được danh sách mẫu khảo sát.'))
    api.callSurveys({}).then(r => setCallSurveys(r.items)).catch((e) => flash(false, e?.message || 'Không tải được khảo sát cuộc gọi.'))
    api.csat().then(setCsat).catch((e) => flash(false, e?.message || 'Không tải được báo cáo CSAT.'))
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    label: 'Mẫu Khảo sát Đa câu hỏi & CSAT',
    onExcel: () => api.exportTableXlsx({
      title: 'DANH MỤC MẪU KHẢO SÁT CSAT ĐA CÂU HỎI',
      sheetName: 'SurveyForms',
      fileName: 'mau-khao-sat-csat.xlsx',
      columns: [
        { header: 'Mã mẫu', key: 'frmSurveyCode', width: 16 },
        { header: 'Tên mẫu khảo sát', key: 'frmSurveyName', width: 34 },
        { header: 'Mô tả / Bộ câu hỏi', key: 'frmSurveyDesc', width: 42 },
        { header: 'Hoạt động', key: 'flagActive', width: 12 }
      ],
      rows: forms
    }),
    onPdf: () => api.exportTablePdf({
      title: 'DANH MỤC MẪU KHẢO SÁT CSAT ĐA CÂU HỎI',
      subtitle: `${forms.length} mẫu khảo sát · ${callSurveys.length} khảo sát cuộc gọi`,
      fileName: 'mau-khao-sat-csat.pdf',
      columns: [
        { header: 'Mã mẫu', key: 'frmSurveyCode', width: 16 },
        { header: 'Tên mẫu khảo sát', key: 'frmSurveyName', width: 32 },
        { header: 'Mô tả', key: 'frmSurveyDesc', width: 38 },
        { header: 'TT', key: 'flagActive', width: 10 }
      ],
      rows: forms
    })
  }, [forms, callSurveys.length])

  const parseQuestions = (frm) => {
    try {
      const q = JSON.parse(frm?.remark || '[]')
      return Array.isArray(q) ? q : []
    } catch { return [] }
  }

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">Mẫu Khảo sát đa câu hỏi & Khảo sát Cuộc gọi</h2>
          <div className="muted">
            {csat ? `CSAT Tổng: ${csat.avgScore}/5 (${csat.responded}/${csat.sent} phản hồi)` : 'Thiết kế mẫu câu hỏi khảo sát nhiều dòng và áp dụng cho eTicket'}
          </div>
        </div>
        <button type="button" className="btn sm" onClick={() => setShowBuilder(true)}>+ Tạo Mẫu Khảo sát đa câu hỏi</button>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="table-wrap" style={{ marginBottom: 16 }}>
        <table>
          <thead><tr><th>Mã mẫu</th><th>Tên mẫu khảo sát</th><th>Mô tả / Bộ câu hỏi</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {forms.map(f => (
              <tr key={f.frmSurveyCode} {...clickableRowProps(() => setDetailForm(f), `Xem mẫu khảo sát ${f.frmSurveyName}`)}>
                <td className="mono"><b>{f.frmSurveyCode}</b></td>
                <td><b>{f.frmSurveyName}</b></td>
                <td style={{ maxWidth: 420 }}>{f.frmSurveyDesc || '—'}</td>
                <td><StatusBadge value={f.flagActive} /></td>
                <td>
                  <div className="row">
                    <button type="button" className="btn ghost xs" onClick={async e => {
                      e.stopPropagation()
                      await api.surveyFormEtSet(f.frmSurveyCode)
                      flash(true, `Đã cấu hình mẫu ${f.frmSurveyCode} làm mặc định cho eTicket.`)
                    }}>Đặt mặc định ET</button>
                    <button type="button" className="btn danger xs" onClick={async e => {
                      e.stopPropagation()
                      await api.surveyFormDelete(f.frmSurveyCode); load()
                    }}>Xóa</button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <div className="section-h"><span>Khảo sát chất lượng cuộc gọi ({callSurveys.length})</span></div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã KS</th><th>Tên khảo sát</th><th>Chuyên viên</th><th>Ngày</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {callSurveys.map(s => (
              <tr key={s.surveyCode} {...clickableRowProps(() => setDetailCallSurvey(s), `Xem khảo sát cuộc gọi ${s.surveyCode}`)}>
                <td className="mono">{s.surveyCode}</td>
                <td>{s.surveyName}</td>
                <td>{s.agentNameSurvey || s.agentCodeSurvey}</td>
                <td className="mono">{s.surveyDate}</td>
                <td><StatusBadge value={s.surveyStatus} /></td>
                <td>
                  <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); setDetailCallSurvey(s) }}>Chấm điểm</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {detailForm && (
        <Modal
          title={`Chi tiết Mẫu Khảo sát — ${detailForm.frmSurveyName}`}
          size="wide"
          onClose={() => setDetailForm(null)}
          footer={
            <>
              <button type="button" className="btn ghost sm" onClick={async () => {
                await api.surveyFormEtSet(detailForm.frmSurveyCode)
                flash(true, `Đã đặt mẫu ${detailForm.frmSurveyCode} làm mặc định cho eTicket.`)
                setDetailForm(null)
              }}>Đặt mặc định cho eTicket</button>
            </>
          }
        >
          <div className="dl">
            <div className="dl-item"><span className="k">Mã mẫu</span><span className="v mono">{detailForm.frmSurveyCode}</span></div>
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={detailForm.flagActive} /></span></div>
            <div className="dl-item" style={{ gridColumn: '1 / -1' }}><span className="k">Mô tả</span><span className="v">{detailForm.frmSurveyDesc || '—'}</span></div>
          </div>
          {parseQuestions(detailForm).length > 0 && (
            <div className="table-wrap">
              <table>
                <thead><tr><th>Mã</th><th>Câu hỏi</th><th>Kiểu trả lời</th><th>Bắt buộc</th></tr></thead>
                <tbody>
                  {parseQuestions(detailForm).map((q, idx) => (
                    <tr key={idx}><td className="mono">{q.code}</td><td>{q.label}</td><td>{q.type}</td><td>{q.required ? 'Có' : 'Không'}</td></tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </Modal>
      )}

      {detailCallSurvey && (
        <Modal title={`Khảo sát Cuộc gọi — ${detailCallSurvey.surveyCode}`} onClose={() => setDetailCallSurvey(null)}>
          <div className="dl">
            <div className="dl-item"><span className="k">Tên khảo sát</span><span className="v">{detailCallSurvey.surveyName}</span></div>
            <div className="dl-item"><span className="k">Chuyên viên</span><span className="v">{detailCallSurvey.agentNameSurvey || detailCallSurvey.agentCodeSurvey}</span></div>
            <div className="dl-item"><span className="k">Ngày khảo sát</span><span className="v mono">{detailCallSurvey.surveyDate}</span></div>
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={detailCallSurvey.surveyStatus} /></span></div>
          </div>
          <div className="section-h"><span>Chấm điểm hài lòng nhanh (1 - 5 sao)</span></div>
          <div className="row">
            {[1, 2, 3, 4, 5].map(score => (
              <button
                key={score}
                type="button"
                className="btn ghost sm"
                onClick={async () => {
                  await api.callSurveyRespond(detailCallSurvey.surveyCode, { jsonSurveyInfo: JSON.stringify({ score }) })
                  flash(true, `Đã ghi nhận ${score} sao cho ${detailCallSurvey.surveyCode}.`)
                  setDetailCallSurvey(null)
                  load()
                }}
              >
                {score} ★
              </button>
            ))}
          </div>
        </Modal>
      )}

      {showBuilder && <SurveyFormBuilderModal onClose={() => setShowBuilder(false)} onSaved={() => { setShowBuilder(false); flash(true, 'Đã tạo mẫu khảo sát đa câu hỏi!'); load() }} />}
    </div>
  )
}

function SurveyFormBuilderModal({ onClose, onSaved }) {
  const [code, setCode] = useState(`FRM_${Date.now().toString().slice(-5)}`)
  const [name, setName] = useState('')
  const [questions, setQuestions] = useState([
    { code: 'Q1', label: 'Mức độ hài lòng với nhân viên hỗ trợ?', type: 'STAR_1_5', required: true },
    { code: 'Q2', label: 'Vấn đề của bạn đã được giải quyết triệt để chưa?', type: 'YES_NO', required: true },
    { code: 'Q3', label: 'Ý kiến đóng góp thêm', type: 'TEXT', required: false },
  ])
  const [err, setErr] = useState('')

  const submit = async (e) => {
    e.preventDefault()
    if (!code.trim() || !name.trim()) return setErr('Cần mã và tên mẫu khảo sát.')
    try {
      await api.surveyFormCreate({
        frmSurveyCode: code.trim(),
        frmSurveyName: name.trim(),
        frmSurveyDesc: `Bộ ${questions.length} câu hỏi: ${questions.map(q => q.label).join(' | ')}`,
        remark: JSON.stringify(questions),
        flagActive: '1'
      })
      onSaved()
    } catch (ex) { setErr(ex.message) }
  }

  return (
    <Modal title="Thiết kế Mẫu Khảo sát đa câu hỏi" size="xl" onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="sfb-form" className="btn">Lưu mẫu khảo sát</button>
      </>
    }>
      <form id="sfb-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>Mã mẫu *</label><input value={code} onChange={e => setCode(e.target.value)} required /></div>
          <div><label>Tên mẫu khảo sát *</label><input value={name} onChange={e => setName(e.target.value)} placeholder="VD: Khảo sát sau bảo hành 2026" required autoFocus /></div>
        </div>
        <div className="section-h">
          <span>Danh sách câu hỏi ({questions.length} câu)</span>
          <button type="button" className="btn ghost xs" onClick={() => setQuestions([...questions, { code: `Q${questions.length + 1}`, label: '', type: 'TEXT', required: false }])}>+ Thêm câu hỏi</button>
        </div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>Mã</th><th>Nội dung câu hỏi</th><th>Kiểu trả lời</th><th>Bắt buộc</th><th>Xóa</th></tr></thead>
            <tbody>
              {questions.map((q, i) => (
                <tr key={i}>
                  <td><input style={{ width: 80 }} value={q.code} onChange={e => setQuestions(questions.map((x, idx) => idx === i ? { ...x, code: e.target.value } : x))} /></td>
                  <td><input value={q.label} onChange={e => setQuestions(questions.map((x, idx) => idx === i ? { ...x, label: e.target.value } : x))} /></td>
                  <td>
                    <select value={q.type} onChange={e => setQuestions(questions.map((x, idx) => idx === i ? { ...x, type: e.target.value } : x))}>
                      <option value="STAR_1_5">Chấm sao 1-5</option>
                      <option value="YES_NO">Có / Không</option>
                      <option value="CHOICE">Trắc nghiệm</option>
                      <option value="TEXT">Tự luận</option>
                    </select>
                  </td>
                  <td className="center"><input type="checkbox" checked={q.required} onChange={e => setQuestions(questions.map((x, idx) => idx === i ? { ...x, required: e.target.checked } : x))} /></td>
                  <td><button type="button" className="btn danger xs" onClick={() => setQuestions(questions.filter((_, idx) => idx !== i))}>×</button></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </form>
    </Modal>
  )
}

function ZaloEmailPanel() {
  const [zaloRows, setZaloRows] = useState([])
  const [emailRows, setEmailRows] = useState([])
  const [showCreate, setShowCreate] = useState(false)
  const [pickForCode, setPickForCode] = useState(null)
  const [zaloDetail, setZaloDetail] = useState(null)
  const [emailDetail, setEmailDetail] = useState(null)
  const [msg, setMsg] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }
  const load = () => {
    api.zaloCampaigns({ page: 1, pageSize: 20 }).then(r => setZaloRows(r.items)).catch((e) => flash(false, e?.message || 'Không tải được danh sách chiến dịch Zalo.'))
    api.emailBatches({}).then(r => setEmailRows(r.items)).catch((e) => flash(false, e?.message || 'Không tải được danh sách gửi Email hàng loạt.'))
  }
  useEffect(() => { load() }, [])

  useVinaPageExport({
    label: 'Chiến dịch Zalo OA / ZNS & Email hàng loạt',
    onExcel: () => api.exportTableXlsx({
      title: 'CHIẾN DỊCH ZALO OA/ZNS & EMAIL HÀNG LOẠT',
      sheetName: 'ZaloEmail',
      fileName: 'chien-dich-zalo-email.xlsx',
      columns: [
        { header: 'Mã CD Zalo', key: 'zaloCpnCode', width: 18 },
        { header: 'Tên chiến dịch', key: 'zaloCpnName', width: 34 },
        { header: 'Loại gửi', key: 'zaloSendType', width: 16 },
        { header: 'SL tin', key: 'qtyMsg', width: 12 },
        { header: 'Thành công', key: 'qtySuccess', width: 14 },
        { header: 'Trạng thái', key: 'zaloCpnStatus', width: 16 }
      ],
      rows: zaloRows
    }),
    onPdf: () => api.exportTablePdf({
      title: 'CHIẾN DỊCH ZALO OA/ZNS & EMAIL HÀNG LOẠT',
      subtitle: `${zaloRows.length} chiến dịch Zalo · ${emailRows.length} lô Email`,
      fileName: 'chien-dich-zalo-email.pdf',
      columns: [
        { header: 'Mã CD', key: 'zaloCpnCode', width: 16 },
        { header: 'Tên chiến dịch', key: 'zaloCpnName', width: 32 },
        { header: 'Loại', key: 'zaloSendType', width: 14 },
        { header: 'SL tin', key: 'qtyMsg', width: 12 },
        { header: 'Trạng thái', key: 'zaloCpnStatus', width: 14 }
      ],
      rows: zaloRows
    })
  }, [zaloRows, emailRows.length])

  const openZaloDetail = async (code) => {
    try {
      const d = await api.zaloCampaignGet(code)
      setZaloDetail(d)
    } catch (e) { flash(false, e.message) }
  }

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">Chiến dịch Zalo OA/ZNS & Email hàng loạt</h2>
          <div className="muted">Chọn nhiều Khách hàng → Thêm người nhận → Duyệt & Gửi hàng loạt</div>
        </div>
        <button type="button" className="btn sm" onClick={() => setShowCreate(true)}>+ Tạo Chiến dịch Zalo</button>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="table-wrap" style={{ marginBottom: 16 }}>
        <table>
          <thead><tr><th>Mã CD Zalo</th><th>Tên chiến dịch</th><th>Loại gửi</th><th>SL tin</th><th>Thành công</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {zaloRows.map(z => (
              <tr key={z.zaloCpnCode} {...clickableRowProps(() => openZaloDetail(z.zaloCpnCode), `Xem chiến dịch Zalo ${z.zaloCpnName}`)}>
                <td className="mono"><b>{z.zaloCpnCode}</b></td>
                <td>{z.zaloCpnName}</td>
                <td>{z.zaloSendType}</td>
                <td>{z.qtyMsg ?? 0}</td>
                <td>{z.qtySuccess ?? 0}</td>
                <td><StatusBadge value={z.zaloCpnStatus} /></td>
                <td>
                  <div className="row">
                    <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); setPickForCode(z.zaloCpnCode) }}>+ Người nhận</button>
                    <button type="button" className="btn success xs" onClick={async e => {
                      e.stopPropagation()
                      try { await api.zaloCampaignSend(z.zaloCpnCode); flash(true, `Đã gửi chiến dịch ${z.zaloCpnCode}`); load() }
                      catch (ex) { flash(false, ex.message) }
                    }}>Duyệt & Gửi</button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <div className="section-h"><span>Lô gửi Email hàng loạt ({emailRows.length})</span></div>
      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã lô</th><th>Tiêu đề</th><th>Trạng thái</th><th>Thao tác</th></tr></thead>
          <tbody>
            {emailRows.map(em => (
              <tr key={em.batchCode || em.id} {...clickableRowProps(() => setEmailDetail(em), `Xem lô email ${em.batchCode}`)}>
                <td className="mono">{em.batchCode}</td>
                <td>{em.subject || em.title}</td>
                <td><StatusBadge value={em.status} /></td>
                <td>
                  <button type="button" className="btn success xs" onClick={async e => {
                    e.stopPropagation()
                    try { await api.emailBatchSend(em.batchCode); flash(true, `Đã gửi lô email ${em.batchCode}`); load() }
                    catch (ex) { flash(false, ex.message) }
                  }}>Gửi ngay</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {zaloDetail && (
        <Modal
          title={`Chiến dịch Zalo — ${zaloDetail.campaign?.zaloCpnCode || ''}`}
          size="wide"
          onClose={() => setZaloDetail(null)}
          footer={zaloDetail.campaign && (
            <>
              <button type="button" className="btn ghost sm" onClick={() => { const code = zaloDetail.campaign.zaloCpnCode; setZaloDetail(null); setPickForCode(code) }}>
                + Thêm người nhận
              </button>
              <button type="button" className="btn success sm" onClick={async () => {
                const code = zaloDetail.campaign.zaloCpnCode
                await api.zaloCampaignSend(code)
                flash(true, `Đã duyệt và gửi chiến dịch ${code}`)
                setZaloDetail(null)
                load()
              }}>Duyệt & Gửi ngay</button>
            </>
          )}
        >
          <div className="dl">
            <div className="dl-item"><span className="k">Tên chiến dịch</span><span className="v">{zaloDetail.campaign?.zaloCpnName}</span></div>
            <div className="dl-item"><span className="k">Hình thức</span><span className="v">{zaloDetail.campaign?.zaloSendType}</span></div>
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={zaloDetail.campaign?.zaloCpnStatus} /></span></div>
          </div>
          <div className="section-h"><span>Danh sách người nhận ({(zaloDetail.details || zaloDetail.recipients || []).length})</span></div>
          <div className="table-wrap">
            <table>
              <thead><tr><th>Mã KH</th><th>Khách hàng</th><th>SĐT</th><th>Trạng thái</th></tr></thead>
              <tbody>
                {(zaloDetail.details || zaloDetail.recipients || []).length === 0 && <tr><td colSpan={4} className="muted center">Chưa có người nhận.</td></tr>}
                {(zaloDetail.details || zaloDetail.recipients || []).map((r, i) => (
                  <tr key={r.id || i}><td className="mono">{r.customerCode}</td><td>{r.customerName}</td><td className="mono">{r.customerPhone}</td><td><StatusBadge value={r.zaloCpnDtlStatus || r.status || 'PENDING'} /></td></tr>
                ))}
              </tbody>
            </table>
          </div>
        </Modal>
      )}

      {emailDetail && (
        <Modal
          title={`Chi tiết Lô Email — ${emailDetail.batchCode}`}
          onClose={() => setEmailDetail(null)}
          footer={
            <button type="button" className="btn success sm" onClick={async () => {
              await api.emailBatchSend(emailDetail.batchCode)
              flash(true, `Đã gửi lô email ${emailDetail.batchCode}`)
              setEmailDetail(null)
              load()
            }}>Gửi ngay</button>
          }
        >
          <div className="dl">
            <div className="dl-item"><span className="k">Mã lô</span><span className="v mono">{emailDetail.batchCode}</span></div>
            <div className="dl-item"><span className="k">Tiêu đề</span><span className="v">{emailDetail.subject || emailDetail.title}</span></div>
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={emailDetail.status} /></span></div>
          </div>
        </Modal>
      )}

      {showCreate && (
        <ZaloCreateModal onClose={() => setShowCreate(false)} onSaved={() => { setShowCreate(false); flash(true, 'Đã tạo chiến dịch Zalo.'); load() }} />
      )}
      {pickForCode && (
        <PopupPickerModal
          type="customer"
          multi
          title={`Chọn Khách hàng nhận tin Zalo (${pickForCode})`}
          onClose={() => setPickForCode(null)}
          onSelect={async arr => {
            try {
              const noPhone = []
              let added = 0
              for (const c of arr) {
                const phone = getPropCI(c, 'phone')
                if (!phone) { noPhone.push(getPropCI(c, 'customerName') || getPropCI(c, 'customerCode') || '?'); continue }
                await api.zaloCampaignAddRecipient(pickForCode, {
                  customerCode: getPropCI(c, 'customerCode'),
                  customerName: getPropCI(c, 'customerName'),
                  customerPhone: phone
                })
                added++
              }
              if (noPhone.length) flash(false, `Bỏ qua ${noPhone.length} khách thiếu số điện thoại: ${noPhone.join(', ')}. Đã thêm ${added} người nhận.`)
              else flash(true, `Đã thêm ${added} người nhận vào ${pickForCode}.`)
              load()
            } catch (e) { flash(false, e.message) }
          }}
        />
      )}
    </div>
  )
}

function ZaloCreateModal({ onClose, onSaved }) {
  const [f, setF] = useState({ zaloCpnCode: `ZALO_${Date.now().toString().slice(-5)}`, zaloCpnName: '', zaloSendType: 'ZNS', idzns: 'ZNS_001' })
  const [err, setErr] = useState('')
  const submit = async (e) => {
    e.preventDefault()
    try { await api.zaloCampaignCreate(f); onSaved() }
    catch (ex) { setErr(ex.message) }
  }
  return (
    <Modal title="Tạo Chiến dịch Zalo OA / ZNS" onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="zalo-form" className="btn">Tạo chiến dịch</button>
      </>
    }>
      <form id="zalo-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>Mã chiến dịch *</label><input value={f.zaloCpnCode} onChange={e => setF({ ...f, zaloCpnCode: e.target.value })} required /></div>
          <div><label>Tên chiến dịch *</label><input value={f.zaloCpnName} onChange={e => setF({ ...f, zaloCpnName: e.target.value })} required autoFocus /></div>
          <div><label>Hình thức gửi</label><select value={f.zaloSendType} onChange={e => setF({ ...f, zaloSendType: e.target.value })}><option value="ZNS">ZNS Template</option><option value="OA">Zalo OA Broadcast</option></select></div>
          <div><label>Mã mẫu ZNS</label><input value={f.idzns} onChange={e => setF({ ...f, idzns: e.target.value })} /></div>
        </div>
      </form>
    </Modal>
  )
}
