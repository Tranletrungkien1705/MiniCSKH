import React, { useCallback, useEffect, useMemo, useState } from 'react'
import {
  Activity,
  AlertTriangle,
  Award,
  CheckCircle2,
  Clock,
  GitBranch,
  History,
  Layers,
  Play,
  RefreshCw,
  SlidersHorizontal,
  Sparkles,
  UserCheck,
  Users,
  X,
  Zap,
} from 'lucide-react'
import { apiFetch, fmtDateTime, fmtNum, qs } from '../api'
import { RoundRobinConfig } from '../components/RoundRobinConfig'
import {
  VinaAuditDiffDrawer,
  VinaEmptyState,
  VinaFloatingBulkBar,
  VinaKpiStrip,
  VinaListToolbar,
  VinaSavedViewsBar,
  VinaSkeletonTable,
} from '../vinacore-ui'

const FIELD_LABELS = {
  advisorCode: 'Mã tư vấn viên',
  fullName: 'Họ tên tư vấn viên',
  onlineStatus: 'Trạng thái trực tuyến',
  weight: 'Trọng số (Weight)',
  maxCapacity: 'Công suất tối đa',
  activeLoad: 'Số phiếu đang xử lý',
  assignedTodayCount: 'Số phiếu đã nhận hôm nay',
  lastAssignedUtc: 'Lần phân bổ gần nhất',
  ticketCode: 'Mã phiếu eTicket',
  queueName: 'Hàng đợi phân bổ',
  queueCode: 'Mã hàng đợi',
  effectiveScore: 'Điểm tải hiệu dụng',
  queuedForOverflow: 'Chuyển tuyến tràn tải',
  overflowSupervisor: 'Giám sát nhận tràn tải',
  overflowCount: 'Số lần tràn tải',
  availableAdvisors: 'TVV sẵn sàng',
}

const DEFAULT_SAVED_VIEWS = [
  { id: 'sr_online', name: 'TVV Online sẵn sàng', filters: { tab: 'advisors', statusFilter: 'Online', skillFilter: 'ALL' } },
  { id: 'sr_vip', name: 'Kỹ năng Khiếu nại VIP', filters: { tab: 'advisors', statusFilter: 'ALL', skillFilter: 'Khiếu nại VIP' } },
  { id: 'sr_warranty', name: 'Kỹ năng Kỹ thuật bảo hành', filters: { tab: 'advisors', statusFilter: 'ALL', skillFilter: 'Kỹ thuật bảo hành' } },
  { id: 'sr_busy_away', name: 'Đang Bận / Vắng mặt', filters: { tab: 'advisors', statusFilter: 'Busy', skillFilter: 'ALL' } },
  { id: 'sr_queues', name: 'Tổng quan 6 Hàng đợi', filters: { tab: 'queues', statusFilter: 'ALL', skillFilter: 'ALL' } },
]

const STATUS_META = {
  Online: { label: 'Online', bg: '#dcfce7', color: '#15803d', border: '#bbf7d0', dot: '#16a34a' },
  Busy: { label: 'Bận', bg: '#fef3c7', color: '#b45309', border: '#fde68a', dot: '#d97706' },
  Away: { label: 'Vắng mặt', bg: '#f1f5f9', color: '#475569', border: '#cbd5e1', dot: '#64748b' },
}

const PRIORITY_META = {
  URGENT: { label: 'Khẩn cấp', bg: '#fef2f2', color: '#b91c1c', border: '#fecaca' },
  HIGH: { label: 'Cao', bg: '#fffbeb', color: '#b45309', border: '#fde68a' },
  NORMAL: { label: 'Tiêu chuẩn', bg: '#eff6ff', color: '#1d4ed8', border: '#bfdbfe' },
}

function getLoadColor(pct) {
  if (pct >= 85) return '#dc2626'
  if (pct >= 60) return '#d97706'
  return '#00703c'
}

