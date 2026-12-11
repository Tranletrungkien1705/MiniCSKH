/**
 * CustomersPage.jsx — Quản lý Hồ sơ Khách hàng 360° theo chuẩn thương mại SkyCS.
 * - Cột tìm kiếm & lọc bên trái 248px có thể thu gọn + nút Tìm kiếm xanh #00703c dính đáy.
 * - Lưới dữ liệu nền trắng thuần chuẩn DevExtreme với thanh công cụ 38px (Hiển thị 15/25/50/100, < 1 >, Ẩn/hiện cột).
 * - Mã KH & Tên KH xanh #00703c bấm mở Hồ sơ 360°, biểu tượng Sửa / Xóa gọn ngay đầu dòng.
 */
import React, { useEffect, useMemo, useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { Pencil, Trash2 } from 'lucide-react'
import { api, exportRowsToCsv, fmtDate, fmtDateTime } from '../api'
import { Flash, Modal, StatusBadge, clickableRowProps } from '../components/UiKit'
import { SkyCsSplitWorkspace, SkyField } from '../components/SkyCsWorkspace'
import { useVinaPageExport } from '../vinacore-ui/components/VinaPageExportContext'

const CUST_COLUMNS = [
  { key: 'customerCode', label: 'Mã khách hàng' },
  { key: 'customerName', label: 'Tên khách hàng' },
  { key: 'address', label: 'Địa chỉ' },
  { key: 'phone', label: 'Điện thoại' },
  { key: 'email', label: 'Email' },
  { key: 'status', label: 'Trạng thái' },
  { key: 'createdDate', label: 'Ngày tạo' },
]

const DEFAULT_VISIBLE = {
  customerCode: true,
  customerName: true,
  address: true,
  phone: true,
  email: true,
  status: true,
  createdDate: false,
}

export default function CustomersPage() {
  const [sp] = useSearchParams()
  const initialQ = sp.get('q') || ''
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [draft, setDraft] = useState({
    name: initialQ,
    email: '',
    phone: '',
    code: '',
    status: '',
    createdDate: '',
  })
  const [applied, setApplied] = useState({
    name: initialQ,
    email: '',
    phone: '',
    code: '',
    status: '',
    createdDate: '',
  })
  const [visibleCols, setVisibleCols] = useState(DEFAULT_VISIBLE)
  const [selectedCodes, setSelectedCodes] = useState([])
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)
  const [editModal, setEditModal] = useState(null)
  const [view360Code, setView360Code] = useState(null)

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) setTimeout(() => setMsg(null), 4500)
  }

  const load = async (f = applied, p = page, ps = pageSize) => {
    setLoading(true)
    try {
      const qCombined = f.code.trim() || f.name.trim() || f.phone.trim() || f.email.trim()
      const r = await api.customers({
        q: qCombined,
        phone: f.phone.trim() || undefined,
        status: f.status,
        page: p,
        pageSize: ps,
      })
      let items = r.items || []
      if (f.email.trim()) {
        const em = f.email.trim().toLowerCase()
        items = items.filter((x) => String(x.email || '').toLowerCase().includes(em))
      }
      if (f.name.trim() && f.code.trim()) {
        const nm = f.name.trim().toLowerCase()
        items = items.filter((x) => String(x.customerName || '').toLowerCase().includes(nm))
      }
      if (f.createdDate) {
        items = items.filter((x) => String(x.createdDate || '').slice(0, 10) === f.createdDate)
      }
      setRows(items)
      setTotal(f.email.trim() || f.createdDate ? items.length : r.total)
    } catch (e) {
      flash(false, e.message)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    load(applied, page, pageSize)
  }, [applied, page, pageSize])

  useEffect(() => {
    const onRefresh = () => load(applied, page, pageSize)
    window.addEventListener('vinacore:refresh', onRefresh)
    return () => window.removeEventListener('vinacore:refresh', onRefresh)
  }, [applied, page, pageSize])

  const openCreate = () => {
    setEditModal({
      mode: 'create',
      row: {
        customerCode: `KH${Date.now().toString().slice(-6)}`,
        customerName: '',
        phone: '',
        email: '',
        address: '',
        status: 1,
      },
    })
  }

  const remove = async (row) => {
    if (!window.confirm(`Xóa khách hàng "${row.customerName}" (${row.customerCode})?`)) return
    try {
      await api.customerDelete(row.customerCode)
      flash(true, `Đã xóa khách hàng ${row.customerCode}.`)
      load(applied, page, pageSize)
    } catch (e) {
      flash(false, e.message)
    }
  }

  const allChecked = rows.length > 0 && rows.every((r) => selectedCodes.includes(r.customerCode))
  const toggleAll = () => {
    if (allChecked) setSelectedCodes([])
    else setSelectedCodes(rows.map((r) => r.customerCode))
  }
  const toggleOne = (code) => {
    setSelectedCodes((prev) => (prev.includes(code) ? prev.filter((x) => x !== code) : [...prev, code]))
  }

  useVinaPageExport({
    screenKey: 'customers',
    title: 'Quản lý khách hàng',
    primaryAction: { label: 'Thêm mới', onClick: openCreate },
    onExportCsv: () => exportRowsToCsv('khach-hang-minicskh.csv', rows),
    onExportExcel: () =>
      api.exportTableXlsx({
        title: 'DANH SÁCH KHÁCH HÀNG 360°',
        sheetName: 'KhachHang360',
        fileName: 'khach-hang-360-minicskh.xlsx',
        columns: [
          { header: 'Mã KH', key: 'customerCode', width: 16 },
          { header: 'Tên khách hàng', key: 'customerName', width: 28 },
          { header: 'SĐT', key: 'phone', width: 15 },
          { header: 'Email', key: 'email', width: 24 },
          { header: 'Địa chỉ', key: 'address', width: 32 },
          { header: 'Trạng thái', key: 'statusText', width: 15 },
        ],
        rows,
      }),
    onExportPdf: () =>
      api.exportTablePdf({
        title: 'DANH SÁCH KHÁCH HÀNG 360°',
        subtitle: `Tổng ${rows.length} khách hàng hiển thị`,
        fileName: 'khach-hang-360-minicskh.pdf',
        columns: [
          { header: 'Mã KH', key: 'customerCode', width: 14 },
          { header: 'Tên khách hàng', key: 'customerName', width: 24 },
          { header: 'SĐT', key: 'phone', width: 14 },
          { header: 'Email', key: 'email', width: 20 },
          { header: 'Địa chỉ', key: 'address', width: 26 },
        ],
        rows,
      }),
  })

  const visibleColCount = useMemo(
    () => 3 + CUST_COLUMNS.filter((c) => visibleCols[c.key] !== false).length,
    [visibleCols]
  )

  return (
    <>
      <SkyCsSplitWorkspace
        filterTitle="Tìm kiếm"
        searchBusy={loading}
        onSearch={() => {
          setPage(1)
          setApplied({ ...draft })
        }}
        onReset={() => {
          const empty = { name: '', email: '', phone: '', code: '', status: '', createdDate: '' }
          setDraft(empty)
          setApplied(empty)
          setPage(1)
        }}
        page={page}
        pageSize={pageSize}
        total={total}
        onPage={setPage}
        onPageSize={(ps) => {
          setPageSize(ps)
          setPage(1)
        }}
        columns={CUST_COLUMNS}
        visibleCols={visibleCols}
        onToggleCol={(key) => setVisibleCols((prev) => ({ ...prev, [key]: prev[key] === false }))}
        onResetCols={() => setVisibleCols(DEFAULT_VISIBLE)}
        toolbarLeft={
          selectedCodes.length > 0 ? (
            <span className="muted">
              Đã chọn <b>{selectedCodes.length}</b> khách hàng
            </span>
          ) : null
        }
        banner={msg ? <Flash msg={msg} onClose={() => setMsg(null)} /> : null}
        filterFields={
          <>
            <SkyField label="Tên khách hàng">
              <input
                value={draft.name}
                onChange={(e) => setDraft({ ...draft, name: e.target.value })}
                placeholder="Nhập"
              />
            </SkyField>
            <SkyField label="Email">
              <input
                value={draft.email}
                onChange={(e) => setDraft({ ...draft, email: e.target.value })}
                placeholder="Nhập"
              />
            </SkyField>
            <SkyField label="Điện thoại">
              <input
                value={draft.phone}
                onChange={(e) => setDraft({ ...draft, phone: e.target.value })}
                placeholder="Nhập"
              />
            </SkyField>
            <SkyField label="Mã khách hàng">
              <input
                value={draft.code}
                onChange={(e) => setDraft({ ...draft, code: e.target.value })}
                placeholder="Nhập"
              />
            </SkyField>
            <SkyField label="Trạng thái">
              <select
                value={draft.status}
                onChange={(e) => setDraft({ ...draft, status: e.target.value })}
              >
                <option value="">Chọn</option>
                <option value="1">Hoạt động</option>
                <option value="0">Ngưng hoạt động</option>
              </select>
            </SkyField>
            <SkyField label="Ngày tạo">
              <input
                type="date"
                value={draft.createdDate}
                onChange={(e) => setDraft({ ...draft, createdDate: e.target.value })}
              />
            </SkyField>
          </>
        }
      >
        <table className="sky-grid">
          <thead>
            <tr>
              <th className="sky-col-check-cell">
                <input
                  type="checkbox"
                  aria-label="Chọn tất cả khách hàng"
                  checked={allChecked}
                  onChange={toggleAll}
                />
              </th>
              <th className="sky-col-act-cell" aria-label="Thao tác" />
              <th className="sky-col-stt-cell">STT</th>
              {visibleCols.customerCode !== false && <th>Mã khách hàng</th>}
              {visibleCols.customerName !== false && <th>Tên khách hàng</th>}
              {visibleCols.address !== false && <th>Địa chỉ</th>}
              {visibleCols.phone !== false && <th>Điện thoại</th>}
              {visibleCols.email !== false && <th>Email</th>}
              {visibleCols.status !== false && <th>Trạng thái</th>}
              {visibleCols.createdDate !== false && <th>Ngày tạo</th>}
            </tr>
          </thead>
          <tbody>
            {loading && rows.length === 0 && (
              <tr>
                <td colSpan={visibleColCount} className="center muted" style={{ padding: 28 }}>
                  Đang tải danh sách khách hàng...
                </td>
              </tr>
            )}
            {!loading && rows.length === 0 && (
              <tr>
                <td colSpan={visibleColCount} className="center muted" style={{ padding: 28 }}>
                  Không có khách hàng phù hợp điều kiện lọc.
                </td>
              </tr>
            )}
            {rows.map((r, idx) => {
              const stt = (page - 1) * pageSize + idx + 1
              return (
                <tr
                  key={r.customerCode}
                  {...clickableRowProps(
                    () => setView360Code(r.customerCode),
                    `Xem hồ sơ 360 của ${r.customerName}`
                  )}
                >
                  <td className="sky-col-check-cell" onClick={(e) => e.stopPropagation()}>
                    <input
                      type="checkbox"
                      aria-label={`Chọn ${r.customerName}`}
                      checked={selectedCodes.includes(r.customerCode)}
                      onChange={() => toggleOne(r.customerCode)}
                    />
                  </td>
                  <td className="sky-col-act-cell" onClick={(e) => e.stopPropagation()}>
                    <div className="sky-row-actions">
                      <button
                        type="button"
                        className="sky-row-ico"
                        title="Sửa thông tin khách hàng"
                        aria-label={`Sửa ${r.customerName}`}
                        onClick={() => setEditModal({ mode: 'edit', row: r })}
                      >
                        <Pencil size={14} strokeWidth={1.9} />
                      </button>
                      <button
                        type="button"
                        className="sky-row-ico danger"
                        title="Xóa khách hàng"
                        aria-label={`Xóa ${r.customerName}`}
                        onClick={() => remove(r)}
                      >
                        <Trash2 size={14} strokeWidth={1.9} />
                      </button>
                    </div>
                  </td>
                  <td className="sky-col-stt-cell">{stt}</td>
                  {visibleCols.customerCode !== false && (
                    <td className="mono">
                      <button
                        type="button"
                        className="sky-id-link mono"
                        onClick={(e) => {
                          e.stopPropagation()
                          setView360Code(r.customerCode)
                        }}
                      >
                        {r.customerCode}
                      </button>
                    </td>
                  )}
                  {visibleCols.customerName !== false && (
                    <td className="sky-cell-name" title={r.customerName || ''}>
                      <button
                        type="button"
                        className="sky-id-link"
                        onClick={(e) => {
                          e.stopPropagation()
                          setView360Code(r.customerCode)
                        }}
                      >
                        {r.customerName}
                      </button>
                    </td>
                  )}
                  {visibleCols.address !== false && (
                    <td className="sky-cell-truncate" title={r.address || ''}>
                      {r.address || ''}
                    </td>
                  )}
                  {visibleCols.phone !== false && <td className="mono">{r.phone || ''}</td>}
                  {visibleCols.email !== false && (
                    <td className="sky-cell-email" title={r.email || ''}>
                      {r.email || ''}
                    </td>
                  )}
                  {visibleCols.status !== false && (
                    <td>
                      <StatusBadge value={String(r.status)} />
                    </td>
                  )}
                  {visibleCols.createdDate !== false && (
                    <td className="mono">{fmtDate(r.createdDate)}</td>
                  )}
                </tr>
              )
            })}
          </tbody>
        </table>
      </SkyCsSplitWorkspace>

      {editModal && (
        <CustomerFormModal
          mode={editModal.mode}
          initial={editModal.row}
          onClose={() => setEditModal(null)}
          onSaved={(saved) => {
            setEditModal(null)
            flash(
              true,
              `${editModal.mode === 'create' ? 'Đã tạo' : 'Đã cập nhật'} khách hàng ${saved?.customerCode || ''} thành công!`
            )
            load(applied, page, pageSize)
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
    </>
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
        status: Number(form.status),
      }
      let res
      if (mode === 'create') {
        res = await api.customerCreate(payload)
        const code = res?.data?.customerCode || payload.customerCode
        for (const p of extraPhones.filter((x) => x.phoneNo?.trim())) {
          await api.customerPhoneAdd({
            customerCodeSys: code,
            ctmPhoneNo: p.phoneNo.trim(),
            flagDefault: p.flagDefault ? '1' : '0',
          })
        }
        for (const em of extraEmails.filter((x) => x.email?.trim())) {
          await api.customerEmailAdd({
            customerCodeSys: code,
            ctmEmail: em.email.trim(),
            flagDefault: em.flagDefault ? '1' : '0',
          })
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
          <button type="button" className="btn gray" onClick={onClose}>
            Hủy
          </button>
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
              autoFocus={mode === 'create'}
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

        {mode === 'create' && (
          <>
            <div className="section-h">
              <span>Số điện thoại bổ sung</span>
              <button
                type="button"
                className="btn ghost xs"
                onClick={() => setExtraPhones([...extraPhones, { phoneNo: '', flagDefault: false }])}
              >
                + Thêm SĐT
              </button>
            </div>
            {extraPhones.map((p, i) => (
              <div className="row" key={i} style={{ marginBottom: 6 }}>
                <input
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
                  />{' '}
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

            <div className="section-h">
              <span>Email bổ sung</span>
              <button
                type="button"
                className="btn ghost xs"
                onClick={() => setExtraEmails([...extraEmails, { email: '', flagDefault: false }])}
              >
                + Thêm Email
              </button>
            </div>
            {extraEmails.map((em, i) => (
              <div className="row" key={i} style={{ marginBottom: 6 }}>
                <input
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
                  />{' '}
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
    } catch (e) {
      setErr(e.message)
    }
  }

  useEffect(() => {
    load()
  }, [customerCode])

  const addPhone = async () => {
    if (!newPhone.trim()) return
    try {
      await api.customerPhoneAdd({ customerCodeSys: customerCode, ctmPhoneNo: newPhone.trim(), flagDefault: '0' })
      setNewPhone('')
      load()
    } catch (e) {
      setErr(e.message)
    }
  }

  const addEmail = async () => {
    if (!newEmail.trim()) return
    try {
      await api.customerEmailAdd({ customerCodeSys: customerCode, ctmEmail: newEmail.trim(), flagDefault: '0' })
      setNewEmail('')
      load()
    } catch (e) {
      setErr(e.message)
    }
  }

  const addContact = async () => {
    if (!newContact.contactName.trim()) return
    try {
      await api.customerContactAdd({ customerCodeSys: customerCode, ...newContact })
      setNewContact({ contactName: '', phoneNo: '', position: '' })
      load()
    } catch (e) {
      setErr(e.message)
    }
  }

  return (
    <Modal
      title={`Hồ sơ Khách hàng 360° — ${customerCode}`}
      size="xl"
      onClose={onClose}
      footer={
        data?.customer && (
          <>
            <button type="button" className="btn ghost sm" onClick={() => onEdit?.(data.customer)}>
              Sửa hồ sơ
            </button>
            <button
              type="button"
              className="btn ghost sm"
              onClick={() => {
                onClose()
                const params = new URLSearchParams({
                  phone: data.customer.phone || '',
                  name: data.customer.customerName || '',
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
                  email: data.customer.email || '',
                })
                nav(`/etickets?${params.toString()}`)
              }}
            >
              + Tạo eTicket cho Khách này
            </button>
          </>
        )
      }
    >
      {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}
      {!data && !err && <div className="muted">Đang tải hồ sơ 360°...</div>}
      {data && (
        <>
          <div className="dl">
            <div className="dl-item">
              <span className="k">Mã KH</span>
              <span className="v mono">{data.customer.customerCode}</span>
            </div>
            <div className="dl-item">
              <span className="k">Tên KH</span>
              <span className="v">{data.customer.customerName}</span>
            </div>
            <div className="dl-item">
              <span className="k">SĐT chính</span>
              <span className="v mono">{data.customer.phone || '—'}</span>
            </div>
            <div className="dl-item">
              <span className="k">Email chính</span>
              <span className="v">{data.customer.email || '—'}</span>
            </div>
            <div className="dl-item">
              <span className="k">Địa chỉ</span>
              <span className="v">{data.customer.address || '—'}</span>
            </div>
            <div className="dl-item">
              <span className="k">Trạng thái</span>
              <span className="v">
                <StatusBadge value={String(data.customer.status)} />
              </span>
            </div>
          </div>

          <div className="tabs">
            <button type="button" className={`tab-btn ${tab === 'etickets' ? 'active' : ''}`} onClick={() => setTab('etickets')}>
              eTicket ({data.etTickets?.length || 0})
            </button>
            <button type="button" className={`tab-btn ${tab === 'tickets' ? 'active' : ''}`} onClick={() => setTab('tickets')}>
              Phiếu nhanh ({data.tickets?.length || 0})
            </button>
            <button type="button" className={`tab-btn ${tab === 'calls' ? 'active' : ''}`} onClick={() => setTab('calls')}>
              Cuộc gọi ({data.calls?.length || 0})
            </button>
            <button type="button" className={`tab-btn ${tab === 'contacts' ? 'active' : ''}`} onClick={() => setTab('contacts')}>
              Liên hệ, SĐT &amp; Email ({phones.length + emails.length + contacts.length})
            </button>
          </div>

          {tab === 'etickets' && (
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Mã Ticket</th>
                    <th>Tiêu đề</th>
                    <th>Loại</th>
                    <th>Ưu tiên</th>
                    <th>Chuyên viên</th>
                    <th>Trạng thái</th>
                    <th>Hạn</th>
                  </tr>
                </thead>
                <tbody>
                  {(data.etTickets || []).length === 0 && (
                    <tr>
                      <td colSpan={7} className="muted center">
                        Chưa có eTicket.
                      </td>
                    </tr>
                  )}
                  {(data.etTickets || []).map((t) => (
                    <tr
                      key={t.ticketID}
                      {...clickableRowProps(() => {
                        onClose()
                        nav(`/etickets?ticketId=${encodeURIComponent(t.ticketID)}`)
                      }, `Mở eTicket ${t.ticketID}`)}
                    >
                      <td className="mono">
                        <b>{t.ticketID}</b>
                      </td>
                      <td>{t.ticketName}</td>
                      <td>{t.ticketType}</td>
                      <td>
                        <StatusBadge value={t.ticketPriority} />
                      </td>
                      <td>{t.agentName || t.agentCode}</td>
                      <td>
                        <StatusBadge value={t.ticketStatus} />
                      </td>
                      <td className="mono">{t.ticketDeadline || '—'}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}

          {tab === 'tickets' && (
            <div className="table-wrap">
              <table>
                <thead>
                  <tr>
                    <th>Mã</th>
                    <th>Tiêu đề</th>
                    <th>Danh mục</th>
                    <th>Ưu tiên</th>
                    <th>Chuyên viên</th>
                    <th>Trạng thái</th>
                  </tr>
                </thead>
                <tbody>
                  {(data.tickets || []).length === 0 && (
                    <tr>
                      <td colSpan={6} className="muted center">
                        Chưa có Ticket.
                      </td>
                    </tr>
                  )}
                  {(data.tickets || []).map((t) => (
                    <tr
                      key={t.id}
                      {...clickableRowProps(() => {
                        onClose()
                        nav(`/etickets?tab=legacy&legacyId=${t.id}&q=${encodeURIComponent(t.code)}`)
                      }, `Mở phiếu ${t.code}`)}
                    >
                      <td className="mono">
                        <b>{t.code}</b>
                      </td>
                      <td>{t.subject}</td>
                      <td>{t.category || '—'}</td>
                      <td>{t.priority}</td>
                      <td>{t.agent || '—'}</td>
                      <td>{t.status}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}

          {tab === 'calls' && (
            <div className="table-wrap">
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
                  {(data.calls || []).length === 0 && (
                    <tr>
                      <td colSpan={6} className="muted center">
                        Chưa có cuộc gọi.
                      </td>
                    </tr>
                  )}
                  {(data.calls || []).map((c) => (
                    <tr
                      key={c.id}
                      {...clickableRowProps(() => {
                        onClose()
                        nav(`/calls?phone=${encodeURIComponent(c.phoneNumber || '')}`)
                      }, `Xem cuộc gọi ${c.phoneNumber}`)}
                    >
                      <td>{c.direction}</td>
                      <td className="mono">{c.phoneNumber}</td>
                      <td>{c.outcome}</td>
                      <td>{c.durationSeconds}s</td>
                      <td>{c.note || '—'}</td>
                      <td>{fmtDateTime(c.startedAt)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}

          {tab === 'contacts' && (
            <div>
              <div className="section-h">
                <span>Số điện thoại ({phones.length})</span>
              </div>
              <div className="row" style={{ marginBottom: 8 }}>
                <input
                  placeholder="Thêm SĐT..."
                  value={newPhone}
                  onChange={(e) => setNewPhone(e.target.value)}
                  style={{ maxWidth: 240 }}
                />
                <button type="button" className="btn sm" onClick={addPhone}>
                  + Thêm SĐT
                </button>
              </div>
              <div className="row" style={{ flexWrap: 'wrap', gap: 6, marginBottom: 12 }}>
                {phones.map((p) => (
                  <span key={p.id} className="pill">
                    {p.ctmPhoneNo}{' '}
                    <button
                      type="button"
                      onClick={async () => {
                        await api.customerPhoneDel(p.id)
                        load()
                      }}
                      style={{ border: 'none', background: 'none', cursor: 'pointer', color: 'var(--danger)' }}
                    >
                      ×
                    </button>
                  </span>
                ))}
              </div>

              <div className="section-h">
                <span>Email ({emails.length})</span>
              </div>
              <div className="row" style={{ marginBottom: 8 }}>
                <input
                  placeholder="Thêm Email..."
                  value={newEmail}
                  onChange={(e) => setNewEmail(e.target.value)}
                  style={{ maxWidth: 280 }}
                />
                <button type="button" className="btn sm" onClick={addEmail}>
                  + Thêm Email
                </button>
              </div>
              <div className="row" style={{ flexWrap: 'wrap', gap: 6, marginBottom: 12 }}>
                {emails.map((em) => (
                  <span key={em.id} className="pill">
                    {em.ctmEmail}{' '}
                    <button
                      type="button"
                      onClick={async () => {
                        await api.customerEmailDel(em.id)
                        load()
                      }}
                      style={{ border: 'none', background: 'none', cursor: 'pointer', color: 'var(--danger)' }}
                    >
                      ×
                    </button>
                  </span>
                ))}
              </div>

              <div className="section-h">
                <span>Người liên hệ ({contacts.length})</span>
              </div>
              <div className="row" style={{ marginBottom: 8 }}>
                <input
                  placeholder="Họ tên liên hệ..."
                  value={newContact.contactName}
                  onChange={(e) => setNewContact({ ...newContact, contactName: e.target.value })}
                />
                <input
                  placeholder="SĐT..."
                  value={newContact.phoneNo}
                  onChange={(e) => setNewContact({ ...newContact, phoneNo: e.target.value })}
                />
                <input
                  placeholder="Chức vụ..."
                  value={newContact.position}
                  onChange={(e) => setNewContact({ ...newContact, position: e.target.value })}
                />
                <button type="button" className="btn sm" onClick={addContact}>
                  + Thêm
                </button>
              </div>
              <div className="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th>Họ tên</th>
                      <th>SĐT</th>
                      <th>Chức vụ</th>
                      <th>Thao tác</th>
                    </tr>
                  </thead>
                  <tbody>
                    {contacts.length === 0 && (
                      <tr>
                        <td colSpan={4} className="muted center">
                          Chưa có người liên hệ phụ.
                        </td>
                      </tr>
                    )}
                    {contacts.map((ct) => (
                      <tr key={ct.id}>
                        <td>{ct.contactName}</td>
                        <td className="mono">{ct.phoneNo || '—'}</td>
                        <td>{ct.position || '—'}</td>
                        <td>
                          <button
                            type="button"
                            className="btn danger xs"
                            onClick={async () => {
                              await api.customerContactDel(ct.id)
                              load()
                            }}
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
          )}
        </>
      )}
    </Modal>
  )
}
