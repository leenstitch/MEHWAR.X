import { useEffect, useRef, useState } from 'react'
import { getOptions, register } from './api.js'
import { getUniversities } from './universities.js'
import { focusFirstError } from './ValidatedForm.jsx'
import { UiIcon } from './SiteIdentity.jsx'
import eyeIcon from './assets/ui-eye.svg'
import eyeOffIcon from './assets/ui-eye-off.svg'
import studentIcon from './assets/icon-student.svg'
import ownerIcon from './assets/icon-property-owner.svg'
import providerIcon from './assets/service-provider.svg'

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
  { value: 'student', icon: studentIcon, title: 'طالب', description: 'بدوّر على سكن أو شريك' },
  { value: 'owner', icon: ownerIcon, title: 'صاحب سكن', description: 'بعرض شقة أو غرفة' },
  { value: 'provider', icon: providerIcon, title: 'صاحب محل / خدمة', description: 'مكتبة، مقهى، صيدلية' },
]

function Field({ name, label, error, options, type = 'text', ...props }) {
  const input = {
    id: name, name, required: true, 'aria-invalid': Boolean(error),
    'aria-describedby': error ? name + '-error' : undefined,
  }
  return (
    <div className={'form-field field-' + name}>
      <label htmlFor={name}>{label}</label>
      {options ? (
        <select {...input} defaultValue="">
          <option value="" disabled>اختار {label}</option>
          {options.map(({ id, name }) => <option key={name} value={id} disabled={id == null}>{name}</option>)}
        </select>
      ) : type === 'password' ? (
        <RegisterPasswordInput {...input} {...props} label={label} />
      ) : type === 'tel' ? (
        <div className="phone-field" dir="ltr">
          <span>+970</span>
          <input {...input} {...props} type="tel" autoComplete="tel-national" placeholder="59XXXXXXX" />
        </div>
      ) : <input {...input} {...props} />}
      {error && <small id={name + '-error'} className="field-error" role="alert">{error}</small>}
    </div>
  )
}

