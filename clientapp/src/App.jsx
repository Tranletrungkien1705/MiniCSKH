/**
 * App.jsx — Khung ứng dụng chính VinaCore CSKH 360° theo chuẩn UI/UX Pro Max (1-Sidebar + Topbar Hub).
 * - Một menu điều hướng duy nhất bên trái (Collapsible Left Sidebar + Mobile Slide-Over Drawer), nhóm menu mặc định thu gọn.
 * - Topbar trắng thống nhất: VinaAppSwitcherButton, VinaNotifBell, VinaLanguageSwitcher, Ctrl+K, Org, tài khoản MiniSSO.
 * - Gắn VinaRowDetailHost ở tầng root để hỗ trợ double-click xem nhanh chi tiết dòng bảng toàn cục.
 */
import React, { useEffect, useMemo, useRef, useState } from 'react'
import { Link, NavLink, Outlet, Route, Routes, useLocation, useNavigate } from 'react-router-dom'
import {
  BarChart3,
  BookOpen,
  ChevronDown,
  ChevronRight,
  ClipboardList,
  FileText,
  Headphones,
  Inbox,
  Layers,
  LayoutDashboard,
  LogOut,
  Megaphone,
  Menu,
  MessageSquare,
  PanelLeftClose,
  PanelLeftOpen,
  PhoneCall,
  Plus,
  Search,
  ShieldAlert,
  ShieldCheck,
  Smile,
  Ticket,
  UserCircle2,
  Users,
  Video,
  Wrench,
  X,
} from 'lucide-react'
import { auth } from './api'
import { CATALOG_REGISTRY } from './data/catalogRegistry'
import { REPORTS_CATALOG } from './data/reportsCatalog'
import { CommandPalette } from './components/EnterprisePrimitives'
import {
  VinaAppSwitcherButton,
  VinaCopilotDrawer,
  VinaLanguageSwitcher,
  VinaNotifBell,
  VinaPageExportProvider,
  VinaRowDetailHost,
  useVinaI18n,
  useVinaPageExportContext,
} from './vinacore-ui'
import DashboardPage from './pages/DashboardPage'
import EticketsPage from './pages/EticketsPage'
import CustomersPage from './pages/CustomersPage'
import CampaignsSurveysPage from './pages/CampaignsSurveysPage'
import CallsConversationsPage from './pages/CallsConversationsPage'
import MeetingRoomPage from './pages/MeetingRoomPage'
import KbCenterPage from './pages/KbCenterPage'
import ReportsHubPage from './pages/ReportsHubPage'
import GenericModulePage from './pages/GenericModulePage'
import { PortalHomePage, PortalTrackPage, PublicSurveyPage } from './pages/PortalPages'

const IC = { size: 18, strokeWidth: 1.85, 'aria-hidden': true }

const PROCESS_TIERS = [
  {
    key: 'tier1',
    tierNo: 1,
    phase: 'input',
    icon: Inbox,
    title: 'Tầng 1 · Tiếp nhận & Phân bổ',
    items: [
      { to: '/', label: 'Tổng quan & Quy trình 7 bước', icon: LayoutDashboard, end: true },
      { to: '/calls?tab=calls', label: 'Tổng đài & Cuộc gọi đến', icon: PhoneCall },
      { to: '/calls?tab=conversations', label: 'Hội thoại Đa kênh', icon: MessageSquare },
      { to: '/etickets', label: 'Tiếp nhận & Phân bổ phiếu', icon: Ticket, exactPath: '/etickets' },
    ],
  },
  {
    key: 'tier2',
    tierNo: 2,
    phase: 'process',
    icon: Wrench,
    title: 'Tầng 2 · Xử lý Nghiệp vụ',
    items: [
      { to: '/etickets?status=PROCESSING', label: 'Xử lý phiếu & Phối hợp', icon: Ticket },
      { to: '/calls?tab=works', label: 'Công việc Xưởng & Kỹ thuật', icon: Wrench },
      { to: '/meeting', label: 'Phòng họp Video & Chat', icon: Video },
      { to: '/kb', label: 'Kho Tri thức CSKH', icon: BookOpen },
    ],
  },
  {
    key: 'tier3',
    tierNo: 3,
    phase: 'approve',
    icon: ShieldAlert,
    title: 'Tầng 3 · Cam kết xử lý, Leo thang & Hài lòng',
    items: [
      { to: '/etickets?sla=breached', label: 'Giám sát cam kết & Quá hạn', icon: ShieldCheck },
      { to: '/etickets?tab=legacy', label: 'Phiếu hỗ trợ nhanh', icon: ClipboardList },
      { to: '/campaigns?tab=cpn', label: 'Chiến dịch CSKH & Gọi ra', icon: Megaphone },
      { to: '/campaigns?tab=forms', label: 'Khảo sát hài lòng & Bồi thường', icon: Smile },
      { to: '/campaigns?tab=zalo', label: 'Zalo OA & Email hàng loạt', icon: MessageSquare },
    ],
  },
  {
    key: 'tier4',
    tierNo: 4,
    phase: 'done',
    icon: BarChart3,
    title: 'Tầng 4 · Khách hàng, Báo cáo & Danh mục',
    items: [
      { to: '/customers', label: 'Hồ sơ Khách hàng hợp nhất', icon: Users },
      { to: '/reports', label: 'Trung tâm Báo cáo', icon: BarChart3, count: REPORTS_CATALOG.length + 1 },
    ],
  },
]

