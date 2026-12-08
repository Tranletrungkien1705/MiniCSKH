/**
 * CustomersPage.jsx — Quản lý Hồ sơ Khách hàng 360° hợp nhất.
 * Hỗ trợ tìm kiếm đa tiêu chí, thêm/sửa thông tin, xuất CSV/Excel và xem chi tiết 360° (SĐT, Email, Liên hệ, eTicket, Cuộc gọi).
 */
import React, { useEffect, useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { api, downloadCsv, exportRowsToCsv, fmtDateTime } from '../api'
import { Flash, Modal, Pager, StatusBadge, clickableRowProps } from '../components/UiKit'

/** Trang quản trị Khách hàng 360° */
export default function CustomersPage() {
  const [sp] = useSearchParams()
  const initialQ = sp.get('q') || ''
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [filter, setFilter] = useState({ q: initialQ, status: '', page: 1, pageSize: 15 })
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)
  const [editModal, setEditModal] = useState(null) // null | { mode: 'create'|'edit', row }
  const [view360Code, setView360Code] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4500) }

  const load = async (f = filter) => {
    setLoading(true)
    try {
      const r = await api.customers({ q: f.q, status: f.status, page: f.page, pageSize: f.pageSize })
      setRows(r.items)
      setTotal(r.total)
    } catch (e) { flash(false, e.message) }
    finally { setLoading(false) }
  }

  useEffect(() => { load(filter) }, [filter.page])

  const remove = async (row) => {
    if (!window.confirm(`Xóa khách hàng "${row.customerName}" (${row.customerCode})?`)) return
    try {
      await api.customerDelete(row.customerCode)
      flash(true, `Đã xóa khách hàng ${row.customerCode}.`)
      load(filter)
    } catch (e) { flash(false, e.message) }
  }

  return (
    <div>
      <div className="card">
        <div className="card-header">
          <div>
            <h2 className="card-title">Quản lý Hồ sơ Khách hàng 360°</h2>
            <div className="muted">Hồ sơ khách hàng hợp nhất · Đa dòng SĐT / Email / Người liên hệ · Lịch sử Ticket & Cuộc gọi</div>
          </div>
          <div className="row">
            <button type="button" className="btn ghost sm" onClick={() => api.exportTableXlsx({
              title: 'Danh sách Khách hàng 360°',
              sheetName: 'KhachHang360',
              fileName: 'khach-hang-minicskh.xlsx',
              columns: [
                { header: 'Mã KH', key: 'customerCode', width: 16 },
                { header: 'Tên khách hàng', key: 'customerName', width: 28 },
                { header: 'SĐT', key: 'phone', width: 15 },
                { header: 'Email', key: 'email', width: 24 },
                { header: 'Địa chỉ', key: 'address', width: 32 },
                { header: 'Trạng thái', key: 'statusText', width: 15 }
              ],
              rows
            }).catch(e => flash(false, e.message))}>Xuất Excel (.xlsx)</button>
            <button type="button" className="btn ghost sm" onClick={() => api.exportTablePdf({
              title: 'DANH SÁCH KHÁCH HÀNG 360°',
              subtitle: `Tổng ${rows.length} khách hàng hiển thị`,
              fileName: 'khach-hang-minicskh.pdf',
              columns: [
                { header: 'Mã KH', key: 'customerCode', width: 14 },
                { header: 'Tên khách hàng', key: 'customerName', width: 24 },
                { header: 'SĐT', key: 'phone', width: 14 },
                { header: 'Email', key: 'email', width: 20 },
                { header: 'Địa chỉ', key: 'address', width: 26 }
              ],
              rows
            }).catch(e => flash(false, e.message))}>In / Tải PDF</button>
            <button type="button" className="btn ghost sm" onClick={() => exportRowsToCsv('khach-hang-minicskh.csv', rows)}>Xuất CSV</button>
            <button type="button" className="btn sm" onClick={() => setEditModal({
              mode: 'create',
              row: { customerCode: `KH${Date.now().toString().slice(-6)}`, customerName: '', phone: '', email: '', address: '', status: 1 }
            })}>+ Thêm Khách hàng</button>
          </div>
        </div>

        <Flash msg={msg} onClose={() => setMsg(null)} />

        <div className="filter-bar">
          <div className="f-item" style={{ minWidth: 240 }}>
            <label>Từ khóa (Mã / Tên / SĐT / Email)</label>
            <input
              value={filter.q}
              onChange={e => setFilter({ ...filter, q: e.target.value })}
              onKeyDown={e => e.key === 'Enter' && load({ ...filter, page: 1 })}
              placeholder="Nhập mã KH, tên, SĐT..."
            />
          </div>
          <div className="f-item">
            <label>Trạng thái</label>
            <select value={filter.status} onChange={e => setFilter({ ...filter, status: e.target.value })}>
              <option value="">Tất cả</option>
              <option value="1">Hoạt động (1)</option>
              <option value="0">Ngưng hoạt động (0)</option>
            </select>
          </div>
          <button type="button" className="btn sm" onClick={() => { const nf = { ...filter, page: 1 }; setFilter(nf); load(nf) }}>Tìm kiếm</button>
          <button type="button" className="btn gray sm" onClick={() => { const nf = { q: '', status: '', page: 1, pageSize: 15 }; setFilter(nf); load(nf) }}>Làm mới</button>
        </div>

        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Mã KH</th>
                <th>Tên khách hàng</th>
                <th>SĐT</th>
                <th>Email</th>
                <th>Địa chỉ</th>
                <th>Trạng thái</th>
                <th>Ngày tạo</th>
                <th>Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {loading && <tr><td colSpan={8} className="center muted" style={{ padding: 20 }}>Đang tải...</td></tr>}
              {!loading && rows.length === 0 && <tr><td colSpan={8} className="center muted" style={{ padding: 20 }}>Chưa có khách hàng nào.</td></tr>}
              {!loading && rows.map(r => (
                <tr key={r.customerCode} {...clickableRowProps(() => setView360Code(r.customerCode), `Xem hồ sơ 360 của ${r.customerName}`)}>
                  <td className="mono"><b>{r.customerCode}</b></td>
                  <td><b>{r.customerName}</b></td>
                  <td className="mono">{r.phone || '—'}</td>
                  <td>{r.email || '—'}</td>
                  <td>{r.address || '—'}</td>
                  <td><StatusBadge value={String(r.status)} /></td>
                  <td>{fmtDateTime(r.createdDate)}</td>
                  <td>
                    <div className="row">
                      <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); setView360Code(r.customerCode) }}>Hồ sơ 360°</button>
                      <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); setEditModal({ mode: 'edit', row: r }) }}>Sửa</button>
                      <button type="button" className="btn danger xs" onClick={e => { e.stopPropagation(); remove(r) }}>Xóa</button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
        <Pager
          page={filter.page}
          pageSize={filter.pageSize}
          total={total}
          onPage={p => setFilter({ ...filter, page: p })}
          onPageSize={ps => setFilter({ ...filter, pageSize: ps, page: 1 })}
        />
      </div>

      {editModal && (
        <CustomerFormModal
          mode={editModal.mode}
          initial={editModal.row}
          onClose={() => setEditModal(null)}
          onSaved={(saved) => {
            setEditModal(null)
            flash(true, `${editModal.mode === 'create' ? 'Đã tạo' : 'Đã cập nhật'} khách hàng ${saved?.customerCode || ''} thành công!`)
            load(filter)
          }}
        />
      )}

      {view360Code && (
        <Customer360Modal
          customerCode={view360Code}
          onClose={() => setView360Code(null)}
          onEdit={(cust) => {
            setView360Code(null)
            setEditModal({ mode: 'edit', row: cust })
          }}
        />
      )}
    </div>
  )
}

