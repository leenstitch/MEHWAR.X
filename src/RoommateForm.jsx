import { useEffect, useState } from 'react'
import ValidatedForm, { FieldError, useFieldError } from './ValidatedForm.jsx'
import { editRoommate, getRoommate, getRoommateDraft, publishRoommate, saveRoommateDraft } from './api.js'
import { bills, exceedsCapacity, fromResponse, getRoommateOptions, offering, partnerCount, roommateChoices, seeking, toRequest, years } from './roommateData.js'
import { Lifestyle, Occupancy, RoommateCard, RoommateLayout, Tip } from './RoommateUI.jsx'
import { UiIcon } from './SiteIdentity.jsx'
import search from './assets/ui-search.svg'
import house from './assets/icon-shared-housing.svg'
import check from './assets/ui-check.svg'
import plus from './assets/ui-plus.svg'
import minus from './assets/ui-minus.svg'
import alert from './assets/ui-alert.svg'

const steps = ['نوع الإعلان', 'السكن', 'أسلوب الحياة', 'عنك والتواصل']
const tips = [
  'اختيار تخصصك وسنتك الدراسية بساعد الطلاب يلاقوا شريك بناسبهم أكتر.',
  'حدد ميزانيتك والمنطقة القريبة من جامعتك لتوفّر وقت المواصلات.',
  'الوضوح في عادات النوم والدراسة بمنع أي سوء تفاهم بعد السكن.',
  'نبذة واضحة ومختصرة عن روتينك اليومي بتخلي الطلاب يرتاحوا ويتواصلوا معك أسرع.',
]
const quickBio = ['طالب هادي وبحب النظام', 'بدرس كثير بالبيت', 'بطبخ وبحب أشارك الأكل']

function Field({ label, value, change, name, options, required = true, ...props }) {
  const validation = useFieldError(name)
  const input = { name, value: value ?? '', onChange: event => change(name, event.target.value), required, ...props, ...validation }
  return <label>{label} {required && <b>*</b>}
    {options ? <select {...input}>
      <option value="" disabled={required}>اختار {label}</option>
      {options.map(({ id, name }) => <option value={id ?? ''} key={name} disabled={id == null}>{name}</option>)}
    </select> : <input {...input} />}
    <FieldError name={name} />
  </label>
}

function Choice({ value, choices, change }) {
  const validation = useFieldError('genderType')
  return <div className="rm-two pill-glide" {...validation}>
    {choices.map(([id, label]) => <button type="button" key={id} aria-pressed={value === id} onClick={() => change(id)}>
      {label}{value === id && <UiIcon className="rm-check" icon={check} />}
    </button>)}
  </div>
}

function Basics({ item, change, options }) {
  const yearValidation = useFieldError('studyYear')
  return <>
    <strong>نوع الإعلان <b>*</b></strong>
    <div className="rm-two rm-types pill-glide">
      {[[seeking, search, 'لسا ما لقيت سكن'], [offering, house, 'عندي شقة أو غرفة وبدي حدا يشاركني']].map(([type, icon, text]) =>
        <button type="button" key={type} aria-pressed={type === item.type} onClick={() => change('type', type)}>
          <span className="rm-type-icon">
            {type === seeking ? <UiIcon icon={icon} /> : <img src={icon} alt="" width="24" height="24" />}
          </span>
          <strong>{type === seeking ? 'بدوّر على شريك سكن' : 'عندي سكن وبدوّر على شريك'}</strong>
          <small>{text}</small>
          {item.type === type && <UiIcon className="rm-check" icon={check} />}
        </button>)}
    </div>
    <hr />
    <strong>الساكنين <b>*</b></strong>
    <Choice value={item.genderType} choices={[[1, 'طلاب'], [2, 'طالبات']]} change={value => change('genderType', value)} />
    <FieldError name="genderType" />
    <hr />
    <div className="rm-two">
      <Field label="الجامعة" name="universityId" value={item.universityId} options={options.universities} change={change} />
      <Field label="التخصص" name="major" value={item.major} maxLength={100} change={change} />
    </div>
    <hr />
    <strong>السنة الدراسية <b>*</b></strong>
    <div className="rm-options" {...yearValidation}>
      {['أولى', 'ثانية', 'ثالثة', 'رابعة', 'أخرى'].map((label, index) =>
        <button type="button" key={label} aria-pressed={Math.min(item.studyYear, 5) === index + 1}
          onClick={() => change('studyYear', index + 1)}>{label}</button>)}
    </div>
    <FieldError name="studyYear" />
    {item.studyYear >= 5 && <Field label="السنة الدراسية" name="studyYear" value={item.studyYear} change={change}
      options={years.slice(4).map((name, i) => ({ name, id: i + 5 }))} />}
  </>
}

