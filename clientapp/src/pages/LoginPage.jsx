import React, { useEffect, useState } from 'react'
import { auth } from '../api'
import { Flash } from '../components/UiKit'

export default function LoginPage({ onSuccess }) {
  const [email, setEmail] = useState('ha@cskh.vn')
  const [password, setPassword] = useState('123456')
  const [orgs, setOrgs] = useState([])
  const [orgApiKey, setOrgApiKey] = useState('')
  const [err, setErr] = useState('')
  const [loading, setLoading] = useState(false)

  useEffect(() => {
    auth.orgs().then(r => {
      const list = r?.items || []
      setOrgs(list)
      if (r?.currentOrgKey) setOrgApiKey(r.currentOrgKey)
      else if (list[0]?.apiKey) setOrgApiKey(list[0].apiKey)
    }).catch(() => {})
  }, [])

  const submit = async (e) => {
    e.preventDefault()
    setErr('')
    setLoading(true)
    try {
      const r = await auth.login({ email, password, orgApiKey })
      if (r?.ok && r.user) onSuccess(r.user)
    } catch (ex) {
      setErr(ex.message)
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="login-wrap">
      <div className="login-card">
        <div className="login-logo">
          <div className="login-logo-mark">C</div>
          <div>
            <h1 style={{ margin: 0, fontSize: 19, fontWeight: 800 }}>MiniCSKH — SkyCS</h1>
            <div className="muted" style={{ fontSize: 12 }}>Trung tâm Chăm sóc Khách hàng Đa kênh</div>
          </div>
        </div>

        <Flash msg={err ? { ok: false, text: err } : null} onClose={() => setErr('')} />

        <form onSubmit={submit}>
          <div style={{ marginBottom: 12 }}>
            <label htmlFor="login-email">Email / Tài khoản Agent</label>
            <input
              id="login-email"
              name="email"
              value={email}
              onChange={e => setEmail(e.target.value)}
              placeholder="ha@cskh.vn hoặc admin@cskh.vn"
              required
              autoFocus
            />
          </div>
          <div style={{ marginBottom: 12 }}>
            <label htmlFor="login-password">Mật khẩu</label>
            <input
              id="login-password"
              name="password"
              type="password"
              value={password}
              onChange={e => setPassword(e.target.value)}
              placeholder="Nhập mật khẩu (mặc định: 123456)"
              required
            />
          </div>
          {orgs.length > 0 && (
            <div style={{ marginBottom: 14 }}>
              <label htmlFor="login-org">Tổ chức làm việc (Tenant)</label>
              <select id="login-org" value={orgApiKey} onChange={e => setOrgApiKey(e.target.value)}>
                {orgs.map(o => <option key={o.id} value={o.apiKey}>{o.name}</option>)}
              </select>
            </div>
          )}

          <button type="submit" className="btn" style={{ width: '100%', padding: '9px 14px' }} disabled={loading}>
            {loading ? 'Đang đăng nhập...' : 'Đăng nhập hệ thống'}
          </button>
        </form>

        <div style={{ marginTop: 14, paddingTop: 12, borderTop: '1px solid var(--border)' }}>
          <div className="muted" style={{ fontSize: 11.5 }}>Chọn nhanh tài khoản mẫu:</div>
          <div className="quick-demos">
            <button type="button" className="btn gray xs" onClick={() => { setEmail('ha@cskh.vn'); setPassword('123456') }}>Nguyễn Thu Hà (Trưởng nhóm)</button>
            <button type="button" className="btn gray xs" onClick={() => { setEmail('minh@cskh.vn'); setPassword('123456') }}>Trần Văn Minh (Kỹ thuật)</button>
            <button type="button" className="btn gray xs" onClick={() => { setEmail('admin@cskh.vn'); setPassword('123456') }}>Admin CSKH</button>
          </div>
        </div>
      </div>
    </div>
  )
}