function CustomerFormModal({ mode, initial, onClose, onSaved }) {
  const [form, setForm] = useState({
    customerCode: initial.customerCode || '',
    customerName: initial.customerName || '',
    phone: initial.phone || '',
    email: initial.email || '',
    address: initial.address || '',
    status: initial.status ?? 1,
  })
  const [extraPhones, setExtraPhones] = useState([])
  const [extraEmails, setExtraEmails] = useState([])
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)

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
        status: Number(form.status)
      }
      let res
      if (mode === 'create') {
        res = await api.customerCreate(payload)
        const code = res?.data?.customerCode || payload.customerCode
        for (const p of extraPhones.filter(x => x.phoneNo?.trim())) {
          await api.customerPhoneAdd({ customerCodeSys: code, ctmPhoneNo: p.phoneNo.trim(), flagDefault: p.flagDefault ? '1' : '0' })
        }
        for (const em of extraEmails.filter(x => x.email?.trim())) {
          await api.customerEmailAdd({ customerCodeSys: code, ctmEmail: em.email.trim(), flagDefault: em.flagDefault ? '1' : '0' })
        }
      } else {
        res = await api.customerUpdate(form.customerCode, payload)
      }
      onSaved(res?.data || payload)
    } catch (ex) {
      setErr(ex.message)
    } finally {
      setSaving(false)
    }
  }

  return (
    <Modal
      title={mode === 'create' ? 'Thêm mới Khách hàng' : `Cập nhật Khách hàng ${form.customerCode}`}
      size="wide"
      onClose={onClose}
      footer={
        <>
          <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
          <button type="submit" form="cust-form" className="btn" disabled={saving}>
            {saving ? 'Đang lưu...' : 'Lưu Khách hàng'}
          </button>
        </>
      }
    >
      <form id="cust-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
        <div className="form-grid">
          <div>
            <label htmlFor="cust-code">Mã khách hàng *</label>
            <input
              id="cust-code"
              name="customerCode"
              value={form.customerCode}
              readOnly={mode === 'edit'}
              onChange={e => setForm({ ...form, customerCode: e.target.value })}
              required
            />
          </div>
          <div>
            <label htmlFor="cust-name">Tên khách hàng *</label>
            <input
              id="cust-name"
              name="customerName"
              value={form.customerName}
              onChange={e => setForm({ ...form, customerName: e.target.value })}
              placeholder="Công ty / Cá nhân..."
              required
              autoFocus={mode === 'create'}
            />
          </div>
          <div>
            <label htmlFor="cust-phone">Số điện thoại chính</label>
            <input
              id="cust-phone"
              name="phone"
              value={form.phone}
              onChange={e => setForm({ ...form, phone: e.target.value })}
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
              onChange={e => setForm({ ...form, email: e.target.value })}
              placeholder="contact@example.vn"
            />
          </div>
          <div>
            <label htmlFor="cust-status">Trạng thái</label>
            <select id="cust-status" name="status" value={form.status} onChange={e => setForm({ ...form, status: Number(e.target.value) })}>
              <option value={1}>Hoạt động (1)</option>
              <option value={0}>Ngưng hoạt động (0)</option>
            </select>
          </div>
          <div style={{ gridColumn: '1 / -1' }}>
            <label htmlFor="cust-address">Địa chỉ</label>
            <input
              id="cust-address"
              name="address"
              value={form.address}
              onChange={e => setForm({ ...form, address: e.target.value })}
              placeholder="Số nhà, đường, quận/huyện, tỉnh/thành..."
            />
          </div>
        </div>

        {mode === 'create' && (
          <>
            <div className="section-h">
              <span>Số điện thoại bổ sung</span>
              <button type="button" className="btn ghost xs" onClick={() => setExtraPhones([...extraPhones, { phoneNo: '', flagDefault: false }])}>+ Thêm SĐT</button>
            </div>
            {extraPhones.map((p, i) => (
              <div className="row" key={i} style={{ marginBottom: 6 }}>
                <input placeholder="SĐT bổ sung..." value={p.phoneNo} onChange={e => setExtraPhones(extraPhones.map((x, idx) => idx === i ? { ...x, phoneNo: e.target.value } : x))} />
                <label className="row" style={{ margin: 0, whiteSpace: 'nowrap' }}>
                  <input type="checkbox" checked={p.flagDefault} onChange={e => setExtraPhones(extraPhones.map((x, idx) => idx === i ? { ...x, flagDefault: e.target.checked } : x))} /> Mặc định
                </label>
                <button type="button" className="btn danger xs" onClick={() => setExtraPhones(extraPhones.filter((_, idx) => idx !== i))}>Xóa</button>
              </div>
            ))}

            <div className="section-h">
              <span>Email bổ sung</span>
              <button type="button" className="btn ghost xs" onClick={() => setExtraEmails([...extraEmails, { email: '', flagDefault: false }])}>+ Thêm Email</button>
            </div>
            {extraEmails.map((em, i) => (
              <div className="row" key={i} style={{ marginBottom: 6 }}>
                <input placeholder="Email bổ sung..." value={em.email} onChange={e => setExtraEmails(extraEmails.map((x, idx) => idx === i ? { ...x, email: e.target.value } : x))} />
                <label className="row" style={{ margin: 0, whiteSpace: 'nowrap' }}>
                  <input type="checkbox" checked={em.flagDefault} onChange={e => setExtraEmails(extraEmails.map((x, idx) => idx === i ? { ...x, flagDefault: e.target.checked } : x))} /> Mặc định
                </label>
                <button type="button" className="btn danger xs" onClick={() => setExtraEmails(extraEmails.filter((_, idx) => idx !== i))}>Xóa</button>
              </div>
            ))}
          </>
        )}
      </form>
    </Modal>
  )
}