export default function SkillRoutingPage() {
  const [activeTab, setActiveTab] = useState('advisors') // 'advisors' | 'queues' | 'assignments'
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [flash, setFlash] = useState(null)

  const [summary, setSummary] = useState({
    onlineAdvisors: 0,
    busyAdvisors: 0,
    awayAdvisors: 0,
    totalAdvisors: 0,
    avgLoadPct: 0,
    autoDispatchedToday: 0,
    avgDispatchMs: 0,
    overloadedQueues: 0,
    totalQueues: 6,
    totalOverflowCount: 0,
  })
  const [advisors, setAdvisors] = useState([])
  const [skills, setSkills] = useState([])
  const [queues, setQueues] = useState([])
  const [assignments, setAssignments] = useState([])
  const [audits, setAudits] = useState([])

  // Filters
  const [searchQ, setSearchQ] = useState('')
  const [skillFilter, setSkillFilter] = useState('ALL')
  const [statusFilter, setStatusFilter] = useState('ALL')
  const [overflowOnly, setOverflowOnly] = useState(false)

  // Selection for VinaFloatingBulkBar
  const [selectedAdvisorIds, setSelectedAdvisorIds] = useState([])

  // Edit advisor modal
  const [editAdvisor, setEditAdvisor] = useState(null)
  const [editDraft, setEditDraft] = useState({
    onlineStatus: 'Online',
    weight: 3,
    maxCapacity: 8,
    activeLoad: 0,
    note: '',
  })

  // Interactive Live Dispatch Simulator drawer/panel
  const [simOpen, setSimOpen] = useState(false)
  const [simForm, setSimForm] = useState({
    queueId: 'q-vip',
    ticketCode: '',
    ticketTitle: 'Khách VIP phản ánh chậm phản hồi bảo hành',
    customerName: 'Nguyễn Hoàng Minh Anh',
    priority: 'URGENT',
    strictCapacity: false,
  })
  const [simResult, setSimResult] = useState(null)
  const [simError, setSimError] = useState('')

  // Audit Diff Drawer
  const [auditDrawer, setAuditDrawer] = useState({
    open: false,
    title: 'Nhật ký Audit Phân bổ Phiếu theo Kỹ năng',
    subtitle: '',
    entries: [],
  })

  const notify = (ok, text) => {
    setFlash({ ok, text })
    window.setTimeout(() => {
      setFlash((cur) => (cur?.text === text ? null : cur))
    }, 6000)
  }

  const loadAll = useCallback(async () => {
    setLoading(true)
    try {
      const advParams = {
        q: activeTab === 'advisors' ? searchQ : '',
        skill: skillFilter !== 'ALL' ? skillFilter : '',
        status: statusFilter !== 'ALL' ? statusFilter : '',
      }
      const asgParams = {
        limit: 50,
        overflowOnly: overflowOnly ? 'true' : '',
      }
      const [sumRes, advRes, qRes, asgRes] = await Promise.all([
        apiFetch('/skill-routing/summary'),
        apiFetch(`/skill-routing/advisors${qs(advParams)}`),
        apiFetch('/skill-routing/queues'),
        apiFetch(`/skill-routing/assignments${qs(asgParams)}`),
      ])
      if (sumRes) setSummary(sumRes)
      setAdvisors(advRes?.items || [])
      if (advRes?.skills?.length) setSkills(advRes.skills)
      setQueues(qRes?.items || [])
      setAssignments(asgRes?.items || [])
      setAudits(asgRes?.audits || [])
    } catch (e) {
      notify(false, e?.message || 'Không tải được dữ liệu Phân bổ Phiếu theo Kỹ năng.')
    } finally {
      setLoading(false)
    }
  }, [activeTab, searchQ, skillFilter, statusFilter, overflowOnly])

  useEffect(() => {
    loadAll()
  }, [loadAll])

  const openAuditDrawer = (title, subtitle, filteredEntries) => {
    const src = filteredEntries && filteredEntries.length > 0 ? filteredEntries : audits
    const entries = src.map((a) => ({
      id: a.id,
      actionLabel: `${a.actionLabel} (${a.entityCode})`,
      actor: a.actor,
      actorRole: a.actorRole,
      timestamp: a.createdAtUtc,
      note: a.note,
      before: a.before,
      after: a.after,
    }))
    setAuditDrawer({ open: true, title, subtitle, entries })
  }

  const openSimulatorForQueue = (queue) => {
    setSimForm({
      queueId: queue?.id || queues[0]?.id || 'q-vip',
      ticketCode: '',
      ticketTitle: queue ? `Phiếu mới thuộc ${queue.name}` : 'Yêu cầu hỗ trợ khách hàng ưu tiên',
      customerName: 'Nguyễn Hoàng Minh Anh',
      priority: queue?.priority || 'HIGH',
      strictCapacity: false,
    })
    setSimResult(null)
    setSimError('')
    setSimOpen(true)
  }

  const handleQuickStatusToggle = async (advisor, nextStatus) => {
    setBusy(true)
    try {
      const res = await apiFetch(`/skill-routing/advisors/${encodeURIComponent(advisor.id)}/status`, {
        method: 'POST',
        body: {
          onlineStatus: nextStatus,
          note: `Chuyển nhanh trạng thái ${advisor.fullName} từ ${advisor.onlineStatus} sang ${nextStatus}`,
        },
      })
      notify(true, `Đã chuyển ${res.advisor.fullName} sang trạng thái ${STATUS_META[res.advisor.onlineStatus]?.label || res.advisor.onlineStatus}.`)
      await loadAll()
    } catch (e) {
      notify(false, e?.message || 'Không đổi được trạng thái tư vấn viên.')
    } finally {
      setBusy(false)
    }
  }

  const openEditAdvisorModal = (adv) => {
    setEditAdvisor(adv)
    setEditDraft({
      onlineStatus: adv.onlineStatus,
      weight: adv.weight,
      maxCapacity: adv.maxCapacity,
      activeLoad: adv.activeLoad,
      note: '',
    })
  }

  const handleSaveAdvisor = async (e) => {
    e.preventDefault()
    if (!editAdvisor) return
    setBusy(true)
    try {
      const res = await apiFetch(`/skill-routing/advisors/${encodeURIComponent(editAdvisor.id)}/status`, {
        method: 'POST',
        body: {
          onlineStatus: editDraft.onlineStatus,
          weight: Number(editDraft.weight),
          maxCapacity: Number(editDraft.maxCapacity),
          activeLoad: Number(editDraft.activeLoad),
          note: editDraft.note,
        },
      })
      setEditAdvisor(null)
      notify(true, `Đã cập nhật hồ sơ ${res.advisor.fullName} (Trọng số ${res.advisor.weight}, Công suất ${res.advisor.maxCapacity}) & ghi Audit Diff.`)
      await loadAll()
    } catch (err) {
      notify(false, err?.message || 'Không cập nhật được hồ sơ tư vấn viên.')
    } finally {
      setBusy(false)
    }
  }

  const handleBulkStatus = async (targetStatus) => {
    if (selectedAdvisorIds.length === 0) return
    setBusy(true)
    try {
      const res = await apiFetch('/skill-routing/advisors/batch-status', {
        method: 'POST',
        body: {
          ids: selectedAdvisorIds,
          onlineStatus: targetStatus,
          note: `Chuyển trạng thái hàng loạt sang ${STATUS_META[targetStatus]?.label || targetStatus} từ thanh tác vụ nhanh`,
        },
      })
      setSelectedAdvisorIds([])
      notify(true, `Đã chuyển ${res.updatedCount} tư vấn viên sang trạng thái ${STATUS_META[targetStatus]?.label || targetStatus}.`)
      await loadAll()
    } catch (e) {
      notify(false, e?.message || 'Cập nhật hàng loạt thất bại.')
    } finally {
      setBusy(false)
    }
  }

  const handleSimulateDispatch = async (e) => {
    e.preventDefault()
    setBusy(true)
    setSimError('')
    try {
      const res = await apiFetch(`/skill-routing/queues/${encodeURIComponent(simForm.queueId)}/simulate-dispatch`, {
        method: 'POST',
        body: {
          ticketCode: simForm.ticketCode.trim() || null,
          ticketTitle: simForm.ticketTitle.trim() || null,
          customerName: simForm.customerName.trim() || null,
          priority: simForm.priority,
          strictCapacity: simForm.strictCapacity,
        },
      })
      setSimResult(res)
      if (res.queuedForOverflow) {
        notify(true, `Hàng đợi đã đầy tải — phiếu ${res.assignment?.ticketCode} chuyển tuyến tràn tải tới ${res.overflowSupervisor}.`)
      } else {
        notify(true, `Đã phân bổ ${res.assignment?.ticketCode} cho ${res.chosenAdvisor?.fullName} (${res.latencyMs}ms).`)
      }
      await loadAll()
    } catch (err) {
      setSimError(err?.message || 'Phân bổ phiếu thất bại.')
      notify(false, err?.message || 'Phân bổ phiếu thất bại.')
    } finally {
      setBusy(false)
    }
  }

  const kpiItems = useMemo(
    () => [
      {
        key: 'online_advisors',
        label: 'Tổng tư vấn viên Online',
        value: `${summary.onlineAdvisors} / ${summary.totalAdvisors}`,
        subtext: `${summary.busyAdvisors} Bận · ${summary.awayAdvisors} Vắng mặt`,
        tone: 'brand',
        icon: <UserCheck size={16} />,
        onClick: () => {
          setActiveTab('advisors')
          setStatusFilter('Online')
        },
      },
      {
        key: 'avg_load',
        label: 'Tỷ lệ tải trung bình',
        value: `${summary.avgLoadPct}%`,
        delta: summary.avgLoadPct >= 80 ? 'Tải cao' : 'Cân bằng tốt',
        deltaType: summary.avgLoadPct >= 80 ? 'down' : 'up',
        tone: summary.avgLoadPct >= 80 ? 'warning' : 'success',
        icon: <Activity size={16} />,
        onClick: () => setActiveTab('advisors'),
      },
      {
        key: 'dispatched_today',
        label: 'Phiếu phân bổ tự động hôm nay',
        value: fmtNum(summary.autoDispatchedToday),
        subtext: 'Weighted Skill Round-Robin',
        tone: 'brand',
        icon: <Zap size={16} />,
        onClick: () => setActiveTab('assignments'),
      },
      {
        key: 'avg_ms',
        label: 'Thời gian phân bổ TB',
        value: `${summary.avgDispatchMs} ms`,
        delta: '< 50ms SLA',
        deltaType: 'up',
        tone: 'success',
        icon: <Clock size={16} />,
        onClick: () => setActiveTab('assignments'),
      },
      {
        key: 'overloaded_queues',
        label: 'Hàng đợi quá tải',
        value: `${summary.overloadedQueues} / ${summary.totalQueues}`,
        delta: summary.totalOverflowCount > 0 ? `${summary.totalOverflowCount} tràn tải` : 'Không tràn tải',
        deltaType: summary.overloadedQueues > 0 ? 'down' : 'up',
        tone: summary.overloadedQueues > 0 ? 'danger' : 'success',
        icon: <AlertTriangle size={16} />,
        onClick: () => setActiveTab('queues'),
      },
    ],
    [summary]
  )

  const currentFilters = useMemo(
    () => ({ tab: activeTab, statusFilter, skillFilter, q: searchQ, overflowOnly }),
    [activeTab, statusFilter, skillFilter, searchQ, overflowOnly]
  )

  const applySavedView = (filters) => {
    if (!filters || Object.keys(filters).length === 0) {
      setSearchQ('')
      setStatusFilter('ALL')
      setSkillFilter('ALL')
      setOverflowOnly(false)
      return
    }
    if (filters.tab) setActiveTab(filters.tab)
    if (filters.statusFilter !== undefined) setStatusFilter(filters.statusFilter)
    if (filters.skillFilter !== undefined) setSkillFilter(filters.skillFilter)
    if (filters.q !== undefined) setSearchQ(filters.q)
    if (filters.overflowOnly !== undefined) setOverflowOnly(Boolean(filters.overflowOnly))
  }

  const toggleSelectAdvisor = (id) => {
    setSelectedAdvisorIds((prev) => (prev.includes(id) ? prev.filter((x) => x !== id) : [...prev, id]))
  }

  const filteredQueues = useMemo(() => {
    if (!searchQ.trim()) return queues
    const kw = searchQ.trim().toLowerCase()
    return queues.filter(
      (q) =>
        q.name.toLowerCase().includes(kw) ||
        q.queueCode.toLowerCase().includes(kw) ||
        q.requiredSkill.toLowerCase().includes(kw) ||
        q.overflowSupervisor.toLowerCase().includes(kw)
    )
  }, [queues, searchQ])

  const filteredAssignments = useMemo(() => {
    if (!searchQ.trim()) return assignments
    const kw = searchQ.trim().toLowerCase()
    return assignments.filter(
      (a) =>
        a.ticketCode.toLowerCase().includes(kw) ||
        a.ticketTitle.toLowerCase().includes(kw) ||
        a.customerName.toLowerCase().includes(kw) ||
        a.assignedAdvisorName.toLowerCase().includes(kw) ||
        a.queueName.toLowerCase().includes(kw)
    )
  }, [assignments, searchQ])

  const selectedQueueObj = useMemo(
    () => queues.find((q) => q.id === simForm.queueId) || queues[0] || null,
    [queues, simForm.queueId]
  )

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 14, paddingBottom: 72, minWidth: 0, maxWidth: '100%' }}>
      {/* Header Banner */}
      <div
        className="card"
        style={{
          marginBottom: 0,
          display: 'flex',
          flexWrap: 'wrap',
          justifyContent: 'space-between',
          alignItems: 'center',
          gap: 12,
        }}
      >
        <div style={{ minWidth: 0, flex: '1 1 280px' }}>
          <div style={{ display: 'flex', alignItems: 'center', gap: 8, flexWrap: 'wrap' }}>
            <span
              style={{
                display: 'inline-flex',
                alignItems: 'center',
                gap: 6,
                fontSize: 12,
                fontWeight: 700,
                color: '#00703c',
                background: '#ecfdf5',
                border: '1px solid #a7f3d0',
                padding: '3px 10px',
                borderRadius: 999,
              }}
            >
              <Sparkles size={13} /> Điều phối Thông minh · Weighted Round-Robin
            </span>
            <h2 style={{ margin: 0, fontSize: 18, fontWeight: 700, color: '#0f172a' }}>
              Phân bổ Phiếu theo Kỹ năng &amp; Trọng số Tư vấn viên
            </h2>
          </div>
          <p className="muted" style={{ margin: '4px 0 0', fontSize: 13 }}>
            Khớp thẻ kỹ năng bắt buộc → tính điểm tải hiệu dụng <code>(ActiveLoad / MaxCapacity) / Weight</code> + phá hòa Round-Robin theo thời gian rảnh lâu nhất, tự động chuyển tuyến tràn tải khi hết công suất.
          </p>
        </div>

        <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap', alignItems: 'center' }}>
          <button
            type="button"
            className="btn ghost sm"
            disabled={busy}
            onClick={() => openAuditDrawer('Nhật ký Audit Phân bổ Phiếu theo Kỹ năng', `${audits.length} thay đổi gần nhất`, audits)}
          >
            <History size={15} /> Nhật ký Audit Diff ({audits.length})
          </button>
          <button
            type="button"
            className="btn sm"
            style={{ background: '#00703c', color: '#fff', borderColor: '#00703c' }}
            disabled={busy}
            onClick={() => openSimulatorForQueue(queues[0])}
          >
            <Play size={15} /> Mô phỏng &amp; Phân bổ Phiếu trực tiếp
          </button>
        </div>
      </div>

      {flash && (
        <div className={`flash ${flash.ok ? 'ok' : 'err'}`} role="status" style={{ marginBottom: 0 }}>
          <span>{flash.text}</span>
          <button type="button" className="btn xs gray" onClick={() => setFlash(null)} aria-label="Đóng thông báo">
            <X size={13} />
          </button>
        </div>
      )}

      {/* 1. VinaKpiStrip */}
      <VinaKpiStrip items={kpiItems} loading={loading && advisors.length === 0} />

      {/* Tabs */}
      <div
        style={{ display: 'flex', gap: 8, borderBottom: '1px solid #e2e8f0', paddingBottom: 8, flexWrap: 'wrap' }}
        role="tablist"
        aria-label="Phân hệ điều phối theo kỹ năng"
      >
        <button
          type="button"
          role="tab"
          aria-selected={activeTab === 'advisors'}
          className={`btn sm ${activeTab === 'advisors' ? '' : 'ghost'}`}
          style={activeTab === 'advisors' ? { background: '#00703c', color: '#fff', borderColor: '#00703c' } : undefined}
          onClick={() => setActiveTab('advisors')}
        >
          <Users size={15} /> Tư vấn viên &amp; Ma trận Kỹ năng ({advisors.length})
        </button>
        <button
          type="button"
          role="tab"
          aria-selected={activeTab === 'queues'}
          className={`btn sm ${activeTab === 'queues' ? '' : 'ghost'}`}
          style={activeTab === 'queues' ? { background: '#00703c', color: '#fff', borderColor: '#00703c' } : undefined}
          onClick={() => {
            setActiveTab('queues')
            setSelectedAdvisorIds([])
          }}
        >
          <Layers size={15} /> Hàng đợi Phân bổ ({queues.length})
        </button>
        <button
          type="button"
          role="tab"
          aria-selected={activeTab === 'assignments'}
          className={`btn sm ${activeTab === 'assignments' ? '' : 'ghost'}`}
          style={activeTab === 'assignments' ? { background: '#00703c', color: '#fff', borderColor: '#00703c' } : undefined}
          onClick={() => {
            setActiveTab('assignments')
            setSelectedAdvisorIds([])
          }}
        >
          <GitBranch size={15} /> Lịch sử Phân bổ &amp; Chấm điểm ({assignments.length})
        </button>
        <button
          type="button"
          role="tab"
          aria-selected={activeTab === 'roundrobin'}
          className={`btn sm ${activeTab === 'roundrobin' ? '' : 'ghost'}`}
          style={activeTab === 'roundrobin' ? { background: '#00703c', color: '#fff', borderColor: '#00703c' } : undefined}
          onClick={() => {
            setActiveTab('roundrobin')
            setSelectedAdvisorIds([])
          }}
        >
          <SlidersHorizontal size={15} /> Cấu hình Round-Robin &amp; No-Show
        </button>
      </div>

      {/* 2. VinaSavedViewsBar */}
      <VinaSavedViewsBar
        appCode="minicskh"
        screenKey="skill_routing"
        currentFilters={currentFilters}
        defaultViews={DEFAULT_SAVED_VIEWS}
        onApplyView={applySavedView}
        onResetFilters={() => applySavedView({})}
        apiBaseUrl="/api/v1/saved-views"
      />

      {/* 3. VinaListToolbar */}
      {activeTab !== 'roundrobin' && (
      <VinaListToolbar
        searchValue={searchQ}
        onSearchChange={setSearchQ}
        searchPlaceholder={
          activeTab === 'advisors'
            ? 'Tìm mã TVV, họ tên, tổ đội, kỹ năng...'
            : activeTab === 'queues'
              ? 'Tìm mã hàng đợi, kỹ năng yêu cầu, giám sát tràn tải...'
              : 'Tìm mã phiếu eTicket, khách hàng, tư vấn viên được gán...'
        }
        filters={
          activeTab === 'advisors'
            ? [
                { key: 'ALL', label: 'Tất cả trạng thái', active: statusFilter === 'ALL', onClick: () => setStatusFilter('ALL') },
                { key: 'Online', label: 'Online', count: summary.onlineAdvisors, active: statusFilter === 'Online', onClick: () => setStatusFilter('Online') },
                { key: 'Busy', label: 'Bận', count: summary.busyAdvisors, active: statusFilter === 'Busy', onClick: () => setStatusFilter('Busy') },
                { key: 'Away', label: 'Vắng mặt', count: summary.awayAdvisors, active: statusFilter === 'Away', onClick: () => setStatusFilter('Away') },
              ]
            : activeTab === 'assignments'
              ? [
                  { key: 'ALL', label: 'Tất cả quyết định', active: !overflowOnly, onClick: () => setOverflowOnly(false) },
                  { key: 'OVF', label: 'Chỉ phiếu tràn tải', active: overflowOnly, onClick: () => setOverflowOnly(true) },
                ]
              : []
        }
        extra={
          <div style={{ display: 'flex', gap: 6, flexWrap: 'wrap', alignItems: 'center' }}>
            {activeTab === 'advisors' && (
              <select
                aria-label="Lọc theo kỹ năng"
                value={skillFilter}
                onChange={(e) => setSkillFilter(e.target.value)}
                style={{ fontSize: 13, padding: '6px 10px', borderRadius: 8, border: '1px solid #cbd5e1', background: '#fff' }}
              >
                <option value="ALL">Mọi kỹ năng ({skills.length || 5})</option>
                {skills.map((s) => (
                  <option key={s} value={s}>{s}</option>
                ))}
              </select>
            )}
            <button type="button" className="btn ghost sm" onClick={loadAll} disabled={loading} title="Làm mới dữ liệu">
              <RefreshCw size={14} /> Làm mới
            </button>
          </div>
        }
        primaryAction={{
          label: 'Mô phỏng Phân bổ',
          icon: <Play size={14} />,
          onClick: () => openSimulatorForQueue(queues[0]),
        }}
      />
      )}

      {/* TAB 1: ADVISORS & SKILL MATRIX */}
      {activeTab === 'advisors' && (
        <div className="card" style={{ marginBottom: 0 }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 10, flexWrap: 'wrap', gap: 8 }}>
            <strong style={{ fontSize: 15, color: '#0f172a' }}>Ma trận Kỹ năng, Trọng số &amp; Tải Tư vấn viên ({advisors.length})</strong>
            <span className="muted" style={{ fontSize: 12.5 }}>
              Tích chọn nhiều tư vấn viên để chuyển Online/Bận hàng loạt qua thanh nổi bên dưới.
            </span>
          </div>

          {loading ? (
            <VinaSkeletonTable rows={8} columns={8} />
          ) : advisors.length === 0 ? (
            <VinaEmptyState
              title="Không có tư vấn viên khớp bộ lọc"
              description="Thử xóa từ khóa tìm kiếm hoặc chọn lại trạng thái / kỹ năng khác."
            />
          ) : (
            <div style={{ overflowX: 'auto', maxWidth: '100%' }}>
              <table className="tbl" style={{ width: '100%', fontSize: 13 }}>
                <thead>
                  <tr>
                    <th style={{ width: 34 }}>
                      <input
                        type="checkbox"
                        aria-label="Chọn tất cả tư vấn viên"
                        checked={advisors.length > 0 && selectedAdvisorIds.length === advisors.length}
                        onChange={(e) => setSelectedAdvisorIds(e.target.checked ? advisors.map((a) => a.id) : [])}
                      />
                    </th>
                    <th>Tư vấn viên</th>
                    <th>Kỹ năng đảm nhiệm</th>
                    <th>Trạng thái</th>
                    <th>Trọng số</th>
                    <th>Tải / Công suất</th>
                    <th>CSAT &amp; SLA</th>
                    <th>Thao tác</th>
                  </tr>
                </thead>
                <tbody>
                  {advisors.map((adv) => {
                    const checked = selectedAdvisorIds.includes(adv.id)
                    const st = STATUS_META[adv.onlineStatus] || STATUS_META.Away
                    const pct = adv.maxCapacity > 0 ? Math.round((adv.activeLoad / adv.maxCapacity) * 100) : 100
                    const effScore = ((adv.maxCapacity > 0 ? adv.activeLoad / adv.maxCapacity : 1) / Math.max(1, adv.weight)).toFixed(4)
                    return (
                      <tr key={adv.id}>
                        <td>
                          <input
                            type="checkbox"
                            aria-label={`Chọn tư vấn viên ${adv.fullName}`}
                            checked={checked}
                            onChange={() => toggleSelectAdvisor(adv.id)}
                          />
                        </td>
                        <td>
                          <div style={{ fontWeight: 700, color: '#0f172a' }}>{adv.fullName}</div>
                          <div className="muted" style={{ fontSize: 12 }}>
                            <span className="mono">{adv.advisorCode}</span> · {adv.teamName}
                          </div>
                        </td>
                        <td>
                          <div style={{ display: 'flex', flexWrap: 'wrap', gap: 4 }}>
                            {adv.skills.map((sk) => (
                              <span
                                key={sk}
                                style={{
                                  fontSize: 11.5,
                                  fontWeight: 600,
                                  padding: '2px 8px',
                                  borderRadius: 999,
                                  background: '#f0fdf4',
                                  color: '#166534',
                                  border: '1px solid #bbf7d0',
                                  whiteSpace: 'nowrap',
                                }}
                              >
                                {sk}
                              </span>
                            ))}
                          </div>
                        </td>
                        <td>
                          <span
                            style={{
                              display: 'inline-flex',
                              alignItems: 'center',
                              gap: 6,
                              fontSize: 12,
                              fontWeight: 700,
                              padding: '3px 9px',
                              borderRadius: 999,
                              background: st.bg,
                              color: st.color,
                              border: `1px solid ${st.border}`,
                              whiteSpace: 'nowrap',
                            }}
                          >
                            <span style={{ width: 7, height: 7, borderRadius: '50%', background: st.dot }} />
                            {st.label}
                          </span>
                        </td>
                        <td className="tabular-nums">
                          <div style={{ fontWeight: 700, color: '#0f172a' }}>W = {adv.weight}/5</div>
                          <div className="muted" style={{ fontSize: 11.5 }}>Điểm: {effScore}</div>
                        </td>
                        <td style={{ minWidth: 140 }}>
                          <div className="tabular-nums" style={{ display: 'flex', justifyContent: 'space-between', fontSize: 12, marginBottom: 4 }}>
                            <strong>{adv.activeLoad} / {adv.maxCapacity}</strong>
                            <span style={{ color: getLoadColor(pct), fontWeight: 700 }}>{pct}%</span>
                          </div>
                          <div style={{ height: 7, borderRadius: 999, background: '#e2e8f0', overflow: 'hidden' }}>
                            <div
                              style={{
                                width: `${Math.min(100, pct)}%`,
                                height: '100%',
                                background: getLoadColor(pct),
                                borderRadius: 999,
                                transition: 'width 0.25s ease',
                              }}
                            />
                          </div>
                          <div className="muted" style={{ fontSize: 11, marginTop: 3 }}>
                            Hôm nay: {adv.assignedTodayCount} phiếu
                          </div>
                        </td>
                        <td className="tabular-nums" style={{ whiteSpace: 'nowrap' }}>
                          <div style={{ fontWeight: 700, color: '#0f172a' }}>★ {adv.avgCsat.toFixed(2)}</div>
                          <div className="muted" style={{ fontSize: 11.5 }}>SLA {adv.slaCompliancePct.toFixed(1)}%</div>
                        </td>
                        <td>
                          <div style={{ display: 'flex', gap: 4, flexWrap: 'wrap' }}>
                            <button
                              type="button"
                              className="btn xs ghost"
                              disabled={busy}
                              title="Chuyển nhanh trạng thái"
                              onClick={() => handleQuickStatusToggle(adv, adv.onlineStatus === 'Online' ? 'Busy' : 'Online')}
                            >
                              {adv.onlineStatus === 'Online' ? 'Đặt Bận' : 'Bật Online'}
                            </button>
                            <button
                              type="button"
                              className="btn xs ghost"
                              disabled={busy}
                              title="Chỉnh trọng số & công suất"
                              onClick={() => openEditAdvisorModal(adv)}
                            >
                              <SlidersHorizontal size={13} /> Cấu hình
                            </button>
                          </div>
                        </td>
                      </tr>
                    )
                  })}
                </tbody>
              </table>
            </div>
          )}
        </div>
      )}

      {/* TAB 2: 6 ROUTING QUEUES */}
      {activeTab === 'queues' && (
        <div className="card" style={{ marginBottom: 0 }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 12, flexWrap: 'wrap', gap: 8 }}>
            <strong style={{ fontSize: 15, color: '#0f172a' }}>6 Hàng đợi Phân bổ Phiếu CSKH ({filteredQueues.length})</strong>
            <span className="muted" style={{ fontSize: 12.5 }}>
              Bấm &ldquo;Mô phỏng phân bổ&rdquo; trên từng hàng đợi để kiểm thử điểm số từng tư vấn viên ứng viên.
            </span>
          </div>

          {loading ? (
            <VinaSkeletonTable rows={6} columns={5} />
          ) : filteredQueues.length === 0 ? (
            <VinaEmptyState title="Không tìm thấy hàng đợi khớp từ khóa" description="Thử nhập lại mã hoặc tên hàng đợi." />
          ) : (
            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(min(100%, 340px), 1fr))', gap: 12 }}>
              {filteredQueues.map((q) => {
                const prio = PRIORITY_META[q.priority] || PRIORITY_META.NORMAL
                return (
                  <div
                    key={q.id}
                    style={{
                      border: `1px solid ${q.isOverloaded ? '#fca5a5' : '#e2e8f0'}`,
                      background: q.isOverloaded ? '#fef2f2' : '#ffffff',
                      borderRadius: 12,
                      padding: 14,
                      display: 'flex',
                      flexDirection: 'column',
                      gap: 10,
                    }}
                  >
                    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', gap: 8 }}>
                      <div>
                        <div className="mono muted" style={{ fontSize: 11.5 }}>{q.queueCode}</div>
                        <div style={{ fontWeight: 700, fontSize: 15, color: '#0f172a' }}>{q.name}</div>
                      </div>
                      <span
                        style={{
                          fontSize: 11.5,
                          fontWeight: 700,
                          padding: '2px 8px',
                          borderRadius: 999,
                          background: prio.bg,
                          color: prio.color,
                          border: `1px solid ${prio.border}`,
                          whiteSpace: 'nowrap',
                        }}
                      >
                        {prio.label} · SLA {q.slaTargetMinutes}p
                      </span>
                    </div>

                    <div style={{ display: 'flex', gap: 6, flexWrap: 'wrap', alignItems: 'center', fontSize: 12.5 }}>
                      <span style={{ padding: '2px 8px', borderRadius: 999, background: '#ecfdf5', color: '#00703c', fontWeight: 700, border: '1px solid #a7f3d0' }}>
                        Kỹ năng: {q.requiredSkill}
                      </span>
                      {q.isOverloaded ? (
                        <span style={{ padding: '2px 8px', borderRadius: 999, background: '#fee2e2', color: '#b91c1c', fontWeight: 700 }}>
                          Quá tải · Tràn tuyến
                        </span>
                      ) : (
                        <span style={{ padding: '2px 8px', borderRadius: 999, background: '#eff6ff', color: '#1d4ed8', fontWeight: 600 }}>
                          {q.availableAdvisorsCount}/{q.matchedAdvisorsCount} TVV sẵn sàng
                        </span>
                      )}
                    </div>

                    <div>
                      <div className="tabular-nums" style={{ display: 'flex', justifyContent: 'space-between', fontSize: 12, marginBottom: 4 }}>
                        <span className="muted">Tải nhóm Online: <strong>{q.currentLoad}/{q.totalCapacity}</strong></span>
                        <strong style={{ color: getLoadColor(q.utilizationPct) }}>{q.utilizationPct}%</strong>
                      </div>
                      <div style={{ height: 7, borderRadius: 999, background: '#e2e8f0', overflow: 'hidden' }}>
                        <div
                          style={{
                            width: `${Math.min(100, q.utilizationPct)}%`,
                            height: '100%',
                            background: getLoadColor(q.utilizationPct),
                            borderRadius: 999,
                          }}
                        />
                      </div>
                    </div>

                    <div className="muted" style={{ fontSize: 12 }}>
                      Giám sát tràn tải: <strong style={{ color: '#334155' }}>{q.overflowSupervisor}</strong>
                    </div>

                    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: 8, paddingTop: 4, borderTop: '1px solid #f1f5f9', flexWrap: 'wrap' }}>
                      <span className="muted tabular-nums" style={{ fontSize: 12 }}>
                        Đã phân bổ: <strong>{q.dispatchedCount}</strong> · Tràn tải: <strong>{q.overflowCount}</strong>
                      </span>
                      <button
                        type="button"
                        className="btn xs"
                        style={{ background: '#00703c', color: '#fff', borderColor: '#00703c' }}
                        disabled={busy}
                        onClick={() => openSimulatorForQueue(q)}
                      >
                        <Play size={13} /> Mô phỏng phân bổ
                      </button>
                    </div>
                  </div>
                )
              })}
            </div>
          )}
        </div>
      )}

      {/* TAB 3: ASSIGNMENTS & AUDIT HISTORY */}
      {activeTab === 'assignments' && (
        <div className="card" style={{ marginBottom: 0 }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 10, flexWrap: 'wrap', gap: 8 }}>
            <strong style={{ fontSize: 15, color: '#0f172a' }}>Lịch sử Quyết định Phân bổ gần đây ({filteredAssignments.length})</strong>
            <span className="muted" style={{ fontSize: 12.5 }}>
              Lưu vết đầy đủ bảng chấm điểm ứng viên, độ trễ xử lý (ms) và Audit Diff trước/sau.
            </span>
          </div>

          {loading ? (
            <VinaSkeletonTable rows={6} columns={7} />
          ) : filteredAssignments.length === 0 ? (
            <VinaEmptyState title="Chưa có lịch sử phân bổ khớp bộ lọc" description="Chạy Mô phỏng & Phân bổ Phiếu trực tiếp để xem quyết định mới." />
          ) : (
            <div style={{ overflowX: 'auto', maxWidth: '100%' }}>
              <table className="tbl" style={{ width: '100%', fontSize: 13 }}>
                <thead>
                  <tr>
                    <th>Phiếu eTicket</th>
                    <th>Hàng đợi &amp; Kỹ năng</th>
                    <th>Người nhận phân bổ</th>
                    <th>Điểm hiệu dụng</th>
                    <th>Lý do chọn</th>
                    <th>Thời gian</th>
                    <th>Audit</th>
                  </tr>
                </thead>
                <tbody>
                  {filteredAssignments.map((a) => (
                    <tr key={a.id}>
                      <td>
                        <div className="mono" style={{ fontWeight: 700, color: '#0f172a' }}>{a.ticketCode}</div>
                        <div style={{ fontSize: 12 }}>{a.customerName}</div>
                      </td>
                      <td>
                        <div style={{ fontWeight: 600 }}>{a.queueName}</div>
                        <div className="muted" style={{ fontSize: 11.5 }}>{a.requiredSkill}</div>
                      </td>
                      <td>
                        {a.queuedForOverflow ? (
                          <span
                            style={{
                              display: 'inline-flex',
                              alignItems: 'center',
                              gap: 4,
                              padding: '2px 8px',
                              borderRadius: 999,
                              background: '#fef2f2',
                              color: '#b91c1c',
                              border: '1px solid #fecaca',
                              fontSize: 12,
                              fontWeight: 700,
                            }}
                          >
                            <AlertTriangle size={12} /> Tràn tải → {a.overflowTarget || a.assignedAdvisorName}
                          </span>
                        ) : (
                          <div>
                            <div style={{ fontWeight: 700, color: '#00703c' }}>{a.assignedAdvisorName}</div>
                            <div className="mono muted" style={{ fontSize: 11.5 }}>{a.assignedAdvisorCode}</div>
                          </div>
                        )}
                      </td>
                      <td className="tabular-nums" style={{ whiteSpace: 'nowrap' }}>
                        <strong>{Number(a.effectiveScore).toFixed(4)}</strong>
                        <div className="muted" style={{ fontSize: 11.5 }}>{a.latencyMs} ms</div>
                      </td>
                      <td style={{ fontSize: 12.5, maxWidth: 320 }}>{a.decisionReason}</td>
                      <td className="muted tabular-nums" style={{ fontSize: 12, whiteSpace: 'nowrap' }}>
                        {fmtDateTime(a.createdAtUtc)}
                      </td>
                      <td>
                        <button
                          type="button"
                          className="btn xs ghost"
                          onClick={() => {
                            const matched = audits.filter((au) => au.entityId === a.assignedAdvisorId || au.entityId === a.queueId || au.actionLabel.includes(a.ticketCode))
                            openAuditDrawer(`Audit Diff · ${a.ticketCode}`, `${a.queueName} → ${a.assignedAdvisorName}`, matched)
                          }}
                        >
                          <History size={13} /> Diff
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      )}

      {/* TAB 4: ROUND-ROBIN POLICIES, NO-SHOW & FAIRNESS */}
      {activeTab === 'roundrobin' && (
        <RoundRobinConfig
          queues={queues}
          onDispatched={loadAll}
          onNotify={notify}
        />
      )}

      {/* 4. VinaFloatingBulkBar */}
      <VinaFloatingBulkBar
        selectedCount={selectedAdvisorIds.length}
        totalCount={advisors.length}
        unitLabel="tư vấn viên"
        onClearSelection={() => setSelectedAdvisorIds([])}
        onSelectAll={() => setSelectedAdvisorIds(advisors.map((a) => a.id))}
        actions={[
          { key: 'bulk_online', label: 'Chuyển Online hàng loạt', variant: 'primary', loading: busy, onClick: () => handleBulkStatus('Online') },
          { key: 'bulk_busy', label: 'Chuyển Bận hàng loạt', variant: 'secondary', loading: busy, onClick: () => handleBulkStatus('Busy') },
          { key: 'bulk_away', label: 'Đặt Vắng mặt', variant: 'danger', loading: busy, onClick: () => handleBulkStatus('Away') },
        ]}
      />

      {/* Interactive Live Weighted Dispatch Simulator Drawer/Modal */}
      {simOpen && (
        <div
          className="vc-modal-backdrop"
          role="dialog"
          aria-modal="true"
          aria-label="Mô phỏng và Phân bổ Phiếu trực tiếp"
          onClick={() => setSimOpen(false)}
          style={{ justifyContent: 'flex-end', alignItems: 'stretch', padding: 0 }}
        >
          <div
            className="vc-modal"
            onClick={(e) => e.stopPropagation()}
            style={{
              width: 'min(100vw, 680px)',
              maxWidth: '100vw',
              height: '100dvh',
              maxHeight: '100dvh',
              borderRadius: 0,
              margin: 0,
              overflowY: 'auto',
              display: 'flex',
              flexDirection: 'column',
              gap: 14,
              padding: 18,
            }}
          >
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', gap: 10, borderBottom: '1px solid #e2e8f0', paddingBottom: 12 }}>
              <div>
                <span style={{ fontSize: 11.5, fontWeight: 700, color: '#00703c', textTransform: 'uppercase', letterSpacing: 0.4 }}>
                  Weighted Skill-Based Round-Robin Engine
                </span>
                <h3 style={{ margin: '2px 0 0', fontSize: 17, color: '#0f172a' }}>
                  Mô phỏng &amp; Phân bổ Phiếu trực tiếp
                </h3>
              </div>
              <button type="button" className="btn xs ghost" onClick={() => setSimOpen(false)} aria-label="Đóng bảng mô phỏng">
                <X size={16} /> Đóng
              </button>
            </div>

            <form onSubmit={handleSimulateDispatch} style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
              <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                Hàng đợi tiếp nhận *
                <select
                  value={simForm.queueId}
                  onChange={(e) => {
                    const q = queues.find((x) => x.id === e.target.value)
                    setSimForm((p) => ({
                      ...p,
                      queueId: e.target.value,
                      priority: q?.priority || p.priority,
                    }))
                  }}
                  style={{ fontSize: 16, padding: '7px 10px', borderRadius: 8, border: '1px solid #cbd5e1', background: '#fff' }}
                >
                  {queues.map((q) => (
                    <option key={q.id} value={q.id}>
                      {q.name} — Kỹ năng: {q.requiredSkill} ({q.availableAdvisorsCount} TVV sẵn sàng)
                    </option>
                  ))}
                </select>
              </label>

              {selectedQueueObj && (
                <div style={{ background: '#f8fafc', border: '1px solid #e2e8f0', borderRadius: 8, padding: 10, fontSize: 12.5, display: 'flex', flexWrap: 'wrap', gap: 10, justifyContent: 'space-between' }}>
                  <span>Kỹ năng bắt buộc: <strong>{selectedQueueObj.requiredSkill}</strong></span>
                  <span>SLA mục tiêu: <strong>{selectedQueueObj.slaTargetMinutes} phút</strong></span>
                  <span>Tràn tải: <strong>{selectedQueueObj.overflowSupervisor}</strong></span>
                </div>
              )}

              <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(180px, 1fr))', gap: 10 }}>
                <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                  Mã phiếu (để trống tự sinh)
                  <input
                    type="text"
                    value={simForm.ticketCode}
                    onChange={(e) => setSimForm((p) => ({ ...p, ticketCode: e.target.value }))}
                    placeholder="VD: ET-2612-8899"
                    style={{ fontSize: 16, padding: '6px 10px', borderRadius: 8, border: '1px solid #cbd5e1' }}
                  />
                </label>
                <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                  Khách hàng
                  <input
                    type="text"
                    value={simForm.customerName}
                    onChange={(e) => setSimForm((p) => ({ ...p, customerName: e.target.value }))}
                    style={{ fontSize: 16, padding: '6px 10px', borderRadius: 8, border: '1px solid #cbd5e1' }}
                  />
                </label>
              </div>

              <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                Tiêu đề phiếu yêu cầu
                <input
                  type="text"
                  value={simForm.ticketTitle}
                  onChange={(e) => setSimForm((p) => ({ ...p, ticketTitle: e.target.value }))}
                  style={{ fontSize: 16, padding: '6px 10px', borderRadius: 8, border: '1px solid #cbd5e1' }}
                />
              </label>

              <label style={{ display: 'flex', alignItems: 'center', gap: 8, fontSize: 13, cursor: 'pointer' }}>
                <input
                  type="checkbox"
                  checked={simForm.strictCapacity}
                  onChange={(e) => setSimForm((p) => ({ ...p, strictCapacity: e.target.checked }))}
                />
                <span>Chế độ kiểm soát trần tải nghiêm ngặt (trả HTTP 409 thay vì tự chuyển tràn tải nếu mọi TVV đều đầy)</span>
              </label>

              <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8 }}>
                <button type="button" className="btn ghost sm" onClick={() => setSimOpen(false)}>Đóng</button>
                <button
                  type="submit"
                  className="btn sm"
                  style={{ background: '#00703c', color: '#fff', borderColor: '#00703c' }}
                  disabled={busy}
                >
                  <Zap size={15} /> {busy ? 'Đang tính toán...' : 'Chạy thuật toán & Phân bổ ngay'}
                </button>
              </div>
            </form>

            {simError && (
              <div style={{ background: '#fef2f2', border: '1px solid #fecaca', color: '#b91c1c', borderRadius: 10, padding: 12, fontSize: 13 }}>
                <strong>Cảnh báo tràn tải:</strong> {simError}
              </div>
            )}

            {simResult && (
              <div style={{ display: 'flex', flexDirection: 'column', gap: 12, borderTop: '1px solid #e2e8f0', paddingTop: 12 }}>
                {simResult.queuedForOverflow ? (
                  <div style={{ background: '#fff7ed', border: '1px solid #fed7aa', borderRadius: 10, padding: 12 }}>
                    <div style={{ display: 'flex', alignItems: 'center', gap: 6, color: '#c2410c', fontWeight: 700, fontSize: 14 }}>
                      <AlertTriangle size={16} /> Chuyển tuyến Tràn tải (Overflow Queue)
                    </div>
                    <div style={{ fontSize: 13, marginTop: 4, color: '#7c2d12' }}>
                      Phiếu <strong>{simResult.assignment?.ticketCode}</strong> được định tuyến tới Giám sát: <strong>{simResult.overflowSupervisor}</strong> ({simResult.latencyMs}ms).
                    </div>
                    <div className="muted" style={{ fontSize: 12, marginTop: 4 }}>{simResult.assignment?.decisionReason}</div>
                  </div>
                ) : (
                  <div style={{ background: '#ecfdf5', border: '1px solid #a7f3d0', borderRadius: 10, padding: 12 }}>
                    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: 6 }}>
                      <div style={{ display: 'flex', alignItems: 'center', gap: 6, color: '#00703c', fontWeight: 700, fontSize: 14.5 }}>
                        <Award size={17} /> Tư vấn viên được chọn: {simResult.chosenAdvisor?.fullName} ({simResult.chosenAdvisor?.advisorCode})
                      </div>
                      <span className="mono" style={{ fontSize: 12, fontWeight: 700, color: '#15803d' }}>
                        {simResult.latencyMs} ms
                      </span>
                    </div>
                    <div style={{ fontSize: 12.5, marginTop: 6, color: '#14532d' }}>
                      {simResult.assignment?.decisionReason}
                    </div>
                    <div style={{ display: 'flex', gap: 10, flexWrap: 'wrap', marginTop: 8, fontSize: 12 }}>
                      <span>Phiếu: <strong>{simResult.assignment?.ticketCode}</strong></span>
                      <span>Tải mới: <strong>{simResult.chosenAdvisor?.activeLoad}/{simResult.chosenAdvisor?.maxCapacity}</strong></span>
                      <span>Trọng số: <strong>{simResult.chosenAdvisor?.weight}/5</strong></span>
                    </div>
                  </div>
                )}

                <div>
                  <strong style={{ fontSize: 13.5, color: '#0f172a', display: 'block', marginBottom: 8 }}>
                    Bảng chấm điểm toàn bộ Tư vấn viên ứng viên ({simResult.candidates?.length || 0})
                  </strong>
                  <div style={{ overflowX: 'auto' }}>
                    <table className="tbl" style={{ width: '100%', fontSize: 12.5 }}>
                      <thead>
                        <tr>
                          <th>Tư vấn viên</th>
                          <th>Trọng số</th>
                          <th>Tải hiện tại</th>
                          <th>Điểm hiệu dụng</th>
                          <th>Kết luận</th>
                        </tr>
                      </thead>
                      <tbody>
                        {(simResult.candidates || []).map((c) => (
                          <tr key={c.advisorId} style={c.isWinner ? { background: '#f0fdf4' } : undefined}>
                            <td>
                              <div style={{ fontWeight: 700, color: c.isWinner ? '#00703c' : '#0f172a' }}>
                                {c.isWinner ? '★ ' : ''}{c.fullName}
                              </div>
                              <div className="muted" style={{ fontSize: 11.5 }}>{c.advisorCode} · {c.onlineStatus}</div>
                            </td>
                            <td className="tabular-nums" style={{ fontWeight: 700 }}>W = {c.weight}</td>
                            <td style={{ minWidth: 100 }}>
                              <div className="tabular-nums" style={{ fontSize: 11.5 }}>{c.activeLoad}/{c.maxCapacity} ({c.loadRatioPct}%)</div>
                              <div style={{ height: 5, borderRadius: 999, background: '#e2e8f0', overflow: 'hidden', marginTop: 3 }}>
                                <div style={{ width: `${Math.min(100, c.loadRatioPct)}%`, height: '100%', background: getLoadColor(c.loadRatioPct) }} />
                              </div>
                            </td>
                            <td className="mono tabular-nums" style={{ fontWeight: 700 }}>{Number(c.effectiveScore).toFixed(4)}</td>
                            <td style={{ fontSize: 11.5 }}>
                              {c.isWinner ? (
                                <span style={{ color: '#15803d', fontWeight: 700, display: 'inline-flex', alignItems: 'center', gap: 4 }}>
                                  <CheckCircle2 size={13} /> {c.reason}
                                </span>
                              ) : (
                                <span className="muted">{c.reason}</span>
                              )}
                            </td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </div>
              </div>
            )}
          </div>
        </div>
      )}

      {/* Modal: Edit Advisor Weight / MaxCapacity / Status */}
      {editAdvisor && (
        <div className="vc-modal-backdrop" role="dialog" aria-modal="true" aria-label="Cấu hình Tư vấn viên" onClick={() => setEditAdvisor(null)}>
          <div className="vc-modal" style={{ maxWidth: 480, width: 'calc(100vw - 24px)' }} onClick={(e) => e.stopPropagation()}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 12 }}>
              <div>
                <h3 style={{ margin: 0, fontSize: 16 }}>Cấu hình Phân bổ · {editAdvisor.fullName}</h3>
                <div className="muted" style={{ fontSize: 12 }}>{editAdvisor.advisorCode} · {editAdvisor.teamName}</div>
              </div>
              <button type="button" className="btn xs ghost" onClick={() => setEditAdvisor(null)}>Đóng</button>
            </div>
            <form onSubmit={handleSaveAdvisor} style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
              <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                Trạng thái trực tuyến
                <select
                  value={editDraft.onlineStatus}
                  onChange={(e) => setEditDraft((p) => ({ ...p, onlineStatus: e.target.value }))}
                  style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                >
                  <option value="Online">Online (Sẵn sàng nhận phiếu)</option>
                  <option value="Busy">Busy (Đang bận)</option>
                  <option value="Away">Away (Vắng mặt)</option>
                </select>
              </label>
              <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: 10 }}>
                <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                  Trọng số (1–5)
                  <input
                    type="number"
                    min={1}
                    max={5}
                    required
                    value={editDraft.weight}
                    onChange={(e) => setEditDraft((p) => ({ ...p, weight: e.target.value }))}
                    style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                  />
                </label>
                <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                  Công suất tối đa
                  <input
                    type="number"
                    min={1}
                    max={50}
                    required
                    value={editDraft.maxCapacity}
                    onChange={(e) => setEditDraft((p) => ({ ...p, maxCapacity: e.target.value }))}
                    style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                  />
                </label>
                <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                  Tải hiện tại
                  <input
                    type="number"
                    min={0}
                    max={Number(editDraft.maxCapacity) || 50}
                    required
                    value={editDraft.activeLoad}
                    onChange={(e) => setEditDraft((p) => ({ ...p, activeLoad: e.target.value }))}
                    style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                  />
                </label>
              </div>
              <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                Ghi chú kiểm toán (Audit Note)
                <input
                  type="text"
                  value={editDraft.note}
                  onChange={(e) => setEditDraft((p) => ({ ...p, note: e.target.value }))}
                  placeholder="VD: Điều chỉnh trọng số ca cao điểm cuối tuần"
                  style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                />
              </label>
              <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8, marginTop: 6 }}>
                <button type="button" className="btn ghost sm" onClick={() => setEditAdvisor(null)}>Hủy</button>
                <button
                  type="submit"
                  className="btn sm"
                  style={{ background: '#00703c', color: '#fff', borderColor: '#00703c' }}
                  disabled={busy}
                >
                  {busy ? 'Đang lưu...' : 'Lưu & Ghi Audit Diff'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* 5. VinaAuditDiffDrawer */}
      <VinaAuditDiffDrawer
        open={auditDrawer.open}
        onClose={() => setAuditDrawer((d) => ({ ...d, open: false }))}
        title={auditDrawer.title}
        subtitle={auditDrawer.subtitle}
        entries={auditDrawer.entries}
        fieldLabels={FIELD_LABELS}
      />
    </div>
  )
}
