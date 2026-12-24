import { useEffect, useRef, useState } from 'react'
import { HomeHeader } from './HomePage.jsx'
import { HousingFooter } from './HousingPage.jsx'
import { UiIcon, useTheme } from './SiteIdentity.jsx'
import uploadIcon from './assets/ui-upload-image.svg'
import campusIcon from './assets/campus.svg'
import locationIcon from './assets/location.svg'
import roomIcon from './assets/icon-room.svg'
import sharedHousingIcon from './assets/icon-shared-housing.svg'
import checkIcon from './assets/ui-check.svg'
import lockIcon from './assets/ui-lock.svg'
import elevatorIcon from './assets/housing-icons/light/icon-elevator.svg'
import parkingIcon from './assets/housing-icons/light/icon-parking.svg'
import securityIcon from './assets/housing-icons/light/icon-security.svg'
import ownerIcon from './assets/icon-property-owner.svg'
import bulbIcon from './assets/ui-lightbulb.svg'
import heroPhoto from './assets/home/room-hero.jpg'
import { housingPreview } from './housingPreview.js'
import { deleteHousingImage, generalHousingEquipment, getHousingDraft, getHousingUniversity, housingTypes, housingUniversities, kitchenHousingEquipment, orderHousingImages, publishHousing, restoreHousingDraft, saveHousingStage, sortHousingImages, uploadHousingImages } from './housingPublish.js'
import { authenticatedRequest, getHousingDetails, getOptions, safeId } from './api.js'
import './add-housing.css'

const stages = ['الأساسيات', 'العمارة', 'الغرف', 'التجهيزات والشروط', 'الصور والتواصل']
const stageDescriptions = [
  'المعلومات الرئيسية التي يبحث عنها الطالب أولاً',
  'معلومات المبنى اللي فيه السكن',
  'ضيف كل غرفة وتفاصيلها',
  'حدّد التجهيزات الموجودة واكتب شروط السكن بوضوح',
  'ارفع صور السكن وحدّد رقم الواتساب للتواصل المباشر',
]
const shares = ['فواتير', 'إنترنت', 'مي', 'تدفئة']
const buildingFeatures = [
  { title: 'مصعد', icon: elevatorIcon },
  { title: 'موقف سيارات', icon: parkingIcon },
  { title: 'خدمة أمن', icon: securityIcon },
]
const roomFeatures = ['حمام خاص', 'نافذة', 'شرفة', 'تكييف', 'تدفئة']
const roomFeatureIcons = { 'حمام خاص': 'private-bath', 'نافذة': 'window', 'شرفة': 'balcony', 'تكييف': 'ac', 'تدفئة': 'heater' }
const furniture = ['سرير', 'خزانة ملابس', 'مكتب دراسة', 'كرسي مكتب', 'علاقة ملابس', 'كومادينة']
const roomFurnitureIcons = [
  'bed', 'wardrobe', 'desk', 'office-chair', 'hanger',
]
const equipmentIcons = {
  'ماء': 'water', 'إنترنت': 'internet', 'نظام تكييف': 'ac', 'شاشة تلفاز': 'tv',
  'برندة': 'balcony', 'كهرباء': 'electricity', 'بويلر': 'boiler', 'تدفئة': 'heater',
  'مقاعد جلوس': 'seating', 'ثلاجة': 'fridge', 'غسالة': 'washer',
  'فرن كهربائي': 'oven', 'مايكروويف': 'microwave', 'طباخ غاز': 'gas-stove',
  'توستر': 'toaster', 'طاولة وسط': 'table', 'سخان': 'heater',
  'طاولة': 'table', 'كراسي': 'seating',
}
Object.assign(equipmentIcons, { 'شرفة': 'balcony', 'ميكروويف': 'microwave', 'غاز طبخ': 'gas-stove', 'طاولة طعام': 'table' })
const quickRules = ['السعر ما بيشمل الكهرباء', 'ممنوع التدخين', 'الهدوء بعد 11 مساءً', 'التأمين مسترد عند التسليم']
const acceptedImages = ['image/jpeg', 'image/png', 'image/webp']
function normalizePhone(value = '') {
  return value.replace(/[٠-٩]/g, (digit) => String('٠١٢٣٤٥٦٧٨٩'.indexOf(digit)))
    .replace(/[۰-۹]/g, (digit) => String('۰۱۲۳۴۵۶۷۸۹'.indexOf(digit)))
    .replace(/^\s*(?:\+|00)97[02]/, '').replace(/\D/g, '').replace(/^0+/, '').slice(0, 9)
}
const newRoom = { capacity: 1, available: 1, full: false, furniture: {}, features: [] }
const emptyDraft = { fields: { walkingMinutes: 7 }, photos: [], rooms: [newRoom], step: 0 }
const progress = [15, 35, 55, 75, 90]

function draftStorage(mode, action) {
  return new Promise((resolve, reject) => {
    const opening = indexedDB.open('mehwar-housing-drafts', 1)
    opening.onupgradeneeded = () => opening.result.createObjectStore('drafts')
    opening.onerror = () => reject(opening.error)
    opening.onsuccess = () => {
      const db = opening.result
      const transaction = db.transaction('drafts', mode)
      const request = action(transaction.objectStore('drafts'))
      transaction.oncomplete = () => {
        db.close()
        resolve(request.result)
      }
      transaction.onabort = () => {
        db.close()
        reject(transaction.error)
      }
    }
  })
}

function FormSection({ step, photoCount, children }) {
  return (
    <section className="add-housing-panel" data-step={step + 1}>
      <header className="wizard-heading">
        <b>{step + 1}</b>
        <div><h2>{stages[step]}</h2><small>{stageDescriptions[step]}</small></div>
        {step === 4 ? <small className="wizard-photo-count" aria-live="polite"><bdi dir="ltr">{photoCount} / 12</bdi> صور</small> :
          step !== 3 && <small className="wizard-required-note">الحقول بعلامة <span className="add-required">*</span> مطلوبة</small>}
      </header>
      {children}
    </section>
  )
}

