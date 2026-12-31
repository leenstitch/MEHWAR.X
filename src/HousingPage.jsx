import { useEffect, useState } from 'react'
import ValidatedForm, { FieldError, useFieldError } from './ValidatedForm.jsx'
import { getHousingCatalog, getMyHousing, setHousingVisibility } from './api.js'
import { housingPreview } from './housingPreview.js'
import SkeletonHandoff, { ListingSkeleton } from './SkeletonHandoff.jsx'
import { universities, universityName } from './universities.js'
import { HomeHeader, ListingCard, housingCard } from './HomePage.jsx'
import { Brand, useTheme } from './SiteIdentity.jsx'
import housingIcon from './assets/housing.svg'
import campusIcon from './assets/campus.svg'
import './housing.css'

const initialFilters = {
  university: '', maxPrice: 1200, walk: '', types: [], genders: [], amenities: [], verified: false,
}
const housingTypes = ['استوديو', 'غرفة', 'شقة مشتركة']
const amenities = ['فواتير', 'إنترنت', 'مي']
const genders = [[1, 'طلاب'], [2, 'طالبات']]

const ownerExample = {
  housingId: 'owner-preview',
  title: 'استوديو رفيديا الطلابي',
  monthlyPrice: 450,
  generalAddress: 'رفيديا، نابلس',
  cityName: 'نابلس',
  universityName: 'جامعة النجاح الوطنية',
  genderType: 1,
  isVerified: false,
  coverImageUrl: null,
  availableSpots: 2,
  contactPhone: '',
  amenities: ['إنترنت', 'مي'],
  walkingMinutesToUniversity: 7,
  hidden: false,
}

const fieldClass = 'min-h-11 w-full rounded-lg border border-solid border-[var(--border)] bg-[var(--input)] px-3 text-[color:var(--text)] [font:inherit]'
const panelClass = 'rounded-2xl border border-solid border-[var(--border)] bg-[var(--surface)] p-5'

function FilterChecks({ title, field, choices, values, onChange }) {
  return (
    <fieldset className="catalog-filter-group">
      <legend>{title}</legend>
      <div className={field === 'types' ? 'grid gap-1' : 'flex flex-wrap gap-x-3 gap-y-1'}>
        {choices.map(([value, label]) => (
          <label key={value}>
            <input type="checkbox" checked={values.includes(value)} onChange={(event) => onChange(
              field, event.target.checked ? [...values, value] : values.filter((item) => item !== value),
            )} />
            {label}
          </label>
        ))}
      </div>
    </fieldset>
  )
}

function HousingFilters({ draft, setDraft, onApply, onReset }) {
  function change(name, value) {
    setDraft((current) => ({ ...current, [name]: value }))
  }

  return (
    <aside className="catalog-filters" aria-labelledby="housing-filter-title">
      <div className="catalog-filter-heading">
        <h2 id="housing-filter-title">تصفية</h2>
        <button className="catalog-clear" type="button" onClick={onReset}>مسح الكل</button>
      </div>
      <form onSubmit={(event) => { event.preventDefault(); onApply(draft) }}>
        <label className="catalog-filter-group">
          <strong>الجامعة</strong>
          <select name="university" className={fieldClass} value={draft.university} onChange={(event) => change('university', event.target.value)}>
            <option value="">جميع الجامعات</option>
            {universities.map(({ name }) => <option key={name}>{name}</option>)}
          </select>
        </label>
        <label className="catalog-filter-group">
          <span className="catalog-range-label"><strong>الميزانية الشهرية</strong><output>حتى {draft.maxPrice || '1500+'}</output></span>
          <input aria-label="الميزانية الشهرية" type="range" min="300" max="1500" step="50" value={draft.maxPrice || 1500} onChange={(event) => change('maxPrice', Number(event.target.value))} />
          <span className="catalog-range-label"><small>300</small><small>1500</small></span>
        </label>
        <label className="catalog-filter-group">
          <span className="catalog-range-label"><strong>وقت المشي</strong><output>حتى {draft.walk || 20} دقيقة</output></span>
          <input aria-label="وقت المشي" type="range" min="2" max="20" value={draft.walk || 20} onChange={(event) => change('walk', Number(event.target.value))} />
          <span className="catalog-range-label"><small>2 دقيقة</small><small>20 دقيقة</small></span>
        </label>
        <FilterChecks title="نوع السكن" field="types" choices={housingTypes.map((type) => [type, type])} values={draft.types} onChange={change} />
        <FilterChecks title="الساكنين" field="genders" choices={genders} values={draft.genders} onChange={change} />
        <FilterChecks title="الأسعار تشمل" field="amenities" choices={amenities.map((name) => [name, name])} values={draft.amenities} onChange={change} />
        <label className="catalog-filter-group catalog-filter-toggle">
          <strong>موثّق فقط</strong>
          <input type="checkbox" role="switch" checked={draft.verified} onChange={(event) => change('verified', event.target.checked)} />
        </label>
        <div className="catalog-filter-actions">
          <button type="submit" className="home-button primary">طبّق</button>
          <button type="button" className="catalog-clear" onClick={onReset}>مسح الكل</button>
        </div>
      </form>
    </aside>
  )
}

