/**
 * EticketsPage.jsx — Quản lý Phiếu hỗ trợ eTicket Đa kênh theo chuẩn thương mại SkyCS.
 * - Cột tìm kiếm & lọc bên trái 248px có thể thu gọn + nút Tìm kiếm xanh #8e53b0 dính đáy.
 * - Dải tab đếm trạng thái 1-click phía trên lưới: Tất cả | Chưa xử lý | Đang xử lý | Quá hạn SLA | Đã giải quyết | Đã đóng.
 * - Lưới dữ liệu nền trắng thuần chuẩn DevExtreme (data-no-row-detail="true"):
 *   + Tạo eTicket, mã eTicket, bút sửa và nhấp đúp dòng điều hướng thẳng sang /etickets/new và /etickets/:ticketId (3-Pane Full-Page).
 */
import React, { useEffect, useMemo, useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { Pencil, Trash2 } from 'lucide-react'
import {
  api,
  exportRowsToCsv,
  fmtDateTime,
  ET_PRIORITIES,
  ET_STATUSES,
  LEGACY_CHANNELS,
  LEGACY_PRIORITY,
  LEGACY_STATUS,
} from '../api'
import {
  Flash,
  Modal,
  PickerField,
  StatusBadge,
  clickableRowProps,
} from '../components/UiKit'
import { SkyCsSplitWorkspace, SkyField } from '../components/SkyCsWorkspace'
import { VinaSavedViewsBar } from '../vinacore-ui'
import { useVinaPageExport } from '../vinacore-ui/components/VinaPageExportContext'

const ET_DEFAULT_SAVED_VIEWS = [
  { id: 'preset_et_sla_overdue', presetCode: 'TICKET_SLA_OVERDUE', name: 'Ticket Quá hạn SLA', filters: { statusTab: 'SLA', SlaOverdueOnly: true } },
  { id: 'preset_et_pending_approval_today', presetCode: 'PENDING_APPROVAL_TODAY', name: 'Phiếu chờ duyệt hôm nay', filters: { PendingApprovalToday: true, CreatedTodayOnly: true, TicketStatus: 'PENDING' } },
  { id: 'preset_et_urgent', presetCode: 'TICKET_URGENT', name: 'Ưu tiên Khẩn cấp', filters: { TicketPriority: 'URGENT' } },
  { id: 'preset_et_dept_cskh', presetCode: 'TICKET_DEPT_CSKH', name: 'Phòng CSKH', filters: { DepartmentCode: 'CSKH' } },
]

const LEGACY_DEFAULT_SAVED_VIEWS = [
  { id: 'lg_new', name: 'Phiếu Mới', filters: { status: '0' } },
  { id: 'lg_inprog', name: 'Đang xử lý', filters: { status: '1' } },
]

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
  departmentCode: true,
}

const ET_STATUS_OPTIONS_VI = [
  { value: 'OVERDUE', label: 'Quá hạn SLA' },
  { value: 'NEW', label: 'Mới tạo' },
  { value: 'OPEN', label: 'Tiếp nhận' },
  { value: 'ASSIGNED', label: 'Đã phân công' },
  { value: 'PROCESSING', label: 'Đang xử lý' },
  { value: 'ONHOLD', label: 'Chờ xử lý' },
  { value: 'ONHOLD_CUSTOMER', label: 'Chờ khách hàng' },
  { value: 'PENDING', label: 'Đang chờ' },
  { value: 'ESCALATED', label: 'Leo thang' },
  { value: 'REOPENED', label: 'Mở lại' },
  { value: 'SOLVED', label: 'Đã giải quyết' },
  { value: 'CLOSED', label: 'Đã đóng' },
  { value: 'CANCELLED', label: 'Đã hủy' },
]

const ET_PRIORITY_OPTIONS_VI = [
  { value: 'LOW', label: 'Thấp' },
  { value: 'NORMAL', label: 'Bình thường' },
  { value: 'HIGH', label: 'Cao' },
  { value: 'URGENT', label: 'Khẩn cấp' },
]

function isRowOverdue(row) {
  return Boolean(row?.flagOutOfDate) || String(row?.slaWarningLevel || '').toUpperCase() === 'BREACH_100'
}