function Field({ label, name, value, onChange, multiline, hint, currency, ...props }) {
  const attributes = { name, value: value ?? '', onChange, ...props, 'aria-describedby': hint ? `${name}-hint` : undefined }

  return (
    <label className="add-housing-field">
      <span>{label}{props.required && <span className="add-required" aria-hidden="true"> *</span>}</span>
      {multiline ? <textarea rows={4} {...attributes} /> : currency ? (
        <span className="wizard-currency"><span aria-hidden="true">₪</span><input {...attributes} /></span>
      ) : <input {...attributes} />}
      {hint && <small id={`${name}-hint`}>{hint}</small>}
    </label>
  )
}

function Choices({ title, options, selected, onChange, multiple = false, tiles = false, required = false, variant, hint }) {
  return (
    <fieldset className="wizard-choices">
      <legend>{title}{required && <span className="add-required"> *</span>}</legend>
      <div className={tiles ? 'wizard-choice-tiles' : 'wizard-choice-row'} data-variant={variant}>
        {options.map((option) => {
          const value = typeof option === 'string' ? option : option.title
          const checked = multiple ? selected.includes(value) : selected === value
          return (
            <label key={value} data-selected={checked}>
              <input className="sr-only" type={multiple ? 'checkbox' : 'radio'} name={title} required={required} checked={checked} onChange={() => onChange(value)} />
              {option.icon && <img className="wizard-choice-icon" src={option.icon} alt="" />}
              {checked && (variant === 'tiles' || variant === 'gender' || variant === 'building') && <span className="wizard-choice-check"><UiIcon icon={checkIcon} /></span>}
              <strong>{value}</strong>
              {variant === 'building' ? <small>{checked ? 'متوفر' : 'غير متوفر'}</small> : option.description && <small>{option.description}</small>}
            </label>
          )
        })}
      </div>
      {hint && <small className="wizard-choice-hint">{hint}</small>}
    </fieldset>
  )
}

function HousingIcon({ name, theme = 'light' }) {
  const icon = new URL(`./assets/housing-icons/${theme}/icon-${name}.svg`, import.meta.url).href
  return <img className="wizard-housing-icon" src={icon} alt="" />
}

function Counter({ title, value, onChange, min = 0, max = 99, hint, required, icon }) {
  return (
    <div className="wizard-counter">
      <strong>{icon && <HousingIcon name={icon} />}{title}{required && <span className="add-required"> *</span>}</strong>
      <div>
        <button type="button" aria-label={`تقليل ${title}`} disabled={value <= min} onClick={() => onChange(value - 1)}>−</button>
        <output>{value}</output>
        <button type="button" aria-label={`زيادة ${title}`} disabled={value >= max} onClick={() => onChange(value + 1)}>+</button>
      </div>
      {hint && <small>{hint}</small>}
    </div>
  )
}

function Tip({ children }) {
  return <aside className="wizard-tip"><span className="wizard-tip-icon"><UiIcon icon={bulbIcon} /></span><div><strong>نصيحة</strong><small>{children}</small></div></aside>
}

function Basics({ field, fields, update, toggle, priceError }) {
  const minutes = fields.walkingMinutes ?? 7
  return <>
    {field('title', 'عنوان الإعلان', { required: true, maxLength: 120, placeholder: housingPreview.title, hint: 'اكتب عنوانًا واضحًا يذكر نوع السكن وقربه من الحرم.' })}
    <Tip>العنوان اللي فيه نوع السكن والقرب من الجامعة بجيب تواصل أكتر.</Tip>
    <div className="wizard-location-fields">
      <Choices title="المدينة" options={['نابلس', 'جنين']} selected={fields.city} onChange={(value) => update('city', value)} variant="segment" hint="اختار مدينة السكن." required />
      {field('address', 'المنطقة والشارع', { required: true, placeholder: 'رفيديا — قرب دوّار الحرم الجديد', hint: 'اذكر اسم الحي أو معلم قريب لتسهيل الوصول.' })}
    </div>
    <label className="add-housing-field">
      <span>أقرب جامعة <span className="add-required" aria-hidden="true">*</span></span>
      <select name="university" value={getHousingUniversity(fields.university)?.label ?? ''} onChange={(event) => update('university', event.target.value)} required>
        <option value="" disabled>اختار الجامعة</option>
        {housingUniversities.map(({ label }) => <option key={label} value={label}>{label}</option>)}
      </select>
      <small>تُستخدم لترتيب السكنات حسب القرب من الحرم.</small>
    </label>
    <div className="wizard-walk-field">
      <strong>وقت المشي بالدقائق <span className="add-required">*</span></strong>
      <div className="wizard-walk">
        <div className="wizard-orbit">
          <img src={campusIcon} alt="" />
          {[5, 10, 15].map((value) => <button key={value} type="button" data-minutes={value} aria-pressed={minutes === value} onClick={() => update('walkingMinutes', value)}>{value} دقائق</button>)}
          <i aria-hidden="true" />
        </div>
        <div className="wizard-walk-controls">
          <strong>{minutes} دقائق مشي</strong>
          <div className="wizard-counter"><div dir="ltr">
            <button type="button" aria-label="زيادة وقت المشي" disabled={minutes >= 120} onClick={() => update('walkingMinutes', minutes + 1)}>+</button>
            <output>{minutes}</output>
            <button type="button" aria-label="تقليل وقت المشي" disabled={minutes <= 0} onClick={() => update('walkingMinutes', minutes - 1)}>−</button>
          </div></div>
          <small>اضغط على المدار أو عدّل الدقائق مشيًا لبوابة الجامعة.</small>
        </div>
      </div>
    </div>
    <Choices title="نوع السكن" options={[
      { title: 'استوديو', description: 'مساحة لحالك فيها مطبخ وحمام', icon: roomIcon },
      { title: 'غرفة', description: 'غرفة ضمن بيت أو شقة', icon: roomIcon },
      { title: 'شقة مشتركة', description: 'شقة لعدة طلاب', icon: sharedHousingIcon },
    ]} selected={fields.housingType} onChange={(value) => update('housingType', value)} tiles variant="tiles" hint="حدّد طبيعة الوحدة المعروضة للإيجار." required />
    <div className="add-housing-fields">
      <Choices title="الساكنين" options={['طلاب', 'طالبات']} selected={fields.gender} onChange={(value) => update('gender', value)} variant="gender" hint="يظهر كوسم واضح في بطاقة السكن." required />
      <Choices title="حالة الفرش" options={['مفروش', 'غير مفروش']} selected={fields.furnished} onChange={(value) => update('furnished', value)} variant="segment" hint="هل السكن مجهّز بالأثاث الأساسي؟" required />
      {field('monthlyPrice', 'الإيجار الشهري', { required: true, type: 'number', min: 1, max: 100000, step: '0.01', currency: true, placeholder: '950', 'aria-invalid': Boolean(priceError), hint: priceError ? <span className="wizard-field-error" role="alert">{priceError}</span> : 'بالشيكل بالشهر.' })}
      {field('availableDate', 'متاح من تاريخ', { required: true, type: 'date', dir: 'ltr', hint: 'أول تاريخ يمكن للطالب الانتقال فيه.' })}
    </div>
    <Choices title="الأسعار تشمل" options={shares} selected={fields.amenities ?? []} onChange={(value) => toggle('amenities', value)} multiple variant="amenities" hint="اختار كل ما هو مشمول ضمن قيمة الإيجار الشهري." />
  </>
}

