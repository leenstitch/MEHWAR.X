import { useEffect, useState } from 'react'
import { getHousingDetails, housingAvailability, housingWhatsAppNumber, includedHousingAmenities, setHousingVisibility, setRoomAvailability } from './api.js'
import { housingPreview } from './housingPreview.js'
import { isKitchenHousingEquipment } from './housingPublish.js'
import { HomeHeader, HousingPhone } from './HomePage.jsx'
import { housingPrice } from './housingPrice.js'
import { HousingFooter } from './HousingPage.jsx'
import { UiIcon, useTheme } from './SiteIdentity.jsx'
import heroPhoto from './assets/home/room-hero.jpg'
import housingIcon from './assets/housing.svg'
import whatsappIcon from './assets/icon-whatsapp.svg'
import heartIcon from './assets/ui-heart.svg'
import filledHeartIcon from './assets/ui-heart-filled.svg'
import sunIcon from './assets/ui-sun.svg'
import kitchenIcon from './assets/icon-restaurant.svg'
import tipIcon from './assets/ui-info.svg'
import './housing-details.css'

function DetailImage({ photo, alt, ...props }) {
  return <img src={photo || heroPhoto} alt={alt} {...props} onError={(event) => {
    const image = event.currentTarget
    if (image.getAttribute('src') !== heroPhoto) image.src = heroPhoto
  }} />
}

function DetailsGallery({ photos, onOpen }) {
  return (
    <div className="details-gallery" data-single={photos.length === 1}>
      <div className="details-main-photo">
        <button type="button" onClick={() => onOpen(0)} aria-label={photos[0][1]}>
          <DetailImage photo={photos[0][0]} alt="" />
          <span>{photos[0][1]}</span>
        </button>
        {photos.length > 1 && <button className="details-all-photos" type="button" onClick={() => onOpen(0)}>عرض كل الصور ({photos.length})</button>}
      </div>
      {photos.length > 1 && <div className="details-thumbnails">
        {photos.slice(1, 5).map(([photo, title], index) => (
          <button type="button" key={title} onClick={() => onOpen(index + 1)}>
            <DetailImage photo={photo} alt="" /><span>{title}</span>
          </button>
        ))}
      </div>}
    </div>
  )
}

function DetailSection({ title, icon, className = '', children }) {
  return (
    <section className={`detail-panel ${className}`}>
      <h2>{icon && <UiIcon icon={icon} />}{title}</h2>
      {children}
    </section>
  )
}

const housingIcons = import.meta.glob('./assets/housing-icons/*/*.svg', {
  eager: true, import: 'default', query: '?url',
})

const iconNames = {
  "ماء": 'water',
  "إنترنت": 'internet',
  "نظام تكييف": 'ac',
  "شاشة تلفاز": 'tv',
  "برندة": 'balcony',
  "كهرباء": 'electricity',
  "بويلر": 'boiler',
  "تدفئة": 'heater',
  "مقاعد جلوس": 'seating',
  "ثلاجة": 'fridge',
  "غسالة": 'washer',
  "فرن كهربائي": 'oven',
  "مايكروويف": 'microwave',
  "طباخ غاز": 'gas-stove',
  "توستر": 'toaster',
  "طاولة وسط": 'table',
  "سنة البناء": 'year-built',
  "المساحة الإجمالية": 'area',
  "رقم الطابق": 'floor',
  "عدد الغرف": 'bedrooms',
  "عدد الحمامات": 'bathrooms',
  "غرف المعيشة": 'living-room',
  "عدد طوابق العمارة": 'building-floors',
  "عدد الشقق بالعمارة": 'building-units',
  "مصعد": 'elevator',
  "موقف سيارات": 'parking',
  "خدمة أمن": 'security',
  "نافذة": 'window',
  "شرفة": 'balcony',
  "تكييف": 'ac',
  "حمام خاص": 'private-bath',
  "الأماكن المتاحة": 'bedrooms',
  "المدينة": 'location',
  "الجامعة": 'campus',
  "وقت المشي": 'walking-distance',
}

