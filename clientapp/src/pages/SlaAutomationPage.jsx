import React, { useCallback, useEffect, useMemo, useState } from 'react'
import {
  AlertTriangle,
  BellRing,
  CheckCircle2,
  GitMerge,
  History,
  Play,
  Plus,
  RefreshCw,
  ShieldAlert,
  Sparkles,
  Users,
  X,
} from 'lucide-react'
import { apiFetch, fmtDateTime, fmtNum, qs } from '../api'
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
  pairCode: 'Mã cặp trùng',
  status: 'Trạng thái',
  primaryCode: 'Mã KH chính',
  secondaryCode: 'Mã KH phụ',
  fullName: 'Họ tên khách hàng',
  phone: 'Số điện thoại',
  email: 'Email',
  address: 'Địa chỉ',
  tier: 'Hạng khách hàng',
  ticketCount: 'Tổng số eTicket',
  totalRevenue: 'Tổng doanh thu (VNĐ)',
  ruleCode: 'Mã luật SLA',
  name: 'Tên luật SLA',
  isActive: 'Trạng thái kích hoạt',
  thresholdMinutes: 'Ngưỡng thời gian (phút)',
  targetRole: 'Vai trò nhận cảnh báo',
  evaluatedRules: 'Số luật đánh giá',
  generatedAlerts: 'Số cảnh báo mới',
}

const DEFAULT_RULE_VIEWS = [
  { id: 'sla_active', name: 'Luật đang bật', filters: { tab: 'rules', activeFilter: 'active', levelFilter: 'ALL' } },
  { id: 'sla_l3', name: 'Leo thang cấp L3 / GĐ', filters: { tab: 'rules', activeFilter: 'ALL', levelFilter: 'L3' } },
  { id: 'dup_high', name: 'Trùng lặp độ tin cậy >= 90%', filters: { tab: 'duplicates', dupStatus: 'PENDING', minScore: 90 } },
  { id: 'dup_merged', name: 'Đã gộp hồ sơ 360°', filters: { tab: 'duplicates', dupStatus: 'MERGED', minScore: 0 } },
]

function formatDurationVi(mins) {
  const n = Number(mins) || 0
  if (n < 60) return `${n} phút`
  if (n % 60 === 0) return `${n / 60} giờ`
  return `${Math.floor(n / 60)}g ${n % 60}p`
}

function fmtVnd(val) {
  const n = Number(val) || 0
  return `${n.toLocaleString('vi-VN')} đ`
}

