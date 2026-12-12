import { useState } from 'react'
import { UiIcon } from './SiteIdentity.jsx'
import eyeIcon from './assets/ui-eye.svg'
import eyeOffIcon from './assets/ui-eye-off.svg'
import { login } from './api.js'

function LoginPasswordField({ hasError }) {
  const [showPassword, setShowPassword] = useState(false)

  return (
    <div className="form-field">
      <div className="password-label">
        <label htmlFor="password">كلمة المرور</label>
        <a href="/forgot-password">نسيت كلمة المرور؟</a>
      </div>
      <div className="password-field">
        <input
          id="password"
          name="password"
          type={showPassword ? 'text' : 'password'}
          autoComplete="current-password"
          dir="ltr"
          aria-invalid={hasError}
          aria-describedby={hasError ? 'login-error' : undefined}
          required
        />
        <button type="button" onClick={() => setShowPassword(!showPassword)}>
          <UiIcon icon={showPassword ? eyeOffIcon : eyeIcon} />
          {showPassword ? 'إخفاء' : 'إظهار'}
        </button>
      </div>
    </div>
  )
}

export default function LoginPage({ onAuthenticated }) {
  const [status, setStatus] = useState('idle')
  const [error, setError] = useState('')
  const expired = new URLSearchParams(window.location.search).get('session') === 'expired'

  const isLoading = status === 'loading'
  const hasError = status === 'error'

  async function handleSubmit(event) {
    event.preventDefault()
    if (isLoading) return

    const fields = new FormData(event.currentTarget)
    setStatus('loading')
    try {
      const user = await login({
        identifier: fields.get('identifier').trim(),
        password: fields.get('password'),
      })
      onAuthenticated(user, '/')
    } catch (error) {
      setError(error.message)
      setStatus('error')
    }
  }

  function clearError() {
    if (hasError) setStatus('idle')
  }

  return (
    <>
      <h1 id="login-title">أهلاً فيك من جديد</h1>
      <p className="login-description">سجّل دخولك وكمّل متابعة سكناتك المحفوظة وطلباتك.</p>

      {expired && <p role="status">انتهت الجلسة، سجّل دخولك من جديد.</p>}

      <form onSubmit={handleSubmit} onChange={clearError}>
        {hasError && (
          <p id="login-error" className="login-error" role="alert">
            {error}
          </p>
        )}

        <fieldset disabled={isLoading} aria-busy={isLoading}>
          <div className="form-field">
            <label htmlFor="identifier">الإيميل أو رقم الجوال</label>
            <input
              id="identifier"
              name="identifier"
              dir="ltr"
              autoComplete="username"
              placeholder="name@najah.edu أو 059XXXXXXX"
              aria-invalid={hasError}
              aria-describedby={hasError ? 'login-error' : undefined}
              required
            />
          </div>

          <LoginPasswordField hasError={hasError} />

          <button className="submit-button" type="submit">
            {isLoading ? <><span className="spinner" aria-hidden="true" /> عم بندخلك…</> : 'سجّل دخولك'}
          </button>
        </fieldset>
        <span className="sr-only" role="status">{isLoading ? 'عم بندخلك…' : ''}</span>
      </form>

      <div className="divider">أو</div>
      <a className="guest-link" href="/housing">كمّل كزائر وتصفّح السكنات</a>
      <p className="register-link">جديد على محوَر؟ <a href="/register">إنشاء حساب</a></p>
    </>
  )
}