function HousingDesignIcon({ label }) {
  const name = iconNames[label]
  if (!name) return null

  return (
    <span className="housing-design-icon" aria-hidden="true">
      {['light', 'dark'].map((theme) => (
        <img key={theme} data-icon-theme={theme} src={housingIcons[`./assets/housing-icons/${theme}/icon-${name}.svg`]} alt="" />
      ))}
    </span>
  )
}

function EquipmentPanel({ title, icon, items }) {
  const split = Math.ceil(items.length / 2)
  return (
    <DetailSection title={title} icon={icon} className="detail-equipment">
      <div className="detail-equipment-columns">
        {[items.slice(0, split), items.slice(split)].map((column, index) => (
          <ul key={index}>
            {column.map((item) => <li key={item}><HousingDesignIcon label={item} />{item}</li>)}
          </ul>
        ))}
      </div>
    </DetailSection>
  )
}

function FactGrid({ facts }) {
  return (
    <dl className="detail-facts">
      {facts.map(([label, value]) => <div key={label}><dt>{label}</dt><dd>{value}<HousingDesignIcon label={label} /></dd></div>)}
    </dl>
  )
}

function Tags({ tags }) {
  return <ul className="detail-tags">{tags.map((tag) => <li key={tag}>{tag}</li>)}</ul>
}

function ContactPanel({ item, user, onContact }) {
  return (
    <aside className="detail-panel detail-contact" aria-label="السعر والتواصل">
      <div className="detail-price-row">
        <div><strong><bdi>{housingPrice(item)}</bdi></strong> <small>/ بالشهر</small></div>
        {item.genderType === 1 && <span className="detail-chip detail-chip-blue">طلاب</span>}
        {item.genderType === 2 && <span className="detail-chip detail-chip-blue">طالبات</span>}
      </div>
      <p className={item.availableSpots > 0 ? 'detail-available' : 'detail-full'}>● {housingAvailability(item)}</p>
      {!!item.amenities?.length && <div className="detail-contact-block"><small>الأسعار تشمل</small><Tags tags={item.amenities} /></div>}
      <div className="detail-owner"><img src={housingIcon} alt="" /><div><strong>{item.ownerName || 'صاحب السكن'}</strong>{item.ownerName && <small>صاحب السكن</small>}</div></div>
      <HousingPhone phone={item.contactPhone} user={user} />
      {item.contactPhone && <button className="home-button whatsapp" type="button" onClick={onContact}><img className="contact-icon" src={whatsappIcon} alt="" /> احكي عبر واتساب</button>}
    </aside>
  )
}

function RoomAvailability({ housingId, roomId, spots, capacity, full, onSaved }) {
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  async function save(value, reserved) {
    setBusy(true)
    setError('')
    try {
      onSaved(await setRoomAvailability(housingId, roomId, value, reserved))
    } catch (error) {
      setError(error.message)
    } finally {
      setBusy(false)
    }
  }
  return <div className="owner-detail-actions">
    <button className="home-button secondary" type="button" disabled={busy || spots <= 0} aria-label="تقليل الأماكن المتاحة" onClick={() => save(spots - 1, false)}>−</button>
    <button className="home-button secondary" type="button" disabled={busy || spots >= capacity} aria-label="زيادة الأماكن المتاحة" onClick={() => save(spots + 1, false)}>+</button>
    <label><input type="checkbox" checked={full} disabled={busy} onChange={(event) => save(0, event.target.checked)} /> محجوزة كاملة</label>
    {error && <p className="login-error" role="alert">{error}</p>}
  </div>
}

