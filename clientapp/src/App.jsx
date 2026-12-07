/**
 * App.jsx — Khung ứng dụng chính VinaCore CSKH 360° theo kiến trúc điều hướng 2 tầng.
 * - Tầng 1: Solid Brand Top Navbar (56px) gồm 5 phân hệ chính + Ctrl+K + Cổng Khách hàng.
 * - Tầng 2: Clean Light White Collapsible Left Sub-Sidebar (236px) chỉ hiển thị sub-item của tab đang chọn.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { NavLink, Outlet, Route, Routes, useLocation, useNavigate } from 'react-router-dom'
import { api, auth } from './api'
import { CATALOG_REGISTRY } from './data/catalogRegistry'
import { REPORTS_CATALOG } from './data/reportsCatalog'
import { CommandPalette, Icon } from './components/EnterprisePrimitives'
import LoginPage from './pages/LoginPage'
import DashboardPage from './pages/DashboardPage'
import EticketsPage from './pages/EticketsPage'
import CustomersPage from './pages/CustomersPage'
import CampaignsSurveysPage from './pages/CampaignsSurveysPage'
import CallsConversationsPage from './pages/CallsConversationsPage'
import MeetingRoomPage from './pages/MeetingRoomPage'
import KbCenterPage from './pages/KbCenterPage'
import ReportsHubPage from './pages/ReportsHubPage'
import GenericModulePage from './pages/GenericModulePage'

const TOP_TABS = [
  {
    key: 'overview',
    label: 'Tổng quan',
    icon: 'dashboard',
    defaultPath: '/',
    coreItems: [
      { to: '/', label: 'Tổng quan CSKH', icon: 'dashboard', end: true },
      { to: '/etickets', label: 'Phiếu hỗ trợ (eTicket)', icon: 'ticket' },
      { to: '/customers', label: 'Khách hàng 360°', icon: 'users' },
      { to: '/calls', label: 'Tổng đài & CTI Auto-Ticket', icon: 'headset' },
      { to: '/meeting', label: 'Phòng họp Video & Chat', icon: 'phone' },
      { to: '/reports', label: 'Trung tâm Báo cáo', icon: 'chart', count: REPORTS_CATALOG.length + 1 },
    ],
    catalogGroups: []
  },
  {
    key: 'tickets',
    label: 'Ticket & CSKH',
    icon: 'ticket',
    defaultPath: '/etickets',
    coreItems: [
      { to: '/etickets', label: 'Phiếu hỗ trợ eTicket', icon: 'ticket', end: true },
      { to: '/etickets?tab=legacy', label: 'Phiếu hỗ trợ nhanh', icon: 'order' },
      { to: '/customers', label: 'Khách hàng 360°', icon: 'users' },
    ],
    catalogGroups: [
      '2. eTicket, SLA & Quy trình',
      '3. Khách hàng & Liên hệ',
      '7. Sản phẩm, Xe & Dịch vụ (RO)'
    ]
  },
  {
    key: 'calls',
    label: 'Tổng đài & Video',
    icon: 'headset',
    defaultPath: '/calls',
    coreItems: [
      { to: '/calls', label: 'Tổng đài & CTI Screen-pop', icon: 'headset', end: true },
      { to: '/calls?tab=conversations', label: 'Hội thoại đa kênh', icon: 'users' },
      { to: '/calls?tab=works', label: 'Công việc & SLA', icon: 'wrench' },
      { to: '/meeting', label: 'Phòng họp Video & Chat', icon: 'phone' },
      { href: '/Call/WebRtc', label: 'Phòng Tư vấn Âm thanh', icon: 'phone', external: true },
    ],
    catalogGroups: [
      '5. Tổng đài, Cuộc gọi & Âm thanh'
    ]
  },
  {
    key: 'campaigns',
    label: 'Chiến dịch & KB',
    icon: 'megaphone',
    defaultPath: '/campaigns',
    coreItems: [
      { to: '/campaigns', label: 'Chiến dịch & Khảo sát', icon: 'megaphone' },
      { to: '/kb', label: 'Kho tri thức CSKH', icon: 'book' },
    ],
    catalogGroups: [
      '4. Chiến dịch, Khảo sát & OmniChannel',
      '6. Tri thức (KB) & Tin tức'
    ]
  },
  {
    key: 'catalogs',
    label: 'Danh mục & Báo cáo',
    icon: 'layers',
    defaultPath: '/reports',
    coreItems: [
      { to: '/reports', label: 'Trung tâm Báo cáo KPI / SLA', icon: 'chart', count: REPORTS_CATALOG.length + 1 },
    ],
    catalogGroups: [
      '8. Màn hình động & Cấu hình cột',
      '9. Hệ thống, Phân quyền & Inos',
      '10. Hóa đơn, Thuế & Thanh toán',
      '11. Webhook, Sequence & Tích hợp',
      '12. Danh mục Chung (Mst*)'
    ]
  }
]

function resolveGroupIcon(groupName = '') {
  const g = groupName.toLowerCase()
  if (g.includes('eticket') || g.includes('sla') || g.includes('quy trình')) return 'ticket'
  if (g.includes('khách hàng') || g.includes('liên hệ')) return 'users'
  if (g.includes('chiến dịch') || g.includes('khảo sát') || g.includes('omni')) return 'megaphone'
  if (g.includes('tổng đài') || g.includes('cuộc gọi') || g.includes('hội thoại')) return 'headset'
  if (g.includes('tri thức') || g.includes('kb')) return 'book'
  if (g.includes('báo cáo') || g.includes('rpt')) return 'chart'
  if (g.includes('phân quyền') || g.includes('bảo mật') || g.includes('hệ thống')) return 'shield'
  if (g.includes('sản phẩm') || g.includes('hóa đơn') || g.includes('tài chính')) return 'finance'
  return 'layers'
}

/** Xác định Top Tab đang active dựa theo route hiện tại */
function inferTabFromRoute(pathname) {
  if (pathname === '/' || pathname === '') return 'overview'
  if (pathname.startsWith('/etickets') || pathname.startsWith('/customers')) return 'tickets'
  if (pathname.startsWith('/calls') || pathname.startsWith('/meeting')) return 'calls'
  if (pathname.startsWith('/campaigns') || pathname.startsWith('/kb')) return 'campaigns'
  if (pathname.startsWith('/reports')) return 'catalogs'
  if (pathname.startsWith('/catalog/')) {
    const id = pathname.replace('/catalog/', '')
    const mod = CATALOG_REGISTRY.find(m => m.id === id)
    if (mod) {
      const owner = TOP_TABS.find(t => t.catalogGroups.includes(mod.group))
      if (owner) return owner.key
    }
    return 'catalogs'
  }
  return 'overview'
}

