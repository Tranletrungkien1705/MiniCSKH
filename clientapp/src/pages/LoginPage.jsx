/**
 * LoginPage.jsx — Màn hình đăng nhập & đăng ký kèm Đồng thuận NĐ 13/2023/NĐ-CP cho VinaCore CSKH 360°.
 */
import React, { useEffect, useState } from 'react'
import { apiFetch, auth } from '../api'
import { Icon } from '../components/EnterprisePrimitives'
import { Flash } from '../components/UiKit'
import { VinaConsentCheckbox, validateVinaConsentState } from '../vinacore-ui/components/VinaConsentCheckbox'

export default function LoginPage({ onSuccess }) {
  const [mode, setMode] = useState('login') // 'login' | 'register'
  const [fullName, setFullName] = useState('')
  const [phone, setPhone] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [orgs, setOrgs] = useState([])
  const [orgApiKey, setOrgApiKey] = useState('')
  const [consent, setConsent] = useState({
    consentProfileAndLogin: false,
    consentPreferencesAndAiHistory: true,
  })
  const [showConsentError, setShowConsentError] = useState(false)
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

    if (mode === 'register') {
      const check = validateVinaConsentState(consent.consentProfileAndLogin)
      if (!check.valid) {
        setShowConsentError(true)
        setErr(check.message)
        return
      }
      setLoading(true)
      try {
        const r = await apiFetch('/auth/register', {
          method: 'POST',
          body: {
            fullName,
            email,
            password,
            phone,
            orgApiKey,
            consentProfileAndLogin: consent.consentProfileAndLogin,
            consentPreferencesAndAiHistory: consent.consentPreferencesAndAiHistory,
            policyVersion: '2026.1',
          },
        })
        if (r?.ok && r.user) onSuccess(r.user)
      } catch (ex) {
        setErr(ex.message)
      } finally {
        setLoading(false)
      }
      return
    }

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

        <div className="tabs" style={{ width: '100%', marginBottom: 14 }}>
          <button
            type="button"
            className={`tab-btn ${mode === 'login' ? 'active' : ''}`}
            style={{ flex: 1 }}
            onClick={() => { setMode('login'); setErr(''); setShowConsentError(false) }}
          >
            Đăng nhập
          </button>
          <button
            type="button"
            className={`tab-btn ${mode === 'register' ? 'active' : ''}`}
            style={{ flex: 1 }}
            onClick={() => { setMode('register'); setErr(''); setShowConsentError(false) }}
          >
            Đăng ký &amp; NĐ 13
          </button>
        </div>

        <Flash msg={err ? { ok: false, text: err } : null} onClose={() => setErr('')} />

        <form onSubmit={submit}>
          {mode === 'register' && (
            <>
              <div style={{ marginBottom: 10 }}>
                <label htmlFor="reg-fullname">Họ và tên chuyên viên</label>
                <input
                  id="reg-fullname"
                  value={fullName}
                  onChange={e => setFullName(e.target.value)}
                  placeholder="Nguyễn Văn An"
                  required
                />
              </div>
              <div style={{ marginBottom: 10 }}>
                <label htmlFor="reg-phone">Số điện thoại liên hệ</label>
                <input
                  id="reg-phone"
                  value={phone}
                  onChange={e => setPhone(e.target.value)}
                  placeholder="0901234567"
                />
              </div>
            </>
          )}

          <div style={{ marginBottom: 12 }}>
            <label htmlFor="login-email">Email / Tài khoản Chuyên viên</label>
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
              placeholder="Nhập mật khẩu"
              required
            />
          </div>
          {orgs.length > 0 && (
            <div style={{ marginBottom: 14 }}>
              <label htmlFor="login-org">Đơn vị làm việc</label>
              <select id="login-org" value={orgApiKey} onChange={e => setOrgApiKey(e.target.value)}>
                {orgs.map(o => <option key={o.id} value={o.apiKey}>{o.name}</option>)}
              </select>
            </div>
          )}

          {mode === 'register' && (
            <div style={{ marginBottom: 14 }}>
              <VinaConsentCheckbox
                consentProfileAndLogin={consent.consentProfileAndLogin}
                consentPreferencesAndAiHistory={consent.consentPreferencesAndAiHistory}
                onChange={setConsent}
                showError={showConsentError}
              />
            </div>
          )}

          <button
            type="submit"
            className="btn"
            style={{ width: '100%', padding: '10px 14px' }}
            disabled={loading || (mode === 'register' && !consent.consentProfileAndLogin)}
          >
            {loading
              ? 'Đang xử lý...'
              : (mode === 'register' ? 'Đăng ký & Lưu Đồng thuận NĐ 13' : 'Đăng nhập hệ thống')}
          </button>
        </form>

        {mode === 'login' && (
          <div style={{ marginTop: 16, paddingTop: 12, borderTop: '1px solid var(--border)' }}>
            <div className="muted" style={{ fontSize: 11.5 }}>Chọn nhanh tài khoản chuyên viên (nhập mật khẩu để xác thực):</div>
            <div className="quick-accounts">
              <button type="button" className="btn gray xs" onClick={() => setEmail('ha@cskh.vn')}>Nguyễn Thu Hà (Trưởng nhóm)</button>
              <button type="button" className="btn gray xs" onClick={() => setEmail('minh@cskh.vn')}>Trần Văn Minh (Kỹ thuật)</button>
              <button type="button" className="btn gray xs" onClick={() => setEmail('admin@cskh.vn')}>Quản trị viên CSKH</button>
            </div>
          </div>
        )}
      </div>
    </div>
  )
}