function Building({ field, fields, rooms, update, toggle }) {
  const currentFloor = fields.floor ?? 0
  const floors = Math.min(Math.max(fields.buildingFloors ?? 1, currentFloor, 1), 99)
  const firstFloor = Math.max(floors - 5, 1)
  const visibleFloors = Array.from({ length: floors - firstFloor + 1 }, (_, index) => floors - index)
  if (currentFloor > 0 && currentFloor < firstFloor) visibleFloors[visibleFloors.length - 1] = currentFloor
  const counters = [
    ['floor', 'رقم الطابق', 'أدخل 0 للطابق الأرضي.', true],
    ['bathrooms', 'عدد الحمامات', 'مجموع الحمامات داخل الوحدة.', true],
    ['livingRooms', 'عدد غرف المعيشة', 'الصالات أو غرف الجلوس المشتركة.'],
    ['buildingFloors', 'عدد طوابق العمارة', 'إجمالي الطوابق في المبنى.'],
    ['units', 'عدد الشقق بالعمارة', 'يساعد الطالب على معرفة هدوء العمارة.'],
  ]

  return <>
    <div className="wizard-building">
      <div className="wizard-building-diagram">
        <div className="wizard-floor-heading"><strong>توزيع الطوابق</strong><span>طابقك: {currentFloor}</span></div>
        <div className="wizard-floor-tower" aria-hidden="true">
          <i className="wizard-tower-roof" />
          {visibleFloors.map((floor) => (
            <div className="wizard-floor" key={floor} data-current={floor === currentFloor}>
              <b>{floor}</b><i /><i /><i />
            </div>
          ))}
          <div className="wizard-tower-door"><i /></div>
        </div>
        <small>يظهر الطابق المختار باللون الكهرماني ضمن طوابق العمارة.</small>
      </div>
      <div className="add-housing-fields wizard-building-fields">
        {field('yearBuilt', 'سنة البناء', { type: 'number', min: 1800, max: new Date().getFullYear(), placeholder: '2012', hint: 'السنة التقريبية للإنشاء.' })}
        {field('area', 'المساحة المؤجرة (م²)', { required: true, type: 'number', min: 1, placeholder: '200', hint: 'المساحة الكلية بالمتر المربع.' })}
        {counters.map(([name, label, hint, required]) => <Counter key={name} title={label} value={fields[name] ?? 0} hint={hint} required={required} onChange={(value) => update(name, value)} />)}
        <div className="wizard-counter">
          <strong>عدد الغرف</strong>
          <output className="wizard-locked-count">{rooms.length}<UiIcon icon={lockIcon} /></output>
          <small>ينحسب تلقائيًا من الغرف اللي بتضيفها بالخطوة 3.</small>
        </div>
      </div>
    </div>
    <div className="wizard-building-features">
      <Choices title="تجهيزات العمارة" options={buildingFeatures} selected={fields.buildingFeatures ?? []} onChange={(value) => toggle('buildingFeatures', value)} multiple tiles variant="building" />
    </div>
    <Tip>اذكر الطابق وهل في مصعد، من أكثر الأسئلة اللي بيسألها الطالب.</Tip>
  </>
}