const MASTER_GROUPS_ORDER = [
  '2. eTicket, SLA & Quy trình',
  '3. Khách hàng & Liên hệ',
  '4. Chiến dịch, Khảo sát & OmniChannel',
  '5. Tổng đài, Cuộc gọi & Âm thanh',
  '6. Tri thức (KB) & Tin tức',
  '7. Sản phẩm, Xe & Dịch vụ (RO)',
  '8. Màn hình động & Cấu hình cột',
  '9. Hệ thống, Phân quyền & Inos',
  '10. Hóa đơn, Thuế & Thanh toán',
  '11. Webhook, Sequence & Tích hợp',
  '12. Danh mục Chung (Mst*)',
]

function resolveGroupIcon(groupName = '') {
  const g = groupName.toLowerCase()
  if (g.includes('eticket') || g.includes('sla') || g.includes('quy trình')) return Ticket
  if (g.includes('khách hàng') || g.includes('liên hệ')) return Users
  if (g.includes('chiến dịch') || g.includes('khảo sát') || g.includes('omni')) return Megaphone
  if (g.includes('tổng đài') || g.includes('cuộc gọi') || g.includes('hội thoại')) return Headphones
  if (g.includes('tri thức') || g.includes('kb')) return BookOpen
  if (g.includes('báo cáo') || g.includes('rpt')) return BarChart3
  if (g.includes('phân quyền') || g.includes('bảo mật') || g.includes('hệ thống')) return ShieldCheck
  if (g.includes('sản phẩm') || g.includes('hóa đơn') || g.includes('tài chính')) return FileText
  return Layers
}

function isLinkMatched(to, loc) {
  const [p, qs] = to.split('?')
  if (qs) {
    const targetSp = new URLSearchParams(qs)
    const curSp = new URLSearchParams(loc.search)
    if (loc.pathname !== p) return false
    for (const [k, v] of targetSp.entries()) {
      if (curSp.get(k) !== v) return false
    }
    return true
  }
  if (loc.pathname !== p) return false
  if (p === '/etickets' && (loc.search.includes('tab=') || loc.search.includes('status=') || loc.search.includes('sla='))) return false
  if (p === '/calls' && loc.search.includes('tab=')) return false
  if (p === '/campaigns' && loc.search.includes('tab=')) return false
  return true
}

function inferTierFromRoute(pathname, search = '') {
  if (pathname === '/' || pathname === '') return 'tier1'
  for (const tier of PROCESS_TIERS) {
    if (tier.items.some(it => it.to !== '/' && isLinkMatched(it.to, { pathname, search }))) {
      return tier.key
    }
  }
  if (pathname.startsWith('/calls')) return search.includes('tab=works') ? 'tier2' : 'tier1'
  if (pathname.startsWith('/etickets')) return search.includes('sla=breached') ? 'tier3' : 'tier2'
  if (pathname.startsWith('/meeting') || pathname.startsWith('/kb')) return 'tier2'
  if (pathname.startsWith('/campaigns')) return 'tier3'
  if (pathname.startsWith('/customers') || pathname.startsWith('/reports') || pathname.startsWith('/catalog/')) return 'tier4'
  return 'tier1'
}

// Chỉ các màn hình dạng bảng / báo cáo / chứng từ mới được hiển thị thanh Xuất Excel / PDF
const EXPORT_ROUTE_PREFIXES = ['/etickets', '/customers', '/campaigns', '/calls', '/kb', '/reports', '/catalog/']

