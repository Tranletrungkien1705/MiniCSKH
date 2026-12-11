/**
 * EticketsPage.jsx — Quản lý Phiếu hỗ trợ eTicket Đa kênh theo chuẩn thương mại SkyCS.
 * - Cột tìm kiếm & lọc bên trái 248px có thể thu gọn + nút Tìm kiếm xanh #00703c dính đáy.
 * - Dải tab đếm trạng thái 1-click phía trên lưới: Tất cả | Chưa xử lý | Đang xử lý | Quá hạn SLA | Đã giải quyết | Đã đóng.
 * - Lưới dữ liệu nền trắng thuần chuẩn DevExtreme, mã eTicket xanh #00703c, pill trạng thái 1 dòng chuẩn SkyCS.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { Pencil, Trash2 } from 'lucide-react'
import {
  api,
  deadlineStr,
  exportRowsToCsv,
  fmtDateTime,
  ET_CHANNELS,
  ET_PRIORITIES,
  ET_SOURCES,
  ET_STATUSES,
  ET_TYPES,
  LEGACY_CHANNELS,
  LEGACY_PRIORITY,
  LEGACY_STATUS,
} from '../api'
import { WorkflowStepper } from '../components/EnterprisePrimitives'
import {
  Flash,
  Modal,
  PickerField,
  PopupPickerModal,
  StatusBadge,
  clickableRowProps,
  getPropCI,
} from '../components/UiKit'
import { SkyCsSplitWorkspace, SkyField } from '../components/SkyCsWorkspace'
import { useVinaPageExport } from '../vinacore-ui/components/VinaPageExportContext'

const ET_WORKFLOW_STEPS = ['Mới tạo', 'Đang xử lý', 'Chờ KH / Pause', 'Đã giải quyết', 'Đóng']

const ET_COLUMNS = [
  { key: 'ticketID', label: 'Mã eTicket' },
  { key: 'ticketName', label: 'Tên eTicket' },
  { key: 'customerName', label: 'Khách hàng' },
  { key: 'agentName', label: 'Người phụ trách' },
  { key: 'ticketPriority', label: 'Mức ưu tiên' },
  { key: 'ticketStatus', label: 'Trạng thái' },
  { key: 'ticketDeadline', label: 'Hạn SLA' },
  { key: 'departmentCode', label: 'Phòng phụ trách' },
]

const ET_DEFAULT_COLS = {
  ticketID: true,
  ticketName: true,
  customerName: true,
  agentName: true,
  ticketPriority: true,
  ticketStatus: true,
  ticketDeadline: true,
  departmentCode: false,
}

function resolveEtStepIndex(status) {
  const s = String(status || '').toUpperCase()
  if (s === 'NEW' || s === 'OPEN' || s === 'ASSIGNED') return 0
  if (s === 'PROCESSING' || s === 'ESCALATED' || s === 'REOPENED') return 1
  if (s === 'ONHOLD' || s === 'ONHOLD_CUSTOMER' || s === 'ONHOLD_3RD' || s === 'PENDING') return 2
  if (s === 'SOLVED') return 3
  if (s === 'CLOSED' || s === 'CANCEL' || s === 'CANCELLED') return 4
  return 0
}

function SkyTicketStatusPill({ status }) {
  const s = String(status || '').toUpperCase()
  let cls = 'open'
  let label = 'Tiếp nhận'
  if (s === 'NEW') { cls = 'open'; label = 'Mới tạo' }
  else if (s === 'OPEN' || s === 'ASSIGNED') { cls = 'open'; label = 'Tiếp nhận' }
  else if (s === 'PROCESSING') { cls = 'processing'; label = 'Đang xử lý' }
  else if (s.startsWith('ONHOLD') || s === 'PENDING') { cls = 'onhold'; label = 'Chờ xử lý' }
  else if (s === 'ESCALATED' || s === 'REOPENED') { cls = 'escalated'; label = s === 'ESCALATED' ? 'Leo thang' : 'Mở lại' }
  else if (s === 'SOLVED') { cls = 'solved'; label = 'Đã giải quyết' }
  else if (s === 'CLOSED' || s.startsWith('CANCEL')) { cls = 'closed'; label = s === 'CLOSED' ? 'Đã đóng' : 'Đã hủy' }
  else if (status) { label = String(status) }
  return <span className={`sky-status-pill ${cls}`}>{label}</span>
}

function isUnprocessedStatus(status) {
  const s = String(status || '').toUpperCase()
  return s === 'NEW' || s === 'OPEN' || s === 'ASSIGNED' || s === 'PENDING'
}

export default function EticketsPage({ currentUser }) {
  const [sp, setSp] = useSearchParams()
  const [tab, setTab] = useState(sp.get('tab') === 'legacy' ? 'legacy' : 'v20')
  const initialTicketId = sp.get('ticketId')
  const initialLegacyId = sp.get('legacyId') ? Number(sp.get('legacyId')) : null
  const initialQuery = sp.get('q') || ''
  const initialStatus = sp.get('status') || ''
  const openCreateFromQuery = sp.get('new') === '1'
  const slaOnly = sp.get('sla') === 'breached'
  const createFor = sp.get('createFor')
    ? {
        customerCode: sp.get('createFor'),
        customerName: sp.get('name') || '',
        customerPhoneNo: sp.get('phone') || '',
        customerEmail: sp.get('email') || '',
      }
    : null

  useEffect(() => {
    setTab(sp.get('tab') === 'legacy' ? 'legacy' : 'v20')
  }, [sp])

  const switchMode = (nextMode) => {
    setTab(nextMode)
    const nextSp = new URLSearchParams(sp)
    if (nextMode === 'legacy') nextSp.set('tab', 'legacy')
    else nextSp.delete('tab')
    setSp(nextSp, { replace: true })
  }

  return tab === 'v20' ? (
    <EticketV20Panel
      currentUser={currentUser}
      initialTicketId={initialTicketId}
      initialStatus={initialStatus}
      initialOpenCreate={openCreateFromQuery}
      slaOnly={slaOnly}
      createFor={createFor}
      onSwitchMode={switchMode}
    />
  ) : (
    <LegacyTicketsPanel
      initialLegacyId={initialLegacyId}
      initialQuery={initialQuery}
      onSwitchMode={switchMode}
    />
  )
}

function EticketV20Panel({
  currentUser,
  initialTicketId = null,
  initialStatus = '',
  initialOpenCreate = false,
  slaOnly = false,
  createFor = null,
  onSwitchMode,
}) {
  const [rows, setRows] = useState([])
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [statusTab, setStatusTab] = useState(() => {
    if (slaOnly) return 'SLA'
    const up = String(initialStatus || '').toUpperCase()
    if (up === 'OPEN' || up === 'NEW') return 'UNPROCESSED'
    if (up === 'PROCESSING') return 'PROCESSING'
    if (up === 'SOLVED') return 'SOLVED'
    if (up === 'CLOSED') return 'CLOSED'
    return 'ALL'
  })
  const [draft, setDraft] = useState({
    DepartmentCode: '',
    TicketStatus: initialStatus || '',
    TicketName: '',
    TicketID: '',
    TicketPriority: '',
    AgentCode: '',
  })
  const [applied, setApplied] = useState({
    DepartmentCode: '',
    TicketStatus: '',
    TicketName: '',
    TicketID: '',
    TicketPriority: '',
    AgentCode: '',
  })
  const [visibleCols, setVisibleCols] = useState(ET_DEFAULT_COLS)
  const [selectedIds, setSelectedIds] = useState([])
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)
  const [showCreate, setShowCreate] = useState(Boolean(createFor) || Boolean(initialOpenCreate))
  const [detailId, setDetailId] = useState(initialTicketId)

  useEffect(() => {
    if (initialTicketId) setDetailId(initialTicketId)
  }, [initialTicketId])

  useEffect(() => {
    if (createFor || initialOpenCreate) setShowCreate(true)
  }, [createFor?.customerCode, initialOpenCreate])

  useEffect(() => {
    if (slaOnly) setStatusTab('SLA')
    else if (initialStatus) {
      const up = initialStatus.toUpperCase()
      if (up === 'OPEN' || up === 'NEW') setStatusTab('UNPROCESSED')
      else if (up === 'PROCESSING') setStatusTab('PROCESSING')
      else if (up === 'SOLVED') setStatusTab('SOLVED')
      else if (up === 'CLOSED') setStatusTab('CLOSED')
    }
  }, [initialStatus, slaOnly])

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) setTimeout(() => setMsg(null), 4500)
  }

  const load = async (f = applied) => {
    setLoading(true)
    try {
      const r = await api.etickets(f)
      setRows(r.items || [])
      setPage(1)
    } catch (e) {
      flash(false, e.message)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    load(applied)
  }, [applied])

  useEffect(() => {
    const onRefresh = () => load(applied)
    window.addEventListener('vinacore:refresh', onRefresh)
    return () => window.removeEventListener('vinacore:refresh', onRefresh)
  }, [applied])

  // Đếm 1-click cho 6 tab trạng thái chuẩn SkyCS
  const counts = useMemo(() => {
    const c = { ALL: rows.length, UNPROCESSED: 0, PROCESSING: 0, SLA: 0, SOLVED: 0, CLOSED: 0 }
    for (const r of rows) {
      const st = String(r.ticketStatus || '').toUpperCase()
      if (isUnprocessedStatus(st)) c.UNPROCESSED++
      if (st === 'PROCESSING' || st === 'ESCALATED' || st === 'REOPENED' || st.startsWith('ONHOLD')) c.PROCESSING++
      if (r.flagOutOfDate || String(r.slaWarningLevel || '').toUpperCase() === 'BREACH_100') c.SLA++
      if (st === 'SOLVED') c.SOLVED++
      if (st === 'CLOSED' || st.startsWith('CANCEL')) c.CLOSED++
    }
    return c
  }, [rows])

  const filteredRows = useMemo(() => {
    if (statusTab === 'ALL') return rows
    if (statusTab === 'UNPROCESSED') return rows.filter((r) => isUnprocessedStatus(r.ticketStatus))
    if (statusTab === 'PROCESSING') {
      return rows.filter((r) => {
        const st = String(r.ticketStatus || '').toUpperCase()
        return st === 'PROCESSING' || st === 'ESCALATED' || st === 'REOPENED' || st.startsWith('ONHOLD')
      })
    }
    if (statusTab === 'SLA') {
      return rows.filter((r) => r.flagOutOfDate || String(r.slaWarningLevel || '').toUpperCase() === 'BREACH_100')
    }
    if (statusTab === 'SOLVED') return rows.filter((r) => String(r.ticketStatus || '').toUpperCase() === 'SOLVED')
    if (statusTab === 'CLOSED') {
      return rows.filter((r) => {
        const st = String(r.ticketStatus || '').toUpperCase()
        return st === 'CLOSED' || st.startsWith('CANCEL')
      })
    }
    return rows
  }, [rows, statusTab])

  const pagedRows = useMemo(
    () => filteredRows.slice((page - 1) * pageSize, page * pageSize),
    [filteredRows, page, pageSize]
  )

  const statusTabs = useMemo(
    () => [
      { key: 'ALL', label: 'Tất cả', count: counts.ALL },
      { key: 'UNPROCESSED', label: 'Chưa xử lý', count: counts.UNPROCESSED },
      { key: 'PROCESSING', label: 'Đang xử lý', count: counts.PROCESSING },
      { key: 'SLA', label: 'Quá hạn SLA', count: counts.SLA, tone: counts.SLA > 0 ? 'danger' : '' },
      { key: 'SOLVED', label: 'Đã giải quyết', count: counts.SOLVED },
      { key: 'CLOSED', label: 'Đã đóng', count: counts.CLOSED },
    ],
    [counts]
  )

  const allChecked = pagedRows.length > 0 && pagedRows.every((r) => selectedIds.includes(r.ticketID))
  const toggleAll = () => {
    if (allChecked) setSelectedIds([])
    else setSelectedIds(pagedRows.map((r) => r.ticketID))
  }
  const toggleOne = (id) => {
    setSelectedIds((prev) => (prev.includes(id) ? prev.filter((x) => x !== id) : [...prev, id]))
  }

  const deleteTicket = async (row) => {
    if (!window.confirm(`Xóa phiếu eTicket ${row.ticketID}?`)) return
    try {
      await api.eticketDelete(row.ticketID, true)
      flash(true, `Đã xóa eTicket ${row.ticketID}.`)
      load(applied)
    } catch (e) {
      flash(false, e.message)
    }
  }

  useVinaPageExport({
    screenKey: 'etickets',
    title: 'Quản lý eTicket',
    primaryAction: { label: 'Thêm mới', onClick: () => setShowCreate(true) },
    onExportCsv: () => exportRowsToCsv('eticket-minicskh.csv', filteredRows),
    onExportExcel: () =>
      api.exportTableXlsx({
        title: 'DANH SÁCH PHIẾU HỖ TRỢ ETICKET',
        sheetName: 'eTickets',
        fileName: 'eticket-cskh.xlsx',
        columns: [
          { header: 'Mã Ticket', key: 'ticketID', width: 18 },
          { header: 'Tiêu đề yêu cầu', key: 'ticketName', width: 34 },
          { header: 'Loại', key: 'ticketType', width: 14 },
          { header: 'Ưu tiên', key: 'ticketPriority', width: 12 },
          { header: 'Trạng thái', key: 'ticketStatus', width: 14 },
          { header: 'Khách hàng', key: 'customerName', width: 24 },
          { header: 'Phòng ban', key: 'departmentCode', width: 14 },
          { header: 'Chuyên viên', key: 'agentCode', width: 18 },
          { header: 'Hạn SLA', key: 'ticketDeadline', width: 18 },
        ],
        rows: filteredRows,
      }),
    onExportPdf: () =>
      api.exportTablePdf({
        title: 'DANH SÁCH PHIẾU HỖ TRỢ ETICKET',
        subtitle: `Hiển thị ${filteredRows.length} phiếu eTicket`,
        fileName: 'eticket-cskh.pdf',
        columns: [
          { header: 'Mã Ticket', key: 'ticketID', width: 16 },
          { header: 'Tiêu đề', key: 'ticketName', width: 30 },
          { header: 'Ưu tiên', key: 'ticketPriority', width: 12 },
          { header: 'Trạng thái', key: 'ticketStatus', width: 14 },
          { header: 'Khách hàng', key: 'customerName', width: 22 },
          { header: 'Hạn SLA', key: 'ticketDeadline', width: 16 },
        ],
        rows: filteredRows,
        orientation: 'landscape',
      }),
  })

  const visibleColCount = useMemo(
    () => 3 + ET_COLUMNS.filter((c) => visibleCols[c.key] !== false).length,
    [visibleCols]
  )

  return (
    <>
      <SkyCsSplitWorkspace
        filterTitle="Tìm kiếm"
        searchBusy={loading}
        statusTabs={statusTabs}
        activeStatusTab={statusTab}
        onStatusTabChange={(k) => {
          setStatusTab(k)
          setPage(1)
        }}
        onSearch={() => {
          setPage(1)
          setApplied({ ...draft })
        }}
        onReset={() => {
          const empty = {
            DepartmentCode: '',
            TicketStatus: '',
            TicketName: '',
            TicketID: '',
            TicketPriority: '',
            AgentCode: '',
          }
          setDraft(empty)
          setApplied(empty)
          setStatusTab('ALL')
          setPage(1)
        }}
        page={page}
        pageSize={pageSize}
        total={filteredRows.length}
        onPage={setPage}
        onPageSize={(ps) => {
          setPageSize(ps)
          setPage(1)
        }}
        columns={ET_COLUMNS}
        visibleCols={visibleCols}
        onToggleCol={(key) => setVisibleCols((prev) => ({ ...prev, [key]: prev[key] === false }))}
        onResetCols={() => setVisibleCols(ET_DEFAULT_COLS)}
        toolbarLeft={
          <div className="sky-seg" role="group" aria-label="Chế độ danh sách phiếu">
            <button type="button" className="sky-seg-btn active" onClick={() => onSwitchMode('v20')}>
              eTicket Đa kênh
            </button>
            <button type="button" className="sky-seg-btn" onClick={() => onSwitchMode('legacy')}>
              Phiếu nhanh
            </button>
          </div>
        }
        banner={msg ? <Flash msg={msg} onClose={() => setMsg(null)} /> : null}
        filterFields={
          <>
            <SkyField label="Phòng phụ trách">
              <input
                value={draft.DepartmentCode}
                onChange={(e) => setDraft({ ...draft, DepartmentCode: e.target.value })}
                placeholder="Nhập mã phòng (VD: CSKH)"
              />
            </SkyField>
            <SkyField label="Trạng thái">
              <select
                value={draft.TicketStatus}
                onChange={(e) => setDraft({ ...draft, TicketStatus: e.target.value })}
              >
                <option value="">Chọn</option>
                {ET_STATUSES.map((s) => (
                  <option key={s} value={s}>
                    {s}
                  </option>
                ))}
              </select>
            </SkyField>
            <SkyField label="Tên Ticket">
              <input
                value={draft.TicketName}
                onChange={(e) => setDraft({ ...draft, TicketName: e.target.value })}
                placeholder="Nhập"
              />
            </SkyField>
            <SkyField label="Mã Ticket">
              <input
                value={draft.TicketID}
                onChange={(e) => setDraft({ ...draft, TicketID: e.target.value })}
                placeholder="Nhập"
              />
            </SkyField>
            <SkyField label="Mức ưu tiên">
              <select
                value={draft.TicketPriority}
                onChange={(e) => setDraft({ ...draft, TicketPriority: e.target.value })}
              >
                <option value="">Chọn</option>
                {ET_PRIORITIES.map((p) => (
                  <option key={p} value={p}>
                    {p}
                  </option>
                ))}
              </select>
            </SkyField>
            <SkyField label="Người phụ trách">
              <input
                value={draft.AgentCode}
                onChange={(e) => setDraft({ ...draft, AgentCode: e.target.value })}
                placeholder="Nhập mã / email"
              />
            </SkyField>
          </>
        }
      >
        <table className="sky-grid">
          <thead>
            <tr>
              <th className="sky-col-check-cell">
                <input
                  type="checkbox"
                  aria-label="Chọn tất cả phiếu eTicket"
                  checked={allChecked}
                  onChange={toggleAll}
                />
              </th>
              <th className="sky-col-act-cell" aria-label="Thao tác" />
              <th className="sky-col-stt-cell">STT</th>
              {visibleCols.ticketID !== false && <th>Mã eTicket</th>}
              {visibleCols.ticketName !== false && <th>Tên eTicket</th>}
              {visibleCols.customerName !== false && <th>Khách hàng</th>}
              {visibleCols.agentName !== false && <th>Người phụ trách</th>}
              {visibleCols.ticketPriority !== false && <th>Mức ưu tiên</th>}
              {visibleCols.ticketStatus !== false && <th>Trạng thái</th>}
              {visibleCols.ticketDeadline !== false && <th>Hạn SLA</th>}
              {visibleCols.departmentCode !== false && <th>Phòng phụ trách</th>}
            </tr>
          </thead>
          <tbody>
            {loading && rows.length === 0 && (
              <tr>
                <td colSpan={visibleColCount} className="center muted" style={{ padding: 28 }}>
                  Đang tải danh sách phiếu eTicket...
                </td>
              </tr>
            )}
            {!loading && pagedRows.length === 0 && (
              <tr>
                <td colSpan={visibleColCount} className="center muted" style={{ padding: 28 }}>
                  Không có phiếu eTicket phù hợp.
                </td>
              </tr>
            )}
            {pagedRows.map((r, idx) => {
              const stt = (page - 1) * pageSize + idx + 1
              return (
                <tr
                  key={r.ticketID}
                  {...clickableRowProps(
                    () => setDetailId(r.ticketID),
                    `Mở chi tiết phiếu ${r.ticketID}`
                  )}
                >
                  <td className="sky-col-check-cell" onClick={(e) => e.stopPropagation()}>
                    <input
                      type="checkbox"
                      aria-label={`Chọn ${r.ticketID}`}
                      checked={selectedIds.includes(r.ticketID)}
                      onChange={() => toggleOne(r.ticketID)}
                    />
                  </td>
                  <td className="sky-col-act-cell" onClick={(e) => e.stopPropagation()}>
                    <div className="sky-row-actions">
                      <button
                        type="button"
                        className="sky-row-ico"
                        title="Xem & xử lý phiếu"
                        aria-label={`Xử lý ${r.ticketID}`}
                        onClick={() => setDetailId(r.ticketID)}
                      >
                        <Pencil size={14} strokeWidth={1.9} />
                      </button>
                      <button
                        type="button"
                        className="sky-row-ico danger"
                        title="Xóa phiếu eTicket"
                        aria-label={`Xóa ${r.ticketID}`}
                        onClick={() => deleteTicket(r)}
                      >
                        <Trash2 size={14} strokeWidth={1.9} />
                      </button>
                    </div>
                  </td>
                  <td className="sky-col-stt-cell">{stt}</td>
                  {visibleCols.ticketID !== false && (
                    <td className="mono">
                      <button
                        type="button"
                        className="sky-id-link mono"
                        onClick={(e) => {
                          e.stopPropagation()
                          setDetailId(r.ticketID)
                        }}
                      >
                        {r.ticketID}
                      </button>
                    </td>
                  )}
                  {visibleCols.ticketName !== false && (
                    <td className="sky-cell-truncate" title={r.ticketName || ''}>
                      <span>{r.ticketName}</span>
                      {r.flagOutOfDate && (
                        <span className="badge danger" style={{ marginLeft: 8 }}>
                          Quá hạn
                        </span>
                      )}
                    </td>
                  )}
                  {visibleCols.customerName !== false && (
                    <td className="sky-cell-name" title={r.customerName || r.customerCodeSys || ''}>
                      {r.customerName || r.customerCodeSys || '—'}
                    </td>
                  )}
                  {visibleCols.agentName !== false && (
                    <td>{r.agentName || r.agentCode || 'Chưa phân công'}</td>
                  )}
                  {visibleCols.ticketPriority !== false && (
                    <td>
                      <StatusBadge value={r.ticketPriority} />
                    </td>
                  )}
                  {visibleCols.ticketStatus !== false && (
                    <td>
                      <SkyTicketStatusPill status={r.ticketStatus} />
                    </td>
                  )}
                  {visibleCols.ticketDeadline !== false && (
                    <td className="mono">{r.ticketDeadline ? String(r.ticketDeadline).slice(0, 16) : '—'}</td>
                  )}
                  {visibleCols.departmentCode !== false && <td>{r.departmentCode || '—'}</td>}
                </tr>
              )
            })}
          </tbody>
        </table>
      </SkyCsSplitWorkspace>

      {showCreate && (
        <EticketCreateModal
          currentUser={currentUser}
          initialCustomer={createFor}
          onClose={() => setShowCreate(false)}
          onSaved={(created) => {
            setShowCreate(false)
            flash(true, `Đã tạo phiếu eTicket ${created?.ticketID || ''} thành công!`)
            load(applied)
          }}
        />
      )}

      {detailId && (
        <EticketDetailModal
          ticketId={detailId}
          currentUser={currentUser}
          onClose={() => setDetailId(null)}
          onChanged={(text) => {
            if (text) flash(true, text)
            load(applied)
          }}
        />
      )}
    </>
  )
}

function EticketCreateModal({ currentUser, initialCustomer = null, onClose, onSaved }) {
  const [form, setForm] = useState({
    ticketName: '',
    ticketDetail: '',
    ticketType: 'SUPPORT',
    ticketPriority: 'HIGH',
    ticketStatus: 'OPEN',
    receptionChannel: 'PORTAL',
    contactChannel: 'CALL',
    ticketSource: 'AGENT',
    customerCodeSys: initialCustomer?.customerCode || 'KH0001',
    customerCode: initialCustomer?.customerCode || 'KH0001',
    customerName: initialCustomer?.customerName || 'Cửa hàng Minh Anh',
    customerPhoneNo: initialCustomer?.customerPhoneNo || '',
    customerEmail: initialCustomer?.customerEmail || 'minhanh@shop.vn',
    departmentCode: 'CSKH',
    departmentName: 'Phòng Tiếp nhận & Tổng đài',
    agentCode: currentUser?.email || 'ha@cskh.vn',
    agentName: currentUser?.userName || 'Nguyễn Thu Hà',
    slaid: '1',
    ticketDeadline: deadlineStr(24),
    tags: '',
  })
  const [followers, setFollowers] = useState([])
  const [attachFiles, setAttachFiles] = useState([])
  const [followerPickOpen, setFollowerPickOpen] = useState(false)
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  const submit = async (e) => {
    e.preventDefault()
    setErr('')
    if (!form.ticketName.trim()) return setErr('Vui lòng nhập Tiêu đề Ticket.')
    if (!form.customerCodeSys.trim()) return setErr('Vui lòng chọn hoặc nhập Mã khách hàng.')
    setSaving(true)
    try {
      const payload = {
        ...form,
        ticketName: form.ticketName.trim(),
        slaid: form.slaid ? Number(form.slaid) : null,
        ticketPhoneNo: form.customerPhoneNo,
        followers: followers
          .filter((f) => f.agentCode?.trim())
          .map((f) => ({
            agentCode: f.agentCode.trim(),
            agentName: f.agentName,
            followType: f.followType || 'FOLLOWER',
          })),
        attachFiles: attachFiles
          .filter((a) => a.fileName?.trim())
          .map((a, idx) => ({
            idx: idx + 1,
            fileName: a.fileName.trim(),
            filePath: a.filePath?.trim() || `/uploads/${a.fileName.trim()}`,
            fileType: a.fileType || 'DOCUMENT',
            fileSize: Number(a.fileSize) || 1024,
          })),
      }
      const res = await api.eticketCreate(payload)
      onSaved(res?.data)
    } catch (ex) {
      setErr(ex.message)
    } finally {
      setSaving(false)
    }
  }

  return (
    <Modal
      title="Tạo mới Phiếu hỗ trợ eTicket"
      size="xl"
      onClose={onClose}
      footer={
        <>
          <button type="button" className="btn gray" onClick={onClose}>
            Hủy
          </button>
          <button type="submit" form="et-create-form" className="btn" disabled={saving}>
            {saving ? 'Đang tạo...' : 'Tạo phiếu eTicket'}
          </button>
        </>
      }
    >
      <form id="et-create-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div style={{ gridColumn: '1 / -1' }}>
            <label htmlFor="et-name">Tiêu đề phiếu hỗ trợ *</label>
            <input
              id="et-name"
              name="ticketName"
              value={form.ticketName}
              onChange={(e) => setForm({ ...form, ticketName: e.target.value })}
              placeholder="Ví dụ: Hỗ trợ xuất lại hóa đơn điện tử tháng 12..."
              required
              autoFocus
            />
          </div>

          <PickerField
            label="Khách hàng *"
            type="customer"
            name="customerCodeSys"
            value={form.customerCodeSys}
            onChange={(v) => setForm({ ...form, customerCodeSys: v, customerCode: v })}
            onPickRow={(row) =>
              setForm((f) => ({
                ...f,
                customerCodeSys: row.customerCode,
                customerCode: row.customerCode,
                customerName: row.customerName || '',
                customerPhoneNo: row.phone || '',
                customerEmail: row.email || '',
              }))
            }
            required
          />
          <div>
            <label>Tên khách hàng</label>
            <input
              name="customerName"
              value={form.customerName}
              onChange={(e) => setForm({ ...form, customerName: e.target.value })}
            />
          </div>
          <div>
            <label>SĐT khách hàng</label>
            <input
              name="customerPhoneNo"
              value={form.customerPhoneNo}
              onChange={(e) => setForm({ ...form, customerPhoneNo: e.target.value })}
            />
          </div>
          <div>
            <label>Email khách hàng</label>
            <input
              name="customerEmail"
              value={form.customerEmail}
              onChange={(e) => setForm({ ...form, customerEmail: e.target.value })}
            />
          </div>

          <div>
            <label>Loại eTicket *</label>
            <select
              name="ticketType"
              value={form.ticketType}
              onChange={(e) => setForm({ ...form, ticketType: e.target.value })}
            >
              {ET_TYPES.map((t) => (
                <option key={t.code} value={t.code}>
                  {t.name} ({t.code})
                </option>
              ))}
            </select>
          </div>
          <div>
            <label>Mức ưu tiên *</label>
            <select
              name="ticketPriority"
              value={form.ticketPriority}
              onChange={(e) => setForm({ ...form, ticketPriority: e.target.value })}
            >
              {ET_PRIORITIES.map((p) => (
                <option key={p} value={p}>
                  {p}
                </option>
              ))}
            </select>
          </div>
          <div>
            <label>Kênh tiếp nhận</label>
            <select
              name="receptionChannel"
              value={form.receptionChannel}
              onChange={(e) => setForm({ ...form, receptionChannel: e.target.value })}
            >
              {ET_CHANNELS.map((c) => (
                <option key={c} value={c}>
                  {c}
                </option>
              ))}
            </select>
          </div>
          <div>
            <label>Nguồn tạo</label>
            <select
              name="ticketSource"
              value={form.ticketSource}
              onChange={(e) => setForm({ ...form, ticketSource: e.target.value })}
            >
              {ET_SOURCES.map((s) => (
                <option key={s} value={s}>
                  {s}
                </option>
              ))}
            </select>
          </div>

          <PickerField
            label="Phòng ban xử lý *"
            type="department"
            name="departmentCode"
            value={form.departmentCode}
            onChange={(v) => setForm({ ...form, departmentCode: v })}
            onPickRow={(row) =>
              setForm((f) => ({
                ...f,
                departmentCode: row.departmentCode,
                departmentName: row.departmentName || '',
              }))
            }
            required
          />
          <PickerField
            label="Nhân viên phụ trách *"
            type="sysUser"
            name="agentCode"
            value={form.agentCode}
            onChange={(v) => setForm({ ...form, agentCode: v })}
            onPickRow={(row) =>
              setForm((f) => ({ ...f, agentCode: row.userCode, agentName: row.userName || '' }))
            }
            required
          />
          <PickerField
            label="SLA áp dụng (ID)"
            type="sla"
            name="slaid"
            value={form.slaid}
            onChange={(v) => setForm({ ...form, slaid: v })}
            onPickRow={(row) => setForm((f) => ({ ...f, slaid: String(row.id || ''), ticketDeadline: 'AUTO' }))}
          />
          <div>
            <label>Hạn xử lý (TicketDeadline) *</label>
            <input
              name="ticketDeadline"
              value={form.ticketDeadline}
              onChange={(e) => setForm({ ...form, ticketDeadline: e.target.value })}
              required
            />
          </div>
          <div style={{ gridColumn: '1 / -1' }}>
            <label>Nội dung chi tiết (TicketDetail)</label>
            <textarea
              name="ticketDetail"
              rows={3}
              value={form.ticketDetail}
              onChange={(e) => setForm({ ...form, ticketDetail: e.target.value })}
              placeholder="Mô tả chi tiết yêu cầu của khách hàng..."
            />
          </div>
        </div>

        <div className="section-h">
          <span>Người theo dõi / Phối hợp xử lý (ET_TicketFollower)</span>
          <div className="row">
            <button type="button" className="btn ghost xs" onClick={() => setFollowerPickOpen(true)}>
              + Chọn từ Popup Nhân viên
            </button>
            <button
              type="button"
              className="btn gray xs"
              onClick={() => setFollowers([...followers, { agentCode: '', agentName: '', followType: 'FOLLOWER' }])}
            >
              + Thêm dòng trống
            </button>
          </div>
        </div>
        <div className="table-wrap" style={{ marginBottom: 12 }}>
          <table>
            <thead>
              <tr>
                <th>Mã nhân viên</th>
                <th>Tên nhân viên</th>
                <th>Vai trò</th>
                <th>Xóa</th>
              </tr>
            </thead>
            <tbody>
              {followers.length === 0 && (
                <tr>
                  <td colSpan={4} className="muted center">
                    Chưa chọn người theo dõi thêm.
                  </td>
                </tr>
              )}
              {followers.map((fl, i) => (
                <tr key={i}>
                  <td>
                    <input
                      value={fl.agentCode}
                      onChange={(e) =>
                        setFollowers(followers.map((x, idx) => (idx === i ? { ...x, agentCode: e.target.value } : x)))
                      }
                    />
                  </td>
                  <td>
                    <input
                      value={fl.agentName}
                      onChange={(e) =>
                        setFollowers(followers.map((x, idx) => (idx === i ? { ...x, agentName: e.target.value } : x)))
                      }
                    />
                  </td>
                  <td>
                    <select
                      value={fl.followType}
                      onChange={(e) =>
                        setFollowers(followers.map((x, idx) => (idx === i ? { ...x, followType: e.target.value } : x)))
                      }
                    >
                      <option value="FOLLOWER">FOLLOWER</option>
                      <option value="CC">CC</option>
                    </select>
                  </td>
                  <td>
                    <button
                      type="button"
                      className="btn danger xs"
                      onClick={() => setFollowers(followers.filter((_, idx) => idx !== i))}
                    >
                      ×
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        <div className="section-h">
          <span>Tài liệu đính kèm (ET_TicketAttachFile)</span>
          <button
            type="button"
            className="btn ghost xs"
            onClick={() => setAttachFiles([...attachFiles, { fileName: '', filePath: '', fileType: 'PDF' }])}
          >
            + Thêm tệp
          </button>
        </div>
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Tên tệp</th>
                <th>Đường dẫn</th>
                <th>Loại</th>
                <th>Xóa</th>
              </tr>
            </thead>
            <tbody>
              {attachFiles.length === 0 && (
                <tr>
                  <td colSpan={4} className="muted center">
                    Chưa có tệp đính kèm.
                  </td>
                </tr>
              )}
              {attachFiles.map((af, i) => (
                <tr key={i}>
                  <td>
                    <input
                      placeholder="bien-ban.pdf"
                      value={af.fileName}
                      onChange={(e) =>
                        setAttachFiles(attachFiles.map((x, idx) => (idx === i ? { ...x, fileName: e.target.value } : x)))
                      }
                    />
                  </td>
                  <td>
                    <input
                      placeholder="/files/bien-ban.pdf"
                      value={af.filePath}
                      onChange={(e) =>
                        setAttachFiles(attachFiles.map((x, idx) => (idx === i ? { ...x, filePath: e.target.value } : x)))
                      }
                    />
                  </td>
                  <td>
                    <input
                      style={{ width: 90 }}
                      value={af.fileType}
                      onChange={(e) =>
                        setAttachFiles(attachFiles.map((x, idx) => (idx === i ? { ...x, fileType: e.target.value } : x)))
                      }
                    />
                  </td>
                  <td>
                    <button
                      type="button"
                      className="btn danger xs"
                      onClick={() => setAttachFiles(attachFiles.filter((_, idx) => idx !== i))}
                    >
                      ×
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </form>

      {followerPickOpen && (
        <PopupPickerModal
          type="sysUser"
          multi
          onClose={() => setFollowerPickOpen(false)}
          onSelect={(arr) => {
            const added = arr.map((u) => ({
              agentCode: getPropCI(u, 'userCode') || '',
              agentName: getPropCI(u, 'userName') || '',
              followType: 'FOLLOWER',
            }))
            setFollowers((prev) => [...prev, ...added])
          }}
        />
      )}
    </Modal>
  )
}

function EticketDetailModal({ ticketId, currentUser, onClose, onChanged }) {
  const [t, setT] = useState(null)
  const [wf, setWf] = useState(null)
  const [msg, setMsg] = useState(null)
  const [msgText, setMsgText] = useState('')
  const [msgType, setMsgType] = useState('NOTE')
  const [isIncoming, setIsIncoming] = useState(false)
  const [selectedMsgs, setSelectedMsgs] = useState([])
  const [mergePick, setMergePick] = useState(false)
  const [followerPick, setFollowerPick] = useState(false)
  const [assignPick, setAssignPick] = useState(false)
  const [splitModal, setSplitModal] = useState(null)
  const [transitionModal, setTransitionModal] = useState(null)

  const load = async () => {
    try {
      const [d, w] = await Promise.all([
        api.eticketGet(ticketId),
        api.eticketWorkflow(ticketId).catch(() => null),
      ])
      setT(d)
      setWf(w)
    } catch (e) {
      setMsg({ ok: false, text: e.message })
    }
  }
  useEffect(() => {
    load()
  }, [ticketId])

  const act = async (fn, okText) => {
    try {
      await fn()
      setMsg({ ok: true, text: okText })
      await load()
      onChanged(okText)
    } catch (e) {
      setMsg({ ok: false, text: e.message })
    }
  }

  const startTransition = (targetStatus) => {
    if (targetStatus === 'SOLVED') {
      const firstCode = wf?.resolutionCodes?.[0]?.resolutionCode || 'RES_FIXED_CONFIG'
      const firstCat = wf?.resolutionCodes?.[0]?.rootCauseCategory || 'USER_GUIDE'
      setTransitionModal({ targetStatus, resolutionCode: firstCode, rootCauseCode: firstCat, reason: '' })
      return
    }
    if (
      ['ONHOLD', 'ONHOLD_CUSTOMER', 'ONHOLD_3RD', 'ESCALATED', 'REOPENED', 'CANCEL', 'CANCELLED'].includes(
        targetStatus
      )
    ) {
      setTransitionModal({ targetStatus, resolutionCode: '', rootCauseCode: '', reason: '' })
      return
    }
    act(() => api.eticketTransition(ticketId, { targetStatus }), `Đã chuyển trạng thái sang ${targetStatus}.`)
  }

  const sendMessage = async () => {
    if (!msgText.trim()) return
    await act(
      () =>
        api.eticketAddMsg(ticketId, {
          convMessageType: msgType,
          detail: msgText.trim(),
          isIncoming,
          agentName: currentUser?.userName || 'Agent',
        }),
      'Đã gửi nội dung trao đổi.'
    )
    setMsgText('')
  }

  return (
    <Modal title={t ? `${t.ticketID} — ${t.ticketName}` : `Chi tiết ${ticketId}`} size="xl" onClose={onClose}>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      {!t ? (
        <div className="muted">Đang tải chi tiết phiếu hỗ trợ...</div>
      ) : (
        <>
          <WorkflowStepper steps={ET_WORKFLOW_STEPS} currentIdx={resolveEtStepIndex(t.ticketStatus)} />

          <div className="row" style={{ flexWrap: 'wrap', marginBottom: 10 }}>
            <SkyTicketStatusPill status={t.ticketStatus} />
            <StatusBadge value={t.ticketPriority} />
            <span className="pill">{t.ticketType}</span>
            {t.flagOutOfDate && <span className="badge danger">Quá hạn SLA</span>}
            {wf?.isPaused && <span className="badge info">SLA Tạm dừng ({wf.slaPausedMinutes}p)</span>}
            {wf?.slaWarningLevel && wf.slaWarningLevel !== 'NONE' && <StatusBadge value={wf.slaWarningLevel} />}
            <div className="sp" />
            <button
              type="button"
              className="btn ghost sm"
              onClick={() => api.exportTicketSlipPdf(ticketId).catch((e) => setMsg({ ok: false, text: e.message }))}
            >
              In / Tải PDF Phiếu
            </button>
            <button type="button" className="btn ghost sm" onClick={() => setAssignPick(true)}>
              Phân công
            </button>
            <button
              type="button"
              className="btn ghost sm"
              onClick={() => act(() => api.eticketCalcSla(ticketId, t.slaid), 'Đã tính lại thời gian xử lý SLA.')}
            >
              Tính SLA
            </button>
            <button type="button" className="btn ghost sm" onClick={() => setMergePick(true)}>
              Gộp phiếu
            </button>
            <button
              type="button"
              className="btn danger sm"
              onClick={async () => {
                if (!window.confirm(`Xóa eTicket ${ticketId}?`)) return
                await api.eticketDelete(ticketId, true)
                onClose()
                onChanged(`Đã xóa eTicket ${ticketId}`)
              }}
            >
              Xóa phiếu
            </button>
          </div>

          {wf?.allowedNextStatuses?.length > 0 && (
            <div className="filter-bar" style={{ padding: '8px 12px', marginBottom: 12 }}>
              <span style={{ fontWeight: 700, fontSize: 12, color: 'var(--brand)' }}>Chuyển bước quy trình:</span>
              {wf.allowedNextStatuses.map((st) => (
                <button
                  key={st}
                  type="button"
                  className={`btn xs ${
                    st === 'SOLVED'
                      ? 'success'
                      : st === 'ESCALATED' || st === 'REOPENED'
                      ? 'warning'
                      : st.startsWith('CANCEL')
                      ? 'danger'
                      : 'ghost'
                  }`}
                  onClick={() => startTransition(st)}
                >
                  → {st}
                </button>
              ))}
              {t.surveyToken && (
                <a
                  className="btn ghost xs"
                  style={{ marginLeft: 'auto' }}
                  href={`/survey/${t.surveyToken}`}
                  target="_blank"
                  rel="noreferrer"
                >
                  Link khảo sát CSAT/NPS ↗
                </a>
              )}
            </div>
          )}

          <div className="dl">
            <div className="dl-item">
              <span className="k">Khách hàng</span>
              <span className="v">
                {t.customerName || t.customerCodeSys} ({t.customerCode || t.customerCodeSys})
              </span>
            </div>
            <div className="dl-item">
              <span className="k">SĐT / Email</span>
              <span className="v">
                {t.customerPhoneNo || '—'} · {t.customerEmail || '—'}
              </span>
            </div>
            <div className="dl-item">
              <span className="k">Phòng ban / Agent</span>
              <span className="v">
                {t.departmentCode} · {t.agentName || t.agentCode}
              </span>
            </div>
            <div className="dl-item">
              <span className="k">Hạn xử lý SLA</span>
              <span className="v mono">
                {t.ticketDeadline || '—'} (SLA {t.slaLevel || '—'} · Pause {t.slaPausedMinutes || 0}p)
              </span>
            </div>
            {t.resolutionCode && (
              <div className="dl-item">
                <span className="k">Mã giải pháp / Nguyên nhân</span>
                <span className="v mono">
                  {t.resolutionCode} / {t.rootCauseCode || '—'}
                </span>
              </div>
            )}
          </div>

          {t.ticketDetail && (
            <div className="card" style={{ background: '#f9fafb', padding: 12, marginBottom: 12 }}>
              <b>Nội dung:</b> {t.ticketDetail}
            </div>
          )}

          <div className="section-h">
            <span>Lịch sử trao đổi &amp; Ghi chú ({t.messages?.length || 0})</span>
            {selectedMsgs.length > 0 && (
              <button
                type="button"
                className="btn warning xs"
                onClick={() => setSplitModal({ name: `${t.ticketName} (Tách)` })}
              >
                Tách {selectedMsgs.length} tin sang Ticket mới
              </button>
            )}
          </div>
          <div className="msg-list">
            {(t.messages || []).map((m) => (
              <div key={m.id} className={`msg-item ${m.convMessageType === 'NOTE' ? 'note' : ''} ${m.isPin ? 'pinned' : ''}`}>
                <div className="row" style={{ marginBottom: 4 }}>
                  <input
                    type="checkbox"
                    checked={selectedMsgs.includes(m.id)}
                    onChange={(e) =>
                      setSelectedMsgs((prev) =>
                        e.target.checked ? [...prev, m.id] : prev.filter((x) => x !== m.id)
                      )
                    }
                    title="Chọn để tách phiếu"
                  />
                  <b>{m.agentName || m.userId || 'Hệ thống'}</b>
                  <span className="pill">{m.convMessageType}</span>
                  {m.isPin && <span className="badge primary">Đã ghim</span>}
                  <span className="muted" style={{ fontSize: 11.5 }}>
                    {m.createDTimeUTC || ''}
                  </span>
                  <div className="sp" />
                  <button
                    type="button"
                    className="btn ghost xs"
                    onClick={() => act(() => api.eticketPinMsg(ticketId, m.id), 'Đã cập nhật ghim tin nhắn.')}
                  >
                    {m.isPin ? 'Bỏ ghim' : 'Ghim'}
                  </button>
                </div>
                <div>{m.detail}</div>
              </div>
            ))}
          </div>

          <div className="row" style={{ marginBottom: 14 }}>
            <select style={{ width: 120 }} value={msgType} onChange={(e) => setMsgType(e.target.value)}>
              <option value="NOTE">Ghi chú</option>
              <option value="EMAIL">Email</option>
              <option value="ZALO">Zalo</option>
              <option value="CALL">Cuộc gọi</option>
              <option value="CHAT">Chat</option>
            </select>
            <input
              style={{ flex: 1 }}
              value={msgText}
              onChange={(e) => setMsgText(e.target.value)}
              onKeyDown={(e) => e.key === 'Enter' && sendMessage()}
              placeholder="Nhập nội dung trao đổi hoặc ghi chú xử lý..."
            />
            <label className="row" style={{ margin: 0, whiteSpace: 'nowrap' }}>
              <input type="checkbox" checked={isIncoming} onChange={(e) => setIsIncoming(e.target.checked)} /> Khách gửi
            </label>
            <button type="button" className="btn sm" onClick={sendMessage}>
              Gửi
            </button>
          </div>

          <div className="section-h">
            <span>Người theo dõi ({t.followers?.length || 0})</span>
            <button type="button" className="btn ghost xs" onClick={() => setFollowerPick(true)}>
              + Thêm người theo dõi
            </button>
          </div>
          <div className="row" style={{ flexWrap: 'wrap', gap: 6 }}>
            {(t.followers || []).map((f) => (
              <span key={f.id} className="pill">
                {f.agentName || f.agentCode} ({f.followType})
                <button
                  type="button"
                  style={{ border: 'none', background: 'none', cursor: 'pointer', color: 'var(--danger)' }}
                  onClick={() => act(() => api.eticketDelFollower(ticketId, f.id), 'Đã gỡ người theo dõi.')}
                >
                  ×
                </button>
              </span>
            ))}
          </div>
        </>
      )}

      {followerPick && (
        <PopupPickerModal
          type="sysUser"
          onClose={() => setFollowerPick(false)}
          onSelect={(u) =>
            act(
              () =>
                api.eticketAddFollower(ticketId, {
                  agentCode: getPropCI(u, 'userCode'),
                  agentName: getPropCI(u, 'userName'),
                  followType: 'FOLLOWER',
                }),
              'Đã thêm người theo dõi.'
            )
          }
        />
      )}

      {assignPick && (
        <PopupPickerModal
          type="sysUser"
          title={`Phân công chuyên viên xử lý ${ticketId}`}
          onClose={() => setAssignPick(false)}
          onSelect={(u) => {
            const agentCode = getPropCI(u, 'userCode')
            const agentName = getPropCI(u, 'userName')
            const departmentCode = getPropCI(u, 'departmentCode') || t?.departmentCode
            act(
              () => api.eticketUpdate(ticketId, { agentCode, agentName, departmentCode }),
              `Đã phân công chuyên viên ${agentName || agentCode}.`
            )
          }}
        />
      )}

      {splitModal && (
        <Modal
          title="Tách tin nhắn sang Phiếu eTicket mới"
          top
          onClose={() => setSplitModal(null)}
          footer={
            <>
              <button type="button" className="btn gray" onClick={() => setSplitModal(null)}>
                Hủy
              </button>
              <button
                type="button"
                className="btn"
                disabled={!splitModal.name?.trim()}
                onClick={async () => {
                  const newName = splitModal.name.trim()
                  setSplitModal(null)
                  await act(() => api.eticketSplit(ticketId, selectedMsgs, newName), 'Đã tách thành phiếu eTicket mới!')
                  setSelectedMsgs([])
                }}
              >
                Xác nhận tách phiếu
              </button>
            </>
          }
        >
          <label htmlFor="split-ticket-name">Tiêu đề phiếu eTicket mới *</label>
          <input
            id="split-ticket-name"
            value={splitModal.name}
            onChange={(e) => setSplitModal({ ...splitModal, name: e.target.value })}
            autoFocus
          />
        </Modal>
      )}

      {mergePick && (
        <PopupPickerModal
          type="eticket"
          multi
          title={`Chọn các eTicket nguồn để gộp vào ${ticketId}`}
          onClose={() => setMergePick(false)}
          onSelect={(arr) => {
            const ids = arr.map((x) => getPropCI(x, 'ticketID')).filter((x) => x && x !== ticketId)
            if (ids.length > 0) act(() => api.eticketMerge(ticketId, ids), `Đã gộp ${ids.length} phiếu vào ${ticketId}.`)
          }}
        />
      )}

      {transitionModal && (
        <Modal
          title={`Chuyển trạng thái ${ticketId} → ${transitionModal.targetStatus}`}
          top
          onClose={() => setTransitionModal(null)}
          footer={
            <>
              <button type="button" className="btn gray" onClick={() => setTransitionModal(null)}>
                Hủy
              </button>
              <button
                type="button"
                className="btn"
                onClick={async () => {
                  const payload = { ...transitionModal }
                  setTransitionModal(null)
                  await act(
                    () => api.eticketTransition(ticketId, payload),
                    `Đã chuyển ${ticketId} sang ${payload.targetStatus}.`
                  )
                }}
              >
                Xác nhận chuyển trạng thái
              </button>
            </>
          }
        >
          {transitionModal.targetStatus === 'SOLVED' && (
            <div className="form-grid" style={{ marginBottom: 12 }}>
              <div>
                <label>Mã giải pháp (ResolutionCode) *</label>
                <select
                  value={transitionModal.resolutionCode}
                  onChange={(e) => {
                    const rc = (wf?.resolutionCodes || []).find((x) => x.resolutionCode === e.target.value)
                    setTransitionModal({
                      ...transitionModal,
                      resolutionCode: e.target.value,
                      rootCauseCode: rc?.rootCauseCategory || transitionModal.rootCauseCode,
                    })
                  }}
                >
                  {(wf?.resolutionCodes || []).map((r) => (
                    <option key={r.resolutionCode} value={r.resolutionCode}>
                      {r.resolutionCode} — {r.resolutionName}
                    </option>
                  ))}
                </select>
              </div>
              <div>
                <label>Mã nguyên nhân gốc (RootCauseCode) *</label>
                <input
                  value={transitionModal.rootCauseCode}
                  onChange={(e) => setTransitionModal({ ...transitionModal, rootCauseCode: e.target.value })}
                  required
                />
              </div>
            </div>
          )}
          <div>
            <label>
              Ghi chú / Lý do chuyển trạng thái{' '}
              {['REOPENED', 'CANCEL', 'CANCELLED'].includes(transitionModal.targetStatus) ? '*' : ''}
            </label>
            <textarea
              rows={3}
              value={transitionModal.reason}
              onChange={(e) => setTransitionModal({ ...transitionModal, reason: e.target.value })}
              placeholder="Nhập lý do chi tiết..."
              autoFocus
            />
          </div>
        </Modal>
      )}
    </Modal>
  )
}

function LegacyTicketsPanel({ initialLegacyId = null, initialQuery = '', onSwitchMode }) {
  const [rows, setRows] = useState([])
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [draft, setDraft] = useState({ status: '', q: initialQuery })
  const [applied, setApplied] = useState({ status: '', q: initialQuery })
  const [openId, setOpenId] = useState(initialLegacyId)
  const [showCreate, setShowCreate] = useState(false)
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)

  useEffect(() => {
    if (initialLegacyId) setOpenId(initialLegacyId)
  }, [initialLegacyId])

  useEffect(() => {
    if (initialQuery) {
      setDraft((d) => ({ ...d, q: initialQuery }))
      setApplied((a) => ({ ...a, q: initialQuery }))
    }
  }, [initialQuery])

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) setTimeout(() => setMsg(null), 4000)
  }

  const load = async (f = applied) => {
    setLoading(true)
    try {
      const r = await api.tickets({ status: f.status === '' ? undefined : f.status, q: f.q })
      setRows(r.items || [])
      setPage(1)
    } catch (e) {
      flash(false, e.message)
    } finally {
      setLoading(false)
    }
  }
  useEffect(() => {
    load(applied)
  }, [applied])

  const pagedRows = useMemo(() => rows.slice((page - 1) * pageSize, page * pageSize), [rows, page, pageSize])

  const exportLegacyRows = useMemo(
    () =>
      rows.map((t) => ({
        ...t,
        priorityText: LEGACY_PRIORITY[t.priority] || String(t.priority ?? ''),
        statusText: LEGACY_STATUS[t.status] || String(t.status ?? ''),
      })),
    [rows]
  )

  useVinaPageExport({
    screenKey: 'etickets-legacy',
    title: 'Phiếu hỗ trợ nhanh',
    primaryAction: { label: 'Thêm mới', onClick: () => setShowCreate(true) },
    onExportExcel: () =>
      api.exportTableXlsx({
        title: 'DANH SÁCH PHIẾU HỖ TRỢ NHANH CSKH',
        sheetName: 'PhieuHoTro',
        fileName: 'phieu-ho-tro-nhanh.xlsx',
        columns: [
          { header: 'Mã phiếu', key: 'code', width: 16 },
          { header: 'Tiêu đề', key: 'subject', width: 34 },
          { header: 'Khách hàng', key: 'customerName', width: 24 },
          { header: 'Kênh', key: 'channel', width: 14 },
          { header: 'Ưu tiên', key: 'priorityText', width: 14 },
          { header: 'Chuyên viên', key: 'agent', width: 20 },
          { header: 'Trạng thái', key: 'statusText', width: 16 },
        ],
        rows: exportLegacyRows,
      }),
    onExportPdf: () =>
      api.exportTablePdf({
        title: 'DANH SÁCH PHIẾU HỖ TRỢ NHANH CSKH',
        subtitle: `${exportLegacyRows.length} phiếu hỗ trợ`,
        fileName: 'phieu-ho-tro-nhanh.pdf',
        columns: [
          { header: 'Mã phiếu', key: 'code', width: 15 },
          { header: 'Tiêu đề', key: 'subject', width: 32 },
          { header: 'Khách hàng', key: 'customerName', width: 24 },
          { header: 'Kênh', key: 'channel', width: 12 },
          { header: 'Trạng thái', key: 'statusText', width: 16 },
        ],
        rows: exportLegacyRows,
      }),
  })

  return (
    <>
      <SkyCsSplitWorkspace
        filterTitle="Tìm kiếm"
        searchBusy={loading}
        onSearch={() => setApplied({ ...draft })}
        onReset={() => {
          const empty = { status: '', q: '' }
          setDraft(empty)
          setApplied(empty)
        }}
        page={page}
        pageSize={pageSize}
        total={rows.length}
        onPage={setPage}
        onPageSize={(ps) => {
          setPageSize(ps)
          setPage(1)
        }}
        toolbarLeft={
          <div className="sky-seg" role="group" aria-label="Chế độ danh sách phiếu">
            <button type="button" className="sky-seg-btn" onClick={() => onSwitchMode('v20')}>
              eTicket Đa kênh
            </button>
            <button type="button" className="sky-seg-btn active" onClick={() => onSwitchMode('legacy')}>
              Phiếu nhanh
            </button>
          </div>
        }
        banner={msg ? <Flash msg={msg} onClose={() => setMsg(null)} /> : null}
        filterFields={
          <>
            <SkyField label="Từ khóa">
              <input
                value={draft.q}
                onChange={(e) => setDraft({ ...draft, q: e.target.value })}
                placeholder="Mã / tiêu đề / khách..."
              />
            </SkyField>
            <SkyField label="Trạng thái">
              <select
                value={draft.status}
                onChange={(e) => setDraft({ ...draft, status: e.target.value })}
              >
                <option value="">Chọn</option>
                {LEGACY_STATUS.map((s, i) => (
                  <option key={i} value={i}>
                    {s}
                  </option>
                ))}
              </select>
            </SkyField>
          </>
        }
      >
        <table className="sky-grid">
          <thead>
            <tr>
              <th className="sky-col-stt-cell">STT</th>
              <th>Mã phiếu</th>
              <th>Tiêu đề</th>
              <th>Khách hàng</th>
              <th>Kênh</th>
              <th>Mức ưu tiên</th>
              <th>Người phụ trách</th>
              <th>Trạng thái</th>
            </tr>
          </thead>
          <tbody>
            {pagedRows.length === 0 && (
              <tr>
                <td colSpan={8} className="muted center" style={{ padding: 28 }}>
                  Chưa có phiếu hỗ trợ.
                </td>
              </tr>
            )}
            {pagedRows.map((t, idx) => (
              <tr key={t.id} {...clickableRowProps(() => setOpenId(t.id), `Mở phiếu ${t.code}`)}>
                <td className="sky-col-stt-cell">{(page - 1) * pageSize + idx + 1}</td>
                <td className="mono">
                  <button
                    type="button"
                    className="sky-id-link mono"
                    onClick={(e) => {
                      e.stopPropagation()
                      setOpenId(t.id)
                    }}
                  >
                    {t.code}
                  </button>
                </td>
                <td className="sky-cell-truncate">
                  {t.subject} {t.overdue && <span className="badge danger">SLA</span>}
                </td>
                <td>{t.customerName}</td>
                <td>{t.channel}</td>
                <td>
                  <span className="pill">{LEGACY_PRIORITY[t.priority] || t.priority}</span>
                </td>
                <td>{t.agent || '—'}</td>
                <td>
                  <span className="badge info">{LEGACY_STATUS[t.status] || t.status}</span>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </SkyCsSplitWorkspace>

      {showCreate && (
        <LegacyTicketCreateModal
          onClose={() => setShowCreate(false)}
          onSaved={() => {
            setShowCreate(false)
            flash(true, 'Đã tạo phiếu hỗ trợ mới.')
            load(applied)
          }}
        />
      )}
      {openId && <LegacyTicketDetailModal id={openId} onClose={() => setOpenId(null)} onChanged={() => load(applied)} />}
    </>
  )
}

function LegacyTicketCreateModal({ onClose, onSaved }) {
  const [cats, setCats] = useState([])
  const [f, setF] = useState({
    subject: '',
    description: '',
    customerName: '',
    customerPhone: '',
    customerEmail: '',
    channel: 0,
    priority: 1,
    categoryId: '',
  })
  const [err, setErr] = useState('')

  useEffect(() => {
    api.categories().then(setCats).catch(() => {})
  }, [])

  const save = async (e) => {
    e.preventDefault()
    if (!f.subject.trim() || !f.customerName.trim()) return setErr('Cần nhập Tiêu đề và Tên khách hàng.')
    try {
      await api.ticketCreate({
        ...f,
        channel: Number(f.channel),
        priority: Number(f.priority),
        categoryId: f.categoryId ? Number(f.categoryId) : null,
      })
      onSaved()
    } catch (ex) {
      setErr(ex.message)
    }
  }

  return (
    <Modal
      title="Tạo phiếu hỗ trợ nhanh"
      onClose={onClose}
      footer={
        <>
          <button type="button" className="btn gray" onClick={onClose}>
            Hủy
          </button>
          <button type="submit" form="lg-tk-form" className="btn">
            Tạo phiếu
          </button>
        </>
      }
    >
      <form id="lg-tk-form" onSubmit={save}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div style={{ gridColumn: '1 / -1' }}>
            <label>Tiêu đề *</label>
            <input value={f.subject} onChange={(e) => setF({ ...f, subject: e.target.value })} required />
          </div>
          <PickerField
            label="Khách hàng *"
            type="customer"
            value={f.customerName}
            onChange={(v) => setF({ ...f, customerName: v })}
            onPickRow={(r) =>
              setF((prev) => ({
                ...prev,
                customerName: r.customerName || '',
                customerPhone: r.phone || '',
                customerEmail: r.email || '',
              }))
            }
            required
          />
          <div>
            <label>SĐT</label>
            <input value={f.customerPhone} onChange={(e) => setF({ ...f, customerPhone: e.target.value })} />
          </div>
          <div>
            <label>Kênh</label>
            <select value={f.channel} onChange={(e) => setF({ ...f, channel: e.target.value })}>
              {LEGACY_CHANNELS.map((c, i) => (
                <option key={i} value={i}>
                  {c}
                </option>
              ))}
            </select>
          </div>
          <div>
            <label>Ưu tiên</label>
            <select value={f.priority} onChange={(e) => setF({ ...f, priority: e.target.value })}>
              {LEGACY_PRIORITY.map((p, i) => (
                <option key={i} value={i}>
                  {p}
                </option>
              ))}
            </select>
          </div>
          <div>
            <label>Danh mục</label>
            <select value={f.categoryId} onChange={(e) => setF({ ...f, categoryId: e.target.value })}>
              <option value="">—</option>
              {cats.map((c) => (
                <option key={c.id} value={c.id}>
                  {c.name}
                </option>
              ))}
            </select>
          </div>
          <div style={{ gridColumn: '1 / -1' }}>
            <label>Mô tả</label>
            <textarea rows={3} value={f.description} onChange={(e) => setF({ ...f, description: e.target.value })} />
          </div>
        </div>
      </form>
    </Modal>
  )
}

function LegacyTicketDetailModal({ id, onClose, onChanged }) {
  const [t, setT] = useState(null)
  const [agents, setAgents] = useState([])
  const [comment, setComment] = useState('')
  const [internal, setInternal] = useState(false)
  const [msg, setMsg] = useState(null)

  const load = () => api.ticketGet(id).then(setT)
  useEffect(() => {
    load()
    api.agents().then(setAgents).catch(() => {})
  }, [id])

  const act = async (fn) => {
    try {
      await fn()
      await load()
      onChanged()
    } catch (e) {
      setMsg({ ok: false, text: e.message })
    }
  }

  return (
    <Modal title={t ? `${t.code} — ${t.subject}` : 'Đang tải...'} size="wide" onClose={onClose}>
      <Flash msg={msg} onClose={() => setMsg(null)} />
      {t && (
        <>
          <div className="dl">
            <div className="dl-item">
              <span className="k">Khách hàng</span>
              <span className="v">
                {t.customerName} {t.customerPhone ? `· ${t.customerPhone}` : ''}
              </span>
            </div>
            <div className="dl-item">
              <span className="k">Kênh / Danh mục</span>
              <span className="v">
                {t.channelText} · {t.category || '—'}
              </span>
            </div>
            <div className="dl-item">
              <span className="k">Hạn SLA</span>
              <span className="v">{fmtDateTime(t.dueAt)}</span>
            </div>
          </div>
          <div className="row" style={{ marginBottom: 12 }}>
            <button
              type="button"
              className="btn ghost sm"
              onClick={() => api.exportTicketSlipPdf(id).catch((e) => setMsg({ ok: false, text: e.message }))}
            >
              In / Tải PDF Phiếu
            </button>
            <select
              aria-label="Trạng thái"
              style={{ width: 'auto' }}
              value={t.status}
              onChange={(e) => act(() => api.ticketSetStatus(id, Number(e.target.value)))}
            >
              {LEGACY_STATUS.map((s, i) => (
                <option key={i} value={i}>
                  {s}
                </option>
              ))}
            </select>
            <select
              aria-label="Mức ưu tiên"
              style={{ width: 'auto' }}
              value={t.priority}
              onChange={(e) => act(() => api.ticketSetPriority(id, Number(e.target.value)))}
            >
              {LEGACY_PRIORITY.map((p, i) => (
                <option key={i} value={i}>
                  {p}
                </option>
              ))}
            </select>
            <select
              aria-label="Chuyên viên xử lý"
              style={{ width: 'auto' }}
              value={t.agentId || ''}
              onChange={(e) => act(() => api.ticketAssign(id, e.target.value ? Number(e.target.value) : null))}
            >
              <option value="">— Phân công chuyên viên —</option>
              {agents.map((a) => (
                <option key={a.id} value={a.id}>
                  {a.name}
                </option>
              ))}
            </select>
            {t.status !== 3 && t.status !== 4 && (
              <button type="button" className="btn success sm" onClick={() => act(() => api.ticketSetStatus(id, 3))}>
                Giải quyết
              </button>
            )}
            {t.status !== 4 && (
              <button type="button" className="btn gray sm" onClick={() => act(() => api.ticketSetStatus(id, 4))}>
                Đóng phiếu
              </button>
            )}
          </div>
          <div className="msg-list">
            {(t.comments || []).map((c, i) => (
              <div key={i} className={`msg-item ${c.isInternal ? 'note' : ''}`}>
                <b>{c.author}</b> {c.isInternal && <span className="pill">Nội bộ</span>}{' '}
                <span className="muted" style={{ fontSize: 11.5 }}>
                  {fmtDateTime(c.createdAt)}
                </span>
                <div>{c.body}</div>
              </div>
            ))}
          </div>
          <div className="row">
            <input
              style={{ flex: 1 }}
              placeholder="Nhập bình luận..."
              value={comment}
              onChange={(e) => setComment(e.target.value)}
            />
            <label className="row" style={{ margin: 0 }}>
              <input type="checkbox" checked={internal} onChange={(e) => setInternal(e.target.checked)} /> Nội bộ
            </label>
            <button
              type="button"
              className="btn sm"
              onClick={async () => {
                if (!comment.trim()) return
                await act(() => api.ticketComment(id, { author: 'Agent', body: comment, isInternal: internal }))
                setComment('')
              }}
            >
              Gửi
            </button>
          </div>
        </>
      )}
    </Modal>
  )
}