function Rooms({ rooms, setRooms }) {
  function change(index, transform) {
    setRooms(rooms.map((item, current) => current === index ? transform(item) : item))
  }
  const total = rooms.reduce((sum, room) => sum + room.capacity, 0)
  const available = rooms.reduce((sum, room) => sum + (room.full ? 0 : room.available), 0)
  return <>
    <p className="wizard-summary wizard-room-summary" aria-live="polite">عدد الغرف: {rooms.length} · الأماكن المتاحة: {available} من {total}</p>
    <div className="wizard-rooms-grid">
      {rooms.map((room, index) => (
        <article className="wizard-room" key={index}>
          <h3>غرفة {index + 1}</h3>
          <div className="wizard-room-buttons">
            <button className="home-button secondary" type="button" disabled={rooms.length >= 20} onClick={() => setRooms([...rooms.slice(0, index + 1), { ...room }, ...rooms.slice(index + 1)])}>نسخ الغرفة</button>
            <button className="home-button secondary" type="button" disabled={rooms.length === 1} onClick={() => setRooms(rooms.filter((_, i) => i !== index))}>احذف الغرفة</button>
          </div>
          <div className="wizard-room-counts">
            <Counter title="السعة" value={room.capacity} min={1} max={20} onChange={(capacity) => change(index, (item) => ({ ...item, capacity, available: Math.min(item.available, capacity) }))} />
            <Counter title="الأماكن المتاحة" value={room.full ? 0 : room.available} max={room.capacity} onChange={(available) => change(index, (item) => ({ ...item, available, full: false }))} />
          </div>
          <div className="wizard-room-availability">
            <span aria-hidden="true" className="wizard-room-dots">
              {Array.from({ length: Math.min(room.capacity, 8) }, (_, spot) => <i key={spot} data-available={!room.full && spot < room.available} />)}
            </span>
            <span>متاح {room.full ? 0 : room.available} من {room.capacity}</span>
          </div>
          <label className="wizard-room-reserved">محجوزة كاملة<input type="checkbox" role="switch" checked={room.full} onChange={(event) => change(index, (item) => ({ ...item, full: event.target.checked }))} /></label>
          <section className="wizard-room-furniture" aria-label="الأثاث">
            <strong>الأثاث</strong>
            {furniture.map((name, itemIndex) => <Counter key={name} title={name} icon={roomFurnitureIcons[itemIndex]} value={room.furniture[name] ?? 0} onChange={(value) => change(index, (item) => ({ ...item, furniture: { ...item.furniture, [name]: value } }))} />)}
          </section>
          <fieldset className="wizard-room-features">
            <legend>تجهيزات الغرفة</legend>
            {roomFeatures.map((name) => {
              const selected = room.features.includes(name)
              return <button key={name} type="button" aria-pressed={selected} onClick={() => change(index, (item) => ({
                ...item, features: selected ? item.features.filter((value) => value !== name) : [...item.features, name],
              }))}><HousingIcon name={roomFeatureIcons[name]} />{name}<span aria-hidden="true">{selected ? '✓' : '×'}</span></button>
            })}
          </fieldset>
        </article>
      ))}
    </div>
    <button type="button" className="wizard-add-room" disabled={rooms.length >= 20} onClick={() => setRooms([...rooms, newRoom])}>+ أضف غرفة</button>
    <div className="wizard-rooms-tip"><Tip>حدّد الأماكن المتاحة بدقّة. الطالب بدو يدور على مكان مش على غرفة.</Tip></div>
  </>
}

function EquipmentOptions({ title, options, selected, onChange, theme }) {
  const items = options.filter(Boolean)
  return <section className="wizard-equipment-card" aria-label={title}>
    <header><strong>{title}</strong><small dir="ltr">{items.filter((name) => selected.includes(name)).length} / {items.length}</small></header>
    <div className="wizard-equipment-options">
      {options.map((name) => {
        if (!name) return <span key="separator" aria-hidden="true" />
        const checked = selected.includes(name)
        return <label key={name} data-selected={checked}>
          <input className="sr-only" type="checkbox" checked={checked} onChange={() => onChange(name)} />
          {equipmentIcons[name] && <HousingIcon name={equipmentIcons[name]} theme={theme} />}
          <span>{name}</span>
          {checked && <span className="wizard-equipment-check" aria-hidden="true">✓</span>}
        </label>
      })}
    </div>
  </section>
}

function EquipmentAndRules({ fields, update, toggle, theme }) {
  const rules = fields.rules ?? ''
  return <>
    <div className="wizard-equipment-grid">
      <EquipmentOptions title="تجهيزات عامة" options={generalHousingEquipment} selected={fields.generalFeatures ?? []} onChange={(name) => toggle('generalFeatures', name)} theme={theme} />
      <EquipmentOptions title="تجهيزات المطبخ" options={kitchenHousingEquipment} selected={fields.kitchenFeatures ?? []} onChange={(name) => toggle('kitchenFeatures', name)} theme={theme} />
    </div>
    <div className="wizard-rules">
      <label className="add-housing-field">
        <span className="wizard-rules-heading">ملاحظات وشروط السكن <small><bdi dir="ltr">{rules.length} / 500</bdi> حرف</small></span>
        <textarea name="rules" rows={4} maxLength={500} value={rules} onChange={(event) => update('rules', event.target.value)} />
      </label>
      <small>إضافة سريعة للشروط:</small>
      <div className="wizard-rule-chips">
        {quickRules.map((rule) => {
          const next = [rules, rule].filter(Boolean).join(' · ')
          return <button key={rule} type="button" disabled={rules.includes(rule) || next.length > 500} onClick={() => update('rules', next)}>+ {rule}</button>
        })}
      </div>
    </div>
    <Tip>اكتب الشروط بوضوح من الأول، بتوفّر عليك أسئلة كثير.</Tip>
  </>
}

