/**
 * DashboardPage.jsx — Bảng điều hành Trung tâm Chăm sóc Khách hàng SkyCS 360°.
 * Hiển thị các chỉ số KPI điều hành, biểu đồ cột khối lượng xử lý theo Chuyên viên,
 * biểu đồ Donut phân bổ trạng thái SLA và hàng đợi eTicket ưu tiên trực tiếp.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, fmtNum } from '../api'
import { CATALOG_REGISTRY } from '../data/catalogRegistry'
import { REPORTS_CATALOG } from '../data/reportsCatalog'
import {
  EnterpriseBarChart,
  EnterpriseDonutChart,
  Icon,
  SkeletonRows,
  WorkflowStepper
} from '../components/EnterprisePrimitives'
import { Flash, Modal, StatusBadge, clickableRowProps } from '../components/UiKit'
import { VinaWorkflowMap } from '../vinacore-ui/index.js'

const PRIORITY_RANK = { URGENT: 0, HIGH: 1, NORMAL: 2, LOW: 3 }
const STEP_LABELS = ['Mới tạo', 'Đang xử lý', 'Chờ KH', 'Đã giải quyết', 'Đóng']
const stepIdxFor = (s) => {
  const u = String(s || '').toUpperCase()
  if (u === 'PROCESSING') return 1
  if (u === 'ONHOLD' || u === 'PENDING') return 2
  if (u === 'SOLVED') return 3
  if (u === 'CLOSED' || u === 'CANCEL') return 4
  return 0
}

/**
 * Trang tổng quan điều hành SkyCS Contact Center 360°.
 */
