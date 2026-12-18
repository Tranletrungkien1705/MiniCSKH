/**
 * SkyCsWorkspace.jsx — Khung làm việc chuẩn thương mại SkyCS:
 * - Cột tìm kiếm & lọc bên trái 248px nền trắng, có thể thu gọn, nút "Tìm kiếm" xanh #00703c dính đáy.
 * - Dải tab đếm trạng thái 1-click phía trên lưới dữ liệu.
 * - Thanh công cụ lưới 38px gọn gàng: hiển thị 15/25/50/100, phân trang < 1 >, tổng dòng, ẩn/hiện cột.
 * - Lưới dữ liệu nền trắng thuần chuẩn DevExtreme với viền mảnh #e8ecf0.
 */
import React, { useEffect, useRef, useState } from 'react'
import {
  ChevronLeft,
  ChevronRight,
  Filter,
  PanelLeftClose,
  PanelLeftOpen,
  RotateCcw,
  Search,
  SlidersHorizontal,
  X,
} from 'lucide-react'

export function SkyCsSplitWorkspace({
  filterTitle = 'Tìm kiếm',
  filterFields,
  onSearch,
  onReset,
  searchBusy = false,
  statusTabs = null,
  activeStatusTab = '',
  onStatusTabChange = null,
  toolbarLeft = null,
  page = 1,
  pageSize = 15,
  total = 0,
  onPage,
  onPageSize,
  columns = [],
  visibleCols = null,
  onToggleCol = null,
  onResetCols = null,
  savedViewsBar = null,
  banner = null,
  children,
}) {
  const [filterOpen, setFilterOpen] = useState(() => {
    if (typeof window !== 'undefined' && window.innerWidth <= 960) return false
    return true
  })
  const [colMenuOpen, setColMenuOpen] = useState(false)
  const colMenuRef = useRef(null)

  useEffect(() => {
    const onDown = (e) => {
      if (colMenuRef.current && !colMenuRef.current.contains(e.target)) {
        setColMenuOpen(false)
      }
    }
    document.addEventListener('mousedown', onDown)
    return () => document.removeEventListener('mousedown', onDown)
  }, [])

  const size = Number(pageSize) || 15
  const totalCount = Number(total) || 0
  const totalPages = Math.max(1, Math.ceil(totalCount / size))
  const curPage = Math.min(Math.max(1, Number(page) || 1), totalPages)
  const fromIdx = totalCount === 0 ? 0 : (curPage - 1) * size + 1
  const toIdx = totalCount === 0 ? 0 : Math.min(totalCount, curPage * size)

  const handleSubmit = (e) => {
    e.preventDefault()
    onSearch?.()
    if (typeof window !== 'undefined' && window.innerWidth <= 960) {
      setFilterOpen(false)
    }
  }

  return (
    <div className={`sky-workspace ${filterOpen ? 'filter-open' : 'filter-closed'}`}>
      {filterOpen && (
        <div
          className="sky-filter-backdrop"
          aria-hidden="true"
          onClick={() => setFilterOpen(false)}
        />
      )}

      {filterOpen && (
        <aside className="sky-filter-pane" aria-label={filterTitle}>
          <div className="sky-filter-head">
            <div className="sky-filter-title">
              <Search size={15} strokeWidth={2} aria-hidden="true" />
              <span>{filterTitle}</span>
            </div>
            <div className="sky-filter-head-actions">
              {onReset && (
                <button
                  type="button"
                  className="sky-icon-btn"
                  title="Xóa điều kiện lọc"
                  aria-label="Xóa điều kiện lọc"
                  onClick={onReset}
                >
                  <RotateCcw size={14} strokeWidth={1.9} />
                </button>
              )}
              <button
                type="button"
                className="sky-icon-btn"
                title="Thu gọn thanh tìm kiếm"
                aria-label="Thu gọn thanh tìm kiếm"
                onClick={() => setFilterOpen(false)}
              >
                <PanelLeftClose size={15} strokeWidth={1.9} />
              </button>
            </div>
          </div>

          <form className="sky-filter-form" onSubmit={handleSubmit}>
            <div className="sky-filter-body">
              {filterFields}
            </div>
            <div className="sky-filter-foot">
              <button type="submit" className="sky-search-submit" disabled={searchBusy}>
                {searchBusy ? 'Đang tìm...' : 'Tìm kiếm'}
              </button>
              {onReset && (
                <button type="button" className="sky-reset-link" onClick={onReset}>
                  Xóa lọc
                </button>
              )}
            </div>
          </form>
        </aside>
      )}

      <section className="sky-grid-main">
        {Array.isArray(statusTabs) && statusTabs.length > 0 && (
          <div className="sky-status-tabs" role="tablist" aria-label="Lọc nhanh theo trạng thái">
            {statusTabs.map((t) => {
              const active = activeStatusTab === t.key
              return (
                <button
                  key={t.key}
                  type="button"
                  role="tab"
                  aria-selected={active}
                  className={`sky-status-tab ${active ? 'active' : ''}`}
                  onClick={() => onStatusTabChange?.(t.key)}
                >
                  <span>{t.label}</span>
                  {t.count !== undefined && (
                    <span className={`sky-status-count ${t.tone || ''}`}>({t.count})</span>
                  )}
                </button>
              )
            })}
          </div>
        )}

        {savedViewsBar && (
          <div style={{ padding: '6px 12px 0', borderBottom: '1px solid #eef2f6', background: '#ffffff' }}>
            {savedViewsBar}
          </div>
        )}

        <div className="sky-grid-toolbar">
          <div className="sky-grid-toolbar-left">
            {!filterOpen && (
              <button
                type="button"
                className="sky-filter-reopen-btn"
                onClick={() => setFilterOpen(true)}
                title="Mở bộ lọc tìm kiếm"
              >
                <PanelLeftOpen size={15} strokeWidth={1.9} aria-hidden="true" />
                <span>Bộ lọc</span>
              </button>
            )}
            <button
              type="button"
              className="sky-mobile-filter-btn"
              onClick={() => setFilterOpen((v) => !v)}
            >
              <Filter size={14} strokeWidth={1.9} aria-hidden="true" />
              <span>Tìm kiếm</span>
            </button>
            {toolbarLeft}
          </div>

          <div className="sky-grid-toolbar-right">
            {onPageSize && (
              <label className="sky-pagesize-wrap">
                <span>Hiển thị</span>
                <select
                  aria-label="Số dòng mỗi trang"
                  value={size}
                  onChange={(e) => onPageSize(Number(e.target.value))}
                >
                  <option value={15}>15</option>
                  <option value={25}>25</option>
                  <option value={50}>50</option>
                  <option value={100}>100</option>
                </select>
              </label>
            )}

            {onPage && (
              <div className="sky-pager-inline">
                <button
                  type="button"
                  className="sky-icon-btn"
                  disabled={curPage <= 1}
                  onClick={() => onPage(curPage - 1)}
                  aria-label="Trang trước"
                >
                  <ChevronLeft size={15} strokeWidth={2} />
                </button>
                <span className="sky-page-num">{curPage}</span>
                <button
                  type="button"
                  className="sky-icon-btn"
                  disabled={curPage >= totalPages}
                  onClick={() => onPage(curPage + 1)}
                  aria-label="Trang sau"
                >
                  <ChevronRight size={15} strokeWidth={2} />
                </button>
                <span className="sky-range-text">
                  {fromIdx}-{toIdx} trong {totalCount}
                </span>
              </div>
            )}

            {columns.length > 0 && visibleCols && onToggleCol && (
              <div className="sky-col-menu-wrap" ref={colMenuRef}>
                <button
                  type="button"
                  className={`sky-icon-btn ${colMenuOpen ? 'active' : ''}`}
                  title="Tùy chỉnh hiển thị cột"
                  aria-label="Tùy chỉnh hiển thị cột"
                  aria-expanded={colMenuOpen}
                  onClick={() => setColMenuOpen((v) => !v)}
                >
                  <SlidersHorizontal size={15} strokeWidth={1.9} />
                </button>
                {colMenuOpen && (
                  <div className="sky-col-popover" role="dialog" aria-label="Hiển thị cột">
                    <div className="sky-col-popover-head">
                      <strong>Hiển thị cột</strong>
                      {onResetCols && (
                        <button type="button" className="sky-link-xs" onClick={onResetCols}>
                          Mặc định
                        </button>
                      )}
                    </div>
                    <div className="sky-col-popover-list">
                      {columns.map((c) => (
                        <label key={c.key} className="sky-col-check">
                          <input
                            type="checkbox"
                            checked={visibleCols[c.key] !== false}
                            onChange={() => onToggleCol(c.key)}
                          />
                          <span>{c.label}</span>
                        </label>
                      ))}
                    </div>
                  </div>
                )}
              </div>
            )}
          </div>
        </div>

        {banner && <div className="sky-grid-banner">{banner}</div>}

        <div className="sky-grid-wrap">
          {children}
        </div>
      </section>
    </div>
  )
}

export function SkyField({ label, required = false, children }) {
  return (
    <div className="sky-field">
      <label className="sky-field-label">
        {label}
        {required && <span className="sky-req">*</span>}
      </label>
      {children}
    </div>
  )
}
