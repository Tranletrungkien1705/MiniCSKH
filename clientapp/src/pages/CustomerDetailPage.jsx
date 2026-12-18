/**
 * CustomerDetailPage.jsx — Không gian Hồ sơ Khách hàng 360° Toàn trang chuẩn SkyCS.
 * - Tuyến đường: /customers/new (Thêm KH toàn trang) & /customers/:code (Hồ sơ 360° 6 Tab toàn trang).
 * - Thay thế hoàn toàn Customer360Modal (1160px) và CustomerFormModal.
 * - Nối 100% dữ liệu 360° thật từ backend:
 *   1. Tổng quan & Liên hệ (MstCustomer + CustomerContactExt: SĐT, Email, CCCD/GTTT, Người liên hệ, Doanh số)
 *   2. eTicket & Ticket (bấm nhảy thẳng sang /etickets/:id)
 *   3. Cuộc gọi & Hội thoại Omni (CallLog + Conversation)
 *   4. Xe (VIN) & Đơn dịch vụ (CarCustomerV20 + SerRo + ProductServiceOrder)
 *   5. Hóa đơn & Khảo sát (InvoiceTempPaymentExt + CpnSurveyTicket / CSAT)
 *   6. Quan hệ Khách hàng (CustomerRelation: Nhóm, Khu vực, Loại đối tác, Liên kết Tổ chức/Cá nhân, Lịch sử)
 */