function matchesFilters(item, filters) {
  const listedType = item.housingTypeName || item.housingType || item.title
  return (!filters.university || universityName(item.universityName) === filters.university)
    && (!filters.genders.length || filters.genders.includes(item.genderType))
    && (!filters.maxPrice || item.monthlyPrice <= filters.maxPrice)
    && (!filters.walk || (item.walkingMinutesToUniversity != null && item.walkingMinutesToUniversity <= filters.walk))
    && (!filters.types.length || filters.types.some((type) => listedType.includes(type)))
    && filters.amenities.every((name) => item.amenities?.includes(name))
    && (!filters.verified || item.isVerified)
}

function HousingHero({ count }) {
  return (
    <section className="catalog-hero">
      <div className="home-container catalog-hero-inner">
        <div>
          <span className="catalog-location">نابلس · جنين · الضفة الغربية</span>
          <h1>السكنات الطلابية المتاحة</h1>
          <p>اختار مدارك، كل ما قرّبت من الحرم، وفّرت وقت وطريق.</p>
          <a href="#housing-results" className="catalog-count">لقينا {count} سكن</a>
        </div>
        <div className="catalog-orbit" aria-hidden="true">
          <span className="catalog-orbit-label orbit-15">15 دقيقة</span>
          <span className="catalog-orbit-label orbit-5">5 دقائق</span>
          <img src={campusIcon} alt="" />
          <span className="catalog-orbit-label orbit-10">10 دقائق</span>
        </div>
      </div>
    </section>
  )
}

export function HousingFooter() {
  return (
    <footer className="home-footer">
      <div className="home-container catalog-footer">
        <Brand />
        <span>نابلس · جنين · نحو شبكة طلابية متكاملة في الضفة الغربية والقدس</span>
        <span>© {new Date().getFullYear()} محوَر إكس</span>
      </div>
    </footer>
  )
}

function AppliedFilters({ filters, onRemove, onReset }) {
  const chips = [
    ['university', filters.university, ''],
    ['maxPrice', filters.maxPrice > 0 ? `حتى ${filters.maxPrice} ₪` : '', 0],
    ['walk', filters.walk ? `حتى ${filters.walk} دقيقة` : '', ''],
    ['verified', filters.verified ? 'موثّق فقط' : '', false],
    ...filters.types.map((type) => ['types', type, filters.types.filter((value) => value !== type)]),
    ...filters.genders.map((gender) => [
      'genders', genders.find(([value]) => value === gender)?.[1], filters.genders.filter((value) => value !== gender),
    ]),
    ...filters.amenities.map((name) => ['amenities', name, filters.amenities.filter((value) => value !== name)]),
  ].filter(([, label]) => label)

  if (!chips.length) return null
  return (
    <div className="catalog-applied">
      {chips.map(([field, label, cleared]) => (
        <button className="catalog-sort" key={`${field}:${label}`} type="button" aria-label={`إزالة فلتر ${label}`} onClick={() => onRemove(field, cleared)}>
          {label} <span aria-hidden="true">×</span>
        </button>
      ))}
      <button type="button" className="catalog-clear" onClick={onReset}>مسح الكل</button>
    </div>
  )
}

function EmptyHousing({ onReset }) {
  return (
    <div className="catalog-empty">
      <div className="catalog-empty-icon"><img src={housingIcon} alt="" /></div>
      <h2>ما لقينا سكنات بهاي الفلاتر. جرّب توسّع البحث شوي.</h2>
      <button type="button" className="home-button primary cursor-pointer" onClick={onReset}>امسح الفلاتر</button>
    </div>
  )
}