function Photos({ photos, urls, missingPhoto, onUpload, onDelete, onCover, onBusyChange, keepLastPhoto = false }) {
  const [error, setError] = useState('')
  const [dragging, setDragging] = useState(false)
  const [busy, setBusy] = useState(false)
  const running = useRef(false)

  async function run(action) {
    if (running.current) return
    running.current = true
    setBusy(true)
    onBusyChange?.(true)
    setError('')
    try {
      await action()
    } catch (error) {
      setError(error.message)
    } finally {
      running.current = false
      setBusy(false)
      onBusyChange?.(false)
    }
  }

  function addFiles(fileList) {
    const files = Array.from(fileList)
    if (!files.length || running.current) return
    if (files.some((file) => !acceptedImages.includes(file.type))) { setError('اختار صور JPG أو PNG أو WebP.'); return }
    if (files.some((file) => file.size === 0 || file.size > 5 * 1024 * 1024)) { setError('حجم كل صورة لازم يكون أكبر من صفر وما يتجاوز 5 ميغابايت.'); return }
    if (photos.length + files.length > 12) { setError('الحد الأقصى 12 صورة.'); return }
    run(() => onUpload(files))
  }
  return <>
    <label className="add-housing-upload" data-invalid={missingPhoto || Boolean(error)} data-dragging={dragging} onDragOver={(event) => {
      if (!event.dataTransfer.types.includes('Files')) return
      event.preventDefault()
      if (running.current) return
      event.dataTransfer.dropEffect = 'copy'
      setDragging(true)
    }} onDragLeave={(event) => {
      if (!event.currentTarget.contains(event.relatedTarget)) setDragging(false)
    }} onDrop={(event) => {
      event.preventDefault()
      setDragging(false)
      addFiles(event.dataTransfer.files)
    }}>
      <span className="wizard-upload-icon"><UiIcon icon={uploadIcon} /></span>
      <strong>{dragging ? 'فلّت الصور هون لإضافتها' : 'اسحب الصور هون أو اضغط للاختيار (لحد 12 صورة)'}</strong>
      <small>الصورة الأولى هي صورة الغلاف. الصور الحلوة بتجيب تواصل أكثر.</small>
      <input className="sr-only" aria-label="اختيار صور السكن" aria-invalid={missingPhoto || Boolean(error)} aria-describedby={missingPhoto || error ? 'wizard-photo-error' : undefined} type="file" accept={acceptedImages.join(',')} multiple disabled={busy} onChange={(event) => { addFiles(event.target.files); event.target.value = '' }} />
    </label>
    {(error || missingPhoto) && <p className="wizard-field-error" id="wizard-photo-error" role="alert">{error || 'أضف صورة واحدة على الأقل قبل النشر.'}</p>}
    {!!urls.length && <ul className="add-housing-photos">
      {urls.map((url, index) => <li key={photos[index]?.imageId ?? url} data-cover={index === 0}>
        <img src={url} alt={`معاينة الصورة ${index + 1}`} />
        {index === 0 && <span className="wizard-cover-badge">★ صورة الغلاف</span>}
        <div className="wizard-photo-actions">
          {index === 0 ? <strong><b aria-hidden="true">★</b> صورة الغلاف</strong> :
            <button type="button" className="home-button secondary" disabled={busy} onClick={() => {
              const ordered = [photos[index], ...photos.filter((_, i) => i !== index)]
              run(() => onCover(ordered))
            }}>اجعلها صورة الغلاف</button>}
          <button type="button" className="home-button secondary" disabled={busy || (keepLastPhoto && photos.length === 1)} aria-label={`حذف الصورة ${index + 1}`} onClick={() => run(() => onDelete(photos[index]))}>حذف</button>
        </div>
      </li>)}
    </ul>}
    {busy && <small role="status">جاري حفظ تغييرات الصور…</small>}
    {keepLastPhoto && photos.length === 1 && <small>الإعلان المنشور لازم يضلّ فيه صورة. إذا بدك تستبدلها، ضيف الجديدة أولاً.</small>}
  </>
}

function PublishSuccess({ housingId, fields, theme, changeTheme, user, onLogout }) {
  const heading = useRef(null)
  useEffect(() => {
    heading.current?.focus()
  }, [])

  return (
    <div className="home-page publish-success-page" data-theme={theme}>
      <HomeHeader activePage="housing" theme={theme} changeTheme={changeTheme} user={user} onLogout={onLogout} />
      <main className="publish-success-main">
        <section className="publish-success-card" aria-labelledby="publish-success-title">
          <span className="publish-success-icon"><UiIcon icon={checkIcon} /></span>
          <p className="publish-success-brand">MEHWAR.X · نابلس وجنين</p>
          <h1 id="publish-success-title" ref={heading} tabIndex={-1}>تم نشر إعلانك!</h1>
          <p>سكنك صار ظاهر للطلاب الباحثين عن سكن، وبقدروا يتواصلوا معك مباشرةً عبر واتساب.</p>
          <div className="publish-success-listing">
            <strong>{fields.title}</strong>
            <small>{[fields.city, fields.address, fields.monthlyPrice && `${fields.monthlyPrice} ₪ / شهرياً`].filter(Boolean).join(' · ')}</small>
          </div>
          <div className="publish-success-actions">
            <a className="home-button primary" href={`/housing/details?listing=${housingId}`}>شوف الإعلان</a>
            <a className="home-button secondary" href="/housing?view=mine">إدارة إعلاناتي</a>
          </div>
        </section>
      </main>
      <HousingFooter />
    </div>
  )
}

function LivePreview({ fields, photos, step }) {
  return (
    <aside className="wizard-preview" aria-label="معاينة مباشرة للإعلان">
      <div className="wizard-preview-heading"><strong>معاينة مباشرة للإعلان</strong><small>مسودة حيّة</small></div>
      <article className="wizard-preview-card">
        <div className="wizard-preview-media"><img src={photos[0] || housingPreview.coverImageUrl || heroPhoto} alt="" /><span>{fields.walkingMinutes ?? 7} دقائق مشي لحرم الجامعة</span><small dir="ltr">1/{photos.length || housingPreview.photos.length}</small></div>
        <div className="wizard-preview-body">
          <div className="wizard-preview-top"><small><span>{fields.housingType || 'استوديو'}</span><span>{fields.gender || 'طلاب'}</span></small><strong>{fields.monthlyPrice || '950'} ₪ / شهريًا</strong></div>
          <h3>{fields.title || housingPreview.title}</h3>
          <p><img src={locationIcon} alt="" />{[fields.city, fields.address].filter(Boolean).join(' · ') || housingPreview.generalAddress}</p>
          {!!(fields.amenities ?? []).length && <ul className="listing-tags">{fields.amenities.map((name) => <li key={name}>{name}</li>)}</ul>}
          <span className="home-button whatsapp">احكي عبر واتساب</span>
        </div>
      </article>
      <div className="wizard-progress-card"><span className="wizard-progress-ring" style={{ '--progress': `${progress[step]}%` }}><b>{progress[step]}%</b></span><div><strong>اكتمال إعلانك</strong><small>{step === 4 ? 'إنت جاهز لنشر إعلانك!' : `كمّل ${stages[step]} وتوصل ${progress[step + 1]}%`}</small></div></div>
    </aside>
  )
}