function RoleOptions({ role, onRoleChange }) {
  return (
    <fieldset className="role-options">
      <legend className="sr-only">الدور</legend>
      {roles.map(({ value, title, description, icon }) => (
        <label className="role-option" key={value} data-selected={role === value}>
          <input type="radio" name="role" value={value} checked={role === value} onChange={() => onRoleChange(value)} />
          <span className="role-icon"><img src={icon} alt="" /></span>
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
      <Field name="name" label={isProvider ? 'اسم المحل' : 'الاسم الكامل'} error={errors.name}
        autoComplete={isProvider ? 'organization' : 'name'} maxLength={150}
        placeholder={isProvider ? 'مثلاً، مكتبة الجامعة' : 'مثلاً، محمد أحمد'} />
      {isStudent ? (
        <>
          <Field name="university" label="الجامعة" options={options.universities} error={errors.university} />
          <Field name="contact" label="الإيميل الجامعي أو رقم الجوال" error={errors.contact}
            dir="ltr" autoComplete="username" maxLength={256} placeholder="name@najah.edu أو 059XXXXXXX" />
        </>
      ) : (
        <>
          {isProvider && <Field name="service" label="نوع الخدمة" options={options.services} error={errors.service} />}
          <Field name="whatsapp" type="tel" label="رقم واتساب" error={errors.whatsapp} maxLength={10} />
          <Field name="city" label="المدينة" options={options.cities} error={errors.city} />
        </>
      )}
    </div>
  )
}

function registrationErrors(fields, isStudent, isProvider) {
  const errors = {}
  const name = fields.get('name').trim()
  if (!name) errors.name = 'هاد الحقل مطلوب'
  else if (name.length < 2) errors.name = 'اكتب حرفين على الأقل'
  if (isStudent) {
    if (!fields.get('university')) errors.university = 'اختار الجامعة'
    const contact = fields.get('contact').trim()
    if (!contact) errors.contact = 'هاد الحقل مطلوب'
    else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$|^0?5[0-9]{8}$/.test(contact)) {
      errors.contact = 'تأكد من الإيميل الجامعي أو رقم الجوال'
    }
  } else {
    if (isProvider && !fields.get('service')) errors.service = 'اختار نوع الخدمة'
    const phone = fields.get('whatsapp').trim()
    if (!/^0?5[0-9]{8}$/.test(phone)) errors.whatsapp = phone ? 'رقم الجوال مش صحيح' : 'هاد الحقل مطلوب'
    if (!fields.get('city')) errors.city = 'اختار المدينة'
  }
  if (fields.get('password').length < 10) errors.password = 'كلمة المرور لازم تكون 10 أحرف أو أكثر'
  if (!fields.get('confirmPassword')) errors.confirmPassword = 'أكد كلمة المرور'
  else if (fields.get('password') !== fields.get('confirmPassword')) errors.confirmPassword = 'كلمات المرور مش متطابقة'
  if (!fields.has('terms')) errors.terms = 'لازم توافق على الشروط وسياسة الخصوصية عشان تكمّل التسجيل.'
  return errors
}

function serverErrors(error, isStudent) {
  const phone = isStudent ? 'contact' : 'whatsapp'
  const names = {
    fullname: 'name', businessname: 'name', universityid: 'university', cityid: 'city',
    servicecategoryid: 'service', universityemail: 'contact', phonenumber: phone,
    password: 'password', confirmpassword: 'confirmPassword',
  }
  const errors = {}
  for (const [key, messages] of Object.entries(error.validation ?? {})) {
    const field = names[key.split('.').pop().toLowerCase()]
    if (field) errors[field] = Array.isArray(messages) ? messages[0] : messages
  }
  if (Object.keys(errors).length || ![400, 409].includes(error.status)) return errors
  if (/الإيميل|البريد/.test(error.message)) errors.contact = error.message
  else if (/الهاتف|الجوال/.test(error.message)) errors[phone] = error.message
  else if (/الجامعة/.test(error.message)) errors.university = error.message
  else if (/المدينة/.test(error.message)) errors.city = error.message
  else if (/نوع المحل/.test(error.message)) errors.service = error.message
  else if (/كلمة المرور|password/i.test(error.message)) errors.password = error.message
  return errors
}

export function RegisterSuccess({ role }) {
  const heading = useRef(null)

  useEffect(() => {
    heading.current?.focus()
  }, [])

  return (
    <div className="register-success" role="status">
      <span className="success-orb" aria-hidden="true" />
      <h1 id="register-title" ref={heading} tabIndex={-1}>تمام، صار عندك حساب</h1>
      <p>حسابك جاهز الآن — بتقدر تتصفّح السكنات الموثّقة، شريك السكن المناسب، والخدمات القريبة من جامعتك.</p>
      <a className="submit-button" href={role === 'owner' ? '/housing/new' : '/'}>كمّل</a>
    </div>
  )
}

export default function RegisterPage({ onAuthenticated }) {
  const [role, setRole] = useState('')
  const [password, setPassword] = useState('')
  const [status, setStatus] = useState('idle')
  const [errors, setErrors] = useState({})
  const [requestError, setRequestError] = useState('')
  const form = useRef(null)
  const [options, setOptions] = useState(null)
  const [optionsError, setOptionsError] = useState('')
  const [attempt, setAttempt] = useState(0)
  const isLoading = status === 'loading'
  const isStudent = role === 'student'
  const isProvider = role === 'provider'

  useEffect(() => {
    if (!role) return

    const controller = new AbortController()
    const { signal } = controller
    const cities = isStudent ? Promise.resolve([]) : getOptions('cities', 'cityId', signal)
    const universities = isStudent ? getUniversities(signal) : Promise.resolve([])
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
  if (password.length >= 10) strength = 'وسط'
  if (password.length >= 12 && /[0-9]/.test(password) && /[^a-zA-Z0-9]/.test(password)) strength = 'قوية'

  function changeRole(value) {
    setRole(value)
    setErrors({})
    setOptions(null)
    setOptionsError('')
    setRequestError('')
    setPassword('')
  }

  function clearError(event) {
    setRequestError('')
    const field = event.target.name
    if (errors[field] || (field === 'password' && errors.confirmPassword)) {
      setErrors(current => ({
        ...current, [field]: '', ...(field === 'password' && { confirmPassword: '' }),
      }))
    }
  }

  function showErrors(nextErrors) {
    setErrors(nextErrors)
    if (Object.keys(nextErrors).length) focusFirstError(form.current)
  }

  async function handleSubmit(event) {
    event.preventDefault()
    if (!role || !options || isLoading) return

    const fields = new FormData(event.currentTarget)
    const nextErrors = registrationErrors(fields, isStudent, isProvider)
    showErrors(nextErrors)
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
      setStatus('idle')
      const nextErrors = serverErrors(error, isStudent)
      if (Object.keys(nextErrors).length) showErrors(nextErrors)
      else setRequestError(error.message)
    }
  }

  return (
    <>
      {status === 'success' ? (
        <RegisterSuccess role={role} />
      ) : (
        <>
          <h1 id="register-title">اختار دورك بمحوَر</h1>
          <p className="login-description">حدّد صفتك وبنخصصلك السكنات والخدمات المناسبة.</p>
          <form className="register-form" ref={form} noValidate onSubmit={handleSubmit} onChange={clearError}>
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

                  <div className="register-fields password-fields" key={role}>
                    <Field name="password" type="password" label="كلمة المرور" error={errors.password}
                      maxLength={128} value={password} onChange={event => setPassword(event.target.value)} />
                    <Field name="confirmPassword" type="password" label="تأكيد كلمة المرور"
                      maxLength={128} error={errors.confirmPassword} />
                  </div>
                  <div className="password-strength" data-strength={password ? strength : ''}>
                    <span /><span /><span />
                    <small>ضعيفة · وسط · قوية</small>
                    <small>10 أحرف على الأقل</small>
                  </div>

                  <label className="remember-me">
                    <input type="checkbox" name="terms" required aria-invalid={Boolean(errors.terms)}
                      aria-describedby={errors.terms ? 'terms-error' : undefined} />
                    <span>بوافق على <a href="/terms" target="_blank" rel="noreferrer">الشروط</a> و<a href="/privacy" target="_blank" rel="noreferrer">سياسة الخصوصية</a></span>
                  </label>

                  {errors.terms && <small className="field-error" id="terms-error" role="alert">{errors.terms}</small>}
                  {requestError && <p className="login-error" role="alert">{requestError}</p>}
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