function SkyTicketStatusPill({ status, overdue = false }) {
  const s = String(status || '').toUpperCase()
  let cls = 'open'
  let label = 'Tiếp nhận'
  if (s === 'NEW') { cls = 'open'; label = 'Mới tạo' }
  else if (s === 'OPEN' || s === 'ASSIGNED') { cls = 'open'; label = s === 'ASSIGNED' ? 'Đã phân công' : 'Tiếp nhận' }
  else if (s === 'PROCESSING') { cls = 'processing'; label = 'Đang xử lý' }
  else if (s.startsWith('ONHOLD') || s === 'PENDING') { cls = 'onhold'; label = 'Chờ xử lý' }
  else if (s === 'ESCALATED' || s === 'REOPENED') { cls = 'escalated'; label = s === 'ESCALATED' ? 'Leo thang' : 'Mở lại' }
  else if (s === 'SOLVED') { cls = 'solved'; label = 'Đã giải quyết' }
  else if (s === 'CLOSED' || s.startsWith('CANCEL')) { cls = 'closed'; label = s === 'CLOSED' ? 'Đã đóng' : 'Đã hủy' }
  else if (status) { label = String(status) }
  return (
    <span className="sky-status-stack">
      <span className={`sky-status-pill ${cls}`}>{label}</span>
      {overdue && <span className="sky-status-pill overdue">Quá hạn SLA</span>}
    </span>
  )
}

function isUnprocessedStatus(status) {
  const s = String(status || '').toUpperCase()
  return s === 'NEW' || s === 'OPEN' || s === 'ASSIGNED' || s === 'PENDING'
}