function RoomDetails({ rooms, housingId, onRoomSaved }) {
  return (
    <section>
      <header className="detail-section-line"><h2>تفاصيل الغرف</h2><small>{rooms.length} غرف موجودة في السكن</small></header>
      <div className="detail-two-cols">
        {rooms.map(({ roomId, spots, capacity, closets, name, furniture, features, full, monthlyPrice }, index) => (
          <article className="detail-panel detail-room" data-full={spots === 0} key={roomId ?? index}>
            <header className="detail-section-line">
              <strong>{name || `غرفة ${index + 1}`}</strong>
              <span className="detail-room-capacity">
                <span className="detail-room-dots" aria-hidden="true">
                  {Array.from({ length: capacity }, (_, place) => <i key={place} data-available={place < spots} />)}
                </span>
                <small>{full ? 'محجوزة كاملة' : `متاح ${spots} من ${capacity}`}</small>
              </span>
            </header>
            <p className="detail-room-price">سعر الطالب الواحد <strong><bdi>{monthlyPrice} ₪</bdi> / بالشهر</strong></p>
            {housingId && roomId && <RoomAvailability housingId={housingId} roomId={roomId} spots={spots} capacity={capacity} full={full} onSaved={onRoomSaved} />}
            <p>الأثاث</p><Tags tags={furniture ?? ['سرير 1', `خزانة ملابس ${closets}`, 'مكتب دراسة 1', 'كرسي مكتب 1', 'علاقة ملابس 1']} />
            <div className="detail-room-amenities">
              <p>المرافق</p>
              <ul>
                {(features ?? ['نافذة', 'شرفة', 'تكييف', 'تدفئة', 'حمام خاص']).map((name) => (
                  <li key={name}><HousingDesignIcon label={name} />{name}</li>
                ))}
              </ul>
            </div>
          </article>
        ))}
      </div>
    </section>
  )
}

function HousingInformation({ item, onRoomSaved }) {
  const facts = item.facts || [
    ['الأماكن المتاحة', item.availableSpots],
    ['المدينة', item.cityName],
    ['الجامعة', item.universityName],
    ['وقت المشي', item.walkingMinutesToUniversity == null ? null : `${item.walkingMinutesToUniversity} دقيقة`],
  ].filter(([, value]) => value != null && value !== '')

  return (
    <div className="detail-information">
      <section><h2>تفاصيل السكن</h2><FactGrid facts={facts} /></section>
      {item.building && <DetailSection title="معلومات العمارة"><FactGrid facts={item.building} /></DetailSection>}
      {item.buildingFeatures && <DetailSection title="تجهيزات العمارة"><ul className="detail-tags detail-building-features">{item.buildingFeatures.map((name) => <li key={name}><HousingDesignIcon label={name} />{name}</li>)}</ul></DetailSection>}
      {item.rooms && <RoomDetails rooms={item.rooms} housingId={item.isOwner ? item.housingId : null} onRoomSaved={onRoomSaved} />}
      <div className="detail-two-cols">
        {item.generalFeatures && <EquipmentPanel title="تجهيزات عامة" icon={sunIcon} items={item.generalFeatures} />}
        {item.kitchenFeatures && <EquipmentPanel title="تجهيزات المطبخ" icon={kitchenIcon} items={item.kitchenFeatures} />}
      </div>
      {item.houseRules && <DetailSection title="ملاحظات وشروط السكن" icon={housingIcon} className="detail-rules"><p>{item.houseRules}</p></DetailSection>}
      <DetailSection title="نصيحة قبل ما تتواصل" icon={tipIcon} className="detail-tip-panel">
        <ul className="detail-tip"><li>اسأل عن الفواتير شو بتشمل.</li><li>شوف السكن بنفسك قبل ما تدفع.</li><li>لا تحوّل عربون قبل المعاينة.</li></ul>
      </DetailSection>
      {item.nearby && <DetailSection title="الخدمات القريبة من السكن">
        <ul className="detail-nearby">
          {item.nearby.map(([name, minutes]) => <li key={name}>{name}<span>{minutes} دقائق مشي</span></li>)}
        </ul>
      </DetailSection>}
    </div>
  )
}

