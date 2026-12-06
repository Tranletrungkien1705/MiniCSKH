/**
 * App.jsx — Khung ứng dụng chính SkyCS Contact Center 360°.
 * Cung cấp điều hướng đa phân hệ (210+ danh mục & 35+ báo cáo), Topbar cố định với Breadcrumb trực tiếp,
 * hộp tìm nhanh toàn cục Ctrl+K (CommandPalette) và quản lý phiên đăng nhập đa tổ chức.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { NavLink, Outlet, Route, Routes, useLocation, useNavigate } from 'react-router-dom'
import { auth } from './api'
import { CATALOG_REGISTRY } from './data/catalogRegistry'
import { REPORTS_CATALOG } from './data/reportsCatalog'
import { CommandPalette, Icon } from './components/EnterprisePrimitives'
import LoginPage from './pages/LoginPage'
import DashboardPage from './pages/DashboardPage'
import EticketsPage from './pages/EticketsPage'
import CustomersPage from './pages/CustomersPage'
import CampaignsSurveysPage from './pages/CampaignsSurveysPage'
import CallsConversationsPage from './pages/CallsConversationsPage'
import KbCenterPage from './pages/KbCenterPage'
import ReportsHubPage from './pages/ReportsHubPage'
import GenericModulePage from './pages/GenericModulePage'

const CORE_GROUPS = [
  {
    key: 'core',
    title: '1. Nghiệp vụ Cốt lõi CSKH',
    items: [
      { to: '/', label: 'Tổng quan CSKH', icon: 'dashboard', end: true },
      { to: '/etickets', label: 'Phiếu hỗ trợ (eTicket)', icon: 'ticket' },
      { to: '/customers', label: 'Khách hàng 360°', icon: 'users' },
      { to: '/campaigns', label: 'Chiến dịch & Khảo sát', icon: 'megaphone' },
      { to: '/calls', label: 'Tổng đài & Hội thoại', icon: 'headset' },
      { to: '/kb', label: 'Kho tri thức', icon: 'book' },
      { to: '/reports', label: 'Trung tâm Báo cáo', icon: 'chart', count: REPORTS_CATALOG.length + 1 },
    ]
  }
]

/** Ánh xạ tên nhóm danh mục sang tên Icon SVG phù hợp */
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

/**
 * Khung giao diện điều hướng chính (Sidebar + Sticky Topbar + Breadcrumb + Command Palette).
 * @param {{ user: object, orgs: Array, onSwitchOrg: Function, onLogout: Function }} props
 */
