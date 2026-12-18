import React, { useCallback, useEffect, useState } from 'react'
import {
  AlertTriangle,
  Award,
  CheckCircle2,
  Clock,
  RefreshCw,
  Save,
  SlidersHorizontal,
  UserX,
  Zap,
} from 'lucide-react'
import { api, fmtDateTime } from '../api'

const ALGO_LABELS = {
  WEIGHTED_ROUND_ROBIN: 'Weighted Round-Robin (Trọng số + Tải)',
  LEAST_LOADED: 'Least Loaded (Ít phiếu nhất)',
  STRICT_ROUND_ROBIN: 'Strict Round-Robin (Xoay vòng đều)',
}

export function RoundRobinConfig({ queues = [], onDispatched, onNotify }) {
  const [policies, setPolicies] = useState([])
  const [fairness, setFairness] = useState([])
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [editing, setEditing] = useState(null)
  const [nextResult, setNextResult] = useState(null)
  const [selectedQueueId, setSelectedQueueId] = useState('q-vip')

  const load = useCallback(async () => {
    setLoading(true)
    try {
      const res = await api.assignmentPolicies()
      setPolicies(res?.items || [])
      setFairness(res?.fairness || [])
    } catch (e) {
      onNotify?.(false, e?.message || 'Không tải được cấu hình chính sách Round-Robin.')
    } finally {
      setLoading(false)
    }
  }, [onNotify])

  useEffect(() => {
    load()
  }, [load])

  const handleTogglePolicy = async (pol) => {
    setBusy(true)
    try {
      const res = await api.assignmentPolicyToggle(pol.id)
      onNotify?.(true, `Đã ${res.policy.isActive ? 'bật' : 'tạm dừng'} chính sách ${res.policy.policyCode}.`)
      await load()
    } catch (e) {
      onNotify?.(false, e?.message || 'Không đổi được trạng thái chính sách.')
    } finally {
      setBusy(false)
    }
  }

  const handleSavePolicy = async (e) => {
    e.preventDefault()
    if (!editing) return
    setBusy(true)
    try {
      await api.assignmentPolicySave(editing.id, {
        policyCode: editing.policyCode,
        name: editing.name,
        queueId: editing.queueId,
        requiredSkill: editing.requiredSkill,
        algorithm: editing.algorithm,
        noShowTimeoutMinutes: Number(editing.noShowTimeoutMinutes) || 5,
        autoReassignOnNoShow: Boolean(editing.autoReassignOnNoShow),
        maxLoadPerAdvisor: Number(editing.maxLoadPerAdvisor) || 10,
        overflowSupervisor: editing.overflowSupervisor,
        isActive: Boolean(editing.isActive),
      })
      setEditing(null)
      onNotify?.(true, 'Đã lưu cấu hình chính sách Round-Robin & No-Show.')
      await load()
      onDispatched?.()
    } catch (ex) {
      onNotify?.(false, ex?.message || 'Lưu chính sách Round-Robin thất bại.')
    } finally {
      setBusy(false)
    }
  }

  const runRoundRobinNext = async (simulateNoShow = false) => {
    setBusy(true)
    try {
      const res = await api.roundRobinNext({
        queueId: selectedQueueId,
        simulateNoShow,
        ticketTitle: simulateNoShow
          ? 'Kiểm thử chuyển tuyến khi TVV No-Show'
          : 'Phân bổ tự động qua Weighted Round-Robin Next',
        customerName: 'Khách hàng CSKH 360°',
      })
      setNextResult(res)
      if (res.noShowFallback) {
        onNotify?.(
          true,
          `No-Show từ ${res.skippedNoShowAdvisorName} -> Tự động chuyển cho ${res.chosenAdvisor?.fullName || res.overflowSupervisor}.`
        )
      } else if (res.queuedForOverflow) {
        onNotify?.(true, `Hàng đợi đầy tải — chuyển tràn tải tới ${res.overflowSupervisor}.`)
      } else {
        onNotify?.(true, `Round-Robin Next đã phân bổ ${res.assignment?.ticketCode} cho ${res.chosenAdvisor?.fullName}.`)
      }
      await load()
      onDispatched?.()
    } catch (ex) {
      onNotify?.(false, ex?.message || 'Không thể chạy Round-Robin Next.')
    } finally {
      setBusy(false)
    }
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 14 }}>
      {/* Action & Next-in-Pool Runner */}
      <div
        className="card"
        style={{
          marginBottom: 0,
          display: 'flex',
          flexWrap: 'wrap',
          justifyContent: 'space-between',
          alignItems: 'center',
          gap: 10,
        }}
      >
        <div style={{ display: 'flex', flexWrap: 'wrap', alignItems: 'center', gap: 8 }}>
          <strong style={{ fontSize: 14.5, color: '#0f172a' }}>Hàng đợi mục tiêu:</strong>
          <select
            aria-label="Chọn hàng đợi Round-Robin"
            value={selectedQueueId}
            onChange={(e) => setSelectedQueueId(e.target.value)}
            style={{ fontSize: 14, padding: '6px 10px', borderRadius: 8, border: '1px solid #cbd5e1', background: '#fff' }}
          >
            {(queues.length > 0
              ? queues
              : [
                  { id: 'q-vip', name: 'Hàng đợi VIP Khiếu nại', requiredSkill: 'Khiếu nại VIP' },
                  { id: 'q-warranty', name: 'Hàng đợi Bảo hành Kỹ thuật', requiredSkill: 'Kỹ thuật bảo hành' },
                  { id: 'q-omni', name: 'Hàng đợi Chăm sóc Đa kênh', requiredSkill: 'Tư vấn bán hàng' },
                ]
            ).map((q) => (
              <option key={q.id} value={q.id}>
                {q.name} ({q.requiredSkill})
              </option>
            ))}
          </select>
        </div>

        <div style={{ display: 'flex', flexWrap: 'wrap', gap: 8 }}>
          <button type="button" className="btn ghost sm" disabled={loading || busy} onClick={load}>
            <RefreshCw size={14} /> Làm mới
          </button>
          <button
            type="button"
            className="btn ghost sm"
            style={{ borderColor: '#d97706', color: '#b45309' }}
            disabled={busy}
            onClick={() => runRoundRobinNext(true)}
          >
            <UserX size={14} /> Mô phỏng No-Show &amp; Chuyển tuyến
          </button>
          <button
            type="button"
            className="btn sm"
            style={{ background: '#00703c', color: '#fff', borderColor: '#00703c' }}
            disabled={busy}
            onClick={() => runRoundRobinNext(false)}
          >
            <Zap size={14} /> Phân bổ lượt tiếp theo (Round-Robin Next)
          </button>
        </div>
      </div>

      {nextResult && (
        <div
          style={{
            padding: 12,
            borderRadius: 10,
            border: `1px solid ${nextResult.noShowFallback ? '#fed7aa' : '#a7f3d0'}`,
            background: nextResult.noShowFallback ? '#fff7ed' : '#ecfdf5',
            display: 'flex',
            flexWrap: 'wrap',
            justifyContent: 'space-between',
            alignItems: 'center',
            gap: 8,
            fontSize: 13,
          }}
        >
          <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
            {nextResult.noShowFallback ? <AlertTriangle size={17} color="#ea580c" /> : <Award size={17} color="#00703c" />}
            <div>
              <strong>
                {nextResult.chosenAdvisor
                  ? `${nextResult.assignment?.ticketCode} → ${nextResult.chosenAdvisor.fullName} (${nextResult.chosenAdvisor.advisorCode})`
                  : `${nextResult.assignment?.ticketCode} → Tràn tải: ${nextResult.overflowSupervisor}`}
              </strong>
              <div className="muted" style={{ fontSize: 12 }}>{nextResult.assignment?.decisionReason}</div>
            </div>
          </div>
          <span className="mono" style={{ fontWeight: 700, fontSize: 12 }}>{nextResult.latencyMs} ms</span>
        </div>
      )}

      {/* Assignment Policies List */}
      <div className="card" style={{ marginBottom: 0 }}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 10, flexWrap: 'wrap', gap: 8 }}>
          <strong style={{ fontSize: 15, color: '#0f172a' }}>
            Chính sách Điều phối &amp; Chống bỏ lỡ No-Show ({policies.length})
          </strong>
          <span className="muted" style={{ fontSize: 12.5 }}>
            Cấu hình thuật toán xoay vòng trọng số, thời gian chờ No-Show và tự động chuyển phiếu khi TVV không nhận.
          </span>
        </div>

        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(min(100%, 340px), 1fr))', gap: 10 }}>
          {policies.map((pol) => (
            <div
              key={pol.id}
              style={{
                border: `1px solid ${pol.isActive ? '#cbd5e1' : '#e2e8f0'}`,
                borderRadius: 10,
                padding: 12,
                background: pol.isActive ? '#ffffff' : '#f8fafc',
                display: 'flex',
                flexDirection: 'column',
                gap: 8,
              }}
            >
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', gap: 8 }}>
                <div>
                  <div className="mono muted" style={{ fontSize: 11.5 }}>{pol.policyCode} · {pol.requiredSkill}</div>
                  <div style={{ fontWeight: 700, fontSize: 14.5, color: '#0f172a' }}>{pol.name}</div>
                </div>
                <button
                  type="button"
                  className={`btn xs ${pol.isActive ? '' : 'ghost'}`}
                  style={pol.isActive ? { background: '#059669', color: '#fff', borderColor: '#059669' } : undefined}
                  disabled={busy}
                  onClick={() => handleTogglePolicy(pol)}
                >
                  {pol.isActive ? 'Đang bật' : 'Tạm dừng'}
                </button>
              </div>

              <div style={{ fontSize: 12.5, color: '#334155', display: 'flex', flexWrap: 'wrap', gap: 8 }}>
                <span style={{ padding: '2px 8px', borderRadius: 999, background: '#ecfdf5', color: '#00703c', fontWeight: 600 }}>
                  {ALGO_LABELS[pol.algorithm] || pol.algorithm}
                </span>
                <span style={{ padding: '2px 8px', borderRadius: 999, background: '#fff7ed', color: '#c2410c', fontWeight: 600, display: 'inline-flex', alignItems: 'center', gap: 4 }}>
                  <Clock size={12} /> No-Show: {pol.noShowTimeoutMinutes} phút
                </span>
              </div>

              <div className="muted" style={{ fontSize: 12 }}>
                Tự chuyển khi No-Show: <strong>{pol.autoReassignOnNoShow ? 'Có' : 'Không'}</strong> · Trần tải/TVV: <strong>{pol.maxLoadPerAdvisor}</strong> · Tràn tải: <strong>{pol.overflowSupervisor}</strong>
              </div>

              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', borderTop: '1px solid #f1f5f9', paddingTop: 8, fontSize: 12 }}>
                <span className="tabular-nums muted">
                  Đã chia: <strong>{pol.dispatchedCount}</strong> · No-Show chuyển: <strong>{pol.noShowReassignCount}</strong>
                </span>
                <button type="button" className="btn xs ghost" onClick={() => setEditing({ ...pol })}>
                  <SlidersHorizontal size={13} /> Chỉnh chính sách
                </button>
              </div>
            </div>
          ))}
        </div>
      </div>

      {/* Queue Fairness Table */}
      <div className="card" style={{ marginBottom: 0 }}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 10, flexWrap: 'wrap', gap: 8 }}>
          <strong style={{ fontSize: 15, color: '#0f172a' }}>
            Bảng Cân bằng Công bằng Hàng đợi (Queue Fairness · {fairness.length} TVV)
          </strong>
          <span className="muted" style={{ fontSize: 12.5 }}>
            Đối chiếu tỷ lệ kỳ vọng theo Trọng số (Weight) và tỷ lệ thực tế đã phân bổ hôm nay.
          </span>
        </div>

        <div style={{ overflowX: 'auto', maxWidth: '100%' }}>
          <table className="tbl" style={{ width: '100%', fontSize: 13 }}>
            <thead>
              <tr>
                <th>Tư vấn viên</th>
                <th>Trọng số</th>
                <th>Tỷ lệ kỳ vọng</th>
                <th>Đã nhận hôm nay</th>
                <th>Tỷ lệ thực tế</th>
                <th>Độ lệch công bằng</th>
                <th>Tải hiện tại</th>
                <th>No-Show</th>
                <th>Gán gần nhất</th>
              </tr>
            </thead>
            <tbody>
              {fairness.map((f) => {
                const deltaColor = Math.abs(f.fairnessDeltaPct) <= 3 ? '#15803d' : f.fairnessDeltaPct > 3 ? '#b45309' : '#1d4ed8'
                return (
                  <tr key={f.advisorId}>
                    <td>
                      <div style={{ fontWeight: 700 }}>{f.fullName}</div>
                      <div className="mono muted" style={{ fontSize: 11.5 }}>{f.advisorCode} · {f.onlineStatus}</div>
                    </td>
                    <td className="tabular-nums" style={{ fontWeight: 700 }}>W = {f.Weight ?? f.weight}</td>
                    <td className="tabular-nums">{f.expectedSharePct}%</td>
                    <td className="tabular-nums" style={{ fontWeight: 700 }}>{f.assignedTodayCount}</td>
                    <td className="tabular-nums">{f.actualSharePct}%</td>
                    <td className="tabular-nums" style={{ fontWeight: 700, color: deltaColor }}>
                      {f.fairnessDeltaPct > 0 ? `+${f.fairnessDeltaPct}%` : `${f.fairnessDeltaPct}%`}
                    </td>
                    <td className="tabular-nums">{f.activeLoad} / {f.maxCapacity}</td>
                    <td className="tabular-nums">
                      <span style={{ color: f.noShowCount > 0 ? '#b91c1c' : '#64748b', fontWeight: f.noShowCount > 0 ? 700 : 400 }}>
                        {f.noShowCount}
                      </span>
                    </td>
                    <td className="muted tabular-nums" style={{ fontSize: 12, whiteSpace: 'nowrap' }}>
                      {fmtDateTime(f.lastAssignedUtc)}
                    </td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        </div>
      </div>

      {/* Edit Policy Modal */}
      {editing && (
        <div className="vc-modal-backdrop" role="dialog" aria-modal="true" aria-label="Cấu hình Chính sách Round-Robin" onClick={() => setEditing(null)}>
          <div className="vc-modal" style={{ maxWidth: 520, width: 'calc(100vw - 24px)' }} onClick={(e) => e.stopPropagation()}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 12 }}>
              <h3 style={{ margin: 0, fontSize: 16 }}>Cấu hình {editing.policyCode}</h3>
              <button type="button" className="btn xs ghost" onClick={() => setEditing(null)}>Đóng</button>
            </div>
            <form onSubmit={handleSavePolicy} style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
              <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                Tên chính sách *
                <input
                  type="text"
                  required
                  value={editing.name}
                  onChange={(e) => setEditing((p) => ({ ...p, name: e.target.value }))}
                  style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                />
              </label>
              <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                Thuật toán phân bổ
                <select
                  value={editing.algorithm}
                  onChange={(e) => setEditing((p) => ({ ...p, algorithm: e.target.value }))}
                  style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1', background: '#fff' }}
                >
                  <option value="WEIGHTED_ROUND_ROBIN">Weighted Round-Robin</option>
                  <option value="LEAST_LOADED">Least Loaded (Ít tải nhất)</option>
                  <option value="STRICT_ROUND_ROBIN">Strict Round-Robin (Xoay vòng đều)</option>
                </select>
              </label>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 10 }}>
                <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                  Ngưỡng No-Show (phút)
                  <input
                    type="number"
                    min={1}
                    max={240}
                    required
                    value={editing.noShowTimeoutMinutes}
                    onChange={(e) => setEditing((p) => ({ ...p, noShowTimeoutMinutes: e.target.value }))}
                    style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                  />
                </label>
                <label style={{ display: 'flex', flexDirection: 'column', gap: 4, fontSize: 13 }}>
                  Trần tải tối đa / TVV
                  <input
                    type="number"
                    min={1}
                    max={50}
                    required
                    value={editing.maxLoadPerAdvisor}
                    onChange={(e) => setEditing((p) => ({ ...p, maxLoadPerAdvisor: e.target.value }))}
                    style={{ fontSize: 16, padding: '6px 10px', borderRadius: 6, border: '1px solid #cbd5e1' }}
                  />
                </label>
              </div>
              <label style={{ display: 'flex', alignItems: 'center', gap: 8, fontSize: 13, cursor: 'pointer' }}>
                <input
                  type="checkbox"
                  checked={editing.autoReassignOnNoShow}
                  onChange={(e) => setEditing((p) => ({ ...p, autoReassignOnNoShow: e.target.checked }))}
                />
                <span>Tự động chuyển sang TVV kế tiếp khi hết thời gian chờ No-Show</span>
              </label>
              <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8, marginTop: 6 }}>
                <button type="button" className="btn ghost sm" onClick={() => setEditing(null)}>Hủy</button>
                <button type="submit" className="btn sm" style={{ background: '#00703c', color: '#fff', borderColor: '#00703c' }} disabled={busy}>
                  <Save size={14} /> {busy ? 'Đang lưu...' : 'Lưu chính sách'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  )
}

export default RoundRobinConfig