export default function DashboardPage() {
  const nav = useNavigate()
  const [data, setData] = useState(null)
  const [err, setErr] = useState('')
  const [selectedTicket, setSelectedTicket] = useState(null)
  const [actionMsg, setActionMsg] = useState(null)

  const loadDashboard = () => {
    Promise.allSettled([
      api.eticketSummary(),
      api.dashboard(),
      api.customers({ page: 1, pageSize: 1 }),
      api.cpnCampaigns({ page: 1, pageSize: 1 }),
      api.callStats(),
      api.csat(),
      api.conversations({}),
      api.surveyForms({ page: 1, pageSize: 1 }),
      api.etickets({}),
    ]).then(([et, dash, cust, cpn, call, csat, conv, frm, etList]) => {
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
        etickets: ok(etList)?.items ?? [],
      })
    }).catch(e => setErr(e.message))
  }

  useEffect(() => {
    loadDashboard()
    const onRefresh = () => loadDashboard()
    window.addEventListener('vinacore:refresh', onRefresh)
    return () => window.removeEventListener('vinacore:refresh', onRefresh)
  }, [])

  const quickUpdateStatus = async (ticketID, ticketStatus) => {
    try {
      await api.eticketChangeStatus(ticketID, { ticketStatus })
      setActionMsg({ ok: true, text: `Đã cập nhật phiếu ${ticketID} sang ${ticketStatus}.` })
      setSelectedTicket(prev => prev ? { ...prev, ticketStatus } : null)
      loadDashboard()
    } catch (e) {
      setActionMsg({ ok: false, text: e.message })
    }
  }

  const et = data?.et
  const dash = data?.dash
  const slaBreachTotal = (et?.overdue ?? 0) + (et?.slaBreached ?? 0)
  const csatScore = data?.csat?.avgScore ?? 0

  const workflowSteps = useMemo(() => {
    const channelCount = (data?.callStats?.todayTotal ?? 0) + (data?.convTotal ?? 0)
    const openCount = et?.open ?? 0
    const processingCount = et?.processing ?? 0
    const closedCount = (et?.solved ?? 0) + (et?.byStatus?.CLOSED ?? 0)
    const csatResponded = data?.csat?.responded ?? 0
    const customerCount = data?.customersTotal ?? 0

    return [
      {
        id: 'b1',
        stepNo: 1,
        phase: 'input',
        title: 'Tiếp nhận Đa kênh (Call/Zalo/Web)',
        subtitle: 'CTI Screen-pop, Zalo OA & Web Portal tự động ghi nhận hội thoại và mở phiếu.',
        role: 'Tổng đài',
        count: channelCount,
        countLabel: 'phiên',
        status: (data?.callStats?.missed ?? 0) > 0 ? 'warn' : 'ok',
        to: '/calls?tab=calls',
      },
      {
        id: 'b2',
        stepNo: 2,
        phase: 'input',
        title: 'Phân loại & Tự động phân bổ Agent',
        subtitle: 'Định tuyến eTicket theo loại vấn đề, mức độ ưu tiên & phòng ban phụ trách.',
        role: 'Điều phối',
        count: openCount,
        countLabel: 'chờ phân bổ',
        pendingCount: openCount,
        status: openCount > 0 ? 'warn' : 'ok',
        to: '/etickets?status=OPEN',
      },
      {
        id: 'b3',
        stepNo: 3,
        phase: 'process',
        title: 'Xử lý Ticket & Phối hợp Xưởng/Kỹ thuật',
        subtitle: 'Xử lý tác nghiệp đa kênh, giao việc Xưởng RO & hỗ trợ qua Video Call.',
        role: 'Chuyên viên',
        count: processingCount,
        countLabel: 'đang xử lý',
        status: 'ok',
        to: '/etickets?status=PROCESSING',
      },
      {
        id: 'b4',
        stepNo: 4,
        phase: 'approve',
        title: 'Giám sát SLA & Leo thang Quá hạn',
        subtitle: 'Cảnh báo vi phạm SLA theo thời gian thực và kích hoạt leo thang Trưởng nhóm.',
        role: 'Trưởng nhóm',
        count: slaBreachTotal,
        countLabel: 'quá hạn SLA',
        pendingCount: slaBreachTotal,
        status: slaBreachTotal > 0 ? 'danger' : 'ok',
        to: '/etickets?sla=breached',
      },
      {
        id: 'b5',
        stepNo: 5,
        phase: 'process',
        title: 'Giải quyết & Đóng hồ sơ',
        subtitle: 'Chốt kết quả xử lý, liên kết bài viết tri thức KB & hoàn tất vòng đời phiếu.',
        role: 'Chuyên viên',
        count: closedCount,
        countLabel: 'đã xong',
        status: 'ok',
        to: '/etickets?status=SOLVED',
      },
      {
        id: 'b6',
        stepNo: 6,
        phase: 'finance',
        title: 'Khảo sát CSAT & Chi phí Bồi thường',
        subtitle: 'Đo lường hài lòng 1–5 sao, chăm sóc lại sau dịch vụ & chi phí đền bù.',
        role: 'CSKH',
        count: csatResponded,
        countLabel: `đánh giá · ${csatScore}/5★`,
        status: csatScore > 0 && csatScore < 3.5 ? 'warn' : 'ok',
        to: '/campaigns?tab=forms',
      },
      {
        id: 'b7',
        stepNo: 7,
        phase: 'done',
        title: 'Khách hàng 360° & Báo cáo BI',
        subtitle: 'Tổng hợp hồ sơ Khách hàng 360°, hiệu suất KPI/SLA & xuất báo cáo Excel/PDF.',
        role: 'Quản lý',
        count: customerCount,
        countLabel: 'KH 360°',
        status: 'ok',
        to: '/reports',
      },
    ]
  }, [data, et, slaBreachTotal, csatScore])

  const kpiCards = [
    {
      label: 'Tổng phiếu eTicket',
      val: et?.total ?? 0,
      icon: 'ticket',
      to: '/etickets',
      hint: `Mở ${et?.open ?? 0} · Đang xử lý ${et?.processing ?? 0}`,
      delta: `${et?.solved ?? 0} đã xong`,
      deltaUp: true,
    },
    {
      label: 'Cảnh báo vi phạm SLA',
      val: slaBreachTotal,
      icon: 'shield',
      to: '/etickets',
      hint: 'Phiếu quá hạn hoặc sắp đến hạn',
      delta: slaBreachTotal > 0 ? 'Cần ưu tiên' : 'Đạt chuẩn',
      deltaUp: slaBreachTotal === 0,
      danger: slaBreachTotal > 0,
    },
    {
      label: 'Khách hàng 360°',
      val: data?.customersTotal ?? 0,
      icon: 'users',
      to: '/customers',
      hint: 'Hồ sơ hợp nhất đa kênh',
      delta: `${data?.convTotal ?? 0} hội thoại`,
      deltaUp: true,
    },
    {
      label: 'Cuộc gọi tổng đài hôm nay',
      val: data?.callStats?.todayTotal ?? 0,
      icon: 'phone',
      to: '/calls',
      hint: `Cuộc gọi nhỡ: ${data?.callStats?.missed ?? 0} · TB ${data?.callStats?.avgSeconds ?? 0}s`,
      delta: (data?.callStats?.missed ?? 0) > 0 ? `${data?.callStats?.missed} nhỡ` : 'Ổn định',
      deltaUp: (data?.callStats?.missed ?? 0) === 0,
    },
    {
      label: 'Chiến dịch & Khảo sát CSAT',
      val: data?.campaignsTotal ?? 0,
      icon: 'megaphone',
      to: '/campaigns',
      hint: `${data?.surveyFormsTotal ?? 0} mẫu · ${data?.csat?.responded ?? 0} lượt đánh giá`,
      delta: `CSAT ${csatScore}/5`,
      deltaUp: csatScore >= 4 || csatScore === 0,
    },
    {
      label: 'Phân hệ & Báo cáo CSKH',
      val: CATALOG_REGISTRY.length + REPORTS_CATALOG.length + 1,
      icon: 'chart',
      to: '/reports',
      hint: `${CATALOG_REGISTRY.length} danh mục · ${REPORTS_CATALOG.length + 1} báo cáo`,
      delta: 'Sẵn sàng',
      deltaUp: true,
    },
  ]

  // Dữ liệu biểu đồ cột: Khối lượng eTicket theo Chuyên viên xử lý
  const agentChartData = useMemo(() => {
    const entries = Object.entries(et?.byAgent || {})
    if (entries.length > 0) {
      return entries
        .sort((a, b) => b[1] - a[1])
        .slice(0, 7)
        .map(([label, value], idx) => ({
          label,
          value,
          color: idx === 0 ? '#0f766e' : idx === 1 ? '#14b8a6' : '#0d9488'
        }))
    }
    return (dash?.byAgent || []).slice(0, 7).map(a => ({
      label: a.agent,
      value: a.open || 0,
      color: '#0f766e'
    }))
  }, [et, dash])

  // Dữ liệu biểu đồ Donut: Phân bổ trạng thái & SLA eTicket
  const slaDonutSlices = useMemo(() => {
    const st = et?.byStatus || {}
    const openCnt = (st.NEW || 0) + (st.OPEN || 0)
    const procCnt = st.PROCESSING || 0
    const waitCnt = (st.ONHOLD || 0) + (st.PENDING || 0)
    const solvedCnt = st.SOLVED || 0
    const closedCnt = st.CLOSED || 0
    return [
      { label: 'Mới / Đang mở', value: openCnt, color: '#0f766e' },
      { label: 'Đang xử lý', value: procCnt, color: '#d97706' },
      { label: 'Chờ khách hàng', value: waitCnt, color: '#0284c7' },
      { label: 'Đã giải quyết', value: solvedCnt, color: '#059669' },
      { label: 'Đã đóng', value: closedCnt, color: '#64748b' },
    ]
  }, [et])

  // Hàng đợi SLA ưu tiên trực tiếp (phiếu chưa đóng, sắp xếp quá hạn & khẩn cấp lên đầu)
  const priorityQueue = useMemo(() => {
    const list = (data?.etickets || []).filter(
      t => !['CLOSED', 'CANCEL'].includes(String(t.ticketStatus || '').toUpperCase())
    )
    return [...list]
      .sort((a, b) => {
        if (Boolean(a.flagOutOfDate) !== Boolean(b.flagOutOfDate)) return a.flagOutOfDate ? -1 : 1
        const ra = PRIORITY_RANK[String(a.ticketPriority || '').toUpperCase()] ?? 9
        const rb = PRIORITY_RANK[String(b.ticketPriority || '').toUpperCase()] ?? 9
        if (ra !== rb) return ra - rb
        return String(a.ticketDeadline || '9999').localeCompare(String(b.ticketDeadline || '9999'))
      })
      .slice(0, 8)
  }, [data?.etickets])

  return (
    <div>
      <VinaWorkflowMap
        title="Bản đồ Luồng Nghiệp vụ CSKH Đa kênh & SLA 7 Bước"
        subtitle="Theo dõi trực tiếp từ Tiếp nhận đa kênh → Phân bổ Agent → Xử lý Xưởng → Giám sát SLA → Đóng phiếu → Khảo sát CSAT → Khách hàng 360° & BI."
        steps={workflowSteps}
        activeStepId={slaBreachTotal > 0 ? 'b4' : (et?.open ?? 0) > 0 ? 'b2' : 'b1'}
        onSelectStep={(step) => step?.to && nav(step.to)}
      />

      <div className="card">
        <div className="card-header" style={{ marginBottom: 0, paddingBottom: 0, borderBottom: 'none' }}>
          <div>
            <h2 className="card-title">Bảng điều hành Trung tâm CSKH Đa kênh</h2>
            <div className="muted" style={{ marginTop: 4 }}>
              Giám sát thời gian thực phiếu hỗ trợ eTicket, cam kết SLA, tổng đài hợp nhất và chất lượng phục vụ CSAT.
            </div>
          </div>
          <div className="row">
            <button type="button" className="btn ghost sm" onClick={() => api.exportCskhXlsx().catch(e => setErr(e.message))}>Xuất Excel (.xlsx)</button>
            <button type="button" className="btn ghost sm" onClick={() => api.exportCskhPdf().catch(e => setErr(e.message))}>In / Tải PDF</button>
            <button type="button" className="btn ghost sm" onClick={() => nav('/customers')}>+ Thêm Khách hàng</button>
            <button type="button" className="btn ghost sm" onClick={() => nav('/calls')}>Tổng đài & Hội thoại</button>
            <button type="button" className="btn sm" onClick={() => nav('/etickets')}>+ Tiếp nhận eTicket</button>
          </div>
        </div>
        {err && <div className="flash err" style={{ marginTop: 12 }}>{err}</div>}
      </div>

      <div className="kpi-grid">
        {kpiCards.map((c, i) => (
          <div
            className="kpi"
            key={i}
            style={{ cursor: 'pointer' }}
            tabIndex={0}
            role="button"
            onClick={() => nav(c.to)}
            onKeyDown={(e) => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); nav(c.to) } }}
          >
            <div className="kpi-top">
              <span className="kpi-label">{c.label}</span>
              <span className="kpi-icon"><Icon name={c.icon} size={16} /></span>
            </div>
            <div className="kpi-val" style={c.danger ? { color: 'var(--err)' } : undefined}>
              {data ? fmtNum(c.val) : '…'}
            </div>
            <div className="kpi-sub">
              <span>{c.hint}</span>
              <span className={c.deltaUp ? 'delta-up' : 'delta-down'}>{c.delta}</span>
            </div>
          </div>
        ))}
      </div>

      <div className="charts-grid">
        <div className="card">
          <div className="card-header">
            <div>
              <h3 className="card-title">Khối lượng eTicket theo Chuyên viên xử lý</h3>
              <div className="muted">Phân bổ tải xử lý hiện tại trên toàn trung tâm CSKH</div>
            </div>
            <button type="button" className="btn ghost xs" onClick={() => nav('/reports')}>Xem báo cáo →</button>
          </div>
          {agentChartData.length === 0 ? (
            <div className="muted center" style={{ padding: 36 }}>Đang tải biểu đồ tải xử lý...</div>
          ) : (
            <EnterpriseBarChart data={agentChartData} height={215} />
          )}
        </div>

        <div className="card">
          <div className="card-header">
            <div>
              <h3 className="card-title">Phân bổ Trạng thái & SLA</h3>
              <div className="muted">Tỷ trọng vòng đời phiếu hỗ trợ</div>
            </div>
            <span className="badge primary">SLA Live</span>
          </div>
          <EnterpriseDonutChart slices={slaDonutSlices} centerLabel="Phiếu eTicket" />
        </div>
      </div>

      <div className="card">
        <div className="card-header">
          <div>
            <h3 className="card-title">Hàng đợi Ưu tiên & Cảnh báo SLA trực tiếp</h3>
            <div className="muted">Tự động xếp đầu các phiếu quá hạn SLA hoặc mức độ Khẩn cấp / Cao</div>
          </div>
          <button type="button" className="btn ghost sm" onClick={() => nav('/etickets')}>Mở toàn bộ hàng đợi →</button>
        </div>
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Mã phiếu</th>
                <th>Tiêu đề yêu cầu</th>
                <th>Khách hàng</th>
                <th>Ưu tiên</th>
                <th>Chuyên viên</th>
                <th>Hạn SLA</th>
                <th>Trạng thái</th>
              </tr>
            </thead>
            <tbody>
              {!data && <SkeletonRows cols={7} rows={5} />}
              {data && priorityQueue.length === 0 && (
                <tr><td colSpan={7} className="center muted" style={{ padding: 20 }}>Không có phiếu đang chờ xử lý.</td></tr>
              )}
              {data && priorityQueue.map(t => (
                <tr key={t.ticketID} {...clickableRowProps(() => { setActionMsg(null); setSelectedTicket(t) }, `Xem chi tiết phiếu ${t.ticketID}`)}>
                  <td className="mono"><b>{t.ticketID}</b></td>
                  <td>
                    <b>{t.ticketName}</b>
                    {t.flagOutOfDate && <span className="badge danger" style={{ marginLeft: 6 }}>Quá hạn SLA</span>}
                  </td>
                  <td>{t.customerName || t.customerCodeSys}</td>
                  <td><StatusBadge value={t.ticketPriority} /></td>
                  <td>{t.agentName || t.agentCode || 'Chưa phân công'}</td>
                  <td className="mono">{t.ticketDeadline || '—'}</td>
                  <td><StatusBadge value={t.ticketStatus} /></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>

      <div className="card">
        <div className="card-header">
          <h3 className="card-title">Quy trình vận hành CSKH khép kín</h3>
        </div>
        <div className="row" style={{ flexWrap: 'wrap', gap: 8 }}>
          <button type="button" className="btn ghost sm" onClick={() => nav('/customers')}>1. Hồ sơ Khách hàng 360°</button>
          <span className="muted">→</span>
          <button type="button" className="btn ghost sm" onClick={() => nav('/calls')}>2. Tiếp nhận Tổng đài & Hội thoại</button>
          <span className="muted">→</span>
          <button type="button" className="btn ghost sm" onClick={() => nav('/etickets')}>3. Xử lý eTicket & Giám sát SLA</button>
          <span className="muted">→</span>
          <button type="button" className="btn ghost sm" onClick={() => nav('/campaigns')}>4. Chiến dịch Chăm sóc & CSAT</button>
          <span className="muted">→</span>
          <button type="button" className="btn ghost sm" onClick={() => nav('/kb')}>5. Kho tri thức chuẩn hóa</button>
          <span className="muted">→</span>
          <button type="button" className="btn ghost sm" onClick={() => nav('/reports')}>6. Báo cáo Điều hành KPI</button>
        </div>
      </div>

      {selectedTicket && (
        <Modal
          title={`${selectedTicket.ticketID} — ${selectedTicket.ticketName}`}
          size="wide"
          onClose={() => setSelectedTicket(null)}
          footer={
            <>
              <button type="button" className="btn ghost" onClick={() => api.exportTicketSlipPdf(selectedTicket.ticketID).catch(e => setActionMsg({ ok: false, text: e.message }))}>
                In / Tải PDF Phiếu
              </button>
              <button type="button" className="btn ghost" onClick={() => nav(`/customers?q=${encodeURIComponent(selectedTicket.customerCode || selectedTicket.customerName || '')}`)}>
                Hồ sơ Khách hàng
              </button>
              <button type="button" className="btn" onClick={() => nav(`/etickets?ticketId=${encodeURIComponent(selectedTicket.ticketID)}`)}>
                Mở xử lý chi tiết →
              </button>
            </>
          }
        >
          <Flash msg={actionMsg} onClose={() => setActionMsg(null)} />
          <WorkflowStepper steps={STEP_LABELS} currentIdx={stepIdxFor(selectedTicket.ticketStatus)} />
          <div className="dl">
            <div className="dl-item"><span className="k">Khách hàng</span><span className="v">{selectedTicket.customerName || selectedTicket.customerCodeSys}</span></div>
            <div className="dl-item"><span className="k">Chuyên viên</span><span className="v">{selectedTicket.agentName || selectedTicket.agentCode || 'Chưa phân công'}</span></div>
            <div className="dl-item"><span className="k">Ưu tiên</span><span className="v"><StatusBadge value={selectedTicket.ticketPriority} /></span></div>
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={selectedTicket.ticketStatus} /></span></div>
            <div className="dl-item"><span className="k">Hạn SLA</span><span className="v mono">{selectedTicket.ticketDeadline || '—'}</span></div>
          </div>
          <div className="row" style={{ marginTop: 8 }}>
            <button type="button" className="btn ghost sm" onClick={() => quickUpdateStatus(selectedTicket.ticketID, 'PROCESSING')}>Tiếp nhận xử lý</button>
            <button type="button" className="btn success sm" onClick={() => quickUpdateStatus(selectedTicket.ticketID, 'SOLVED')}>Đánh dấu Đã giải quyết</button>
          </div>
        </Modal>
      )}
    </div>
  )
}