function Counter({ label, value, min = 1, change, invalid, hint }) {
  return <div className="rm-line rm-counter">
    <div><strong>{label} <b>*</b></strong>{hint && <small>{hint}</small>}</div>
    <div className="rm-counter-controls">
      <button type="button" aria-label={'تقليل ' + label} disabled={value <= min} onClick={() => change(value - 1)}><UiIcon icon={minus} /></button>
      <output aria-invalid={invalid}>{value}</output>
      <button type="button" aria-label={'زيادة ' + label} disabled={value >= 10} onClick={() => change(value + 1)}><UiIcon icon={plus} /></button>
    </div>
  </div>
}

function Budget({ item, change }) {
  const min = Number(item.minPrice) || 0
  const max = Number(item.monthlyPrice) || 0
  return <>
    <strong>ميزانيتي الشهرية (₪) <b>*</b></strong>
    <small>حدد النطاق اللي بتقدر عليه، مش لازم رقم ثابت.</small>
    <div className="rm-budget">
      <span style={{ right: min / 100 + '%', left: (10000 - (max || 10000)) / 100 + '%' }} />
      <input aria-label="أقل ميزانية" type="range" min="1" max="10000" value={min || 1} onChange={e => change('minPrice', Math.min(Number(e.target.value), max || 10000))} />
      <input aria-label="أعلى ميزانية" type="range" min="1" max="10000" value={max || 10000} onChange={e => change('monthlyPrice', Math.max(Number(e.target.value), min))} />
    </div>
    <div className="rm-two">
      <Field label="من" name="minPrice" type="number" min="1" max="10000" value={item.minPrice} change={change} />
      <Field label="إلى" name="monthlyPrice" type="number" min="1" max="10000" value={item.monthlyPrice} change={change} />
    </div>
  </>
}

function Housing({ item, change, options }) {
  const capacityValidation = useFieldError('capacity')
  const hasHome = item.type === offering
  const overCapacity = exceedsCapacity(item)
  const unit = item.room === 'شقة' ? 'الشقة' : 'الغرفة'
  return <>
    <div className="rm-two">
      <Field label="المدينة" name="cityId" value={item.cityId} options={options.cities} change={change} />
      <Field label={hasHome ? 'المنطقة والشارع' : 'المنطقة المفضلة'} name="address" value={item.address} maxLength={200} change={change} />
    </div>
    <hr />
    {hasHome ? <>
      <strong>الشريك رح يشارك معك <b>*</b></strong>
      <div className="rm-options rm-unit pill-glide">
        {['غرفة', 'شقة'].map(name => <button key={name} type="button" aria-pressed={item.room === name}
          onClick={() => change('room', name)}>{name}</button>)}
      </div>
      <hr />
      <Counter label={'سعة ' + unit + ' (كم شخص بتسع؟)'} value={item.capacity} change={value => change('capacity', value)} />
      <Counter label="عدد الساكنين حالياً (إنت معهم)" value={item.residents} change={value => change('residents', value)} />
      <Counter label="كم شريك بدكم هلا؟" value={item.roommatesNeeded} invalid={overCapacity}
        hint="ممكن تكون السعة أكبر من اللي بدكم، حدد العدد اللي بدك ياه فعلاً بس."
        change={value => change('roommatesNeeded', value)} />
      <div className="rm-capacity" data-error={overCapacity} {...capacityValidation}>
        <div className="rm-line"><Occupancy item={item} />
          <strong>سعة {item.capacity} · ساكنين {item.residents} · مطلوب {partnerCount(item.roommatesNeeded)}</strong>
        </div>
        {overCapacity && <small id="capacity-error" role="alert"><UiIcon icon={alert} /> عدد الساكنين مع الشركاء المطلوبين أكبر من سعة {unit}.</small>}
      </div>
      <hr />
      <div className="rm-three">
        <Field name="monthlyPrice" label="حصة الشريك من الإيجار (₪)" type="number" min="1" max="10000" value={item.monthlyPrice} change={change} />
        <Field name="area" label="المساحة (م²)" type="number" min="1" value={item.area} change={change} />
        <Field name="date" label="متاح من تاريخ" type="date" value={item.date} change={change} />
      </div>
      <hr />
      <strong>الأسعار تشمل</strong>
      <div className="rm-options">
        {bills.map(name => <button key={name} type="button" aria-pressed={item.bills.includes(name)} onClick={() =>
          change('bills', item.bills.includes(name) ? item.bills.filter(value => value !== name) : [...item.bills, name])}>{name}</button>)}
      </div>
    </> : <>
      <Budget item={item} change={change} />
      <hr />
      <Field name="date" label="بدي أسكن من تاريخ" type="date" value={item.date} change={change} />
      <hr />
      <Counter label="كم شخص بدك تشارك معهم السكن؟" value={item.roommatesNeeded} change={value => change('roommatesNeeded', value)} />
    </>}
  </>
}

