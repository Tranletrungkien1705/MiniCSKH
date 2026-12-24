// Overview of customer care: the sky holds the words, the call floor (scene/callfloor.js) is the horizon. Every block loads and fails on its own.
import React, { useCallback, useEffect, useMemo, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api, fmtNum } from '../api'
import { StatusBadge } from '../components/UiKit'
import { VinaWorkflowMap } from '../vinacore-ui/index.js'
import { useVinaPageExport } from '../vinacore-ui/components/VinaPageExportContext'
import { VinaScene } from '../scene/VinaScene.jsx'

const SOURCES = {
  tickets: () => api.etickets({}),
  et: () => api.eticketSummary(),
  callStats: () => api.callStats(),
  csat: () => api.csat(),
  conv: () => api.conversations({}),
  customers: () => api.customers({ page: 1, pageSize: 1 }),
}
const CHANNELS = { CALL: 'Điện thoại', EMAIL: 'Email', ZALO: 'Zalo', FACEBOOK: 'Facebook', CHAT: 'Chat', PORTAL: 'Cổng khách', SMS: 'SMS', DIRECT: 'Trực tiếp' }
const PRIORITY_RANK = { URGENT: 0, HIGH: 1, NORMAL: 2, LOW: 3 }
const NO_ONE = 'Chưa giao'
const up = (v) => String(v || '').toUpperCase()
const isOpen = (t) => !/^(SOLVED|CLOSED|CANCEL)/.test(up(t.ticketStatus))
const isLate = (t) => Boolean(t.flagOutOfDate) || up(t.slaWarningLevel) === 'BREACH_100'
const sum = (...v) => (v.some((x) => x != null) ? v.reduce((n, x) => n + (x ?? 0), 0) : undefined)
const dayKey = (d) => `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`
const tally = (list, key) => [...list.reduce((m, t) => m.set(key(t), (m.get(key(t)) || 0) + 1), new Map())].sort((a, b) => b[1] - a[1])

function Part({ ready, failed, height, onRetry, children }) {
  return (
    <>
      {failed && (
        <p className="cs-fail" role="alert">
          {ready ? 'Chưa cập nhật được, đang hiện số liệu cũ.' : 'Không tải được phần này.'}{' '}
          <button type="button" className="cs-link" onClick={onRetry}>Thử lại</button>
        </p>
      )}
      {ready ? children : !failed && <div className="cs-wait" style={{ height }} role="status" aria-label="Đang tải" />}
    </>
  )
}

