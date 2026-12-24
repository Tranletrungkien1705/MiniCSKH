import React, { useEffect, useState } from 'react'
import {
  CheckCircle2,
  FlaskConical,
  Plus,
  Save,
  Trash2,
  X,
} from 'lucide-react'
import { api } from '../api'

const CONDITION_FIELDS = [
  { value: 'ElapsedMinutes', label: 'Thời gian chờ SLA (phút)' },
  { value: 'TicketPriority', label: 'Mức ưu tiên Ticket' },
  { value: 'TicketType', label: 'Loại Ticket' },
  { value: 'TicketStatus', label: 'Trạng thái Ticket' },
  { value: 'DepartmentCode', label: 'Phòng ban phụ trách' },
  { value: 'ReceptionChannel', label: 'Kênh tiếp nhận' },
]

const CONDITION_OPERATORS = [
  { value: 'gte', label: 'Lớn hơn hoặc bằng (≥)' },
  { value: 'equals', label: 'Bằng (=)' },
  { value: 'not_equals', label: 'Khác (≠)' },
  { value: 'contains', label: 'Chứa từ khóa' },
  { value: 'in', label: 'Nằm trong danh sách (A,B)' },
  { value: 'lte', label: 'Nhỏ hơn hoặc bằng (≤)' },
]

const ACTION_TYPES = [
  { value: 'ESCALATE', label: 'Nâng cấp cấp độ SLA & Vai trò' },
  { value: 'NOTIFY_CHANNEL', label: 'Gửi cảnh báo đa kênh (App/Zalo/Email)' },
  { value: 'SEND_ZNS', label: 'Gửi ZNS / SMS xin lỗi khách hàng' },
  { value: 'ASSIGN_QUEUE', label: 'Chuyển sang hàng đợi phản ứng nhanh' },
  { value: 'ADD_TAG', label: 'Gắn nhãn theo dõi tự động' },
]

function buildInitialDraft(rule) {
  if (!rule) {
    return {
      ruleCode: '',
      name: '',
      thresholdMinutes: 30,
      ticketPriority: 'HIGH',
      ticketType: 'COMPLAINT',
      escalationLevel: 'L2',
      targetRole: 'Trưởng phòng CSKH',
      actionChannel: 'APP_PUSH + ZALO_OA',
      actionDescription: '',
      isActive: true,
      conditions: [
        { field: 'ElapsedMinutes', operator: 'gte', value: '30' },
        { field: 'TicketPriority', operator: 'equals', value: 'HIGH' },
      ],
      actions: [
        { actionType: 'ESCALATE', target: 'L2 → Trưởng phòng CSKH', description: 'Nâng cấp SLA tự động' },
        { actionType: 'NOTIFY_CHANNEL', target: 'APP_PUSH + ZALO_OA', description: 'Gửi thông báo tức thời' },
      ],
    }
  }
  return {
    ruleCode: rule.ruleCode || '',
    name: rule.name || '',
    thresholdMinutes: rule.thresholdMinutes || 30,
    ticketPriority: rule.ticketPriority || 'HIGH',
    ticketType: rule.ticketType || 'ALL',
    escalationLevel: rule.escalationLevel || 'L2',
    targetRole: rule.targetRole || 'Trưởng phòng CSKH',
    actionChannel: rule.actionChannel || 'APP_PUSH + EMAIL',
    actionDescription: rule.actionDescription || '',
    isActive: rule.isActive !== false,
    conditions: Array.isArray(rule.conditions) && rule.conditions.length > 0
      ? rule.conditions.map((c) => ({ field: c.field, operator: c.operator, value: c.value }))
      : [
          { field: 'ElapsedMinutes', operator: 'gte', value: String(rule.thresholdMinutes || 30) },
          ...(rule.ticketPriority && rule.ticketPriority !== 'ALL'
            ? [{ field: 'TicketPriority', operator: 'equals', value: rule.ticketPriority }]
            : []),
        ],
    actions: Array.isArray(rule.actions) && rule.actions.length > 0
      ? rule.actions.map((a) => ({ actionType: a.actionType, target: a.target, description: a.description || '' }))
      : [
          { actionType: 'ESCALATE', target: `${rule.escalationLevel || 'L1'} → ${rule.targetRole || 'Tổ trưởng CSKH'}`, description: rule.actionDescription || '' },
        ],
  }
}