function DetailsDialog({ dialog, item, photos, saved, onClose, onPhoto, onSave }) {
  const number = housingWhatsAppNumber(item.contactPhone)
  const contactUrl = `https://wa.me/${number}?text=${encodeURIComponent(`مرحباً، شفت إعلان ${item.title} على محوَر وبدي أسأل عنه.`)}`
  const isGallery = dialog.type === 'gallery'
  const title = isGallery ? 'صور السكن' : dialog.type === 'save'
    ? (saved ? 'تشيل السكن من المفضلة؟' : 'بدك تحفظ السكن؟')
    : 'بدك تحكي مع صاحب السكن؟'

  return (
    <dialog className={`details-dialog ${isGallery ? 'gallery-dialog' : ''}`} aria-labelledby="details-dialog-title" ref={(element) => {
      if (element && !element.open) element.showModal()
    }} onClose={onClose} onClick={(event) => {
      if (isGallery && !event.target.closest('img, button')) event.currentTarget.close()
    }}>
      <header className="detail-section-line"><h2 id="details-dialog-title">{title}</h2>
        <form method="dialog"><button type="submit" className="home-button secondary">إغلاق</button></form>
      </header>
      {isGallery ? (
        <>
          <DetailImage photo={photos[dialog.index][0]} alt={photos[dialog.index][1]} />
          <div className="detail-section-line">
            <button type="button" className="home-button secondary" onClick={() => onPhoto((dialog.index + photos.length - 1) % photos.length)} disabled={photos.length === 1}>السابق</button>
            <span dir="ltr">{dialog.index + 1} / {photos.length}</span>
            <button type="button" className="home-button secondary" onClick={() => onPhoto((dialog.index + 1) % photos.length)} disabled={photos.length === 1}>التالي</button>
          </div>
        </>
      ) : dialog.type === 'save' ? (
        <button type="button" className="home-button primary" onClick={onSave}>{saved ? 'إزالة من المفضلة' : 'حفظ السكن'}</button>
      ) : number ? (
        <a className="home-button whatsapp" href={contactUrl} target="_blank" rel="noreferrer" onClick={onClose}>كمّل إلى واتساب</a>
      ) : <p>رقم واتساب مش متاح لهاد الإعلان.</p>}
    </dialog>
  )
}

function HousingOwnerPanel({ item, onVisibilityChange }) {
  const [confirm, setConfirm] = useState(false)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const visible = item.status === 1
  const hiddenByAdmin = item.isHiddenByAdmin
  const action = visible ? 'إخفاء الإعلان' : 'إظهار الإعلان'

  async function updateVisibility() {
    setBusy(true)
    setError('')
    try {
      onVisibilityChange(await setHousingVisibility(item.housingId, !visible))
      setConfirm(false)
    } catch (error) {
      setError(error.message)
    } finally {
      setBusy(false)
    }
  }

  return <aside className="detail-panel owner-detail-panel" data-hidden={hiddenByAdmin || !visible}>
    <div>
      <strong>{hiddenByAdmin ? 'إعلانك مخفي من الإدارة' : visible ? 'إعلانك ظاهر للطلاب' : 'إنت مخفّي إعلانك'}</strong>
      <p>{hiddenByAdmin ? 'الإدارة بتقدر ترجع تظهر الإعلان.' : visible ? 'بتقدر تدير ظهور الإعلان من هون.' : 'الطلاب ما بشوفوا الإعلان لحد ما ترجّع تظهره.'}</p>
    </div>
    <div className="owner-detail-actions">
      {item.canEdit && <a className="home-button secondary" href={`/housing/new?edit=${item.housingId}`}>تعديل الإعلان</a>}
      {!hiddenByAdmin && <button className="home-button secondary" type="button" onClick={() => setConfirm(true)}>{action}</button>}
    </div>
    {confirm && !hiddenByAdmin && <dialog className="details-dialog visibility-dialog" aria-labelledby="visibility-title" aria-describedby="visibility-description"
      ref={(element) => { if (element && !element.open) element.showModal() }}
      onCancel={(event) => {
        event.preventDefault()
        if (!busy) { setConfirm(false); setError('') }
      }}>
      <h2 id="visibility-title">{visible ? 'بدك تخفّي الإعلان؟' : 'بدك ترجع الإعلان؟'}</h2>
      <p id="visibility-description">{visible ? 'الطلاب ما رح يشوفوه بعد الإخفاء.' : 'رح يرجع ظاهر للطلاب.'}</p>
      {error && <p className="login-error" role="alert">{error}</p>}
      <div className="visibility-dialog-actions">
        <button className={`home-button ${visible ? 'secondary' : 'primary'}`} type="button" disabled={busy} onClick={updateVisibility}>{busy ? 'جاري الحفظ…' : visible ? 'أيوه، اخفيه' : 'أيوه، رجّعه'}</button>
        <button className="home-button secondary" type="button" autoFocus disabled={busy} onClick={() => { setConfirm(false); setError('') }}>{visible ? 'خليه' : 'لا'}</button>
      </div>
    </dialog>}
  </aside>
}