function OwnerTitle({ title }) {
  const validation = useFieldError('title')
  return <>
    <input className={fieldClass} name="title" aria-label="عنوان إعلانك" defaultValue={title} maxLength={120} required {...validation} />
    <FieldError name="title" />
  </>
}

function OwnerActions({ item, onSave }) {
  const [editing, setEditing] = useState(false)
  return (
    <div className="grid gap-2 border-t border-solid border-[var(--border)] pt-2">
      <strong>{item.hidden ? 'إعلانك · مخفي' : 'إعلانك'}</strong>
      {editing ? (
        <ValidatedForm className="grid gap-2" onSubmit={(event) => {
          event.preventDefault()
          const fields = new FormData(event.currentTarget)
          const title = fields.get('title').trim()
          onSave({ ...item, title })
          setEditing(false)
        }}>
          <OwnerTitle title={item.title} />
          <div className="flex flex-wrap gap-2">
            <button type="submit" className="home-button primary cursor-pointer">حفظ التعديل</button>
            <button type="button" className="home-button secondary cursor-pointer" onClick={() => setEditing(false)}>إلغاء</button>
          </div>
        </ValidatedForm>
      ) : (
        <div className="flex flex-wrap gap-2">
          <button type="button" className="home-button secondary cursor-pointer" onClick={() => setEditing(true)}>تعديل</button>
          <button type="button" className="home-button secondary cursor-pointer" onClick={() => onSave({ ...item, hidden: !item.hidden })}>
            {item.hidden ? 'إظهار الإعلان' : 'إخفاء الإعلان'}
          </button>
        </div>
      )}
    </div>
  )
}

export function HousingAccessNotice({ user, onLogout, checkingSession }) {
  const { theme, changeTheme } = useTheme()
  return (
    <div className="home-page" data-theme={theme}>
      <HomeHeader activePage="housing" theme={theme} changeTheme={changeTheme} user={user} onLogout={onLogout} />
      <main className="home-container py-8">
        <section className="catalog-empty">
          {checkingSession || !user ? (
            <p role="status">{checkingSession ? 'عم نتحقق من حسابك…' : 'عم نحوّلك لتسجيل الدخول…'}</p>
          ) : (
            <>
              <h2>إضافة وتعديل السكن متاحين لأصحاب السكن فقط</h2>
              <p>سجّل خروج من حسابك الحالي وادخل بحساب صاحب سكن عشان تكمّل.</p>
              <a className="home-button primary" href="/housing">رجوع للسكنات</a>
            </>
          )}
        </section>
      </main>
      <HousingFooter />
    </div>
  )
}

