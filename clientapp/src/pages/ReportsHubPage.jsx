/**
 * ReportsHubPage.jsx — Trung tâm Báo cáo Điều hành BI & Phân tích KPI/SLA/CSAT/NPS CSKH.
 * Truy vấn dữ liệu sống từ backend, hiển thị KPI Cards, biểu đồ SVG cho toàn bộ 35 báo cáo,
 * bảng tiếng Việt phân trang 15/25/50, xuất Excel (.xlsx) / PDF (.pdf), và Tra cứu Mã lỗi CSKH.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { api, downloadCsv, exportRowsToCsv, fmtNum } from '../api'
import { REPORTS_CATALOG } from '../data/reportsCatalog'
import { EnterpriseBarChart, EnterpriseDonutChart, Icon } from '../components/EnterprisePrimitives'
import { Flash, Modal, Pager, StatusBadge, clickableRowProps, getPropCI } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui/components/VinaPageExportContext'
import { useVinaI18n } from '../vinacore-ui/i18n/VinaI18nProvider'

const DONUT_PALETTE = ['#00703c', '#0284c7', '#d97706', '#dc2626', '#7c3aed', '#0f766e', '#64748b']

function aggregateBarSeries(rows, chart) {
  if (!rows?.length || !chart?.labelKey) return []
  const map = new Map()
  for (const r of rows) {
    const rawLbl = getPropCI(r, chart.labelKey)
    const lbl = rawLbl !== undefined && rawLbl !== null && String(rawLbl).trim() !== '' ? String(rawLbl).trim() : 'Khác'
    const add = chart.valueKey === '_count' || !chart.valueKey
      ? 1
      : (Number(getPropCI(r, chart.valueKey)) || 0)
    map.set(lbl, (map.get(lbl) || 0) + add)
  }
  return Array.from(map.entries())
    .sort((a, b) => b[1] - a[1])
    .slice(0, 8)
    .map(([label, value], i) => ({
      label,
      value: Number.isInteger(value) ? value : Math.round(value * 100) / 100,
      color: i === 0 ? '#00703c' : i === 1 ? '#0f766e' : '#14b8a6'
    }))
}

function aggregateDonutSeries(rows, chart) {
  if (!rows?.length || !chart?.donutGroupKey) return []
  const map = new Map()
  for (const r of rows) {
    const rawGrp = getPropCI(r, chart.donutGroupKey)
    const grp = rawGrp !== undefined && rawGrp !== null && String(rawGrp).trim() !== '' ? String(rawGrp).trim() : 'Khác'
    const add = chart.donutValueKey === '_count' || !chart.donutValueKey
      ? 1
      : (Number(getPropCI(r, chart.donutValueKey)) || 0)
    map.set(grp, (map.get(grp) || 0) + add)
  }
  return Array.from(map.entries())
    .sort((a, b) => b[1] - a[1])
    .slice(0, 7)
    .map(([label, value], idx) => ({
      label,
      value: Number.isInteger(value) ? value : Math.round(value * 100) / 100,
      color: DONUT_PALETTE[idx % DONUT_PALETTE.length]
    }))
}

/** Trung tâm Báo cáo phân tích BI & KPI/SLA CSKH */
export default function ReportsHubPage() {
  const { t } = useVinaI18n()
  const nav = useNavigate()
  const [sp] = useSearchParams()
  const [selectedId, setSelectedId] = useState(sp.get('id') || 'kpi-sla')
  const [search, setSearch] = useState('')
  const [bi, setBi] = useState(null)
  const [biTab, setBiTab] = useState('agents')
  const [rows, setRows] = useState([])
  const [filters, setFilters] = useState({ fromDate: '', toDate: '', departmentCode: '', agentCode: '' })
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [loading, setLoading] = useState(false)
  const [err, setErr] = useState('')
  const [okMsg, setOkMsg] = useState('')
  const [detailRow, setDetailRow] = useState(null)
  const [showErrModal, setShowErrModal] = useState(false)

  useEffect(() => {
    const qId = sp.get('id')
    if (qId) setSelectedId(qId)
  }, [sp])

  const groupedReports = useMemo(() => {
    const q = search.trim().toLowerCase()
    const filtered = !q
      ? REPORTS_CATALOG
      : REPORTS_CATALOG.filter(r =>
          `${r.title} ${r.code} ${r.category || ''} ${r.description || ''} ${r.path}`.toLowerCase().includes(q)
        )
    const groups = new Map()
    for (const r of filtered) {
      const cat = r.category || 'Báo cáo khác'
      if (!groups.has(cat)) groups.set(cat, [])
      groups.get(cat).push(r)
    }
    return Array.from(groups.entries())
  }, [search])

  const activeRpt = useMemo(() => REPORTS_CATALOG.find(r => r.id === selectedId) || null, [selectedId])

  const runReport = async (id = selectedId, f = filters) => {
    setLoading(true); setErr(''); setPage(1)
    try {
      if (id === 'kpi-sla') {
        const res = await api.reportBiOverview(f)
        setBi(res)
        setRows([])
      } else {
        const rpt = REPORTS_CATALOG.find(x => x.id === id)
        if (!rpt) return
        const res = await api.list(rpt.path, { ...f, page: 1, pageSize: 500 })
        setRows(res.items || [])
        setBi(null)
      }
    } catch (e) { setErr(e.message) }
    finally { setLoading(false) }
  }

  useEffect(() => {
    const initF = selectedId === 'kpi-sla' ? { fromDate: '', toDate: '', departmentCode: '', agentCode: '' } : {}
    setFilters(initF)
    runReport(selectedId, initF)
  }, [selectedId])

  const evaluateSlaNow = async () => {
    try {
      const r = await api.slaEvaluate()
      setOkMsg(`Đã quét ${r.scannedCount} phiếu mở: ${r.warn75Count} cảnh báo 75%, ${r.escalated90Count} leo thang 90%, ${r.breached100Count} vi phạm 100%, ${r.pausedCount} đang tạm dừng.`)
      await runReport('kpi-sla', filters)
    } catch (e) { setErr(e.message) }
  }

  // Cột bảng có cấu trúc tiếng Việt từ activeRpt.columns (chặn cột JSON thô)
  const tableCols = useMemo(() => {
    if (activeRpt?.columns?.length > 0) {
      return activeRpt.columns.filter(c => !String(c.key).toLowerCase().includes('json'))
    }
    if (rows.length === 0) return []
    return Object.keys(rows[0])
      .filter(k => (rows[0][k] === null || typeof rows[0][k] !== 'object') && !k.toLowerCase().includes('json') && k !== 'orgId')
      .map(k => ({ key: k, header: k, type: typeof rows[0][k] === 'number' ? 'number' : 'text', width: 20 }))
  }, [activeRpt, rows])

  const colHeaderMap = useMemo(() => {
    const m = {}
    tableCols.forEach(c => { m[c.key.toLowerCase()] = c.header })
    return m
  }, [tableCols])

  const activeBiList = useMemo(() => {
    if (!bi) return []
    if (biTab === 'agents') return bi.agentPerformance || []
    if (biTab === 'sla') return bi.riskTickets || []
    if (biTab === 'surveys') return bi.recentSurveys || []
    return bi.departmentPerformance || []
  }, [bi, biTab])

  const pagedBiRows = useMemo(() => {
    const start = (page - 1) * pageSize
    return activeBiList.slice(start, start + pageSize)
  }, [activeBiList, page, pageSize])

  const pagedRptRows = useMemo(() => {
    const start = (page - 1) * pageSize
    return rows.slice(start, start + pageSize)
  }, [rows, page, pageSize])

  const slaDonut = useMemo(() => {
    const s = bi?.slaBreakdown
    if (!s) return []
    return [
      { label: 'Trong hạn chuẩn', value: s.normal, color: '#059669' },
      { label: 'Cảnh báo ≥75%', value: s.warn75, color: '#d97706' },
      { label: 'Leo thang ≥90%', value: s.escalated90, color: '#ea580c' },
      { label: 'Vi phạm 100%', value: s.breached100, color: '#dc2626' },
      { label: 'Tạm dừng ONHOLD', value: s.paused, color: '#0284c7' },
    ]
  }, [bi])

  const agentBarData = useMemo(() => {
    return (bi?.agentPerformance || []).slice(0, 8).map((a, i) => ({
      label: a.agentName || a.agentCode,
      value: a.totalTickets,
      color: i === 0 ? '#0f766e' : '#14b8a6'
    }))
  }, [bi])

  const npsDonut = useMemo(() => {
    const sv = bi?.surveySummary
    if (!sv) return []
    return [
      { label: t('nps.promoter', 'Hài lòng (9–10)'), value: sv.promoters, color: '#059669' },
      { label: t('nps.passive', 'Trung lập (7–8)'), value: sv.passives, color: '#d97706' },
      { label: t('nps.detractor', 'Chưa hài lòng (0–6)'), value: sv.detractors, color: '#dc2626' },
    ]
  }, [bi, t])

  // Biểu đồ & KPI động cho mọi báo cáo trong danh mục 34 báo cáo
  const rptBarData = useMemo(() => aggregateBarSeries(rows, activeRpt?.chart), [rows, activeRpt])
  const rptDonutData = useMemo(() => aggregateDonutSeries(rows, activeRpt?.chart), [rows, activeRpt])
  const rptMetricSummary = useMemo(() => {
    if (!activeRpt?.chart) return { label: 'Chỉ số chính', total: 0, avg: 0 }
    const vk = activeRpt.chart.valueKey
    if (!vk || vk === '_count') return { label: 'Tổng lượt ghi nhận', total: rows.length, avg: rows.length }
    const colDef = tableCols.find(c => c.key.toLowerCase() === vk.toLowerCase())
    const nums = rows.map(r => Number(getPropCI(r, vk)) || 0)
    const sum = nums.reduce((a, b) => a + b, 0)
    const avg = nums.length ? Math.round((sum / nums.length) * 100) / 100 : 0
    return {
      label: colDef?.header || vk,
      total: Number.isInteger(sum) ? sum : Math.round(sum * 100) / 100,
      avg
    }
  }, [rows, activeRpt, tableCols])

  const biExportSpec = useMemo(() => {
    if (biTab === 'agents') {
      return {
        title: 'BÁO CÁO BI · HIỆU SUẤT CHUYÊN VIÊN CSKH',
        filePrefix: 'bi-hieu-suat-chuyen-vien',
        sheetName: 'HieuSuatAgent',
        columns: [
          { header: 'Mã Agent', key: 'agentCode', width: 18 },
          { header: 'Chuyên viên', key: 'agentName', width: 26 },
          { header: 'Tổng phiếu', key: 'totalTickets', width: 12 },
          { header: 'Đã xử lý', key: 'solvedOrClosed', width: 12 },
          { header: 'Quá hạn', key: 'overdueCount', width: 12 },
          { header: 'Đạt SLA (%)', key: 'slaComplianceRate', width: 14 },
          { header: 'PH đầu TB (p)', key: 'avgFirstResMinutes', width: 14 },
          { header: 'CSAT TB', key: 'avgCsat', width: 12 },
          { header: 'Leo thang', key: 'escalatedCount', width: 12 }
        ]
      }
    }
    if (biTab === 'sla') {
      return {
        title: 'BÁO CÁO BI · CẢNH BÁO & VI PHẠM SLA',
        filePrefix: 'bi-canh-bao-sla',
        sheetName: 'CanhBaoSLA',
        columns: [
          { header: 'Mã phiếu', key: 'ticketID', width: 18 },
          { header: 'Tiêu đề', key: 'ticketName', width: 34 },
          { header: 'Khách hàng', key: 'customerName', width: 24 },
          { header: 'Phụ trách', key: 'agentName', width: 20 },
          { header: 'Trạng thái', key: 'ticketStatus', width: 14 },
          { header: 'Cảnh báo SLA', key: 'slaWarningLevel', width: 16 },
          { header: 'Pause (p)', key: 'slaPausedMinutes', width: 12 },
          { header: 'Thực tế (p)', key: 'processTime', width: 12 }
        ]
      }
    }
    if (biTab === 'surveys') {
      return {
        title: 'BÁO CÁO BI · KHẢO SÁT CSAT & NPS',
        filePrefix: 'bi-khao-sat-csat-nps',
        sheetName: 'KhaoSatCSAT',
        columns: [
          { header: 'Token', key: 'token', width: 18 },
          { header: 'Mã Ticket', key: 'ticketID', width: 16 },
          { header: 'Khách hàng', key: 'customerName', width: 24 },
          { header: 'Chuyên viên', key: 'agentName', width: 22 },
          { header: 'CSAT', key: 'csatScore', width: 10 },
          { header: 'NPS', key: 'npsScore', width: 10 },
          { header: 'Nhận xét', key: 'comment', width: 30 },
          { header: 'Trạng thái', key: 'status', width: 14 }
        ]
      }
    }
    return {
      title: 'BÁO CÁO BI · HIỆU SUẤT THEO PHÒNG BAN',
      filePrefix: 'bi-theo-phong-ban',
      sheetName: 'TheoPhongBan',
      columns: [
        { header: 'Mã Phòng ban', key: 'departmentCode', width: 16 },
        { header: 'Tên Phòng ban', key: 'departmentName', width: 28 },
        { header: 'Tổng phiếu', key: 'totalTickets', width: 14 },
        { header: 'Đã xử lý', key: 'solvedOrClosed', width: 14 },
        { header: 'Quá hạn', key: 'overdueCount', width: 14 },
        { header: 'Đạt SLA (%)', key: 'slaComplianceRate', width: 16 }
      ]
    }
  }, [biTab])

  const exportActiveXlsx = async () => {
    try {
      if (selectedId === 'kpi-sla') {
        if (activeBiList.length > 0) {
          await api.exportTableXlsx({
            title: biExportSpec.title,
            subtitle: `Dữ liệu BI trực tiếp · ${activeBiList.length} bản ghi`,
            sheetName: biExportSpec.sheetName,
            fileName: `${biExportSpec.filePrefix}.xlsx`,
            columns: biExportSpec.columns,
            rows: activeBiList
          })
          return
        }
        await api.exportCskhXlsx()
        return
      }
      if (rows.length > 0 && tableCols.length > 0) {
        await api.exportTableXlsx({
          title: activeRpt?.title || selectedId,
          subtitle: activeRpt?.description || `Mã báo cáo: ${activeRpt?.code || selectedId}`,
          sheetName: activeRpt?.code || selectedId,
          fileName: `${selectedId}.xlsx`,
          columns: tableCols.map(c => ({ header: c.header, key: c.key, width: c.width || 20 })),
          rows
        })
      } else {
        await api.exportCatalogReportXlsx(selectedId)
      }
    } catch (e) { setErr(e.message); throw e }
  }

  const exportActivePdf = async () => {
    try {
      if (selectedId === 'kpi-sla') {
        if (activeBiList.length > 0) {
          await api.exportTablePdf({
            title: biExportSpec.title,
            subtitle: `Dữ liệu BI trực tiếp · ${activeBiList.length} dòng`,
            fileName: `${biExportSpec.filePrefix}.pdf`,
            columns: biExportSpec.columns.slice(0, 9),
            rows: activeBiList,
            orientation: 'landscape'
          })
          return
        }
        await api.exportCskhPdf()
        return
      }
      if (rows.length > 0 && tableCols.length > 0) {
        await api.exportTablePdf({
          title: activeRpt?.title || selectedId,
          subtitle: `Mã báo cáo: ${activeRpt?.code || selectedId} · ${rows.length} dòng dữ liệu`,
          fileName: `${selectedId}.pdf`,
          columns: tableCols.slice(0, 11).map(c => ({ header: c.header, key: c.key, width: c.width || 16 })),
          rows,
          orientation: 'landscape'
        })
      } else {
        await api.exportCatalogReportPdf(selectedId)
      }
    } catch (e) { setErr(e.message); throw e }
  }

  useVinaPageExport({
    label: selectedId === 'kpi-sla' ? biExportSpec.title : (activeRpt?.title || selectedId),
    onExcel: exportActiveXlsx,
    onPdf: exportActivePdf
  }, [selectedId, biTab, activeBiList, rows, tableCols, activeRpt, biExportSpec])

  return (
    <div style={{ display: 'grid', gridTemplateColumns: '295px 1fr', gap: 16 }}>
      <div className="card" style={{ padding: 12, maxHeight: 'calc(100vh - 95px)', display: 'flex', flexDirection: 'column' }}>
        <div className="row" style={{ justifyContent: 'space-between', marginBottom: 8 }}>
          <h3 className="card-title" style={{ margin: 0 }}>Danh mục Báo cáo ({REPORTS_CATALOG.length + 1})</h3>
        </div>
        <input
          placeholder="Lọc tên, mã hoặc nhóm báo cáo..."
          value={search}
          onChange={e => setSearch(e.target.value)}
          style={{ marginBottom: 8 }}
        />
        <div style={{ overflowY: 'auto', flex: 1, paddingRight: 2 }}>
          <button
            type="button"
            className={`btn sm ${selectedId === 'kpi-sla' ? '' : 'gray'}`}
            style={{ width: '100%', justifyContent: 'flex-start', marginBottom: 8 }}
            onClick={() => setSelectedId('kpi-sla')}
          >
            Trung tâm BI · KPI / SLA / NPS
          </button>

          {groupedReports.map(([category, list]) => (
            <div key={category} style={{ marginBottom: 8 }}>
              <div className="cskh-subgroup-label" style={{ padding: '6px 6px 4px' }}>{category} ({list.length})</div>
              {list.map(r => (
                <button
                  key={r.id}
                  type="button"
                  className={`btn sm ${selectedId === r.id ? '' : 'gray'}`}
                  style={{ width: '100%', justifyContent: 'flex-start', marginBottom: 4, textAlign: 'left', overflow: 'hidden', textOverflow: 'ellipsis' }}
                  onClick={() => setSelectedId(r.id)}
                  title={`${r.code} — ${r.title}`}
                >
                  {r.title}
                </button>
              ))}
            </div>
          ))}
        </div>
      </div>

      <div className="card" style={{ minWidth: 0 }}>
        <div className="card-header">
          <div style={{ minWidth: 0, flex: '1 1 320px' }}>
            <h2 className="card-title">{selectedId === 'kpi-sla' ? 'Trung tâm Phân tích BI · KPI / SLA / CSAT & NPS' : activeRpt?.title}</h2>
            <div className="muted" style={{ fontSize: 12.5 }}>
              {selectedId === 'kpi-sla'
                ? 'Tính toán trực tiếp thời gian thực từ dữ liệu eTicket, SLA Ledger, Khảo sát CSAT/NPS & Tổng đài'
                : `${activeRpt?.category || ''} · Mã: ${activeRpt?.code || selectedId} · ${rows.length} bản ghi${activeRpt?.description ? ' · ' + activeRpt.description : ''}`}
            </div>
          </div>
          <div className="row">
            <button type="button" className="btn ghost sm" onClick={() => setShowErrModal(true)}>
              <Icon name="shield" size={14} /> Tra cứu Mã lỗi CSKH
            </button>
            {selectedId === 'kpi-sla' && (
              <button type="button" className="btn ghost sm" onClick={evaluateSlaNow}>Quét SLA ngay</button>
            )}
            {selectedId === 'kpi-sla' ? (
              <button type="button" className="btn ghost sm" onClick={() => downloadCsv('/reports/export-csv', { scope: 'eticket', ...filters })}>Xuất CSV</button>
            ) : (
              <button type="button" className="btn ghost sm" disabled={rows.length === 0} onClick={() => exportRowsToCsv(`${selectedId}.csv`, rows)}>Xuất CSV</button>
            )}
            <button type="button" className="btn sm" onClick={() => runReport(selectedId, filters)}>Tải báo cáo</button>
          </div>
        </div>

        <Flash msg={okMsg ? { ok: true, text: okMsg } : null} onClose={() => setOkMsg('')} />
        <Flash msg={err ? { ok: false, text: err } : null} onClose={() => setErr('')} />

        {selectedId === 'kpi-sla' && (
          <div className="filter-bar">
            <div className="f-item"><label>Từ ngày</label><input type="date" value={filters.fromDate || ''} onChange={e => setFilters({ ...filters, fromDate: e.target.value })} /></div>
            <div className="f-item"><label>Đến ngày</label><input type="date" value={filters.toDate || ''} onChange={e => setFilters({ ...filters, toDate: e.target.value })} /></div>
            <div className="f-item"><label>Phòng ban</label><input placeholder="CSKH / TECH" value={filters.departmentCode || ''} onChange={e => setFilters({ ...filters, departmentCode: e.target.value })} /></div>
            <div className="f-item"><label>Chuyên viên</label><input placeholder="ha@cskh.vn" value={filters.agentCode || ''} onChange={e => setFilters({ ...filters, agentCode: e.target.value })} /></div>
            <button type="button" className="btn sm" onClick={() => runReport('kpi-sla', filters)}>Áp dụng lọc</button>
          </div>
        )}

        {activeRpt?.filters?.length > 0 && (
          <div className="filter-bar">
            {activeRpt.filters.map(fl => (
              <div className="f-item" key={fl.name}>
                <label>{fl.label}</label>
                <input
                  type={fl.type === 'number' ? 'number' : 'text'}
                  value={filters[fl.name] || ''}
                  onChange={e => setFilters({ ...filters, [fl.name]: e.target.value })}
                  onKeyDown={e => e.key === 'Enter' && runReport(selectedId, filters)}
                />
              </div>
            ))}
            <button type="button" className="btn sm" onClick={() => runReport(selectedId, filters)}>Lọc</button>
            <button type="button" className="btn gray sm" onClick={() => { setFilters({}); runReport(selectedId, {}) }}>Đặt lại</button>
          </div>
        )}

        {loading && <div className="muted center" style={{ padding: 28 }}>Đang tổng hợp số liệu phân tích BI...</div>}

        {!loading && bi && (
          <div>
            <div className="kpi-grid">
              <div className="kpi">
                <div className="kpi-top"><span className="kpi-label">Tổng phiếu eTicket</span><span className="kpi-icon"><Icon name="ticket" size={16} /></span></div>
                <div className="kpi-val">{fmtNum(bi.ticketKpis.totalTickets)}</div>
                <div className="kpi-sub"><span>Mở {bi.ticketKpis.openTickets} · Xong {bi.ticketKpis.solvedTickets + bi.ticketKpis.closedTickets}</span></div>
              </div>
              <div className="kpi">
                <div className="kpi-top"><span className="kpi-label">Tỷ lệ đạt SLA (%)</span><span className="kpi-icon"><Icon name="shield" size={16} /></span></div>
                <div className="kpi-val" style={{ color: bi.ticketKpis.slaComplianceRate >= 85 ? 'var(--ok)' : 'var(--err)' }}>{bi.ticketKpis.slaComplianceRate}%</div>
                <div className="kpi-sub"><span>Vi phạm: {bi.ticketKpis.slaBreachedTickets} · Quá hạn: {bi.ticketKpis.overdueTickets}</span></div>
              </div>
              <div className="kpi">
                <div className="kpi-top"><span className="kpi-label">Thời gian PH đầu / Xử lý TB</span><span className="kpi-icon"><Icon name="chart" size={16} /></span></div>
                <div className="kpi-val">{bi.ticketKpis.avgFirstResMinutes}p</div>
                <div className="kpi-sub"><span>TB giải quyết: {bi.ticketKpis.avgProcessMinutes} phút</span></div>
              </div>
              <div className="kpi">
                <div className="kpi-top"><span className="kpi-label">FCR &amp; Mở lại (Reopen)</span><span className="kpi-icon"><Icon name="wrench" size={16} /></span></div>
                <div className="kpi-val">{bi.ticketKpis.fcrRate}%</div>
                <div className="kpi-sub"><span>Tỷ lệ mở lại: {bi.ticketKpis.reopenRate}%</span></div>
              </div>
              <div className="kpi">
                <div className="kpi-top"><span className="kpi-label">CSAT TB &amp; Chỉ số NPS</span><span className="kpi-icon"><Icon name="megaphone" size={16} /></span></div>
                <div className="kpi-val" style={{ color: 'var(--brand)' }}>{bi.surveySummary.avgCsat}/5 ★</div>
                <div className="kpi-sub"><span>NPS: {bi.surveySummary.npsScore} · Phản hồi: {bi.surveySummary.responseRate}%</span></div>
              </div>
              <div className="kpi">
                <div className="kpi-top"><span className="kpi-label">Cứu hộ khách chưa hài lòng</span><span className="kpi-icon"><Icon name="phone" size={16} /></span></div>
                <div className="kpi-val">{bi.surveySummary.detractorRecoveryCount}</div>
                <div className="kpi-sub"><span>Chưa hài lòng: {bi.surveySummary.detractors} · Cuộc gọi: {bi.callsToday}</span></div>
              </div>
            </div>

            <div className="charts-grid" style={{ gridTemplateColumns: '1.3fr 1fr 1fr' }}>
              <div className="card" style={{ marginBottom: 0 }}>
                <h3 className="card-title" style={{ marginBottom: 10 }}>Khối lượng xử lý theo Chuyên viên</h3>
                {agentBarData.length === 0 ? <div className="muted center">Chưa có dữ liệu</div> : <EnterpriseBarChart data={agentBarData} height={200} />}
              </div>
              <div className="card" style={{ marginBottom: 0 }}>
                <h3 className="card-title" style={{ marginBottom: 10 }}>Trạng thái &amp; Cảnh báo SLA</h3>
                <EnterpriseDonutChart slices={slaDonut} centerLabel="eTicket SLA" />
              </div>
              <div className="card" style={{ marginBottom: 0 }}>
                <h3 className="card-title" style={{ marginBottom: 10 }}>Phân bổ Chỉ số NPS</h3>
                <EnterpriseDonutChart slices={npsDonut} centerLabel="NPS" />
              </div>
            </div>

            <div className="tabs" style={{ marginTop: 18 }}>
              <button type="button" className={`tab-btn ${biTab === 'agents' ? 'active' : ''}`} onClick={() => { setBiTab('agents'); setPage(1) }}>Hiệu suất Chuyên viên ({bi.agentPerformance.length})</button>
              <button type="button" className={`tab-btn ${biTab === 'sla' ? 'active' : ''}`} onClick={() => { setBiTab('sla'); setPage(1) }}>Cảnh báo &amp; Vi phạm SLA ({bi.riskTickets.length})</button>
              <button type="button" className={`tab-btn ${biTab === 'surveys' ? 'active' : ''}`} onClick={() => { setBiTab('surveys'); setPage(1) }}>Khảo sát CSAT / NPS ({bi.recentSurveys.length})</button>
              <button type="button" className={`tab-btn ${biTab === 'depts' ? 'active' : ''}`} onClick={() => { setBiTab('depts'); setPage(1) }}>Theo Phòng ban ({bi.departmentPerformance.length})</button>
            </div>

            <div className="table-wrap">
              {biTab === 'agents' && (
                <table>
                  <thead><tr><th>Mã Agent</th><th>Chuyên viên</th><th>Tổng phiếu</th><th>Đã xử lý</th><th>Quá hạn</th><th>Đạt SLA</th><th>PH đầu TB</th><th>CSAT TB</th><th>Leo thang</th></tr></thead>
                  <tbody>
                    {pagedBiRows.length === 0 && <tr><td colSpan={9} className="muted center">Không có dữ liệu.</td></tr>}
                    {pagedBiRows.map(a => (
                      <tr key={a.agentCode} {...clickableRowProps(() => setDetailRow(a), 'Xem chi tiết chuyên viên')}>
                        <td className="mono">{a.agentCode}</td>
                        <td><b>{a.agentName}</b></td>
                        <td>{a.totalTickets}</td>
                        <td>{a.solvedOrClosed}</td>
                        <td style={{ color: a.overdueCount > 0 ? 'var(--err)' : undefined }}>{a.overdueCount}</td>
                        <td><b>{a.slaComplianceRate}%</b></td>
                        <td>{a.avgFirstResMinutes}p</td>
                        <td>{a.avgCsat > 0 ? `${a.avgCsat}★` : '—'}</td>
                        <td>{a.escalatedCount}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
              {biTab === 'sla' && (
                <table>
                  <thead><tr><th>Mã phiếu</th><th>Tiêu đề</th><th>Khách hàng</th><th>Phụ trách</th><th>Trạng thái</th><th>Cảnh báo SLA</th><th>Pause (p)</th><th>Thực tế / Cam kết</th></tr></thead>
                  <tbody>
                    {pagedBiRows.length === 0 && <tr><td colSpan={8} className="muted center">Không có phiếu rủi ro SLA.</td></tr>}
                    {pagedBiRows.map(t => (
                      <tr key={t.ticketID} {...clickableRowProps(() => nav(`/etickets?ticketId=${encodeURIComponent(t.ticketID)}`), `Mở phiếu ${t.ticketID}`)}>
                        <td className="mono"><b>{t.ticketID}</b></td>
                        <td>{t.ticketName}</td>
                        <td>{t.customerName}</td>
                        <td>{t.agentName}</td>
                        <td><StatusBadge value={t.ticketStatus} /></td>
                        <td><StatusBadge value={t.slaWarningLevel} /></td>
                        <td>{t.slaPausedMinutes}</td>
                        <td className="mono">{t.processTime}p / {t.resolutionTime || '—'}p</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
              {biTab === 'surveys' && (
                <table>
                  <thead><tr><th>Token</th><th>Ticket</th><th>Khách hàng</th><th>Chuyên viên</th><th>CSAT</th><th>NPS</th><th>Nhận xét</th><th>Trạng thái</th><th>Cứu hộ</th></tr></thead>
                  <tbody>
                    {pagedBiRows.length === 0 && <tr><td colSpan={9} className="muted center">Chưa có khảo sát.</td></tr>}
                    {pagedBiRows.map(s => (
                      <tr key={s.token} {...clickableRowProps(() => setDetailRow(s), 'Xem chi tiết khảo sát')}>
                        <td className="mono"><a href={`/survey/${s.token}`} target="_blank" rel="noreferrer">{s.token}</a></td>
                        <td className="mono">{s.ticketID}</td>
                        <td>{s.customerName || '—'}</td>
                        <td>{s.agentName || '—'}</td>
                        <td>{s.csatScore > 0 ? <b>{s.csatScore}★</b> : '—'}</td>
                        <td>{s.npsScore >= 0 ? <b>{s.npsScore}/10</b> : '—'}</td>
                        <td>{s.comment || '—'}</td>
                        <td><StatusBadge value={s.status} /></td>
                        <td className="mono">{s.recoveryTicketID ? <span className="badge danger">{s.recoveryTicketID}</span> : '—'}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
              {biTab === 'depts' && (
                <table>
                  <thead><tr><th>Mã Phòng ban</th><th>Tên Phòng ban</th><th>Tổng phiếu</th><th>Đã xử lý</th><th>Quá hạn</th><th>Tỷ lệ đạt SLA</th></tr></thead>
                  <tbody>
                    {pagedBiRows.length === 0 && <tr><td colSpan={6} className="muted center">Không có dữ liệu.</td></tr>}
                    {pagedBiRows.map(d => (
                      <tr key={d.departmentCode} {...clickableRowProps(() => setDetailRow(d), 'Xem chi tiết phòng ban')}>
                        <td className="mono">{d.departmentCode}</td>
                        <td><b>{d.departmentName}</b></td>
                        <td>{d.totalTickets}</td>
                        <td>{d.solvedOrClosed}</td>
                        <td>{d.overdueCount}</td>
                        <td><b>{d.slaComplianceRate}%</b></td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </div>
            <Pager
              page={page}
              pageSize={pageSize}
              total={activeBiList.length}
              onPage={setPage}
              onPageSize={ps => { setPageSize(ps); setPage(1) }}
            />
          </div>
        )}

        {!loading && !bi && (
          <>
            {rows.length > 0 && (
              <>
                <div className="kpi-grid">
                  <div className="kpi">
                    <div className="kpi-top"><span className="kpi-label">Tổng bản ghi báo cáo</span><span className="kpi-icon"><Icon name="chart" size={16} /></span></div>
                    <div className="kpi-val">{fmtNum(rows.length)}</div>
                    <div className="kpi-sub"><span>{activeRpt?.code || selectedId}</span></div>
                  </div>
                  <div className="kpi">
                    <div className="kpi-top"><span className="kpi-label">{rptMetricSummary.label}</span><span className="kpi-icon"><Icon name="layers" size={16} /></span></div>
                    <div className="kpi-val">{fmtNum(rptMetricSummary.total)}</div>
                    <div className="kpi-sub"><span>Trung bình: {fmtNum(rptMetricSummary.avg)} / dòng</span></div>
                  </div>
                  <div className="kpi">
                    <div className="kpi-top"><span className="kpi-label">Nhóm dẫn đầu</span><span className="kpi-icon"><Icon name="users" size={16} /></span></div>
                    <div className="kpi-val" style={{ fontSize: 16, lineHeight: 1.3 }}>{rptBarData[0]?.label || '—'}</div>
                    <div className="kpi-sub"><span>Giá trị: {fmtNum(rptBarData[0]?.value ?? 0)}</span></div>
                  </div>
                  <div className="kpi">
                    <div className="kpi-top"><span className="kpi-label">Số nhóm phân bổ</span><span className="kpi-icon"><Icon name="shield" size={16} /></span></div>
                    <div className="kpi-val">{fmtNum(rptDonutData.length)}</div>
                    <div className="kpi-sub"><span>{tableCols.length} cột chuẩn hóa</span></div>
                  </div>
                </div>

                {activeRpt?.chart && (
                  <div className="charts-grid" style={{ gridTemplateColumns: '1.35fr 1fr' }}>
                    <div className="card" style={{ marginBottom: 0 }}>
                      <h3 className="card-title" style={{ marginBottom: 10 }}>{activeRpt.chart.barTitle}</h3>
                      {rptBarData.length === 0 ? <div className="muted center">Chưa có dữ liệu biểu đồ</div> : <EnterpriseBarChart data={rptBarData} height={210} />}
                    </div>
                    <div className="card" style={{ marginBottom: 0 }}>
                      <h3 className="card-title" style={{ marginBottom: 10 }}>{activeRpt.chart.donutTitle}</h3>
                      {rptDonutData.length === 0 ? <div className="muted center">Chưa có dữ liệu phân bổ</div> : <EnterpriseDonutChart slices={rptDonutData} centerLabel="Phân bổ" />}
                    </div>
                  </div>
                )}
              </>
            )}

            <div className="table-wrap" style={{ marginTop: rows.length > 0 ? 16 : 0 }}>
              <table>
                <thead>
                  <tr>
                    {tableCols.length === 0 ? <th>Kết quả</th> : tableCols.map(c => <th key={c.key}>{c.header}</th>)}
                  </tr>
                </thead>
                <tbody>
                  {pagedRptRows.length === 0 && <tr><td colSpan={Math.max(1, tableCols.length)} className="muted center" style={{ padding: 20 }}>Không có dòng dữ liệu.</td></tr>}
                  {pagedRptRows.map((r, idx) => (
                    <tr key={idx} {...clickableRowProps(() => setDetailRow(r), `Xem chi tiết dòng báo cáo #${idx + 1}`)}>
                      {tableCols.map(c => {
                        const raw = getPropCI(r, c.key)
                        if (c.type === 'badge') return <td key={c.key}><StatusBadge value={raw} /></td>
                        if (c.type === 'number') return <td key={c.key} className="right tnum">{fmtNum(raw)}</td>
                        return <td key={c.key} className={c.type === 'mono' ? 'mono' : ''}>{raw === null || raw === undefined || raw === '' ? '—' : String(raw)}</td>
                      })}
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <Pager
              page={page}
              pageSize={pageSize}
              total={rows.length}
              onPage={setPage}
              onPageSize={ps => { setPageSize(ps); setPage(1) }}
            />
          </>
        )}

        {detailRow && (
          <Modal
            title={`Chi tiết dòng dữ liệu — ${activeRpt?.title || 'Báo cáo'}`}
            size="wide"
            onClose={() => setDetailRow(null)}
            footer={
              <>
                {detailRow.customerCode && (
                  <button type="button" className="btn ghost sm" onClick={() => { setDetailRow(null); nav(`/customers?q=${encodeURIComponent(detailRow.customerCode)}`) }}>
                    Mở Khách hàng {detailRow.customerCode}
                  </button>
                )}
                {detailRow.ticketID && (
                  <button type="button" className="btn sm" onClick={() => { setDetailRow(null); nav(`/etickets?ticketId=${encodeURIComponent(detailRow.ticketID)}`) }}>
                    Mở eTicket {detailRow.ticketID} →
                  </button>
                )}
              </>
            }
          >
            <div className="dl">
              {Object.entries(detailRow)
                .filter(([k, v]) => (v === null || typeof v !== 'object') && k !== 'orgId')
                .map(([k, v]) => {
                  const label = colHeaderMap[k.toLowerCase()] || k
                  const raw = v === null || v === undefined || v === '' ? '—' : String(v)
                  const isJson = typeof v === 'string' && (v.trim().startsWith('{') || v.trim().startsWith('['))
                  let formatted = raw
                  if (isJson) {
                    try { formatted = JSON.stringify(JSON.parse(v), null, 2) } catch (err) { console.warn('[VinaCore]', err?.message || err); }
                  }
                  return (
                    <div className="dl-item" key={k} style={isJson ? { gridColumn: '1 / -1' } : undefined}>
                      <span className="k">{label}</span>
                      {isJson
                        ? <pre className="mono" style={{ margin: '4px 0 0', fontSize: 11.5, background: '#f8fafc', padding: 10, borderRadius: 6, overflowX: 'auto', maxHeight: 220 }}>{formatted}</pre>
                        : <span className="v">{raw}</span>}
                    </div>
                  )
                })}
            </div>
          </Modal>
        )}

        {showErrModal && <ErrorCodeRegistryModal onClose={() => setShowErrModal(false)} />}
      </div>
    </div>
  )
}

function ErrorCodeRegistryModal({ onClose }) {
  const [q, setQ] = useState('')
  const [origin, setOrigin] = useState('all')
  const [category, setCategory] = useState('')
  const [httpStatus, setHttpStatus] = useState('')
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [data, setData] = useState({ items: [], total: 0, categories: [], totalAuditMapped: 0, totalNativeSkyCs: 0 })
  const [loading, setLoading] = useState(true)
  const [detailIt, setDetailIt] = useState(null)
  const [err, setErr] = useState('')

  const load = async (p = page, ps = pageSize) => {
    setLoading(true); setErr('')
    try {
      const res = await api.errorCodes({ q, origin, category, httpStatus, page: p, pageSize: ps })
      setData(res)
    } catch (e) { setErr(e.message) }
    finally { setLoading(false) }
  }

  useEffect(() => { load(page, pageSize) }, [page, pageSize, origin, category, httpStatus])

  return (
    <Modal title="Từ điển Mã lỗi Nghiệp vụ CSKH (SkyCS & Audit Registry)" size="xl" onClose={onClose}>
      <div className="kpi-grid" style={{ marginBottom: 12 }}>
        <div className="kpi" style={{ padding: '10px 14px' }}>
          <div className="kpi-label">Mã lỗi Đối soát Gốc (ERRCODE Audit)</div>
          <div className="kpi-val" style={{ fontSize: 20 }}>{fmtNum(data.totalAuditMapped)}</div>
        </div>
        <div className="kpi" style={{ padding: '10px 14px' }}>
          <div className="kpi-label">Mã lỗi Runtime SkyCS</div>
          <div className="kpi-val" style={{ fontSize: 20 }}>{fmtNum(data.totalNativeSkyCs)}</div>
        </div>
        <div className="kpi" style={{ padding: '10px 14px' }}>
          <div className="kpi-label">Kết quả khớp bộ lọc</div>
          <div className="kpi-val" style={{ fontSize: 20 }}>{fmtNum(data.total)}</div>
        </div>
      </div>

      <div className="filter-bar">
        <div className="f-item" style={{ flex: 2 }}>
          <label>Tìm mã lỗi / mô tả</label>
          <input placeholder="Nhập mã lỗi (vd: ErridnSkyCS, Blt_, eTicket, SLA, Zalo...)" value={q} onChange={e => setQ(e.target.value)} onKeyDown={e => e.key === 'Enter' && (setPage(1), load(1, pageSize))} />
        </div>
        <div className="f-item">
          <label>Nguồn định nghĩa</label>
          <select value={origin} onChange={e => { setOrigin(e.target.value); setPage(1) }}>
            <option value="all">Tất cả nguồn</option>
            <option value="ERRCODE_KHONG_DAUVET">Audit SkyCS (493 mã)</option>
            <option value="SkyCS_Native">Native Backend (*Err)</option>
          </select>
        </div>
        <div className="f-item">
          <label>Nhóm nghiệp vụ</label>
          <select value={category} onChange={e => { setCategory(e.target.value); setPage(1) }}>
            <option value="">Tất cả nhóm</option>
            {(data.categories || []).map(c => <option key={c} value={c}>{c}</option>)}
          </select>
        </div>
        <div className="f-item" style={{ maxWidth: 130 }}>
          <label>HTTP Status</label>
          <select value={httpStatus} onChange={e => { setHttpStatus(e.target.value); setPage(1) }}>
            <option value="">Tất cả</option>
            <option value="400">400 Bad Request</option>
            <option value="401">401 Unauthorized</option>
            <option value="403">403 Forbidden</option>
            <option value="404">404 Not Found</option>
            <option value="409">409 Conflict</option>
            <option value="422">422 Unprocessable</option>
            <option value="500">500 Server Error</option>
            <option value="502">502 Bad Gateway</option>
          </select>
        </div>
        <button type="button" className="btn sm" onClick={() => { setPage(1); load(1, pageSize) }}>Tìm kiếm</button>
      </div>

      {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}

      <div className="table-wrap" style={{ maxHeight: 420 }}>
        <table>
          <thead>
            <tr>
              <th>Mã lỗi / Chuẩn hóa</th>
              <th>Nhóm</th>
              <th>Nguồn</th>
              <th>HTTP</th>
              <th>Mô tả tiếng Việt</th>
              <th>Hướng dẫn xử lý</th>
            </tr>
          </thead>
          <tbody>
            {loading && <tr><td colSpan={6} className="muted center" style={{ padding: 20 }}>Đang tải danh mục mã lỗi...</td></tr>}
            {!loading && data.items.length === 0 && <tr><td colSpan={6} className="muted center" style={{ padding: 20 }}>Không tìm thấy mã lỗi phù hợp.</td></tr>}
            {!loading && data.items.map(it => (
              <tr key={`${it.origin}_${it.canonicalCode || it.code}`} {...clickableRowProps(() => setDetailIt(it), 'Xem chi tiết mã lỗi')}>
                <td className="mono">
                  <b>{it.code}</b>
                  {it.canonicalCode && it.canonicalCode !== it.code && <div className="muted" style={{ fontSize: 11 }}>{it.canonicalCode}</div>}
                </td>
                <td><span className="pill">{it.category}</span></td>
                <td><span className={`badge ${it.origin === 'SkyCS_Native' ? 'primary' : 'info'}`}>{it.origin}</span></td>
                <td className="mono">{it.httpStatus}</td>
                <td>{it.titleVi}</td>
                <td className="muted">{it.guidanceVi}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      {detailIt && (
        <Modal title={`Chi tiết mã lỗi — ${detailIt.code}`} top onClose={() => setDetailIt(null)}>
          <div className="dl">
            {Object.entries(detailIt).filter(([, v]) => v === null || typeof v !== 'object').map(([k, v]) => (
              <div className="dl-item" key={k}><span className="k">{k}</span><span className="v">{v === null || v === '' ? '—' : String(v)}</span></div>
            ))}
          </div>
        </Modal>
      )}
      <Pager page={page} pageSize={pageSize} total={data.total} onPage={setPage} onPageSize={ps => { setPageSize(ps); setPage(1) }} />
    </Modal>
  )
}
