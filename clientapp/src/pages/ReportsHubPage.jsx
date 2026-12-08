/**
 * ReportsHubPage.jsx — Trung tâm Báo cáo Điều hành BI & Phân tích KPI/SLA/CSAT/NPS CSKH.
 * Truy vấn dữ liệu sống từ backend, hiển thị KPI Cards, biểu đồ SVG, bảng phân trang 15/25/50
 * và xuất Excel (.xlsx) / PDF (.pdf) chuẩn tiếng Việt.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { api, downloadCsv, exportRowsToCsv, fmtNum } from '../api'
import { REPORTS_CATALOG } from '../data/reportsCatalog'
import { EnterpriseBarChart, EnterpriseDonutChart, Icon } from '../components/EnterprisePrimitives'
import { Flash, Modal, Pager, StatusBadge, clickableRowProps } from '../components/UiKit'

/** Trung tâm Báo cáo phân tích BI & KPI/SLA CSKH */
export default function ReportsHubPage() {
  const nav = useNavigate()
  const [sp] = useSearchParams()
  const [selectedId, setSelectedId] = useState(sp.get('id') || 'kpi-sla')
  const [search, setSearch] = useState('')
  const [bi, setBi] = useState(null)
  const [biTab, setBiTab] = useState('agents') // agents | sla | surveys | depts
  const [rows, setRows] = useState([])
  const [filters, setFilters] = useState({ fromDate: '', toDate: '', departmentCode: '', agentCode: '' })
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [loading, setLoading] = useState(false)
  const [err, setErr] = useState('')
  const [okMsg, setOkMsg] = useState('')
  const [detailRow, setDetailRow] = useState(null)

  useEffect(() => {
    const qId = sp.get('id')
    if (qId) setSelectedId(qId)
  }, [sp])

  const visibleReports = useMemo(() => {
    const q = search.trim().toLowerCase()
    if (!q) return REPORTS_CATALOG
    return REPORTS_CATALOG.filter(r => r.title.toLowerCase().includes(q) || r.code.toLowerCase().includes(q) || r.path.toLowerCase().includes(q))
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
        const res = await api.list(rpt.path, f)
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

  const cols = useMemo(() => {
    if (rows.length === 0) return []
    return Object.keys(rows[0]).filter(k => rows[0][k] === null || typeof rows[0][k] !== 'object')
  }, [rows])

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
      { label: 'Promoter (9–10)', value: sv.promoters, color: '#059669' },
      { label: 'Passive (7–8)', value: sv.passives, color: '#d97706' },
      { label: 'Detractor (0–6)', value: sv.detractors, color: '#dc2626' },
    ]
  }, [bi])

  return (
    <div style={{ display: 'grid', gridTemplateColumns: '280px 1fr', gap: 16 }}>
      <div className="card" style={{ padding: 12, maxHeight: 'calc(100vh - 95px)', display: 'flex', flexDirection: 'column' }}>
        <h3 className="card-title" style={{ marginBottom: 8 }}>Danh mục Báo cáo ({REPORTS_CATALOG.length + 1})</h3>
        <input
          placeholder="Lọc tên báo cáo..."
          value={search}
          onChange={e => setSearch(e.target.value)}
          style={{ marginBottom: 8 }}
        />
        <div style={{ overflowY: 'auto', flex: 1 }}>
          <button
            type="button"
            className={`btn sm ${selectedId === 'kpi-sla' ? '' : 'gray'}`}
            style={{ width: '100%', justifyContent: 'flex-start', marginBottom: 6 }}
            onClick={() => setSelectedId('kpi-sla')}
          >
            Trung tâm BI · KPI / SLA / NPS
          </button>
          {visibleReports.map(r => (
            <button
              key={r.id}
              type="button"
              className={`btn sm ${selectedId === r.id ? '' : 'gray'}`}
              style={{ width: '100%', justifyContent: 'flex-start', marginBottom: 4, textAlign: 'left', overflow: 'hidden', textOverflow: 'ellipsis' }}
              onClick={() => setSelectedId(r.id)}
              title={r.title}
            >
              {r.title}
            </button>
          ))}
        </div>
      </div>

      <div className="card" style={{ minWidth: 0 }}>
        <div className="card-header">
          <div>
            <h2 className="card-title">{selectedId === 'kpi-sla' ? 'Trung tâm Phân tích BI · KPI / SLA / CSAT & NPS' : activeRpt?.title}</h2>
            <div className="muted" style={{ fontSize: 12.5 }}>
              {selectedId === 'kpi-sla'
                ? 'Tính toán trực tiếp thời gian thực từ dữ liệu eTicket, SLA Ledger, Khảo sát CSAT/NPS & Tổng đài'
                : `Mã báo cáo: ${activeRpt?.code || selectedId} · ${rows.length} bản ghi`}
            </div>
          </div>
          <div className="row">
            {selectedId === 'kpi-sla' ? (
              <>
                <button type="button" className="btn ghost sm" onClick={evaluateSlaNow}>Quét SLA ngay</button>
                <button type="button" className="btn ghost sm" onClick={() => api.exportCskhXlsx().catch(e => setErr(e.message))}>Xuất Excel (.xlsx)</button>
                <button type="button" className="btn ghost sm" onClick={() => api.exportCskhPdf().catch(e => setErr(e.message))}>In / Tải PDF</button>
                <button type="button" className="btn ghost sm" onClick={() => downloadCsv('/reports/export-csv', { scope: 'eticket', ...filters })}>Xuất CSV</button>
              </>
            ) : (
              <>
                <button type="button" className="btn ghost sm" disabled={rows.length === 0} onClick={() => api.exportTableXlsx({
                  title: activeRpt?.title || selectedId,
                  sheetName: activeRpt?.code || selectedId,
                  fileName: `${selectedId}.xlsx`,
                  columns: cols.map(c => ({ header: c, key: c, width: 20 })),
                  rows
                }).catch(e => setErr(e.message))}>Xuất Excel (.xlsx)</button>
                <button type="button" className="btn ghost sm" disabled={rows.length === 0} onClick={() => api.exportTablePdf({
                  title: activeRpt?.title || selectedId,
                  subtitle: `Mã báo cáo: ${activeRpt?.code || selectedId} · ${rows.length} dòng`,
                  fileName: `${selectedId}.pdf`,
                  columns: cols.slice(0, 10).map(c => ({ header: c, key: c, width: 16 })),
                  rows
                }).catch(e => setErr(e.message))}>In / Tải PDF</button>
                <button type="button" className="btn ghost sm" disabled={rows.length === 0} onClick={() => exportRowsToCsv(`${selectedId}.csv`, rows)}>Xuất CSV</button>
              </>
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
                />
              </div>
            ))}
            <button type="button" className="btn sm" onClick={() => runReport(selectedId, filters)}>Lọc</button>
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
                <div className="kpi-top"><span className="kpi-label">Cứu hộ Detractor</span><span className="kpi-icon"><Icon name="phone" size={16} /></span></div>
                <div className="kpi-val">{bi.surveySummary.detractorRecoveryCount}</div>
                <div className="kpi-sub"><span>Detractor: {bi.surveySummary.detractors} · Cuộc gọi: {bi.callsToday}</span></div>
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
                      <tr key={a.agentCode}>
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
                      <tr key={s.token}>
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
                      <tr key={d.departmentCode}>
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
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    {cols.length === 0 ? <th>Kết quả</th> : cols.map(c => <th key={c}>{c}</th>)}
                  </tr>
                </thead>
                <tbody>
                  {pagedRptRows.length === 0 && <tr><td colSpan={Math.max(1, cols.length)} className="muted center" style={{ padding: 20 }}>Không có dòng dữ liệu.</td></tr>}
                  {pagedRptRows.map((r, idx) => (
                    <tr key={idx} {...clickableRowProps(() => setDetailRow(r), `Xem chi tiết dòng báo cáo #${idx + 1}`)}>
                      {cols.map(c => <td key={c}>{r[c] === null || r[c] === undefined || r[c] === '' ? '—' : String(r[c])}</td>)}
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
                .filter(([, v]) => v === null || typeof v !== 'object')
                .map(([k, v]) => (
                  <div className="dl-item" key={k}>
                    <span className="k">{k}</span>
                    <span className="v">{v === null || v === undefined || v === '' ? '—' : String(v)}</span>
                  </div>
                ))}
            </div>
          </Modal>
        )}
      </div>
    </div>
  )
}