function EditHousingBasics({ id, user, onLogout }) {
  const { theme, changeTheme } = useTheme()
  const [item, setItem] = useState(null)
  const [fields, setFields] = useState({})
  const [error, setError] = useState('')
  const [priceError, setPriceError] = useState('')
  const [busy, setBusy] = useState(false)
  const [photos, setPhotos] = useState([])
  const [photosBusy, setPhotosBusy] = useState(false)
  const detailsUrl = item?.status === 'Draft' ? '/housing/new' : `/housing/details?listing=${id}`

  useEffect(() => {
    if (!user) return
    const controller = new AbortController()
    async function load() {
      const listing = await getHousingDraft(id, controller.signal)
      if (listing.status !== 'Draft') {
        const details = await getHousingDetails(id, controller.signal)
        if (!details.isOwner || !details.canEdit) throw new Error('تعديل الإعلان غير متاح.')
      }
      const [cities, universities] = await Promise.all([
        getOptions('cities', 'cityId', controller.signal), getOptions('universities', 'universityId', controller.signal),
      ])
      if (controller.signal.aborted) return
      const basics = listing.basics
      const cityName = cities.find(({ id }) => id === basics.cityId)?.name
      setItem(listing)
      setPhotos(sortHousingImages(listing.images))
      setFields({
        title: basics.title, address: basics.generalAddress,
        city: cityName === 'Jenin' ? 'جنين' : cityName,
        university: universities.find(({ id }) => id === basics.universityId)?.name,
        housingType: Object.keys(housingTypes).find((name) => housingTypes[name] === basics.housingTypeId),
        walkingMinutes: basics.walkingMinutesToUniversity ?? 7,
        gender: basics.genderType === 2 ? 'طالبات' : 'طلاب',
        furnished: basics.isFurnished ? 'مفروش' : 'غير مفروش',
        monthlyPrice: basics.monthlyPrice, availableDate: basics.availableFrom?.slice(0, 10),
        amenities: [
          [basics.includesBills, 'فواتير'], [basics.includesInternet, 'إنترنت'],
          [basics.includesWater, 'مي'], [basics.includesHeating, 'تدفئة'],
        ].filter(([included]) => included).map(([, name]) => name),
      })
    }
    load().catch((error) => { if (!controller.signal.aborted) setError(error.message) })
    return () => controller.abort()
  }, [id, user])

  function update(name, value) {
    setFields((current) => ({ ...current, [name]: value }))
    if (name === 'monthlyPrice') setPriceError('')
  }

  async function submit(event) {
    event.preventDefault()
    if (busy || photosBusy) return
    setBusy(true)
    setError('')
    try {
      const [cities, universities] = await Promise.all([getOptions('cities', 'cityId'), getOptions('universities', 'universityId')])
      const city = cities.find(({ name }) => name === (fields.city === 'جنين' ? 'Jenin' : fields.city))
      const university = universities.find(({ name }) => name === getHousingUniversity(fields.university)?.apiName)
      if (!city || !university) throw new Error('اختار المدينة والجامعة من القائمة.')
      const housingTypeId = housingTypes[fields.housingType]
      if (!housingTypeId) throw new Error('معرّف نوع السكن المختار لسه مش متوفر.')
      await authenticatedRequest(`/api/v1/housing/${safeId(id)}/basics`, {
        method: 'PUT',
        body: {
          title: fields.title.trim(), generalAddress: fields.address.trim(), cityId: city.id,
          universityId: university.id, housingTypeId,
          walkingMinutesToUniversity: fields.walkingMinutes || null,
          genderType: fields.gender === 'طالبات' ? 2 : 1, isFurnished: fields.furnished === 'مفروش',
          monthlyPrice: Number(fields.monthlyPrice), availableFrom: fields.availableDate ? `${fields.availableDate}T00:00:00Z` : null,
          includesBills: fields.amenities.includes('فواتير'), includesInternet: fields.amenities.includes('إنترنت'),
          includesWater: fields.amenities.includes('مي'), includesHeating: fields.amenities.includes('تدفئة'),
        },
      })
      window.location.assign(detailsUrl)
    } catch (error) {
      setError(error.message)
    } finally {
      setBusy(false)
    }
  }

  return <div className="home-page" data-theme={theme}>
    <HomeHeader activePage="housing" theme={theme} changeTheme={changeTheme} user={user} onLogout={onLogout} />
    <main className="home-container add-housing">
      <h1>عدّل سكنك</h1>
      {!user && <a href="/login">سجّل دخولك لتعديل إعلانك</a>}
      {user && !item && !error && <p role="status">عم نحمّل بيانات السكن…</p>}
      {item && <form onSubmit={submit} onInvalidCapture={(event) => {
        if (event.target.name === 'monthlyPrice') setPriceError('أدخل سعر بين 1 و100,000 شيكل بالشهر.')
      }}>
        <fieldset className="add-housing-form" disabled={busy}>
          <FormSection step={0}>
            <Basics fields={fields} update={update} priceError={priceError} field={(name, label, props) =>
              <Field name={name} label={label} {...props} value={fields[name]} onChange={(event) => update(name, event.target.value)} />
            } toggle={(name, value) => update(name, fields[name].includes(value) ? fields[name].filter((item) => item !== value) : [...fields[name], value])} />
          </FormSection>
          <section className="add-housing-panel" data-step="5" aria-labelledby="edit-housing-photos">
            <h2 id="edit-housing-photos">صور السكن <small><bdi dir="ltr">{photos.length} / 12</bdi></small></h2>
            <Photos photos={photos} urls={photos.map(({ imageUrl }) => imageUrl || heroPhoto)}
              keepLastPhoto={item.status !== 'Draft'} onBusyChange={setPhotosBusy}
              onUpload={async (files) => {
                const added = await uploadHousingImages(id, files)
                setPhotos((current) => sortHousingImages([...current, ...added]))
              }}
              onDelete={async ({ imageId }) => {
                await deleteHousingImage(id, imageId)
                setPhotos((current) => {
                  const remaining = current.filter((photo) => photo.imageId !== imageId)
                  return remaining.map((photo, index) => ({ ...photo, isCover: index === 0 }))
                })
              }}
              onCover={async (ordered) => {
                await orderHousingImages(id, ordered.map(({ imageId }) => imageId))
                setPhotos(ordered.map((photo, index) => ({ ...photo, isCover: index === 0, displayOrder: index })))
              }} />
          </section>
          <div className="add-housing-actions">
            <button className="home-button primary" type="submit" disabled={photosBusy}>{busy ? 'جاري الحفظ…' : 'احفظ التعديلات'}</button>
            <a className="home-button secondary" href={detailsUrl}>رجوع للإعلان</a>
          </div>
        </fieldset>
      </form>}
      {error && <p className="login-error" role="alert">{error}</p>}
    </main>
    <HousingFooter />
  </div>
}

