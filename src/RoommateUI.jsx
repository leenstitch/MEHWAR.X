import { HomeHeader } from './HomePage.jsx'
import { FieldError, useFieldError } from './ValidatedForm.jsx'
import { HousingFooter } from './HousingPage.jsx'
import { UiIcon, useTheme } from './SiteIdentity.jsx'
import { housingWhatsAppNumber } from './api.js'
import { exceedsCapacity, habits, offering, optionName, partnerCount, priceText, years } from './roommateData.js'
import search from './assets/ui-search.svg'
import home from './assets/icon-shared-housing.svg'
import lightbulb from './assets/ui-lightbulb.svg'
import person from './assets/ui-user.svg'
import moon from './assets/ui-moon.svg'
import sun from './assets/ui-sun.svg'
import check from './assets/ui-check-circle.svg'
import tick from './assets/ui-check.svg'
import users from './assets/ui-users.svg'
import phone from './assets/ui-phone.svg'
import info from './assets/ui-info.svg'
import alert from './assets/ui-alert.svg'
import bookstore from './assets/icon-bookstore.svg'
import groceries from './assets/icon-essentials.svg'
import cafe from './assets/icon-cafe.svg'
import stove from './assets/housing-icons/light/icon-gas-stove.svg'
import desk from './assets/housing-icons/light/icon-desk.svg'
import quiet from './assets/ui-lock.svg'
import './roommates.css'

export function RoommateLayout({ user, onLogout, children }) {
  const { theme, changeTheme } = useTheme()
  return <div className="home-page roommates" data-theme={theme}>
    <HomeHeader activePage="roommates" theme={theme} changeTheme={changeTheme} user={user} onLogout={onLogout} />
    <main>{children}</main>
    <HousingFooter />
  </div>
}

export function Tip({ title = 'نصيحة سريعة', children }) {
  return <aside className="rm-panel rm-tip">
    <span><UiIcon icon={lightbulb} /></span>
    <div><strong>{title}</strong><p>{children}</p></div>
  </aside>
}

export function Profile({ item, details }) {
  return <div className="rm-profile">
    <span className="rm-avatar">{item.name?.[0] || <UiIcon icon={person} />}</span>
    <div>
      <div className="rm-line">
        <strong>{item.name}</strong>
        {item.genderType && <small className="rm-tag">{item.genderType === 2 ? 'طالبات' : 'طلاب'}</small>}
        {details && <TypeBadge type={item.type} />}
        {details && item.isMine && <small className="rm-tag">إعلاني</small>}
      </div>
      {!details && item.address && <span>{item.address}</span>}
    </div>
  </div>
}

function TypeBadge({ type }) {
  return <strong className="rm-type" data-offering={type === offering}>
    {type === offering ? <img src={home} width="15" height="15" alt="" /> : <UiIcon icon={search} />}{type}
  </strong>
}

export function Price({ item }) {
  return <div className="rm-price">
    <small>{item.type === offering ? 'حصة الشريك' : 'ميزانيتي'}</small>
    {item.monthlyPrice > 0 && <strong><bdi>{priceText(item)} ₪</bdi> / بالشهر</strong>}
  </div>
}

export function WhatsApp({ item, user }) {
  const phone = housingWhatsAppNumber(item.phone)
  const text = encodeURIComponent('مرحباً، شفت إعلانك عن شريك السكن على محوَر وبدي أسأل عنه.')
  if (!user) return <a className="home-button whatsapp" href="/login">احكي عبر واتساب</a>
  if (!phone) return <button className="home-button whatsapp" disabled>احكي عبر واتساب</button>
  return <a className="home-button whatsapp" href={'https://wa.me/' + phone + '?text=' + text} target="_blank" rel="noreferrer">احكي عبر واتساب</a>
}