export default function DashboardPage() {
  const nav = useNavigate()
  const [d, setD] = useState({})
  const [failed, setFailed] = useState({})
  const load = useCallback((key) => SOURCES[key]()
    .then((v) => { setD((o) => ({ ...o, [key]: v })); setFailed((f) => ({ ...f, [key]: false })) })
    .catch(() => setFailed((f) => ({ ...f, [key]: true }))), [])
  useEffect(() => {
    const all = () => Object.keys(SOURCES).forEach(load)
    all()
    window.addEventListener('vinacore:refresh', all)
    return () => window.removeEventListener('vinacore:refresh', all)
  }, [load])
  const part = (key) => ({ ready: d[key] != null, failed: failed[key], onRetry: () => load(key) })

  const tickets = d.tickets?.items
  const open = useMemo(() => (tickets || []).filter(isOpen), [tickets])
  const late = tickets && open.filter(isLate).length
  const wait = tickets && open.filter((t) => ['NEW', 'OPEN'].includes(up(t.ticketStatus))).length
  const onCustomer = tickets && open.filter((t) => /^(ONHOLD|PENDING)/.test(up(t.ticketStatus))).length

  const desks = useMemo(() => {
    const by = new Map()
    for (const t of open) {
      const label = t.agentName || t.agentCode || NO_ONE
      const x = by.get(label) || { label, code: t.agentCode, value: 0, late: 0 }
      x.value++
      if (isLate(t)) x.late++
      by.set(label, x)
    }
    return [...by.values()].sort((a, b) => b.value - a.value).slice(0, 7)
  }, [open])
  const items = useMemo(() => desks.map((x) => ({ label: x.label, note: `${x.value} đang mở${x.late ? `, ${x.late} quá hạn` : ''}` })), [desks])

  const days = useMemo(() => {
    const got = new Map(tally(tickets || [], (t) => String(t.createDTimeUTC || t.receptionDTimeUTC || '').slice(0, 10)))
    return Array.from({ length: 14 }, (_, i) => { const at = new Date(); at.setDate(at.getDate() - 13 + i); return { at, n: got.get(dayKey(at)) || 0 } })
  }, [tickets])
  const top = Math.max(1, ...days.map((x) => x.n))
  const channels = useMemo(() => tally(open, (t) => CHANNELS[up(t.receptionChannel)] || t.receptionChannel || 'Chưa ghi kênh').slice(0, 7), [open])
  const queue = useMemo(() => [...open].sort((a, b) => isLate(b) - isLate(a)
    || (PRIORITY_RANK[up(a.ticketPriority)] ?? 9) - (PRIORITY_RANK[up(b.ticketPriority)] ?? 9)
    || String(a.ticketDeadline || '9999').localeCompare(String(b.ticketDeadline || '9999'))).slice(0, 7), [open])

  const workflowSteps = useMemo(() => {
    return [
      {
        id: 'b1',
        stepNo: 1,
        phase: 'process',
        title: 'Tiếp nhận Đa kênh',
        subtitle: 'Tổng đài CTI, Zalo OA & Web Portal',
        role: 'Tổng đài',
        count: sum(d.callStats?.todayTotal, d.conv?.total),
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
        count: wait,
        status: wait > 0 ? 'warn' : 'ok',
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
        count: d.et?.processing,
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
        count: late,
        status: late > 0 ? 'danger' : 'ok',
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
        count: d.et && (d.et.solved ?? 0) + (d.et.byStatus?.CLOSED ?? 0),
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
        subtitle: d.csat?.responded ? `Điểm hài lòng ${d.csat.avgScore}/5` : 'Đo mức hài lòng sau khi đóng phiếu',
        role: 'CSKH',
        count: d.csat?.responded,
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
        count: d.customers?.total,
        status: 'ok',
        to: '/reports',
      },
    ]
  }, [d, wait, late])

  useVinaPageExport({
    screenKey: 'dashboard',
    title: 'Tổng quan CSKH',
    primaryAction: { label: 'Thêm mới', onClick: () => nav('/etickets?new=1') },
    onExportExcel: () => api.exportCskhXlsx(),
    onExportPdf: () => api.exportCskhPdf(),
  })

  return (
    <div className="cs" data-dash="chan-troi">
      <section className="cs-sky">
        <div className="cs-air">
          <div className="cs-lead">
            <Part {...part('tickets')} height={150}>
              <h1><strong>{fmtNum(open.length)}</strong> <span>yêu cầu đang mở</span></h1>
              {desks.length > 0 && <p>{desks[0].label === NO_ONE ? `${desks[0].value} yêu cầu chưa có người nhận.` : `${desks[0].label} đang giữ nhiều nhất, ${desks[0].value} yêu cầu.`}</p>}
            </Part>
          </div>
          {tickets && (
            <ul className="cs-todo" aria-label="Việc cần làm ngay">
              <li className={late ? 'late' : ''}><Link to="/etickets?sla=breached"><strong>{fmtNum(late)}</strong><span>quá hạn, xử lý trước</span></Link></li>
              <li><Link to="/etickets?status=OPEN"><strong>{fmtNum(wait)}</strong><span>mới vào, chờ tiếp nhận</span></Link></li>
              <li><Link to="/etickets"><strong>{fmtNum(onCustomer)}</strong><span>đang chờ phản hồi</span></Link></li>
            </ul>
          )}
        </div>
        <VinaScene
          className="cs-floor"
          load={() => import('../scene/callfloor.js')}
          data={desks}
          items={items}
          onPick={(i) => desks[i] && nav(desks[i].code ? `/etickets?agent=${encodeURIComponent(desks[i].code)}` : '/etickets?status=OPEN')}
          label="Bàn trực chăm sóc khách hàng, mỗi bàn một người phụ trách"
        />
        {tickets && !desks.length && <p className="cs-empty">Chưa có yêu cầu nào đang mở</p>}
      </section>

      <div className="cs-body">
        <div className="cs-pair">
          <section>
            <div className="cs-head"><h2>Yêu cầu mới trong 14 ngày</h2>{tickets && <span className="cs-note">{fmtNum(days.reduce((n, x) => n + x.n, 0))} yêu cầu</span>}</div>
            <Part {...part('tickets')} height={210}>
              <div className="cs-days">
                {days.map((x) => (
                  <button key={x.at.getTime()} type="button" className={x.n === top ? 'top' : ''} aria-label={`Ngày ${x.at.getDate()}/${x.at.getMonth() + 1}: ${x.n} yêu cầu`}>
                    <b style={{ bottom: `${(x.n / top) * 88}%` }}>{x.n}</b>
                    <i style={{ height: `${(x.n / top) * 88}%` }} />
                    <small>{x.at.getDate()}/{x.at.getMonth() + 1}</small>
                  </button>
                ))}
              </div>
            </Part>
          </section>
          <section>
            <div className="cs-head"><h2>Khách đang gọi qua đâu</h2></div>
            <Part {...part('tickets')} height={210}>
              {channels.length ? (
                <div className="cs-channel">
                  {channels.map(([name, n]) => <React.Fragment key={name}><span>{name}</span><i style={{ width: `${(n / channels[0][1]) * 100}%` }} /><b>{fmtNum(n)}</b></React.Fragment>)}
                </div>
              ) : <p className="cs-note">Chưa có yêu cầu nào đang mở.</p>}
            </Part>
          </section>
        </div>

        <div className="cs-pair">
          <section>
            <div className="cs-head"><h2>Cần trả lời trước</h2><Link className="cs-link" to="/etickets">Xem tất cả</Link></div>
            <Part {...part('tickets')} height={360}>
              {queue.length ? (
                <table className="cs-list">
                  <tbody>
                    {queue.map((t) => (
                      <tr key={t.ticketID}>
                        <td><Link to={`/etickets/${encodeURIComponent(t.ticketID)}`}>{t.ticketName || t.ticketID}</Link><small>{t.customerName || t.ticketID}</small></td>
                        <td>{t.agentName || NO_ONE}<small>{t.ticketDeadline ? `Hạn ${t.ticketDeadline.slice(8, 10)}/${t.ticketDeadline.slice(5, 7)} ${t.ticketDeadline.slice(11, 16)}` : 'Chưa đặt hạn'}</small></td>
                        <td>{isLate(t) ? <span className="badge danger">Quá hạn</span> : <StatusBadge value={t.ticketStatus} />}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              ) : <p className="cs-note">Không còn yêu cầu nào phải trả lời.</p>}
            </Part>
          </section>
          <section className="cs-voice">
            <h2>Hôm nay ở tổng đài</h2>
            <Part {...part('callStats')} height={130}>
              {d.callStats?.todayTotal ? <p><strong>{fmtNum(d.callStats.todayTotal)}</strong>cuộc gọi, {fmtNum(d.callStats.missed)} cuộc nhỡ</p> : <p className="cs-note">Chưa có cuộc gọi nào hôm nay.</p>}
            </Part>
            <Part {...part('csat')} height={80}>
              {d.csat?.responded ? <p><strong>{d.csat.avgScore}/5</strong>điểm hài lòng từ {fmtNum(d.csat.responded)} khách đã trả lời</p> : <p className="cs-note">Chưa có khách nào trả lời khảo sát.</p>}
            </Part>
            <Part {...part('customers')} height={80}>
              <p><strong>{fmtNum(d.customers?.total)}</strong>khách hàng trong hồ sơ</p>
            </Part>
          </section>
        </div>

      <VinaWorkflowMap
          title="Luồng Nghiệp vụ CSKH & SLA"
          subtitle="Tiếp nhận đa kênh → Phân bổ Agent → Xử lý → Giám sát SLA → Đóng phiếu → Khảo sát CSAT → Khách hàng 360°."
          steps={workflowSteps}
          activeStepId={late > 0 ? 'b4' : wait > 0 ? 'b2' : 'b1'}
          onSelectStep={(step) => {
            const target = step?.route || step?.to
            if (target) nav(target)
          }}
          defaultCollapsed={true}
          compact={true}
        />
      </div>
    </div>
  )
}
