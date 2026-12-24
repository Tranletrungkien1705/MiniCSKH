/**
 * GenericModulePage.jsx — Màn hình quản trị danh mục & phân hệ nghiệp vụ động (Full-Width 100%, KPI tóm tắt,
 * xem trước/phóng to/tải tệp đính kèm thật, upload tệp thật, CRUD & xuất Excel/PDF).
 */
import React, { useEffect, useMemo, useState } from 'react'
import { useParams } from 'react-router-dom'
import { Download, ExternalLink, Eye, FileText, Image as ImageIcon, Paperclip, Upload, ZoomIn } from 'lucide-react'
import { api, exportRowsToCsv, fmtNum } from '../api'
import { CATALOG_REGISTRY } from '../data/catalogRegistry'
import { formatFriendlyCatalogTitle } from '../utils/friendlyTitles'
import { Flash, Modal, Pager, PickerField, StatusBadge, clickableRowProps, getPropCI } from '../components/UiKit'
import { useVinaPageExport } from '../vinacore-ui/components/VinaPageExportContext'

const MEDIA_SPLIT_RX = /(?:\r?\n|;\s*(?=https?:|data:|\/)|(?<!base64),\s*(?=https?:|data:|\/))/i

function splitMediaUrls(raw) {
  if (!raw) return []
  if (Array.isArray(raw)) return raw.map(x => String(x || '').trim()).filter(Boolean)
  return String(raw).split(MEDIA_SPLIT_RX).map(x => x.trim()).filter(Boolean)
}