function Shell({ user, orgs, onSwitchOrg, onLogout }) {
  const [navQuery, setNavQuery] = useState('')
  const [cmdOpen, setCmdOpen] = useState(false)
  const [openGroups, setOpenGroups] = useState({
    core: true,
    '2. eTicket, SLA & Quy trình': true,
    '3. Khách hàng & Liên hệ': false,
    '12. Danh mục Chung (Mst*)': false
  })
  const loc = useLocation()
  const nav = useNavigate()

  const dynamicGroups = useMemo(() => {
    const map = new Map()
    for (const m of CATALOG_REGISTRY) {
      if (!map.has(m.group)) map.set(m.group, [])
      map.get(m.group).push(m)
    }
    return Array.from(map.entries())
      .sort((a, b) => a[0].localeCompare(b[0], 'vi'))
      .map(([title, items]) => {
        const icon = resolveGroupIcon(title)
        return {
          key: title,
          title,
          items: items.map(m => ({ to: `/catalog/${m.id}`, label: m.title, sub: m.code, icon }))
        }
      })
  }, [])

  // Danh sách toàn bộ phân hệ & báo cáo phục vụ tìm nhanh toàn cục Ctrl+K
  const commandItems = useMemo(() => {
    const core = CORE_GROUPS[0].items.map(it => ({
      label: it.label,
      group: 'Nghiệp vụ Cốt lõi',
      path: it.to,
      code: it.to
    }))
    const mods = CATALOG_REGISTRY.map(m => ({
      label: m.title,
      group: m.group,
      path: `/catalog/${m.id}`,
      code: m.code
    }))
    const rpts = [
      { label: 'Báo cáo Tổng hợp KPI / SLA CSKH', group: 'Trung tâm Báo cáo', path: '/reports?id=kpi-sla', code: 'KPI_SLA' },
      ...REPORTS_CATALOG.map(r => ({
        label: r.title,
        group: 'Trung tâm Báo cáo',
        path: `/reports?id=${r.id}`,
        code: r.code
      }))
    ]
    return [...core, ...rpts, ...mods]
  }, [])

  // Phím tắt Ctrl+K / Cmd+K mở Command Palette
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

  // Tính Breadcrumb thương mại theo tuyến hiện tại
  const breadcrumb = useMemo(() => {
    const p = loc.pathname
    if (p === '/' || p === '') return { section: 'Điều hành', title: 'Tổng quan CSKH' }
    if (p.startsWith('/etickets')) return { section: 'Dịch vụ Khách hàng', title: 'Phiếu hỗ trợ (eTicket)' }
    if (p.startsWith('/customers')) return { section: 'Dịch vụ Khách hàng', title: 'Khách hàng 360°' }
    if (p.startsWith('/campaigns')) return { section: 'Tương tác Đa kênh', title: 'Chiến dịch & Khảo sát' }
    if (p.startsWith('/calls')) return { section: 'Tương tác Đa kênh', title: 'Tổng đài & Hội thoại' }
    if (p.startsWith('/kb')) return { section: 'Tri thức', title: 'Kho tri thức CSKH' }
    if (p.startsWith('/reports')) {
      const sp = new URLSearchParams(loc.search)
      const rptId = sp.get('id')
      const rpt = rptId ? REPORTS_CATALOG.find(r => r.id === rptId) : null
      return { section: 'Phân tích & Báo cáo', title: rpt ? rpt.title : 'Trung tâm Báo cáo KPI / SLA' }
    }
    if (p.startsWith('/catalog/')) {
      const id = p.replace('/catalog/', '')
      const mod = CATALOG_REGISTRY.find(m => m.id === id)
      if (mod) return { section: mod.group, title: mod.title }
    }
    return { section: 'SkyCS 360°', title: 'Phân hệ Nghiệp vụ' }
  }, [loc.pathname, loc.search])

  const q = navQuery.trim().toLowerCase()
  const filterItems = (items) => {
    if (!q) return items
    return items.filter(it =>
      it.label.toLowerCase().includes(q) ||
      (it.sub || '').toLowerCase().includes(q) ||
      it.to.toLowerCase().includes(q)
    )
  }

  const toggleGroup = (k) => setOpenGroups(p => ({ ...p, [k]: !p[k] }))

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="sidebar-brand">
          <div className="brand-mark">
            <Icon name="headset" size={18} />
          </div>
          <div className="brand-info">
            <div className="brand-title">SkyCS Contact Center 360°</div>
            <div className="brand-sub">Trung tâm CSKH Đa kênh</div>
          </div>
        </div>
        <div className="sidebar-search">
          <input
            placeholder="Lọc phân hệ nhanh..."
            value={navQuery}
            onChange={e => setNavQuery(e.target.value)}
          />
        </div>
        <nav className="sidebar-nav">
          {[...CORE_GROUPS, ...dynamicGroups].map(g => {
            const visible = filterItems(g.items)
            if (visible.length === 0) return null
            const isOpen = q ? true : Boolean(openGroups[g.key])
            return (
              <div key={g.key} className="nav-group">
                <button type="button" className="nav-group-btn" onClick={() => toggleGroup(g.key)}>
                  <span>{g.title}</span>
                  <span>{isOpen ? '▾' : '▸'} {visible.length}</span>
                </button>
                {isOpen && visible.map(it => (
                  <NavLink key={it.to} to={it.to} end={it.end} className={({ isActive }) => `nav-link ${isActive ? 'active' : ''}`}>
                    <Icon name={it.icon || 'layers'} size={15} />
                    <span style={{ overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>{it.label}</span>
                    {it.count !== undefined && <span className="nav-badge">{it.count}</span>}
                  </NavLink>
                ))}
              </div>
            )
          })}
        </nav>
        <div className="sidebar-footer">
          <a href="/Portal" target="_blank" rel="noreferrer">Cổng Khách hàng</a>
          <a href="/Legacy">Phiên bản Classic</a>
          <button type="button" onClick={onLogout}>Đăng xuất</button>
        </div>
      </aside>

      <div className="main-area">
        <header className="topbar">
          <div className="topbar-left">
            <div className="breadcrumb" aria-label="Đường dẫn trang hiện tại">
              <span>SkyCS 360°</span>
              <span>/</span>
              <span>{breadcrumb.section}</span>
              <span>/</span>
              <strong>{breadcrumb.title}</strong>
            </div>
          </div>
          <div className="topbar-right">
            <button type="button" className="cmd-trigger" onClick={() => setCmdOpen(true)} title="Mở tìm nhanh phân hệ & báo cáo (Ctrl+K)">
              <Icon name="search" size={14} />
              <span>Tìm phân hệ & báo cáo...</span>
              <span className="kbd">Ctrl+K</span>
            </button>
            {orgs.length > 0 && (
              <select
                style={{ width: 'auto', minWidth: 138, padding: '5px 8px', fontSize: 12.5 }}
                value={user?.orgApiKey || ''}
                onChange={e => onSwitchOrg(e.target.value)}
                title="Chuyển Đơn vị / Tổ chức"
              >
                {orgs.map(o => <option key={o.id} value={o.apiKey}>{o.name}</option>)}
              </select>
            )}
            <span className="pill" title={user?.email}>
              <Icon name="users" size={13} />
              {user?.userName || user?.email}
            </span>
            <button type="button" className="btn ghost sm" onClick={() => nav('/customers')}>+ Khách hàng</button>
            <button type="button" className="btn sm" onClick={() => nav('/etickets')}>+ Phiếu hỗ trợ</button>
          </div>
        </header>
        <main className="content-body">
          <Outlet />
        </main>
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
    return <div className="center muted" style={{ padding: 48 }}>Đang khởi tạo không gian làm việc SkyCS Contact Center 360°...</div>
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
        <Route path="/kb" element={<KbCenterPage />} />
        <Route path="/reports" element={<ReportsHubPage />} />
        <Route path="/catalog/:moduleId" element={<GenericModulePage />} />
        <Route path="*" element={<DashboardPage />} />
      </Route>
    </Routes>
  )
}