export function ConditionActionBuilderDrawer({
  open,
  rule = null,
  initialDryRun = null,
  onClose,
  onSaved,
}) {
  const [draft, setDraft] = useState(() => buildInitialDraft(rule))
  const [busy, setBusy] = useState(false)
  const [dryRunBusy, setDryRunBusy] = useState(false)
  const [dryRunResult, setDryRunResult] = useState(null)
  const [err, setErr] = useState('')

  useEffect(() => {
    if (!open) return
    setDraft(buildInitialDraft(rule))
    setDryRunResult(initialDryRun || null)
    setErr('')
  }, [open, rule, initialDryRun])

  if (!open) return null

  const updateCondition = (idx, patch) => {
    setDraft((p) => ({
      ...p,
      conditions: p.conditions.map((c, i) => (i === idx ? { ...c, ...patch } : c)),
    }))
  }

  const addCondition = () => {
    setDraft((p) => ({
      ...p,
      conditions: [...p.conditions, { field: 'TicketType', operator: 'equals', value: 'COMPLAINT' }],
    }))
  }

  const removeCondition = (idx) => {
    setDraft((p) => ({
      ...p,
      conditions: p.conditions.filter((_, i) => i !== idx),
    }))
  }

  const updateAction = (idx, patch) => {
    setDraft((p) => ({
      ...p,
      actions: p.actions.map((a, i) => (i === idx ? { ...a, ...patch } : a)),
    }))
  }

  const addAction = () => {
    setDraft((p) => ({
      ...p,
      actions: [...p.actions, { actionType: 'NOTIFY_CHANNEL', target: 'ZALO_OA + EMAIL', description: 'Gửi cảnh báo SLA' }],
    }))
  }

  const removeAction = (idx) => {
    setDraft((p) => ({
      ...p,
      actions: p.actions.filter((_, i) => i !== idx),
    }))
  }

  const handleDryRun = async () => {
    setDryRunBusy(true)
    setErr('')
    try {
      const payload = {
        ruleId: rule?.id || null,
        name: draft.name.trim() || 'Luật nháp (Dry-run)',
        ticketPriority: draft.ticketPriority,
        ticketType: draft.ticketType,
        thresholdMinutes: Number(draft.thresholdMinutes) || 30,
        escalationLevel: draft.escalationLevel,
        targetRole: draft.targetRole,
        actionChannel: draft.actionChannel,
        actionDescription: draft.actionDescription,
        conditions: draft.conditions,
        actions: draft.actions,
      }
      const res = await api.automationRuleDryRun(payload)
      setDryRunResult(res)
    } catch (ex) {
      setErr(ex?.message || 'Chạy thử Dry-run thất bại.')
    } finally {
      setDryRunBusy(false)
    }
  }

  const handleSave = async (e) => {
    e.preventDefault()
    if (!draft.name.trim()) {
      setErr('Vui lòng nhập tên luật tự động hóa SLA.')
      return
    }
    setBusy(true)
    setErr('')
    try {
      const payload = {
        ruleCode: draft.ruleCode.trim() || null,
        name: draft.name.trim(),
        ticketPriority: draft.ticketPriority,
        ticketType: draft.ticketType,
        thresholdMinutes: Number(draft.thresholdMinutes) || 30,
        escalationLevel: draft.escalationLevel,
        targetRole: draft.targetRole.trim() || 'Trưởng phòng CSKH',
        actionChannel: draft.actionChannel.trim() || 'APP_PUSH + ZALO_OA',
        actionDescription:
          draft.actionDescription.trim() ||
          draft.actions.map((a) => `${a.actionType}: ${a.target}`).join(' | '),
        isActive: draft.isActive,
        conditions: draft.conditions,
        actions: draft.actions,
      }
      const saved = rule?.id
        ? await api.automationRuleUpdate(rule.id, payload)
        : await api.automationRuleCreate(payload)
      onSaved?.(saved, Boolean(rule?.id))
      onClose?.()
    } catch (ex) {
      setErr(ex?.message || 'Lưu luật tự động hóa thất bại.')
    } finally {
      setBusy(false)
    }
  }

  return (
    <div
      className="vc-modal-backdrop"
      role="dialog"
      aria-modal="true"
      aria-label="Trình thiết kế Điều kiện & Hành động Luật SLA"
      onClick={onClose}
      style={{ justifyContent: 'flex-end', alignItems: 'stretch', padding: 0 }}
    >
      <div
        className="vc-modal"
        onClick={(e) => e.stopPropagation()}
        style={{
          width: 'min(100vw, 680px)',
          maxWidth: '100vw',
          height: '100dvh',
          maxHeight: '100dvh',
          borderRadius: 0,
          margin: 0,
          overflowY: 'auto',
          display: 'flex',
          flexDirection: 'column',
          gap: 14,
          padding: 18,
        }}
      >
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', gap: 10, borderBottom: '1px solid #e2e8f0', paddingBottom: 12 }}>
          <div>
            <span style={{ fontSize: 11.5, fontWeight: 700, color: '#8e53b0', textTransform: 'uppercase', letterSpacing: 0.4 }}>
              Condition → Action Rule Builder &amp; Dry-Run
            </span>
            <h3 style={{ margin: '2px 0 0', fontSize: 17, color: '#0f172a' }}>
              {rule?.id ? `Chỉnh sửa luật ${rule.ruleCode}` : 'Thiết kế Luật Tự động hóa SLA mới'}
            </h3>
          </div>
          <button type="button" className="btn xs ghost" onClick={onClose} aria-label="Đóng trình thiết kế luật">
            <X size={16} /> Đóng
          </button>
        </div>

        {err && (
          <div className="flash err" role="alert" style={{ marginBottom: 0 }}>
            <span>{err}</span>
          </div>
        )}

        <form onSubmit={handleSave} style={{ display: 'flex', flexDirection: 'column', gap: 14 }}>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(180px, 1fr))', gap: 10 }}>
            <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
              Mã luật (tùy chọn)
              <input
                type="text"
                value={draft.ruleCode}
                onChange={(e) => setDraft((p) => ({ ...p, ruleCode: e.target.value }))}
                placeholder="VD: SLA-VIP-10M"
                style={{ fontSize: 16, padding: '6px 10px', borderRadius: 8, border: '1px solid #cbd5e1' }}
              />
            </label>
            <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
              Tên luật SLA *
              <input
                type="text"
                required
                value={draft.name}
                onChange={(e) => setDraft((p) => ({ ...p, name: e.target.value }))}
                placeholder="VD: Ticket VIP quá 15 phút chưa phản hồi"
                style={{ fontSize: 16, padding: '6px 10px', borderRadius: 8, border: '1px solid #cbd5e1' }}
              />
            </label>
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(140px, 1fr))', gap: 10 }}>
            <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
              Ngưỡng SLA (phút) *
              <input
                type="number"
                min={1}
                required
                value={draft.thresholdMinutes}
                onChange={(e) => setDraft((p) => ({ ...p, thresholdMinutes: e.target.value }))}
                style={{ fontSize: 16, padding: '6px 10px', borderRadius: 8, border: '1px solid #cbd5e1' }}
              />
            </label>
            <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
              Cấp leo thang
              <select
                value={draft.escalationLevel}
                onChange={(e) => setDraft((p) => ({ ...p, escalationLevel: e.target.value }))}
                style={{ fontSize: 16, padding: '6px 10px', borderRadius: 8, border: '1px solid #cbd5e1', background: '#fff' }}
              >
                <option value="L1">L1 · Tổ trưởng</option>
                <option value="L2">L2 · Trưởng phòng</option>
                <option value="L3">L3 · Giám đốc</option>
              </select>
            </label>
            <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
              Vai trò nhận cảnh báo *
              <input
                type="text"
                required
                value={draft.targetRole}
                onChange={(e) => setDraft((p) => ({ ...p, targetRole: e.target.value }))}
                style={{ fontSize: 16, padding: '6px 10px', borderRadius: 8, border: '1px solid #cbd5e1' }}
              />
            </label>
          </div>

          {/* IF CONDITIONS BUILDER */}
          <div style={{ border: '1px solid #e2e8f0', borderRadius: 10, padding: 12, background: '#f8fafc' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 8, gap: 8 }}>
              <strong style={{ fontSize: 13.5, color: '#0f172a' }}>NẾU thỏa mãn tất cả điều kiện (IF / AND)</strong>
              <button type="button" className="btn xs ghost" onClick={addCondition}>
                <Plus size={13} /> Thêm điều kiện
              </button>
            </div>
            <div style={{ display: 'flex', flexDirection: 'column', gap: 8 }}>
              {draft.conditions.map((c, idx) => (
                <div
                  key={idx}
                  style={{
                    display: 'grid',
                    gridTemplateColumns: 'minmax(130px, 1.3fr) minmax(120px, 1fr) minmax(100px, 1fr) auto',
                    gap: 6,
                    alignItems: 'center',
                  }}
                >
                  <select
                    aria-label="Trường điều kiện"
                    value={c.field}
                    onChange={(e) => updateCondition(idx, { field: e.target.value })}
                    style={{ fontSize: 14, padding: '6px 8px', borderRadius: 6, border: '1px solid #cbd5e1', background: '#fff' }}
                  >
                    {CONDITION_FIELDS.map((f) => (
                      <option key={f.value} value={f.value}>{f.label}</option>
                    ))}
                  </select>
                  <select
                    aria-label="Toán tử"
                    value={c.operator}
                    onChange={(e) => updateCondition(idx, { operator: e.target.value })}
                    style={{ fontSize: 14, padding: '6px 8px', borderRadius: 6, border: '1px solid #cbd5e1', background: '#fff' }}
                  >
                    {CONDITION_OPERATORS.map((op) => (
                      <option key={op.value} value={op.value}>{op.label}</option>
                    ))}
                  </select>
                  <input
                    type="text"
                    aria-label="Giá trị điều kiện"
                    value={c.value}
                    onChange={(e) => updateCondition(idx, { value: e.target.value })}
                    placeholder="Giá trị..."
                    style={{ fontSize: 16, padding: '5px 8px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                  />
                  <button
                    type="button"
                    className="btn xs ghost"
                    onClick={() => removeCondition(idx)}
                    disabled={draft.conditions.length <= 1}
                    aria-label="Xóa điều kiện"
                  >
                    <Trash2 size={13} />
                  </button>
                </div>
              ))}
            </div>
          </div>

          {/* THEN ACTIONS BUILDER */}
          <div style={{ border: '1px solid #bbf7d0', borderRadius: 10, padding: 12, background: '#f0fdf4' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 8, gap: 8 }}>
              <strong style={{ fontSize: 13.5, color: '#065f46' }}>THÌ thực thi hành động (THEN)</strong>
              <button type="button" className="btn xs ghost" onClick={addAction}>
                <Plus size={13} /> Thêm hành động
              </button>
            </div>
            <div style={{ display: 'flex', flexDirection: 'column', gap: 8 }}>
              {draft.actions.map((a, idx) => (
                <div
                  key={idx}
                  style={{
                    display: 'grid',
                    gridTemplateColumns: 'minmax(150px, 1.2fr) minmax(130px, 1.2fr) auto',
                    gap: 6,
                    alignItems: 'center',
                  }}
                >
                  <select
                    aria-label="Loại hành động"
                    value={a.actionType}
                    onChange={(e) => updateAction(idx, { actionType: e.target.value })}
                    style={{ fontSize: 14, padding: '6px 8px', borderRadius: 6, border: '1px solid #86efac', background: '#fff' }}
                  >
                    {ACTION_TYPES.map((t) => (
                      <option key={t.value} value={t.value}>{t.label}</option>
                    ))}
                  </select>
                  <input
                    type="text"
                    aria-label="Đích hành động"
                    value={a.target}
                    onChange={(e) => updateAction(idx, { target: e.target.value })}
                    placeholder="VD: APP_PUSH + ZALO_OA"
                    style={{ fontSize: 16, padding: '5px 8px', borderRadius: 6, border: '1px solid #86efac' }}
                  />
                  <button
                    type="button"
                    className="btn xs ghost"
                    onClick={() => removeAction(idx)}
                    disabled={draft.actions.length <= 1}
                    aria-label="Xóa hành động"
                  >
                    <Trash2 size={13} />
                  </button>
                </div>
              ))}
            </div>
          </div>

          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: 8, flexWrap: 'wrap' }}>
            <button
              type="button"
              className="btn ghost sm"
              disabled={dryRunBusy || busy}
              onClick={handleDryRun}
              style={{ borderColor: '#8e53b0', color: '#8e53b0' }}
            >
              <FlaskConical size={14} /> {dryRunBusy ? 'Đang chạy thử...' : 'Chạy thử (Dry-run không ghi DB)'}
            </button>

            <div style={{ display: 'flex', gap: 8 }}>
              <button type="button" className="btn ghost sm" onClick={onClose}>Hủy</button>
              <button
                type="submit"
                className="btn sm"
                style={{ background: '#8e53b0', color: '#fff', borderColor: '#8e53b0' }}
                disabled={busy}
              >
                <Save size={14} /> {busy ? 'Đang lưu...' : (rule?.id ? 'Cập nhật luật' : 'Lưu luật mới')}
              </button>
            </div>
          </div>
        </form>

        {/* DRY-RUN RESULT PREVIEW */}
        {dryRunResult && (
          <div style={{ borderTop: '1px solid #e2e8f0', paddingTop: 12, display: 'flex', flexDirection: 'column', gap: 10 }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: 6 }}>
              <div style={{ display: 'flex', alignItems: 'center', gap: 6, fontWeight: 700, color: '#8e53b0', fontSize: 14 }}>
                <CheckCircle2 size={16} />
                <span>Kết quả Dry-Run: Khớp {dryRunResult.matchedCount} / {dryRunResult.evaluatedTicketsCount} phiếu đang mở</span>
              </div>
              <span className="muted" style={{ fontSize: 12 }}>{dryRunResult.ruleSummary}</span>
            </div>

            {dryRunResult.matchedTickets?.length > 0 ? (
              <div style={{ overflowX: 'auto', maxWidth: '100%' }}>
                <table className="tbl" style={{ width: '100%', fontSize: 12.5 }}>
                  <thead>
                    <tr>
                      <th>Mã phiếu</th>
                      <th>Khách hàng</th>
                      <th>Ưu tiên / Loại</th>
                      <th>Thời gian chờ</th>
                      <th>Lý do khớp</th>
                    </tr>
                  </thead>
                  <tbody>
                    {dryRunResult.matchedTickets.map((t) => (
                      <tr key={t.ticketId}>
                        <td className="mono" style={{ fontWeight: 700 }}>{t.ticketId}</td>
                        <td>{t.customerName}</td>
                        <td>{t.ticketPriority} · {t.ticketType}</td>
                        <td className="tabular-nums" style={{ color: '#b91c1c', fontWeight: 700 }}>{t.elapsedMinutes} phút</td>
                        <td style={{ fontSize: 11.5 }}>{(t.matchedReasons || []).join(' | ')}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            ) : (
              <div className="muted" style={{ fontSize: 12.5 }}>
                Không có phiếu eTicket đang mở nào khớp toàn bộ điều kiện ở thời điểm hiện tại.
              </div>
            )}
          </div>
        )}
      </div>
    </div>
  )
}

export default ConditionActionBuilderDrawer