function HousingDetailContent({ item, user, onVisibilityChange, onRoomSaved }) {
  const photos = item.photos || [[item.coverImageUrl, 'صورة السكن']]
  const favoriteKey = `mehwar-favorite:housing:${item.housingId}`
  const [saved, setSaved] = useState(() => localStorage.getItem(favoriteKey) === '1')
  const [dialog, setDialog] = useState(null)

  function toggleSave() {
    if (saved) localStorage.removeItem(favoriteKey)
    else localStorage.setItem(favoriteKey, '1')
    setSaved(!saved)
    setDialog(null)
  }

  return (
    <>
      <section className="details-intro" data-preview={item.isPreview === true}>
        <div className="home-container">
          <nav className="details-breadcrumb" aria-label="مسار الصفحة"><a href="/">الرئيسية</a><span>/</span><a href="/housing">السكنات</a><span>/</span><span>تفاصيل السكن</span></nav>
          <div className="details-heading">
            <div>
              <div className="details-title-chips">
                {item.isPreview && <span className="detail-chip">مثال افتراضي</span>}
                {item.walkingMinutesToUniversity != null && <span className="detail-chip detail-chip-amber">{item.walkingMinutesToUniversity} دقائق مشي للحرم</span>}
                {item.availableSpots > 0 && <span className="detail-chip detail-chip-blue">{housingAvailability(item)}</span>}
                {item.generalAddress && <span className="detail-chip">{item.generalAddress}</span>}
              </div>
              <h1>{item.title}</h1>
            </div>
            <div className="details-heading-actions">
              <button type="button" className="home-button secondary" aria-pressed={saved} onClick={() => setDialog({ type: 'save' })}><UiIcon icon={saved ? filledHeartIcon : heartIcon} /> {saved ? 'السكن محفوظ' : 'حفظ السكن'}</button>
              {item.isVerified && <div className="details-verification">
                <span className="detail-chip">موثّق ✓</span>
                {item.verifiedDate && <small>تم التوثيق بتاريخ {item.verifiedDate}</small>}
              </div>}
            </div>
          </div>
          {item.isOwner && <HousingOwnerPanel item={item} onVisibilityChange={onVisibilityChange} />}
          <DetailsGallery photos={photos} onOpen={(index) => setDialog({ type: 'gallery', index })} />
        </div>
      </section>
      <div className="home-container details-layout">
        <HousingInformation item={item} onRoomSaved={onRoomSaved} />
        <ContactPanel item={item} user={user} onContact={() => setDialog({ type: 'contact' })} />
      </div>
      {dialog && <DetailsDialog dialog={dialog} photos={photos} item={item} saved={saved} onClose={() => setDialog(null)} onPhoto={(index) => setDialog({ type: 'gallery', index })} onSave={toggleSave} />}
    </>
  )
}

