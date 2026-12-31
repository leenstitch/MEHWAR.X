import { useEffect, useRef, useState } from 'react'
import { getRoommate, hideRoommate } from './api.js'
import { fromResponse, getRoommateOptions, habits, isStudent, offering, optionName, partnerCount, years } from './roommateData.js'
import { HabitIcon, Occupancy, Price, Profile, RoommateLayout, Tip, WhatsApp } from './RoommateUI.jsx'
import { UiIcon } from './SiteIdentity.jsx'
import pin from './assets/ui-pin.svg'
import clock from './assets/ui-clock.svg'
import student from './assets/housing-icons/light/icon-campus.svg'
import book from './assets/icon-bookstore.svg'
import calendar from './assets/ui-calendar.svg'
import users from './assets/ui-users.svg'
import bed from './assets/ui-bed.svg'
import bills from './assets/ui-bills.svg'
import edit from './assets/ui-edit.svg'
import hide from './assets/ui-eye-off.svg'
import restore from './assets/ui-restore.svg'
import idCard from './assets/ui-id-card.svg'

function Visibility({ item, onChange }) {
  const dialog = useRef(null)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const hidden = item.status === 2
  async function confirm() {
    setBusy(true)
    try {
      await hideRoommate(item.sharedHousingId, !hidden)
      dialog.current.close()
      onChange(hidden ? 1 : 2)
    } catch (error) {
      setError(error.message)
    } finally {
      setBusy(false)
    }
  }
  return <div className="rm-manage">
    <strong className="rm-tag">{item.isHiddenByAdmin ? 'مخفي من الإدارة' : hidden ? 'مخفي من صاحب الإعلان' : 'ظاهر للطلاب'}</strong>
    <div className="rm-actions">
      <a className="home-button secondary" href={'/roommates/new?edit=' + item.sharedHousingId}><UiIcon icon={edit} />تعديل الإعلان</a>
      {!item.isHiddenByAdmin && <button className="home-button secondary" onClick={() => {
        setError('')
        dialog.current.showModal()
      }}><UiIcon icon={hidden ? restore : hide} />{hidden ? 'إظهار الإعلان' : 'إخفاء الإعلان'}</button>}
    </div>
    <dialog ref={dialog} className="rm-panel rm-confirm" aria-labelledby="visibility-title"
      onCancel={event => { if (busy) event.preventDefault() }}>
      <h2 id="visibility-title">{hidden ? 'بدك ترجع الإعلان؟' : 'بدك تخفّي الإعلان؟'}</h2>
      <p>{hidden ? 'رح يرجع ظاهر للطلاب.' : 'الطلاب ما رح يشوفوه بعد الإخفاء.'}</p>
      {error && <p role="alert">{error}</p>}
      <div className="rm-actions">
        <button className={'home-button ' + (hidden ? 'primary' : 'secondary')} disabled={busy} onClick={confirm}>
          {busy ? 'جاري الحفظ…' : hidden ? 'أيوه، رجّعه' : 'أيوه، اخفيه'}
        </button>
        <button className="home-button secondary" disabled={busy} onClick={() => dialog.current.close()}>{hidden ? 'لا' : 'خليه'}</button>
      </div>
    </dialog>
  </div>
}

function HousingInfo({ item, date }) {
  return <section className="rm-panel">
    <h2>السكن</h2>
    {item.capacity && <div className="rm-capacity">
      <Occupancy item={item} />
      <strong>سعة {item.room === 'شقة' ? 'الشقة' : 'الغرفة'}: {item.capacity}</strong>
      <strong>ساكنين حالياً: {item.residents}</strong>
      <strong>مطلوب {partnerCount(item.roommatesNeeded)}</strong>
      {item.residents < item.capacity && <small>الأماكن الشاغرة بالسكن: {item.capacity - item.residents} من أصل {item.capacity}.</small>}
    </div>}
    <div className="rm-two rm-facts">
      <div><small><UiIcon icon={pin} /> المنطقة</small>{item.address}</div>
      {item.room && <div><small><UiIcon icon={bed} /> المساحة والغرفة</small>{item.area} م² · {item.room} مشتركة</div>}
      <div><small><UiIcon icon={users} /> الأماكن المتاحة</small>{partnerCount(item.roommatesNeeded)} متاح</div>
      {date && <div><small><UiIcon icon={calendar} /> تاريخ البدء</small>{date}</div>}
    </div>
    {item.bills.length > 0 && <div className="rm-habit-tags"><strong><UiIcon icon={bills} /> الأسعار تشمل</strong>
      {item.bills.map(name => <span key={name}>{name}</span>)}
    </div>}
  </section>
}

