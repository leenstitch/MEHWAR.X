import { useEffect, useRef, useState } from 'react'
import ValidatedForm, { FieldError, useFieldError } from './ValidatedForm.jsx'
import { getRoommate, getRoommates } from './api.js'
import { fromResponse, getRoommateOptions, isStudent, offering, roommateChoices, roommatePublishLink, seeking, years } from './roommateData.js'
import { RoommateCard, RoommateLayout, Lifestyle } from './RoommateUI.jsx'
import SkeletonHandoff from './SkeletonHandoff.jsx'
import { UiIcon } from './SiteIdentity.jsx'
import student from './assets/icon-student.svg'
import plus from './assets/ui-plus.svg'
import search from './assets/ui-search.svg'
import filter from './assets/ui-filter.svg'
import chevron from './assets/ui-chevron.svg'
import close from './assets/ui-close.svg'

const filterTitles = ['الجامعة', 'المدينة', 'الساكنين', 'نوع الإعلان', 'الميزانية', 'أسلوب الحياة', 'فلاتر إضافية']
const emptyFilters = { lifestyle: [] }

function PublishLink({ user, type }) {
  if (user && !isStudent(user)) {
    return <p className="rm-student-note">
      نشر إعلان شريك متاح بـ<a href={roommatePublishLink(null, type)}>حساب طالب</a> فقط.
    </p>
  }
  return <a className="home-button primary" href={roommatePublishLink(user, type)}>
    <UiIcon icon={plus} />انشر إعلان شريك
  </a>
}

function RoommateHero({ type, changeType, user }) {
  return <header className="rm-hero">
    <div className="home-container rm-hero-content">
      <div>
        <h1>لاقي شريك<br />سكنك على مدارك.</h1>
        <p>شوف طلاب بنفس جامعتك وميزانيتك وأسلوب حياتك، وتواصل معهم مباشرة.</p>
        <div className="rm-switch pill-glide">
          <button type="button" aria-pressed={type === seeking} onClick={() => changeType(seeking)}>بدوّر على شريك سكن</button>
          <button type="button" aria-pressed={type === offering} onClick={() => changeType(offering)}>عندي سكن وبدوّر على شريك</button>
        </div>
        <PublishLink user={user} type={type} />
      </div>
      <div className="rm-orbit" aria-hidden="true">
        <span><img src={student} alt="" /></span>
        <b>م</b><b>أ</b><b>س</b><b>ل</b><i />
      </div>
    </div>
  </header>
}

function ExtraFilters({ filters, onApply, onClose }) {
  const dialog = useRef(null)
  const [major, setMajor] = useState(filters.major ?? '')
  const [year, setYear] = useState(filters.year ?? '')
  useEffect(() => { dialog.current.showModal() }, [])
  return <dialog ref={dialog} className="rm-extra" aria-label="فلاتر إضافية" onCancel={onClose}
    onClick={event => { if (event.target === event.currentTarget) onClose() }}>
    <div>
      <div className="rm-line"><h2>فلاتر إضافية</h2>
        <button type="button" aria-label="إغلاق" onClick={onClose}><UiIcon icon={close} /></button>
      </div>
      <label>التخصص<input value={major} onChange={event => setMajor(event.target.value)} placeholder="هندسة" /></label>
      <label>السنة الدراسية<select value={year} onChange={event => setYear(event.target.value)}>
        <option value="">كل السنوات</option>
        {years.map((name, i) => <option value={i + 1} key={name}>سنة {name}</option>)}
      </select></label>
      <div className="rm-actions">
        <button className="home-button secondary" onClick={() => onApply({ major: '', year: '' })}>مسح</button>
        <button className="home-button primary" onClick={() => onApply({ major: major.trim(), year })}>طبّق</button>
      </div>
    </div>
  </dialog>
}

function BudgetField({ name, draft, setDraft }) {
  const validation = useFieldError(name)
  return <label>{name === 'min' ? 'من (₪)' : 'إلى (₪)'}
    <input name={name} type="number" min="0" max="10000" value={draft[name] ?? ''} {...validation}
      onChange={event => setDraft({ ...draft, [name]: event.target.value })} />
    <FieldError name={name} />
  </label>
}