function housingDetailsView(item) {
  const building = item.building ?? {}
  const equipment = item.amenities.map(({ name }) => name)
  const photos = item.images.filter(({ imageUrl }) => imageUrl)
    .sort((a, b) => Number(b.isCover) - Number(a.isCover) || a.displayOrder - b.displayOrder)
    .map(({ imageUrl }, index) => [imageUrl, `صورة السكن ${index + 1}`])
  return {
    ...item,
    availableSpots: item.totalAvailableSpots,
    photos: photos.length ? photos : [[heroPhoto, 'صورة بديلة للسكن']],
    amenities: includedHousingAmenities(item),
    houseRules: item.notes,
    generalFeatures: equipment.filter((name) => !isKitchenHousingEquipment(name)),
    kitchenFeatures: equipment.filter(isKitchenHousingEquipment),
    building: item.building ? [
      ['سنة البناء', building.yearBuilt], ['المساحة الإجمالية', building.areaSqm],
      ['رقم الطابق', building.unitFloorNumber], ['عدد طوابق العمارة', building.buildingFloorsCount],
      ['عدد الشقق بالعمارة', building.buildingApartmentsCount], ['عدد الحمامات', building.bathroomsCount],
      ['غرف المعيشة', building.livingRoomsCount],
    ].filter(([, value]) => value != null) : null,
    buildingFeatures: item.building ? [
      [building.hasElevator, 'مصعد'], [building.hasParking, 'موقف سيارات'], [building.hasSecurity, 'خدمة أمن'],
    ].filter(([enabled]) => enabled).map(([, name]) => name) : null,
    rooms: item.rooms.map((room) => ({
      roomId: room.roomId, full: room.isReservedAsWhole,
      name: room.roomName, monthlyPrice: room.monthlyPrice,
      spots: room.isReservedAsWhole ? 0 : room.availableSpots ?? 0,
      capacity: room.capacity ?? 0,
      furniture: [
        [room.bedsCount, 'سرير'], [room.wardrobesCount, 'خزانة ملابس'], [room.desksCount, 'مكتب دراسة'],
        [room.deskChairsCount, 'كرسي مكتب'], [room.clothesRacksCount, 'علاقة ملابس'],
        [room.nightstandsCount, 'كومادينة'],
      ].filter(([count]) => count > 0).map(([count, name]) => `${name} ${count}`),
      features: [
        [room.hasWindow, 'نافذة'], [room.hasBalcony, 'شرفة'], [room.hasAC, 'تكييف'],
        [room.hasHeating, 'تدفئة'], [room.hasPrivateBathroom, 'حمام خاص'],
      ].filter(([enabled]) => enabled).map(([, name]) => name),
    })),
  }
}

export default function HousingDetailsPage({ user, onLogout }) {
  const { theme, changeTheme } = useTheme()
  const listingId = new URLSearchParams(window.location.search).get('listing')
  const [item, setItem] = useState(null)
  const [error, setError] = useState('')
  const [attempt, setAttempt] = useState(0)

  useEffect(() => {
    if (!listingId) return
    setItem(null)
    setError('')
    const controller = new AbortController()
    getHousingDetails(listingId, controller.signal).then((item) => {
      if (!controller.signal.aborted) setItem(housingDetailsView(item))
    }).catch((error) => {
      if (!controller.signal.aborted) setError(error.status === 404 ? 'ما لقينا هاد السكن ضمن السكنات المتاحة.' : error.message)
    })
    return () => controller.abort()
  }, [listingId, attempt, user])

  const listing = listingId ? item : housingPreview
  return (
    <div className="home-page" data-theme={theme}>
      <HomeHeader activePage="housing" publishHousing theme={theme} changeTheme={changeTheme} user={user} onLogout={onLogout} />
      <main>
        {listing ? <HousingDetailContent key={listing.housingId} item={listing} user={user} onVisibilityChange={(status) => setItem((current) => ({ ...current, ...status }))} onRoomSaved={(saved) => setItem((current) => {
          const rooms = current.rooms.map((room) => room.roomId === saved.roomId ? {
            ...room, full: saved.isReservedAsWhole, spots: saved.isReservedAsWhole ? 0 : saved.availableSpots,
          } : room)
          return { ...current, rooms, availableSpots: rooms.reduce((total, room) => total + room.spots, 0) }
        })} /> : (
          <div className="home-container py-10">
            {error ? <div className="detail-panel"><p role="alert">{error}</p><button type="button" className="home-button primary" onClick={() => { setError(''); setAttempt(attempt + 1) }}>حاول مرة تانية</button> <a href="/housing">الرجوع للسكنات</a></div>
              : <p role="status">عم نجيبلك تفاصيل السكن…</p>}
          </div>
        )}
      </main>
      <HousingFooter />
    </div>
  )
}