function Shell({ user, orgs, ssoInfo, onSwitchOrg, onLogout }) {
  const { t } = useVinaI18n()
  const loc = useLocation()
  const nav = useNavigate()
  const { exportConfig } = useVinaPageExportContext()
  const [activeTierKey, setActiveTierKey] = useState(() => inferTierFromRoute(loc.pathname, loc.search))
  const [sidebarCollapsed, setSidebarCollapsed] = useState(false)
  const [mobileNavOpen, setMobileNavOpen] = useState(false)
  const [navQuery, setNavQuery] = useState('')
  const [masterOpen, setMasterOpen] = useState(false)
  const [openGroups, setOpenGroups] = useState({})
  const [cmdOpen, setCmdOpen] = useState(false)
  const [sessionModalOpen, setSessionModalOpen] = useState(false)
  const [exportErr, setExportErr] = useState('')
  const [exportBusy, setExportBusy] = useState('')
  const downOnSessionBackdrop = useRef(false)

  // Chỉ lấy authority từ /api/sso/info; thiếu thì để rỗng (UI báo chưa cấu hình, không tự điền URL).
  const ssoAuthority = (ssoInfo?.ssoAuthority || '').replace(/\/$/, '')

  useEffect(() => {
    const tierKey = inferTierFromRoute(loc.pathname, loc.search)
    setActiveTierKey(tierKey)
    setMobileNavOpen(false)
    setExportErr('')
  }, [loc.pathname, loc.search])

  const catalogByGroup = useMemo(() => {
    const map = new Map()
    for (const m of CATALOG_REGISTRY) {
      if (!map.has(m.group)) map.set(m.group, [])
      map.get(m.group).push(m)
    }
    return map
  }, [])

  const masterGroups = useMemo(() => {
    const groups = []
    for (const gName of MASTER_GROUPS_ORDER) {
      const mods = catalogByGroup.get(gName) || []
      if (mods.length > 0) {
        const icon = resolveGroupIcon(gName)
        groups.push({
          key: gName,
          title: gName,
          items: mods.map(m => ({ to: `/catalog/${m.id}`, label: m.title, sub: m.code, icon }))
        })
      }
    }
    return groups
  }, [catalogByGroup])

  const commandItems = useMemo(() => {
    const core = [
      { label: 'Tổng quan CSKH', group: 'Tổng quan', path: '/', code: '/' },
      { label: 'Phiếu hỗ trợ', group: 'Ticket & CSKH', path: '/etickets', code: '/etickets' },
      { label: 'Hồ sơ khách hàng', group: 'Ticket & CSKH', path: '/customers', code: '/customers' },
      { label: 'Tổng đài & Cuộc gọi đến', group: 'Tổng đài & Video', path: '/calls', code: '/calls' },
      { label: 'Phòng họp Video & Chat', group: 'Tổng đài & Video', path: '/meeting', code: '/meeting' },
      { label: 'Chiến dịch & Khảo sát', group: 'Chiến dịch & KB', path: '/campaigns', code: '/campaigns' },
      { label: 'Kho tri thức CSKH', group: 'Chiến dịch & KB', path: '/kb', code: '/kb' },
      { label: 'Trung tâm Báo cáo', group: 'Danh mục & Báo cáo', path: '/reports', code: 'KPI_SLA' },
      { label: 'Cổng Khách hàng Tự phục vụ', group: 'Cổng Khách hàng', path: '/portal', code: '/portal' },
    ]
    const mods = CATALOG_REGISTRY.map(m => ({
      label: m.title,
      group: m.group,
      path: `/catalog/${m.id}`,
      code: m.code
    }))
    const rpts = REPORTS_CATALOG.map(r => ({
      label: r.title,
      group: 'Trung tâm Báo cáo',
      path: `/reports?id=${r.id}`,
      code: r.code
    }))
    return [...core, ...rpts, ...mods]
  }, [])

  useEffect(() => {
    const onKeyDown = (e) => {
      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
        e.preventDefault()
        setCmdOpen(prev => !prev)
      } else if (e.key === 'Escape') {
        if (cmdOpen) setCmdOpen(false)
        else if (sessionModalOpen) setSessionModalOpen(false)
      }
    }
    window.addEventListener('keydown', onKeyDown)
    return () => window.removeEventListener('keydown', onKeyDown)
  }, [cmdOpen, sessionModalOpen])

  const breadcrumb = useMemo(() => {
    const p = loc.pathname
    if (p === '/' || p === '') return { section: 'Tổng quan', title: 'Tổng quan CSKH' }
    if (p.startsWith('/etickets')) return { section: 'Ticket & CSKH', title: 'Phiếu hỗ trợ' }
    if (p.startsWith('/customers')) return { section: 'Ticket & CSKH', title: 'Hồ sơ khách hàng' }
    if (p.startsWith('/calls')) return { section: 'Tổng đài & Video', title: 'Tổng đài & Hội thoại' }
    if (p.startsWith('/meeting')) return { section: 'Tổng đài & Video', title: 'Phòng họp Video & Chat' }
    if (p.startsWith('/campaigns')) return { section: 'Chiến dịch & KB', title: 'Chiến dịch & Khảo sát' }
    if (p.startsWith('/kb')) return { section: 'Chiến dịch & KB', title: 'Kho tri thức CSKH' }
    if (p.startsWith('/reports')) {
      const sp = new URLSearchParams(loc.search)
      const rptId = sp.get('id')
      const rpt = rptId ? REPORTS_CATALOG.find(r => r.id === rptId) : null
      return { section: 'Danh mục & Báo cáo', title: rpt ? rpt.title : 'Trung tâm Báo cáo' }
    }
    if (p.startsWith('/catalog/')) {
      const id = p.replace('/catalog/', '')
      const mod = CATALOG_REGISTRY.find(m => m.id === id)
      if (mod) return { section: mod.group, title: mod.title }
    }
    return { section: 'VinaCore CSKH', title: 'Phân hệ Nghiệp vụ' }
  }, [loc.pathname, loc.search])

  const q = navQuery.trim().toLowerCase()
  const filterItems = (items) => {
    if (!q) return items
    return items.filter(it =>
      it.label.toLowerCase().includes(q) ||
      (it.sub || '').toLowerCase().includes(q) ||
      (it.to || '').toLowerCase().includes(q)
    )
  }

  const toggleGroup = (key) => setOpenGroups(prev => ({ ...prev, [key]: !prev[key] }))
  const excelFn = exportConfig?.onExcel || exportConfig?.onExportExcel
  const pdfFn = exportConfig?.onPdf || exportConfig?.onExportPdf
  const routeAllowsExport = EXPORT_ROUTE_PREFIXES.some(p => loc.pathname.startsWith(p))
  const showExportBar = routeAllowsExport && Boolean(excelFn || pdfFn)

  const runPageExport = async (kind) => {
    const fn = kind === 'excel' ? excelFn : pdfFn
    if (!fn) return
    setExportErr('')
    setExportBusy(kind)
    try {
      await fn()
    } catch (e) {
      setExportErr(e?.message || 'Không thể xuất tệp ở màn hình này.')
    } finally {
      setExportBusy('')
    }
  }

  const tenantLabel = user?.tenant || user?.orgName || '—'
  const displayName = user?.userName || user?.name || user?.email || 'Chuyên viên'

  return (
    <div className={`cskh-shell ${sidebarCollapsed ? 'sidebar-collapsed' : ''}`}>
      <VinaRowDetailHost />
      {mobileNavOpen ? (
        <div
          className="vc-mobile-backdrop"
          aria-hidden="true"
          onClick={() => setMobileNavOpen(false)}
        />
      ) : null}

      <aside
        className={`cskh-sidebar ${sidebarCollapsed ? 'collapsed' : ''} ${mobileNavOpen ? 'mobile-open' : ''}`}
        aria-label={t('nav.aria', 'Điều hướng VinaCore CSKH')}
      >
        <div className="cskh-sidebar-head">
          <Link
            to="/"
            className="cskh-brand"
            onClick={() => setMobileNavOpen(false)}
          >
            <div className="cskh-brand-mark">
              <Headphones size={19} strokeWidth={1.85} aria-hidden="true" />
            </div>
            <div style={{ minWidth: 0 }}>
              <div className="cskh-brand-name">VinaCore CSKH</div>
              <div className="cskh-brand-sub">Chăm sóc khách hàng 360°</div>
            </div>
          </Link>
          <button
            type="button"
            className="vc-sidebar-close cskh-mobile-close"
            aria-label={t('nav.close', 'Đóng menu')}
            onClick={() => setMobileNavOpen(false)}
          >
            <X {...IC} />
          </button>
        </div>

        <div className="cskh-sidebar-search">
          <input
            type="text"
            placeholder={t('nav.filter', 'Lọc nhanh menu & danh mục...')}
            aria-label={t('nav.filter', 'Lọc nhanh menu & danh mục...')}
            value={navQuery}
            onChange={e => setNavQuery(e.target.value)}
          />
        </div>

        <nav className="cskh-subnav">
          {PROCESS_TIERS.map(tier => {
            const visible = filterItems(tier.items)
            const showMasterInsideTier4 = tier.key === 'tier4' && (masterOpen || Boolean(q))
            const filteredMasterCount = masterGroups.reduce((acc, g) => acc + filterItems(g.items).length, 0)
            if (visible.length === 0 && !(tier.key === 'tier4' && filteredMasterCount > 0)) return null
            const isTierActive = activeTierKey === tier.key
            const isOpen = Boolean(q) || Boolean(openGroups[tier.key])
            const TierIcon = tier.icon || Layers
            return (
              <div key={tier.key} className={`cskh-tier-block ${isTierActive ? 'tier-active' : ''}`}>
                <button
                  type="button"
                  className={`cskh-tier-head cskh-group-btn tier-phase-${tier.phase}`}
                  title={tier.title}
                  aria-expanded={isOpen}
                  onClick={() => toggleGroup(tier.key)}
                >
                  <span className="cskh-group-left">
                    <span className="cskh-tier-ico" aria-hidden="true"><TierIcon {...IC} /></span>
                    <span className="cskh-tier-name">{tier.title.replace(/^Tầng \d+ · /, '')}</span>
                  </span>
                  <span className="cskh-chevron" aria-hidden="true">
                    {isOpen ? <ChevronDown size={16} strokeWidth={1.85} /> : <ChevronRight size={16} strokeWidth={1.85} />}
                  </span>
                </button>
                {isOpen && visible.map(it => {
                  const active = isLinkMatched(it.to, loc)
                  const ItemIcon = it.icon || Layers
                  return (
                    <NavLink
                      key={it.to}
                      to={it.to}
                      end={it.end}
                      title={it.label}
                      onClick={() => setMobileNavOpen(false)}
                      className={() => `cskh-sublink ${active ? 'active' : ''}`}
                    >
                      <span className="cskh-sublink-inner">
                        <span className="cskh-link-ico" aria-hidden="true"><ItemIcon {...IC} /></span>
                        <span className="cskh-sublink-text">{it.label}</span>
                      </span>
                      {it.count !== undefined && <span className="cskh-sub-badge">{it.count}</span>}
                    </NavLink>
                  )
                })}
                {isOpen && tier.key === 'tier4' && (
                  <>
                    <button
                      type="button"
                      className="cskh-master-toggle"
                      onClick={() => setMasterOpen(o => !o)}
                      aria-expanded={showMasterInsideTier4}
                    >
                      <span className="cskh-group-left">
                        <Layers size={16} strokeWidth={1.85} aria-hidden="true" />
                        <span>Danh mục dùng chung ({CATALOG_REGISTRY.length})</span>
                      </span>
                      <span className="cskh-chevron" aria-hidden="true">
                        {showMasterInsideTier4 ? <ChevronDown size={16} strokeWidth={1.85} /> : <ChevronRight size={16} strokeWidth={1.85} />}
                      </span>
                    </button>
                    {showMasterInsideTier4 && masterGroups.map(g => {
                      const mVis = filterItems(g.items)
                      if (mVis.length === 0) return null
                      const mOpen = Boolean(q) || Boolean(openGroups['master:' + g.key])
                      return (
                        <div key={g.key}>
                          <button
                            type="button"
                            className="cskh-subgroup-label cskh-group-btn"
                            title={g.title}
                            aria-expanded={mOpen}
                            onClick={() => toggleGroup('master:' + g.key)}
                          >
                            <span className="cskh-tier-name">{g.title}</span>
                            <span className="cskh-chevron" aria-hidden="true">
                              {mOpen ? <ChevronDown size={15} strokeWidth={1.85} /> : <ChevronRight size={15} strokeWidth={1.85} />}
                            </span>
                          </button>
                          {mOpen && mVis.map(it => {
                            const ModIcon = it.icon || Layers
                            return (
                              <NavLink
                                key={it.to}
                                to={it.to}
                                title={it.label}
                                onClick={() => setMobileNavOpen(false)}
                                className={({ isActive }) => `cskh-sublink ${isActive ? 'active' : ''}`}
                              >
                                <span className="cskh-sublink-inner">
                                  <span className="cskh-link-ico" aria-hidden="true"><ModIcon size={16} strokeWidth={1.85} /></span>
                                  <span className="cskh-sublink-text">{it.label}</span>
                                </span>
                              </NavLink>
                            )
                          })}
                        </div>
                      )
                    })}
                  </>
                )}
              </div>
            )
          })}
        </nav>

        <div className="cskh-sidebar-foot">
          <button type="button" onClick={() => { setSessionModalOpen(true); setMobileNavOpen(false) }}>
            Tài khoản SSO
          </button>
          <Link to="/portal" onClick={() => setMobileNavOpen(false)}>Cổng Hỗ trợ</Link>
          <button type="button" onClick={onLogout}>Đăng xuất</button>
        </div>
      </aside>

      <div className="cskh-frame">
        <header className="cskh-topbar">
          <div className="cskh-topbar-left">
            <button
              type="button"
              className="vc-hamburger-btn cskh-hamburger-btn"
              aria-label={t('nav.open', 'Mở menu điều hướng')}
              aria-expanded={mobileNavOpen}
              onClick={() => setMobileNavOpen(v => !v)}
            >
              <Menu {...IC} />
            </button>
            <button
              type="button"
              className="vc-sidebar-toggle-btn"
              aria-label={sidebarCollapsed ? t('nav.expand', 'Mở rộng menu trái') : t('nav.collapse', 'Thu gọn menu trái')}
              title={sidebarCollapsed ? t('nav.expand', 'Mở rộng menu trái') : t('nav.collapse', 'Thu gọn menu trái')}
              onClick={() => setSidebarCollapsed(c => !c)}
            >
              {sidebarCollapsed ? <PanelLeftOpen {...IC} /> : <PanelLeftClose {...IC} />}
            </button>
            <VinaAppSwitcherButton />
            <div className="cskh-topbar-title">
              {breadcrumb.section} · {exportConfig?.label || breadcrumb.title}
            </div>
          </div>

          <div className="cskh-top-right">
            <button
              type="button"
              className="vc-tb-btn cskh-top-search"
              onClick={() => setCmdOpen(true)}
              title="Mở tìm nhanh phân hệ & báo cáo (Ctrl+K)"
            >
              <Search size={16} strokeWidth={1.85} aria-hidden="true" />
              <span>Tìm</span>
              <span className="cskh-kbd">Ctrl+K</span>
            </button>

            {orgs.length > 0 && (
              <select
                className="cskh-top-select"
                value={user?.orgApiKey || ''}
                onChange={e => onSwitchOrg(e.target.value)}
                title="Chuyển Đơn vị / Tổ chức"
                aria-label="Chuyển Đơn vị / Tổ chức"
              >
                {orgs.map(o => <option key={o.id} value={o.apiKey}>{o.name}</option>)}
              </select>
            )}

            <VinaNotifBell />
            <VinaLanguageSwitcher />

            <button
              type="button"
              className="vc-tb-btn cskh-top-user"
              onClick={() => setSessionModalOpen(true)}
              title={`Phiên làm việc: [${tenantLabel}] ${displayName}`}
            >
              <UserCircle2 size={16} strokeWidth={1.85} aria-hidden="true" />
              <span>[{tenantLabel}] {displayName}</span>
            </button>
            <button
              type="button"
              className="vc-tb-btn cskh-top-logout"
              onClick={onLogout}
              title={t('common.logout', 'Đăng xuất')}
              aria-label={t('common.logout', 'Đăng xuất')}
            >
              <LogOut size={16} strokeWidth={1.85} aria-hidden="true" />
              <span className="btn-label">{t('common.logout', 'Đăng xuất')}</span>
            </button>
          </div>
        </header>

        <div className="cskh-main">
          <div className="cskh-subbar">
            <div className="breadcrumb" aria-label="Đường dẫn trang hiện tại">
              <span>VinaCore CSKH</span>
              <span>/</span>
              <span>{breadcrumb.section}</span>
              <span>/</span>
              <strong>{exportConfig?.label || breadcrumb.title}</strong>
            </div>
            <div className="row">
              {showExportBar && (
                <div className="cskh-export-bar">
                  {excelFn && (
                    <button
                      type="button"
                      className="btn ghost sm"
                      disabled={exportBusy === 'excel'}
                      onClick={() => runPageExport('excel')}
                      title={exportConfig?.label ? `Xuất Excel (.xlsx) — ${exportConfig.label}` : 'Xuất Excel (.xlsx)'}
                    >
                      {exportBusy === 'excel' ? 'Đang xuất...' : 'Xuất Excel (.xlsx)'}
                    </button>
                  )}
                  {pdfFn && (
                    <button
                      type="button"
                      className="btn ghost sm"
                      disabled={exportBusy === 'pdf'}
                      onClick={() => runPageExport('pdf')}
                      title={exportConfig?.label ? `In / Tải PDF — ${exportConfig.label}` : 'In / Tải PDF'}
                    >
                      {exportBusy === 'pdf' ? 'Đang in...' : 'In / Tải PDF'}
                    </button>
                  )}
                </div>
              )}
              <button type="button" className="btn ghost sm" onClick={() => nav('/meeting')}>
                <Video size={15} strokeWidth={1.85} aria-hidden="true" /> Phòng họp Video
              </button>
              <button type="button" className="btn ghost sm" onClick={() => nav('/customers')}>
                <Plus size={15} strokeWidth={1.85} aria-hidden="true" /> Khách hàng
              </button>
              <button type="button" className="btn sm" onClick={() => nav('/etickets')}>
                <Plus size={15} strokeWidth={1.85} aria-hidden="true" /> Phiếu hỗ trợ
              </button>
            </div>
          </div>

          {exportErr && (
            <div style={{ padding: '8px 20px 0' }}>
              <div className="flash err" role="alert">
                <span>{exportErr}</span>
                <button type="button" className="btn xs gray" aria-label="Đóng thông báo lỗi" onClick={() => setExportErr('')}>
                  <X size={14} strokeWidth={1.85} aria-hidden="true" />
                </button>
              </div>
            </div>
          )}

          <main className="content-body">
            <Outlet />
          </main>
        </div>
      </div>

      <CommandPalette
        open={cmdOpen}
        onClose={() => setCmdOpen(false)}
        items={commandItems}
        onNavigate={(path) => nav(path)}
      />

      {sessionModalOpen ? (
        <div
          className="vc-modal-backdrop"
          role="dialog"
          aria-modal="true"
          aria-label="Thông tin Phiên đăng nhập MiniSSO"
          onMouseDown={e => { downOnSessionBackdrop.current = e.target === e.currentTarget }}
          onClick={e => {
            if (downOnSessionBackdrop.current && e.target === e.currentTarget) setSessionModalOpen(false)
            downOnSessionBackdrop.current = false
          }}
        >
          <div className="vc-modal" onClick={(e) => e.stopPropagation()}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 10 }}>
              <h3 style={{ margin: 0, fontSize: 17, color: '#0f172a' }}>
                Phiên làm việc &amp; Tài khoản MiniSSO
              </h3>
              <button type="button" className="btn xs ghost" onClick={() => setSessionModalOpen(false)}>Đóng</button>
            </div>
            <div className="dl" style={{ marginBottom: 12 }}>
              <div className="dl-item"><span className="k">Người dùng</span><span className="v">{displayName}</span></div>
              <div className="dl-item"><span className="k">Email</span><span className="v mono">{user?.email || user?.userCode || '—'}</span></div>
              <div className="dl-item"><span className="k">Tổ chức / Đơn vị</span><span className="v"><b>{tenantLabel}</b></span></div>
              <div className="dl-item"><span className="k">Vai trò</span><span className="v">{user?.role || (user?.roles || []).join(', ') || 'Agent'}</span></div>
            </div>
            <div style={{ display: 'flex', flexWrap: 'wrap', gap: 8, justifyContent: 'space-between', marginTop: 12 }}>
              <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap' }}>
                {ssoAuthority ? (
                  <>
                    <a className="btn ghost sm" href={`${ssoAuthority}/privacy-consent`} target="_blank" rel="noreferrer">
                      Quản lý Đồng thuận NĐ 13 ↗
                    </a>
                    <a className="btn ghost sm" href={`${ssoAuthority}/portal`} target="_blank" rel="noreferrer">
                      Cổng Ứng dụng VinaCore ↗
                    </a>
                  </>
                ) : (
                  <span className="muted">Chưa cấu hình MiniSSO (thiếu SSO_AUTHORITY).</span>
                )}
              </div>
              <div style={{ display: 'flex', gap: 8 }}>
                <button type="button" className="btn ghost sm" onClick={() => setSessionModalOpen(false)}>Đóng</button>
                <button type="button" className="btn danger sm" onClick={() => { setSessionModalOpen(false); onLogout() }}>
                  Đăng xuất
                </button>
              </div>
            </div>
          </div>
        </div>
      ) : null}

      <VinaCopilotDrawer
        key={user?.userCode || user?.email || 'cskh'}
        botName="CskhCopilot"
        roleLabel={`${user?.role || 'Agent'} · CSKH 360°`}
        providerLabel="Gemini 3.5 Flash"
        suggestedPrompts={[
          'Danh sách eTicket rủi ro SLA sắp trễ hạn',
          'Tra cứu hồ sơ khách hàng 360',
          'Tra mã lỗi ErridnSkyCS.ET_Ticket_CheckDB_TicketStatusNotMatched',
          'Tạo eTicket cho khách hàng Minh Anh về lỗi đăng nhập mức cao',
        ]}
        welcomeMessage="Xin chào! Tôi là CskhCopilot — trợ lý AI Tổng đài & CSKH 360°. Tôi có thể liệt kê eTicket rủi ro SLA, tra cứu Hồ sơ khách hàng, tra 493+ mã lỗi SkyCS hoặc tạo eTicket mới (qua Thẻ Xác Nhận)."
        onActionConfirmed={() => window.dispatchEvent(new CustomEvent('vinacore:refresh'))}
      />
    </div>
  )
}