function Details({ item, options, user, setItem }) {
  const date = item.date && new Date(item.date).toLocaleDateString('ar-PS', { dateStyle: 'long' })
  const description = [
    [student, optionName(options.universities, item.universityId)], [book, item.major],
    [clock, item.studyYear && 'سنة ' + years[item.studyYear - 1]], [pin, optionName(options.cities, item.cityId)],
  ]
  return <>
    <header className="rm-hero">
      <div className="home-container rm-detail-header">
        <Profile item={item} details />
        <div className="rm-chips">
          {description.map(([icon, value]) => value && <span key={icon}><UiIcon icon={icon} />{value}</span>)}
        </div>
      </div>
    </header>
    <div className="home-container rm-columns">
      <div className="rm-stack">
        <section className="rm-panel"><h2><UiIcon icon={idCard} /> نبذة {item.genderType === 2 ? 'عنها' : 'عنه'}</h2><p>{item.bio}</p></section>
        <section className="rm-panel">
          <h2>أسلوب الحياة</h2>
          <div className="rm-habits">
            {habits.map(([name], index) => item.lifestyle[index] && <div key={name}>
              <small>{name}</small><strong><HabitIcon value={item.lifestyle[index]} />{item.lifestyle[index]}</strong>
            </div>)}
            {item.splitBills && <div>تقاسم فواتير</div>}
          </div>
          {item.notes && <p>{item.notes}</p>}
        </section>
        {item.type === offering && <HousingInfo item={item} date={date} />}
        <Tip title="نصيحة قبل ما تتواصل">اسأله عن دراسته وجدوله، وشوفوا السكن مع بعض قبل ما تدفعوا.</Tip>
      </div>
      <aside className="rm-panel rm-contact">
        {item.isMine && isStudent(user) && <Visibility item={item} onChange={status => setItem({ ...item, status })} />}
        {!item.isMine && item.isHiddenByAdmin && <strong>مخفي من الإدارة</strong>}
        {!item.isMine && !item.isHiddenByAdmin && item.status === 2 && <strong>مخفي من صاحب الإعلان</strong>}
        <Price item={item} />
        {date && <div className="rm-line"><small>تاريخ البدء</small><strong>{date}</strong></div>}
        <div className="rm-line"><small>الأماكن المتاحة</small><strong>{item.type === offering ? partnerCount(item.roommatesNeeded) : 'ببحث عن مكان واحد'}</strong></div>
        <WhatsApp item={item} user={user} />
      </aside>
    </div>
  </>
}

export default function RoommateDetails({ user, onLogout }) {
  const id = new URLSearchParams(window.location.search).get('listing')
  const [item, setItem] = useState(null)
  const [options, setOptions] = useState(null)
  const [error, setError] = useState('')
  useEffect(() => {
    if (!id) return
    const controller = new AbortController()
    const { signal } = controller
    setError('')
    Promise.all([getRoommate(id, signal), getRoommateOptions(signal)]).then(([data, choices]) => {
      if (!signal.aborted) { setItem(fromResponse(data)); setOptions(choices) }
    }).catch(error => { if (!signal.aborted) setError(error.message) })
    return () => controller.abort()
  }, [id, user])
  return <RoommateLayout user={user} onLogout={onLogout}>
    {item ? <Details item={item} options={options} user={user} setItem={setItem} /> :
      <div className="home-container rm-results">
        <p role="status">{!id ? 'الإعلان غير موجود' : error || 'عم نجيبلك الإعلان…'}</p>
        <a href="/roommates">العودة لإعلانات الشركاء</a>
      </div>}
  </RoommateLayout>
}