export default function HousingPage({ user, onLogout }) {
  const { theme, changeTheme } = useTheme()
  const query = new URLSearchParams(window.location.search)
  const ownerPreview = import.meta.env.DEV && query.get('view') === 'owner'
  const mine = query.get('view') === 'mine'
  const [loadingPreview, setLoadingPreview] = useState(import.meta.env.DEV && query.get('state') === 'loading')
  const [ownerListing, setOwnerListing] = useState(ownerExample)
  const [listings, setListings] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [attempt, setAttempt] = useState(0)
  const [filters, setFilters] = useState(() => mine ? { ...initialFilters, maxPrice: 0 } : initialFilters)
  const [draft, setDraft] = useState(filters)
  const [sort, setSort] = useState('newest')
  const [changingVisibility, setChangingVisibility] = useState(null)
  const [visibilityError, setVisibilityError] = useState('')

  useEffect(() => {
    setListings([])
    setLoading(true)
    setError('')
    if (mine && !user) return
    const controller = new AbortController()
    const loadListings = mine ? getMyHousing : getHousingCatalog
    loadListings(controller.signal).then((items) => {
      if (controller.signal.aborted) return
      setListings(items)
      setLoading(false)
    }).catch((error) => {
      if (controller.signal.aborted) return
      setError(error.message)
      setLoading(false)
    })
    return () => controller.abort()
  }, [attempt, mine, user])

  async function changeVisibility(item) {
    setChangingVisibility(item.housingId)
    setVisibilityError('')
    try {
      const result = await setHousingVisibility(item.housingId, item.status !== 1)
      setListings((current) => current.map((listing) => listing.housingId === item.housingId ? { ...listing, ...result } : listing))
    } catch (error) {
      setVisibilityError(error.message)
    } finally {
      setChangingVisibility(null)
    }
  }

  function resetFilters() {
    const cleared = { ...initialFilters, maxPrice: 0 }
    setDraft(cleared)
    setFilters(cleared)
  }

  const allListings = ownerPreview ? [ownerListing, housingPreview, ...listings] : listings
  const visible = allListings.filter((item) => matchesFilters(item, filters))
  if (sort === 'low') visible.sort((a, b) => a.monthlyPrice - b.monthlyPrice)
  if (sort === 'high') visible.sort((a, b) => (b.maxMonthlyPrice ?? b.monthlyPrice) - (a.maxMonthlyPrice ?? a.monthlyPrice))

  return (
    <div className="home-page" data-theme={theme}>
      <HomeHeader activePage="housing" publishHousing theme={theme} changeTheme={changeTheme} user={user} onLogout={onLogout} />
      <main>
        {mine ? <header className="home-container py-8"><h1>إعلاناتي</h1>{!user && <a href="/login">سجّل دخولك لعرض إعلاناتك</a>}</header> : <HousingHero count={allListings.length} />}
        {ownerPreview && <p role="status" className="home-container mt-4">معاينة صاحب السكن · التعديلات على الإعلان التجريبي فقط</p>}
        {(!mine || user) && <div id="housing-results" className="home-container catalog-layout">
          <HousingFilters draft={draft} setDraft={setDraft} onApply={setFilters} onReset={resetFilters} />
          <section className="min-w-0" aria-label="نتائج السكنات">
            <div className="catalog-toolbar">
              <span role="status">{loading || loadingPreview ? 'السكنات' : `عرض ${visible.length} سكنات مطابقة`}</span>
              <div>
                <label>ترتيب <select className="catalog-sort" value={sort} onChange={(event) => setSort(event.target.value)}>
                  <option value="newest">الأحدث</option><option value="low">الأقل سعراً</option><option value="high">الأعلى سعراً</option>
                </select></label>
                {import.meta.env.DEV && <button type="button" className="catalog-sort" aria-pressed={loadingPreview} onClick={() => setLoadingPreview(!loadingPreview)}>معاينة التحميل</button>}
              </div>
            </div>
            <AppliedFilters filters={filters} onReset={resetFilters} onRemove={(field, value) => {
              setFilters((current) => ({ ...current, [field]: value }))
              setDraft((current) => ({ ...current, [field]: value }))
            }} />
            {visibilityError && <p className="login-error" role="alert">{visibilityError}</p>}
            {(loading || loadingPreview) && <p className="catalog-loading-status" role="status">
              <span className="catalog-loading-spinner" aria-hidden="true" />عم نجيبلك السكنات…
            </p>}
            <SkeletonHandoff loading={loading || loadingPreview} skeleton={<ListingSkeleton count={3} grid="catalog-card-grid" />}>
              {error ? (
                <div className={panelClass}>
                  <p role="alert">{error}</p>
                  <button type="button" className="home-button secondary cursor-pointer" onClick={() => { setLoading(true); setError(''); setAttempt(attempt + 1) }}>حاول مرة تانية</button>
                </div>
              ) : visible.length ? (
                <div className="catalog-card-grid">
                  {visible.map((item) => (
                    <ListingCard key={item.housingId} item={housingCard(item)} user={user} isHousing detailsHref={item.isPreview || item.housingId === ownerExample.housingId ? '/housing/details' : `/housing/details?listing=${item.housingId}`}>
                      {item.housingId === ownerExample.housingId && <OwnerActions item={item} onSave={setOwnerListing} />}
                      {mine && item.isHiddenByAdmin && <strong>مخفي من الإدارة</strong>}
                      {mine && !item.isHiddenByAdmin && <button type="button" className="home-button secondary" disabled={changingVisibility !== null} onClick={() => changeVisibility(item)}>
                        {item.status === 1 ? 'إخفاء الإعلان' : 'إظهار الإعلان'}
                      </button>}
                    </ListingCard>
                  ))}
                </div>
              ) : (
                <EmptyHousing onReset={resetFilters} />
              )}
            </SkeletonHandoff>
          </section>
        </div>}
      </main>
      <HousingFooter />
    </div>
  )
}
