/**
 * LoginPage.jsx — Cổng đăng nhập tập trung MiniSSO (OAuth2 / OIDC) + fallback nội bộ cho VinaCore CSKH 360°.
 * Tuân thủ NĐ 13/2023/NĐ-CP: Đồng thuận chỉ hiển thị trên trang Đăng ký tập trung, KHÔNG hiển thị trên màn hình Đăng nhập.
 */
import React, { useEffect, useState } from 'react'
import { auth } from '../api'
import { Icon } from '../components/EnterprisePrimitives'
import { Flash } from '../components/UiKit'

// Đăng nhập nội bộ chỉ bật khi chạy dev hoặc có cờ VITE_ALLOW_LOCAL_LOGIN=true (tránh qua mặt SSO ở production).
const ALLOW_LOCAL_LOGIN = import.meta.env.DEV || import.meta.env.VITE_ALLOW_LOCAL_LOGIN === 'true'

export default function LoginPage({ onSuccess, ssoInfo }) {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [orgs, setOrgs] = useState([])
  const [orgApiKey, setOrgApiKey] = useState('')
  const [err, setErr] = useState('')
  const [loading, setLoading] = useState(false)

  const ssoAuthority = (ssoInfo?.ssoAuthority || '').replace(/\/$/, '')
  const returnTo = typeof window !== 'undefined' ? `${window.location.pathname}${window.location.search}` || '/' : '/'
  const ssoLoginHref = `/api/auth/sso/login?returnTo=${encodeURIComponent(returnTo)}`
  const ssoRegisterHref = ssoInfo?.ssoRegisterUrl || (ssoAuthority ? `${ssoAuthority}/register` : '')
  const ssoPortalHref = ssoInfo?.ssoPortalUrl || (ssoAuthority ? `${ssoAuthority}/portal` : '')

  useEffect(() => {
    auth.orgs().then(r => {
      const list = r?.items || []
      setOrgs(list)
      if (r?.currentOrgKey) setOrgApiKey(r.currentOrgKey)
      else if (list[0]?.apiKey) setOrgApiKey(list[0].apiKey)
    }).catch(() => {})
  }, [])

  const submitLocal = async (e) => {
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
          <div className="login-logo-mark">
            <Icon name="headset" size={20} />
          </div>
          <div>
            <h1 style={{ margin: 0, fontSize: 18, fontWeight: 800 }}>VinaCore CSKH 360°</h1>
            <div className="muted" style={{ fontSize: 12 }}>Nền tảng Chăm sóc Khách hàng Đa kênh Doanh nghiệp</div>
          </div>
        </div>

        <Flash msg={err ? { ok: false, text: err } : null} onClose={() => setErr('')} />

        <div style={{ display: 'flex', flexDirection: 'column', gap: 10, marginTop: 10 }}>
          <a
            href={ssoLoginHref}
            className="btn"
            style={{ width: '100%', padding: '11px 14px', justifyContent: 'center', fontWeight: 700, textDecoration: 'none' }}
          >
            Đăng nhập tập trung qua MiniSSO
          </a>

          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: 8, flexWrap: 'wrap', fontSize: 12.5 }}>
            {ssoRegisterHref ? (
              <a href={ssoRegisterHref} target="_blank" rel="noreferrer" style={{ color: 'var(--brand)', fontWeight: 600 }}>
                Đăng ký tài khoản mới →
              </a>
            ) : <span className="muted">Chưa cấu hình MiniSSO (thiếu SSO_AUTHORITY).</span>}
            {ssoPortalHref && (
              <a href={ssoPortalHref} className="muted" style={{ textDecoration: 'none' }}>
                ← Cổng Ứng dụng VinaCore
              </a>
            )}
          </div>
        </div>

        {ALLOW_LOCAL_LOGIN && (
        <details style={{ marginTop: 16, paddingTop: 12, borderTop: '1px solid var(--border)' }}>
          <summary className="muted" style={{ cursor: 'pointer', fontSize: 12.5, fontWeight: 600 }}>
            Đăng nhập nội bộ (Chuyên viên / Tài khoản cục bộ)
          </summary>

          <form onSubmit={submitLocal} style={{ marginTop: 12 }}>
            <div style={{ marginBottom: 10 }}>
              <label htmlFor="login-email">Email / Tài khoản Chuyên viên</label>
              <input
                id="login-email"
                name="email"
                value={email}
                onChange={e => setEmail(e.target.value)}
                placeholder="ha@cskh.vn hoặc admin@cskh.vn"
                required
              />
            </div>
            <div style={{ marginBottom: 10 }}>
              <label htmlFor="login-password">Mật khẩu</label>
              <input
                id="login-password"
                name="password"
                type="password"
                value={password}
                onChange={e => setPassword(e.target.value)}
                placeholder="Nhập mật khẩu"
                required
              />
            </div>
            {orgs.length > 0 && (
              <div style={{ marginBottom: 12 }}>
                <label htmlFor="login-org">Đơn vị làm việc</label>
                <select id="login-org" value={orgApiKey} onChange={e => setOrgApiKey(e.target.value)}>
                  {orgs.map(o => <option key={o.id} value={o.apiKey}>{o.name}</option>)}
                </select>
              </div>
            )}

            <button
              type="submit"
              className="btn ghost"
              style={{ width: '100%', padding: '9px 14px' }}
              disabled={loading}
            >
              {loading ? 'Đang xác thực...' : 'Đăng nhập nội bộ'}
            </button>

            <div style={{ marginTop: 10 }}>
              <div className="muted" style={{ fontSize: 11.5 }}>Chọn nhanh tài khoản chuyên viên:</div>
              <div className="quick-accounts">
                <button type="button" className="btn gray xs" onClick={() => setEmail('ha@cskh.vn')}>Nguyễn Thu Hà (Trưởng nhóm)</button>
                <button type="button" className="btn gray xs" onClick={() => setEmail('admin@cskh.vn')}>Admin CSKH</button>
              </div>
            </div>
          </form>
        </details>
        )}
      </div>
    </div>
  )
}
