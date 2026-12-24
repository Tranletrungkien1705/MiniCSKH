/**
 * CustomersPage.jsx — Quản lý Hồ sơ Khách hàng 360° theo chuẩn thương mại SkyCS.
 * - Cột tìm kiếm & lọc bên trái 248px có thể thu gọn + nút Tìm kiếm xanh #8e53b0 dính đáy.
 * - Lưới dữ liệu nền trắng thuần chuẩn DevExtreme (data-no-row-detail="true"):
 *   + Thêm Khách hàng, mã KH, tên KH, bút sửa và nhấp đúp dòng điều hướng thẳng sang /customers/new và /customers/:code (Full-Page 360°).
 */
import React, { useEffect, useMemo, useState } from 'react'
import { useNavigate, useSearchParams } from 'react-router-dom'
import { GitMerge, Pencil, Trash2 } from 'lucide-react'
import { api, exportRowsToCsv, fmtDate } from '../api'
import { Flash, StatusBadge, clickableRowProps } from '../components/UiKit'
import { SkyCsSplitWorkspace, SkyField } from '../components/SkyCsWorkspace'
import {
  DuplicateMergeModal,
  DuplicateScannerBanner,
  EnrichCompanyButton,
} from '../components/DuplicateMergeModal'
import { VinaSavedViewsBar } from '../vinacore-ui'
import { useVinaPageExport } from '../vinacore-ui/components/VinaPageExportContext'

