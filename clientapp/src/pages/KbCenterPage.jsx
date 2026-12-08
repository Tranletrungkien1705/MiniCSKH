/**
 * KbCenterPage.jsx — Trung tâm Tri thức CSKH (Knowledge Base).
 * Hỗ trợ tạo, chỉnh sửa, xuất bản/ẩn bài viết hướng dẫn và tra cứu nhanh khi xử lý yêu cầu khách hàng.
 */
import React, { useEffect, useState } from 'react'
import { api, exportRowsToCsv, fmtDateTime } from '../api'
import { Flash, Modal, Pager, PickerField, clickableRowProps } from '../components/UiKit'

/** Trang quản trị Kho tri thức CSKH */
export default function KbCenterPage() {
  const [rows, setRows] = useState([])
  const [total, setTotal] = useState(0)
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)
  const [q, setQ] = useState('')
  const [viewPost, setViewPost] = useState(null)
  const [editPost, setEditPost] = useState(null)
  const [msg, setMsg] = useState(null)

  const flash = (ok, text) => { setMsg({ ok, text }); if (ok) setTimeout(() => setMsg(null), 4000) }

  const load = async (p = page, ps = pageSize) => {
    try {
      const r = await api.kbPosts({ q, page: p, pageSize: ps })
      setRows(r.items); setTotal(r.total)
    } catch (e) { flash(false, e.message) }
  }
  useEffect(() => { load(page, pageSize) }, [page, pageSize])

  return (
    <div className="card">
      <div className="card-header">
        <div>
          <h2 className="card-title">Kho Tri thức CSKH</h2>
          <div className="muted">Quản lý bài viết hướng dẫn, chính sách, tra cứu nhanh khi xử lý eTicket</div>
        </div>
        <div className="row">
          <button type="button" className="btn ghost sm" disabled={rows.length === 0} onClick={() => api.exportTableXlsx({
            title: 'KHO TRI THỨC CSKH',
            sheetName: 'KB_Post',
            fileName: 'kb-posts.xlsx',
            columns: [
              { header: 'Mã bài', key: 'postId', width: 16 },
              { header: 'Tiêu đề', key: 'title', width: 38 },
              { header: 'Danh mục', key: 'categoryCode', width: 16 },
              { header: 'Lượt xem', key: 'viewCount', width: 12 },
              { header: 'Xuất bản', key: 'isPublished', width: 12 }
            ],
            rows
          }).catch(e => flash(false, e.message))}>Xuất Excel (.xlsx)</button>
          <button type="button" className="btn ghost sm" disabled={rows.length === 0} onClick={() => api.exportTablePdf({
            title: 'KHO TRI THỨC CSKH',
            subtitle: `${rows.length} bài viết hiển thị`,
            fileName: 'kb-posts.pdf',
            columns: [
              { header: 'Mã bài', key: 'postId', width: 16 },
              { header: 'Tiêu đề', key: 'title', width: 42 },
              { header: 'Danh mục', key: 'categoryCode', width: 16 },
              { header: 'Lượt xem', key: 'viewCount', width: 12 }
            ],
            rows
          }).catch(e => flash(false, e.message))}>In / Tải PDF</button>
          <button type="button" className="btn ghost sm" onClick={() => exportRowsToCsv('kb-posts.csv', rows)}>Xuất CSV</button>
          <button type="button" className="btn sm" onClick={() => setEditPost({ mode: 'create', row: { postId: `KB${Date.now().toString().slice(-6)}`, title: '', categoryCode: 'CHUNG', summary: '', content: '', isPublished: true } })}>+ Tạo bài viết</button>
        </div>
      </div>
      <Flash msg={msg} onClose={() => setMsg(null)} />

      <div className="filter-bar">
        <div className="f-item" style={{ minWidth: 260 }}>
          <label>Từ khóa</label>
          <input value={q} onChange={e => setQ(e.target.value)} onKeyDown={e => e.key === 'Enter' && load(1)} placeholder="Tìm tiêu đề, nội dung..." />
        </div>
        <button type="button" className="btn sm" onClick={() => { setPage(1); load(1) }}>Tìm kiếm</button>
      </div>

      <div className="table-wrap">
        <table>
          <thead><tr><th>Mã bài</th><th>Tiêu đề</th><th>Danh mục</th><th>Lượt xem</th><th>Xuất bản</th><th>Cập nhật</th><th>Thao tác</th></tr></thead>
          <tbody>
            {rows.map(p => (
              <tr key={p.postId} {...clickableRowProps(() => api.kbPostGet(p.postId).then(setViewPost), `Xem bài viết ${p.title}`)}>
                <td className="mono"><b>{p.postId}</b></td>
                <td><b>{p.title}</b><div className="muted" style={{ fontSize: 12 }}>{p.summary || ''}</div></td>
                <td><span className="pill">{p.categoryCode}</span></td>
                <td>{p.viewCount}</td>
                <td>{p.isPublished ? <span className="badge success">Đã xuất bản</span> : <span className="badge warning">Nháp</span>}</td>
                <td>{fmtDateTime(p.modifiedDate || p.createdDate)}</td>
                <td>
                  <div className="row">
                    <button type="button" className="btn ghost xs" onClick={async e => {
                      e.stopPropagation(); await api.kbPostTogglePublish(p.postId); load(page)
                    }}>{p.isPublished ? 'Ẩn' : 'Xuất bản'}</button>
                    <button type="button" className="btn ghost xs" onClick={e => { e.stopPropagation(); setEditPost({ mode: 'edit', row: p }) }}>Sửa</button>
                    <button type="button" className="btn danger xs" onClick={async e => {
                      e.stopPropagation(); if (!window.confirm(`Xóa bài viết ${p.postId}?`)) return
                      await api.kbPostDelete(p.postId); flash(true, 'Đã xóa bài viết.'); load(page)
                    }}>Xóa</button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <Pager page={page} pageSize={pageSize} total={total} onPage={setPage} onPageSize={ps => { setPageSize(ps); setPage(1) }} />

      {viewPost && (
        <Modal
          title={viewPost.title}
          size="wide"
          onClose={() => setViewPost(null)}
          footer={
            <>
              <a
                className="btn ghost sm"
                href={`/portal?q=${encodeURIComponent(viewPost.title || '')}`}
                target="_blank"
                rel="noreferrer"
              >
                Xem trên Cổng Khách hàng ↗
              </a>
              <button
                type="button"
                className="btn ghost sm"
                onClick={async () => {
                  const res = await api.kbPostTogglePublish(viewPost.postId)
                  setViewPost(res?.data || { ...viewPost, isPublished: !viewPost.isPublished })
                  flash(true, 'Đã cập nhật trạng thái xuất bản.')
                  load(page)
                }}
              >
                {viewPost.isPublished ? 'Ẩn bài viết' : 'Xuất bản ngay'}
              </button>
              <button
                type="button"
                className="btn sm"
                onClick={() => {
                  const p = viewPost
                  setViewPost(null)
                  setEditPost({ mode: 'edit', row: p })
                }}
              >
                Chỉnh sửa bài viết
              </button>
            </>
          }
        >
          <div className="muted" style={{ marginBottom: 10 }}>
            Mã: <span className="mono">{viewPost.postId}</span> · Danh mục: <b>{viewPost.categoryCode}</b> · Lượt xem: <b>{viewPost.viewCount}</b> · {viewPost.isPublished ? 'Đã xuất bản' : 'Bản nháp'}
          </div>
          {viewPost.summary && <div className="card" style={{ background: '#f8fafc', padding: 12 }}>{viewPost.summary}</div>}
          <div style={{ whiteSpace: 'pre-wrap', lineHeight: 1.7 }}>{viewPost.content}</div>
        </Modal>
      )}

      {editPost && (
        <KbEditModal
          mode={editPost.mode}
          initial={editPost.row}
          onClose={() => setEditPost(null)}
          onSaved={() => { setEditPost(null); flash(true, 'Đã lưu bài viết KB.'); load(page) }}
        />
      )}
    </div>
  )
}

function KbEditModal({ mode, initial, onClose, onSaved }) {
  const [f, setF] = useState({ ...initial })
  const [err, setErr] = useState('')
  const submit = async (e) => {
    e.preventDefault()
    try {
      if (mode === 'create') await api.kbPostCreate(f)
      else await api.kbPostUpdate(f.postId, f)
      onSaved()
    } catch (ex) { setErr(ex.message) }
  }
  return (
    <Modal title={mode === 'create' ? 'Tạo bài viết KB' : `Sửa bài viết ${f.postId}`} size="wide" onClose={onClose} footer={
      <>
        <button type="button" className="btn gray" onClick={onClose}>Hủy</button>
        <button type="submit" form="kb-form" className="btn">Lưu bài viết</button>
      </>
    }>
      <form id="kb-form" onSubmit={submit}>
        {err && <Flash msg={{ ok: false, text: err }} />}
        <div className="form-grid">
          <div><label>Mã bài viết *</label><input value={f.postId} readOnly={mode === 'edit'} onChange={e => setF({ ...f, postId: e.target.value })} required /></div>
          <PickerField label="Danh mục KB" type="kbCategory" value={f.categoryCode} onChange={v => setF({ ...f, categoryCode: v })} />
          <div style={{ gridColumn: '1 / -1' }}><label>Tiêu đề *</label><input value={f.title} onChange={e => setF({ ...f, title: e.target.value })} required /></div>
          <div style={{ gridColumn: '1 / -1' }}><label>Tóm tắt</label><input value={f.summary || ''} onChange={e => setF({ ...f, summary: e.target.value })} /></div>
          <div style={{ gridColumn: '1 / -1' }}><label>Nội dung chi tiết *</label><textarea rows={6} value={f.content} onChange={e => setF({ ...f, content: e.target.value })} required /></div>
        </div>
      </form>
    </Modal>
  )
}
