import { createContext, useContext, useState } from 'react'

const Errors = createContext({})

function fieldMessage(field) {
  const { validity, value, type, min, max } = field
  if (!field.willValidate) return ''
  if (validity.badInput) return 'أدخل رقم صحيح'
  if (validity.valueMissing || (field.required && type !== 'password' && !value.trim())) {
    if (type === 'checkbox') return 'وافق على الشروط وسياسة الخصوصية عشان تكمّل'
    if (field.name === 'university' || field.name === 'universityId') return 'اختار الجامعة'
    if (field.name === 'cityId') return 'اختار المدينة'
    if (type === 'radio') return 'اختار ' + field.name
    if (field.tagName === 'SELECT') return 'اختار من الخيارات هون'
    if (type === 'date') return 'حدد التاريخ'
    if (type === 'tel') return 'أدخل رقم واتساب'
    return 'هاد الحقل مطلوب'
  }
  if (validity.rangeUnderflow || validity.rangeOverflow) {
    if (min && max) return `أدخل قيمة بين ${min} و${max}`
    return min ? `القيمة لازم تكون ${min} أو أكثر` : `القيمة لازم تكون ${max} أو أقل`
  }
  if (validity.stepMismatch) return 'أدخل رقم صحيح أو راجع عدد المنازل العشرية'
  if (validity.tooShort) return `اكتب ${field.minLength} أحرف على الأقل`
  if (validity.patternMismatch && type === 'tel') {
    return field.pattern.startsWith('5[69]') ? 'أدخل 9 أرقام تبدأ بـ 59 أو 56، بدون المقدمة' : 'أدخل 9 أرقام تبدأ بـ 5، بدون المقدمة'
  }
  return validity.valid ? '' : 'راجع القيمة بهاد الحقل'
}

export function focusFirstError(form) {
  requestAnimationFrame(() => {
    const field = form.querySelector('[aria-invalid="true"]')
    if (!field) return
    const target = field.matches('input, select, textarea, button') ? field : field.querySelector('button:enabled')
    target?.focus({ preventScroll: true })
    const visibleField = field.closest('.wizard-choices, .add-housing-upload') || field
    visibleField.scrollIntoView({ block: 'center' })
  })
}

export function useFieldError(name, hint) {
  const message = useContext(Errors)[name]
  return {
    'aria-invalid': Boolean(message),
    'aria-describedby': [message && name + '-error', hint].filter(Boolean).join(' ') || undefined,
  }
}

export function FieldError({ name }) {
  const message = useContext(Errors)[name]
  return message ? <small className="field-error" id={name + '-error'} role="alert">{message}</small> : null
}

export default function ValidatedForm({ onSubmit, extraErrors = {}, children, ...props }) {
  const [errors, setErrors] = useState({})
  const [attempted, setAttempted] = useState(false)

  function submit(event) {
    event.preventDefault()
    const form = event.currentTarget
    const next = {}
    for (const field of form.elements) {
      if (!field.name) continue
      const message = fieldMessage(field)
      if (message) next[field.name] = message
    }
    setAttempted(true)
    setErrors(next)
    if (Object.keys(next).length || Object.values(extraErrors).some(Boolean)) {
      focusFirstError(form)
      return
    }
    onSubmit(event)
  }

  function change(event) {
    const field = event.target
    if (errors[field.name]) setErrors(current => ({ ...current, [field.name]: fieldMessage(field) }))
  }

  return (
    <Errors.Provider value={attempted ? { ...errors, ...extraErrors } : {}}>
      <form {...props} noValidate onSubmit={submit} onChange={change}>{children}</form>
    </Errors.Provider>
  )
}