export default function EticketsPage({ currentUser }) {
  const nav = useNavigate()
  const [sp, setSp] = useSearchParams()
  const [tab, setTab] = useState(sp.get('tab') === 'legacy' ? 'legacy' : 'v20')
  const initialTicketId = sp.get('ticketId')
  const initialLegacyId = sp.get('legacyId') ? Number(sp.get('legacyId')) : null
  const initialQuery = sp.get('q') || ''
  const initialStatus = sp.get('status') || ''
  const openCreateFromQuery = sp.get('new') === '1'
  const createForCode = sp.get('createFor')
  const slaOnly = sp.get('sla') === 'breached'
  const initialAgent = sp.get('agent') || ''

  // Tương thích ngược các đường dẫn cũ (?ticketId=..., ?new=1, ?createFor=...) -> điều hướng toàn trang
  useEffect(() => {
    if (initialTicketId) {
      nav(`/etickets/${encodeURIComponent(initialTicketId)}`, { replace: true })
      return
    }
    if (openCreateFromQuery || createForCode) {
      const next = new URLSearchParams()
      if (createForCode) next.set('createFor', createForCode)
      if (sp.get('name')) next.set('name', sp.get('name'))
      if (sp.get('phone')) next.set('phone', sp.get('phone'))
      if (sp.get('email')) next.set('email', sp.get('email'))
      const qsStr = next.toString()
      nav(qsStr ? `/etickets/new?${qsStr}` : '/etickets/new', { replace: true })
    }
  }, [initialTicketId, openCreateFromQuery, createForCode, sp, nav])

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
      initialStatus={initialStatus}
      slaOnly={slaOnly}
      initialAgent={initialAgent}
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
  initialStatus = '',
  slaOnly = false,
  initialAgent = '',
  onSwitchMode,
}) {
  const nav = useNavigate()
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
    AgentCode: initialAgent,
  })
  const [applied, setApplied] = useState({
    DepartmentCode: '',
    TicketStatus: '',
    TicketName: '',
    TicketID: '',
    TicketPriority: '',
    AgentCode: initialAgent,
    PendingApprovalToday: false,
    CreatedTodayOnly: false,
    SlaOverdueOnly: false,
    VipOnly: false,
  })
  const [visibleCols, setVisibleCols] = useState(ET_DEFAULT_COLS)
  const [selectedIds, setSelectedIds] = useState([])
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)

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
      const apiFilter = {
        DepartmentCode: f.DepartmentCode || '',
        TicketStatus: f.PendingApprovalToday ? '' : (f.TicketStatus || ''),
        TicketName: f.TicketName || '',
        TicketID: f.TicketID || '',
        TicketPriority: f.TicketPriority || '',
        AgentCode: f.AgentCode || '',
      }
      const r = await api.etickets(apiFilter)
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
    let list = rows
    if (statusTab === 'UNPROCESSED') list = list.filter((r) => isUnprocessedStatus(r.ticketStatus))
    else if (statusTab === 'PROCESSING') {
      list = list.filter((r) => {
        const st = String(r.ticketStatus || '').toUpperCase()
        return st === 'PROCESSING' || st === 'ESCALATED' || st === 'REOPENED' || st.startsWith('ONHOLD')
      })
    } else if (statusTab === 'SLA') {
      list = list.filter((r) => r.flagOutOfDate || String(r.slaWarningLevel || '').toUpperCase() === 'BREACH_100')
    } else if (statusTab === 'SOLVED') {
      list = list.filter((r) => String(r.ticketStatus || '').toUpperCase() === 'SOLVED')
    } else if (statusTab === 'CLOSED') {
      list = list.filter((r) => {
        const st = String(r.ticketStatus || '').toUpperCase()
        return st === 'CLOSED' || st.startsWith('CANCEL')
      })
    }

    if (applied.PendingApprovalToday) {
      const now = new Date()
      const localDay = `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, '0')}-${String(now.getDate()).padStart(2, '0')}`
      const utcDay = now.toISOString().slice(0, 10)
      const pendingSet = new Set(['PENDING', 'ONHOLD', 'ONHOLD_CUSTOMER', 'ONHOLD_3RD', 'NEW', 'OPEN'])
      list = list.filter((r) => {
        const st = String(r.ticketStatus || '').toUpperCase()
        if (!pendingSet.has(st)) return false
        const created = String(r.createDTimeUTC || r.receptionDTimeUTC || '')
        return created.startsWith(localDay) || created.startsWith(utcDay)
      })
    }

    if (applied.VipOnly) {
      list = list.filter((r) =>
        String(r.tags || '').toLowerCase().includes('vip') ||
        String(r.departmentCode || '').toUpperCase() === 'VIP'
      )
    }

    return list
  }, [rows, statusTab, applied])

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

  const openTicketPage = (id) => nav(`/etickets/${encodeURIComponent(id)}`)

  useVinaPageExport({
    screenKey: 'etickets',
    title: 'Quản lý eTicket',
    primaryAction: { label: 'Tạo eTicket', onClick: () => nav('/etickets/new') },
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
        if (draft.TicketStatus === 'OVERDUE') {
          setStatusTab('SLA')
          setApplied({ ...draft, TicketStatus: '', PendingApprovalToday: false, CreatedTodayOnly: false, SlaOverdueOnly: true, VipOnly: false })
        } else {
          setApplied({ ...draft, PendingApprovalToday: false, CreatedTodayOnly: false, SlaOverdueOnly: false, VipOnly: false })
        }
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
        setApplied({ ...empty, PendingApprovalToday: false, CreatedTodayOnly: false, SlaOverdueOnly: false, VipOnly: false })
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
      savedViewsBar={
        <VinaSavedViewsBar
          appCode="minicskh"
          screenKey="etickets"
          currentFilters={{
            ...applied,
            ...(statusTab && statusTab !== 'ALL' ? { statusTab } : {}),
          }}
          defaultViews={ET_DEFAULT_SAVED_VIEWS}
          apiBaseUrl="/api/v1/views"
          onApplyView={(filters) => {
            if (!filters || Object.keys(filters).length === 0) {
              const empty = { DepartmentCode: '', TicketStatus: '', TicketName: '', TicketID: '', TicketPriority: '', AgentCode: '' }
              setDraft(empty)
              setApplied({ ...empty, PendingApprovalToday: false, CreatedTodayOnly: false, SlaOverdueOnly: false, VipOnly: false })
              setStatusTab('ALL')
              setPage(1)
              return
            }
            const nextDraft = {
              DepartmentCode: filters.DepartmentCode || '',
              TicketStatus: filters.PendingApprovalToday ? '' : (filters.TicketStatus || ''),
              TicketName: filters.TicketName || '',
              TicketID: filters.TicketID || '',
              TicketPriority: filters.TicketPriority || '',
              AgentCode: filters.AgentCode || '',
            }
            setDraft(nextDraft)
            setApplied({
              ...nextDraft,
              PendingApprovalToday: Boolean(filters.PendingApprovalToday),
              CreatedTodayOnly: Boolean(filters.CreatedTodayOnly),
              SlaOverdueOnly: Boolean(filters.SlaOverdueOnly),
              VipOnly: Boolean(filters.VipOnly),
            })
            setStatusTab(filters.SlaOverdueOnly ? 'SLA' : (filters.statusTab || 'ALL'))
            setPage(1)
          }}
          onResetFilters={() => {
            const empty = { DepartmentCode: '', TicketStatus: '', TicketName: '', TicketID: '', TicketPriority: '', AgentCode: '' }
            setDraft(empty)
            setApplied({ ...empty, PendingApprovalToday: false, CreatedTodayOnly: false, SlaOverdueOnly: false, VipOnly: false })
            setStatusTab('ALL')
            setPage(1)
          }}
        />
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
              <option value="">Tất cả trạng thái</option>
              {ET_STATUS_OPTIONS_VI.map((s) => (
                <option key={s.value} value={s.value}>
                  {s.label}
                </option>
              ))}
            </select>
          </SkyField>
          <SkyField label="Tên Ticket">
            <input
              value={draft.TicketName}
              onChange={(e) => setDraft({ ...draft, TicketName: e.target.value })}
              placeholder="Nhập tên phiếu"
            />
          </SkyField>
          <SkyField label="Mã Ticket">
            <input
              value={draft.TicketID}
              onChange={(e) => setDraft({ ...draft, TicketID: e.target.value })}
              placeholder="Nhập mã phiếu"
            />
          </SkyField>
          <SkyField label="Mức ưu tiên">
            <select
              value={draft.TicketPriority}
              onChange={(e) => setDraft({ ...draft, TicketPriority: e.target.value })}
            >
              <option value="">Tất cả mức ưu tiên</option>
              {ET_PRIORITY_OPTIONS_VI.map((p) => (
                <option key={p.value} value={p.value}>
                  {p.label}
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
      <table className="sky-grid" data-no-row-detail="true">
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
            const overdue = isRowOverdue(r)
            return (
              <tr
                key={r.ticketID}
                className={overdue ? 'sky-row-overdue' : undefined}
                {...clickableRowProps(
                  () => openTicketPage(r.ticketID),
                  `Mở không gian 3-Pane phiếu ${r.ticketID}`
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
                      title="Mở chi tiết & xử lý phiếu"
                      aria-label={`Xử lý ${r.ticketID}`}
                      onClick={() => openTicketPage(r.ticketID)}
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
                        openTicketPage(r.ticketID)
                      }}
                    >
                      {r.ticketID}
                    </button>
                  </td>
                )}
                {visibleCols.ticketName !== false && (
                  <td className="sky-cell-truncate" title={r.ticketName || ''}>
                    <span>{r.ticketName}</span>
                  </td>
                )}
                {visibleCols.customerName !== false && (
                  <td className="sky-cell-name" title={r.customerName || r.customerCodeSys || ''}>
                    {r.customerName || r.customerCode || r.customerCodeSys || '—'}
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
                    <SkyTicketStatusPill status={r.ticketStatus} overdue={overdue} />
                  </td>
                )}
                {visibleCols.ticketDeadline !== false && (
                  <td className={`mono${overdue ? ' sky-deadline-overdue' : ''}`}>
                    {r.ticketDeadline ? String(r.ticketDeadline).slice(0, 16) : '—'}
                  </td>
                )}
                {visibleCols.departmentCode !== false && <td>{r.departmentCode || '—'}</td>}
              </tr>
            )
          })}
        </tbody>
      </table>
    </SkyCsSplitWorkspace>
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
        savedViewsBar={
          <VinaSavedViewsBar
            appCode="minicskh"
            screenKey="etickets_legacy"
            currentFilters={applied}
            defaultViews={LEGACY_DEFAULT_SAVED_VIEWS}
            apiBaseUrl="/api/v1/views"
            onApplyView={(filters) => {
              const next = { status: filters?.status ?? '', q: filters?.q ?? '' }
              setDraft(next)
              setApplied(next)
              setPage(1)
            }}
            onResetFilters={() => {
              const empty = { status: '', q: '' }
              setDraft(empty)
              setApplied(empty)
              setPage(1)
            }}
          />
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
        <table className="sky-grid" data-no-row-detail="true">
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
    api.categories().then(setCats).catch((e) => setErr(e?.message || 'Không tải được danh mục phiếu.'))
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
    api.agents().then(setAgents).catch((e) => setMsg({ ok: false, text: e?.message || 'Không tải được danh sách tổng đài viên.' }))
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