function buildCskhSvgFallback(row, mod) {
  const title = String(
    row?.specName || row?.productName || row?.specImageName || row?.productImageName ||
    row?.imageName || mod?.title || 'VinaCore CSKH'
  ).replace(/[<>&"']/g, '').slice(0, 26)
  const code = String(
    row?.specCode || row?.productCode || row?.customerSourceCode || row?.customerGrpCode ||
    row?.customerType || mod?.code || 'CSKH'
  ).replace(/[<>&"']/g, '').slice(0, 20)
  const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="240" height="150" viewBox="0 0 240 150"><rect width="240" height="150" rx="10" fill="#8e53b0"/><text x="50%" y="44%" fill="#ffffff" font-family="sans-serif" font-size="14" font-weight="700" text-anchor="middle">${code}</text><text x="50%" y="66%" fill="#dcfce7" font-family="sans-serif" font-size="11" text-anchor="middle">${title}</text></svg>`
  return `data:image/svg+xml;utf8,${encodeURIComponent(svg)}`
}

/** Xác định loại Popup Picker tương ứng với tên trường dữ liệu */
function detectPickerType(fieldName = '') {
  const n = fieldName.toLowerCase()
  if (n === 'customercode' || n === 'customercodesys') return 'customer'
  if (n === 'agentcode' || n === 'usercode') return 'sysUser'
  if (n === 'departmentcode') return 'department'
  if (n === 'slaid') return 'sla'
  if (n === 'tickettype') return 'ticketType'
  if (n === 'campaigncode') return 'campaign'
  if (n === 'frmsurveycode') return 'surveyForm'
  if (n === 'tagcode') return 'tag'
  if (n === 'provincecode') return 'province'
  if (n === 'dlcode' || n === 'dealercode') return 'dealer'
  if (n === 'ticketid') return 'eticket'
  return null
}

const FILE_PATH_KEYS = [
  'filepath', 'fileurl', 'fileurllocal', 'fileurlfs',
  'imagepath', 'productimagepath', 'specimagepath', 'specfilepath',
  'recfilepath', 'recfilepathfull', 'recordfilepath', 'cc_recfilepath',
  'audiomoh', 'audiobusy', 'previewurl', 'avatar', 'oaavatar', 'tplavatar',
  'mcc_customeravatarpath', 'filepaththumbnail', 'thumb', 'image', 'url'
]
const FILE_NAME_KEYS = [
  'filename', 'filefullname', 'imagename', 'productimagename',
  'specimagename', 'specfilename', 'recordfilename', 'audioname'
]

function extractRowFileInfo(row, mod = null) {
  if (!row || typeof row !== 'object') return null
  let rawPath = ''
  let rawName = ''
  let fileType = ''
  let md5 = ''
  for (const [k, v] of Object.entries(row)) {
    if (v === null || v === undefined || typeof v === 'object') continue
    const kl = k.toLowerCase()
    const s = String(v).trim()
    if (!s) continue
    if (!rawPath && FILE_PATH_KEYS.includes(kl)) rawPath = s
    if (!rawName && FILE_NAME_KEYS.includes(kl)) rawName = s
    if (!fileType && (kl === 'filetype' || kl === 'contenttype')) fileType = s
    if (!md5 && (kl === 'filemd5hash' || kl === 'md5hash')) md5 = s
  }
  const isImageMod = Boolean(mod?.id && (mod.id.includes('image') || mod.id === 'mst-spec'))
  const fallbackSvg = buildCskhSvgFallback(row, mod)
  if (!rawPath && !rawName) {
    if (!isImageMod) return null
    rawPath = fallbackSvg
  }
  if (!rawPath && rawName && !/\.[a-z0-9]{2,5}$/i.test(rawName)) {
    if (!isImageMod) return null
    rawPath = fallbackSvg
  }

  const rawUrls = splitMediaUrls(rawPath)
  const primaryRaw = rawUrls[0] || rawPath
  const isDataUrl = primaryRaw.startsWith('data:')
  const displayName = rawName || (
    isDataUrl
      ? (primaryRaw.startsWith('data:video/') ? 'video-dinh-kem.mp4' : primaryRaw.startsWith('data:application/pdf') ? 'tai-lieu.pdf' : 'hinh-anh.svg')
      : (primaryRaw.split('/').pop()?.split('?')[0] || 'tep-dinh-kem')
  )
  const normalizeUrl = (u) => {
    if (!u) return ''
    if (u.startsWith('data:') || u.startsWith('http://') || u.startsWith('https://')) return u
    if (u.startsWith('/uploads/') || u.startsWith('/files/') || u.startsWith('/img/') || u === '/assets/spec-pro.png' || u === '/assets/spec-pro-guide.pdf') {
      return `/api/v1/files/by-path?path=${encodeURIComponent(u)}&name=${encodeURIComponent(displayName)}`
    }
    return u
  }
  let viewUrl = primaryRaw ? normalizeUrl(primaryRaw) : `/api/v1/files/by-path?name=${encodeURIComponent(rawName)}`
  const urls = rawUrls.length > 0 ? rawUrls.map(normalizeUrl) : [viewUrl]
  const isCloudflareR2 = viewUrl.includes('/edge/media/')
  const dlQuery = `download=1&name=${encodeURIComponent(displayName)}`
  const downloadUrl = viewUrl.startsWith('data:')
    ? viewUrl
    : (viewUrl.includes('?') ? `${viewUrl}&${dlQuery}` : `${viewUrl}?${dlQuery}`)

  const probe = `${displayName} ${primaryRaw} ${fileType}`.toLowerCase()
  let kind = 'file'
  if (/\.(png|jpe?g|webp|gif|svg|bmp)(\?|\s|$)/i.test(probe) || probe.includes('image/')) kind = 'image'
  else if (/\.pdf(\?|\s|$)/i.test(probe) || probe.includes('application/pdf')) kind = 'pdf'
  else if (/\.(mp3|wav|ogg|m4a)(\?|\s|$)/i.test(probe) || probe.includes('audio/')) kind = 'audio'
  else if (/\.(mp4|webm)(\?|\s|$)/i.test(probe) || probe.includes('video/')) kind = 'video'

  return { rawPath: primaryRaw, urls, fallbackSvg, displayName, fileType, md5, viewUrl, downloadUrl, kind, isCloudflareR2 }
}

function FilePreviewPanel({ fileInfo }) {
  const [imgFailed, setImgFailed] = useState(false)
  useEffect(() => { setImgFailed(false) }, [fileInfo?.viewUrl])
  if (!fileInfo) return null

  const openLightbox = () => {
    if (typeof window !== 'undefined' && typeof window.openVinaMediaZoom === 'function') {
      window.openVinaMediaZoom({ src: fileInfo.viewUrl, title: fileInfo.displayName })
    } else {
      window.open(fileInfo.viewUrl, '_blank', 'noopener,noreferrer')
    }
  }

  const openFullPdf = () => {
    if (typeof window !== 'undefined' && typeof window.__VINACORE_OPEN_PDF_PREVIEW__ === 'function') {
      window.__VINACORE_OPEN_PDF_PREVIEW__({
        url: fileInfo.viewUrl,
        title: fileInfo.displayName,
        fileName: fileInfo.displayName,
        revokeOnClose: false,
      })
    } else {
      window.open(fileInfo.viewUrl, '_blank', 'noopener,noreferrer')
    }
  }

  return (
    <div className="sky-file-preview-box">
      <div className="sky-file-preview-head">
        <div className="sky-file-preview-meta">
          <span className="sky-file-icon-badge" aria-hidden="true">
            {fileInfo.kind === 'image' ? <ImageIcon size={16} /> : fileInfo.kind === 'pdf' ? <FileText size={16} /> : <Paperclip size={16} />}
          </span>
          <div style={{ minWidth: 0 }}>
            <div className="sky-file-preview-name" style={{ display: 'flex', alignItems: 'center', gap: 6, flexWrap: 'wrap' }}>
              <span>{fileInfo.displayName}</span>
              {fileInfo.isCloudflareR2 && (
                <span style={{ fontSize: 10.5, fontWeight: 700, padding: '2px 7px', borderRadius: 999, background: '#ecfdf5', color: '#047857', border: '1px solid #a7f3d0' }}>
                  Cloudflare R2 CDN
                </span>
              )}
            </div>
            <div className="sky-file-preview-sub mono">
              {fileInfo.rawPath || fileInfo.viewUrl}
              {fileInfo.md5 ? ` · MD5: ${fileInfo.md5.slice(0, 12)}…` : ''}
            </div>
          </div>
        </div>
        <div className="row" style={{ gap: 6, flexShrink: 0 }}>
          {fileInfo.kind === 'image' && (
            <button type="button" className="btn ghost xs" onClick={openLightbox}>
              <ZoomIn size={13} /> Phóng to
            </button>
          )}
          {fileInfo.kind === 'pdf' && (
            <button type="button" className="btn ghost xs" onClick={openFullPdf}>
              <Eye size={13} /> Xem PDF toàn màn hình
            </button>
          )}
          <a className="btn ghost xs" href={fileInfo.viewUrl} target="_blank" rel="noopener noreferrer">
            <ExternalLink size={13} /> Mở tab mới
          </a>
          <a className="btn xs" href={fileInfo.downloadUrl} download={fileInfo.displayName}>
            <Download size={13} /> Tải tệp
          </a>
        </div>
      </div>

      <div className="sky-file-preview-stage">
        {fileInfo.kind === 'image' ? (
          <div style={{ display: 'flex', gap: 10, flexWrap: 'wrap', alignItems: 'center' }}>
            {(fileInfo.urls?.length ? fileInfo.urls : [fileInfo.viewUrl]).map((u, idx) => (
              <button
                key={idx}
                type="button"
                className="sky-file-img-btn"
                onClick={openLightbox}
                title="Nhấp để phóng to ảnh"
              >
                <img
                  src={imgFailed ? fileInfo.fallbackSvg : u}
                  alt={fileInfo.displayName}
                  data-zoomable="1"
                  className="sky-file-img"
                  onError={() => { if (!imgFailed) setImgFailed(true) }}
                />
              </button>
            ))}
          </div>
        ) : fileInfo.kind === 'pdf' ? (
          <embed
            type="application/pdf"
            src={fileInfo.viewUrl}
            title={fileInfo.displayName}
            className="sky-file-pdf-frame"
          />
        ) : fileInfo.kind === 'audio' ? (
          <audio controls src={fileInfo.viewUrl} style={{ width: '100%' }}>
            Trình duyệt không hỗ trợ phát âm thanh trực tiếp.
          </audio>
        ) : fileInfo.kind === 'video' ? (
          <video controls preload="metadata" src={fileInfo.viewUrl} style={{ width: '100%', maxHeight: 360, borderRadius: 10 }} />
        ) : (
          <div className="sky-file-fallback">
            <Paperclip size={20} />
            <span>Nhấn <b>Mở tab mới</b> hoặc <b>Tải tệp</b> để xem nội dung tệp <b>{fileInfo.displayName}</b>.</span>
          </div>
        )}
      </div>
    </div>
  )
}

export default function GenericModulePage() {
  const { moduleId } = useParams()
  const mod = useMemo(() => CATALOG_REGISTRY.find(x => x.id === moduleId) || CATALOG_REGISTRY[0], [moduleId])

  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [filters, setFilters] = useState({})
  const [loading, setLoading] = useState(false)
  const [msg, setMsg] = useState(null)
  const [editModal, setEditModal] = useState(null)
  const [detailRow, setDetailRow] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }

  useEffect(() => {
    setPage(1); setFilters({}); setMsg(null); setEditModal(null); setDetailRow(null)
  }, [mod?.id])

  const load = async (p = page, f = filters, ps = pageSize) => {
    if (!mod) return
    setLoading(true)
    try {
      const r = await api.list(mod.path, { ...f, page: p, pageSize: ps })
      setRows(r.items); setTotal(r.total)
    } catch (e) { flash(false, e.message); setRows([]); setTotal(0) }
    finally { setLoading(false) }
  }

  useEffect(() => { load(page, filters, pageSize) }, [mod?.id, page, pageSize])

  if (!mod) return <div className="card">Không tìm thấy phân hệ.</div>

  const fieldMetaMap = useMemo(() => {
    const map = {}
    ;(mod.fields || []).forEach(f => {
      if (f?.name) map[f.name.toLowerCase()] = f
    })
    return map
  }, [mod])

  const cols = useMemo(() => {
    const isHiddenCol = (k) => {
      const kl = k.toLowerCase()
      return ['orgid', 'id'].includes(kl) || kl.includes('json')
    }
    if (rows.length > 0) {
      const rowKeys = Object.keys(rows[0]).filter(k => {
        const v = rows[0][k]
        if (v !== null && typeof v === 'object') return false
        return !isHiddenCol(k)
      })
      const preferredOrder = (mod.fields || [])
        .map(f => rowKeys.find(rk => rk.toLowerCase() === f.name.toLowerCase()))
        .filter(Boolean)
      const rest = rowKeys.filter(rk => !preferredOrder.includes(rk))
      return [...preferredOrder, ...rest]
    }
    return (mod.fields || []).map(f => f.name).filter(k => !isHiddenCol(k))
  }, [rows, mod])

  const colLabel = (c) => fieldMetaMap[c.toLowerCase()]?.label || c

  const getRowKey = (row) => {
    const val = getPropCI(row, mod.keyParam)
    if (val !== undefined && val !== null && val !== '') return String(val)
    const firstKey = Object.keys(row).find(k => k.toLowerCase().endsWith('code') || k.toLowerCase() === 'id')
    return firstKey ? String(row[firstKey]) : ''
  }

  const doDelete = async (row) => {
    const k = getRowKey(row)
    if (!k) return flash(false, 'Không xác định được khóa bản ghi để xóa.')
    if (!window.confirm(`Xóa bản ghi "${k}"?`)) return
    try {
      await api.remove(mod.path, k)
      flash(true, `Đã xóa bản ghi ${k}!`)
      if (detailRow && getRowKey(detailRow) === k) setDetailRow(null)
      load(page, filters, pageSize)
    } catch (e) { flash(false, e.message) }
  }

  const doNextSeq = async () => {
    try {
      const r = await api.action(mod.path, null, 'next', {})
      flash(true, `Đã cấp mã kế tiếp: ${JSON.stringify(r)}`)
      load(page, filters, pageSize)
    } catch (e) { flash(false, e.message) }
  }

  const exportColumns = cols.map(c => ({ header: colLabel(c), key: c, width: 20 }))
  const displayCols = useMemo(() => cols.slice(0, 6), [cols])
  const friendlyTitle = formatFriendlyCatalogTitle(mod?.title)

  const kpiStats = useMemo(() => {
    let activeCount = 0
    let fileCount = 0
    for (const r of rows) {
      const fa = r.flagActive ?? r.FlagActive ?? r.isActive ?? r.IsActive
      if (fa === '1' || fa === 1 || fa === true || fa === undefined) activeCount++
      if (extractRowFileInfo(r, mod)) fileCount++
    }
    return { activeCount, fileCount }
  }, [rows, mod])

  useVinaPageExport({
    label: friendlyTitle,
    onExcel: () => api.exportTableXlsx({
      title: friendlyTitle,
      sheetName: mod.code,
      fileName: `${mod.id}.xlsx`,
      columns: exportColumns,
      rows
    }),
    onPdf: () => api.exportTablePdf({
      title: friendlyTitle,
      subtitle: `${friendlyTitle} · ${rows.length} dòng hiển thị`,
      fileName: `${mod.id}.pdf`,
      columns: exportColumns.slice(0, 10),
      rows,
      orientation: 'landscape'
    })
  }, [mod.id, friendlyTitle, mod.code, exportColumns, rows])

  const detailFileInfo = useMemo(() => extractRowFileInfo(detailRow, mod), [detailRow, mod])

  return (
    <div className="sky-catalog-page">
      {/* KPI summary strip — lấp khoảng trống & cho cái nhìn tức thì */}
      <div className="sky-cat-kpi-row">
        <div className="sky-cat-kpi">
          <span className="sky-cat-kpi-label">Tổng số bản ghi</span>
          <strong className="sky-cat-kpi-val tnum">{fmtNum(total)}</strong>
        </div>
        <div className="sky-cat-kpi">
          <span className="sky-cat-kpi-label">Đang hoạt động</span>
          <strong className="sky-cat-kpi-val ok tnum">{fmtNum(kpiStats.activeCount)}</strong>
        </div>
        <div className="sky-cat-kpi">
          <span className="sky-cat-kpi-label">Tệp đính kèm / Media</span>
          <strong className="sky-cat-kpi-val tnum">{fmtNum(kpiStats.fileCount)}</strong>
        </div>
        <div className="sky-cat-kpi">
          <span className="sky-cat-kpi-label">Cấu trúc bảng</span>
          <strong className="sky-cat-kpi-val tnum">{cols.length} cột · Trang {page}</strong>
        </div>
      </div>

      <div className="card sky-catalog-card">
        <div className="card-header">
          <div>
            <h2 className="card-title">{friendlyTitle}</h2>
            <div className="muted">Nhấp vào bất kỳ dòng nào để xem chi tiết &amp; tệp đính kèm · {total} bản ghi</div>
          </div>
          <div className="row">
            <button type="button" className="btn ghost sm" disabled={rows.length === 0} onClick={() => exportRowsToCsv(`${mod.id}.csv`, rows)}>Xuất CSV</button>
            {mod.actions?.includes('next') && (
              <button type="button" className="btn success sm" onClick={doNextSeq}>Cấp số kế tiếp</button>
            )}
            {mod.canCreate && (
              <button type="button" className="btn sm" onClick={() => {
                const init = {}
                ;(mod.fields || []).forEach(f => { init[f.name] = f.name.toLowerCase() === 'flagactive' ? '1' : '' })
                setEditModal({ mode: 'create', row: init })
              }}>+ Thêm mới</button>
            )}
          </div>
        </div>

        <Flash msg={msg} onClose={() => setMsg(null)} />

        <div className="filter-bar">
          {(mod.filters?.length > 0 ? mod.filters : [{ name: 'q', label: 'Từ khóa', type: 'text' }]).map(fl => {
            const ptype = detectPickerType(fl.name)
            if (ptype) {
              return (
                <div className="f-item" key={fl.name} style={{ minWidth: 190 }}>
                  <PickerField label={fl.label} type={ptype} value={filters[fl.name] || ''} onChange={v => setFilters(prev => ({ ...prev, [fl.name]: v }))} />
                </div>
              )
            }
            return (
              <div className="f-item" key={fl.name}>
                <label>{fl.label}</label>
                <input
                  type={fl.type === 'number' ? 'number' : 'text'}
                  value={filters[fl.name] || ''}
                  onChange={e => setFilters(prev => ({ ...prev, [fl.name]: e.target.value }))}
                  onKeyDown={e => e.key === 'Enter' && (setPage(1), load(1, filters, pageSize))}
                />
              </div>
            )
          })}
          <button type="button" className="btn sm" onClick={() => { setPage(1); load(1, filters, pageSize) }}>Tìm kiếm</button>
          <button type="button" className="btn gray sm" onClick={() => { setFilters({}); setPage(1); load(1, {}, pageSize) }}>Làm mới</button>
        </div>

        <div className="table-wrap">
          <table data-no-row-detail="true">
            <thead>
              <tr>
                {displayCols.map(c => <th key={c}>{colLabel(c)}</th>)}
                <th>Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {loading && <tr><td colSpan={Math.max(1, displayCols.length + 1)} className="center muted" style={{ padding: 24 }}>Đang tải dữ liệu...</td></tr>}
              {!loading && rows.length === 0 && <tr><td colSpan={Math.max(1, displayCols.length + 1)} className="center muted" style={{ padding: 24 }}>Chưa có dữ liệu.</td></tr>}
              {!loading && rows.map((row, idx) => {
                const rowFile = extractRowFileInfo(row, mod)
                return (
                  <tr key={getRowKey(row) + '_' + idx} {...clickableRowProps(() => setDetailRow(row), `Xem chi tiết ${getRowKey(row)}`)}>
                    {displayCols.map(c => {
                      const val = row[c]
                      const cl = c.toLowerCase()
                      const meta = fieldMetaMap[cl]
                      if (cl.includes('status') || cl === 'flagactive' || cl.startsWith('flag') || cl.startsWith('is')) {
                        return <td key={c}><StatusBadge value={val} /></td>
                      }
                      if (FILE_PATH_KEYS.includes(cl) && rowFile) {
                        if (rowFile.kind === 'image') {
                          return (
                            <td key={c} onClick={e => e.stopPropagation()}>
                              <div style={{ display: 'flex', alignItems: 'center', gap: 6 }}>
                                <img
                                  src={rowFile.viewUrl || rowFile.fallbackSvg}
                                  alt={rowFile.displayName}
                                  data-zoomable="1"
                                  data-zoom-title={rowFile.displayName}
                                  onError={e => { if (e.currentTarget.src !== rowFile.fallbackSvg) e.currentTarget.src = rowFile.fallbackSvg }}
                                  style={{ width: 42, height: 30, objectFit: 'cover', borderRadius: 6, border: '1px solid #cbd5e1', cursor: 'zoom-in', background: '#f8fafc' }}
                                />
                                <button
                                  type="button"
                                  className="sky-inline-file-chip"
                                  onClick={() => setDetailRow(row)}
                                  title={`Xem trước tệp ${rowFile.displayName}`}
                                >
                                  <Eye size={12} />
                                </button>
                              </div>
                            </td>
                          )
                        }
                        return (
                          <td key={c}>
                            <button
                              type="button"
                              className="sky-inline-file-chip"
                              onClick={e => { e.stopPropagation(); setDetailRow(row) }}
                              title={`Xem trước tệp ${rowFile.displayName}`}
                            >
                              <Eye size={13} />
                              <span>{rowFile.displayName}</span>
                            </button>
                          </td>
                        )
                      }
                      if (meta?.type === 'number' && typeof val === 'number') {
                        return <td key={c} className="right tnum">{fmtNum(val)}</td>
                      }
                      return <td key={c} className={cl.endsWith('code') || cl.endsWith('id') ? 'mono' : ''}>{val === null || val === undefined || val === '' ? '—' : String(val)}</td>
                    })}
                    <td>
                      <div className="row" style={{ gap: 6, flexWrap: 'nowrap' }}>
                        {rowFile && (
                          <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); setDetailRow(row) }}>
                            <Eye size={12} /> Xem tệp
                          </button>
                        )}
                        {mod.canEdit && (
                          <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); setEditModal({ mode: 'edit', row, key: getRowKey(row) }) }}>Sửa</button>
                        )}
                        {mod.canDelete && (
                          <button type="button" className="btn danger xs" onClick={e => { e.stopPropagation(); doDelete(row) }}>Xóa</button>
                        )}
                      </div>
                    </td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        </div>
        <Pager
          page={page}
          pageSize={pageSize}
          total={total}
          onPage={setPage}
          onPageSize={ps => { setPageSize(ps); setPage(1) }}
        />
      </div>

      {detailRow && (
        <Modal
          title={`Chi tiết bản ghi — ${friendlyTitle}`}
          size="wide"
          onClose={() => setDetailRow(null)}
          footer={
            <>
              {detailFileInfo && (
                <a className="btn ghost sm" href={detailFileInfo.downloadUrl} download={detailFileInfo.displayName}>
                  <Download size={14} /> Tải tệp xuống
                </a>
              )}
              {mod.canDelete && (
                <button type="button" className="btn danger sm" onClick={() => { const r = detailRow; setDetailRow(null); doDelete(r) }}>Xóa bản ghi</button>
              )}
              {mod.canEdit && (
                <button type="button" className="btn sm" onClick={() => { const r = detailRow; setDetailRow(null); setEditModal({ mode: 'edit', row: r, key: getRowKey(r) }) }}>Chỉnh sửa</button>
              )}
            </>
          }
        >
          {detailFileInfo && <FilePreviewPanel fileInfo={detailFileInfo} />}
          <div className="dl">
            {Object.entries(detailRow)
              .filter(([, v]) => v === null || typeof v !== 'object')
              .map(([k, v]) => {
                const raw = v === null || v === undefined || v === '' ? '—' : String(v)
                const isJson = typeof v === 'string' && (v.trim().startsWith('{') || v.trim().startsWith('['))
                let formatted = raw
                if (isJson) {
                  try { formatted = JSON.stringify(JSON.parse(v), null, 2) } catch (err) { console.warn('[VinaCore]', err?.message || err); }
                }
                return (
                  <div className="dl-item" key={k} style={isJson ? { gridColumn: '1 / -1' } : undefined}>
                    <span className="k">{colLabel(k)}</span>
                    {isJson
                      ? <pre className="mono" style={{ margin: '4px 0 0', fontSize: 11.5, background: '#f8fafc', padding: 10, borderRadius: 8, overflowX: 'auto', maxHeight: 220 }}>{formatted}</pre>
                      : <span className="v">{raw}</span>}
                  </div>
                )
              })}
          </div>
        </Modal>
      )}

      {editModal && (
        <GenericEditModal
          mod={mod}
          friendlyTitle={friendlyTitle}
          mode={editModal.mode}
          initialRow={editModal.row}
          editKey={editModal.key}
          onClose={() => setEditModal(null)}
          onSaved={(text) => { setEditModal(null); flash(true, text); load(page, filters, pageSize) }}
        />
      )}
    </div>
  )
}

function GenericEditModal({ mod, friendlyTitle, mode, initialRow, editKey, onClose, onSaved }) {
  const fields = mod.fields?.length > 0
    ? mod.fields
    : Object.keys(initialRow || {}).filter(k => !['id', 'orgId', 'logLUDTimeUTC', 'logLUBy'].includes(k)).map(k => ({ name: k, csName: k, label: k, type: 'text' }))

  const [form, setForm] = useState(() => {
    const obj = {}
    fields.forEach(f => {
      const existing = getPropCI(initialRow, f.name) ?? getPropCI(initialRow, f.csName)
      obj[f.name] = existing !== undefined && existing !== null ? String(existing) : ''
    })
    return obj
  })
  const [err, setErr] = useState('')
  const [saving, setSaving] = useState(false)
  const [uploading, setUploading] = useState(false)
  const [uploadedPreview, setUploadedPreview] = useState(null)

  const hasFileField = useMemo(
    () => fields.some(f => FILE_PATH_KEYS.includes(f.name.toLowerCase())),
    [fields]
  )

  const handleLocalDataPick = (e) => {
    const file = e.target.files?.[0]
    e.target.value = ''
    if (!file) return
    const reader = new FileReader()
    reader.onload = () => {
      const dataUrl = typeof reader.result === 'string' ? reader.result : ''
      if (!dataUrl) return
      setForm(prev => {
        const next = { ...prev }
        for (const f of fields) {
          const fl = f.name.toLowerCase()
          if (FILE_PATH_KEYS.includes(fl)) next[f.name] = dataUrl
          else if (FILE_NAME_KEYS.includes(fl)) next[f.name] = file.name
          else if (fl === 'filesize') next[f.name] = String(file.size || 0)
          else if (fl === 'filetype' || fl === 'contenttype') next[f.name] = file.type || 'application/octet-stream'
        }
        return next
      })
      setUploadedPreview(extractRowFileInfo({ filePath: dataUrl, fileName: file.name, fileType: file.type }, mod))
    }
    reader.readAsDataURL(file)
  }

  const liveFormPreview = useMemo(() => {
    if (uploadedPreview) return uploadedPreview
    return extractRowFileInfo(form, mod)
  }, [uploadedPreview, form])

  const handleFileUpload = async (e) => {
    const file = e.target.files?.[0]
    if (!file) return
    setErr('')
    setUploading(true)
    try {
      const fd = new FormData()
      fd.append('file', file)
      const res = await fetch('/api/v1/files/upload', {
        method: 'POST',
        credentials: 'same-origin',
        body: fd,
      })
      const data = await res.json()
      if (!res.ok || !data?.ok) throw new Error(data?.error || `Tải tệp thất bại (${res.status})`)

      setForm(prev => {
        const next = { ...prev }
        for (const f of fields) {
          const fl = f.name.toLowerCase()
          if (FILE_PATH_KEYS.includes(fl)) next[f.name] = data.url
          else if (FILE_NAME_KEYS.includes(fl)) next[f.name] = data.fileName
          else if (fl === 'filemd5hash' || fl === 'md5hash') next[f.name] = data.md5
          else if (fl === 'filesize') next[f.name] = String(data.sizeBytes)
          else if (fl === 'filetype' || fl === 'contenttype') next[f.name] = data.contentType
          else if (fl === 'uploaddtime') next[f.name] = data.uploadDTime
        }
        return next
      })
      setUploadedPreview(extractRowFileInfo({ filePath: data.url, fileName: data.fileName, fileType: data.contentType, fileMD5Hash: data.md5 }))
    } catch (ex) {
      setErr(ex.message || 'Không thể tải tệp lên máy chủ.')
    } finally {
      setUploading(false)
      e.target.value = ''
    }
  }

  const submit = async (e) => {
    e.preventDefault(); setErr(''); setSaving(true)
    try {
      const payload = {}
      fields.forEach(f => {
        const raw = form[f.name]
        if (f.type === 'number') {
          if (raw !== '' && raw !== undefined) payload[f.name] = Number(raw)
        } else if (f.type === 'checkbox') {
          payload[f.name] = raw === 'true' || raw === true
        } else {
          if (raw !== '' || f.required) payload[f.name] = raw ?? ''
        }
      })
      if (mode === 'create') {
        await api.create(mod.path, payload)
        onSaved(`Đã thêm mới ${friendlyTitle} thành công!`)
      } else {
        await api.update(mod.path, editKey, payload, { editNoKey: mod.editNoKey })
        onSaved(`Đã cập nhật ${friendlyTitle} (${editKey}) thành công!`)
      }
    } catch (ex) { setErr(ex.message) }
    finally { setSaving(false) }
  }

  return (
    <Modal
      title={`${mode === 'create' ? 'Thêm mới' : 'Cập nhật'} — ${friendlyTitle}`}
      size="wide"
      onClose={onClose}
      footer={
        <>
          <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
          <button type="submit" form="gen-edit-form" className="btn" disabled={saving || uploading}>
            {saving ? 'Đang lưu...' : 'Lưu dữ liệu'}
          </button>
        </>
      }
    >
      <form id="gen-edit-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} onClose={() => setErr('')} />}

        {hasFileField && (
          <div className="sky-upload-box" style={{ display: 'grid', gap: 8 }}>
            <div className="row" style={{ gap: 8, flexWrap: 'wrap' }}>
              <label className="sky-upload-trigger" style={{ flex: 1 }}>
                <Upload size={16} />
                <span>{uploading ? 'Đang tải tệp lên Cloudflare R2 Free...' : 'Tải tệp lên Cloudflare R2 Free (Ảnh, PDF, Video MP4, Âm thanh)'}</span>
                <input type="file" onChange={handleFileUpload} disabled={uploading} style={{ display: 'none' }} />
              </label>
              <label className="btn ghost sm" style={{ cursor: 'pointer', whiteSpace: 'nowrap' }}>
                Chọn Ảnh / MP4 / PDF (data:)
                <input type="file" accept="image/*,video/mp4,video/webm,application/pdf,.pdf" onChange={handleLocalDataPick} style={{ display: 'none' }} />
              </label>
            </div>
            {liveFormPreview && <FilePreviewPanel fileInfo={liveFormPreview} />}
          </div>
        )}

        <div className="form-grid">
          {fields.map(f => {
            const ptype = detectPickerType(f.name)
            const isKeyEdit = mode === 'edit' && f.name.toLowerCase() === (mod.keyParam || '').toLowerCase()
            if (ptype && !isKeyEdit) {
              return (
                <PickerField
                  key={f.name}
                  label={f.label}
                  type={ptype}
                  required={f.required}
                  value={form[f.name]}
                  onChange={v => setForm(prev => ({ ...prev, [f.name]: v }))}
                />
              )
            }
            if (f.name.toLowerCase() === 'flagactive') {
              return (
                <div key={f.name}>
                  <label>{f.label}</label>
                  <select value={form[f.name] || '1'} onChange={e => setForm(prev => ({ ...prev, [f.name]: e.target.value }))}>
                    <option value="1">Hoạt động (1)</option>
                    <option value="0">Ngưng (0)</option>
                  </select>
                </div>
              )
            }
            return (
              <div key={f.name}>
                <label>{f.label}{f.required && <span style={{ color: 'var(--danger)' }}> *</span>}</label>
                <input
                  type={f.type === 'date' ? 'date' : f.type === 'number' ? 'number' : 'text'}
                  step={f.type === 'number' ? 'any' : undefined}
                  required={f.required}
                  readOnly={isKeyEdit}
                  value={form[f.name] ?? ''}
                  onChange={e => setForm(prev => ({ ...prev, [f.name]: e.target.value }))}
                />
              </div>
            )
          })}
        </div>
      </form>
    </Modal>
  )
}
