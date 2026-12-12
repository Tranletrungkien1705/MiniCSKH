/**
 * App.jsx — Khung ứng dụng VinaCore CSKH theo chuẩn thương mại SkyCS:
 * - Row 1 (52px, trắng thuần): Thương hiệu VinaCore CSKH + Thanh điều hướng ngang phẳng (gạch chân #00703c) + Menu mở rộng (Video, Danh mục 210 phân hệ) + Topbar controls gọn + 1 User Pill Dropdown duy nhất.
 * - Row 2 (48px, trắng thuần): Tiêu đề trang sạch + Xuất Excel/PDF + DUY NHẤT 1 nút chính #00703c (+ Thêm mới) + Menu [...].
 * - Mobile (390x844): Nút Hamburger mở Drawer trượt ngang mượt, 0 tràn ngang.
 */
import React, { useEffect, useMemo, useRef, useState } from 'react'
import { Link, NavLink, Outlet, Route, Routes, useLocation, useNavigate } from 'react-router-dom'
import {
  BarChart3,
  BookOpen,
  ChevronDown,
  ChevronRight,
  Download,
  ExternalLink,
  FileSpreadsheet,
  FileText,
  Headphones,
  Layers,
  LayoutDashboard,
  LogOut,
  Megaphone,
  Menu,
  MoreHorizontal,
  PhoneCall,
  Plus,
  Search,
  ShieldCheck,
  Ticket,
  UserCircle2,
  Users,
  Video,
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
import EticketDetailPage from './pages/EticketDetailPage'
import CustomersPage from './pages/CustomersPage'
import CustomerDetailPage from './pages/CustomerDetailPage'
import CampaignsSurveysPage from './pages/CampaignsSurveysPage'
import CallsConversationsPage from './pages/CallsConversationsPage'
import MeetingRoomPage from './pages/MeetingRoomPage'
import KbCenterPage from './pages/KbCenterPage'
import ReportsHubPage from './pages/ReportsHubPage'
import GenericModulePage from './pages/GenericModulePage'
import { PortalHomePage, PortalTrackPage, PublicSurveyPage } from './pages/PortalPages'

const PRIMARY_NAV = [
  { to: '/customers', label: 'Khách hàng', icon: Users },
  { to: '/campaigns', label: 'Chiến dịch', icon: Megaphone },
  { to: '/etickets', label: 'eTicket', icon: Ticket },
  { to: '/calls', label: 'Tổng đài', icon: PhoneCall },
  { to: '/kb', label: 'Kho tri thức', icon: BookOpen },
  { to: '/reports', label: 'Báo cáo', icon: BarChart3 },
  { to: '/', label: 'Tổng quan', icon: LayoutDashboard, end: true },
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

// Màn hình sử dụng SkyCS Full-Bleed Split Workspace (không bọc padding thừa)
const WORKSPACE_ROUTES = ['/customers', '/etickets', '/calls', '/campaigns']

function getInitials(name = '') {
  const parts = String(name || 'CS').trim().split(/\s+/).filter(Boolean)
  if (parts.length === 0) return 'CS'
  if (parts.length === 1) return parts[0].slice(0, 2).toUpperCase()
  return (parts[0][0] + parts[parts.length - 1][0]).toUpperCase()
}

function Shell({ user, orgs, ssoInfo, onSwitchOrg, onLogout }) {
  const { t } = useVinaI18n()
  const loc = useLocation()
  const nav = useNavigate()
  const { exportConfig } = useVinaPageExportContext()

  const [mobileNavOpen, setMobileNavOpen] = useState(false)
  const [moreMenuOpen, setMoreMenuOpen] = useState(false)
  const [userMenuOpen, setUserMenuOpen] = useState(false)
  const [row2MoreOpen, setRow2MoreOpen] = useState(false)
  const [catQuery, setCatQuery] = useState('')
  const [openCatGroups, setOpenCatGroups] = useState({})
  const [cmdOpen, setCmdOpen] = useState(false)
  const [sessionModalOpen, setSessionModalOpen] = useState(false)
  const [exportErr, setExportErr] = useState('')
  const [exportBusy, setExportBusy] = useState('')

  const moreRef = useRef(null)
  const userMenuRef = useRef(null)
  const row2MoreRef = useRef(null)
  const downOnSessionBackdrop = useRef(false)

  const ssoAuthority = (ssoInfo?.ssoAuthority || '').replace(/\/$/, '')

  useEffect(() => {
    setMobileNavOpen(false)
    setMoreMenuOpen(false)
    setUserMenuOpen(false)
    setRow2MoreOpen(false)
    setExportErr('')
  }, [loc.pathname, loc.search])

  useEffect(() => {
    const onDown = (e) => {
      if (moreRef.current && !moreRef.current.contains(e.target)) setMoreMenuOpen(false)
      if (userMenuRef.current && !userMenuRef.current.contains(e.target)) setUserMenuOpen(false)
      if (row2MoreRef.current && !row2MoreRef.current.contains(e.target)) setRow2MoreOpen(false)
    }
    document.addEventListener('mousedown', onDown)
    return () => document.removeEventListener('mousedown', onDown)
  }, [])

  useEffect(() => {
    const onKeyDown = (e) => {
      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
        e.preventDefault()
        setCmdOpen((prev) => !prev)
      } else if (e.key === 'Escape') {
        if (cmdOpen) setCmdOpen(false)
        else if (sessionModalOpen) setSessionModalOpen(false)
        else {
          setMoreMenuOpen(false)
          setUserMenuOpen(false)
          setRow2MoreOpen(false)
          setMobileNavOpen(false)
        }
      }
    }
    window.addEventListener('keydown', onKeyDown)
    return () => window.removeEventListener('keydown', onKeyDown)
  }, [cmdOpen, sessionModalOpen])

  const masterGroups = useMemo(() => {
    const map = new Map()
    for (const m of CATALOG_REGISTRY) {
      if (!map.has(m.group)) map.set(m.group, [])
      map.get(m.group).push(m)
    }
    const groups = []
    for (const gName of MASTER_GROUPS_ORDER) {
      const mods = map.get(gName) || []
      if (mods.length > 0) {
        groups.push({
          key: gName,
          title: gName,
          items: mods.map((m) => ({ to: `/catalog/${m.id}`, label: m.title, sub: m.code })),
        })
      }
    }
    return groups
  }, [])

  const commandItems = useMemo(() => {
    const core = [
      { label: 'Quản lý khách hàng', group: 'Khách hàng', path: '/customers', code: '/customers' },
      { label: 'Quản lý eTicket', group: 'eTicket', path: '/etickets', code: '/etickets' },
      { label: 'Chiến dịch & Khảo sát', group: 'Chiến dịch', path: '/campaigns', code: '/campaigns' },
      { label: 'Tổng đài & Hội thoại', group: 'Tổng đài', path: '/calls', code: '/calls' },
      { label: 'Phòng họp Video & Chat', group: 'Tổng đài', path: '/meeting', code: '/meeting' },
      { label: 'Kho tri thức CSKH', group: 'Kho tri thức', path: '/kb', code: '/kb' },
      { label: 'Trung tâm Báo cáo', group: 'Báo cáo', path: '/reports', code: 'KPI_SLA' },
      { label: 'Tổng quan CSKH', group: 'Tổng quan', path: '/', code: '/' },
      { label: 'Cổng Khách hàng Tự phục vụ', group: 'Cổng Hỗ trợ', path: '/portal', code: '/portal' },
    ]
    const mods = CATALOG_REGISTRY.map((m) => ({
      label: m.title,
      group: m.group,
      path: `/catalog/${m.id}`,
      code: m.code,
    }))
    const rpts = REPORTS_CATALOG.map((r) => ({
      label: r.title,
      group: 'Trung tâm Báo cáo',
      path: `/reports?id=${r.id}`,
      code: r.code,
    }))
    return [...core, ...rpts, ...mods]
  }, [])

  const pageTitle = useMemo(() => {
    const p = loc.pathname
    if (p === '/' || p === '') return 'Tổng quan CSKH'
    if (p.startsWith('/customers')) return 'Quản lý khách hàng'
    if (p.startsWith('/etickets')) return 'Quản lý eTicket'
    if (p.startsWith('/calls')) return 'Tổng đài & Hội thoại'
    if (p.startsWith('/campaigns')) return 'Chiến dịch & Khảo sát'
    if (p.startsWith('/kb')) return 'Kho tri thức CSKH'
    if (p.startsWith('/meeting')) return 'Phòng họp Video & Chat'
    if (p.startsWith('/reports')) {
      const sp = new URLSearchParams(loc.search)
      const rptId = sp.get('id')
      const rpt = rptId ? REPORTS_CATALOG.find((r) => r.id === rptId) : null
      return rpt ? rpt.title : 'Trung tâm Báo cáo'
    }
    if (p.startsWith('/catalog/')) {
      const id = p.replace('/catalog/', '')
      const mod = CATALOG_REGISTRY.find((m) => m.id === id)
      if (mod) return mod.title
    }
    return exportConfig?.title || 'VinaCore CSKH'
  }, [loc.pathname, loc.search, exportConfig?.title])

  const isWorkspaceRoute = WORKSPACE_ROUTES.some((r) => loc.pathname.startsWith(r))
  const isDetailRoute =
    /^\/etickets\/.+/.test(loc.pathname) || /^\/customers\/.+/.test(loc.pathname)
  const isMoreRouteActive = loc.pathname.startsWith('/meeting') || loc.pathname.startsWith('/catalog/')

  const excelFn = exportConfig?.onExportExcel || exportConfig?.onExcel
  const pdfFn = exportConfig?.onExportPdf || exportConfig?.onPdf
  const csvFn = exportConfig?.onExportCsv
  const primaryAction = exportConfig?.primaryAction

  const runPageExport = async (kind) => {
    const fn = kind === 'excel' ? excelFn : kind === 'pdf' ? pdfFn : csvFn
    if (!fn) return
    setExportErr('')
    setExportBusy(kind)
    setRow2MoreOpen(false)
    try {
      await fn()
    } catch (e) {
      setExportErr(e?.message || 'Không thể xuất tệp ở màn hình này.')
    } finally {
      setExportBusy('')
    }
  }

  const tenantLabel = user?.tenant || user?.orgName || 'VinaCore'
  const displayName = user?.userName || user?.name || user?.email || 'Chuyên viên'
  const initials = getInitials(displayName)

  const cq = catQuery.trim().toLowerCase()
  const filteredMasterGroups = useMemo(() => {
    if (!cq) return masterGroups
    return masterGroups
      .map((g) => ({
        ...g,
        items: g.items.filter(
          (it) =>
            it.label.toLowerCase().includes(cq) ||
            (it.sub || '').toLowerCase().includes(cq)
        ),
      }))
      .filter((g) => g.items.length > 0)
  }, [masterGroups, cq])

  const toggleCatGroup = (key) =>
    setOpenCatGroups((prev) => ({ ...prev, [key]: !prev[key] }))

  return (
    <div className="sky-shell">
      <VinaRowDetailHost />

      {/* ── ROW 1: 52px Pure-White Horizontal Topbar ── */}
      <header className="sky-topbar">
        <div className="sky-topbar-left">
          <button
            type="button"
            className="sky-hamburger-btn"
            aria-label={t('nav.open', 'Mở menu điều hướng')}
            aria-expanded={mobileNavOpen}
            onClick={() => setMobileNavOpen((v) => !v)}
          >
            <Menu size={18} strokeWidth={2} />
          </button>

          <Link to="/" className="sky-brand">
            <span className="sky-brand-mark" aria-hidden="true">
              <Headphones size={16} strokeWidth={2.1} />
            </span>
            <span className="sky-brand-name">
              VinaCore<span>CSKH</span>
            </span>
          </Link>

          <nav className="sky-nav" aria-label={t('nav.aria', 'Điều hướng VinaCore CSKH')}>
            {PRIMARY_NAV.map((item) => (
              <NavLink
                key={item.to}
                to={item.to}
                end={item.end}
                className={({ isActive }) => `sky-nav-tab ${isActive ? 'active' : ''}`}
              >
                {item.label}
              </NavLink>
            ))}

            <div className="sky-nav-more-wrap" ref={moreRef}>
              <button
                type="button"
                className={`sky-nav-more-btn ${isMoreRouteActive || moreMenuOpen ? 'active' : ''}`}
                aria-label="Phân hệ mở rộng & Danh mục dùng chung"
                aria-expanded={moreMenuOpen}
                title="Phòng họp Video & Danh mục 210 phân hệ"
                onClick={() => setMoreMenuOpen((v) => !v)}
              >
                <MoreHorizontal size={18} strokeWidth={2} />
              </button>

              {moreMenuOpen && (
                <div className="sky-menu-pop left wide" role="dialog" aria-label="Phân hệ mở rộng">
                  <button
                    type="button"
                    className="sky-menu-item"
                    onClick={() => {
                      setMoreMenuOpen(false)
                      nav('/meeting')
                    }}
                  >
                    <span className="sky-menu-item-left">
                      <Video size={15} strokeWidth={1.9} />
                      <span>Phòng họp Video &amp; Chat</span>
                    </span>
                  </button>
                  <Link
                    to="/portal"
                    className="sky-menu-item"
                    onClick={() => setMoreMenuOpen(false)}
                  >
                    <span className="sky-menu-item-left">
                      <ExternalLink size={15} strokeWidth={1.9} />
                      <span>Cổng Khách hàng Tự phục vụ</span>
                    </span>
                  </Link>

                  <div className="sky-menu-divider" />
                  <div className="sky-menu-section">
                    Danh mục dùng chung ({CATALOG_REGISTRY.length} phân hệ)
                  </div>
                  <div className="sky-catalog-search">
                    <input
                      type="text"
                      value={catQuery}
                      onChange={(e) => setCatQuery(e.target.value)}
                      placeholder="Tìm nhanh trong 210 phân hệ..."
                      aria-label="Tìm nhanh phân hệ danh mục"
                    />
                  </div>
                  <div className="sky-catalog-scroll">
                    {filteredMasterGroups.map((g) => {
                      const isOpen = Boolean(cq) || Boolean(openCatGroups[g.key])
                      return (
                        <div key={g.key}>
                          <button
                            type="button"
                            className="sky-menu-item"
                            style={{ fontWeight: 600, fontSize: 12.5 }}
                            onClick={() => toggleCatGroup(g.key)}
                            aria-expanded={isOpen}
                          >
                            <span className="sky-menu-item-left">
                              <Layers size={14} strokeWidth={1.9} />
                              <span>{g.title}</span>
                            </span>
                            {isOpen ? <ChevronDown size={14} /> : <ChevronRight size={14} />}
                          </button>
                          {isOpen &&
                            g.items.map((it) => (
                              <Link
                                key={it.to}
                                to={it.to}
                                className="sky-menu-item"
                                style={{ paddingLeft: 28, fontSize: 12.5 }}
                                onClick={() => setMoreMenuOpen(false)}
                              >
                                <span className="sky-menu-item-left">
                                  <span>{it.label}</span>
                                </span>
                              </Link>
                            ))}
                        </div>
                      )
                    })}
                    {filteredMasterGroups.length === 0 && (
                      <div className="muted center" style={{ padding: 14 }}>
                        Không tìm thấy phân hệ phù hợp.
                      </div>
                    )}
                  </div>
                </div>
              )}
            </div>
          </nav>
        </div>

        <div className="sky-topbar-right">
          <VinaAppSwitcherButton />

          <button
            type="button"
            className="vc-tb-btn vc-tb-icon"
            onClick={() => setCmdOpen(true)}
            title="Tìm nhanh phân hệ & báo cáo (Ctrl+K)"
            aria-label="Tìm nhanh phân hệ và báo cáo"
          >
            <Search size={16} strokeWidth={1.9} />
          </button>

          <VinaNotifBell />
          <VinaLanguageSwitcher />

          {/* 1 single User Avatar/Name Pill Dropdown (Org switcher + SSO + Portal + Đăng xuất) */}
          <div className="sky-user-wrap" ref={userMenuRef}>
            <button
              type="button"
              className={`sky-user-pill ${userMenuOpen ? 'is-open' : ''}`}
              onClick={() => setUserMenuOpen((v) => !v)}
              aria-expanded={userMenuOpen}
              aria-label="Tài khoản người dùng"
              title={`${displayName} · ${tenantLabel}`}
            >
              <span className="sky-user-avatar" aria-hidden="true">{initials}</span>
              <span className="sky-user-name">{displayName}</span>
              <ChevronDown size={14} strokeWidth={2} aria-hidden="true" />
            </button>

            {userMenuOpen && (
              <div className="sky-menu-pop" role="dialog" aria-label="Menu tài khoản">
                <div className="sky-menu-head">
                  <div className="sky-menu-head-name">{displayName}</div>
                  <div className="sky-menu-head-sub">
                    {user?.email || user?.userCode || tenantLabel}
                  </div>
                </div>

                {orgs.length > 0 && (
                  <div className="sky-menu-org">
                    <label htmlFor="sky-org-select">Đơn vị / Tổ chức</label>
                    <select
                      id="sky-org-select"
                      value={user?.orgApiKey || ''}
                      onChange={(e) => onSwitchOrg(e.target.value)}
                    >
                      {orgs.map((o) => (
                        <option key={o.id} value={o.apiKey}>
                          {o.name}
                        </option>
                      ))}
                    </select>
                  </div>
                )}

                <div className="sky-menu-divider" />

                <button
                  type="button"
                  className="sky-menu-item"
                  onClick={() => {
                    setUserMenuOpen(false)
                    setSessionModalOpen(true)
                  }}
                >
                  <span className="sky-menu-item-left">
                    <UserCircle2 size={15} strokeWidth={1.9} />
                    <span>Tài khoản MiniSSO</span>
                  </span>
                </button>

                <Link
                  to="/portal"
                  className="sky-menu-item"
                  onClick={() => setUserMenuOpen(false)}
                >
                  <span className="sky-menu-item-left">
                    <ShieldCheck size={15} strokeWidth={1.9} />
                    <span>Cổng Hỗ trợ Khách hàng</span>
                  </span>
                </Link>

                <div className="sky-menu-divider" />

                <button
                  type="button"
                  className="sky-menu-item danger"
                  onClick={() => {
                    setUserMenuOpen(false)
                    onLogout()
                  }}
                >
                  <span className="sky-menu-item-left">
                    <LogOut size={15} strokeWidth={1.9} />
                    <span>{t('common.logout', 'Đăng xuất')}</span>
                  </span>
                </button>
              </div>
            )}
          </div>
        </div>
      </header>

      {/* ── ROW 2: 48px Pure-White Page Title & Single Primary CTA Bar (ẩn trên màn hình chi tiết toàn trang có Breadcrumb riêng) ── */}
      {!isDetailRoute && (
      <div className="sky-subbar">
        <h1 className="sky-page-title">{pageTitle}</h1>

        <div className="sky-subbar-actions">
          {excelFn && (
            <button
              type="button"
              className="sky-subtle-btn"
              disabled={exportBusy === 'excel'}
              onClick={() => runPageExport('excel')}
              title="Xuất Excel (.xlsx)"
            >
              <FileSpreadsheet size={15} strokeWidth={1.9} aria-hidden="true" />
              <span className="sky-btn-lbl">
                {exportBusy === 'excel' ? 'Đang xuất...' : 'Xuất Excel'}
              </span>
            </button>
          )}
          {pdfFn && (
            <button
              type="button"
              className="sky-subtle-btn"
              disabled={exportBusy === 'pdf'}
              onClick={() => runPageExport('pdf')}
              title="In / Tải PDF"
            >
              <FileText size={15} strokeWidth={1.9} aria-hidden="true" />
              <span className="sky-btn-lbl">
                {exportBusy === 'pdf' ? 'Đang in...' : 'In PDF'}
              </span>
            </button>
          )}

          {primaryAction && (
            <button
              type="button"
              className="sky-primary-cta"
              onClick={primaryAction.onClick}
            >
              <Plus size={15} strokeWidth={2.2} aria-hidden="true" />
              <span>{primaryAction.label}</span>
            </button>
          )}

          <div style={{ position: 'relative' }} ref={row2MoreRef}>
            <button
              type="button"
              className="sky-more-action-btn"
              aria-label="Thao tác mở rộng"
              aria-expanded={row2MoreOpen}
              onClick={() => setRow2MoreOpen((v) => !v)}
            >
              <MoreHorizontal size={16} strokeWidth={2} />
            </button>
            {row2MoreOpen && (
              <div className="sky-menu-pop" role="menu">
                {excelFn && (
                  <button
                    type="button"
                    className="sky-menu-item"
                    onClick={() => runPageExport('excel')}
                  >
                    <span className="sky-menu-item-left">
                      <FileSpreadsheet size={15} strokeWidth={1.9} />
                      <span>Xuất Excel (.xlsx)</span>
                    </span>
                  </button>
                )}
                {pdfFn && (
                  <button
                    type="button"
                    className="sky-menu-item"
                    onClick={() => runPageExport('pdf')}
                  >
                    <span className="sky-menu-item-left">
                      <FileText size={15} strokeWidth={1.9} />
                      <span>In / Tải PDF (.pdf)</span>
                    </span>
                  </button>
                )}
                {csvFn && (
                  <button
                    type="button"
                    className="sky-menu-item"
                    onClick={() => runPageExport('csv')}
                  >
                    <span className="sky-menu-item-left">
                      <Download size={15} strokeWidth={1.9} />
                      <span>Xuất CSV</span>
                    </span>
                  </button>
                )}
                {(excelFn || pdfFn || csvFn) && <div className="sky-menu-divider" />}
                <button
                  type="button"
                  className="sky-menu-item"
                  onClick={() => {
                    setRow2MoreOpen(false)
                    nav('/meeting')
                  }}
                >
                  <span className="sky-menu-item-left">
                    <Video size={15} strokeWidth={1.9} />
                    <span>Phòng họp Video &amp; Chat</span>
                  </span>
                </button>
                <button
                  type="button"
                  className="sky-menu-item"
                  onClick={() => {
                    setRow2MoreOpen(false)
                    setCmdOpen(true)
                  }}
                >
                  <span className="sky-menu-item-left">
                    <Search size={15} strokeWidth={1.9} />
                    <span>Tìm nhanh phân hệ (Ctrl+K)</span>
                  </span>
                </button>
              </div>
            )}
          </div>
        </div>
      </div>
      )}

      {exportErr && (
        <div style={{ padding: '8px 18px 0', background: '#ffffff' }}>
          <div className="flash err" role="alert" style={{ marginBottom: 0 }}>
            <span>{exportErr}</span>
            <button
              type="button"
              className="btn xs gray"
              aria-label="Đóng thông báo lỗi"
              onClick={() => setExportErr('')}
            >
              <X size={14} strokeWidth={2} />
            </button>
          </div>
        </div>
      )}

      {/* ── MAIN WORKSPACE ── */}
      <div className="sky-main">
        <main className={`content-body ${isWorkspaceRoute ? 'is-workspace' : ''}`}>
          <Outlet />
        </main>
      </div>

      {/* ── MOBILE NAVIGATION DRAWER (<= 1024px) ── */}
      {mobileNavOpen && (
        <>
          <div
            className="sky-mobile-drawer-backdrop"
            aria-hidden="true"
            onClick={() => setMobileNavOpen(false)}
          />
          <aside className="sky-mobile-drawer" aria-label="Menu di động">
            <div className="sky-mobile-drawer-head">
              <span className="sky-brand">
                <span className="sky-brand-mark" aria-hidden="true">
                  <Headphones size={16} strokeWidth={2.1} />
                </span>
                <span className="sky-brand-name">VinaCore CSKH</span>
              </span>
              <button
                type="button"
                className="sky-icon-btn"
                aria-label="Đóng menu"
                onClick={() => setMobileNavOpen(false)}
              >
                <X size={18} strokeWidth={2} />
              </button>
            </div>
            <nav className="sky-mobile-drawer-nav">
              {PRIMARY_NAV.map((item) => {
                const IconComp = item.icon
                return (
                  <NavLink
                    key={item.to}
                    to={item.to}
                    end={item.end}
                    className={({ isActive }) => `sky-mobile-link ${isActive ? 'active' : ''}`}
                    onClick={() => setMobileNavOpen(false)}
                  >
                    <IconComp size={16} strokeWidth={1.9} />
                    <span>{item.label}</span>
                  </NavLink>
                )
              })}
              <NavLink
                to="/meeting"
                className={({ isActive }) => `sky-mobile-link ${isActive ? 'active' : ''}`}
                onClick={() => setMobileNavOpen(false)}
              >
                <Video size={16} strokeWidth={1.9} />
                <span>Phòng họp Video &amp; Chat</span>
              </NavLink>
              <button
                type="button"
                className="sky-mobile-link"
                style={{ border: 'none', background: 'transparent', width: '100%', cursor: 'pointer', fontFamily: 'inherit' }}
                onClick={() => {
                  setMobileNavOpen(false)
                  setCmdOpen(true)
                }}
              >
                <Layers size={16} strokeWidth={1.9} />
                <span>Danh mục dùng chung ({CATALOG_REGISTRY.length})</span>
              </button>
            </nav>
            <div className="sky-mobile-drawer-foot">
              {orgs.length > 0 && (
                <select
                  aria-label="Chọn tổ chức"
                  value={user?.orgApiKey || ''}
                  onChange={(e) => onSwitchOrg(e.target.value)}
                >
                  {orgs.map((o) => (
                    <option key={o.id} value={o.apiKey}>
                      {o.name}
                    </option>
                  ))}
                </select>
              )}
              <button
                type="button"
                className="btn danger sm"
                style={{ width: '100%' }}
                onClick={() => {
                  setMobileNavOpen(false)
                  onLogout()
                }}
              >
                <LogOut size={15} /> {t('common.logout', 'Đăng xuất')}
              </button>
            </div>
          </aside>
        </>
      )}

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
          onMouseDown={(e) => {
            downOnSessionBackdrop.current = e.target === e.currentTarget
          }}
          onClick={(e) => {
            if (downOnSessionBackdrop.current && e.target === e.currentTarget) setSessionModalOpen(false)
            downOnSessionBackdrop.current = false
          }}
        >
          <div className="vc-modal" onClick={(e) => e.stopPropagation()}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 10 }}>
              <h3 style={{ margin: 0, fontSize: 16, color: '#111827' }}>
                Phiên làm việc &amp; Tài khoản MiniSSO
              </h3>
              <button type="button" className="btn xs ghost" onClick={() => setSessionModalOpen(false)}>
                Đóng
              </button>
            </div>
            <div className="dl" style={{ marginBottom: 12 }}>
              <div className="dl-item">
                <span className="k">Người dùng</span>
                <span className="v">{displayName}</span>
              </div>
              <div className="dl-item">
                <span className="k">Email</span>
                <span className="v mono">{user?.email || user?.userCode || '—'}</span>
              </div>
              <div className="dl-item">
                <span className="k">Tổ chức / Đơn vị</span>
                <span className="v">
                  <b>{tenantLabel}</b>
                </span>
              </div>
              <div className="dl-item">
                <span className="k">Vai trò</span>
                <span className="v">{user?.role || (user?.roles || []).join(', ') || 'Agent'}</span>
              </div>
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
                <button type="button" className="btn ghost sm" onClick={() => setSessionModalOpen(false)}>
                  Đóng
                </button>
                <button
                  type="button"
                  className="btn danger sm"
                  onClick={() => {
                    setSessionModalOpen(false)
                    onLogout()
                  }}
                >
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
        auth.orgs(),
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
          isSso: true,
        })
      } else if (me?.authenticated && (import.meta.env.DEV || import.meta.env.VITE_ALLOW_LOCAL_LOGIN === 'true')) {
        setUser({ ...me, tenant: me.orgName || '—', isSso: false })
      } else if (me?.authenticated) {
        // Hỗ trợ phiên cookie cskh_user hợp lệ khi chạy cục bộ (như khi test trên 127.0.0.1)
        const host = window.location.hostname
        if (host === '127.0.0.1' || host === 'localhost') {
          setUser({ ...me, tenant: me.orgName || '—', isSso: false })
        } else {
          setUser(null)
        }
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

  const ssoRetrying = Boolean(
    ssoError &&
      (() => {
        try {
          return sessionStorage.getItem('vc_sso_retried') !== '1'
        } catch {
          return false
        }
      })()
  )

  useEffect(() => {
    if (user) {
      try { sessionStorage.removeItem('vc_sso_retried') } catch {}
      return
    }
    if (isPublicRoute || checking) return
    if (!ssoError) {
      startSsoLogin()
      return
    }
    try {
      if (sessionStorage.getItem('vc_sso_retried') !== '1') {
        const t = setTimeout(() => {
          try { sessionStorage.setItem('vc_sso_retried', '1') } catch {}
          startSsoLogin()
        }, 1200)
        return () => clearTimeout(t)
      }
    } catch {}
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [isPublicRoute, checking, user, ssoError])

  const handleLogout = async () => {
    const results = await Promise.allSettled([auth.ssoLogout(), auth.logout()])
    const logoutUrl = results.map((r) => (r.status === 'fulfilled' ? r.value?.ssoLogoutUrl : null)).find(Boolean)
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

  if (checking || (!user && (!ssoError || ssoRetrying))) {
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
          <button type="button" className="btn" onClick={startSsoLogin}>
            Đăng nhập qua MiniSSO
          </button>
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
          <Route path="/etickets/new" element={<EticketDetailPage currentUser={user} mode="create" />} />
          <Route path="/etickets/:ticketId" element={<EticketDetailPage currentUser={user} mode="detail" />} />
          <Route path="/customers" element={<CustomersPage />} />
          <Route path="/customers/new" element={<CustomerDetailPage mode="create" />} />
          <Route path="/customers/:code" element={<CustomerDetailPage mode="detail" />} />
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
