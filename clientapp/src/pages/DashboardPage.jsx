/**
 * DashboardPage.jsx — Bảng điều hành Tổng quan CSKH chuẩn thương mại SkyCS.
 * - Dải Luồng Nghiệp vụ 7 bước mặc định thu gọn (defaultCollapsed) để KPI, biểu đồ và hàng đợi hiện ngay phía trên màn hình.
 * - Dải KPI 4 cột cân đối (0 thẻ mồ côi), huy hiệu 1 dòng gọn gàng, bảng màu trắng/trung tính + xanh lá #00703c.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, fmtNum } from '../api'
import {
  EnterpriseBarChart,
  EnterpriseDonutChart,
  Icon,
  SkeletonRows,
  WorkflowStepper,
} from '../components/EnterprisePrimitives'
import { Flash, Modal, StatusBadge, clickableRowProps } from '../components/UiKit'
import { VinaWorkflowMap } from '../vinacore-ui/index.js'
import { useVinaPageExport } from '../vinacore-ui/components/VinaPageExportContext'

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
    ])
      .then(([et, dash, cust, cpn, call, csat, conv, frm, etList]) => {
        const ok = (r) => (r.status === 'fulfilled' ? r.value : null)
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
      })
      .catch((e) => setErr(e.message))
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
      setSelectedTicket((prev) => (prev ? { ...prev, ticketStatus } : null))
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
        phase: 'process',
        title: 'Tiếp nhận Đa kênh',
        subtitle: 'Tổng đài CTI, Zalo OA & Web Portal',
        role: 'Tổng đài',
        count: channelCount,
        status: 'ok',
        to: '/calls?tab=calls',
      },
      {
        id: 'b2',
        stepNo: 2,
        phase: 'process',
        title: 'Phân loại & Phân bổ',
        subtitle: 'Định tuyến eTicket theo ưu tiên & phòng ban',
        role: 'Điều phối',
        count: openCount,
        status: openCount > 0 ? 'warn' : 'ok',
        to: '/etickets?status=OPEN',
        passLabel: 'Đủ kỹ năng → Xử lý eTicket',
        passRoute: '/etickets?status=PROCESSING',
        failLabel: 'Điều chỉnh Phân bổ Kỹ năng',
        failRoute: '/skill-routing',
      },
      {
        id: 'b3',
        stepNo: 3,
        phase: 'process',
        title: 'Xử lý eTicket',
        subtitle: 'Tác nghiệp đa kênh & phối hợp kỹ thuật',
        role: 'Chuyên viên',
        count: processingCount,
        status: 'ok',
        to: '/etickets?status=PROCESSING',
        passLabel: 'Hoàn tất → Giải quyết & Đóng',
        passRoute: '/etickets?status=SOLVED',
        failLabel: 'Chạm ngưỡng SLA → Giám sát',
        failRoute: '/etickets?sla=breached',
      },
      {
        id: 'b4',
        stepNo: 4,
        phase: 'approve',
        title: 'Giám sát SLA',
        subtitle: 'Cảnh báo quá hạn & leo thang',
        role: 'Trưởng nhóm',
        count: slaBreachTotal,
        status: slaBreachTotal > 0 ? 'danger' : 'ok',
        to: '/etickets?sla=breached',
        passLabel: 'Đạt SLA → Kho Tri thức KB',
        passRoute: '/kb',
        failLabel: 'Vi phạm SLA → Luật Leo thang',
        failRoute: '/sla-automation',
      },
      {
        id: 'b5',
        stepNo: 5,
        phase: 'done',
        title: 'Giải quyết & Đóng',
        subtitle: 'Chốt xử lý & liên kết Kho tri thức',
        role: 'Chuyên viên',
        count: closedCount,
        status: 'ok',
        to: '/etickets?status=SOLVED',
        passLabel: 'Gửi Khảo sát CSAT',
        passRoute: '/campaigns?tab=forms',
        failLabel: 'Mở lại Phiếu cần xử lý thêm',
        failRoute: '/etickets?status=OPEN',
      },
      {
        id: 'b6',
        stepNo: 6,
        phase: 'finance',
        title: 'Khảo sát CSAT',
        subtitle: `Đo lường hài lòng (${csatScore}/5★)`,
        role: 'CSKH',
        count: csatResponded,
        status: 'ok',
        to: '/campaigns?tab=forms',
      },
      {
        id: 'b7',
        stepNo: 7,
        phase: 'done',
        title: 'Khách hàng 360° & BI',
        subtitle: 'Hồ sơ hợp nhất & Báo cáo điều hành',
        role: 'Quản lý',
        count: customerCount,
        status: 'ok',
        to: '/reports',
      },
    ]
  }, [data, et, slaBreachTotal, csatScore])

  // Balanced 4-Column KPI Strip — ZERO orphan cards!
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
      to: '/etickets?sla=breached',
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
      hint: `${data?.convTotal ?? 0} hội thoại · ${data?.campaignsTotal ?? 0} chiến dịch`,
      delta: 'Hợp nhất',
      deltaUp: true,
    },
    {
      label: 'Tổng đài & CSAT hôm nay',
      val: data?.callStats?.todayTotal ?? 0,
      icon: 'phone',
      to: '/calls',
      hint: `Nhỡ ${data?.callStats?.missed ?? 0} · TB ${data?.callStats?.avgSeconds ?? 0}s`,
      delta: `CSAT ${csatScore}/5`,
      deltaUp: csatScore >= 4 || csatScore === 0,
    },
  ]

  const agentChartData = useMemo(() => {
    const entries = Object.entries(et?.byAgent || {})
    if (entries.length > 0) {
      return entries
        .sort((a, b) => b[1] - a[1])
        .slice(0, 7)
        .map(([label, value], idx) => ({
          label,
          value,
          color: idx === 0 ? '#00703c' : idx === 1 ? '#059669' : '#10b981',
        }))
    }
    return (dash?.byAgent || []).slice(0, 7).map((a) => ({
      label: a.agent,
      value: a.open || 0,
      color: '#00703c',
    }))
  }, [et, dash])

  const slaDonutSlices = useMemo(() => {
    const st = et?.byStatus || {}
    const openCnt = (st.NEW || 0) + (st.OPEN || 0)
    const procCnt = st.PROCESSING || 0
    const waitCnt = (st.ONHOLD || 0) + (st.PENDING || 0)
    const solvedCnt = st.SOLVED || 0
    const closedCnt = st.CLOSED || 0
    return [
      { label: 'Mới / Tiếp nhận', value: openCnt, color: '#d4b01c' },
      { label: 'Đang xử lý', value: procCnt, color: '#0284c7' },
      { label: 'Chờ khách hàng', value: waitCnt, color: '#f59e0b' },
      { label: 'Đã giải quyết', value: solvedCnt, color: '#00703c' },
      { label: 'Đã đóng', value: closedCnt, color: '#6b7280' },
    ]
  }, [et])

  const priorityQueue = useMemo(() => {
    const list = (data?.etickets || []).filter(
      (t) => !['CLOSED', 'CANCEL'].includes(String(t.ticketStatus || '').toUpperCase())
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

  useVinaPageExport({
    screenKey: 'dashboard',
    title: 'Tổng quan CSKH',
    primaryAction: { label: 'Thêm mới', onClick: () => nav('/etickets?new=1') },
    onExportExcel: () => api.exportCskhXlsx(),
    onExportPdf: () => api.exportCskhPdf(),
  })

  return (
    <div>
      {err && <div className="flash err">{err}</div>}

      <VinaWorkflowMap
        title="Luồng Nghiệp vụ CSKH & SLA"
        subtitle="Tiếp nhận đa kênh → Phân bổ Agent → Xử lý → Giám sát SLA → Đóng phiếu → Khảo sát CSAT → Khách hàng 360°."
        steps={workflowSteps}
        activeStepId={slaBreachTotal > 0 ? 'b4' : (et?.open ?? 0) > 0 ? 'b2' : 'b1'}
        onSelectStep={(step) => {
          const target = step?.route || step?.to
          if (target) nav(target)
        }}
        defaultCollapsed={true}
        compact={true}
      />

      {/* Balanced 4-Column KPI Strip */}
      <div className="kpi-grid">
        {kpiCards.map((c, i) => (
          <div
            className="kpi"
            key={i}
            style={{ cursor: 'pointer' }}
            tabIndex={0}
            role="button"
            onClick={() => nav(c.to)}
            onKeyDown={(e) => {
              if (e.key === 'Enter' || e.key === ' ') {
                e.preventDefault()
                nav(c.to)
              }
            }}
          >
            <div className="kpi-top">
              <span className="kpi-label">{c.label}</span>
              <span className={`kpi-icon ${c.danger ? 'danger' : ''}`}>
                <Icon name={c.icon} size={16} />
              </span>
            </div>
            <div className="kpi-val" style={c.danger ? { color: 'var(--err)' } : undefined}>
              {data ? fmtNum(c.val) : '…'}
            </div>
            <div className="kpi-sub">
              <span className="kpi-sub-hint" title={c.hint}>
                {c.hint}
              </span>
              <span className={c.deltaUp ? 'delta-up' : 'delta-down'}>{c.delta}</span>
            </div>
          </div>
        ))}
      </div>

      {/* 2-Column Executive Charts */}
      <div className="charts-grid">
        <div className="card" style={{ marginBottom: 0 }}>
          <div className="card-header">
            <div>
              <h2 className="card-title">Khối lượng eTicket theo Chuyên viên</h2>
              <div className="muted">Phân bổ tải xử lý hiện tại trên toàn trung tâm CSKH</div>
            </div>
            <button type="button" className="btn ghost xs" onClick={() => nav('/reports')}>
              Xem báo cáo →
            </button>
          </div>
          {agentChartData.length === 0 ? (
            <div className="muted center" style={{ padding: 36 }}>
              Đang tải biểu đồ tải xử lý...
            </div>
          ) : (
            <EnterpriseBarChart data={agentChartData} height={205} color="#00703c" />
          )}
        </div>

        <div className="card" style={{ marginBottom: 0 }}>
          <div className="card-header">
            <div>
              <h2 className="card-title">Phân bổ Trạng thái &amp; SLA</h2>
              <div className="muted">Tỷ trọng vòng đời phiếu hỗ trợ</div>
            </div>
            <span className="badge primary">SLA Live</span>
          </div>
          <EnterpriseDonutChart slices={slaDonutSlices} centerLabel="Phiếu eTicket" />
        </div>
      </div>

      {/* Pure-White SkyCS Priority Queue */}
      <div className="card" style={{ marginTop: 16 }}>
        <div className="card-header">
          <div>
            <h2 className="card-title">Hàng đợi Ưu tiên &amp; Cảnh báo SLA trực tiếp</h2>
            <div className="muted">Tự động xếp đầu các phiếu quá hạn SLA hoặc mức độ Khẩn cấp / Cao</div>
          </div>
          <button type="button" className="btn ghost sm" onClick={() => nav('/etickets')}>
            Mở toàn bộ eTicket →
          </button>
        </div>
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Mã eTicket</th>
                <th>Tiêu đề yêu cầu</th>
                <th>Khách hàng</th>
                <th>Mức ưu tiên</th>
                <th>Người phụ trách</th>
                <th>Hạn SLA</th>
                <th>Trạng thái</th>
              </tr>
            </thead>
            <tbody>
              {!data && <SkeletonRows cols={7} rows={5} />}
              {data && priorityQueue.length === 0 && (
                <tr>
                  <td colSpan={7} className="center muted" style={{ padding: 20 }}>
                    Không có phiếu đang chờ xử lý.
                  </td>
                </tr>
              )}
              {data &&
                priorityQueue.map((t) => (
                  <tr
                    key={t.ticketID}
                    {...clickableRowProps(() => {
                      setActionMsg(null)
                      setSelectedTicket(t)
                    }, `Xem chi tiết phiếu ${t.ticketID}`)}
                  >
                    <td className="mono">
                      <button
                        type="button"
                        className="sky-id-link mono"
                        onClick={(e) => {
                          e.stopPropagation()
                          setActionMsg(null)
                          setSelectedTicket(t)
                        }}
                      >
                        {t.ticketID}
                      </button>
                    </td>
                    <td>
                      <span>{t.ticketName}</span>
                      {t.flagOutOfDate && (
                        <span className="badge danger" style={{ marginLeft: 8 }}>
                          Quá hạn SLA
                        </span>
                      )}
                    </td>
                    <td>{t.customerName || t.customerCodeSys}</td>
                    <td>
                      <StatusBadge value={t.ticketPriority} />
                    </td>
                    <td>{t.agentName || t.agentCode || 'Chưa phân công'}</td>
                    <td className="mono">{t.ticketDeadline || '—'}</td>
                    <td>
                      <StatusBadge value={t.ticketStatus} />
                    </td>
                  </tr>
                ))}
            </tbody>
          </table>
        </div>
      </div>

      {selectedTicket && (
        <Modal
          title={`${selectedTicket.ticketID} — ${selectedTicket.ticketName}`}
          size="wide"
          onClose={() => setSelectedTicket(null)}
          footer={
            <>
              <button
                type="button"
                className="btn ghost"
                onClick={() =>
                  api
                    .exportTicketSlipPdf(selectedTicket.ticketID)
                    .catch((e) => setActionMsg({ ok: false, text: e.message }))
                }
              >
                In / Tải PDF Phiếu
              </button>
              <button
                type="button"
                className="btn ghost"
                onClick={() =>
                  nav(
                    `/customers?q=${encodeURIComponent(
                      selectedTicket.customerCode || selectedTicket.customerName || ''
                    )}`
                  )
                }
              >
                Hồ sơ Khách hàng
              </button>
              <button
                type="button"
                className="btn"
                onClick={() => nav(`/etickets?ticketId=${encodeURIComponent(selectedTicket.ticketID)}`)}
              >
                Mở xử lý chi tiết →
              </button>
            </>
          }
        >
          <Flash msg={actionMsg} onClose={() => setActionMsg(null)} />
          <WorkflowStepper steps={STEP_LABELS} currentIdx={stepIdxFor(selectedTicket.ticketStatus)} />
          <div className="dl">
            <div className="dl-item">
              <span className="k">Khách hàng</span>
              <span className="v">{selectedTicket.customerName || selectedTicket.customerCodeSys}</span>
            </div>
            <div className="dl-item">
              <span className="k">Chuyên viên</span>
              <span className="v">{selectedTicket.agentName || selectedTicket.agentCode || 'Chưa phân công'}</span>
            </div>
            <div className="dl-item">
              <span className="k">Ưu tiên</span>
              <span className="v">
                <StatusBadge value={selectedTicket.ticketPriority} />
              </span>
            </div>
            <div className="dl-item">
              <span className="k">Trạng thái</span>
              <span className="v">
                <StatusBadge value={selectedTicket.ticketStatus} />
              </span>
            </div>
            <div className="dl-item">
              <span className="k">Hạn SLA</span>
              <span className="v mono">{selectedTicket.ticketDeadline || '—'}</span>
            </div>
          </div>
          <div className="row" style={{ marginTop: 8 }}>
            <button
              type="button"
              className="btn ghost sm"
              onClick={() => quickUpdateStatus(selectedTicket.ticketID, 'PROCESSING')}
            >
              Tiếp nhận xử lý
            </button>
            <button
              type="button"
              className="btn success sm"
              onClick={() => quickUpdateStatus(selectedTicket.ticketID, 'SOLVED')}
            >
              Đánh dấu Đã giải quyết
            </button>
          </div>
        </Modal>
      )}
    </div>
  )
}