function Customer360Modal({ customerCode, onClose, onEdit }) {
  const nav = useNavigate()
  const [data, setData] = useState(null)
  const [phones, setPhones] = useState([])
  const [emails, setEmails] = useState([])
  const [contacts, setContacts] = useState([])
  const [newPhone, setNewPhone] = useState('')
  const [newEmail, setNewEmail] = useState('')
  const [newContact, setNewContact] = useState({ contactName: '', phoneNo: '', position: '' })
  const [tab, setTab] = useState('etickets')
  const [err, setErr] = useState('')

  const load = async () => {
    try {
      const [d, ph, em, ct] = await Promise.all([
        api.customer360(customerCode),
        api.customerPhones({ customerCodeSys: customerCode }),
        api.customerEmails({ customerCodeSys: customerCode }),
        api.customerContacts({ customerCodeSys: customerCode }),
      ])
      setData(d)
      setPhones(ph.items || [])
      setEmails(em.items || [])
      setContacts(ct.items || [])
    } catch (e) { setErr(e.message) }
  }

  useEffect(() => { load() }, [customerCode])

  const addPhone = async () => {
    if (!newPhone.trim()) return
    try { await api.customerPhoneAdd({ customerCodeSys: customerCode, ctmPhoneNo: newPhone.trim(), flagDefault: '0' }); setNewPhone(''); load() }
    catch (e) { setErr(e.message) }
  }

  const addEmail = async () => {
    if (!newEmail.trim()) return
    try { await api.customerEmailAdd({ customerCodeSys: customerCode, ctmEmail: newEmail.trim(), flagDefault: '0' }); setNewEmail(''); load() }
    catch (e) { setErr(e.message) }
  }

  const addContact = async () => {
    if (!newContact.contactName.trim()) return
    try {
      await api.customerContactAdd({ customerCodeSys: customerCode, ...newContact })
      setNewContact({ contactName: '', phoneNo: '', position: '' })
      load()
    } catch (e) { setErr(e.message) }
  }

  return (
    <Modal
      title={`Hồ sơ Khách hàng 360° — ${customerCode}`}
      size="xl"
      onClose={onClose}
      footer={data?.customer && (
        <>
          <button
            type="button"
            className="btn ghost sm"
            onClick={() => onEdit?.(data.customer)}
          >
            Sửa hồ sơ
          </button>
          <button
            type="button"
            className="btn ghost sm"
            onClick={() => {
              onClose()
              const params = new URLSearchParams({
                phone: data.customer.phone || '',
                name: data.customer.customerName || ''
              })
              nav(`/calls?${params.toString()}`)
            }}
          >
            Gọi tổng đài (CTI)
          </button>
          <button
            type="button"
            className="btn sm"
            onClick={() => {
              onClose()
              const params = new URLSearchParams({
                createFor: data.customer.customerCode || '',
                name: data.customer.customerName || '',
                phone: data.customer.phone || '',
                email: data.customer.email || ''
              })
              nav(`/etickets?${params.toString()}`)
            }}
          >
            + Tạo eTicket cho Khách này
          </button>
        </>
      )}
    >
      {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
      {!data && !err && <div className="muted">Đang tải hồ sơ 360°...</div>}
      {data && (
        <>
          <div className="dl">
            <div className="dl-item"><span className="k">Mã KH</span><span className="v mono">{data.customer.customerCode}</span></div>
            <div className="dl-item"><span className="k">Tên KH</span><span className="v">{data.customer.customerName}</span></div>
            <div className="dl-item"><span className="k">SĐT chính</span><span className="v mono">{data.customer.phone || '—'}</span></div>
            <div className="dl-item"><span className="k">Email chính</span><span className="v">{data.customer.email || '—'}</span></div>
            <div className="dl-item"><span className="k">Địa chỉ</span><span className="v">{data.customer.address || '—'}</span></div>
            <div className="dl-item"><span className="k">Trạng thái</span><span className="v"><StatusBadge value={String(data.customer.status)} /></span></div>
          </div>

          <div className="tabs">
            <button type="button" className={`tab-btn ${tab === 'etickets' ? 'active' : ''}`} onClick={() => setTab('etickets')}>eTicket ({data.etTickets?.length || 0})</button>
            <button type="button" className={`tab-btn ${tab === 'tickets' ? 'active' : ''}`} onClick={() => setTab('tickets')}>Phiếu nhanh ({data.tickets?.length || 0})</button>
            <button type="button" className={`tab-btn ${tab === 'calls' ? 'active' : ''}`} onClick={() => setTab('calls')}>Cuộc gọi ({data.calls?.length || 0})</button>
            <button type="button" className={`tab-btn ${tab === 'contacts' ? 'active' : ''}`} onClick={() => setTab('contacts')}>Liên hệ, SĐT & Email ({phones.length + emails.length + contacts.length})</button>
          </div>

          {tab === 'etickets' && (
            <div className="table-wrap">
              <table>
                <thead><tr><th>Mã Ticket</th><th>Tiêu đề</th><th>Loại</th><th>Ưu tiên</th><th>Chuyên viên</th><th>Trạng thái</th><th>Hạn</th></tr></thead>
                <tbody>
                  {(data.etTickets || []).length === 0 && <tr><td colSpan={7} className="muted center">Chưa có eTicket.</td></tr>}
                  {(data.etTickets || []).map(t => (
                    <tr key={t.ticketID} {...clickableRowProps(() => { onClose(); nav(`/etickets?ticketId=${encodeURIComponent(t.ticketID)}`) }, `Mở eTicket ${t.ticketID}`)}>
                      <td className="mono"><b>{t.ticketID}</b></td><td>{t.ticketName}</td><td>{t.ticketType}</td>
                      <td><StatusBadge value={t.ticketPriority} /></td><td>{t.agentName || t.agentCode}</td>
                      <td><StatusBadge value={t.ticketStatus} /></td><td className="mono">{t.ticketDeadline || '—'}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}

          {tab === 'tickets' && (
            <div className="table-wrap">
              <table>
                <thead><tr><th>Mã</th><th>Tiêu đề</th><th>Danh mục</th><th>Ưu tiên</th><th>Chuyên viên</th><th>Trạng thái</th></tr></thead>
                <tbody>
                  {(data.tickets || []).length === 0 && <tr><td colSpan={6} className="muted center">Chưa có Ticket.</td></tr>}
                  {(data.tickets || []).map(t => (
                    <tr key={t.id} {...clickableRowProps(() => { onClose(); nav(`/etickets?tab=legacy&legacyId=${t.id}&q=${encodeURIComponent(t.code)}`) }, `Mở phiếu ${t.code}`)}>
                      <td className="mono"><b>{t.code}</b></td><td>{t.subject}</td><td>{t.category || '—'}</td><td>{t.priority}</td><td>{t.agent || '—'}</td><td>{t.status}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}

          {tab === 'calls' && (
            <div className="table-wrap">
              <table>
                <thead><tr><th>Hướng</th><th>SĐT</th><th>Kết quả</th><th>Thời lượng</th><th>Ghi chú</th><th>Thời gian</th></tr></thead>
                <tbody>
                  {(data.calls || []).length === 0 && <tr><td colSpan={6} className="muted center">Chưa có cuộc gọi.</td></tr>}
                  {(data.calls || []).map(c => (
                    <tr key={c.id} {...clickableRowProps(() => { onClose(); nav(`/calls?phone=${encodeURIComponent(c.phoneNumber || '')}`) }, `Xem cuộc gọi ${c.phoneNumber}`)}>
                      <td>{c.direction}</td><td className="mono">{c.phoneNumber}</td><td>{c.outcome}</td><td>{c.durationSeconds}s</td><td>{c.note || '—'}</td><td>{fmtDateTime(c.startedAt)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}

          {tab === 'contacts' && (
            <div>
              <div className="section-h"><span>Số điện thoại ({phones.length})</span></div>
              <div className="row" style={{ marginBottom: 8 }}>
                <input placeholder="Thêm SĐT..." value={newPhone} onChange={e => setNewPhone(e.target.value)} style={{ maxWidth: 240 }} />
                <button type="button" className="btn sm" onClick={addPhone}>+ Thêm SĐT</button>
              </div>
              <div className="row" style={{ flexWrap: 'wrap', gap: 6, marginBottom: 12 }}>
                {phones.map(p => (
                  <span key={p.id} className="pill">{p.ctmPhoneNo} <button type="button" onClick={async () => { await api.customerPhoneDel(p.id); load() }} style={{ border: 'none', background: 'none', cursor: 'pointer', color: 'var(--danger)' }}>×</button></span>
                ))}
              </div>

              <div className="section-h"><span>Email ({emails.length})</span></div>
              <div className="row" style={{ marginBottom: 8 }}>
                <input placeholder="Thêm Email..." value={newEmail} onChange={e => setNewEmail(e.target.value)} style={{ maxWidth: 280 }} />
                <button type="button" className="btn sm" onClick={addEmail}>+ Thêm Email</button>
              </div>
              <div className="row" style={{ flexWrap: 'wrap', gap: 6, marginBottom: 12 }}>
                {emails.map(em => (
                  <span key={em.id} className="pill">{em.ctmEmail} <button type="button" onClick={async () => { await api.customerEmailDel(em.id); load() }} style={{ border: 'none', background: 'none', cursor: 'pointer', color: 'var(--danger)' }}>×</button></span>
                ))}
              </div>

              <div className="section-h"><span>Người liên hệ ({contacts.length})</span></div>
              <div className="row" style={{ marginBottom: 8 }}>
                <input placeholder="Họ tên liên hệ..." value={newContact.contactName} onChange={e => setNewContact({ ...newContact, contactName: e.target.value })} />
                <input placeholder="SĐT..." value={newContact.phoneNo} onChange={e => setNewContact({ ...newContact, phoneNo: e.target.value })} />
                <input placeholder="Chức vụ..." value={newContact.position} onChange={e => setNewContact({ ...newContact, position: e.target.value })} />
                <button type="button" className="btn sm" onClick={addContact}>+ Thêm</button>
              </div>
              <div className="table-wrap">
                <table>
                  <thead><tr><th>Họ tên</th><th>SĐT</th><th>Chức vụ</th><th>Thao tác</th></tr></thead>
                  <tbody>
                    {contacts.length === 0 && <tr><td colSpan={4} className="muted center">Chưa có người liên hệ phụ.</td></tr>}
                    {contacts.map(ct => (
                      <tr key={ct.id}>
                        <td>{ct.contactName}</td><td className="mono">{ct.phoneNo || '—'}</td><td>{ct.position || '—'}</td>
                        <td><button type="button" className="btn danger xs" onClick={async () => { await api.customerContactDel(ct.id); load() }}>Xóa</button></td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          )}
        </>
      )}
    </Modal>
  )
}