const habitIcons = {
  'بنام بدري': sun, 'بسهر': moon, 'غير مدخّن': check, 'مدخّن': alert,
  'هادي': quiet, 'اجتماعي': users, 'مرتب': desk, 'عادي': person,
  'هدوء للدراسة': lightbulb, 'بدرس بالمكتبة': bookstore,
  'بطبخ': stove, 'بطلب أكل': groceries, 'بدون ضيوف': person, 'ضيوف أحياناً': cafe,
}

export function HabitIcon({ value }) {
  const icon = habitIcons[value]
  if (!icon) return null
  if ([bookstore, groceries, cafe, stove, desk].includes(icon)) {
    return <img src={icon} alt="" width="24" height="24" />
  }
  return <UiIcon icon={icon} />
}

export function Occupancy({ item }) {
  return <div className="rm-occupancy" data-error={exceedsCapacity(item)} aria-hidden="true">
    {Array.from({ length: item.residents || 0 }, (_, index) => <span key={index}><UiIcon icon={person} /></span>)}
    {Array.from({ length: item.roommatesNeeded || 0 }, (_, index) => <span key={'free' + index} className="rm-free" />)}
  </div>
}

export function RoommateCard({ item, options, user, preview = false }) {
  const hidden = item.status === 2 || item.isHiddenByAdmin
  const lifestyle = (item.lifestyle ?? []).filter(Boolean)
  const university = optionName(options.universities, item.universityId)
  return <article className="rm-panel rm-card" data-hidden={hidden} data-tilt={!preview || undefined}>
    <div className="rm-line">
      <Profile item={item} />
      {item.isMine && !preview && <small className="rm-tag">{item.isHiddenByAdmin ? 'تم إخفاؤه من قبل الإدارة' : hidden ? 'مخفي من صاحب الإعلان' : 'إعلاني'}</small>}
    </div>
    <div className="rm-line">
      <TypeBadge type={item.type} />
      {item.type === offering && !preview && <small className="rm-needed">مطلوب {partnerCount(item.roommatesNeeded)}</small>}
    </div>
    <p>{[university, item.major, item.studyYear && 'سنة ' + years[item.studyYear - 1]].filter(Boolean).join(' · ')}</p>
    <Price item={item} />
    {preview && item.type === offering && <div className="rm-preview-occupancy">
      <Occupancy item={item} />
      <small>سعة {item.capacity} · مطلوب {partnerCount(item.roommatesNeeded)}</small>
    </div>}
    {lifestyle.length > 0 && <div className="rm-habit-tags">
      {lifestyle.slice(0, 2).map((value) => <span key={value}><HabitIcon value={value} />{value}</span>)}
      {lifestyle.length > 2 && <small className="rm-tag">+{lifestyle.length - 2}</small>}
    </div>}
    <div className="rm-actions">
      {preview ? <button className="home-button secondary" disabled><UiIcon icon={info} />التفاصيل</button> :
        <a className="home-button secondary" href={'/roommates/details?listing=' + item.sharedHousingId}>التفاصيل</a>}
      {preview ? <button className="home-button whatsapp" disabled><UiIcon icon={phone} />احكي عبر واتساب</button> : <WhatsApp item={item} user={user} />}
    </div>
  </article>
}

export function Lifestyle({ values, onChange }) {
  const sleep = useFieldError('sleep')
  const smoking = useFieldError('smoking')
  return <div className="rm-lifestyle">
    {habits.map(([title, ...choices], index) => <fieldset key={title}>
      <legend>{title}</legend>
      <div className="rm-two pill-glide" {...[sleep, smoking][index]}>
        {choices.map(value => <button type="button" key={value} aria-pressed={values[index] === value}
          onClick={() => onChange(index, values[index] === value ? '' : value)}>
          <span className="rm-habit-icon"><HabitIcon value={value} /></span>{value}
          {values[index] === value && <UiIcon className="rm-check" icon={tick} />}
        </button>)}
      </div>
      {index < 2 && <FieldError name={index === 0 ? 'sleep' : 'smoking'} />}
    </fieldset>)}
  </div>
}