export default function App() {
  const loc = useLocation()
  const [checking, setChecking] = useState(true)
  const [user, setUser] = useState(null)
  const [orgs, setOrgs] = useState([])
  const [ssoInfo, setSsoInfo] = useState(null)
  const [ssoError, setSsoError] = useState('')

  useEffect(() => {
    const url = new URL(window.location.href)
    const err = url.searchParams.get('sso_error')
    if (err) {
      setSsoError(err)
      url.searchParams.delete('sso_error')
      window.history.replaceState(null, '', url.pathname + url.search + url.hash)
    }
  }, [])

  const startSsoLogin = () => {
    const base = ssoInfo?.ssoLoginUrl || '/api/auth/sso/login'
    const returnTo = window.location.pathname + window.location.search + window.location.hash
    window.location.assign(base + (base.includes('?') ? '&' : '?') + 'returnTo=' + encodeURIComponent(returnTo))
  }

  const isPublicRoute = loc.pathname.startsWith('/portal') || loc.pathname.startsWith('/survey/')

  const loadSession = async () => {
    try {
      const [ssoRes, meRes, orgRes] = await Promise.allSettled([
        auth.ssoSession(),
        auth.me(),
        auth.orgs()
      ])
      const sso = ssoRes.status === 'fulfilled' ? ssoRes.value : null
      const me = meRes.status === 'fulfilled' ? meRes.value : null
      const orgData = orgRes.status === 'fulfilled' ? orgRes.value : null
      const orgList = orgData?.items || []
      setOrgs(orgList)
      if (sso) setSsoInfo(sso)

      if (sso?.authenticated && me?.authenticated) {
        setUser({ ...me, tenant: sso.tenant || me.orgName || '—', roles: sso.roles, isSso: true })
      } else if (sso?.authenticated) {
        setUser({
          authenticated: true,
          userCode: sso.email || sso.name || 'sso-user',
          userName: sso.name || sso.email || 'Chuyên viên',
          email: sso.email || '',
          tenant: sso.tenant || orgData?.items?.[0]?.name || '—',
          role: sso.roles?.[0] || 'Agent',
          roles: sso.roles || ['Agent'],
          orgApiKey: orgData?.currentOrgKey || orgList[0]?.apiKey || '',
          isSso: true
        })
      } else if (me?.authenticated && (import.meta.env.DEV || import.meta.env.VITE_ALLOW_LOCAL_LOGIN === 'true')) {
        setUser({ ...me, tenant: me.orgName || '—', isSso: false })
      } else {
        setUser(null)
      }
    } catch {
      setUser(null)
    } finally {
      setChecking(false)
    }
  }

  useEffect(() => {
    if (!isPublicRoute) loadSession()
    else setChecking(false)
  }, [isPublicRoute])

  useEffect(() => {
    if (!isPublicRoute && !checking && !user && !ssoError) startSsoLogin()
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [isPublicRoute, checking, user, ssoError])

  const handleLogout = async () => {
    const results = await Promise.allSettled([auth.ssoLogout(), auth.logout()])
    const logoutUrl = results.map(r => (r.status === 'fulfilled' ? r.value?.ssoLogoutUrl : null)).find(Boolean)
    setUser(null)
    if (logoutUrl) window.location.assign(logoutUrl)
  }

  const handleSwitchOrg = async (apiKey) => {
    if (!apiKey) return
    await auth.switchOrg(apiKey)
    window.location.reload()
  }

  if (isPublicRoute) {
    return (
      <Routes>
        <Route path="/portal" element={<PortalHomePage mode="kb" />} />
        <Route path="/portal/new-ticket" element={<PortalHomePage mode="new-ticket" />} />
        <Route path="/portal/track" element={<PortalTrackPage />} />
        <Route path="/survey/:token" element={<PublicSurveyPage />} />
      </Routes>
    )
  }

  if (checking || (!user && !ssoError)) {
    return (
      <div className="cskh-sso-splash" style={{ minHeight: '100dvh', display: 'grid', placeItems: 'center', background: '#0f172a' }}>
        <div>Đang đồng bộ phiên đăng nhập tập trung MiniSSO...</div>
      </div>
    )
  }

  if (!user) {
    return (
      <div className="cskh-sso-splash">
        <div className="cskh-sso-card">
          <h3 style={{ margin: 0 }}>VinaCore CSKH 360°</h3>
          <div className="muted">Không thể đăng nhập qua MiniSSO ({ssoError}). Vui lòng thử lại.</div>
          <button type="button" className="btn" onClick={startSsoLogin}>Đăng nhập tập trung qua MiniSSO</button>
          {(ssoInfo?.ssoRegisterUrl || ssoInfo?.ssoAuthority)
            ? <a href={ssoInfo.ssoRegisterUrl || `${String(ssoInfo.ssoAuthority).replace(/\/$/, '')}/register`} target="_blank" rel="noreferrer">Đăng ký tài khoản mới</a>
            : <span className="muted">Chưa cấu hình MiniSSO (thiếu SSO_AUTHORITY).</span>}
        </div>
      </div>
    )
  }

  return (
    <VinaPageExportProvider>
      <Routes>
        <Route path="/portal" element={<PortalHomePage mode="kb" />} />
        <Route path="/portal/new-ticket" element={<PortalHomePage mode="new-ticket" />} />
        <Route path="/portal/track" element={<PortalTrackPage />} />
        <Route path="/survey/:token" element={<PublicSurveyPage />} />
        <Route element={<Shell user={user} orgs={orgs} ssoInfo={ssoInfo} onSwitchOrg={handleSwitchOrg} onLogout={handleLogout} />}>
          <Route path="/" element={<DashboardPage />} />
          <Route path="/etickets" element={<EticketsPage currentUser={user} />} />
          <Route path="/customers" element={<CustomersPage />} />
          <Route path="/campaigns" element={<CampaignsSurveysPage />} />
          <Route path="/calls" element={<CallsConversationsPage />} />
          <Route path="/meeting" element={<MeetingRoomPage currentUser={user} />} />
          <Route path="/meeting/:roomId" element={<MeetingRoomPage currentUser={user} />} />
          <Route path="/kb" element={<KbCenterPage />} />
          <Route path="/reports" element={<ReportsHubPage />} />
          <Route path="/catalog/:moduleId" element={<GenericModulePage />} />
          <Route path="*" element={<DashboardPage />} />
        </Route>
      </Routes>
    </VinaPageExportProvider>
  )
}
