import React, { useEffect, useMemo, useState } from 'react'
import {
  AlertTriangle,
  ArrowLeftRight,
  Building2,
  CheckCircle2,
  GitMerge,
  RefreshCw,
  Sparkles,
  X,
} from 'lucide-react'
import { api } from '../api'

export function DuplicateScannerBanner({
  pairs = [],
  loading = false,
  onRefresh,
  onOpenMerge,
}) {
  const highCount = useMemo(
    () => pairs.filter((p) => Number(p.matchScore) >= 90).length,
    [pairs]
  )

  if (!loading && pairs.length === 0) return null

  return (
    <div
      role="region"
      aria-label="Cảnh báo khách hàng trùng lặp"
      style={{
        display: 'flex',
        flexWrap: 'wrap',
        alignItems: 'center',
        justifyContent: 'space-between',
        gap: 10,
        padding: '10px 14px',
        borderRadius: 10,
        border: '1px solid #fed7aa',
        background: '#fff7ed',
        color: '#9a3412',
      }}
    >
      <div style={{ display: 'flex', alignItems: 'center', gap: 10, flexWrap: 'wrap', minWidth: 0 }}>
        <AlertTriangle size={18} color="#ea580c" />
        <div style={{ fontSize: 13 }}>
          {loading ? (
            <strong>Đang quét trùng lặp SĐT chuẩn hóa, Email &amp; Tên khách hàng...</strong>
          ) : (
            <>
              <strong>Phát hiện {pairs.length} cặp khách hàng có dấu hiệu trùng lặp</strong>
              {highCount > 0 && (
                <span style={{ marginLeft: 6, fontSize: 12, fontWeight: 700, color: '#b91c1c' }}>
                  ({highCount} cặp độ tin cậy ≥ 90%)
                </span>
              )}
              <div style={{ fontSize: 12, color: '#7c2d12', marginTop: 2 }}>
                Gộp hồ sơ sẽ chuyển toàn bộ eTicket, Hội thoại và Cuộc gọi sang hồ sơ chính kèm Audit Diff.
              </div>
            </>
          )}
        </div>
      </div>

      <div style={{ display: 'flex', alignItems: 'center', gap: 8, flexWrap: 'wrap' }}>
        {onRefresh && (
          <button
            type="button"
            className="btn ghost xs"
            disabled={loading}
            onClick={onRefresh}
          >
            <RefreshCw size={13} /> Quét lại
          </button>
        )}
        {pairs.length > 0 && onOpenMerge && (
          <button
            type="button"
            className="btn xs"
            style={{ background: '#00703c', color: '#fff', borderColor: '#00703c' }}
            onClick={() => onOpenMerge(pairs[0])}
          >
            <GitMerge size={13} /> So sánh &amp; Gộp ngay ({pairs.length})
          </button>
        )}
      </div>
    </div>
  )
}

export function SelectWinnerField({
  label,
  winnerCode,
  loserCode,
  winnerValue,
  loserValue,
  choice,
  customValue,
  onSelectChoice,
  onCustomChange,
}) {
  return (
    <tr>
      <td style={{ fontWeight: 600, whiteSpace: 'nowrap' }}>{label}</td>
      <td>
        <button
          type="button"
          className={`btn xs ${choice === 'winner' ? '' : 'ghost'}`}
          style={{
            width: '100%',
            justifyContent: 'flex-start',
            textAlign: 'left',
            ...(choice === 'winner'
              ? { background: '#ecfdf5', color: '#00703c', borderColor: '#10b981', fontWeight: 700 }
              : {}),
          }}
          onClick={() => onSelectChoice('winner', winnerValue || '')}
          title={`Chọn từ ${winnerCode}`}
        >
          {winnerValue || '—'}
        </button>
      </td>
      <td>
        <button
          type="button"
          className={`btn xs ${choice === 'loser' ? '' : 'ghost'}`}
          style={{
            width: '100%',
            justifyContent: 'flex-start',
            textAlign: 'left',
            ...(choice === 'loser'
              ? { background: '#fff7ed', color: '#c2410c', borderColor: '#fb923c', fontWeight: 700 }
              : {}),
          }}
          onClick={() => onSelectChoice('loser', loserValue || '')}
          title={`Chọn từ ${loserCode}`}
        >
          {loserValue || '—'}
        </button>
      </td>
      <td>
        <input
          type="text"
          value={customValue}
          onChange={(e) => onCustomChange(e.target.value)}
          aria-label={`Giá trị giữ lại cho ${label}`}
          style={{
            width: '100%',
            minWidth: 150,
            fontSize: 16,
            padding: '5px 8px',
            borderRadius: 6,
            border: '1px solid #cbd5e1',
          }}
        />
      </td>
    </tr>
  )
}