function Contact({ item, change, editing }) {
  const bioValidation = useFieldError('bio')
  const phoneValidation = useFieldError('phone')
  const termsValidation = useFieldError('terms')
  const prefix = /^\+?972/.test(item.phone) ? '+972' : '+970'
  const number = (item.phone || '').replace(/^\+?97[02]|^0/, '')
  return <>
    <label>
      <span className="rm-line"><strong>نبذة عنك <b>*</b></strong><small>{item.bio?.length || 0}/300</small></span>
      <textarea name="bio" {...bioValidation} required minLength={10} maxLength={300} rows={4} value={item.bio ?? ''} onChange={e => change('bio', e.target.value)}
        placeholder="احكي باختصار عن شخصيتك، دراستك، وشو اللي بدك ياه بالشريك…" />
      <FieldError name="bio" />
    </label>
    {!editing && <div className="rm-options">إضافة سريعة
      {quickBio.map(text => <button key={text} type="button" disabled={item.bio?.includes(text) || (item.bio?.length || 0) + text.length + 2 > 300}
        onClick={() => change('bio', [item.bio, text].filter(Boolean).join('، '))}>+ {text}</button>)}
    </div>}
    <hr />
    <label>رقم واتساب <b>*</b>
      <span className="rm-phone" dir="ltr">
        <select aria-label="مقدمة رقم واتساب" value={prefix} onChange={e => change('phone', e.target.value + number)}>
          <option>+970</option><option>+972</option>
        </select>
        <input name="phone" {...phoneValidation} type="tel" inputMode="numeric" required pattern="5[0-9]{8}" placeholder="599 123 456" value={number}
          onChange={e => {
            const digits = e.target.value.replace(/\D/g, '')
            const code = digits.match(/^(?:00)?(97[02])/)?.[1]
            const local = digits.replace(/^(?:00)?97[02]/, '').replace(/^0+/, '').slice(0, 9)
            change('phone', (code ? '+' + code : prefix) + local)
          }} />
      </span>
      <FieldError name="phone" />
    </label>
    <small>رقمك ما بنعرض بالموقع، والطلاب بتواصلوا معك عبر واتساب.</small>
    {!editing && <label className="rm-terms"><input name="terms" {...termsValidation} type="checkbox" required />بوافق على <a href="/terms">الشروط</a> و<a href="/privacy">سياسة الخصوصية</a></label>}
    <FieldError name="terms" />
  </>
}

function Success({ id }) {
  return <section className="rm-panel rm-success">
    <span><UiIcon icon={check} /></span>
    <h2>تم نشر إعلانك!</h2>
    <p>إعلانك صار ظاهر هلأ لطلاب جامعتك، وبقدروا يتواصلوا معك مباشرة عبر واتساب.</p>
    <div className="rm-actions">
      <a href={'/roommates/details?listing=' + id} className="home-button primary">شوف إعلانك</a>
      <a href="/roommates" className="home-button secondary">العودة لإعلانات الشركاء</a>
    </div>
  </section>
}

function initialItem(user, type) {
  return {
    name: user?.fullName?.split(' ')[0] || '', type, lifestyle: [], bills: [],
    capacity: 4, residents: 1, roommatesNeeded: 1, room: 'غرفة',
  }
}