/**
 * Khung giao diện 2 tầng: Brand Topbar + White Collapsible Sub-Sidebar + Workspace.
 */
function Shell({ user, orgs, onSwitchOrg, onLogout }) {
  const loc = useLocation()
  const nav = useNavigate()
  const [activeTabKey, setActiveTabKey] = useState(() => inferTabFromRoute(loc.pathname))
  const [sidebarCollapsed, setSidebarCollapsed] = useState(false)
  const [navQuery, setNavQuery] = useState('')
  const [cmdOpen, setCmdOpen] = useState(false)

  useEffect(() => {
    setActiveTabKey(inferTabFromRoute(loc.pathname))
  }, [loc.pathname])

  const catalogByGroup = useMemo(() => {
    const map = new Map()
    for (const m of CATALOG_REGISTRY) {
      if (!map.has(m.group)) map.set(m.group, [])
      map.get(m.group).push(m)
    }
    return map
  }, [])

  const activeTab = TOP_TABS.find(t => t.key === activeTabKey) || TOP_TABS[0]

  const subGroups = useMemo(() => {
    const groups = [{ key: 'core', title: activeTab.label, items: activeTab.coreItems }]
    for (const gName of activeTab.catalogGroups) {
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
  }, [activeTab, catalogByGroup])

  const commandItems = useMemo(() => {
    const core = [
      { label: 'Tổng quan CSKH', group: 'Tổng quan', path: '/', code: '/' },
      { label: 'Phiếu hỗ trợ (eTicket)', group: 'Ticket & CSKH', path: '/etickets', code: '/etickets' },
      { label: 'Khách hàng 360°', group: 'Ticket & CSKH', path: '/customers', code: '/customers' },
      { label: 'Tổng đài & CTI Screen-pop', group: 'Tổng đài & Video', path: '/calls', code: '/calls' },
      { label: 'Phòng họp Video WebRTC & Chat Realtime', group: 'Tổng đài & Video', path: '/meeting', code: '/meeting' },
      { label: 'Chiến dịch & Khảo sát', group: 'Chiến dịch & KB', path: '/campaigns', code: '/campaigns' },
      { label: 'Kho tri thức CSKH', group: 'Chiến dịch & KB', path: '/kb', code: '/kb' },
      { label: 'Trung tâm Báo cáo KPI / SLA', group: 'Danh mục & Báo cáo', path: '/reports', code: 'KPI_SLA' },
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
      } else if (e.key === 'Escape' && cmdOpen) {
        setCmdOpen(false)
      }
    }
    window.addEventListener('keydown', onKeyDown)
    return () => window.removeEventListener('keydown', onKeyDown)
  }, [cmdOpen])

  const breadcrumb = useMemo(() => {
    const p = loc.pathname
    if (p === '/' || p === '') return { section: 'Tổng quan', title: 'Tổng quan CSKH' }
    if (p.startsWith('/etickets')) return { section: 'Ticket & CSKH', title: 'Phiếu hỗ trợ (eTicket)' }
    if (p.startsWith('/customers')) return { section: 'Ticket & CSKH', title: 'Khách hàng 360°' }
    if (p.startsWith('/calls')) return { section: 'Tổng đài & Video', title: 'Tổng đài, CTI & Hội thoại' }
    if (p.startsWith('/meeting')) return { section: 'Tổng đài & Video', title: 'Phòng họp Video & Chat Realtime' }
    if (p.startsWith('/campaigns')) return { section: 'Chiến dịch & KB', title: 'Chiến dịch & Khảo sát' }
    if (p.startsWith('/kb')) return { section: 'Chiến dịch & KB', title: 'Kho tri thức CSKH' }
    if (p.startsWith('/reports')) {
      const sp = new URLSearchParams(loc.search)
      const rptId = sp.get('id')
      const rpt = rptId ? REPORTS_CATALOG.find(r => r.id === rptId) : null
      return { section: 'Danh mục & Báo cáo', title: rpt ? rpt.title : 'Trung tâm Báo cáo KPI / SLA' }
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

  const handleSelectTopTab = (tab) => {
    setActiveTabKey(tab.key)
    setNavQuery('')
    nav(tab.defaultPath)
  }

  return (
    <div className="ecore-shell">
      {/* Tầng 1: Solid Brand Top Navbar (56px) */}
      <header className="ecore-topbar">
        <a
          href="#/"
          className="ecore-brand"
          onClick={(e) => { e.preventDefault(); handleSelectTopTab(TOP_TABS[0]) }}
        >
          <div className="ecore-brand-mark">
            <Icon name="headset" size={18} />
          </div>
          <div>
            <div className="ecore-brand-name">VinaCore CSKH</div>
            <div className="ecore-brand-sub">Contact Center 360°</div>
          </div>
        </a>

        <nav className="ecore-top-tabs" aria-label="Phân hệ chính">
          {TOP_TABS.map(t => (
            <button
              key={t.key}
              type="button"
              data-top-tab={t.key}
              className={`ecore-top-tab ${activeTabKey === t.key ? 'active' : ''}`}
              onClick={() => handleSelectTopTab(t)}
            >
              <Icon name={t.icon} size={15} />
              <span>{t.label}</span>
            </button>
          ))}
        </nav>

        <div className="ecore-top-right">
          <button
            type="button"
            className="ecore-top-btn"
            onClick={() => setCmdOpen(true)}
            title="Mở tìm nhanh phân hệ & báo cáo (Ctrl+K)"
          >
            <Icon name="search" size={14} />
            <span>Tìm nhanh</span>
            <span className="ecore-kbd">Ctrl+K</span>
          </button>

          <a className="ecore-top-btn" href="/Portal" target="_blank" rel="noreferrer" title="Cổng Khách hàng nội bộ">
            Cổng Khách hàng
          </a>
          <a
            className="ecore-top-btn"
            href="https://minisso.onrender.com/customer"
            target="_blank"
            rel="noreferrer"
            title="Cổng Khách hàng VinaCore"
          >
            Customer SSO ↗
          </a>

          {orgs.length > 0 && (
            <select
              className="ecore-top-select"
              value={user?.orgApiKey || ''}
              onChange={e => onSwitchOrg(e.target.value)}
              title="Chuyển Đơn vị / Tổ chức"
            >
              {orgs.map(o => <option key={o.id} value={o.apiKey}>{o.name}</option>)}
            </select>
          )}

          <span className="ecore-top-btn" style={{ cursor: 'default' }} title={user?.email}>
            <Icon name="users" size={13} />
            <span>{user?.userName || user?.email}</span>
          </span>
        </div>
      </header>

      <div className="ecore-body">
        {/* Tầng 2: Clean Light White Collapsible Left Sub-Sidebar */}
        <aside className={`ecore-sidebar ${sidebarCollapsed ? 'collapsed' : ''}`} aria-label="Menu phân hệ đang chọn">
          <div className="ecore-sidebar-head">
            <span className="ecore-sidebar-title">{activeTab.label}</span>
            <button
              type="button"
              className="ecore-collapse-btn"
              onClick={() => setSidebarCollapsed(c => !c)}
              title={sidebarCollapsed ? 'Mở rộng menu trái' : 'Thu gọn menu trái'}
              aria-label="Thu gọn hoặc mở rộng menu trái"
            >
              {sidebarCollapsed ? '›' : '‹'}
            </button>
          </div>

          <div className="ecore-sidebar-search">
            <input
              placeholder={`Lọc trong ${activeTab.label}...`}
              value={navQuery}
              onChange={e => setNavQuery(e.target.value)}
            />
          </div>

          <nav className="ecore-subnav">
            {subGroups.map(g => {
              const visible = filterItems(g.items)
              if (visible.length === 0) return null
              return (
                <div key={g.key}>
                  {g.key !== 'core' && (
                    <div className="ecore-subgroup-label" title={g.title}>{g.title}</div>
                  )}
                  {visible.map(it => it.external ? (
                    <a
                      key={it.href}
                      href={it.href}
                      target="_blank"
                      rel="noreferrer"
                      className="ecore-sublink"
                      title={it.label}
                    >
                      <span className="ecore-sublink-inner">
                        <Icon name={it.icon || 'layers'} size={15} />
                        <span className="ecore-sublink-text">{it.label}</span>
                      </span>
                      <span className="ecore-sub-badge">↗</span>
                    </a>
                  ) : (
                    <NavLink
                      key={it.to}
                      to={it.to}
                      end={it.end}
                      title={it.label}
                      className={({ isActive }) => {
                        // Phân biệt /etickets vs /etickets?tab=legacy và /calls vs /calls?tab=...
                        if (it.to.includes('?')) {
                          const activeQuery = (loc.pathname + loc.search) === it.to
                          return `ecore-sublink ${activeQuery ? 'active' : ''}`
                        }
                        if (it.to === '/etickets' && loc.search.includes('tab=legacy')) {
                          return 'ecore-sublink'
                        }
                        if (it.to === '/calls' && (loc.search.includes('tab=conversations') || loc.search.includes('tab=works'))) {
                          return 'ecore-sublink'
                        }
                        return `ecore-sublink ${isActive ? 'active' : ''}`
                      }}
                    >
                      <span className="ecore-sublink-inner">
                        <Icon name={it.icon || 'layers'} size={15} />
                        <span className="ecore-sublink-text">{it.label}</span>
                      </span>
                      {it.count !== undefined && <span className="ecore-sub-badge">{it.count}</span>}
                    </NavLink>
                  ))}
                </div>
              )
            })}
          </nav>

          <div className="ecore-sidebar-foot">
            <a href="/Portal" target="_blank" rel="noreferrer">Cổng Hỗ trợ</a>
            <button type="button" onClick={onLogout}>Đăng xuất</button>
          </div>
        </aside>

        {/* Workspace */}
        <div className="ecore-main">
          <div className="ecore-subbar">
            <div className="breadcrumb" aria-label="Đường dẫn trang hiện tại">
              <span>VinaCore CSKH</span>
              <span>/</span>
              <span>{breadcrumb.section}</span>
              <span>/</span>
              <strong>{breadcrumb.title}</strong>
            </div>
            <div className="row">
              <button type="button" className="btn ghost sm" onClick={() => api.exportCskhXlsx().catch(e => alert(e.message))}>
                Xuất Excel (.xlsx)
              </button>
              <button type="button" className="btn ghost sm" onClick={() => api.exportCskhPdf().catch(e => alert(e.message))}>
                In / Tải PDF
              </button>
              <button type="button" className="btn ghost sm" onClick={() => nav('/meeting')}>
                <Icon name="phone" size={14} /> Phòng họp Video
              </button>
              <button type="button" className="btn ghost sm" onClick={() => nav('/customers')}>
                + Khách hàng
              </button>
              <button type="button" className="btn sm" onClick={() => nav('/etickets')}>
                + Phiếu hỗ trợ
              </button>
            </div>
          </div>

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
    </div>
  )
}

/**
 * Thành phần gốc điều phối phiên đăng nhập và định tuyến toàn bộ hệ thống CSKH.
 */
export default function App() {
  const [checking, setChecking] = useState(true)
  const [user, setUser] = useState(null)
  const [orgs, setOrgs] = useState([])

  const loadSession = async () => {
    try {
      const [me, orgRes] = await Promise.all([auth.me(), auth.orgs()])
      setOrgs(orgRes?.items || [])
      if (me?.authenticated) setUser(me)
      else setUser(null)
    } catch {
      setUser(null)
    } finally {
      setChecking(false)
    }
  }

  useEffect(() => { loadSession() }, [])

  const handleLogout = async () => {
    await auth.logout().catch(() => {})
    setUser(null)
  }

  const handleSwitchOrg = async (apiKey) => {
    if (!apiKey) return
    await auth.switchOrg(apiKey)
    window.location.reload()
  }

  if (checking) {
    return <div className="center muted" style={{ padding: 48 }}>Đang khởi tạo không gian làm việc VinaCore CSKH 360°...</div>
  }

  if (!user) {
    return <LoginPage onSuccess={(u) => { setUser(u); auth.orgs().then(r => setOrgs(r?.items || [])).catch(() => {}) }} />
  }

  return (
    <Routes>
      <Route element={<Shell user={user} orgs={orgs} onSwitchOrg={handleSwitchOrg} onLogout={handleLogout} />}>
        <Route path="/" element={<DashboardPage />} />
        <Route path="/etickets" element={<EticketsPage currentUser={user} />} />
        <Route path="/customers" element={<CustomersPage />} />
        <Route path="/campaigns" element={<CampaignsSurveysPage />} />
        <Route path="/calls" element={<CallsConversationsPage />} />
        <Route path="/meeting" element={<MeetingRoomPage currentUser={user} />} />
        <Route path="/kb" element={<KbCenterPage />} />
        <Route path="/reports" element={<ReportsHubPage />} />
        <Route path="/catalog/:moduleId" element={<GenericModulePage />} />
        <Route path="*" element={<DashboardPage />} />
      </Route>
    </Routes>
  )
}