function Filters({ options, filters, setFilters }) {
  const [open, setOpen] = useState(-1)
  const [draft, setDraft] = useState(filters)
  const wrapper = useRef(null)
  const locations = roommateChoices(options)
  const choices = [
    locations.universities.map(({ id, name }) => [id, name]),
    locations.cities.map(({ id, name }) => [id, name]),
    [[1, 'طلاب'], [2, 'طالبات']],
    [[seeking, seeking], [offering, offering]],
  ]
  const keys = ['universityId', 'cityId', 'genderType', 'type']
  const selected = keys.map((key, index) => choices[index].find(([id]) => id != null && id === filters[key])?.[1])
  if (selected[0] === 'جامعة النجاح الوطنية') selected[0] = 'جامعة النجاح'
  const lifestyle = filters.lifestyle.filter(Boolean)
  const extras = Number(Boolean(filters.major)) + Number(Boolean(filters.year))
  const budget = filters.min || filters.max
  const active = [...selected, budget, lifestyle.length, extras]
  const clear = [{ universityId: null }, { cityId: null }, { genderType: null }, { type: null },
    { min: '', max: '' }, { lifestyle: [] }, { major: '', year: '' }]

  useEffect(() => {
    if (open < 0 || open === 6) return
    function outside(event) {
      if (!wrapper.current.contains(event.target)) setOpen(-1)
    }
    function escape(event) {
      if (event.key === 'Escape') setOpen(-1)
    }
    document.addEventListener('pointerdown', outside)
    document.addEventListener('keydown', escape)
    return () => {
      document.removeEventListener('pointerdown', outside)
      document.removeEventListener('keydown', escape)
    }
  }, [open])

  function apply(change) {
    setFilters({ ...filters, ...change })
    setOpen(-1)
  }

  function setHabit(index, value) {
    const next = [...draft.lifestyle]
    next[index] = value
    setDraft({ ...draft, lifestyle: next })
  }

  return <div ref={wrapper} className="rm-filters">
    <div className="rm-filter-row">
      {filterTitles.map((title, index) => <button key={title} type="button" aria-expanded={open === index}
        data-active={Boolean(active[index])} onClick={() => {
          setDraft(filters)
          setOpen(index === open ? -1 : index)
        }}>
        {index === 6 && <UiIcon icon={filter} />}
        {title}{selected[index] && ': ' + (index === 0 ? selected[index].replace('جامعة ', '') : selected[index])}
        {index === 5 && lifestyle.length > 0 && ' · ' + lifestyle.length}
        {index === 6 && extras > 0 && <small className="rm-tag">{extras}</small>}
        {index !== 6 && <UiIcon icon={chevron} />}
      </button>)}
    </div>
    {open >= 0 && open < 6 && <section key={open} className="rm-panel rm-filter-box" data-wide={open === 5}>
      <div className="rm-line"><h2>{filterTitles[open]}</h2><button onClick={() => apply(clear[open])}>مسح</button></div>
      {open < 4 && <div className={open === 0 ? 'rm-options' : 'rm-options pill-glide'} data-list={open === 0}>
        {choices[open].map(([id, label]) => <button type="button" aria-pressed={id != null && filters[keys[open]] === id}
          disabled={id == null} title={id == null ? 'غير متوفر حالياً' : undefined}
          key={label} onClick={() => {
            setFilters({ ...filters, [keys[open]]: id })
            if (open === 0) setOpen(-1)
          }}>
          {label}
          {open === 0 && id != null && filters.universityId === id && <span aria-hidden="true">✓</span>}
        </button>)}
      </div>}
      {open === 2 && <p>إذا ما اخترت، بنعرض الكل.</p>}
      {open === 4 && <ValidatedForm onSubmit={() => apply(draft)}
        extraErrors={{ max: draft.max && Number(draft.min) > Number(draft.max) ? 'أعلى ميزانية لازم تساوي أقل ميزانية أو تكون أكبر منها' : '' }}>
        <div className="rm-two">
          <BudgetField name="min" draft={draft} setDraft={setDraft} />
          <BudgetField name="max" draft={draft} setDraft={setDraft} />
        </div>
        <div className="rm-actions">
          <button type="button" className="home-button secondary" onClick={() => apply(clear[open])}>مسح</button>
          <button type="submit" className="home-button primary">طبّق</button>
        </div>
      </ValidatedForm>}
      {open === 5 && <Lifestyle values={draft.lifestyle} onChange={setHabit} />}
      {open === 5 && <div className="rm-actions">
        <button className="home-button secondary" onClick={() => apply(clear[open])}>مسح</button>
        <button className="home-button primary" onClick={() => apply(draft)}>طبّق</button>
      </div>}
    </section>}
    {open === 6 && <ExtraFilters filters={filters} onApply={apply} onClose={() => setOpen(-1)} />}
    <div className="rm-chips">
      {selected.map((name, index) => name && <button key={index} onClick={() => apply(clear[index])}>{name} ×</button>)}
      {budget && <button onClick={() => apply(clear[4])}>{filters.min || 0} – {filters.max || 10000} ₪ ×</button>}
      {filters.lifestyle.map((value, index) => value && <button key={value} onClick={() => {
        const next = [...filters.lifestyle]
        next[index] = ''
        apply({ lifestyle: next })
      }}>{value} ×</button>)}
      {filters.major && <button onClick={() => apply({ major: '' })}>{filters.major} ×</button>}
      {filters.year && <button onClick={() => apply({ year: '' })}>سنة {years[filters.year - 1]} ×</button>}
    </div>
  </div>
}