const CUSTOMER_DEFAULT_VIEWS = [
  { id: 'preset_cust_vip_unanswered', presetCode: 'VIP_UNANSWERED', name: 'Khách VIP chưa phản hồi', filters: { status: '1', VipOnly: true, UnansweredOnly: true, CustomerGroupCode: 'GRP_VIP' } },
  { id: 'preset_cust_active', presetCode: 'CUSTOMER_ACTIVE', name: 'Đang hoạt động', filters: { status: '1' } },
  { id: 'cust_inactive', name: 'Ngưng hoạt động', filters: { status: '0' } },
  { id: 'preset_cust_corp_vn', presetCode: 'CUSTOMER_CORP_VN', name: 'Khách doanh nghiệp (.vn)', filters: { email: '.vn' } },
]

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
  const nav = useNavigate()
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
    VipOnly: false,
    UnansweredOnly: false,
    CustomerGroupCode: '',
  })
  const [visibleCols, setVisibleCols] = useState(DEFAULT_VISIBLE)
  const [selectedCodes, setSelectedCodes] = useState([])
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)
  const [duplicates, setDuplicates] = useState([])
  const [dupLoading, setDupLoading] = useState(false)
  const [mergeOpen, setMergeOpen] = useState(false)
  const [activeDupPair, setActiveDupPair] = useState(null)
  const [enrichedInfo, setEnrichedInfo] = useState(null)

  const flash = (ok, text) => {
    setMsg({ ok, text })
    if (ok) setTimeout(() => setMsg(null), 4500)
  }

  const load = async (f = applied, p = page, ps = pageSize) => {
    setLoading(true)
    try {
      if (f.VipOnly || f.UnansweredOnly || f.CustomerGroupCode) {
        const res = await api.viewEvaluate('customers', {
          status: f.status !== '' ? String(f.status) : undefined,
          name: f.name?.trim() || undefined,
          email: f.email?.trim() || undefined,
          phone: f.phone?.trim() || undefined,
          code: f.code?.trim() || undefined,
          VipOnly: Boolean(f.VipOnly),
          UnansweredOnly: Boolean(f.UnansweredOnly),
          CustomerGroupCode: f.CustomerGroupCode || undefined,
        }, p, ps)
        let items = res?.items || []
        if (f.createdDate) {
          items = items.filter((x) => String(x.createdDate || '').slice(0, 10) === f.createdDate)
        }
        setRows(items)
        setTotal(f.createdDate ? items.length : (res?.total ?? items.length))
        return
      }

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

  const loadDuplicates = async () => {
    setDupLoading(true)
    try {
      const d = await api.customerDuplicates({ minScore: 75 })
      setDuplicates(d?.items || [])
    } catch {
      setDuplicates([])
    } finally {
      setDupLoading(false)
    }
  }

  useEffect(() => {
    load(applied, page, pageSize)
  }, [applied, page, pageSize])

  useEffect(() => {
    loadDuplicates()
  }, [])

  useEffect(() => {
    const onRefresh = () => {
      load(applied, page, pageSize)
      loadDuplicates()
    }
    window.addEventListener('vinacore:refresh', onRefresh)
    return () => window.removeEventListener('vinacore:refresh', onRefresh)
  }, [applied, page, pageSize])

  const openCustomer360 = (code) => nav(`/customers/${encodeURIComponent(code)}`)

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
    primaryAction: { label: 'Thêm Khách hàng', onClick: () => nav('/customers/new') },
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
        setApplied({ ...draft, VipOnly: false, UnansweredOnly: false, CustomerGroupCode: '' })
      }}
      onReset={() => {
        const empty = { name: '', email: '', phone: '', code: '', status: '', createdDate: '' }
        setDraft(empty)
        setApplied({ ...empty, VipOnly: false, UnansweredOnly: false, CustomerGroupCode: '' })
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
        <div style={{ display: 'flex', alignItems: 'center', gap: 8, flexWrap: 'wrap' }}>
          {duplicates.length > 0 && (
            <button
              type="button"
              className="btn xs ghost"
              style={{ borderColor: '#fb923c', color: '#c2410c', background: '#fff7ed' }}
              onClick={() => {
                setActiveDupPair(duplicates[0])
                setMergeOpen(true)
              }}
            >
              <GitMerge size={13} /> Gộp trùng lặp ({duplicates.length})
            </button>
          )}
          {selectedCodes.length > 0 && (
            <span className="muted">
              Đã chọn <b>{selectedCodes.length}</b> khách hàng
            </span>
          )}
        </div>
      }
      savedViewsBar={
        <VinaSavedViewsBar
          appCode="minicskh"
          screenKey="customers"
          currentFilters={applied}
          defaultViews={CUSTOMER_DEFAULT_VIEWS}
          apiBaseUrl="/api/v1/views"
          onApplyView={(filters) => {
            const nextDraft = {
              name: filters?.name || '',
              email: filters?.email || '',
              phone: filters?.phone || '',
              code: filters?.code || '',
              status: filters?.status !== undefined && filters?.status !== null ? String(filters.status) : '',
              createdDate: filters?.createdDate || '',
            }
            setDraft(nextDraft)
            setApplied({
              ...nextDraft,
              VipOnly: Boolean(filters?.VipOnly),
              UnansweredOnly: Boolean(filters?.UnansweredOnly),
              CustomerGroupCode: filters?.CustomerGroupCode || '',
            })
            setPage(1)
          }}
          onResetFilters={() => {
            const empty = { name: '', email: '', phone: '', code: '', status: '', createdDate: '' }
            setDraft(empty)
            setApplied({ ...empty, VipOnly: false, UnansweredOnly: false, CustomerGroupCode: '' })
            setPage(1)
          }}
        />
      }
      banner={
        <div style={{ display: 'flex', flexDirection: 'column', gap: 8 }}>
          <DuplicateScannerBanner
            pairs={duplicates}
            loading={dupLoading}
            onRefresh={loadDuplicates}
            onOpenMerge={(pair) => {
              setActiveDupPair(pair)
              setMergeOpen(true)
            }}
          />
          {enrichedInfo && (
            <div
              style={{
                padding: '8px 12px',
                borderRadius: 8,
                background: '#ecfdf5',
                border: '1px solid #a7f3d0',
                fontSize: 12.5,
                color: '#065f46',
                display: 'flex',
                justifyContent: 'space-between',
                alignItems: 'center',
                gap: 8,
                flexWrap: 'wrap',
              }}
            >
              <span>
                <strong>Làm giàu dữ liệu ({enrichedInfo.customer?.customerCode}):</strong>{' '}
                {enrichedInfo.enrichment?.companyName} · MST {enrichedInfo.enrichment?.taxCode} ·{' '}
                {enrichedInfo.enrichment?.industry} · Nhà mạng {enrichedInfo.enrichment?.carrier} ·{' '}
                {enrichedInfo.enrichment?.region}
              </span>
              <button type="button" className="btn xs ghost" onClick={() => setEnrichedInfo(null)}>Đóng</button>
            </div>
          )}
          {msg && <Flash msg={msg} onClose={() => setMsg(null)} />}
        </div>
      }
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
      <table className="sky-grid" data-no-row-detail="true">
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
                  () => openCustomer360(r.customerCode),
                  `Mở hồ sơ 360 của ${r.customerName}`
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
                      title="Mở & sửa hồ sơ Khách hàng 360°"
                      aria-label={`Sửa ${r.customerName}`}
                      onClick={() => openCustomer360(r.customerCode)}
                    >
                      <Pencil size={14} strokeWidth={1.9} />
                    </button>
                    <EnrichCompanyButton
                      customerIdOrCode={r.customerCode}
                      customerName={r.customerName}
                      size="xs"
                      variant="ghost"
                      label="Enrich"
                      onEnriched={(res) => {
                        setEnrichedInfo(res)
                        flash(true, res?.message || `Đã làm giàu dữ liệu cho ${r.customerName}.`)
                        load(applied, page, pageSize)
                      }}
                      onError={(errMsg) => flash(false, errMsg)}
                    />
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
                        openCustomer360(r.customerCode)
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
                        openCustomer360(r.customerCode)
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
    <DuplicateMergeModal
      open={mergeOpen}
      pairs={duplicates}
      initialPair={activeDupPair}
      onClose={() => setMergeOpen(false)}
      onMerged={(res) => {
        flash(true, res?.message || 'Đã gộp hồ sơ khách hàng trùng lặp 360°.')
        load(applied, page, pageSize)
        loadDuplicates()
      }}
    />
    </>
  )
}
