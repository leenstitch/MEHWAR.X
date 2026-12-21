import { useEffect, useRef, useState } from 'react'
import { getOptions, register } from './api.js'
import { UiIcon } from './SiteIdentity.jsx'
import eyeIcon from './assets/ui-eye.svg'
import eyeOffIcon from './assets/ui-eye-off.svg'

function RegisterPasswordInput({ label, ...props }) {
  const [visible, setVisible] = useState(false)
  return (
    <div className="password-field">
      <input {...props} type={visible ? 'text' : 'password'} dir="ltr" autoComplete="new-password" required />
      <button type="button" aria-label={`${visible ? 'إخفاء' : 'إظهار'} ${label}`} onClick={() => setVisible(!visible)}>
        <UiIcon icon={visible ? eyeOffIcon : eyeIcon} />
      </button>
    </div>
  )
}

const roles = [
  { value: 'student', title: 'طالب', description: 'بدوّر على سكن أو شريك' },
  { value: 'owner', title: 'صاحب سكن', description: 'بعرض شقة أو غرفة' },
  { value: 'provider', title: 'صاحب محل / خدمة', description: 'مكتبة، مقهى، صيدلية' },
]

function SelectField({ name, label, options }) {
  return (
    <div className="form-field">
      <label htmlFor={name}>{label}</label>
      <select id={name} name={name} defaultValue="" required>
        <option value="" disabled>اختار {label}</option>
        {options.map((option) => <option key={option.id} value={option.id}>{option.name}</option>)}
      </select>
    </div>
  )
}

function RoleOptions({ role, onRoleChange }) {
  return (
    <fieldset className="role-options">
      <legend className="sr-only">الدور</legend>
      {roles.map(({ value, title, description }) => (
        <label className="role-option" key={value}>
          <input
            type="radio"
            name="role"
            value={value}
            checked={role === value}
            onChange={() => onRoleChange(value)}
          />
          <strong>{title}</strong>
          <small>{description}</small>
        </label>
      ))}
    </fieldset>
  )
}

function RoleFields({ isStudent, isProvider, errors, options }) {
  return (
    <div className="register-fields">
      <div className="form-field">
        <label htmlFor="register-name">{isProvider ? 'اسم المحل' : 'الاسم الكامل'}</label>
        <input id="register-name" name="name" autoComplete={isProvider ? 'organization' : 'name'} required aria-invalid={Boolean(errors.name)} aria-describedby={errors.name ? 'register-name-error' : undefined} />
        {errors.name && <small id="register-name-error" className="field-error" role="alert">{errors.name}</small>}
      </div>

      {isProvider && <SelectField name="service" label="نوع الخدمة" options={options.services} />}

      {isStudent ? (
        <>
          <SelectField name="university" label="الجامعة" options={options.universities} />
          <div className="form-field">
            <label htmlFor="contact">الإيميل الجامعي أو الجوال</label>
            <input id="contact" name="contact" dir="ltr" autoComplete="username" required aria-invalid={Boolean(errors.contact)} aria-describedby={errors.contact ? 'contact-error' : undefined} />
            {errors.contact && <small id="contact-error" className="field-error" role="alert">{errors.contact}</small>}
          </div>
        </>
      ) : (
        <>
          <div className="form-field">
            <label htmlFor="whatsapp">رقم واتساب</label>
            <div className="phone-field" dir="ltr">
              <span>+970</span>
              <input id="whatsapp" name="whatsapp" type="tel" autoComplete="tel-national" placeholder="59XXXXXXX" required aria-invalid={Boolean(errors.whatsapp)} aria-describedby={errors.whatsapp ? 'whatsapp-error' : undefined} />
            </div>
            {errors.whatsapp && <small id="whatsapp-error" className="field-error" role="alert">{errors.whatsapp}</small>}
          </div>
          <SelectField name="city" label="المدينة" options={options.cities} />
        </>
      )}
    </div>
  )
}

