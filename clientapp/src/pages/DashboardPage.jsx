import React, { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, fmtNum, LEGACY_STATUS } from '../api'
import { CATALOG_REGISTRY } from '../data/catalogRegistry'
import { REPORTS_CATALOG } from '../data/reportsCatalog'
import { StatusBadge } from '../components/UiKit'

export default function DashboardPage() {
  const nav = useNavigate()
  const [data, setData] = useState(null)
  const [err, setErr] = useState('')

  useEffect(() => {
    Promise.allSettled([
      api.eticketSummary(),
      api.dashboard(),
      api.customers({ page: 1, pageSize: 1 }),
      api.cpnCampaigns({ page: 1, pageSize: 1 }),
      api.callStats(),
      api.csat(),
      api.conversations({}),
      api.surveyForms({ page: 1, pageSize: 1 }),
    ]).then(([et, dash, cust, cpn, call, csat, conv, frm]) => {
      const ok = r => r.status === 'fulfilled' ? r.value : null
      setData({
        et: ok(et),
        dash: ok(dash),
        customersTotal: ok(cust)?.total ?? 0,
        campaignsTotal: ok(cpn)?.total ?? 0,
        callStats: ok(call),
        csat: ok(csat),
        convTotal: ok(conv)?.total ?? 0,
        surveyFormsTotal: ok(frm)?.total ?? 0,
      })
    }).catch(e => setErr(e.message))
  }, [])

  const et = data?.et
  const dash = data?.dash
  const cards = [
    { label: 'Tổng eTicket V20 (ET_Ticket)', val: et?.total, to: '/etickets', hint: `Đang mở ${et?.open ?? 0} · Đang xử lý ${et?.processing ?? 0}` },
    { label: 'eTicket Quá hạn / Vi phạm SLA', val: (et?.overdue ?? 0) + (et?.slaBreached ?? 0), to: '/etickets', hint: 'Theo dõi SLA & Nhắc việc', danger: true },
    { label: 'Phiếu hỗ trợ nhanh (Ticket)', val: dash?.open, to: '/etickets?tab=legacy', hint: `Quá hạn: ${dash?.overdue ?? 0} · Chưa gán: ${dash?.unassignedOpen ?? 0}` },
    { label: 'Khách hàng 360° (Mst_Customer)', val: data?.customersTotal, to: '/customers', hint: 'Hồ sơ 360° · SĐT · Email · Liên hệ' },
    { label: 'Chiến dịch CSKH (CpnCampaign)', val: data?.campaignsTotal, to: '/campaigns', hint: 'Gọi ra · Phân bổ · Khảo sát' },
    { label: 'Mẫu Khảo sát & CSAT', val: data?.surveyFormsTotal, to: '/campaigns?tab=forms', hint: `Điểm TB CSAT: ${data?.csat?.avgScore ?? 0}/5 (${data?.csat?.responded ?? 0} lượt)` },
    { label: 'Cuộc gọi hôm nay (CallLog)', val: data?.callStats?.todayTotal, to: '/calls', hint: `Nhỡ: ${data?.callStats?.missed ?? 0} · TB ${data?.callStats?.avgSeconds ?? 0}s` },
    { label: 'Hội thoại đa kênh (Conversation)', val: data?.convTotal, to: '/calls?tab=conversations', hint: 'Chat · Pin · Gán PIC' },
    { label: 'Danh mục & Phân hệ nghiệp vụ', val: CATALOG_REGISTRY.length, to: '/catalog/mst-ticket-type', hint: 'Phủ 100% Mst* / Sys* / ET_Meta* / Inos*' },
    { label: 'Trung tâm Báo cáo (Rpt*)', val: REPORTS_CATALOG.length + 1, to: '/reports', hint: 'KPI/SLA · Cuộc gọi · Chiến dịch · CSV' },
  ]

  const byAgent = dash?.byAgent || []
  const maxAgent = Math.max(1, ...byAgent.map(a => a.open || 0))
  const byEtStatus = Object.entries(et?.byStatus || {})

  return (
    <div>
      <div className="card">
        <div className="card-header">
          <div>
            <h2 className="card-title">Tổng quan Trung tâm CSKH Đa kênh (MiniCSKH — SkyCS React SPA)</h2>
            <div className="muted" style={{ marginTop: 4 }}>
              Kết nối trực tiếp 264 nhóm REST API (/api/v1/*) · 302 bảng nghiệp vụ SkyCS · Form đa dòng & Popup chọn Khách hàng / Nhân viên / SLA.
            </div>
          </div>
          <div className="row">
            <button type="button" className="btn sm" onClick={() => nav('/etickets')}>+ Tạo eTicket CSKH</button>
            <button type="button" className="btn ghost sm" onClick={() => nav('/customers')}>+ Thêm Khách hàng</button>
            <button type="button" className="btn ghost sm" onClick={() => nav('/campaigns')}>Chiến dịch & Khảo sát</button>
          </div>
        </div>
        {err && <div className="flash err">{err}</div>}
      </div>

      <div className="kpi-grid">
        {cards.map((c, i) => (
          <div className="kpi" key={i} onClick={() => nav(c.to)}>
            <div className="l">{c.label}</div>
            <div className="v" style={c.danger && (c.val || 0) > 0 ? { color: 'var(--danger)' } : undefined}>
              {data ? fmtNum(c.val ?? 0) : '…'}
            </div>
            <div className="s">{c.hint} →</div>
          </div>
        ))}
      </div>

      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(360px, 1fr))', gap: 16 }}>
        <div className="card">
          <div className="card-header"><h3 className="card-title">Phân bố eTicket V20 theo trạng thái</h3></div>
          <table>
            <thead><tr><th>Trạng thái</th><th className="right">Số lượng</th></tr></thead>
            <tbody>
              {byEtStatus.length === 0 && <tr><td colSpan={2} className="muted center">Đang tải...</td></tr>}
              {byEtStatus.map(([st, cnt]) => (
                <tr key={st}><td><StatusBadge value={st} /></td><td className="right"><b>{cnt}</b></td></tr>
              ))}
            </tbody>
          </table>
        </div>

        <div className="card">
          <div className="card-header"><h3 className="card-title">Tải xử lý theo Agent (Phiếu mở)</h3></div>
          {byAgent.length === 0 && <div className="muted">Chưa có dữ liệu phân bổ.</div>}
          {byAgent.map((a, idx) => (
            <div className="bar-row" key={idx}>
              <div className="lbl" title={a.agent}>{a.agent}</div>
              <div className="track"><div className="fill" style={{ width: `${((a.open || 0) / maxAgent) * 100}%` }} /></div>
              <div className="n">{a.open}</div>
            </div>
          ))}
          {dash?.byStatus?.length > 0 && (
            <div style={{ marginTop: 12, paddingTop: 10, borderTop: '1px solid var(--border)', display: 'flex', gap: 8, flexWrap: 'wrap' }}>
              {dash.byStatus.map((s, i) => (
                <span key={i} className="pill">{LEGACY_STATUS[s.status] || s.status}: {s.count}</span>
              ))}
            </div>
          )}
        </div>
      </div>

      <div className="card">
        <div className="card-header"><h3 className="card-title">Luồng nghiệp vụ CSKH Đầu-Cuối (End-to-End)</h3></div>
        <div className="row" style={{ flexWrap: 'wrap', gap: 8 }}>
          <button type="button" className="btn ghost sm" onClick={() => nav('/customers')}>1. Khách hàng 360°</button>
          <span className="muted">→</span>
          <button type="button" className="btn ghost sm" onClick={() => nav('/calls')}>2. Tổng đài & Hội thoại CTI</button>
          <span className="muted">→</span>
          <button type="button" className="btn ghost sm" onClick={() => nav('/etickets')}>3. Tiếp nhận eTicket V20 & SLA</button>
          <span className="muted">→</span>
          <button type="button" className="btn ghost sm" onClick={() => nav('/campaigns')}>4. Chiến dịch CSKH & Khảo sát</button>
          <span className="muted">→</span>
          <button type="button" className="btn ghost sm" onClick={() => nav('/kb')}>5. Knowledge Base</button>
          <span className="muted">→</span>
          <button type="button" className="btn ghost sm" onClick={() => nav('/reports')}>6. Báo cáo KPI / SLA</button>
        </div>
      </div>
    </div>
  )
}