export function EnrichCompanyButton({
  customerIdOrCode,
  customerName = '',
  size = 'sm',
  variant = 'ghost',
  label = 'Làm giàu dữ liệu',
  onEnriched,
  onError,
}) {
  const [busy, setBusy] = useState(false)

  const handleClick = async (e) => {
    e?.stopPropagation?.()
    if (!customerIdOrCode || busy) return
    setBusy(true)
    try {
      const res = await api.customerEnrich(customerIdOrCode, {})
      if (typeof onEnriched === 'function') onEnriched(res)
    } catch (err) {
      if (typeof onError === 'function') onError(err?.message || `Không thể làm giàu dữ liệu cho ${customerName || customerIdOrCode}.`)
    } finally {
      setBusy(false)
    }
  }

  return (
    <button
      type="button"
      className={`btn ${size} ${variant}`}
      disabled={busy || !customerIdOrCode}
      onClick={handleClick}
      title="Tự động tra cứu MST, Ngành nghề, Nhà mạng & Địa bàn doanh nghiệp"
    >
      <Sparkles size={size === 'xs' ? 13 : 14} />
      <span>{busy ? 'Đang làm giàu...' : label}</span>
    </button>
  )
}

export function DuplicateMergeModal({
  open,
  pairs = [],
  initialPair = null,
  onClose,
  onMerged,
}) {
  const [selectedPairKey, setSelectedPairKey] = useState('')
  const [swapped, setSwapped] = useState(false)
  const [choices, setChoices] = useState({
    customerName: 'winner',
    phone: 'winner',
    email: 'winner',
    address: 'winner',
  })
  const [values, setValues] = useState({
    customerName: '',
    phone: '',
    email: '',
    address: '',
  })
  const [note, setNote] = useState('')
  const [busy, setBusy] = useState(false)
  const [err, setErr] = useState('')

  const activePair = useMemo(() => {
    if (!pairs || pairs.length === 0) return initialPair
    return pairs.find((p) => p.pairKey === selectedPairKey) || initialPair || pairs[0]
  }, [pairs, selectedPairKey, initialPair])

  useEffect(() => {
    if (!open) return
    setErr('')
    setSwapped(false)
    const p = initialPair || pairs[0] || null
    setSelectedPairKey(p?.pairKey || '')
  }, [open, initialPair, pairs])

  const winner = activePair ? (swapped ? activePair.secondary : activePair.primary) : null
  const loser = activePair ? (swapped ? activePair.primary : activePair.secondary) : null

  useEffect(() => {
    if (!winner || !loser) return
    setChoices({
      customerName: 'winner',
      phone: winner.phone ? 'winner' : 'loser',
      email: winner.email ? 'winner' : 'loser',
      address: winner.address ? 'winner' : 'loser',
    })
    setValues({
      customerName: winner.customerName || loser.customerName || '',
      phone: winner.phone || loser.phone || '',
      email: winner.email || loser.email || '',
      address: winner.address || loser.address || '',
    })
    setNote('')
  }, [winner?.customerCode, loser?.customerCode])

  if (!open || !activePair || !winner || !loser) return null

  const setFieldChoice = (field, side, val) => {
    setChoices((prev) => ({ ...prev, [field]: side }))
    setValues((prev) => ({ ...prev, [field]: val }))
  }

  const submit = async (e) => {
    e.preventDefault()
    if (!values.customerName.trim()) {
      setErr('Tên khách hàng sau khi gộp không được để trống.')
      return
    }
    setBusy(true)
    setErr('')
    try {
      const res = await api.customerMerge({
        winnerCustomerCode: winner.customerCode,
        loserCustomerCode: loser.customerCode,
        mergedCustomerName: values.customerName.trim(),
        mergedPhone: values.phone.trim() || null,
        mergedEmail: values.email.trim() || null,
        mergedAddress: values.address.trim() || null,
        fieldChoices: choices,
        note: note.trim() || null,
      })
      if (typeof onMerged === 'function') onMerged(res)
      onClose?.()
    } catch (ex) {
      setErr(ex?.message || 'Gộp hồ sơ khách hàng thất bại.')
    } finally {
      setBusy(false)
    }
  }

  const relinkPreview = {
    etickets: (loser.eticketCount || 0),
    tickets: (loser.ticketCount || 0),
    conversations: (loser.conversationCount || 0),
    calls: (loser.callCount || 0),
  }

  return (
    <div
      className="vc-modal-backdrop"
      role="dialog"
      aria-modal="true"
      aria-label="So sánh Side-by-Side & Gộp Khách hàng Trùng lặp"
      onClick={onClose}
    >
      <div
        className="vc-modal"
        style={{ maxWidth: 820, width: 'calc(100vw - 24px)', maxHeight: '90dvh', overflowY: 'auto' }}
        onClick={(e) => e.stopPropagation()}
      >
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', gap: 10, marginBottom: 12 }}>
          <div>
            <div style={{ display: 'flex', alignItems: 'center', gap: 8, flexWrap: 'wrap' }}>
              <h3 style={{ margin: 0, fontSize: 16.5, color: '#0f172a' }}>
                So sánh Side-by-Side &amp; Gộp Khách hàng 360°
              </h3>
              <span
                className="tabular-nums"
                style={{
                  fontSize: 12,
                  fontWeight: 700,
                  padding: '2px 8px',
                  borderRadius: 999,
                  background: '#fef2f2',
                  color: '#b91c1c',
                  border: '1px solid #fecaca',
                }}
              >
                Khớp {activePair.matchScore}%
              </span>
            </div>
            <div className="muted" style={{ fontSize: 12.5, marginTop: 2 }}>
              {activePair.matchReason} {activePair.normalizedPhone ? `· SĐT chuẩn hóa: ${activePair.normalizedPhone}` : ''}
            </div>
          </div>
          <button type="button" className="btn xs ghost" onClick={onClose} aria-label="Đóng hộp thoại gộp">
            <X size={15} /> Đóng
          </button>
        </div>

        {pairs.length > 1 && (
          <div style={{ marginBottom: 12 }}>
            <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 12.5, fontWeight: 600 }}>
              Chọn cặp trùng lặp cần xử lý ({pairs.length} cặp)
              <select
                value={activePair.pairKey}
                onChange={(e) => {
                  setSelectedPairKey(e.target.value)
                  setSwapped(false)
                }}
                style={{ fontSize: 16, padding: '6px 10px', borderRadius: 8, border: '1px solid #cbd5e1', background: '#fff' }}
              >
                {pairs.map((p) => (
                  <option key={p.pairKey} value={p.pairKey}>
                    [{p.matchScore}%] {p.primary.customerCode} ({p.primary.customerName}) ↔ {p.secondary.customerCode} ({p.secondary.customerName})
                  </option>
                ))}
              </select>
            </label>
          </div>
        )}

        <div
          style={{
            display: 'flex',
            flexWrap: 'wrap',
            justifyContent: 'space-between',
            alignItems: 'center',
            gap: 8,
            padding: '8px 12px',
            borderRadius: 8,
            background: '#f8fafc',
            border: '1px solid #e2e8f0',
            marginBottom: 12,
            fontSize: 12.5,
          }}
        >
          <div>
            Hồ sơ giữ lại (Winner): <strong style={{ color: '#00703c' }}>{winner.customerCode}</strong>
            <span style={{ margin: '0 8px', color: '#94a3b8' }}>⇐</span>
            Hồ sơ gộp &amp; lưu trữ (Loser): <strong style={{ color: '#c2410c' }}>{loser.customerCode}</strong>
          </div>
          <button
            type="button"
            className="btn xs ghost"
            onClick={() => setSwapped((s) => !s)}
          >
            <ArrowLeftRight size={13} /> Đảo chiều Winner / Loser
          </button>
        </div>

        {err && (
          <div className="flash err" role="alert" style={{ marginBottom: 10 }}>
            <span>{err}</span>
          </div>
        )}

        <form onSubmit={submit} style={{ display: 'flex', flexDirection: 'column', gap: 12 }}>
          <div style={{ overflowX: 'auto', maxWidth: '100%' }}>
            <table className="tbl" style={{ width: '100%', fontSize: 13 }}>
              <thead>
                <tr>
                  <th>Trường thông tin</th>
                  <th style={{ color: '#00703c' }}>Hồ sơ chính ({winner.customerCode})</th>
                  <th style={{ color: '#c2410c' }}>Hồ sơ gộp ({loser.customerCode})</th>
                  <th>Giá trị giữ lại</th>
                </tr>
              </thead>
              <tbody>
                <SelectWinnerField
                  label="Tên khách hàng *"
                  winnerCode={winner.customerCode}
                  loserCode={loser.customerCode}
                  winnerValue={winner.customerName}
                  loserValue={loser.customerName}
                  choice={choices.customerName}
                  customValue={values.customerName}
                  onSelectChoice={(side, val) => setFieldChoice('customerName', side, val)}
                  onCustomChange={(v) => setValues((p) => ({ ...p, customerName: v }))}
                />
                <SelectWinnerField
                  label="Số điện thoại"
                  winnerCode={winner.customerCode}
                  loserCode={loser.customerCode}
                  winnerValue={winner.phone}
                  loserValue={loser.phone}
                  choice={choices.phone}
                  customValue={values.phone}
                  onSelectChoice={(side, val) => setFieldChoice('phone', side, val)}
                  onCustomChange={(v) => setValues((p) => ({ ...p, phone: v }))}
                />
                <SelectWinnerField
                  label="Email"
                  winnerCode={winner.customerCode}
                  loserCode={loser.customerCode}
                  winnerValue={winner.email}
                  loserValue={loser.email}
                  choice={choices.email}
                  customValue={values.email}
                  onSelectChoice={(side, val) => setFieldChoice('email', side, val)}
                  onCustomChange={(v) => setValues((p) => ({ ...p, email: v }))}
                />
                <SelectWinnerField
                  label="Địa chỉ"
                  winnerCode={winner.customerCode}
                  loserCode={loser.customerCode}
                  winnerValue={winner.address}
                  loserValue={loser.address}
                  choice={choices.address}
                  customValue={values.address}
                  onSelectChoice={(side, val) => setFieldChoice('address', side, val)}
                  onCustomChange={(v) => setValues((p) => ({ ...p, address: v }))}
                />
              </tbody>
            </table>
          </div>

          <div
            style={{
              display: 'flex',
              flexWrap: 'wrap',
              gap: 10,
              padding: '10px 12px',
              borderRadius: 8,
              background: '#ecfdf5',
              border: '1px solid #a7f3d0',
              fontSize: 12.5,
              color: '#065f46',
            }}
          >
            <CheckCircle2 size={16} />
            <span>
              <strong>Liên kết sẽ chuyển sang {winner.customerCode}:</strong>{' '}
              {relinkPreview.etickets} eTicket · {relinkPreview.tickets} Phiếu nhanh ·{' '}
              {relinkPreview.conversations} Hội thoại · {relinkPreview.calls} Cuộc gọi
            </span>
          </div>

          <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
            Ghi chú kiểm toán (Merge Audit Note)
            <input
              type="text"
              value={note}
              onChange={(e) => setNote(e.target.value)}
              placeholder="VD: Xác minh trùng SĐT qua tổng đài, hợp nhất hồ sơ 360°"
              style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
            />
          </label>

          <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8, flexWrap: 'wrap' }}>
            <button type="button" className="btn ghost sm" onClick={onClose}>
              Hủy
            </button>
            <button
              type="submit"
              className="btn sm"
              style={{ background: '#00703c', color: '#fff', borderColor: '#00703c' }}
              disabled={busy}
            >
              <GitMerge size={14} /> {busy ? 'Đang hợp nhất & relink FK...' : 'Xác nhận Gộp & Relink 360°'}
            </button>
          </div>
        </form>
      </div>
    </div>
  )
}

export const SideBySideMergeModal = DuplicateMergeModal
export default DuplicateMergeModal