function matches(item, filters) {
  return (!filters.universityId || item.universityId === filters.universityId)
    && (!filters.cityId || item.cityId === filters.cityId)
    && (!filters.genderType || item.genderType === filters.genderType)
    && (!filters.type || item.type === filters.type)
    && (!filters.min || item.monthlyPrice >= Number(filters.min))
    && (!filters.max || (item.minPrice || item.monthlyPrice) <= Number(filters.max))
    && (!filters.major || item.major?.includes(filters.major))
    && (!filters.year || item.studyYear === Number(filters.year))
    && filters.lifestyle.every((value, index) => !value || item.lifestyle[index] === value)
}

function LoadingCards() {
  return <div className="rm-grid" aria-hidden="true">
    {Array.from({ length: 6 }, (_, i) => <div key={i} className="rm-panel rm-card rm-loading">
      <div className="rm-profile"><span className="rm-avatar" /><div><span /><span /></div></div>
      <span className="w-28 h-6" />
      <span className="w-48 h-4" />
      <span className="w-32 h-7" />
      <div className="flex gap-2"><span className="w-20 h-7" /><span className="w-20 h-7" /></div>
      <div className="rm-actions"><span /><span /></div>
    </div>)}
  </div>
}

export default function RoommatesPage({ user, onLogout }) {
  const mine = new URLSearchParams(window.location.search).get('view') === 'mine'
  const [filters, setFilters] = useState(emptyFilters)
  const [items, setItems] = useState([])
  const [options, setOptions] = useState({ universities: [], cities: [] })
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [attempt, setAttempt] = useState(0)

  useEffect(() => {
    if (mine && !isStudent(user)) return
    const controller = new AbortController()
    const { signal } = controller
    setLoading(true)
    setError('')
    async function load() {
      const [choices, first] = await Promise.all([getRoommateOptions(signal), getRoommates(1, mine, signal)])
      if (signal.aborted) return
      setOptions(choices)
      const results = []
      for (let page = 1; page <= Math.max(1, first.totalPages ?? Math.ceil(first.totalCount / 12)); page++) {
        const batch = page === 1 ? first : await getRoommates(page, mine, signal)
        const details = await Promise.all(batch.items.map(async item => {
          try {
            return await getRoommate(item.sharedHousingId, signal)
          } catch (error) {
            if (error.status !== 404) throw error
            return null
          }
        }))
        results.push(...details.filter(Boolean).map(fromResponse))
      }
      if (!signal.aborted) {
        setItems(results)
        setLoading(false)
      }
    }
    load().catch(error => {
      if (!signal.aborted) { setError(error.message); setLoading(false) }
    })
    return () => controller.abort()
  }, [user, mine, attempt])

  const visible = items.filter(item => matches(item, filters))
  return <RoommateLayout user={user} onLogout={onLogout}>
    {mine ? <div className="home-container rm-mine"><h1>إعلاناتي</h1><a href="/roommates">العودة لإعلانات الشركاء</a></div> :
      <RoommateHero user={user} type={filters.type || seeking} changeType={type => setFilters({ ...filters, type })} />}
    <section className="home-container rm-results">
      {mine && !user ? <a href="/login">سجّل دخولك لعرض إعلاناتك</a> : <>
        <Filters options={options} filters={filters} setFilters={setFilters} />
        <h2 role="status">{loading ? 'عم نجيبلك الإعلانات…' : error ? '' : 'لقينا ' + visible.length + ' إعلان'}</h2>
        <SkeletonHandoff loading={loading} skeleton={<LoadingCards />}>
          {error ? <div className="rm-panel">
            <p role="alert">{error}</p>
            <button className="home-button secondary" onClick={() => setAttempt(attempt + 1)}>حاول مرة ثانية</button>
          </div> : visible.length ? <div className="rm-grid">
            {visible.map(item => <RoommateCard key={item.sharedHousingId} item={item} options={options} user={user} />)}
          </div> : <div className="rm-panel rm-empty">
            <span><UiIcon icon={search} /></span>
            <strong>ما لقينا إعلانات بهاي الفلاتر. جرّب توسّع البحث أو انشر إعلانك إنت.</strong>
            <PublishLink user={user} type={filters.type || seeking} />
          </div>}
        </SkeletonHandoff>
      </>}
    </section>
  </RoommateLayout>
}