export default function RoommateForm({ user, onLogout }) {
  const query = new URLSearchParams(window.location.search)
  const editId = query.get('edit')
  const type = query.get('type') === 'have' ? offering : seeking
  const [item, setItem] = useState(() => initialItem(user, type))
  const [options, setOptions] = useState(null)
  const [step, setStep] = useState(0)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')
  const [published, setPublished] = useState(null)
  const [attempt, setAttempt] = useState(0)
  const draftKey = 'roommate-basics:' + user.userId

  useEffect(() => {
    const controller = new AbortController()
    const { signal } = controller
    setError('')
    const source = editId ? getRoommate(editId, signal) : getRoommateDraft(signal)
    Promise.all([source, getRoommateOptions(signal)]).then(([data, choices]) => {
      if (signal.aborted) return
      if (editId && !data.summary.isMine) throw new Error('تعديل الإعلان غير متاح.')
      const saved = data ? fromResponse(data) : JSON.parse(sessionStorage.getItem(draftKey))
      const locations = roommateChoices(choices)
      const initial = { ...initialItem(user, type), ...saved }
      if (!locations.universities.some(option => option.id === Number(initial.universityId))) {
        initial.universityId = ''
      }
      setItem(initial)
      setOptions(locations)
    }).catch(error => { if (!signal.aborted) setError(error.message) })
    return () => controller.abort()
  }, [user, editId, type, attempt, draftKey])

  function change(name, value) {
    setError('')
    setMessage('')
    setItem(current => ({
      ...current,
      [name]: value,
      ...(name === 'type' ? { title: undefined } : {}),
      ...(name === 'address' ? { detailedAddress: value } : {}),
    }))
  }

  function move(index) {
    setStep(index)
    setError('')
    setMessage('')
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  async function save(draftOnly) {
    if (busy) return
    setError('')
    setMessage('')
    if (draftOnly && !Number(item.monthlyPrice) && !item.sharedHousingId) {
      sessionStorage.setItem(draftKey, JSON.stringify(item))
      setMessage('انحفظت المسودة بهالتبويب. بعد تحديد الميزانية بتقدر تحفظها على السيرفر.')
      return
    }
    if (exceedsCapacity(item)) return
    if (item.type === seeking && Number(item.minPrice) > Number(item.monthlyPrice)) {
      setError('أقل سعر أكبر من أعلى سعر.')
      return
    }
    if (!Number(item.monthlyPrice)) {
      setError('حدد الميزانية أو حصة الشريك أولاً عشان تحفظ المسودة.')
      return
    }
    setBusy(true)
    try {
      const body = toRequest(item)
      if (editId) {
        await editRoommate(editId, body)
        window.location.assign('/roommates/details?listing=' + editId)
      } else {
        const draft = await saveRoommateDraft(body)
        setItem(current => ({ ...current, sharedHousingId: draft.summary.sharedHousingId }))
        sessionStorage.removeItem(draftKey)
        if (draftOnly) setMessage('انحفظت المسودة.')
        else {
          const result = await publishRoommate()
          setPublished(result.summary.sharedHousingId)
          move(4)
        }
      }
    } catch (error) {
      setError(error.message)
    } finally {
      setBusy(false)
    }
  }

  const extraErrors = {}
  if (!editId && step === 0) {
    if (!item.genderType) extraErrors.genderType = 'اختار طلاب أو طالبات'
    if (!item.studyYear) extraErrors.studyYear = 'اختار السنة الدراسية'
  }
  if (editId || step === 1) {
    if (exceedsCapacity(item)) extraErrors.capacity = 'راجع عدد الساكنين والشركاء'
    if (item.type === seeking && Number(item.monthlyPrice) > 0 && Number(item.minPrice) > Number(item.monthlyPrice)) {
      extraErrors.monthlyPrice = 'أعلى ميزانية لازم تساوي أقل ميزانية أو تكون أكبر منها'
    }
  }
  if (!editId && step === 2) {
    if (!item.lifestyle[0]) extraErrors.sleep = 'اختار عادات النوم'
    if (!item.lifestyle[1]) extraErrors.smoking = 'اختار حالة التدخين'
  }
  if (editId || step === 3) {
    extraErrors.bio = (item.bio || '').trim().length < 10 ? 'اكتب نبذة عنك من 10 أحرف على الأقل' : ''
  }

  function submit() {
    if (!editId && step < 3) move(step + 1)
    else save(false)
  }

  const progress = editId || published ? 100 : [25, 50, 75, 95][step]
  return <RoommateLayout user={user} onLogout={onLogout}>
    <header className="rm-hero">
      <div className="home-container rm-form-heading">
        <h1>{editId ? 'عدّل إعلانك' : 'انشر إعلان شريك السكن.'}</h1>
        <p>{editId ? 'حدّث تفاصيل سكنك أو ميزانيتك أو نبذتك، والتعديلات بتظهر مباشرة للطلاب.' : 'عرّف الطلاب على نفسك وأسلوب حياتك، وخليهم يتواصلوا معك مباشرة.'}</p>
        <ol className="rm-steps">
          {steps.map((label, index) => <li key={label}>
            <button type="button" disabled={index >= step || busy || Boolean(published) || Boolean(editId)}
              aria-current={index === step ? 'step' : undefined} data-done={index < step} onClick={() => move(index)}>
              <span>{index < step ? '✓' : index + 1}</span>{label}
            </button>
          </li>)}
        </ol>
      </div>
    </header>
    {!options ? <div className="home-container rm-results">
      <p role="status">{error || 'عم نحمّل بيانات الإعلان…'}</p>
      {error && <button onClick={() => setAttempt(attempt + 1)}>حاول مرة ثانية</button>}
    </div> : <div className="home-container rm-columns">
      <div className="rm-stack">
        {published ? <Success id={published} /> : <>
          {!editId && <Tip>{step === 1 && item.type === offering ? 'توضيح إذا الإيجار شامل الفواتير والإنترنت بقلّل الأسئلة المتكررة.' : tips[step]}</Tip>}
          <ValidatedForm key={step} className="rm-panel rm-form" onSubmit={submit} extraErrors={extraErrors}>
            <fieldset key={step} disabled={busy}>
              {editId ? <>
                <Field label="الجامعة" name="universityId" value={item.universityId} options={options.universities} change={change} />
                <hr />
                {item.type === seeking ? <Budget item={item} change={change} /> :
                  <Field label="حصة الشريك من الإيجار (₪)" name="monthlyPrice" type="number" min="1" max="10000" value={item.monthlyPrice} change={change} />}
                <hr />
                <Field label="المنطقة المفضلة" name="address" value={item.address} maxLength={200} change={change} />
                <hr />
                <Contact item={item} change={change} editing />
              </> : <>
                {step === 0 && <Basics item={item} change={change} options={options} />}
                {step === 1 && <Housing item={item} change={change} options={options} />}
                {step === 2 && <>
                  <div className="rm-life-heading">
                    <h2>أسلوب الحياة</h2>
                    <p>اختار اللي بشبهك، رح تظهر على إعلانك وتساعد الطلاب يلاقوا الشريك المناسب.</p>
                  </div>
                  <Lifestyle values={item.lifestyle} onChange={(index, value) => {
                    const next = [...item.lifestyle]
                    next[index] = value
                    change('lifestyle', next)
                  }} />
                  <div className="rm-split">
                    <strong>خيار إضافي</strong>
                    <div className="rm-options">
                      <button type="button" aria-pressed={Boolean(item.splitBills)} onClick={() => change('splitBills', !item.splitBills)}>
                        {item.splitBills && <UiIcon icon={check} />}تقاسم فواتير
                      </button>
                    </div>
                  </div>
                </>}
                {step === 3 && <Contact item={item} change={change} />}
              </>}
              {error && <p role="alert">{error}</p>}
              {message && <p role="status">{message}</p>}
              <hr />
              <div className="rm-line">
                <div className="rm-line">
                  {editId ? <a className="home-button secondary" href={'/roommates/details?listing=' + editId}>إلغاء</a> : <>
                    <button type="button" className="home-button secondary" disabled={!step} onClick={() => move(step - 1)}>رجوع</button>
                    <button type="button" className="home-button secondary" disabled={exceedsCapacity(item)} onClick={() => save(true)}>احفظ كمسودة</button>
                  </>}
                </div>
                <button className="home-button primary" type="submit">{busy ? 'جاري الحفظ…' : editId ? 'احفظ التعديلات' : step === 3 ? 'انشر الإعلان' : 'التالي'}</button>
              </div>
            </fieldset>
          </ValidatedForm>
        </>}
      </div>
      <aside className="rm-stack rm-preview">
        <small>معاينة مباشرة لإعلانك</small>
        <RoommateCard item={item} options={options} preview />
        <div className="rm-panel rm-progress">
          <span style={{ '--progress': progress + '%', '--progress-angle': progress * 3.6 + 'deg' }}><b>{progress}%</b></span>
          <div><strong>اكتمال إعلانك</strong><p>{progress === 100 ? 'إعلانك مكتمل ومتاح للطلاب.' : step === 2 ? 'ممتاز! باقي خطوة أخيرة عنك والتواصل.' : step === 1 && item.type === offering ? 'حدد الإيجار ومساحة السكن وتاريخ التوفر للمهتمين.' : tips[step]}</p></div>
        </div>
      </aside>
    </div>}
  </RoommateLayout>
}
