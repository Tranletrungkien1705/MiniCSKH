import React, { useEffect, useMemo, useState } from 'react'
import { NavLink, Outlet, Route, Routes, useLocation, useNavigate } from 'react-router-dom'
import { auth } from './api'
import { CATALOG_REGISTRY } from './data/catalogRegistry'
import { REPORTS_CATALOG } from './data/reportsCatalog'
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
      { to: '/', label: 'Tổng quan CSKH', end: true },
      { to: '/etickets', label: 'eTicket V20 & Phiếu hỗ trợ' },
      { to: '/customers', label: 'Khách hàng 360° (Mst_Customer)' },
      { to: '/campaigns', label: 'Chiến dịch, Khảo sát & Zalo' },
      { to: '/calls', label: 'Tổng đài, Cuộc gọi & Hội thoại' },
      { to: '/kb', label: 'Knowledge Base (KB_Post)' },
      { to: '/reports', label: 'Trung tâm Báo cáo (Rpt*)', count: REPORTS_CATALOG.length + 1 },
    ]
  }
]

function Shell({ user, orgs, onSwitchOrg, onLogout }) {
  const [navQuery, setNavQuery] = useState('')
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
      .map(([title, items]) => ({
        key: title,
        title,
        items: items.map(m => ({ to: `/catalog/${m.id}`, label: m.title, sub: m.code }))
      }))
  }, [])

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
          <h1>MiniCSKH</h1>
          <span>SkyCS SPA</span>
        </div>
        <div className="sidebar-search">
          <input
            placeholder="Tìm nhanh phân hệ (210+ màn)..."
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
              <div key={g.key}>
                <div className="nav-group-title" onClick={() => toggleGroup(g.key)}>
                  <span>{g.title}</span>
                  <span>{isOpen ? '▾' : '▸'} {visible.length}</span>
                </div>
                {isOpen && visible.map(it => (
                  <NavLink key={it.to} to={it.to} end={it.end} className={({ isActive }) => `nav-link ${isActive ? 'active' : ''}`}>
                    <span style={{ overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>{it.label}</span>
                    {it.count !== undefined && <span className="cnt">{it.count}</span>}
                  </NavLink>
                ))}
              </div>
            )
          })}
        </nav>
        <div className="sidebar-footer">
          <a href="/Legacy">Razor cũ</a>
          <a href="/Portal" target="_blank" rel="noreferrer">Portal KH</a>
          <button type="button" onClick={onLogout}>Đăng xuất</button>
        </div>
      </aside>

      <div className="main-col">
        <header className="topbar">
          <div className="topbar-title">
            <span>MiniCSKH — Trung tâm CSKH Đa kênh</span>
            <span className="pill">{loc.pathname}</span>
          </div>
          <div className="topbar-actions">
            {orgs.length > 0 && (
              <select
                style={{ width: 'auto', minWidth: 140, padding: '4px 8px', fontSize: 12 }}
                value={user?.orgApiKey || ''}
                onChange={e => onSwitchOrg(e.target.value)}
                title="Chuyển Tổ chức (Multi-tenant)"
              >
                {orgs.map(o => <option key={o.id} value={o.apiKey}>{o.name}</option>)}
              </select>
            )}
            <span className="pill" title={user?.email}>{user?.userName || user?.email}</span>
            <button type="button" className="btn ghost sm" onClick={() => nav('/customers')}>+ Khách hàng</button>
            <button type="button" className="btn sm" onClick={() => nav('/etickets')}>+ eTicket</button>
          </div>
        </header>
        <main className="content">
          <Outlet />
        </main>
      </div>
    </div>
  )
}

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
    return <div className="center muted" style={{ padding: 40 }}>Đang kiểm tra phiên đăng nhập MiniCSKH...</div>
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
