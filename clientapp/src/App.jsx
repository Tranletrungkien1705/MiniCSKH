/**
 * App.jsx — Khung ứng dụng chính VinaCore CSKH 360° theo kiến trúc 100% Pure React SPA.
 * - Tầng 1: Solid Brand Top Navbar (56px) gọn sắc nét ở 1440×900 (5 phân hệ chính + Ctrl+K + Cổng Khách hàng SPA).
 * - Tầng 2: Clean Light White Collapsible Left Sub-Sidebar (236px).
 * - Tuyến công khai SPA: /portal, /portal/new-ticket, /portal/track, /survey/:token.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { Link, NavLink, Outlet, Route, Routes, useLocation, useNavigate } from 'react-router-dom'
import { api, auth } from './api'
import { CATALOG_REGISTRY } from './data/catalogRegistry'
import { REPORTS_CATALOG } from './data/reportsCatalog'
import { CommandPalette, Icon } from './components/EnterprisePrimitives'
import { VinaCopilotDrawer } from './vinacore-ui/components/VinaCopilotDrawer'
import { VinaConsentCheckbox, submitVinaConsent, validateVinaConsentState } from './vinacore-ui/components/VinaConsentCheckbox'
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
import { PortalHomePage, PortalTrackPage, PublicSurveyPage } from './pages/PortalPages'

const TOP_TABS = [
  { key: 'overview', label: 'Tổng quan', icon: 'dashboard', defaultPath: '/' },
  { key: 'tier1', label: '1. Tiếp nhận & Phân bổ', icon: 'headset', defaultPath: '/calls?tab=calls' },
  { key: 'tier2', label: '2. Xử lý & Tổng đài', icon: 'ticket', defaultPath: '/etickets?status=PROCESSING' },
  { key: 'tier3', label: '3. Giám sát SLA & CSAT', icon: 'shield', defaultPath: '/etickets?sla=breached' },
  { key: 'tier4', label: '4. KH 360°, BI & Master', icon: 'chart', defaultPath: '/reports' },
]

const PROCESS_TIERS = [
  {
    key: 'tier1',
    tierNo: 1,
    phase: 'input',
    title: 'Tầng 1 · Tiếp nhận & Phân bổ',
    items: [
      { to: '/', label: 'Tổng quan & Quy trình 7 bước', icon: 'dashboard', end: true },
      { to: '/calls?tab=calls', label: 'Tổng đài & CTI Screen-pop', icon: 'headset' },
      { to: '/calls?tab=conversations', label: 'Hội thoại Đa kênh', icon: 'users' },
      { to: '/etickets', label: 'Tiếp nhận & Phân bổ eTicket', icon: 'ticket', exactPath: '/etickets' },
    ],
  },
  {
    key: 'tier2',
    tierNo: 2,
    phase: 'process',
    title: 'Tầng 2 · Xử lý Nghiệp vụ',
    items: [
      { to: '/etickets?status=PROCESSING', label: 'Xử lý Ticket & Phối hợp', icon: 'ticket' },
      { to: '/calls?tab=works', label: 'Công việc Xưởng & Kỹ thuật', icon: 'wrench' },
      { to: '/meeting', label: 'Phòng họp Video & Chat', icon: 'phone' },
      { to: '/kb', label: 'Kho Tri thức CSKH (KB)', icon: 'book' },
    ],
  },
  {
    key: 'tier3',
    tierNo: 3,
    phase: 'approve',
    title: 'Tầng 3 · SLA, Leo thang & CSAT',
    items: [
      { to: '/etickets?sla=breached', label: 'Giám sát SLA & Quá hạn', icon: 'shield' },
      { to: '/etickets?tab=legacy', label: 'Phiếu hỗ trợ nhanh', icon: 'order' },
      { to: '/campaigns?tab=cpn', label: 'Chiến dịch CSKH & Gọi ra', icon: 'megaphone' },
      { to: '/campaigns?tab=forms', label: 'Khảo sát CSAT & Bồi thường', icon: 'finance' },
      { to: '/campaigns?tab=zalo', label: 'Zalo OA & Email hàng loạt', icon: 'megaphone' },
    ],
  },
  {
    key: 'tier4',
    tierNo: 4,
    phase: 'done',
    title: 'Tầng 4 · KH 360°, BI & Master',
    items: [
      { to: '/customers', label: 'Khách hàng 360° Hợp nhất', icon: 'users' },
      { to: '/reports', label: 'Trung tâm Báo cáo BI / SLA', icon: 'chart', count: REPORTS_CATALOG.length + 1 },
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

function inferTabFromRoute(pathname, search = '') {
  if (pathname === '/' || pathname === '') return 'overview'
  const full = pathname + search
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
  return 'overview'
}

function Shell({ user, orgs, onSwitchOrg, onLogout }) {
  const loc = useLocation()
  const nav = useNavigate()
  const [activeTabKey, setActiveTabKey] = useState(() => inferTabFromRoute(loc.pathname, loc.search))
  const [sidebarCollapsed, setSidebarCollapsed] = useState(false)
  const [mobileNavOpen, setMobileNavOpen] = useState(false)
  const [navQuery, setNavQuery] = useState('')
  const [masterOpen, setMasterOpen] = useState(() => loc.pathname.startsWith('/catalog/'))
  const [cmdOpen, setCmdOpen] = useState(false)
  const [consentModalOpen, setConsentModalOpen] = useState(false)
  const [consentState, setConsentState] = useState({
    consentProfileAndLogin: false,
    consentPreferencesAndAiHistory: true,
  })
  const [consentErr, setConsentErr] = useState('')
  const [consentDone, setConsentDone] = useState('')
  const [consentBusy, setConsentBusy] = useState(false)

  useEffect(() => {
    setActiveTabKey(inferTabFromRoute(loc.pathname, loc.search))
    if (loc.pathname.startsWith('/catalog/')) setMasterOpen(true)
    setMobileNavOpen(false)
  }, [loc.pathname, loc.search])

  const handleSaveConsent = async (e) => {
    e.preventDefault()
    const check = validateVinaConsentState(consentState.consentProfileAndLogin)
    if (!check.valid) {
      setConsentErr(check.message)
      return
    }
    setConsentBusy(true)
    setConsentErr('')
    try {
      await submitVinaConsent('', {
        userId: user?.userCode || user?.email || 'cskh-agent',
        email: user?.email || 'agent@cskh.vn',
        fullName: user?.userName || 'Chuyên viên CSKH',
        phone: '',
        role: user?.role || 'Agent',
        systemCode: 'MiniCSKH',
        consentProfileAndLogin: consentState.consentProfileAndLogin,
        consentPreferencesAndAiHistory: consentState.consentPreferencesAndAiHistory,
      })
      setConsentDone('Đã ghi nhận đồng thuận NĐ 13/2023 cho tài khoản hiện hành.')
    } catch (ex) {
      setConsentErr(ex?.message || 'Không thể lưu đồng thuận.')
    } finally {
      setConsentBusy(false)
    }
  }

  const catalogByGroup = useMemo(() => {
    const map = new Map()
    for (const m of CATALOG_REGISTRY) {
      if (!map.has(m.group)) map.set(m.group, [])
      map.get(m.group).push(m)
    }
    return map
  }, [])

  const activeTab = TOP_TABS.find(t => t.key === activeTabKey) || TOP_TABS[0]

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
      { label: 'Phiếu hỗ trợ (eTicket)', group: 'Ticket & CSKH', path: '/etickets', code: '/etickets' },
      { label: 'Khách hàng 360°', group: 'Ticket & CSKH', path: '/customers', code: '/customers' },
      { label: 'Tổng đài & CTI Screen-pop', group: 'Tổng đài & Video', path: '/calls', code: '/calls' },
      { label: 'Phòng họp Video WebRTC & Chat Realtime', group: 'Tổng đài & Video', path: '/meeting', code: '/meeting' },
      { label: 'Chiến dịch & Khảo sát', group: 'Chiến dịch & KB', path: '/campaigns', code: '/campaigns' },
      { label: 'Kho tri thức CSKH', group: 'Chiến dịch & KB', path: '/kb', code: '/kb' },
      { label: 'Trung tâm Báo cáo BI / SLA', group: 'Danh mục & Báo cáo', path: '/reports', code: 'KPI_SLA' },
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
      return { section: 'Danh mục & Báo cáo', title: rpt ? rpt.title : 'Trung tâm Báo cáo BI / SLA' }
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
    if (tab.key === 'tier4') setMasterOpen(true)
    setNavQuery('')
    nav(tab.defaultPath)
  }

  return (
    <div className="cskh-shell">
      <header className="cskh-topbar">
        <button
          type="button"
          className="vc-hamburger-btn cskh-hamburger-btn"
          aria-label="Mở menu điều hướng"
          onClick={() => setMobileNavOpen(v => !v)}
        >
          ☰
        </button>
        <a
          href="#/"
          className="cskh-brand"
          onClick={(e) => { e.preventDefault(); handleSelectTopTab(TOP_TABS[0]); setMobileNavOpen(false) }}
        >
          <div className="cskh-brand-mark">
            <Icon name="headset" size={18} />
          </div>
          <div>
            <div className="cskh-brand-name">VinaCore CSKH</div>
            <div className="cskh-brand-sub">Contact Center 360°</div>
          </div>
        </a>

        <nav className="cskh-top-tabs" aria-label="Phân hệ chính">
          {TOP_TABS.map(t => (
            <button
              key={t.key}
              type="button"
              data-top-tab={t.key}
              className={`cskh-top-tab ${activeTabKey === t.key ? 'active' : ''}`}
              onClick={() => handleSelectTopTab(t)}
            >
              <Icon name={t.icon} size={14} />
              <span>{t.label}</span>
            </button>
          ))}
        </nav>

        <div className="cskh-top-right">
          <button
            type="button"
            className="cskh-top-btn"
            onClick={() => setCmdOpen(true)}
            title="Mở tìm nhanh phân hệ & báo cáo (Ctrl+K)"
          >
            <Icon name="search" size={13} />
            <span>Tìm</span>
            <span className="cskh-kbd">Ctrl+K</span>
          </button>

          <Link className="cskh-top-btn" to="/portal" title="Cổng Khách hàng Tự phục vụ">
            Portal
          </Link>
          <a
            className="cskh-top-btn"
            href="https://minisso.onrender.com/customer"
            target="_blank"
            rel="noreferrer"
            title="Cổng Khách hàng VinaCore"
          >
            SSO ↗
          </a>

          {orgs.length > 0 && (
            <select
              className="cskh-top-select"
              value={user?.orgApiKey || ''}
              onChange={e => onSwitchOrg(e.target.value)}
              title="Chuyển Đơn vị / Tổ chức"
            >
              {orgs.map(o => <option key={o.id} value={o.apiKey}>{o.name}</option>)}
            </select>
          )}

          <span className="cskh-top-btn cskh-top-user" style={{ cursor: 'default' }} title={user?.email}>
            <Icon name="users" size={13} />
            <span>{user?.userName || user?.email}</span>
          </span>
        </div>
      </header>

      {mobileNavOpen ? (
        <div className="vc-mobile-backdrop" onClick={() => setMobileNavOpen(false)} />
      ) : null}

      <div className="cskh-body">
        <aside className={`cskh-sidebar ${sidebarCollapsed ? 'collapsed' : ''} ${mobileNavOpen ? 'mobile-open' : ''}`} aria-label="Menu phân hệ đang chọn">
          <div className="cskh-sidebar-head">
            <span className="cskh-sidebar-title">Quy trình 4 Tầng · CSKH</span>
            <div style={{ display: 'flex', alignItems: 'center', gap: 6 }}>
              <button
                type="button"
                className="cskh-collapse-btn"
                onClick={() => setSidebarCollapsed(c => !c)}
                title={sidebarCollapsed ? 'Mở rộng menu trái' : 'Thu gọn menu trái'}
                aria-label="Thu gọn hoặc mở rộng menu trái"
              >
                {sidebarCollapsed ? '›' : '‹'}
              </button>
              <button
                type="button"
                className="vc-sidebar-close cskh-mobile-close"
                aria-label="Đóng menu"
                onClick={() => setMobileNavOpen(false)}
              >
                ✕
              </button>
            </div>
          </div>

          <div className="cskh-sidebar-search">
            <input
              placeholder="Lọc nhanh & Danh mục Master..."
              value={navQuery}
              onChange={e => setNavQuery(e.target.value)}
            />
          </div>

          <nav className="cskh-subnav">
            {PROCESS_TIERS.map(tier => {
              const visible = filterItems(tier.items)
              const showMasterInsideTier4 = tier.key === 'tier4' && (masterOpen || Boolean(q) || loc.pathname.startsWith('/catalog/'))
              const filteredMasterCount = masterGroups.reduce((acc, g) => acc + filterItems(g.items).length, 0)
              if (visible.length === 0 && !(tier.key === 'tier4' && filteredMasterCount > 0)) return null
              const isTierActive = activeTabKey === tier.key
              return (
                <div key={tier.key} className={`cskh-tier-block ${isTierActive ? 'tier-active' : ''}`}>
                  <div className={`cskh-tier-head tier-phase-${tier.phase}`} title={tier.title}>
                    <span className="cskh-tier-no">{tier.tierNo}</span>
                    <span className="cskh-tier-name">{tier.title.replace(/^Tầng \d+ · /, '')}</span>
                  </div>
                  {visible.map(it => {
                    const active = isLinkMatched(it.to, loc)
                    return (
                      <NavLink
                        key={it.to}
                        to={it.to}
                        end={it.end}
                        title={it.label}
                        className={() => `cskh-sublink ${active ? 'active' : ''}`}
                      >
                        <span className="cskh-sublink-inner">
                          <Icon name={it.icon || 'layers'} size={15} />
                          <span className="cskh-sublink-text">{it.label}</span>
                        </span>
                        {it.count !== undefined && <span className="cskh-sub-badge">{it.count}</span>}
                      </NavLink>
                    )
                  })}
                  {tier.key === 'tier4' && (
                    <>
                      <button
                        type="button"
                        className="cskh-master-toggle"
                        onClick={() => setMasterOpen(o => !o)}
                        aria-expanded={showMasterInsideTier4}
                      >
                        <span>Danh mục Master ({CATALOG_REGISTRY.length})</span>
                        <span>{showMasterInsideTier4 ? '▴' : '▾'}</span>
                      </button>
                      {showMasterInsideTier4 && masterGroups.map(g => {
                        const mVis = filterItems(g.items)
                        if (mVis.length === 0) return null
                        return (
                          <div key={g.key}>
                            <div className="cskh-subgroup-label" title={g.title}>{g.title}</div>
                            {mVis.map(it => (
                              <NavLink
                                key={it.to}
                                to={it.to}
                                title={it.label}
                                className={({ isActive }) => `cskh-sublink ${isActive ? 'active' : ''}`}
                              >
                                <span className="cskh-sublink-inner">
                                  <Icon name={it.icon || 'layers'} size={14} />
                                  <span className="cskh-sublink-text">{it.label}</span>
                                </span>
                              </NavLink>
                            ))}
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
            <button type="button" onClick={() => { setConsentErr(''); setConsentDone(''); setConsentModalOpen(true); setMobileNavOpen(false) }}>
              NĐ 13/2023
            </button>
            <Link to="/portal">Cổng Hỗ trợ</Link>
            <button type="button" onClick={onLogout}>Đăng xuất</button>
          </div>
        </aside>

        <div className="cskh-main">
          <div className="cskh-subbar">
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

      {consentModalOpen ? (
        <div className="vc-modal-backdrop" role="dialog" aria-modal="true" aria-label="Đồng thuận Dữ liệu Cá nhân NĐ 13/2023" onClick={() => setConsentModalOpen(false)}>
          <div className="vc-modal" onClick={(e) => e.stopPropagation()}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 10 }}>
              <h3 style={{ margin: 0, fontSize: 17, color: '#0f172a' }}>
                Quyền riêng tư &amp; Đồng thuận NĐ 13/2023/NĐ-CP
              </h3>
              <button type="button" className="btn xs ghost" onClick={() => setConsentModalOpen(false)}>Đóng</button>
            </div>
            <p className="muted" style={{ marginTop: 0 }}>
              Quản lý đồng thuận lưu trữ thông tin chuyên viên CSKH và lịch sử hội thoại CskhCopilot.
            </p>
            <form onSubmit={handleSaveConsent}>
              <VinaConsentCheckbox
                consentProfileAndLogin={consentState.consentProfileAndLogin}
                consentPreferencesAndAiHistory={consentState.consentPreferencesAndAiHistory}
                onChange={setConsentState}
                showError={Boolean(consentErr)}
              />
              {consentErr ? <div className="flash err" style={{ marginTop: 10 }}>{consentErr}</div> : null}
              {consentDone ? <div className="flash ok" style={{ marginTop: 10 }}>{consentDone}</div> : null}
              <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8, marginTop: 14 }}>
                <button type="button" className="btn ghost" onClick={() => setConsentModalOpen(false)}>Đóng</button>
                <button type="submit" className="btn" disabled={consentBusy || !consentState.consentProfileAndLogin}>
                  {consentBusy ? 'Đang lưu...' : 'Xác nhận Đồng thuận'}
                </button>
              </div>
            </form>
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
        welcomeMessage="Xin chào! Tôi là CskhCopilot — trợ lý AI Tổng đài & CSKH 360°. Tôi có thể liệt kê eTicket rủi ro SLA, tra cứu Khách hàng 360°, tra 493+ mã lỗi SkyCS hoặc tạo eTicket mới (qua Thẻ Xác Nhận)."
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

  const isPublicRoute = loc.pathname.startsWith('/portal') || loc.pathname.startsWith('/survey/')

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

  useEffect(() => {
    if (!isPublicRoute) loadSession()
    else setChecking(false)
  }, [isPublicRoute])

  const handleLogout = async () => {
    await auth.logout().catch(() => {})
    setUser(null)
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

  if (checking) {
    return <div className="center muted" style={{ padding: 48 }}>Đang khởi tạo không gian làm việc VinaCore CSKH 360°...</div>
  }

  if (!user) {
    return <LoginPage onSuccess={(u) => { setUser(u); auth.orgs().then(r => setOrgs(r?.items || [])).catch(() => {}) }} />
  }

  return (
    <Routes>
      <Route path="/portal" element={<PortalHomePage mode="kb" />} />
      <Route path="/portal/new-ticket" element={<PortalHomePage mode="new-ticket" />} />
      <Route path="/portal/track" element={<PortalTrackPage />} />
      <Route path="/survey/:token" element={<PublicSurveyPage />} />
      <Route element={<Shell user={user} orgs={orgs} onSwitchOrg={handleSwitchOrg} onLogout={handleLogout} />}>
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
  )
}