export default function RegisterPage({ onAuthenticated }) {
  const [role, setRole] = useState('')
  const [password, setPassword] = useState('')
  const [status, setStatus] = useState('idle')
  const [errors, setErrors] = useState({})
  const [requestError, setRequestError] = useState('')
  const [formError, setFormError] = useState('')
  const resultHeading = useRef(null)
  const [options, setOptions] = useState(null)
  const [optionsError, setOptionsError] = useState('')
  const [attempt, setAttempt] = useState(0)
  const isLoading = status === 'loading'
  const isStudent = role === 'student'
  const isProvider = role === 'provider'

  useEffect(() => {
    if (status === 'success') resultHeading.current?.focus()
  }, [status])

  useEffect(() => {
    if (!role) return

    const controller = new AbortController()
    const { signal } = controller
    const cities = isStudent ? Promise.resolve([]) : getOptions('cities', 'cityId', signal)
    const universities = isStudent ? getOptions('universities', 'universityId', signal) : Promise.resolve([])
    const services = isProvider ? getOptions('service-categories', 'serviceCategoryId', signal) : Promise.resolve([])

    Promise.all([cities, universities, services])
      .then(([cities, universities, services]) => {
        if (!signal.aborted) setOptions({ cities, universities, services })
      })
      .catch((error) => {
        if (!signal.aborted) setOptionsError(error.message)
      })

    return () => controller.abort()
  }, [role, isStudent, isProvider, attempt])

  let strength = 'ضعيفة'
  if (password.length >= 8) strength = 'وسط'
  if (password.length >= 12 && /[0-9]/.test(password) && /[^a-zA-Z0-9]/.test(password)) strength = 'قوية'

  function changeRole(value) {
    setRole(value)
    setErrors({})
    setOptions(null)
    setOptionsError('')
    setRequestError('')
    setFormError('')
  }

  function clearError(event) {
    if (formError) setFormError('')
    if (requestError) setRequestError('')
    const field = event.target.name
    if (errors[field]) setErrors({ ...errors, [field]: '' })
    if (field === 'password' && errors.confirmPassword) {
      setErrors((current) => ({ ...current, confirmPassword: '' }))
    }
  }

  function showInvalidField(event) {
    const { name, validity } = event.target
    if (name === 'terms') setFormError('لازم توافق على الشروط وسياسة الخصوصية عشان تكمّل التسجيل.')
    else if (name === 'password' && validity.tooShort) setFormError('كلمة المرور لازم تكون 8 أحرف أو أكثر.')
    else setFormError('راجع الحقول المطلوبة فوق وبعدين جرّب مرة ثانية.')
  }

  async function handleSubmit(event) {
    event.preventDefault()
    if (!role || !options || isLoading) return

    const fields = new FormData(event.currentTarget)
    const nextErrors = {}
    if (!fields.get('name').trim()) nextErrors.name = 'هاد الحقل مطلوب'
    if (isStudent) {
      const contact = fields.get('contact').trim()
      if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$|^0?5[0-9]{8}$/.test(contact)) {
        nextErrors.contact = 'تأكد من الإيميل الجامعي أو رقم الجوال'
      }
    } else if (!/^0?5[0-9]{8}$/.test(fields.get('whatsapp').trim())) {
      nextErrors.whatsapp = 'رقم الجوال مش صحيح'
    }
    if (password !== fields.get('confirmPassword')) nextErrors.confirmPassword = 'كلمات المرور مش متطابقة'
    setErrors(nextErrors)
    setFormError(Object.values(nextErrors)[0] ?? '')
    if (Object.keys(nextErrors).length) return

    const name = fields.get('name').trim()
    const payload = { password, confirmPassword: fields.get('confirmPassword') }
    if (isStudent) {
      const contact = fields.get('contact').trim()
      payload.fullName = name
      payload.universityId = Number(fields.get('university'))
      if (contact.includes('@')) payload.universityEmail = contact
      else payload.phoneNumber = contact
    } else {
      payload.cityId = Number(fields.get('city'))
      payload.phoneNumber = '+970' + fields.get('whatsapp').trim().replace(/^0/, '')
      if (isProvider) {
        payload.businessName = name
        payload.serviceCategoryId = Number(fields.get('service'))
      } else {
        payload.fullName = name
      }
    }

    setRequestError('')
    setStatus('loading')
    try {
      const user = await register(role, payload)
      setPassword('')
      setStatus('success')
      onAuthenticated(user)
    } catch (error) {
      setRequestError(error.message)
      setStatus('idle')
    }
  }

  return (
    <>
      {status === 'success' ? (
        <div className="register-success" role="status">
          <h1 id="register-title" ref={resultHeading} tabIndex={-1}>تمام، صار عندك حساب 🎉</h1>
          <a className="submit-button" href={role === 'owner' ? '/housing/new' : '/'}>
            {role === 'owner' ? 'كمّل لإضافة سكنك' : 'روح للرئيسية'}
          </a>
        </div>
      ) : (
        <>
          <h1 id="register-title">اختار دورك بمحوَر</h1>
          <p className="login-description">حدّد صفتك وبنخصصلك السكنات والخدمات المناسبة.</p>
          <form onSubmit={handleSubmit} onChange={clearError} onInvalidCapture={showInvalidField}>
            <fieldset disabled={isLoading} aria-busy={isLoading}>
              <RoleOptions role={role} onRoleChange={changeRole} />

              {role && !options && !optionsError && <p role="status">عم نحمّل القوائم…</p>}
              {optionsError && (
                <div>
                  <p className="login-error" role="alert">{optionsError}</p>
                  <button className="theme-button" type="button" onClick={() => {
                    setOptionsError('')
                    setAttempt(attempt + 1)
                  }}>حاول مرة تانية</button>
                </div>
              )}
              {role && options && (
                <>
                  <RoleFields key={role} isStudent={isStudent} isProvider={isProvider} errors={errors} options={options} />

                  <div className="form-field">
                    <label htmlFor="register-password">كلمة المرور</label>
                    <RegisterPasswordInput id="register-password" name="password" label="كلمة المرور" minLength={8} value={password} onChange={(event) => setPassword(event.target.value)} aria-describedby="password-strength" />
                    <small id="password-strength">{password ? `قوة كلمة المرور: ${strength}` : '8 أحرف على الأقل'}</small>
                  </div>
                  <div className="form-field">
                    <label htmlFor="confirmPassword">تأكيد كلمة المرور</label>
                    <RegisterPasswordInput id="confirmPassword" name="confirmPassword" label="تأكيد كلمة المرور" aria-invalid={Boolean(errors.confirmPassword)} aria-describedby={errors.confirmPassword ? 'confirm-error' : undefined} />
                    {errors.confirmPassword && <small id="confirm-error" className="field-error" role="alert">{errors.confirmPassword}</small>}
                  </div>

                  <label className="remember-me">
                    <input type="checkbox" name="terms" required />
                    <span>بوافق على <a href="/terms" target="_blank" rel="noreferrer">الشروط</a> و<a href="/privacy" target="_blank" rel="noreferrer">سياسة الخصوصية</a></span>
                  </label>

                  {(formError || requestError) && <p className="login-error" role="alert">{requestError || formError}</p>}
                  <button className="submit-button" type="submit">
                    {isLoading ? <><span className="spinner" aria-hidden="true" /> عم بنجهّز حسابك…</> : 'أنشئ حسابك وانطلق'}
                  </button>
                </>
              )}
            </fieldset>
            <span className="sr-only" role="status">{isLoading ? 'عم بنجهّز حسابك…' : ''}</span>
          </form>
          <p className="register-link">عندك حساب؟ <a href="/login">سجّل دخولك</a></p>
        </>
      )}
    </>
  )
}