export default function AddHousingPage(props) {
  const editId = new URLSearchParams(window.location.search).get('edit')
  return editId ? <EditHousingBasics id={editId} {...props} /> : <CreateHousingPage {...props} />
}

function CreateHousingPage({ user, onLogout }) {
  const { theme, changeTheme } = useTheme()
  const [draft, setDraft] = useState(emptyDraft)
  const [loadedKey, setLoadedKey] = useState('')
  const [saving, setSaving] = useState(false)
  const [photosBusy, setPhotosBusy] = useState(false)
  const [error, setError] = useState('')
  const [loadError, setLoadError] = useState('')
  const [loadAttempt, setLoadAttempt] = useState(0)
  const [priceError, setPriceError] = useState('')
  const [publishAttempted, setPublishAttempted] = useState(false)
  const [publishedId, setPublishedId] = useState(null)
  const [urls, setUrls] = useState([])
  const draftKey = user ? `owner:${user.userId}` : 'guest'
  const { fields, photos, rooms = [newRoom], step = 0 } = draft
  const phoneNumber = normalizePhone(fields.phone)
  const phonePrefix = fields.phonePrefix ?? (/^(?:\+|00)?972/.test(fields.phone ?? '') ? '+972' : '+970')
  const validPhone = /^5[69][0-9]{7}$/.test(phoneNumber)
  const phoneError = publishAttempted && !validPhone

  useEffect(() => {
    const controller = new AbortController()
    setLoadError('')
    const request = user ? restoreHousingDraft(controller.signal).then(async (serverDraft) => {
      if (serverDraft || controller.signal.aborted) return serverDraft
      const local = await draftStorage('readonly', (store) => store.get(draftKey)).catch(() => null)
      return local ? { ...local, housingId: undefined, step: 0 } : null
    }) : Promise.resolve(null)
    request.then((saved) => {
      if (controller.signal.aborted) return
      setDraft(saved ?? emptyDraft)
      setLoadedKey(draftKey)
    }).catch((error) => { if (!controller.signal.aborted) setLoadError(error.message) })
    return () => controller.abort()
  }, [draftKey, user, loadAttempt])

  useEffect(() => {
    const next = photos.map((photo) => photo.imageUrl || URL.createObjectURL(photo))
    setUrls(next)
    return () => next.forEach((url, index) => { if (!photos[index].imageUrl) URL.revokeObjectURL(url) })
  }, [photos])

  function change(name, value) {
    setDraft((current) => ({ ...current, [name]: value }))
    setError('')
  }
  function update(name, value) {
    change('fields', { ...fields, [name]: value })
    if (name === 'monthlyPrice') setPriceError('')
  }
  function toggle(name, value) {
    const selected = fields[name] ?? []
    update(name, selected.includes(value) ? selected.filter((item) => item !== value) : [...selected, value])
  }
  function field(name, label, props = {}) {
    return <Field name={name} label={label} value={fields[name]} onChange={(event) => update(name, event.target.value)} {...props} />
  }
  function goToStep(index) {
    setPublishAttempted(false)
    change('step', index)
    document.querySelector('.wizard-steps')?.scrollIntoView({ block: 'start' })
  }
  async function submit(event) {
    event.preventDefault()
    if (!user) { setError('سجّل دخولك بحساب صاحب سكن عشان تحفظ الإعلان.'); return }
    if (saving || photosBusy || publishedId) return
    if (step === 4) {
      setPublishAttempted(true)
      if (!photos.length || !validPhone) return
      setPublishAttempted(false)
    }
    setSaving(true)
    setError('')
    try {
      if (step < 4) {
        const result = await saveHousingStage(draft, step)
        setDraft((current) => ({ ...current, housingId: result.housingId }))
        goToStep(step + 1)
      } else {
        const result = await publishHousing(draft, `${phonePrefix}${phoneNumber}`, (images) => change('photos', images))
        setPublishedId(result.housingId)
      }
    } catch (error) {
      const reason = error.traceId && error.status >= 500 ? `${error.message} مرجع الطلب: ${error.traceId}` : error.message
      setError(step < 4 ? `تعذّر حفظ خطوة «${stages[step]}». ${reason}` : reason)
    } finally {
      setSaving(false)
    }
  }

  if (publishedId) {
    return <PublishSuccess housingId={publishedId} fields={fields} theme={theme} changeTheme={changeTheme} user={user} onLogout={onLogout} />
  }

  return (
    <div className="home-page" data-theme={theme}>
      <HomeHeader activePage="housing" theme={theme} changeTheme={changeTheme} user={user} onLogout={onLogout} />
      <main>
        <header className="wizard-hero"><div className="home-container">
          <span className="wizard-owner-badge"><img src={ownerIcon} alt="" />نموذج صاحب السكن · نابلس وجنين</span>
          <h1>أضف سكنك إلى المدار.</h1>
          <p>كل ما كان إعلانك أوضح، كل ما وصلك طلاب أكثر.</p>
        </div></header>
        <div className="home-container add-housing">
          <ol className="wizard-steps" aria-label="خطوات إضافة السكن">
            {stages.map((label, index) => <li key={label}><button type="button" disabled={index > step || saving || photosBusy} aria-current={index === step ? 'step' : undefined} data-complete={index < step} onClick={() => goToStep(index)}><span>{index < step ? '✓' : index + 1}</span>{label}</button></li>)}
          </ol>
          {loadedKey !== draftKey ? (loadError ? <div role="alert">
            <p>{loadError}</p><button className="home-button secondary" type="button" onClick={() => setLoadAttempt((current) => current + 1)}>حاول مرة ثانية</button>
          </div> : <p role="status">عم نحمّل المسودة…</p>) : (
            <div className="wizard-layout">
              <form onSubmit={submit} noValidate={step === 4} onInvalidCapture={(event) => {
                if (event.target.name === 'monthlyPrice') setPriceError('أدخل سعر بين 1 و100,000 شيكل بالشهر.')
              }}>
                <fieldset className="add-housing-form" disabled={saving}>
                  <FormSection step={step} photoCount={photos.length}>
                    {step === 0 && <Basics field={field} fields={fields} update={update} toggle={toggle} priceError={priceError} />}
                    {step === 1 && <Building field={field} fields={fields} rooms={rooms} update={update} toggle={toggle} />}
                    {step === 2 && <Rooms rooms={rooms} setRooms={(items) => change('rooms', items)} />}
                    {step === 3 && <EquipmentAndRules fields={fields} update={update} toggle={toggle} theme={theme} />}
                    {step === 4 && <>
                      <Photos photos={photos} urls={urls} missingPhoto={publishAttempted && !photos.length} onBusyChange={setPhotosBusy}
                        onUpload={async (files) => {
                          const added = await uploadHousingImages(draft.housingId, files)
                          change('photos', [...photos, ...sortHousingImages(added)])
                        }}
                        onDelete={async (photo) => {
                          if (photo.imageId) await deleteHousingImage(draft.housingId, photo.imageId)
                          change('photos', photos.filter((item) => item !== photo))
                        }}
                        onCover={async (ordered) => {
                          if (ordered.every((photo) => photo.imageId)) {
                            await orderHousingImages(draft.housingId, ordered.map(({ imageId }) => imageId))
                          }
                          change('photos', ordered)
                        }} />
                      <div className="add-housing-field wizard-phone">
                        <label htmlFor="wizard-phone-number">رقم واتساب <span className="add-required" aria-hidden="true">*</span></label>
                        <div className="wizard-phone-input" data-invalid={phoneError} dir="ltr">
                          <select className="wizard-phone-prefix" aria-label="مقدمة رقم واتساب" value={phonePrefix} onChange={(event) => update('phonePrefix', event.target.value)}>
                            <option value="+970">+970</option>
                            <option value="+972">+972</option>
                          </select>
                          <input id="wizard-phone-number" name="phone" aria-invalid={phoneError} aria-describedby={phoneError ? 'wizard-phone-error wizard-phone-hint' : 'wizard-phone-hint'} type="tel" inputMode="numeric" autoComplete="tel-national" required pattern="5[69][0-9]{7}" placeholder="599123456" value={phoneNumber} onChange={(event) => {
                            const value = event.target.value
                            const prefix = value.trim().match(/^(?:\+|00)(97[02])/)
                            change('fields', { ...fields, phonePrefix: prefix ? `+${prefix[1]}` : phonePrefix, phone: normalizePhone(value) })
                          }} />
                        </div>
                        {phoneError && <p className="wizard-field-error" id="wizard-phone-error" role="alert">{phoneNumber ? 'أدخل 9 أرقام تبدأ بـ 59 أو 56، بدون المقدمة.' : 'أدخل رقم واتساب قبل النشر.'}</p>}
                        <small id="wizard-phone-hint">اكتب 9 أرقام تبدأ بـ 59 أو 56، بدون الصفر الأول.</small>
                      </div>
                      <div className="wizard-whatsapp"><strong>معاينة رسالة واتساب الافتراضية</strong><p>مرحباً، شفت إعلانك عن {fields.title || 'السكن'} على محوَر وبدي أسأل عنه. هل لسا متاح؟</p></div>
                      <div className="wizard-summary wizard-publish-check">
                        <strong>جاهز للنشر؟</strong>
                        <ul>
                          <li data-ready="true">✓ الأساسيات</li>
                          <li data-ready="true">✓ العمارة</li>
                          <li data-ready="true">✓ غرفة واحدة على الأقل</li>
                          <li data-ready={Boolean(photos.length)}>{photos.length ? '✓' : '○'} صورة واحدة على الأقل</li>
                          <li data-ready={validPhone}>{validPhone ? '✓' : '○'} رقم واتساب</li>
                        </ul>
                      </div>
                    </>}
                  </FormSection>
                  <div className="add-housing-actions">
                    <button type="button" className="home-button secondary" disabled={step === 0 || photosBusy} onClick={() => goToStep(step - 1)}>رجوع</button>
                    <button type="submit" className="home-button primary" disabled={photosBusy}>{saving ? 'جاري الحفظ…' : step === 4 ? 'انشر الإعلان' : 'التالي'}</button>
                  </div>
                </fieldset>
                {error && <p className="login-error" role="alert">{error}</p>}
              </form>
              <LivePreview fields={fields} photos={urls} step={step} />
            </div>
          )}
        </div>
      </main>
      <HousingFooter />
    </div>
  )
}
