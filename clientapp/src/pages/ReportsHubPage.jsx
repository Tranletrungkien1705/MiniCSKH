/**
 * ReportsHubPage.jsx — Trung tâm Báo cáo Điều hành & Phân tích KPI/SLA CSKH.
 * Hỗ trợ đọc tham số truy vấn ?id= để mở trực tiếp báo cáo từ Command Palette (Ctrl+K).
 */
import React, { useEffect, useMemo, useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { api, downloadCsv, exportRowsToCsv } from '../api'
import { REPORTS_CATALOG } from '../data/reportsCatalog'
import { Flash, Modal, clickableRowProps } from '../components/UiKit'

/** Trung tâm Báo cáo phân tích nghiệp vụ CSKH */
export default function ReportsHubPage() {
  const nav = useNavigate()
  const [sp] = useSearchParams()
  const [selectedId, setSelectedId] = useState(sp.get('id') || 'kpi-sla')
  const [search, setSearch] = useState('')
  const [kpi, setKpi] = useState(null)
  const [rows, setRows] = useState([])
  const [filters, setFilters] = useState({})
  const [loading, setLoading] = useState(false)
  const [err, setErr] = useState('')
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
    setLoading(true); setErr('')
    try {
      if (id === 'kpi-sla') {
        const res = await api.reportKpiSla(f)
        setKpi(res)
        setRows([])
      } else {
        const rpt = REPORTS_CATALOG.find(x => x.id === id)
        if (!rpt) return
        const res = await api.list(rpt.path, f)
        setRows(res.items || [])
        setKpi(null)
      }
    } catch (e) { setErr(e.message) }
    finally { setLoading(false) }
  }

  useEffect(() => { setFilters({}); runReport(selectedId, {}) }, [selectedId])

  const cols = useMemo(() => {
    if (rows.length === 0) return []
    return Object.keys(rows[0]).filter(k => rows[0][k] === null || typeof rows[0][k] !== 'object').slice(0, 12)
  }, [rows])

  return (
    <div style={{ display: 'grid', gridTemplateColumns: '300px 1fr', gap: 16 }}>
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
            Báo cáo Tổng hợp KPI / SLA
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

      <div className="card">
        <div className="card-header">
          <div>
            <h2 className="card-title">{selectedId === 'kpi-sla' ? 'Báo cáo Tổng hợp KPI / SLA CSKH' : activeRpt?.title}</h2>
            <div className="muted" style={{ fontSize: 12.5 }}>
              {selectedId === 'kpi-sla' ? 'Số liệu vận hành tổng hợp theo thời gian thực' : `Mã báo cáo: ${activeRpt?.code || selectedId} · Dữ liệu phân tích trực tuyến`}
            </div>
          </div>
          <div className="row">
            {selectedId === 'kpi-sla' ? (
              <>
                <button type="button" className="btn ghost sm" onClick={() => api.exportCskhXlsx().catch(e => setErr(e.message))}>Xuất Excel (.xlsx)</button>
                <button type="button" className="btn ghost sm" onClick={() => api.exportCskhPdf().catch(e => setErr(e.message))}>In / Tải PDF</button>
                <button type="button" className="btn ghost sm" onClick={() => downloadCsv('/reports/export-csv', { scope: 'eticket', ...filters })}>Xuất CSV Server</button>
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

        <Flash msg={err ? { ok: false, text: err } : null} onClose={() => setErr('')} />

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

        {loading && <div className="muted" style={{ padding: 20 }}>Đang tổng hợp số liệu...</div>}

        {!loading && kpi && (
          <div>
            <div className="kpi-grid">
              <div className="kpi"><div className="l">Tổng eTicket</div><div className="v">{kpi.etTicketTotal ?? kpi.totalEtTickets ?? 0}</div></div>
              <div className="kpi"><div className="l">Đạt SLA (%)</div><div className="v" style={{ color: 'var(--success)' }}>{kpi.etSlaRate ?? kpi.slaRate ?? 0}%</div></div>
              <div className="kpi"><div className="l">Hội thoại</div><div className="v">{kpi.convTotal ?? kpi.totalConversations ?? 0}</div></div>
            </div>
            <pre style={{ background: '#f8fafc', padding: 12, borderRadius: 8, overflow: 'auto', fontSize: 12 }}>
              {JSON.stringify(kpi, null, 2)}
            </pre>
          </div>
        )}

        {!loading && !kpi && (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  {cols.length === 0 ? <th>Kết quả</th> : cols.map(c => <th key={c}>{c}</th>)}
                </tr>
              </thead>
              <tbody>
                {rows.length === 0 && <tr><td colSpan={Math.max(1, cols.length)} className="muted center" style={{ padding: 20 }}>Không có dòng dữ liệu.</td></tr>}
                {rows.map((r, idx) => (
                  <tr key={idx} {...clickableRowProps(() => setDetailRow(r), `Xem chi tiết dòng báo cáo #${idx + 1}`)}>
                    {cols.map(c => <td key={c}>{r[c] === null || r[c] === undefined || r[c] === '' ? '—' : String(r[c])}</td>)}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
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