export default function SlaAutomationPage() {
  const [activeTab, setActiveTab] = useState('rules') // 'rules' | 'duplicates'
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [flash, setFlash] = useState(null)

  // Data
  const [rules, setRules] = useState([])
  const [alerts, setAlerts] = useState([])
  const [duplicates, setDuplicates] = useState([])
  const [audits, setAudits] = useState([])
  const [summary, setSummary] = useState({
    totalRules: 0,
    activeRules: 0,
    openAlerts: 0,
    criticalAlerts: 0,
    pendingDuplicates: 0,
    mergedDuplicates: 0,
    totalTriggered: 0,
  })

  // Filters
  const [searchQ, setSearchQ] = useState('')
  const [activeFilter, setActiveFilter] = useState('ALL') // ALL | active | inactive
  const [levelFilter, setLevelFilter] = useState('ALL') // ALL | L1 | L2 | L3
  const [dupStatus, setDupStatus] = useState('PENDING') // ALL | PENDING | MERGED
  const [minScore, setMinScore] = useState(0)

  // Selection for VinaFloatingBulkBar
  const [selectedRuleIds, setSelectedRuleIds] = useState([])
  const [selectedDupIds, setSelectedDupIds] = useState([])

  // Modals & Audit Drawer
  const [showCreateRule, setShowCreateRule] = useState(false)
  const [newRule, setNewRule] = useState({
    ruleCode: '',
    name: '',
    triggerCondition: '',
    ticketPriority: 'HIGH',
    ticketType: 'COMPLAINT',
    thresholdMinutes: 60,
    escalationLevel: 'L2',
    targetRole: 'Trưởng phòng CSKH',
    actionChannel: 'APP_PUSH + ZALO_OA',
    actionDescription: '',
  })

  const [mergeTarget, setMergeTarget] = useState(null)
  const [mergeDraft, setMergeDraft] = useState({
    keepSide: 'primary',
    mergedFullName: '',
    mergedPhone: '',
    mergedEmail: '',
    mergedAddress: '',
    mergedTier: '',
    note: '',
  })

  const [auditDrawer, setAuditDrawer] = useState({
    open: false,
    title: 'Nhật ký thay đổi SLA & Gộp khách 360°',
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
      const ruleParams = {
        q: activeTab === 'rules' ? searchQ : '',
        level: levelFilter !== 'ALL' ? levelFilter : '',
        isActive: activeFilter === 'active' ? 'true' : activeFilter === 'inactive' ? 'false' : '',
      }
      const dupParams = {
        q: activeTab === 'duplicates' ? searchQ : '',
        status: dupStatus !== 'ALL' ? dupStatus : '',
        minScore: minScore > 0 ? minScore : '',
      }
      const [rulesRes, dupsRes] = await Promise.all([
        apiFetch(`/sla-automation/rules${qs(ruleParams)}`),
        apiFetch(`/sla-automation/duplicates${qs(dupParams)}`),
      ])
      setRules(rulesRes?.items || [])
      setAlerts(rulesRes?.alerts || [])
      setDuplicates(dupsRes?.items || [])
      setAudits(rulesRes?.audits || dupsRes?.audits || [])
      if (rulesRes?.summary) {
        setSummary(rulesRes.summary)
      }
    } catch (e) {
      notify(false, e?.message || 'Không tải được dữ liệu tự động hóa SLA & Gộp khách hàng.')
    } finally {
      setLoading(false)
    }
  }, [activeTab, searchQ, activeFilter, levelFilter, dupStatus, minScore])

  useEffect(() => {
    loadAll()
  }, [loadAll])

  const openAuditDrawer = (title, subtitle, filteredEntries) => {
    const list = (filteredEntries && filteredEntries.length > 0 ? filteredEntries : audits).map((a) => ({
      id: a.id,
      actionLabel: `${a.actionLabel} (${a.entityCode})`,
      actor: a.actor,
      actorRole: a.actorRole,
      timestamp: a.createdAtUtc,
      note: a.note,
      before: a.before,
      after: a.after,
    }))
    setAuditDrawer({ open: true, title, subtitle, entries: list })
  }

  const handleToggleRule = async (rule) => {
    setBusy(true)
    try {
      const res = await apiFetch(`/sla-automation/rules/${encodeURIComponent(rule.id)}/toggle`, {
        method: 'PATCH',
      })
      notify(true, `Đã ${res.rule.isActive ? 'bật' : 'tạm dừng'} luật ${res.rule.ruleCode}.`)
      await loadAll()
    } catch (e) {
      notify(false, e?.message || 'Không đổi được trạng thái luật SLA.')
    } finally {
      setBusy(false)
    }
  }

  const handleCreateRule = async (e) => {
    e.preventDefault()
    if (!newRule.name.trim()) {
      notify(false, 'Vui lòng nhập tên luật nâng cấp SLA.')
      return
    }
    setBusy(true)
    try {
      const created = await apiFetch('/sla-automation/rules', {
        method: 'POST',
        body: {
          ...newRule,
          thresholdMinutes: Number(newRule.thresholdMinutes) || 60,
          isActive: true,
        },
      })
      setShowCreateRule(false)
      setNewRule({
        ruleCode: '',
        name: '',
        triggerCondition: '',
        ticketPriority: 'HIGH',
        ticketType: 'COMPLAINT',
        thresholdMinutes: 60,
        escalationLevel: 'L2',
        targetRole: 'Trưởng phòng CSKH',
        actionChannel: 'APP_PUSH + ZALO_OA',
        actionDescription: '',
      })
      notify(true, `Đã tạo luật SLA ${created.ruleCode} thành công.`)
      await loadAll()
    } catch (e2) {
      notify(false, e2?.message || 'Không thể tạo luật SLA mới.')
    } finally {
      setBusy(false)
    }
  }

  const handleRunWatchdog = async () => {
    setBusy(true)
    try {
      const res = await apiFetch('/sla-automation/run-watchdog', { method: 'POST' })
      notify(
        true,
        `Watchdog đã quét ${res.evaluatedRules} luật đang bật và sinh mới ${res.generatedCount} cảnh báo nâng cấp SLA.`
      )
      await loadAll()
    } catch (e) {
      notify(false, e?.message || 'Chạy Watchdog SLA thất bại.')
    } finally {
      setBusy(false)
    }
  }

  const handleBulkToggleRules = async (enable) => {
    if (selectedRuleIds.length === 0) return
    setBusy(true)
    try {
      const res = await apiFetch('/sla-automation/rules/batch-toggle', {
        method: 'POST',
        body: {
          ids: selectedRuleIds,
          isActive: enable,
          note: enable ? 'Bật hàng loạt luật SLA' : 'Tạm dừng hàng loạt luật SLA',
        },
      })
      setSelectedRuleIds([])
      notify(true, `Đã ${enable ? 'bật' : 'tạm dừng'} ${res.updatedCount} luật SLA.`)
      await loadAll()
    } catch (e) {
      notify(false, e?.message || 'Thao tác hàng loạt thất bại.')
    } finally {
      setBusy(false)
    }
  }

  const openMergeModal = (pair) => {
    setMergeTarget(pair)
    setMergeDraft({
      keepSide: 'primary',
      mergedFullName: pair.primary.fullName,
      mergedPhone: pair.primary.phone,
      mergedEmail: pair.primary.email || pair.secondary.email || '',
      mergedAddress: pair.primary.address || pair.secondary.address || '',
      mergedTier: pair.primary.tier,
      note: '',
    })
  }

  const handleConfirmMerge = async (e) => {
    e.preventDefault()
    if (!mergeTarget) return
    setBusy(true)
    try {
      const res = await apiFetch(`/sla-automation/duplicates/${encodeURIComponent(mergeTarget.id)}/merge`, {
        method: 'POST',
        body: mergeDraft,
      })
      const savedAudit = res?.audit
      setMergeTarget(null)
      setSelectedDupIds((prev) => prev.filter((x) => x !== mergeTarget.id))
      notify(true, `Đã gộp sạch cặp hồ sơ ${mergeTarget.pairCode} & ghi nhận Audit Diff bất biến.`)
      await loadAll()
      if (savedAudit) {
        openAuditDrawer(
          `Chi tiết gộp hồ sơ ${mergeTarget.pairCode}`,
          `${mergeTarget.primary.customerCode} ⇐ ${mergeTarget.secondary.customerCode}`,
          [savedAudit]
        )
      }
    } catch (err) {
      notify(false, err?.message || 'Gộp khách hàng thất bại.')
    } finally {
      setBusy(false)
    }
  }

  const handleBulkMergeDuplicates = async () => {
    const pendingSelected = selectedDupIds.filter((id) =>
      duplicates.some((d) => d.id === id && d.status === 'PENDING')
    )
    if (pendingSelected.length === 0) {
      notify(false, 'Chỉ có thể gộp hàng loạt các cặp đang ở trạng thái Chờ xử lý.')
      return
    }
    setBusy(true)
    try {
      const res = await apiFetch('/sla-automation/duplicates/batch-merge', {
        method: 'POST',
        body: { ids: pendingSelected, note: 'Gộp hàng loạt cặp trùng lặp độ tin cậy cao từ màn hình 360°' },
      })
      setSelectedDupIds([])
      notify(true, `Đã gộp hàng loạt ${res.mergedCount} cặp khách hàng trùng lặp.`)
      await loadAll()
      if (res?.audits?.length) {
        openAuditDrawer('Nhật ký Gộp hàng loạt 360°', `${res.mergedCount} cặp khách hàng vừa hợp nhất`, res.audits)
      }
    } catch (e) {
      notify(false, e?.message || 'Gộp hàng loạt thất bại.')
    } finally {
      setBusy(false)
    }
  }

  const kpiItems = useMemo(
    () => [
      {
        key: 'active_rules',
        label: 'Luật SLA đang kích hoạt',
        value: `${summary.activeRules} / ${summary.totalRules}`,
        subtext: `${fmtNum(summary.totalTriggered)} lượt kích hoạt`,
        tone: 'brand',
        icon: <BellRing size={16} />,
        onClick: () => {
          setActiveTab('rules')
          setActiveFilter('active')
        },
      },
      {
        key: 'open_alerts',
        label: 'Cảnh báo SLA đang mở',
        value: fmtNum(summary.openAlerts),
        delta: summary.criticalAlerts > 0 ? `${summary.criticalAlerts} khẩn cấp` : 'Ổn định',
        deltaType: summary.criticalAlerts > 0 ? 'down' : 'up',
        tone: summary.criticalAlerts > 0 ? 'danger' : 'success',
        icon: <ShieldAlert size={16} />,
        onClick: () => setActiveTab('rules'),
      },
      {
        key: 'pending_dups',
        label: 'Cặp KH trùng chờ gộp 360°',
        value: fmtNum(summary.pendingDuplicates),
        subtext: 'Fuzzy SĐT chuẩn hóa & Email',
        tone: summary.pendingDuplicates > 0 ? 'warning' : 'success',
        icon: <Users size={16} />,
        onClick: () => {
          setActiveTab('duplicates')
          setDupStatus('PENDING')
        },
      },
      {
        key: 'merged_dups',
        label: 'Hồ sơ đã hợp nhất sạch',
        value: fmtNum(summary.mergedDuplicates),
        delta: '+100% Audit Diff',
        deltaType: 'up',
        tone: 'success',
        icon: <GitMerge size={16} />,
        onClick: () => {
          setActiveTab('duplicates')
          setDupStatus('MERGED')
        },
      },
    ],
    [summary]
  )

  const currentFilters = useMemo(
    () =>
      activeTab === 'rules'
        ? { tab: 'rules', activeFilter, levelFilter, q: searchQ }
        : { tab: 'duplicates', dupStatus, minScore, q: searchQ },
    [activeTab, activeFilter, levelFilter, dupStatus, minScore, searchQ]
  )

  const applySavedView = (filters) => {
    if (!filters || Object.keys(filters).length === 0) {
      setSearchQ('')
      setActiveFilter('ALL')
      setLevelFilter('ALL')
      setDupStatus('ALL')
      setMinScore(0)
      return
    }
    if (filters.tab) setActiveTab(filters.tab)
    if (filters.activeFilter !== undefined) setActiveFilter(filters.activeFilter)
    if (filters.levelFilter !== undefined) setLevelFilter(filters.levelFilter)
    if (filters.dupStatus !== undefined) setDupStatus(filters.dupStatus)
    if (filters.minScore !== undefined) setMinScore(Number(filters.minScore) || 0)
    if (filters.q !== undefined) setSearchQ(filters.q)
  }

  const toggleRuleSelect = (id) => {
    setSelectedRuleIds((prev) => (prev.includes(id) ? prev.filter((x) => x !== id) : [...prev, id]))
  }

  const toggleDupSelect = (id) => {
    setSelectedDupIds((prev) => (prev.includes(id) ? prev.filter((x) => x !== id) : [...prev, id]))
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 14, paddingBottom: 64 }}>
      {/* Header banner */}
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
        <div>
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
              <Sparkles size={13} /> Tự động hóa CSKH 360°
            </span>
            <h2 style={{ margin: 0, fontSize: 18, fontWeight: 700, color: '#0f172a' }}>
              Luật Nâng cấp SLA &amp; Gộp Khách Trùng lặp 360°
            </h2>
          </div>
          <p className="muted" style={{ margin: '4px 0 0', fontSize: 13 }}>
            Giám sát ngưỡng trễ hạn SLA đa cấp (Tổ trưởng → Trưởng phòng → Giám đốc + ZNS) và hợp nhất hồ sơ khách hàng trùng lặp có Audit Diff bất biến.
          </p>
        </div>

        <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap', alignItems: 'center' }}>
          <button
            type="button"
            className="btn ghost sm"
            disabled={busy}
            onClick={() => openAuditDrawer('Nhật ký Audit SLA & Gộp khách 360°', `${audits.length} bản ghi gần nhất`, audits)}
          >
            <History size={15} /> Nhật ký Audit Diff ({audits.length})
          </button>
          <button
            type="button"
            className="btn sm"
            style={{ background: '#00703c', color: '#fff', borderColor: '#00703c' }}
            disabled={busy}
            onClick={handleRunWatchdog}
          >
            <Play size={15} /> {busy ? 'Đang quét...' : 'Chạy Watchdog SLA'}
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

      {/* KPI Strip */}
      <VinaKpiStrip items={kpiItems} loading={loading && rules.length === 0} />

      {/* 2 Crisp Tabs */}
      <div
        style={{
          display: 'flex',
          gap: 8,
          borderBottom: '1px solid #e2e8f0',
          paddingBottom: 8,
          flexWrap: 'wrap',
        }}
        role="tablist"
        aria-label="Phân hệ tự động hóa SLA và gộp trùng lặp"
      >
        <button
          type="button"
          role="tab"
          aria-selected={activeTab === 'rules'}
          className={`btn sm ${activeTab === 'rules' ? '' : 'ghost'}`}
          style={activeTab === 'rules' ? { background: '#00703c', color: '#fff', borderColor: '#00703c' } : undefined}
          onClick={() => {
            setActiveTab('rules')
            setSelectedDupIds([])
          }}
        >
          <BellRing size={15} /> Luật Cảnh báo &amp; Nâng cấp SLA ({summary.totalRules})
        </button>
        <button
          type="button"
          role="tab"
          aria-selected={activeTab === 'duplicates'}
          className={`btn sm ${activeTab === 'duplicates' ? '' : 'ghost'}`}
          style={activeTab === 'duplicates' ? { background: '#00703c', color: '#fff', borderColor: '#00703c' } : undefined}
          onClick={() => {
            setActiveTab('duplicates')
            setSelectedRuleIds([])
          }}
        >
          <GitMerge size={15} /> Gộp Khách hàng Trùng lặp 360° (Side-by-Side) ({summary.pendingDuplicates} chờ)
        </button>
      </div>

      {/* Saved Views Bar */}
      <VinaSavedViewsBar
        appCode="minicskh"
        screenKey={`sla_automation_${activeTab}`}
        currentFilters={currentFilters}
        defaultViews={DEFAULT_RULE_VIEWS}
        onApplyView={applySavedView}
        onResetFilters={() => applySavedView({})}
        apiBaseUrl="/api/v1/saved-views"
      />

      {/* Toolbar */}
      <VinaListToolbar
        searchValue={searchQ}
        onSearchChange={setSearchQ}
        searchPlaceholder={
          activeTab === 'rules'
            ? 'Tìm mã luật, điều kiện SLA, vai trò nhận cảnh báo...'
            : 'Tìm mã cặp, họ tên KH, SĐT chuẩn hóa, email...'
        }
        filters={
          activeTab === 'rules'
            ? [
                { key: 'ALL', label: 'Tất cả cấp', active: levelFilter === 'ALL', onClick: () => setLevelFilter('ALL') },
                { key: 'L1', label: 'Cấp L1 (Tổ trưởng)', active: levelFilter === 'L1', onClick: () => setLevelFilter('L1') },
                { key: 'L2', label: 'Cấp L2 (Trưởng phòng)', active: levelFilter === 'L2', onClick: () => setLevelFilter('L2') },
                { key: 'L3', label: 'Cấp L3 (Giám đốc + ZNS)', active: levelFilter === 'L3', onClick: () => setLevelFilter('L3') },
              ]
            : [
                { key: 'PENDING', label: 'Chờ gộp', count: summary.pendingDuplicates, active: dupStatus === 'PENDING', onClick: () => setDupStatus('PENDING') },
                { key: 'MERGED', label: 'Đã gộp', count: summary.mergedDuplicates, active: dupStatus === 'MERGED', onClick: () => setDupStatus('MERGED') },
                { key: 'ALL', label: 'Tất cả', active: dupStatus === 'ALL', onClick: () => setDupStatus('ALL') },
              ]
        }
        extra={
          <button type="button" className="btn ghost sm" onClick={loadAll} disabled={loading} title="Tải lại dữ liệu">
            <RefreshCw size={14} /> Làm mới
          </button>
        }
        primaryAction={
          activeTab === 'rules'
            ? { label: 'Thêm luật SLA', icon: <Plus size={14} />, onClick: () => setShowCreateRule(true) }
            : null
        }
      />

      {/* TAB 1: SLA ESCALATION RULES + WATCHDOG ALERTS */}
      {activeTab === 'rules' && (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 14 }}>
          <div className="card" style={{ marginBottom: 0 }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 10, flexWrap: 'wrap', gap: 8 }}>
              <strong style={{ fontSize: 15, color: '#0f172a' }}>Danh sách Luật Nâng cấp SLA ({rules.length})</strong>
              <span className="muted" style={{ fontSize: 12.5 }}>
                Tích chọn nhiều luật để bật/tắt hàng loạt hoặc bấm nút gạt để bật tắt tức thì.
              </span>
            </div>

            {loading ? (
              <VinaSkeletonTable rows={6} columns={7} />
            ) : rules.length === 0 ? (
              <VinaEmptyState
                title="Chưa có luật SLA khớp bộ lọc"
                description="Thử xóa từ khóa hoặc thêm mới luật cảnh báo nâng cấp SLA đầu tiên."
                action={{ label: 'Thêm luật SLA', onClick: () => setShowCreateRule(true) }}
              />
            ) : (
              <div style={{ overflowX: 'auto', maxWidth: '100%' }}>
                <table className="tbl" style={{ width: '100%', minWidth: 880 }}>
                  <thead>
                    <tr>
                      <th style={{ width: 38 }}>
                        <input
                          type="checkbox"
                          aria-label="Chọn tất cả luật SLA"
                          checked={rules.length > 0 && selectedRuleIds.length === rules.length}
                          onChange={(e) => setSelectedRuleIds(e.target.checked ? rules.map((r) => r.id) : [])}
                        />
                      </th>
                      <th>Mã luật</th>
                      <th>Tên luật &amp; Điều kiện kích hoạt</th>
                      <th>Ngưỡng</th>
                      <th>Cấp nâng cấp</th>
                      <th>Vai trò nhận &amp; Kênh</th>
                      <th>Đã kích hoạt</th>
                      <th>Trạng thái</th>
                    </tr>
                  </thead>
                  <tbody>
                    {rules.map((r) => {
                      const checked = selectedRuleIds.includes(r.id)
                      const lvlColor =
                        r.escalationLevel === 'L3'
                          ? { bg: '#fef2f2', fg: '#b91c1c', bd: '#fecaca' }
                          : r.escalationLevel === 'L2'
                            ? { bg: '#fffbeb', fg: '#b45309', bd: '#fde68a' }
                            : { bg: '#eff6ff', fg: '#1d4ed8', bd: '#bfdbfe' }
                      return (
                        <tr key={r.id}>
                          <td>
                            <input
                              type="checkbox"
                              checked={checked}
                              onChange={() => toggleRuleSelect(r.id)}
                              aria-label={`Chọn luật ${r.ruleCode}`}
                            />
                          </td>
                          <td className="mono" style={{ fontWeight: 700, whiteSpace: 'nowrap' }}>{r.ruleCode}</td>
                          <td>
                            <div style={{ fontWeight: 600, color: '#0f172a' }}>{r.name}</div>
                            <div className="muted" style={{ fontSize: 12 }}>{r.triggerCondition}</div>
                            <div style={{ fontSize: 12, color: '#00703c', marginTop: 2 }}>→ {r.actionDescription}</div>
                          </td>
                          <td className="tabular-nums" style={{ fontWeight: 600, whiteSpace: 'nowrap' }}>
                            {formatDurationVi(r.thresholdMinutes)}
                          </td>
                          <td>
                            <span
                              style={{
                                display: 'inline-block',
                                fontSize: 12,
                                fontWeight: 700,
                                padding: '2px 8px',
                                borderRadius: 999,
                                background: lvlColor.bg,
                                color: lvlColor.fg,
                                border: `1px solid ${lvlColor.bd}`,
                              }}
                            >
                              {r.escalationLevel} · {r.ticketPriority}
                            </span>
                          </td>
                          <td>
                            <div style={{ fontWeight: 600 }}>{r.targetRole}</div>
                            <div className="mono muted" style={{ fontSize: 11.5 }}>{r.actionChannel}</div>
                          </td>
                          <td className="tabular-nums">
                            <strong>{fmtNum(r.triggeredCount)}</strong> lượt
                            {r.lastTriggeredAtUtc && (
                              <div className="muted" style={{ fontSize: 11 }}>{fmtDateTime(r.lastTriggeredAtUtc)}</div>
                            )}
                          </td>
                          <td>
                            <button
                              type="button"
                              className={`btn xs ${r.isActive ? '' : 'ghost'}`}
                              style={
                                r.isActive
                                  ? { background: '#059669', color: '#fff', borderColor: '#059669' }
                                  : { color: '#64748b' }
                              }
                              disabled={busy}
                              onClick={() => handleToggleRule(r)}
                            >
                              {r.isActive ? 'Đang bật' : 'Tạm dừng'}
                            </button>
                          </td>
                        </tr>
                      )
                    })}
                  </tbody>
                </table>
              </div>
            )}
          </div>

          {/* Watchdog Live Escalation Alerts */}
          <div className="card" style={{ marginBottom: 0 }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 10, flexWrap: 'wrap', gap: 8 }}>
              <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                <AlertTriangle size={16} color="#dc2626" />
                <strong style={{ fontSize: 15, color: '#0f172a' }}>
                  Cảnh báo Nâng cấp SLA gần nhất từ Watchdog ({alerts.length})
                </strong>
              </div>
              <button type="button" className="btn ghost xs" disabled={busy} onClick={handleRunWatchdog}>
                <Play size={13} /> Quét ngay
              </button>
            </div>
            <div style={{ overflowX: 'auto', maxWidth: '100%' }}>
              <table className="tbl" style={{ width: '100%', minWidth: 820 }}>
                <thead>
                  <tr>
                    <th>Mã cảnh báo</th>
                    <th>Mức độ</th>
                    <th>Ticket &amp; Khách hàng</th>
                    <th>Luật kích hoạt</th>
                    <th>Quá hạn</th>
                    <th>Nội dung nâng cấp</th>
                    <th>Thời điểm</th>
                  </tr>
                </thead>
                <tbody>
                  {alerts.slice(0, 15).map((a) => (
                    <tr key={a.id}>
                      <td className="mono" style={{ fontWeight: 600, whiteSpace: 'nowrap' }}>{a.alertCode}</td>
                      <td>
                        <span
                          style={{
                            fontSize: 11.5,
                            fontWeight: 700,
                            padding: '2px 8px',
                            borderRadius: 999,
                            background: a.severity === 'CRITICAL' ? '#fef2f2' : '#fffbeb',
                            color: a.severity === 'CRITICAL' ? '#b91c1c' : '#b45309',
                            border: `1px solid ${a.severity === 'CRITICAL' ? '#fecaca' : '#fde68a'}`,
                          }}
                        >
                          {a.severity}
                        </span>
                      </td>
                      <td>
                        <div className="mono" style={{ fontWeight: 700 }}>{a.ticketId}</div>
                        <div style={{ fontSize: 12.5 }}>{a.customerName}</div>
                      </td>
                      <td>
                        <div className="mono" style={{ fontSize: 12, fontWeight: 600 }}>{a.ruleCode}</div>
                        <div className="muted" style={{ fontSize: 12 }}>{a.targetRole}</div>
                      </td>
                      <td className="tabular-nums" style={{ color: '#b91c1c', fontWeight: 700, whiteSpace: 'nowrap' }}>
                        {formatDurationVi(a.elapsedMinutes)} / {formatDurationVi(a.thresholdMinutes)}
                      </td>
                      <td style={{ fontSize: 12.5 }}>{a.message}</td>
                      <td className="muted tabular-nums" style={{ fontSize: 12, whiteSpace: 'nowrap' }}>
                        {fmtDateTime(a.createdAtUtc)}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>
      )}

      {/* TAB 2: DUPLICATE CUSTOMER 360 MERGE */}
      {activeTab === 'duplicates' && (
        <div className="card" style={{ marginBottom: 0 }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 12, flexWrap: 'wrap', gap: 8 }}>
            <strong style={{ fontSize: 15, color: '#0f172a' }}>
              Cặp Khách hàng Trùng lặp 360° ({duplicates.length})
            </strong>
            <span className="muted" style={{ fontSize: 12.5 }}>
              Đối sánh song song (Side-by-Side) SĐT chuẩn hóa, tên không dấu &amp; email. Mọi thao tác gộp ghi nhận Audit Diff trước/sau.
            </span>
          </div>

          {loading ? (
            <VinaSkeletonTable rows={6} columns={6} />
          ) : duplicates.length === 0 ? (
            <VinaEmptyState
              title="Không có cặp khách hàng trùng lặp khớp bộ lọc"
              description="Tất cả hồ sơ khách hàng khớp điều kiện đã sạch hoặc đã được hợp nhất."
            />
          ) : (
            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(min(100%, 460px), 1fr))', gap: 12 }}>
              {duplicates.map((pair) => {
                const isMerged = pair.status === 'MERGED'
                const checked = selectedDupIds.includes(pair.id)
                return (
                  <div
                    key={pair.id}
                    style={{
                      border: `1px solid ${isMerged ? '#bbf7d0' : '#e2e8f0'}`,
                      borderRadius: 12,
                      padding: 14,
                      background: isMerged ? '#f0fdf4' : '#ffffff',
                      display: 'flex',
                      flexDirection: 'column',
                      gap: 10,
                    }}
                  >
                    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: 8, flexWrap: 'wrap' }}>
                      <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                        {!isMerged && (
                          <input
                            type="checkbox"
                            checked={checked}
                            onChange={() => toggleDupSelect(pair.id)}
                            aria-label={`Chọn cặp ${pair.pairCode}`}
                          />
                        )}
                        <span className="mono" style={{ fontWeight: 700, color: '#0f172a' }}>{pair.pairCode}</span>
                        <span
                          className="tabular-nums"
                          style={{
                            fontSize: 12,
                            fontWeight: 700,
                            padding: '2px 8px',
                            borderRadius: 999,
                            background: pair.matchScore >= 92 ? '#fef2f2' : '#fffbeb',
                            color: pair.matchScore >= 92 ? '#b91c1c' : '#b45309',
                          }}
                        >
                          Khớp {pair.matchScore}%
                        </span>
                      </div>
                      <span
                        style={{
                          fontSize: 11.5,
                          fontWeight: 700,
                          padding: '2px 8px',
                          borderRadius: 999,
                          background: isMerged ? '#dcfce7' : '#eff6ff',
                          color: isMerged ? '#15803d' : '#1d4ed8',
                        }}
                      >
                        {isMerged ? 'Đã gộp 360°' : 'Chờ xử lý'}
                      </span>
                    </div>

                    <div className="muted" style={{ fontSize: 12.5 }}>
                      Lý do: <strong style={{ color: '#334155' }}>{pair.matchReason}</strong> · SĐT chuẩn hóa:{' '}
                      <span className="mono">{pair.normalizedPhone}</span>
                    </div>

                    {/* Side-by-Side mini preview */}
                    <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(190px, 1fr))', gap: 8 }}>
                      <div style={{ background: '#f8fafc', border: '1px solid #cbd5e1', borderRadius: 8, padding: 10 }}>
                        <div style={{ fontSize: 11, fontWeight: 700, color: '#00703c', marginBottom: 4 }}>
                          HỒ SƠ CHÍNH · {pair.primary.customerCode}
                        </div>
                        <div style={{ fontWeight: 700, fontSize: 13.5, color: '#0f172a' }}>{pair.primary.fullName}</div>
                        <div className="mono" style={{ fontSize: 12 }}>{pair.primary.phone}</div>
                        <div className="muted" style={{ fontSize: 12, overflowWrap: 'anywhere' }}>{pair.primary.email || '—'}</div>
                        <div style={{ fontSize: 11.5, marginTop: 4, color: '#475569' }}>
                          {pair.primary.tier} · <strong>{pair.primary.ticketCount}</strong> ticket · {fmtVnd(pair.primary.totalRevenue)}
                        </div>
                      </div>

                      <div style={{ background: '#fff7ed', border: '1px solid #fed7aa', borderRadius: 8, padding: 10 }}>
                        <div style={{ fontSize: 11, fontWeight: 700, color: '#c2410c', marginBottom: 4 }}>
                          HỒ SƠ TRÙNG · {pair.secondary.customerCode}
                        </div>
                        <div style={{ fontWeight: 700, fontSize: 13.5, color: '#0f172a' }}>{pair.secondary.fullName}</div>
                        <div className="mono" style={{ fontSize: 12 }}>{pair.secondary.phone}</div>
                        <div className="muted" style={{ fontSize: 12, overflowWrap: 'anywhere' }}>{pair.secondary.email || '—'}</div>
                        <div style={{ fontSize: 11.5, marginTop: 4, color: '#475569' }}>
                          {pair.secondary.tier} · <strong>{pair.secondary.ticketCount}</strong> ticket · {fmtVnd(pair.secondary.totalRevenue)}
                        </div>
                      </div>
                    </div>

                    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: 8, flexWrap: 'wrap' }}>
                      {isMerged ? (
                        <span style={{ fontSize: 12, color: '#15803d', display: 'inline-flex', alignItems: 'center', gap: 4 }}>
                          <CheckCircle2 size={14} /> Gộp bởi {pair.mergedBy} ({fmtDateTime(pair.mergedAtUtc)})
                        </span>
                      ) : (
                        <span className="muted" style={{ fontSize: 12 }}>
                          Sau gộp: <strong>{pair.primary.ticketCount + pair.secondary.ticketCount}</strong> ticket ·{' '}
                          {fmtVnd(pair.primary.totalRevenue + pair.secondary.totalRevenue)}
                        </span>
                      )}

                      <div style={{ display: 'flex', gap: 6 }}>
                        {isMerged ? (
                          <button
                            type="button"
                            className="btn ghost xs"
                            onClick={() => {
                              const matchingAudits = audits.filter((a) => a.entityId === pair.id || a.entityCode === pair.pairCode)
                              openAuditDrawer(`Audit Diff · ${pair.pairCode}`, `${pair.primary.fullName}`, matchingAudits)
                            }}
                          >
                            <History size={13} /> Xem Audit Diff
                          </button>
                        ) : (
                          <button
                            type="button"
                            className="btn xs"
                            style={{ background: '#00703c', color: '#fff', borderColor: '#00703c' }}
                            disabled={busy}
                            onClick={() => openMergeModal(pair)}
                          >
                            <GitMerge size={13} /> So sánh &amp; Gộp 360°
                          </button>
                        )}
                      </div>
                    </div>
                  </div>
                )
              })}
            </div>
          )}
        </div>
      )}

      {/* Floating Bulk Action Bar */}
      <VinaFloatingBulkBar
        selectedCount={activeTab === 'rules' ? selectedRuleIds.length : selectedDupIds.length}
        totalCount={activeTab === 'rules' ? rules.length : duplicates.filter((d) => d.status === 'PENDING').length}
        unitLabel={activeTab === 'rules' ? 'luật SLA' : 'cặp trùng lặp'}
        onClearSelection={() => (activeTab === 'rules' ? setSelectedRuleIds([]) : setSelectedDupIds([]))}
        onSelectAll={() =>
          activeTab === 'rules'
            ? setSelectedRuleIds(rules.map((r) => r.id))
            : setSelectedDupIds(duplicates.filter((d) => d.status === 'PENDING').map((d) => d.id))
        }
        actions={
          activeTab === 'rules'
            ? [
                { key: 'enable', label: 'Bật tất cả đã chọn', variant: 'primary', loading: busy, onClick: () => handleBulkToggleRules(true) },
                { key: 'disable', label: 'Tạm dừng đã chọn', variant: 'danger', loading: busy, onClick: () => handleBulkToggleRules(false) },
              ]
            : [
                { key: 'merge', label: 'Gộp hàng loạt 360°', variant: 'primary', loading: busy, onClick: handleBulkMergeDuplicates },
              ]
        }
      />

      {/* Modal: Create SLA Rule */}
      {showCreateRule && (
        <div className="vc-modal-backdrop" role="dialog" aria-modal="true" aria-label="Thêm mới Luật Nâng cấp SLA" onClick={() => setShowCreateRule(false)}>
          <div className="vc-modal" style={{ maxWidth: 560, width: 'calc(100vw - 24px)' }} onClick={(e) => e.stopPropagation()}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 12 }}>
              <h3 style={{ margin: 0, fontSize: 16 }}>Thêm Luật Cảnh báo &amp; Nâng cấp SLA</h3>
              <button type="button" className="btn xs ghost" onClick={() => setShowCreateRule(false)}>Đóng</button>
            </div>
            <form onSubmit={handleCreateRule} style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 2fr', gap: 10 }}>
                <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                  Mã luật (tùy chọn)
                  <input
                    type="text"
                    value={newRule.ruleCode}
                    onChange={(e) => setNewRule((p) => ({ ...p, ruleCode: e.target.value }))}
                    placeholder="VD: SLA-VIP-10M"
                    style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                  />
                </label>
                <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                  Tên luật SLA *
                  <input
                    type="text"
                    required
                    value={newRule.name}
                    onChange={(e) => setNewRule((p) => ({ ...p, name: e.target.value }))}
                    placeholder="VD: Ticket VIP quá 10 phút chưa phản hồi"
                    style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                  />
                </label>
              </div>
              <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: 10 }}>
                <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                  Ngưỡng (phút) *
                  <input
                    type="number"
                    min={1}
                    required
                    value={newRule.thresholdMinutes}
                    onChange={(e) => setNewRule((p) => ({ ...p, thresholdMinutes: e.target.value }))}
                    style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                  />
                </label>
                <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                  Cấp leo thang
                  <select
                    value={newRule.escalationLevel}
                    onChange={(e) => setNewRule((p) => ({ ...p, escalationLevel: e.target.value }))}
                    style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                  >
                    <option value="L1">L1 · Tổ trưởng</option>
                    <option value="L2">L2 · Trưởng phòng</option>
                    <option value="L3">L3 · Giám đốc</option>
                  </select>
                </label>
                <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                  Mức ưu tiên
                  <select
                    value={newRule.ticketPriority}
                    onChange={(e) => setNewRule((p) => ({ ...p, ticketPriority: e.target.value }))}
                    style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                  >
                    <option value="URGENT">URGENT</option>
                    <option value="HIGH">HIGH</option>
                    <option value="NORMAL">NORMAL</option>
                    <option value="ALL">ALL</option>
                  </select>
                </label>
              </div>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 10 }}>
                <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                  Vai trò nhận cảnh báo *
                  <input
                    type="text"
                    required
                    value={newRule.targetRole}
                    onChange={(e) => setNewRule((p) => ({ ...p, targetRole: e.target.value }))}
                    style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                  />
                </label>
                <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                  Kênh hành động
                  <input
                    type="text"
                    value={newRule.actionChannel}
                    onChange={(e) => setNewRule((p) => ({ ...p, actionChannel: e.target.value }))}
                    placeholder="APP_PUSH + ZALO_OA"
                    style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                  />
                </label>
              </div>
              <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                Hành động tự động
                <input
                  type="text"
                  value={newRule.actionDescription}
                  onChange={(e) => setNewRule((p) => ({ ...p, actionDescription: e.target.value }))}
                  placeholder="VD: Báo Tổ trưởng & gửi ZNS xin lỗi khách hàng"
                  style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                />
              </label>
              <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8, marginTop: 8 }}>
                <button type="button" className="btn ghost sm" onClick={() => setShowCreateRule(false)}>Hủy</button>
                <button type="submit" className="btn sm" style={{ background: '#00703c', color: '#fff', borderColor: '#00703c' }} disabled={busy}>
                  {busy ? 'Đang lưu...' : 'Lưu luật SLA'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Modal: Side-by-Side Customer 360 Merge */}
      {mergeTarget && (
        <div className="vc-modal-backdrop" role="dialog" aria-modal="true" aria-label="Gộp Khách hàng Trùng lặp 360°" onClick={() => setMergeTarget(null)}>
          <div className="vc-modal" style={{ maxWidth: 720, width: 'calc(100vw - 24px)', maxHeight: '90dvh', overflowY: 'auto' }} onClick={(e) => e.stopPropagation()}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 10 }}>
              <div>
                <h3 style={{ margin: 0, fontSize: 16 }}>So sánh Side-by-Side &amp; Gộp 360° · {mergeTarget.pairCode}</h3>
                <div className="muted" style={{ fontSize: 12.5 }}>
                  Độ tương đồng <strong>{mergeTarget.matchScore}%</strong> — {mergeTarget.matchReason}
                </div>
              </div>
              <button type="button" className="btn xs ghost" onClick={() => setMergeTarget(null)}>Đóng</button>
            </div>

            <form onSubmit={handleConfirmMerge} style={{ display: 'flex', flexDirection: 'column', gap: 12 }}>
              <div style={{ overflowX: 'auto' }}>
                <table className="tbl" style={{ width: '100%', fontSize: 13 }}>
                  <thead>
                    <tr>
                      <th>Trường thông tin</th>
                      <th>Hồ sơ chính ({mergeTarget.primary.customerCode})</th>
                      <th>Hồ sơ trùng ({mergeTarget.secondary.customerCode})</th>
                      <th>Giá trị giữ lại sau gộp</th>
                    </tr>
                  </thead>
                  <tbody>
                    {[
                      { key: 'mergedFullName', label: 'Họ tên', p: mergeTarget.primary.fullName, s: mergeTarget.secondary.fullName },
                      { key: 'mergedPhone', label: 'Số điện thoại', p: mergeTarget.primary.phone, s: mergeTarget.secondary.phone },
                      { key: 'mergedEmail', label: 'Email', p: mergeTarget.primary.email, s: mergeTarget.secondary.email },
                      { key: 'mergedAddress', label: 'Địa chỉ', p: mergeTarget.primary.address, s: mergeTarget.secondary.address },
                      { key: 'mergedTier', label: 'Hạng KH', p: mergeTarget.primary.tier, s: mergeTarget.secondary.tier },
                    ].map((row) => (
                      <tr key={row.key}>
                        <td style={{ fontWeight: 600 }}>{row.label}</td>
                        <td>
                          <button
                            type="button"
                            className="btn xs ghost"
                            style={{ textAlign: 'left', width: '100%' }}
                            onClick={() => setMergeDraft((d) => ({ ...d, [row.key]: row.p }))}
                          >
                            {row.p || '—'}
                          </button>
                        </td>
                        <td>
                          <button
                            type="button"
                            className="btn xs ghost"
                            style={{ textAlign: 'left', width: '100%' }}
                            onClick={() => setMergeDraft((d) => ({ ...d, [row.key]: row.s }))}
                          >
                            {row.s || '—'}
                          </button>
                        </td>
                        <td>
                          <input
                            type="text"
                            value={mergeDraft[row.key]}
                            onChange={(e) => setMergeDraft((d) => ({ ...d, [row.key]: e.target.value }))}
                            style={{ width: '100%', fontSize: 16, padding: '4px 8px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                          />
                        </td>
                      </tr>
                    ))}
                    <tr>
                      <td style={{ fontWeight: 600 }}>Cộng dồn 360°</td>
                      <td className="tabular-nums">{mergeTarget.primary.ticketCount} ticket · {fmtVnd(mergeTarget.primary.totalRevenue)}</td>
                      <td className="tabular-nums">{mergeTarget.secondary.ticketCount} ticket · {fmtVnd(mergeTarget.secondary.totalRevenue)}</td>
                      <td className="tabular-nums" style={{ fontWeight: 700, color: '#00703c' }}>
                        {mergeTarget.primary.ticketCount + mergeTarget.secondary.ticketCount} ticket ·{' '}
                        {fmtVnd(mergeTarget.primary.totalRevenue + mergeTarget.secondary.totalRevenue)}
                      </td>
                    </tr>
                  </tbody>
                </table>
              </div>

              <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                Ghi chú kiểm toán (Audit Note)
                <input
                  type="text"
                  value={mergeDraft.note}
                  onChange={(e) => setMergeDraft((d) => ({ ...d, note: e.target.value }))}
                  placeholder="VD: Xác minh qua cuộc gọi & gộp 2 hồ sơ trùng SĐT chuẩn hóa"
                  style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                />
              </label>

              <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8 }}>
                <button type="button" className="btn ghost sm" onClick={() => setMergeTarget(null)}>Hủy</button>
                <button type="submit" className="btn sm" style={{ background: '#00703c', color: '#fff', borderColor: '#00703c' }} disabled={busy}>
                  <GitMerge size={14} /> {busy ? 'Đang gộp...' : 'Xác nhận Gộp hồ sơ 360°'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Audit Diff Drawer */}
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