import React, { useEffect, useMemo, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import {
  ArrowLeft,
  Car,
  FileSpreadsheet,
  FileText,
  Network,
  PhoneCall,
  Plus,
  Receipt,
  Save,
  Ticket,
  Trash2,
  User,
} from 'lucide-react'
import { api, fmtDate, fmtDateTime, fmtNum } from '../api'
import { Flash, StatusBadge, clickableRowProps } from '../components/UiKit'
import { EnrichCompanyButton } from '../components/DuplicateMergeModal'
import { useVinaPageExport } from '../vinacore-ui/components/VinaPageExportContext'

function getInitials(name = '') {
  const parts = String(name || 'KH').trim().split(/\s+/).filter(Boolean)
  if (parts.length === 0) return 'KH'
  if (parts.length === 1) return parts[0].slice(0, 2).toUpperCase()
  return (parts[0][0] + parts[parts.length - 1][0]).toUpperCase()
}

export default function CustomerDetailPage({ mode = 'detail' }) {
  const { code } = useParams()
  const isCreate = mode === 'create' || !code || code === 'new'
  return isCreate ? <CustomerCreateWorkspace /> : <Customer360Workspace customerCode={decodeURIComponent(code)} />
}

/* ============================================================================
   1. FULL-PAGE CREATE CUSTOMER (/customers/new)
   ============================================================================ */
function CustomerCreateWorkspace() {
  const nav = useNavigate()
  const [form, setForm] = useState({
    customerCode: `KH${Date.now().toString().slice(-6)}`,
    customerName: '',
    phone: '',
    email: '',
    address: '',
    status: 1,
  })
  const [extraPhones, setExtraPhones] = useState([])
  const [extraEmails, setExtraEmails] = useState([])
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

  useVinaPageExport({ screenKey: 'customer-create', title: 'Thêm mới Khách hàng' })

  const submit = async (e) => {
    e.preventDefault()
    setErr('')
    if (!form.customerCode.trim() || !form.customerName.trim()) {
      setErr('Vui lòng nhập đầy đủ Mã khách hàng và Tên khách hàng.')
      return
    }
    setSaving(true)
    try {
      const payload = {
        customerCode: form.customerCode.trim(),
        customerName: form.customerName.trim(),
        phone: form.phone.trim() || null,
        email: form.email.trim() || null,
        address: form.address.trim() || null,
        status: Number(form.status),
      }
      const res = await api.customerCreate(payload)
      const createdCode = res?.data?.customerCode || payload.customerCode
      for (const p of extraPhones.filter((x) => x.phoneNo?.trim())) {
        await api.customerPhoneAdd({
          customerCodeSys: createdCode,
          ctmPhoneNo: p.phoneNo.trim(),
          flagDefault: p.flagDefault ? '1' : '0',
        })
      }
      for (const em of extraEmails.filter((x) => x.email?.trim())) {
        await api.customerEmailAdd({
          customerCodeSys: createdCode,
          ctmEmail: em.email.trim(),
          flagDefault: em.flagDefault ? '1' : '0',
        })
      }
      nav(`/customers/${encodeURIComponent(createdCode)}`, { replace: true })
    } catch (ex) {
      setErr(ex.message)
    } finally {
      setSaving(false)
    }
  }

  return (
    <div className="c360-shell">
      <div className="fp-header">
        <div className="fp-header-top">
          <div className="fp-breadcrumb-row">
            <Link to="/customers" className="fp-back-btn">
              <ArrowLeft size={14} strokeWidth={2} />
              <span>Quay lại danh sách</span>
            </Link>
            <nav className="fp-crumbs" aria-label="Breadcrumb">
              <Link to="/">MiniCSKH</Link>
              <span>/</span>
              <Link to="/customers">Khách hàng</Link>
              <span>/</span>
              <span className="fp-crumb-cur">Thêm khách hàng mới</span>
            </nav>
          </div>
          <div className="fp-actions">
            <button type="button" className="btn gray sm" onClick={() => nav('/customers')}>
              Hủy
            </button>
            <button type="submit" form="cust-create-full-form" className="btn sm" disabled={saving}>
              <Save size={14} />
              <span>{saving ? 'Đang lưu...' : 'Lưu Khách hàng'}</span>
            </button>
          </div>
        </div>
        <div className="fp-title-row">
          <h1 className="fp-title-h1">Thêm mới Hồ sơ Khách hàng 360°</h1>
        </div>
      </div>

      <div className="fp-form-wrap">
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <form id="cust-create-full-form" onSubmit={submit}>
          <div className="card">
            <div className="card-header">
              <h2 className="card-title">Thông tin Định danh &amp; Liên hệ chính</h2>
            </div>
            <div className="form-grid">
              <div>
                <label htmlFor="cust-code">Mã khách hàng *</label>
                <input
                  id="cust-code"
                  name="customerCode"
                  value={form.customerCode}
                  onChange={(e) => setForm({ ...form, customerCode: e.target.value })}
                  required
                />
              </div>
              <div>
                <label htmlFor="cust-name">Tên khách hàng *</label>
                <input
                  id="cust-name"
                  name="customerName"
                  value={form.customerName}
                  onChange={(e) => setForm({ ...form, customerName: e.target.value })}
                  placeholder="Công ty / Cá nhân..."
                  required
                  autoFocus
                />
              </div>
              <div>
                <label htmlFor="cust-phone">Số điện thoại chính</label>
                <input
                  id="cust-phone"
                  name="phone"
                  value={form.phone}
                  onChange={(e) => setForm({ ...form, phone: e.target.value })}
                  placeholder="0901234567"
                />
              </div>
              <div>
                <label htmlFor="cust-email">Email chính</label>
                <input
                  id="cust-email"
                  name="email"
                  type="email"
                  value={form.email}
                  onChange={(e) => setForm({ ...form, email: e.target.value })}
                  placeholder="contact@example.vn"
                />
              </div>
              <div>
                <label htmlFor="cust-status">Trạng thái</label>
                <select
                  id="cust-status"
                  name="status"
                  value={form.status}
                  onChange={(e) => setForm({ ...form, status: Number(e.target.value) })}
                >
                  <option value={1}>Hoạt động</option>
                  <option value={0}>Ngưng hoạt động</option>
                </select>
              </div>
              <div style={{ gridColumn: '1 / -1' }}>
                <label htmlFor="cust-address">Địa chỉ</label>
                <input
                  id="cust-address"
                  name="address"
                  value={form.address}
                  onChange={(e) => setForm({ ...form, address: e.target.value })}
                  placeholder="Số nhà, đường, quận/huyện, tỉnh/thành..."
                />
              </div>
            </div>
          </div>

          <div className="c360-grid-2">
            <div className="card">
              <div className="card-header">
                <h2 className="card-title">Số điện thoại bổ sung</h2>
                <button
                  type="button"
                  className="btn ghost xs"
                  onClick={() => setExtraPhones([...extraPhones, { phoneNo: '', flagDefault: false }])}
                >
                  + Thêm SĐT
                </button>
              </div>
              {extraPhones.length === 0 && <div className="muted">Chưa thêm SĐT bổ sung.</div>}
              {extraPhones.map((p, i) => (
                <div className="row" key={i} style={{ marginBottom: 8 }}>
                  <input
                    style={{ flex: 1 }}
                    placeholder="SĐT bổ sung..."
                    value={p.phoneNo}
                    onChange={(e) =>
                      setExtraPhones(extraPhones.map((x, idx) => (idx === i ? { ...x, phoneNo: e.target.value } : x)))
                    }
                  />
                  <label className="row" style={{ margin: 0, whiteSpace: 'nowrap' }}>
                    <input
                      type="checkbox"
                      checked={p.flagDefault}
                      onChange={(e) =>
                        setExtraPhones(
                          extraPhones.map((x, idx) => (idx === i ? { ...x, flagDefault: e.target.checked } : x))
                        )
                      }
                    />
                    Mặc định
                  </label>
                  <button
                    type="button"
                    className="btn danger xs"
                    onClick={() => setExtraPhones(extraPhones.filter((_, idx) => idx !== i))}
                  >
                    Xóa
                  </button>
                </div>
              ))}
            </div>

            <div className="card">
              <div className="card-header">
                <h2 className="card-title">Email bổ sung</h2>
                <button
                  type="button"
                  className="btn ghost xs"
                  onClick={() => setExtraEmails([...extraEmails, { email: '', flagDefault: false }])}
                >
                  + Thêm Email
                </button>
              </div>
              {extraEmails.length === 0 && <div className="muted">Chưa thêm Email bổ sung.</div>}
              {extraEmails.map((em, i) => (
                <div className="row" key={i} style={{ marginBottom: 8 }}>
                  <input
                    style={{ flex: 1 }}
                    placeholder="Email bổ sung..."
                    value={em.email}
                    onChange={(e) =>
                      setExtraEmails(extraEmails.map((x, idx) => (idx === i ? { ...x, email: e.target.value } : x)))
                    }
                  />
                  <label className="row" style={{ margin: 0, whiteSpace: 'nowrap' }}>
                    <input
                      type="checkbox"
                      checked={em.flagDefault}
                      onChange={(e) =>
                        setExtraEmails(
                          extraEmails.map((x, idx) => (idx === i ? { ...x, flagDefault: e.target.checked } : x))
                        )
                      }
                    />
                    Mặc định
                  </label>
                  <button
                    type="button"
                    className="btn danger xs"
                    onClick={() => setExtraEmails(extraEmails.filter((_, idx) => idx !== i))}
                  >
                    Xóa
                  </button>
                </div>
              ))}
            </div>
          </div>
        </form>
      </div>
    </div>
  )
}

/* ============================================================================
   2. FULL-PAGE CUSTOMER 360 WORKSPACE (/customers/:code)
   ============================================================================ */
function Customer360Workspace({ customerCode }) {
  const nav = useNavigate()
  const [data, setData] = useState(null)
  const [loading, setLoading] = useState(true)
  const [tab, setTab] = useState('overview') // overview | tickets | omni | cars | invoices | relations
  const [msg, setMsg] = useState(null)
  const [enrichment, setEnrichment] = useState(null)

  // Inline edit core profile
  const [profile, setProfile] = useState({
    customerName: '',
    phone: '',
    email: '',
    address: '',
    status: 1,
  })
  const [profileDirty, setProfileDirty] = useState(false)
  const [savingProfile, setSavingProfile] = useState(false)

  // Child inline add forms
  const [newPhone, setNewPhone] = useState('')
  const [newEmail, setNewEmail] = useState('')
  const [newGov, setNewGov] = useState({ govIDType: 'CCCD', govID: '' })
  const [newContact, setNewContact] = useState({ customerCodeSysContact: '', mcc_CustomerName: '' })
  const [newGroup, setNewGroup] = useState({ customerGrpCode: 'GRP_VIP', mcg_CustomerGrpName: 'Khách hàng VIP' })
  const [newArea, setNewArea] = useState({ areaCode: 'KV_MIENBAC', areaName: 'Khu vực Miền Bắc' })
  const [newPartner, setNewPartner] = useState({ partnerType: 'DEALER', mpt_PartnerTypeName: 'Đại lý ủy quyền' })
  const [newCar, setNewCar] = useState({ plateNo: '', vin: '', brandCode: 'HYUNDAI', productGrpName: '', colorName: '' })
  const [showAddCar, setShowAddCar] = useState(false)

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) window.setTimeout(() => setMsg(null), 4500)
  }

  const load = async () => {
    setLoading(true)
    try {
      const d = await api.customer360(customerCode)
      setData(d)
      if (d?.customer) {
        setProfile({
          customerName: d.customer.customerName || '',
          phone: d.customer.phone || '',
          email: d.customer.email || '',
          address: d.customer.address || '',
          status: d.customer.status ?? 1,
        })
        setProfileDirty(false)
      }
    } catch (e) {
      setMsg({ ok: false, text: e.message })
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    load()
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [customerCode])

  const export360Xlsx = () => {
    if (!data?.customer) return Promise.resolve()
    const rows = (data.etTickets || []).length > 0
      ? data.etTickets
      : [{ ticketID: data.customer.customerCode, ticketName: data.customer.customerName, ticketStatus: data.customer.statusText, ticketPriority: '—', ticketDeadline: '—' }]
    return api.exportTableXlsx({
      title: `HỒ SƠ KHÁCH HÀNG 360° — ${data.customer.customerCode} (${data.customer.customerName})`,
      sheetName: 'KhachHang360',
      fileName: `khach-hang-360-${data.customer.customerCode}.xlsx`,
      columns: [
        { header: 'Mã Ticket', key: 'ticketID', width: 18 },
        { header: 'Tiêu đề', key: 'ticketName', width: 34 },
        { header: 'Loại', key: 'ticketType', width: 14 },
        { header: 'Ưu tiên', key: 'ticketPriority', width: 12 },
        { header: 'Trạng thái', key: 'ticketStatus', width: 14 },
        { header: 'Hạn SLA', key: 'ticketDeadline', width: 18 },
      ],
      rows,
    })
  }

  const export360Pdf = () => {
    if (!data?.customer) return Promise.resolve()
    const rows = (data.etTickets || []).length > 0
      ? data.etTickets
      : [{ ticketID: data.customer.customerCode, ticketName: data.customer.customerName, ticketStatus: data.customer.statusText, ticketPriority: '—', ticketDeadline: '—' }]
    return api.exportTablePdf({
      title: `HỒ SƠ KHÁCH HÀNG 360° — ${data.customer.customerCode}`,
      subtitle: `${data.customer.customerName} · SĐT: ${data.customer.phone || '—'} · Email: ${data.customer.email || '—'}`,
      fileName: `khach-hang-360-${data.customer.customerCode}.pdf`,
      columns: [
        { header: 'Mã Ticket', key: 'ticketID', width: 16 },
        { header: 'Tiêu đề', key: 'ticketName', width: 32 },
        { header: 'Ưu tiên', key: 'ticketPriority', width: 12 },
        { header: 'Trạng thái', key: 'ticketStatus', width: 14 },
        { header: 'Hạn SLA', key: 'ticketDeadline', width: 16 },
      ],
      rows,
      orientation: 'landscape',
    })
  }

  useVinaPageExport({
    screenKey: `customer-360-${customerCode}`,
    title: data?.customer ? `${data.customer.customerCode} — ${data.customer.customerName}` : `Khách hàng ${customerCode}`,
    onExportExcel: export360Xlsx,
    onExportPdf: export360Pdf,
  })

  const saveProfile = async (e) => {
    e.preventDefault()
    if (!profile.customerName.trim()) {
      flash(false, 'Tên khách hàng không được để trống.')
      return
    }
    setSavingProfile(true)
    try {
      await api.customerUpdate(customerCode, {
        customerName: profile.customerName.trim(),
        phone: profile.phone.trim() || null,
        email: profile.email.trim() || null,
        address: profile.address.trim() || null,
        status: Number(profile.status),
      })
      flash(true, `Đã cập nhật hồ sơ khách hàng ${customerCode}.`)
      await load()
    } catch (ex) {
      flash(false, ex.message)
    } finally {
      setSavingProfile(false)
    }
  }

  const runChild = async (fn, okText) => {
    try {
      await fn()
      flash(true, okText)
      await load()
    } catch (e) {
      flash(false, e.message)
    }
  }

  const c = data?.customer
  const etTickets = data?.etTickets || []
  const legacyTickets = data?.tickets || []
  const calls = data?.calls || []
  const conversations = data?.conversations || []
  const phones = data?.phones || []
  const emails = data?.emails || []
  const govIds = data?.govIds || []
  const contacts = data?.contacts || []
  const cars = data?.cars || []
  const orders = data?.orders || []
  const productIds = data?.productIds || []
  const invoices = data?.invoices || []
  const paymentOrders = data?.paymentOrders || []
  const surveys = data?.surveys || []
  const csatResponses = data?.csatResponses || []
  const relations = data?.relations || {}
  const groups = relations.groups || []
  const areas = relations.areas || []
  const partnerTypes = relations.partnerTypes || []
  const orgLinks = relations.orgLinks || []
  const history = relations.history || []
  const sales = data?.sales || []

  const openEtCount = useMemo(
    () => etTickets.filter((t) => !['CLOSED', 'SOLVED', 'CANCEL', 'CANCELLED'].includes(String(t.ticketStatus || '').toUpperCase())).length,
    [etTickets]
  )
  const totalPayVal = useMemo(
    () => paymentOrders.reduce((acc, p) => acc + (Number(p.pmtVal) || 0), 0),
    [paymentOrders]
  )

  const tabs = [
    { key: 'overview', label: '1. Tổng quan & Liên hệ', icon: User, count: phones.length + emails.length + govIds.length + contacts.length },
    { key: 'tickets', label: '2. eTicket & Ticket', icon: Ticket, count: etTickets.length + legacyTickets.length },
    { key: 'omni', label: '3. Cuộc gọi & Hội thoại Omni', icon: PhoneCall, count: calls.length + conversations.length },
    { key: 'cars', label: '4. Xe (VIN) & Đơn dịch vụ', icon: Car, count: cars.length + orders.length + productIds.length },
    { key: 'invoices', label: '5. Hóa đơn & Khảo sát', icon: Receipt, count: paymentOrders.length + invoices.length + surveys.length + csatResponses.length },
    { key: 'relations', label: '6. Quan hệ Khách hàng', icon: Network, count: groups.length + areas.length + partnerTypes.length + orgLinks.length },
  ]

  return (
    <div className="c360-shell">
      {/* ── TOP HEADER BAR ── */}
      <div className="fp-header">
        <div className="fp-header-top">
          <div className="fp-breadcrumb-row">
            <Link to="/customers" className="fp-back-btn">
              <ArrowLeft size={14} strokeWidth={2} />
              <span>Quay lại danh sách</span>
            </Link>
            <nav className="fp-crumbs" aria-label="Breadcrumb">
              <Link to="/">MiniCSKH</Link>
              <span>/</span>
              <Link to="/customers">Khách hàng</Link>
              <span>/</span>
              <span className="fp-crumb-cur mono">{c?.customerCode || customerCode}</span>
            </nav>
          </div>

          <div className="fp-actions">
            <button type="button" className="sky-subtle-btn" onClick={() => export360Xlsx().catch((e) => flash(false, e.message))}>
              <FileSpreadsheet size={14} strokeWidth={1.9} />
              <span>Xuất Excel</span>
            </button>
            <button type="button" className="sky-subtle-btn" onClick={() => export360Pdf().catch((e) => flash(false, e.message))}>
              <FileText size={14} strokeWidth={1.9} />
              <span>In PDF</span>
            </button>
            {c && (
              <>
                <EnrichCompanyButton
                  customerIdOrCode={c.customerCode}
                  customerName={c.customerName}
                  size="sm"
                  variant="ghost"
                  label="Làm giàu Dữ liệu (Enrich)"
                  onEnriched={(res) => {
                    setEnrichment(res?.enrichment || null)
                    flash(true, res?.message || `Đã làm giàu hồ sơ ${c.customerName}.`)
                    load()
                  }}
                  onError={(errMsg) => flash(false, errMsg)}
                />
                <button
                  type="button"
                  className="btn ghost sm"
                  onClick={() => {
                    const params = new URLSearchParams({
                      phone: c.phone || '',
                      name: c.customerName || '',
                    })
                    nav(`/calls?${params.toString()}`)
                  }}
                >
                  <PhoneCall size={14} /> Gọi tổng đài (CTI)
                </button>
                <button
                  type="button"
                  className="btn sm"
                  onClick={() => {
                    const params = new URLSearchParams({
                      createFor: c.customerCode || '',
                      name: c.customerName || '',
                      phone: c.phone || '',
                      email: c.email || '',
                    })
                    nav(`/etickets/new?${params.toString()}`)
                  }}
                >
                  <Plus size={14} /> Tạo eTicket mới
                </button>
                <button
                  type="button"
                  className="btn danger sm"
                  onClick={async () => {
                    if (!window.confirm(`Xóa khách hàng "${c.customerName}" (${c.customerCode})?`)) return
                    try {
                      await api.customerDelete(c.customerCode)
                      nav('/customers')
                    } catch (e) {
                      flash(false, e.message)
                    }
                  }}
                >
                  <Trash2 size={14} /> Xóa
                </button>
              </>
            )}
          </div>
        </div>

        <div className="fp-title-row">
          <div className="fp-title-main">
            <div className="et-cust-avatar" style={{ width: 34, height: 34, fontSize: 13 }} aria-hidden="true">
              {getInitials(c?.customerName || customerCode)}
            </div>
            <div>
              <div className="row" style={{ gap: 8 }}>
                <h1 className="fp-title-h1">{c?.customerName || (loading ? 'Đang tải hồ sơ 360°...' : customerCode)}</h1>
                <span className="mono badge primary">{c?.customerCode || customerCode}</span>
                {c && <StatusBadge value={String(c.status)} />}
              </div>
              {c && (
                <div className="muted" style={{ fontSize: 12, marginTop: 2 }}>
                  SĐT: <span className="mono">{c.phone || '—'}</span> · Email: {c.email || '—'} · Địa chỉ: {c.address || '—'}
                </div>
              )}
            </div>
          </div>
        </div>
      </div>

      <div className="c360-body">
        {msg && <Flash msg={msg} onClose={() => setMsg(null)} />}
        {enrichment && (
          <div style={{ padding: '10px 14px', borderRadius: 10, border: '1px solid #a7f3d0', background: '#ecfdf5', color: '#065f46', fontSize: 13, marginBottom: 10 }}>
            <strong>Hồ sơ Doanh nghiệp đã làm giàu ({enrichment.source}):</strong>{' '}
            {enrichment.companyName} · MST: <b>{enrichment.taxCode}</b> · Ngành: {enrichment.industry} · Quy mô: {enrichment.employeeRange} · Nhà mạng: {enrichment.carrier} · Khu vực: {enrichment.region}
            {enrichment.website ? ` · ${enrichment.website}` : ''}
          </div>
        )}

        {!c && loading ? (
          <div className="card">
            <div className="skel" style={{ width: '35%', height: 22, marginBottom: 12 }} />
            <div className="skel" style={{ width: '100%', height: 140 }} />
          </div>
        ) : !c ? (
          <div className="card center" style={{ padding: 36 }}>
            <p className="muted" style={{ marginBottom: 12 }}>Không tìm thấy hồ sơ khách hàng <b>{customerCode}</b>.</p>
            <Link to="/customers" className="btn sm">← Về danh sách Khách hàng</Link>
          </div>
        ) : (
          <>
            {/* ── 4 BALANCED KPI CARDS ── */}
            <div className="kpi-grid">
              <div className="kpi">
                <div className="kpi-top">
                  <span className="kpi-label">eTicket &amp; Phiếu hỗ trợ</span>
                  <span className="kpi-icon"><Ticket size={15} /></span>
                </div>
                <div className="kpi-val">{etTickets.length + legacyTickets.length}</div>
                <div className="kpi-sub">
                  <span className="kpi-sub-hint">{etTickets.length} eTicket V20 · {legacyTickets.length} phiếu nhanh</span>
                  <span className={openEtCount > 0 ? 'delta-down' : 'delta-up'}>{openEtCount} đang mở</span>
                </div>
              </div>

              <div className="kpi">
                <div className="kpi-top">
                  <span className="kpi-label">Cuộc gọi &amp; Hội thoại Omni</span>
                  <span className="kpi-icon"><PhoneCall size={15} /></span>
                </div>
                <div className="kpi-val">{calls.length + conversations.length}</div>
                <div className="kpi-sub">
                  <span className="kpi-sub-hint">{calls.length} cuộc gọi · {conversations.length} hội thoại đa kênh</span>
                  <span className="delta-up">Omni 360°</span>
                </div>
              </div>

              <div className="kpi">
                <div className="kpi-top">
                  <span className="kpi-label">Xe (VIN) &amp; Đơn dịch vụ</span>
                  <span className="kpi-icon"><Car size={15} /></span>
                </div>
                <div className="kpi-val">{cars.length + orders.length + productIds.length}</div>
                <div className="kpi-sub">
                  <span className="kpi-sub-hint">{cars.length} xe · {orders.length} RO · {productIds.length} Serial SP</span>
                  <span className="delta-up">Hậu mãi</span>
                </div>
              </div>

              <div className="kpi">
                <div className="kpi-top">
                  <span className="kpi-label">Hóa đơn, Thanh toán &amp; CSAT</span>
                  <span className="kpi-icon"><Receipt size={15} /></span>
                </div>
                <div className="kpi-val">{totalPayVal > 0 ? `${fmtNum(totalPayVal)} ₫` : `${paymentOrders.length + invoices.length}`}</div>
                <div className="kpi-sub">
                  <span className="kpi-sub-hint">{paymentOrders.length} lệnh TT · {invoices.length} HĐ · {surveys.length + csatResponses.length} khảo sát</span>
                  <span className="delta-up">Tài chính</span>
                </div>
              </div>
            </div>

            {/* ── 6 STRUCTURED TABS ── */}
            <div className="c360-tabs" role="tablist" aria-label="Các phân mục Hồ sơ Khách hàng 360">
              {tabs.map((item) => {
                const IconComp = item.icon
                const active = tab === item.key
                return (
                  <button
                    key={item.key}
                    type="button"
                    role="tab"
                    aria-selected={active}
                    className={`c360-tab ${active ? 'active' : ''}`}
                    onClick={() => setTab(item.key)}
                  >
                    <IconComp size={14} strokeWidth={1.9} />
                    <span>{item.label}</span>
                    <span className="c360-tab-count">{item.count}</span>
                  </button>
                )
              })}
            </div>

            {/* ── TAB 1: TỔNG QUAN & LIÊN HỆ (MstCustomer + CustomerContactExt) ── */}
            {tab === 'overview' && (
              <div className="c360-grid-2">
                <form className="card" onSubmit={saveProfile}>
                  <div className="card-header">
                    <h2 className="card-title">Hồ sơ Định danh (Chỉnh sửa trực tiếp)</h2>
                    <button type="submit" className="btn sm" disabled={savingProfile || !profileDirty}>
                      <Save size={13} /> {savingProfile ? 'Đang lưu...' : profileDirty ? 'Lưu thay đổi' : 'Đã đồng bộ'}
                    </button>
                  </div>
                  <div className="form-grid">
                    <div>
                      <label>Mã khách hàng</label>
                      <input value={c.customerCode} readOnly style={{ background: '#f9fafb' }} />
                    </div>
                    <div>
                      <label>Trạng thái</label>
                      <select
                        value={profile.status}
                        onChange={(e) => {
                          setProfile({ ...profile, status: Number(e.target.value) })
                          setProfileDirty(true)
                        }}
                      >
                        <option value={1}>Hoạt động</option>
                        <option value={0}>Ngưng hoạt động</option>
                      </select>
                    </div>
                    <div style={{ gridColumn: '1 / -1' }}>
                      <label>Tên khách hàng *</label>
                      <input
                        value={profile.customerName}
                        onChange={(e) => {
                          setProfile({ ...profile, customerName: e.target.value })
                          setProfileDirty(true)
                        }}
                        required
                      />
                    </div>
                    <div>
                      <label>Số điện thoại chính</label>
                      <input
                        value={profile.phone}
                        onChange={(e) => {
                          setProfile({ ...profile, phone: e.target.value })
                          setProfileDirty(true)
                        }}
                      />
                    </div>
                    <div>
                      <label>Email chính</label>
                      <input
                        type="email"
                        value={profile.email}
                        onChange={(e) => {
                          setProfile({ ...profile, email: e.target.value })
                          setProfileDirty(true)
                        }}
                      />
                    </div>
                    <div style={{ gridColumn: '1 / -1' }}>
                      <label>Địa chỉ</label>
                      <input
                        value={profile.address}
                        onChange={(e) => {
                          setProfile({ ...profile, address: e.target.value })
                          setProfileDirty(true)
                        }}
                      />
                    </div>
                  </div>
                  <div className="muted" style={{ marginTop: 12, fontSize: 12 }}>
                    Khởi tạo: {fmtDateTime(c.createdDate)} ({c.createdBy || 'system'})
                    {c.modifiedDate ? ` · Cập nhật: ${fmtDateTime(c.modifiedDate)} (${c.modifiedBy || ''})` : ''}
                  </div>
                </form>

                <div className="card">
                  <div className="card-header">
                    <h2 className="card-title">Kênh liên hệ mở rộng (CustomerContactExt)</h2>
                  </div>

                  {/* Extra Phones */}
                  <div className="section-h" style={{ marginTop: 0 }}>
                    <span>Số điện thoại ({phones.length})</span>
                  </div>
                  <div className="row" style={{ marginBottom: 8 }}>
                    <input
                      style={{ flex: 1 }}
                      placeholder="Thêm SĐT mới..."
                      value={newPhone}
                      onChange={(e) => setNewPhone(e.target.value)}
                    />
                    <button
                      type="button"
                      className="btn sm"
                      onClick={() => {
                        if (!newPhone.trim()) return
                        runChild(
                          () => api.customerPhoneAdd({ customerCodeSys: customerCode, ctmPhoneNo: newPhone.trim(), flagDefault: '0' }),
                          'Đã thêm SĐT liên hệ.'
                        ).then(() => setNewPhone(''))
                      }}
                    >
                      + Thêm
                    </button>
                  </div>
                  <div className="row" style={{ gap: 6, marginBottom: 12 }}>
                    {phones.length === 0 && <span className="muted">Chưa có SĐT phụ.</span>}
                    {phones.map((p) => (
                      <span key={p.id} className="pill mono">
                        {p.ctmPhoneNo} {p.flagDefault === '1' && '(Mặc định)'}
                        <button
                          type="button"
                          style={{ border: 'none', background: 'none', cursor: 'pointer', color: 'var(--danger)' }}
                          onClick={() => runChild(() => api.customerPhoneDel(p.id), 'Đã xóa SĐT.')}
                        >
                          ×
                        </button>
                      </span>
                    ))}
                  </div>

                  {/* Extra Emails */}
                  <div className="section-h">
                    <span>Email ({emails.length})</span>
                  </div>
                  <div className="row" style={{ marginBottom: 8 }}>
                    <input
                      style={{ flex: 1 }}
                      placeholder="Thêm Email mới..."
                      value={newEmail}
                      onChange={(e) => setNewEmail(e.target.value)}
                    />
                    <button
                      type="button"
                      className="btn sm"
                      onClick={() => {
                        if (!newEmail.trim()) return
                        runChild(
                          () => api.customerEmailAdd({ customerCodeSys: customerCode, ctmEmail: newEmail.trim(), flagDefault: '0' }),
                          'Đã thêm Email liên hệ.'
                        ).then(() => setNewEmail(''))
                      }}
                    >
                      + Thêm
                    </button>
                  </div>
                  <div className="row" style={{ gap: 6, marginBottom: 12 }}>
                    {emails.length === 0 && <span className="muted">Chưa có Email phụ.</span>}
                    {emails.map((em) => (
                      <span key={em.id} className="pill">
                        {em.ctmEmail}
                        <button
                          type="button"
                          style={{ border: 'none', background: 'none', cursor: 'pointer', color: 'var(--danger)' }}
                          onClick={() => runChild(() => api.customerEmailDel(em.id), 'Đã xóa Email.')}
                        >
                          ×
                        </button>
                      </span>
                    ))}
                  </div>

                  {/* Gov IDs */}
                  <div className="section-h">
                    <span>Giấy tờ định danh CCCD / MST ({govIds.length})</span>
                  </div>
                  <div className="row" style={{ marginBottom: 8 }}>
                    <select
                      style={{ width: 110 }}
                      value={newGov.govIDType}
                      onChange={(e) => setNewGov({ ...newGov, govIDType: e.target.value })}
                    >
                      <option value="CCCD">CCCD</option>
                      <option value="CMND">CMND</option>
                      <option value="PASSPORT">Hộ chiếu</option>
                      <option value="MST">MST</option>
                    </select>
                    <input
                      style={{ flex: 1 }}
                      placeholder="Số giấy tờ..."
                      value={newGov.govID}
                      onChange={(e) => setNewGov({ ...newGov, govID: e.target.value })}
                    />
                    <button
                      type="button"
                      className="btn sm"
                      onClick={() => {
                        if (!newGov.govID.trim()) return
                        runChild(
                          () => api.customerGovIdAdd({ customerCodeSys: customerCode, govIDType: newGov.govIDType, govID: newGov.govID.trim() }),
                          'Đã thêm giấy tờ định danh.'
                        ).then(() => setNewGov({ govIDType: 'CCCD', govID: '' }))
                      }}
                    >
                      + Thêm
                    </button>
                  </div>
                  <div className="row" style={{ gap: 6 }}>
                    {govIds.length === 0 && <span className="muted">Chưa có thông tin giấy tờ định danh.</span>}
                    {govIds.map((g) => (
                      <span key={g.id} className="pill mono">
                        {g.govIDType}: {g.govID}
                        <button
                          type="button"
                          style={{ border: 'none', background: 'none', cursor: 'pointer', color: 'var(--danger)' }}
                          onClick={() => runChild(() => api.customerGovIdDel(g.id), 'Đã xóa giấy tờ.')}
                        >
                          ×
                        </button>
                      </span>
                    ))}
                  </div>
                </div>

                {/* Contact Persons */}
                <div className="card" style={{ gridColumn: '1 / -1' }}>
                  <div className="card-header">
                    <h2 className="card-title">Người liên hệ đại diện (Mst_CustomerContact · {contacts.length})</h2>
                  </div>
                  <div className="row" style={{ marginBottom: 10 }}>
                    <input
                      style={{ maxWidth: 220 }}
                      placeholder="Mã KH liên hệ (VD: KH0002)"
                      value={newContact.customerCodeSysContact}
                      onChange={(e) => setNewContact({ ...newContact, customerCodeSysContact: e.target.value })}
                    />
                    <input
                      style={{ flex: 1, minWidth: 200 }}
                      placeholder="Họ tên người liên hệ..."
                      value={newContact.mcc_CustomerName}
                      onChange={(e) => setNewContact({ ...newContact, mcc_CustomerName: e.target.value })}
                    />
                    <button
                      type="button"
                      className="btn sm"
                      onClick={() => {
                        if (!newContact.mcc_CustomerName.trim() && !newContact.customerCodeSysContact.trim()) return
                        runChild(
                          () =>
                            api.customerContactAdd({
                              customerCodeSys: customerCode,
                              customerCodeSysContact: newContact.customerCodeSysContact.trim() || `CT_${Date.now().toString().slice(-5)}`,
                              mcc_CustomerName: newContact.mcc_CustomerName.trim() || newContact.customerCodeSysContact.trim(),
                            }),
                          'Đã thêm người liên hệ.'
                        ).then(() => setNewContact({ customerCodeSysContact: '', mcc_CustomerName: '' }))
                      }}
                    >
                      + Thêm liên hệ
                    </button>
                  </div>
                  <div className="table-wrap" data-no-row-detail="true">
                    <table>
                      <thead>
                        <tr>
                          <th>Mã liên hệ</th>
                          <th>Họ tên người liên hệ</th>
                          <th>Trạng thái</th>
                          <th>Cập nhật</th>
                          <th style={{ width: 80 }}>Thao tác</th>
                        </tr>
                      </thead>
                      <tbody>
                        {contacts.length === 0 && (
                          <tr>
                            <td colSpan={5} className="muted center">Chưa có người liên hệ phụ.</td>
                          </tr>
                        )}
                        {contacts.map((ct) => (
                          <tr key={ct.id}>
                            <td className="mono">{ct.customerCodeSysContact || ct.mcc_CustomerCode || '—'}</td>
                            <td><b>{ct.mcc_CustomerName || ct.contactName || '—'}</b></td>
                            <td><StatusBadge value={ct.flagActive || '1'} /></td>
                            <td className="mono">{ct.logLUDTimeUTC || '—'}</td>
                            <td>
                              <button
                                type="button"
                                className="btn danger xs"
                                onClick={() => runChild(() => api.customerContactDel(ct.id), 'Đã xóa người liên hệ.')}
                              >
                                Xóa
                              </button>
                            </td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </div>

                {sales.length > 0 && (
                  <div className="card" style={{ gridColumn: '1 / -1' }}>
                    <div className="card-header">
                      <h2 className="card-title">Doanh số &amp; Thưởng theo tháng (Customer_Sales · {sales.length})</h2>
                    </div>
                    <div className="table-wrap" data-no-row-detail="true">
                      <table>
                        <thead>
                          <tr>
                            <th>Tháng</th>
                            <th className="right">Doanh số Cấp 0</th>
                            <th className="right">Thưởng Cấp 0</th>
                            <th className="right">Doanh số Cấp 1</th>
                            <th className="right">Thưởng Cấp 1</th>
                          </tr>
                        </thead>
                        <tbody>
                          {sales.map((s) => (
                            <tr key={s.id}>
                              <td className="mono">{s.month}</td>
                              <td className="right mono">{fmtNum(s.salesLevel0)}</td>
                              <td className="right mono">{fmtNum(s.valAwardLevel0)}</td>
                              <td className="right mono">{fmtNum(s.salesLevel1)}</td>
                              <td className="right mono">{fmtNum(s.valAwardLevel1)}</td>
                            </tr>
                          ))}
                        </tbody>
                      </table>
                    </div>
                  </div>
                )}
              </div>
            )}

            {/* ── TAB 2: ETICKET & TICKET (Bấm nhảy thẳng sang /etickets/:id) ── */}
            {tab === 'tickets' && (
              <>
                <div className="card">
                  <div className="card-header">
                    <h2 className="card-title">Danh sách eTicket Đa kênh ({etTickets.length})</h2>
                    <button
                      type="button"
                      className="btn sm"
                      onClick={() => {
                        const params = new URLSearchParams({
                          createFor: c.customerCode || '',
                          name: c.customerName || '',
                          phone: c.phone || '',
                          email: c.email || '',
                        })
                        nav(`/etickets/new?${params.toString()}`)
                      }}
                    >
                      + Tạo eTicket cho Khách này
                    </button>
                  </div>
                  <div className="table-wrap" data-no-row-detail="true">
                    <table>
                      <thead>
                        <tr>
                          <th>Mã eTicket</th>
                          <th>Tiêu đề yêu cầu</th>
                          <th>Loại</th>
                          <th>Ưu tiên</th>
                          <th>Chuyên viên</th>
                          <th>Trạng thái</th>
                          <th>Hạn SLA</th>
                        </tr>
                      </thead>
                      <tbody>
                        {etTickets.length === 0 && (
                          <tr>
                            <td colSpan={7} className="muted center" style={{ padding: 22 }}>
                              Khách hàng chưa có phiếu eTicket nào.
                            </td>
                          </tr>
                        )}
                        {etTickets.map((t) => (
                          <tr
                            key={t.ticketID}
                            {...clickableRowProps(
                              () => nav(`/etickets/${encodeURIComponent(t.ticketID)}`),
                              `Mở eTicket ${t.ticketID}`
                            )}
                          >
                            <td className="mono">
                              <Link
                                to={`/etickets/${encodeURIComponent(t.ticketID)}`}
                                className="sky-id-link mono"
                                onClick={(e) => e.stopPropagation()}
                              >
                                {t.ticketID}
                              </Link>
                            </td>
                            <td>
                              <b>{t.ticketName}</b>
                              {t.flagOutOfDate && <span className="badge danger" style={{ marginLeft: 8 }}>Quá hạn</span>}
                            </td>
                            <td>{t.ticketType}</td>
                            <td><StatusBadge value={t.ticketPriority} /></td>
                            <td>{t.agentName || t.agentCode || '—'}</td>
                            <td><StatusBadge value={t.ticketStatus} /></td>
                            <td className="mono">{t.ticketDeadline ? String(t.ticketDeadline).slice(0, 16) : '—'}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </div>

                <div className="card">
                  <div className="card-header">
                    <h2 className="card-title">Phiếu hỗ trợ nhanh ({legacyTickets.length})</h2>
                  </div>
                  <div className="table-wrap" data-no-row-detail="true">
                    <table>
                      <thead>
                        <tr>
                          <th>Mã phiếu</th>
                          <th>Tiêu đề</th>
                          <th>Danh mục</th>
                          <th>Ưu tiên</th>
                          <th>Chuyên viên</th>
                          <th>Trạng thái</th>
                          <th>Ngày tạo</th>
                        </tr>
                      </thead>
                      <tbody>
                        {legacyTickets.length === 0 && (
                          <tr>
                            <td colSpan={7} className="muted center" style={{ padding: 18 }}>
                              Không có phiếu hỗ trợ nhanh.
                            </td>
                          </tr>
                        )}
                        {legacyTickets.map((t) => (
                          <tr
                            key={t.id}
                            {...clickableRowProps(
                              () => nav(`/etickets?tab=legacy&legacyId=${t.id}&q=${encodeURIComponent(t.code)}`),
                              `Mở phiếu ${t.code}`
                            )}
                          >
                            <td className="mono"><b>{t.code}</b></td>
                            <td>{t.subject}</td>
                            <td>{t.category || '—'}</td>
                            <td><StatusBadge value={t.priority} /></td>
                            <td>{t.agent || '—'}</td>
                            <td><span className="badge info">{t.status}</span></td>
                            <td className="mono">{fmtDateTime(t.createdAt)}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </div>
              </>
            )}

            {/* ── TAB 3: CUỘC GỌI & HỘI THOẠI OMNI (CallLog + Conversation) ── */}
            {tab === 'omni' && (
              <div className="c360-grid-2">
                <div className="card">
                  <div className="card-header">
                    <h2 className="card-title">Nhật ký Cuộc gọi Tổng đài ({calls.length})</h2>
                    <Link to={`/calls?phone=${encodeURIComponent(c.phone || '')}`} className="btn ghost xs">
                      Mở Tổng đài →
                    </Link>
                  </div>
                  <div className="table-wrap" data-no-row-detail="true">
                    <table>
                      <thead>
                        <tr>
                          <th>Hướng</th>
                          <th>SĐT</th>
                          <th>Kết quả</th>
                          <th>Thời lượng</th>
                          <th>Ghi chú</th>
                          <th>Thời gian</th>
                        </tr>
                      </thead>
                      <tbody>
                        {calls.length === 0 && (
                          <tr>
                            <td colSpan={6} className="muted center" style={{ padding: 20 }}>Chưa có lịch sử cuộc gọi.</td>
                          </tr>
                        )}
                        {calls.map((call) => (
                          <tr key={call.id}>
                            <td><span className="pill">{call.direction}</span></td>
                            <td className="mono">{call.phoneNumber}</td>
                            <td><StatusBadge value={call.outcome} /></td>
                            <td className="mono">{call.durationSeconds}s</td>
                            <td>{call.note || '—'}</td>
                            <td className="mono">{fmtDateTime(call.startedAt)}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </div>

                <div className="card">
                  <div className="card-header">
                    <h2 className="card-title">Hội thoại Đa kênh Omni ({conversations.length})</h2>
                    <Link to="/calls" className="btn ghost xs">Xem tất cả →</Link>
                  </div>
                  <div className="table-wrap" data-no-row-detail="true">
                    <table>
                      <thead>
                        <tr>
                          <th>Mã HT</th>
                          <th>Tiêu đề hội thoại</th>
                          <th>Kênh</th>
                          <th>Tóm tắt tin cuối</th>
                          <th>Hạn xử lý</th>
                        </tr>
                      </thead>
                      <tbody>
                        {conversations.length === 0 && (
                          <tr>
                            <td colSpan={5} className="muted center" style={{ padding: 20 }}>Chưa có hội thoại OmniChannel.</td>
                          </tr>
                        )}
                        {conversations.map((cv) => (
                          <tr key={cv.id}>
                            <td className="mono">#{cv.id}</td>
                            <td><b>{cv.title || 'Hội thoại CSKH'}</b></td>
                            <td><span className="pill">Kênh #{cv.channelId}</span></td>
                            <td>{cv.lastMessageSumary || '—'}</td>
                            <td className="mono">{cv.deadline || '—'}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </div>
              </div>
            )}

            {/* ── TAB 4: XE (VIN) & ĐƠN DỊCH VỤ (CarCustomerV20 + SerRo + ProductServiceOrder) ── */}
            {tab === 'cars' && (
              <>
                <div className="card">
                  <div className="card-header">
                    <h2 className="card-title">Danh sách Xe khách hàng (Car_Car · {cars.length})</h2>
                    <button type="button" className="btn ghost xs" onClick={() => setShowAddCar((v) => !v)}>
                      <Plus size={12} /> {showAddCar ? 'Đóng' : 'Thêm xe'}
                    </button>
                  </div>

                  {showAddCar && (
                    <div className="et-inline-panel" style={{ marginBottom: 12, marginTop: 0 }}>
                      <div className="form-grid" style={{ marginBottom: 10 }}>
                        <div>
                          <label>Biển số xe *</label>
                          <input
                            value={newCar.plateNo}
                            placeholder="30K-888.88"
                            onChange={(e) => setNewCar({ ...newCar, plateNo: e.target.value })}
                          />
                        </div>
                        <div>
                          <label>Số khung (VIN)</label>
                          <input
                            value={newCar.vin}
                            placeholder="RLHFE123456789009"
                            onChange={(e) => setNewCar({ ...newCar, vin: e.target.value })}
                          />
                        </div>
                        <div>
                          <label>Hãng xe</label>
                          <input
                            value={newCar.brandCode}
                            onChange={(e) => setNewCar({ ...newCar, brandCode: e.target.value })}
                          />
                        </div>
                        <div>
                          <label>Dòng xe / Model</label>
                          <input
                            value={newCar.productGrpName}
                            placeholder="Hyundai Tucson Turbo"
                            onChange={(e) => setNewCar({ ...newCar, productGrpName: e.target.value })}
                          />
                        </div>
                        <div>
                          <label>Màu sắc</label>
                          <input
                            value={newCar.colorName}
                            placeholder="Trắng ngọc trai"
                            onChange={(e) => setNewCar({ ...newCar, colorName: e.target.value })}
                          />
                        </div>
                      </div>
                      <div className="row" style={{ justifyContent: 'flex-end' }}>
                        <button type="button" className="btn gray xs" onClick={() => setShowAddCar(false)}>Hủy</button>
                        <button
                          type="button"
                          className="btn xs"
                          onClick={() => {
                            if (!newCar.plateNo.trim()) return flash(false, 'Vui lòng nhập Biển số xe.')
                            const plateSys = `CAR_${newCar.plateNo.replace(/[^A-Za-z0-9]/g, '').toUpperCase()}_${Date.now().toString().slice(-3)}`
                            runChild(
                              () =>
                                api.carCreate({
                                  plateNoSys: plateSys,
                                  customerCodeSys: customerCode,
                                  plateNo: newCar.plateNo.trim(),
                                  vin: newCar.vin.trim() || null,
                                  brandCode: newCar.brandCode.trim() || 'HYUNDAI',
                                  productGrpName: newCar.productGrpName.trim() || null,
                                  colorName: newCar.colorName.trim() || null,
                                  flagActive: '1',
                                }),
                              `Đã thêm xe ${newCar.plateNo.trim()}.`
                            ).then(() => {
                              setNewCar({ plateNo: '', vin: '', brandCode: 'HYUNDAI', productGrpName: '', colorName: '' })
                              setShowAddCar(false)
                            })
                          }}
                        >
                          Lưu thông tin xe
                        </button>
                      </div>
                    </div>
                  )}

                  <div className="table-wrap" data-no-row-detail="true">
                    <table>
                      <thead>
                        <tr>
                          <th>Biển số</th>
                          <th>Số khung (VIN)</th>
                          <th>Hiệu xe / Dòng xe</th>
                          <th>Màu sắc</th>
                          <th>Số máy</th>
                          <th>Hạn bảo hành</th>
                          <th>Trạng thái</th>
                        </tr>
                      </thead>
                      <tbody>
                        {cars.length === 0 && (
                          <tr>
                            <td colSpan={7} className="muted center" style={{ padding: 20 }}>Chưa có thông tin xe liên kết.</td>
                          </tr>
                        )}
                        {cars.map((car) => (
                          <tr key={car.id || car.plateNoSys}>
                            <td className="mono"><b>{car.plateNo || car.plateNoSys}</b></td>
                            <td className="mono">{car.vin || '—'}</td>
                            <td>{car.brandCode || ''} {car.productGrpName || car.productName || '—'}</td>
                            <td>{car.colorName || car.colorCode || '—'}</td>
                            <td className="mono">{car.engineNo || '—'}</td>
                            <td className="mono">{car.warrantyDate || '—'}</td>
                            <td><StatusBadge value={car.flagActive || '1'} /></td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </div>

                <div className="c360-grid-2">
                  <div className="card">
                    <div className="card-header">
                      <h2 className="card-title">Lệnh sửa chữa &amp; Dịch vụ (Ser_RO · {orders.length})</h2>
                    </div>
                    <div className="table-wrap" data-no-row-detail="true">
                      <table>
                        <thead>
                          <tr>
                            <th>Mã lệnh RO</th>
                            <th>Biển số</th>
                            <th>Trạng thái</th>
                            <th>Ghi chú dịch vụ</th>
                          </tr>
                        </thead>
                        <tbody>
                          {orders.length === 0 && (
                            <tr>
                              <td colSpan={4} className="muted center" style={{ padding: 18 }}>Chưa có lệnh sửa chữa RO.</td>
                            </tr>
                          )}
                          {orders.map((ro) => (
                            <tr key={ro.id || ro.roNoSys}>
                              <td className="mono"><b>{ro.roNoSys}</b></td>
                              <td className="mono">{ro.plateNoSys}</td>
                              <td><StatusBadge value={ro.roStatus} /></td>
                              <td>{ro.remark || '—'}</td>
                            </tr>
                          ))}
                        </tbody>
                      </table>
                    </div>
                  </div>

                  <div className="card">
                    <div className="card-header">
                      <h2 className="card-title">Sản phẩm &amp; Serial Bảo hành (Prd_ProductID · {productIds.length})</h2>
                    </div>
                    <div className="table-wrap" data-no-row-detail="true">
                      <table>
                        <thead>
                          <tr>
                            <th>Mã Serial / ProductID</th>
                            <th>Đặc tính (Spec)</th>
                            <th>Số lô</th>
                            <th>Hạn bảo hành</th>
                            <th>Trạng thái</th>
                          </tr>
                        </thead>
                        <tbody>
                          {productIds.length === 0 && (
                            <tr>
                              <td colSpan={5} className="muted center" style={{ padding: 18 }}>Chưa có Serial sản phẩm gắn với khách hàng.</td>
                            </tr>
                          )}
                          {productIds.map((p) => (
                            <tr key={p.id || p.productID}>
                              <td className="mono"><b>{p.productID}</b></td>
                              <td>{p.ms_SpecName || p.specCode || '—'}</td>
                              <td className="mono">{p.lotNo || '—'}</td>
                              <td className="mono">{p.warrantyExpiredDate || '—'}</td>
                              <td><StatusBadge value={p.productIDStatus || '1'} /></td>
                            </tr>
                          ))}
                        </tbody>
                      </table>
                    </div>
                  </div>
                </div>
              </>
            )}

            {/* ── TAB 5: HÓA ĐƠN & KHẢO SÁT (InvoiceTempPaymentExt + CpnSurveyTicket) ── */}
            {tab === 'invoices' && (
              <>
                <div className="c360-grid-2">
                  <div className="card">
                    <div className="card-header">
                      <h2 className="card-title">Lệnh thanh toán (Pmt_PaymentOrder · {paymentOrders.length})</h2>
                    </div>
                    <div className="table-wrap" data-no-row-detail="true">
                      <table>
                        <thead>
                          <tr>
                            <th>Mã lệnh TT</th>
                            <th>Số đơn</th>
                            <th>Phương thức</th>
                            <th className="right">Số tiền</th>
                            <th>Trạng thái</th>
                          </tr>
                        </thead>
                        <tbody>
                          {paymentOrders.length === 0 && (
                            <tr>
                              <td colSpan={5} className="muted center" style={{ padding: 18 }}>Chưa có lệnh thanh toán.</td>
                            </tr>
                          )}
                          {paymentOrders.map((po) => (
                            <tr key={po.id || po.pmtOrdNoSys}>
                              <td className="mono"><b>{po.pmtOrdNoSys}</b></td>
                              <td className="mono">{po.orderNoSys || '—'}</td>
                              <td>{po.pmtMethodType || po.pmtPayGateOSCode || '—'}</td>
                              <td className="right mono"><b>{fmtNum(po.pmtVal)} {po.currencyCode || 'VND'}</b></td>
                              <td><StatusBadge value={po.pmtStatus} /></td>
                            </tr>
                          ))}
                        </tbody>
                      </table>
                    </div>
                  </div>

                  <div className="card">
                    <div className="card-header">
                      <h2 className="card-title">Chi tiết Hóa đơn (OS_Invoice_InvoiceTempDtl · {invoices.length})</h2>
                    </div>
                    <div className="table-wrap" data-no-row-detail="true">
                      <table>
                        <thead>
                          <tr>
                            <th>Số HĐ</th>
                            <th>Hàng hóa / Dịch vụ</th>
                            <th className="right">SL</th>
                            <th className="right">Thành tiền</th>
                            <th className="right">Thuế VAT</th>
                          </tr>
                        </thead>
                        <tbody>
                          {invoices.length === 0 && (
                            <tr>
                              <td colSpan={5} className="muted center" style={{ padding: 18 }}>Chưa có chi tiết hóa đơn.</td>
                            </tr>
                          )}
                          {invoices.map((inv) => (
                            <tr key={inv.id}>
                              <td className="mono"><b>{inv.invoiceCode}</b></td>
                              <td>{inv.specName || inv.productName || '—'}</td>
                              <td className="right mono">{inv.qty}</td>
                              <td className="right mono">{fmtNum(inv.valInvoice)}</td>
                              <td className="right mono">{fmtNum(inv.valTax)}</td>
                            </tr>
                          ))}
                        </tbody>
                      </table>
                    </div>
                  </div>
                </div>

                <div className="card">
                  <div className="card-header">
                    <h2 className="card-title">Kết quả Khảo sát &amp; CSAT (CpnSurveyTicket &amp; CSAT · {surveys.length + csatResponses.length})</h2>
                  </div>
                  <div className="table-wrap" data-no-row-detail="true">
                    <table>
                      <thead>
                        <tr>
                          <th>Nguồn</th>
                          <th>Mã phiếu / Chiến dịch</th>
                          <th>Tiêu chí / Câu hỏi</th>
                          <th>Phản hồi / Điểm đánh giá</th>
                          <th>Thời gian phản hồi</th>
                        </tr>
                      </thead>
                      <tbody>
                        {surveys.length === 0 && csatResponses.length === 0 && (
                          <tr>
                            <td colSpan={5} className="muted center" style={{ padding: 20 }}>Chưa có phản hồi khảo sát từ khách hàng này.</td>
                          </tr>
                        )}
                        {surveys.map((sv) => (
                          <tr key={`et-sv-${sv.id}`}>
                            <td><span className="badge primary">CpnSurvey</span></td>
                            <td className="mono">
                              <Link to={`/etickets/${encodeURIComponent(sv.ticketID)}`} className="sky-id-link mono">
                                {sv.ticketID}
                              </Link>{' '}
                              <span className="muted">({sv.cpnSvTicketCode})</span>
                            </td>
                            <td>{sv.colCaption || sv.colCode}</td>
                            <td><b>{sv.colValue || '—'}</b></td>
                            <td className="mono">{sv.respondDTimeUTC || sv.createDTimeUTC || '—'}</td>
                          </tr>
                        ))}
                        {csatResponses.map((cs) => (
                          <tr key={`csat-${cs.id}`}>
                            <td><span className="badge info">CSAT</span></td>
                            <td className="mono">{cs.code || `#${cs.ticketId}`}</td>
                            <td>Đánh giá hài lòng sau hỗ trợ</td>
                            <td><b>{cs.score ? `${cs.score}/5 ★` : 'Chưa chấm'}</b> {cs.comment ? `— ${cs.comment}` : ''}</td>
                            <td className="mono">{fmtDateTime(cs.respondedAt || cs.createdAt)}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </div>
              </>
            )}

            {/* ── TAB 6: QUAN HỆ KHÁCH HÀNG (CustomerRelation) ── */}
            {tab === 'relations' && (
              <div className="c360-grid-2">
                {/* Groups */}
                <div className="card">
                  <div className="card-header">
                    <h2 className="card-title">Nhóm Khách hàng (Mst_CustomerInCustomerGroup · {groups.length})</h2>
                  </div>
                  <div className="row" style={{ marginBottom: 10 }}>
                    <input
                      style={{ width: 130 }}
                      placeholder="Mã nhóm"
                      value={newGroup.customerGrpCode}
                      onChange={(e) => setNewGroup({ ...newGroup, customerGrpCode: e.target.value })}
                    />
                    <input
                      style={{ flex: 1 }}
                      placeholder="Tên nhóm..."
                      value={newGroup.mcg_CustomerGrpName}
                      onChange={(e) => setNewGroup({ ...newGroup, mcg_CustomerGrpName: e.target.value })}
                    />
                    <button
                      type="button"
                      className="btn sm"
                      onClick={() => {
                        if (!newGroup.customerGrpCode.trim()) return
                        runChild(
                          () =>
                            api.customerInGroupAdd({
                              customerCodeSys: customerCode,
                              customerGrpCode: newGroup.customerGrpCode.trim(),
                              mc_CustomerName: c.customerName,
                              mcg_CustomerGrpName: newGroup.mcg_CustomerGrpName.trim() || newGroup.customerGrpCode.trim(),
                            }),
                          'Đã gán nhóm khách hàng.'
                        )
                      }}
                    >
                      + Gán nhóm
                    </button>
                  </div>
                  <div className="row" style={{ gap: 6 }}>
                    {groups.length === 0 && <span className="muted">Chưa phân nhóm.</span>}
                    {groups.map((g) => (
                      <span key={g.id} className="badge primary">
                        {g.mcg_CustomerGrpName || g.customerGrpCode}
                        <button
                          type="button"
                          style={{ border: 'none', background: 'none', cursor: 'pointer', color: 'inherit', marginLeft: 4 }}
                          onClick={() => runChild(() => api.customerInGroupDel(g.id), 'Đã gỡ nhóm khách hàng.')}
                        >
                          ×
                        </button>
                      </span>
                    ))}
                  </div>
                </div>

                {/* Areas */}
                <div className="card">
                  <div className="card-header">
                    <h2 className="card-title">Khu vực / Địa bàn (Mst_CustomerInArea · {areas.length})</h2>
                  </div>
                  <div className="row" style={{ marginBottom: 10 }}>
                    <input
                      style={{ width: 130 }}
                      placeholder="Mã khu vực"
                      value={newArea.areaCode}
                      onChange={(e) => setNewArea({ ...newArea, areaCode: e.target.value })}
                    />
                    <input
                      style={{ flex: 1 }}
                      placeholder="Tên khu vực..."
                      value={newArea.areaName}
                      onChange={(e) => setNewArea({ ...newArea, areaName: e.target.value })}
                    />
                    <button
                      type="button"
                      className="btn sm"
                      onClick={() => {
                        if (!newArea.areaCode.trim()) return
                        runChild(
                          () =>
                            api.customerInAreaAdd({
                              customerCodeSys: customerCode,
                              areaCode: newArea.areaCode.trim(),
                              customerName: c.customerName,
                              areaName: newArea.areaName.trim() || newArea.areaCode.trim(),
                            }),
                          'Đã gán khu vực.'
                        )
                      }}
                    >
                      + Gán khu vực
                    </button>
                  </div>
                  <div className="row" style={{ gap: 6 }}>
                    {areas.length === 0 && <span className="muted">Chưa gán khu vực.</span>}
                    {areas.map((a) => (
                      <span key={a.id} className="badge info">
                        {a.areaName || a.areaCode}
                        <button
                          type="button"
                          style={{ border: 'none', background: 'none', cursor: 'pointer', color: 'inherit', marginLeft: 4 }}
                          onClick={() => runChild(() => api.customerInAreaDel(a.id), 'Đã gỡ khu vực.')}
                        >
                          ×
                        </button>
                      </span>
                    ))}
                  </div>
                </div>

                {/* Partner Types */}
                <div className="card">
                  <div className="card-header">
                    <h2 className="card-title">Phân loại Đối tác (Mst_CustomerInPartnerType · {partnerTypes.length})</h2>
                  </div>
                  <div className="row" style={{ marginBottom: 10 }}>
                    <input
                      style={{ width: 130 }}
                      placeholder="Mã đối tác"
                      value={newPartner.partnerType}
                      onChange={(e) => setNewPartner({ ...newPartner, partnerType: e.target.value })}
                    />
                    <input
                      style={{ flex: 1 }}
                      placeholder="Tên loại đối tác..."
                      value={newPartner.mpt_PartnerTypeName}
                      onChange={(e) => setNewPartner({ ...newPartner, mpt_PartnerTypeName: e.target.value })}
                    />
                    <button
                      type="button"
                      className="btn sm"
                      onClick={() => {
                        if (!newPartner.partnerType.trim()) return
                        runChild(
                          () =>
                            api.customerInPartnerTypeAdd({
                              customerCodeSys: customerCode,
                              partnerType: newPartner.partnerType.trim(),
                              mc_CustomerName: c.customerName,
                              mpt_PartnerTypeName: newPartner.mpt_PartnerTypeName.trim() || newPartner.partnerType.trim(),
                            }),
                          'Đã gán loại đối tác.'
                        )
                      }}
                    >
                      + Gán đối tác
                    </button>
                  </div>
                  <div className="row" style={{ gap: 6 }}>
                    {partnerTypes.length === 0 && <span className="muted">Chưa gán phân loại đối tác.</span>}
                    {partnerTypes.map((pt) => (
                      <span key={pt.id} className="badge warning">
                        {pt.mpt_PartnerTypeName || pt.partnerType}
                        <button
                          type="button"
                          style={{ border: 'none', background: 'none', cursor: 'pointer', color: 'inherit', marginLeft: 4 }}
                          onClick={() => runChild(() => api.customerInPartnerTypeDel(pt.id), 'Đã gỡ phân loại đối tác.')}
                        >
                          ×
                        </button>
                      </span>
                    ))}
                  </div>
                </div>

                {/* Org-Person Links */}
                <div className="card">
                  <div className="card-header">
                    <h2 className="card-title">Liên kết Tổ chức — Cá nhân (Customer_InCustomerV20 · {orgLinks.length})</h2>
                  </div>
                  <div className="table-wrap" data-no-row-detail="true">
                    <table>
                      <thead>
                        <tr>
                          <th>Tổ chức</th>
                          <th>Cá nhân</th>
                          <th>Vai trò</th>
                          <th>SĐT</th>
                        </tr>
                      </thead>
                      <tbody>
                        {orgLinks.length === 0 && (
                          <tr>
                            <td colSpan={4} className="muted center">Chưa có liên kết tổ chức/cá nhân.</td>
                          </tr>
                        )}
                        {orgLinks.map((lk) => (
                          <tr key={lk.id}>
                            <td>{lk.orgName || lk.customerCodeSysOrg}</td>
                            <td>{lk.personName || lk.customerCodeSysPerson}</td>
                            <td>{lk.relationRole || '—'}</td>
                            <td className="mono">{lk.phoneNo || '—'}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </div>

                {/* Audit History */}
                <div className="card" style={{ gridColumn: '1 / -1' }}>
                  <div className="card-header">
                    <h2 className="card-title">Lịch sử thay đổi Hồ sơ (Mst_CustomerHist · {history.length})</h2>
                  </div>
                  <div className="table-wrap" data-no-row-detail="true">
                    <table>
                      <thead>
                        <tr>
                          <th>Thời điểm</th>
                          <th>Người thực hiện</th>
                          <th>Nội dung ghi nhận</th>
                        </tr>
                      </thead>
                      <tbody>
                        {history.length === 0 && (
                          <tr>
                            <td colSpan={3} className="muted center">Chưa có bản ghi lịch sử chỉnh sửa.</td>
                          </tr>
                        )}
                        {history.map((h) => (
                          <tr key={h.id}>
                            <td className="mono">{h.luDTimeUTC || h.logLUDTimeUTC || '—'}</td>
                            <td>{h.luByName || h.luBy || 'system'}</td>
                            <td className="mono" style={{ fontSize: 12 }}>{h.jsonCustomerInfoHist || '—'}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </div>
              </div>
            )}
          </>
        )}
      </div>
    </div>
  )
}
