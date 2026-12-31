import { useState } from 'react'
import { UiIcon } from './SiteIdentity.jsx'
import eyeIcon from './assets/ui-eye.svg'
import eyeOffIcon from './assets/ui-eye-off.svg'
import { login } from './api.js'
import { isRoommateDestination } from './roommateData.js'
import { isHousingDestination } from './housingAccess.js'
import ValidatedForm, { FieldError, useFieldError } from './ValidatedForm.jsx'

function LoginPasswordField({ hasError }) {
  const validation = useFieldError('password', hasError ? 'login-error' : undefined)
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
          {...validation}
          aria-invalid={hasError || validation['aria-invalid']}
          required
        />
        <button type="button" onClick={() => setShowPassword(!showPassword)}>
          <UiIcon icon={showPassword ? eyeOffIcon : eyeIcon} />
          {showPassword ? 'إخفاء' : 'إظهار'}
        </button>
      </div>
      <FieldError name="password" />
    </div>
  )
}

function IdentifierField({ hasError }) {
  const validation = useFieldError('identifier', hasError ? 'login-error' : undefined)
  return (
    <div className="form-field">
      <label htmlFor="identifier">الإيميل أو رقم الجوال</label>
      <input id="identifier" name="identifier" dir="ltr" autoComplete="username"
        placeholder="name@najah.edu أو 059XXXXXXX" required {...validation}
        aria-invalid={hasError || validation['aria-invalid']} />
      <FieldError name="identifier" />
    </div>
  )
}

export default function LoginPage({ onAuthenticated }) {
  const [status, setStatus] = useState('idle')
  const [error, setError] = useState('')
  const expired = new URLSearchParams(window.location.search).get('session') === 'expired'
  const returnTo = new URLSearchParams(window.location.search).get('returnTo')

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
      const housingPage = /^\/housing(?:\/details\?listing=\d+)?$/.test(returnTo)
      const allowed = housingPage || isHousingDestination(returnTo) || isRoommateDestination(returnTo)
      onAuthenticated(user, allowed ? returnTo : '/')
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
      {isHousingDestination(returnTo) && <p role="status">سجّل دخولك بحساب صاحب سكن عشان تضيف أو تعدّل سكنك.</p>}
      {isRoommateDestination(returnTo) && <p role="status">سجّل دخولك بحساب طالب عشان تكمّل بإعلانات شريك السكن.</p>}

      <ValidatedForm onSubmit={handleSubmit} onInput={clearError}>
        {hasError && (
          <p id="login-error" className="login-error" role="alert">
            {error}
          </p>
        )}

        <fieldset disabled={isLoading} aria-busy={isLoading}>
          <IdentifierField hasError={hasError} />

          <LoginPasswordField hasError={hasError} />

          <button className="submit-button" type="submit">
            {isLoading ? <><span className="spinner" aria-hidden="true" /> عم بندخلك…</> : 'سجّل دخولك'}
          </button>
        </fieldset>
        <span className="sr-only" role="status">{isLoading ? 'عم بندخلك…' : ''}</span>
      </ValidatedForm>

      <div className="divider">أو</div>
      <a className="guest-link" href="/housing">كمّل كزائر وتصفّح السكنات</a>
      <p className="register-link">جديد على محوَر؟ <a href="/register">إنشاء حساب</a></p>
    </>
  )
}
