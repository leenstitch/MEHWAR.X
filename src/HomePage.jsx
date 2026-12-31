import { useEffect, useRef, useState } from 'react'
import { housingPreview } from './housingPreview.js'
import SkeletonHandoff, { ListingSkeleton } from './SkeletonHandoff.jsx'
import { housingPrice } from './housingPrice.js'
import PageSky from './PageSky.jsx'
import { housingPublishLink, isHousingOwner } from './housingAccess.js'
import { isStudent, roommatePublishLink } from './roommateData.js'
import { getFeaturedHousing, getFeaturedServices, getFeaturedServiceCategories, housingAvailability, housingWhatsAppNumber } from './api.js'
import { Brand, ThemeButton, UiIcon, useTheme } from './SiteIdentity.jsx'
import housingIcon from './assets/housing.svg'
import roommateIcon from './assets/roommate.svg'
import pharmacyIcon from './assets/pharmacy.svg'
import libraryIcon from './assets/icon-library-print.svg'
import campusIcon from './assets/campus.svg'
import cafeIcon from './assets/icon-cafe.svg'
import restaurantIcon from './assets/icon-restaurant.svg'
import essentialsIcon from './assets/icon-essentials.svg'
import whatsappIcon from './assets/icon-whatsapp.svg'
import menuIcon from './assets/ui-menu.svg'
import heartIcon from './assets/ui-heart.svg'
import filledHeartIcon from './assets/ui-heart-filled.svg'
import chevronIcon from './assets/ui-chevron.svg'
import checkIcon from './assets/ui-check.svg'
import heroPhoto from './assets/home/room-hero.jpg'
import cafePhoto from './assets/home/cafe.jpg'
import './home.css'

export function housingCard(item) {
  return {
    id: item.housingId,
    isPreview: item.isPreview,
    isOwner: item.isOwner,
    name: item.title,
    area: item.generalAddress || item.cityName,
    photo: item.coverImageUrl,
    fallbackPhoto: heroPhoto,
    minutes: item.walkingMinutesToUniversity,
    university: item.universityName,
    gender: { 1: 'طلاب', 2: 'طالبات' }[item.genderType],
    price: housingPrice(item),
    status: housingAvailability(item),
    tone: item.availableSpots > 0 ? 'available' : 'closed',
    room: [
      item.housingTypeName, item.totalCapacity > 0 && `السعة: ${item.totalCapacity}`,
      item.availableSpots != null && `الأماكن المتاحة: ${item.availableSpots}`,
      item.areaSqm != null && `${item.areaSqm} م²`,
    ].filter(Boolean).join(' · '),
    verified: item.isVerified,
    extras: item.amenities,
    phone: item.contactPhone,
  }
}

function serviceCard(item) {
  const closingTime = item.closeTime === '00:00:00' ? 'منتصف الليل' : item.closeTime?.slice(0, 5)
  const hours = item.openTime && closingTime ? `من ${item.openTime.slice(0, 5)} إلى ${closingTime}` : ''

  return {
    id: item.serviceId,
    name: item.name,
    area: item.address || item.cityName,
    photo: item.imageUrl,
    fallbackPhoto: cafePhoto,
    category: item.categoryName,
    status: item.workingHours || hours,
    verified: item.isVerified,
    extras: item.tags,
    phone: item.contactPhone,
  }
}

function useHomeList(load, key = null) {
  const [attempt, setAttempt] = useState(0)
  const [result, setResult] = useState(null)

  useEffect(() => {
    const controller = new AbortController()

    load(key, controller.signal)
      .then((items) => {
        if (!controller.signal.aborted) setResult({ key, attempt, items })
      })
      .catch((error) => {
        if (!controller.signal.aborted) setResult({ key, attempt, error: error.message })
      })

    return () => controller.abort()
  }, [load, key, attempt])

  const current = result && result.key === key && result.attempt === attempt ? result : null
  return {
    items: current?.items ?? [],
    loading: !current,
    error: current?.error,
    retry: () => setAttempt((value) => value + 1),
  }
}

const loadHousing = (_, signal) => getFeaturedHousing(signal)
const loadCategories = (_, signal) => getFeaturedServiceCategories(signal)

const steps = [
  { title: 'دوّر', text: 'تصفّح السكنات والخدمات القريبة من حرم جامعتك.' },
  { title: 'قارن', text: 'شوف الأسعار والمسافات والمزايا واختار اللي بناسبك.' },
  { title: 'احكي معهم', text: 'تواصل مباشرة عبر واتساب واستفسر عن التفاصيل.' },
]

export function HomeHeader({ theme, changeTheme, user, onLogout, activePage = 'home', publishHousing = false }) {
  const [menuOpen, setMenuOpen] = useState(false)
  const [scrolled, setScrolled] = useState(false)

  useEffect(() => {
    function updateScroll() {
      setScrolled(window.scrollY > 12)
    }

    updateScroll()
    window.addEventListener('scroll', updateScroll, { passive: true })
    return () => window.removeEventListener('scroll', updateScroll)
  }, [])

  const [logoutStatus, setLogoutStatus] = useState('')
  const drawerRef = useRef(null)
  const [isLoggingOut, setIsLoggingOut] = useState(false)

  useEffect(() => {
    const desktop = window.matchMedia('(min-width: 1051px)')
    function closeOnDesktop(event) {
      if (event.matches) drawerRef.current?.close()
    }
    desktop.addEventListener('change', closeOnDesktop)
    return () => desktop.removeEventListener('change', closeOnDesktop)
  }, [])

  async function handleLogout() {
    setLogoutStatus('')
    setIsLoggingOut(true)
    try {
      await onLogout()
    } catch (error) {
      setLogoutStatus(error.message)
    } finally {
      setIsLoggingOut(false)
    }
  }

  const publishMenu = <details className="publish-menu">
    <summary>انشر إعلانك</summary>
    <div>
      {(!user || isHousingOwner(user)) && <a href={housingPublishLink(user)}>انشر سكنك</a>}
      {(!user || isStudent(user)) && <a href={roommatePublishLink(user)}>انشر إعلان شريك</a>}
      <a href="/services/new">انشر خدمتك</a>
    </div>
  </details>

  const navigation = (
    <>
          <nav className="nav-links" aria-label="روابط الرئيسية">
            <a href="/" aria-current={activePage === 'home' ? 'page' : undefined}>الرئيسية</a>
            <a href="/housing" aria-current={activePage === 'housing' ? 'page' : undefined}>السكنات</a>
            <a href="/roommates" aria-current={activePage === 'roommates' ? 'page' : undefined}>شريك السكن</a>
            <a href="/services">الخدمات القريبة</a>
            {activePage !== 'housing' && activePage !== 'roommates' && publishMenu}
          </nav>
          <div className="nav-actions">
            <ThemeButton theme={theme} onChange={changeTheme} />
            {activePage === 'roommates' && publishMenu}
            {!user && activePage !== 'housing' && <a href="/login">تسجيل الدخول</a>}
            {publishHousing && (!user || isHousingOwner(user)) && (
              <a className="home-button primary" href={housingPublishLink(user)}>أضف سكنك</a>
            )}
            {user && activePage === 'roommates' ? (
              <details className="publish-menu">
                <summary>{user.fullName?.trim() && <span className="rm-account-letter">{user.fullName.trim()[0]}</span>} حسابي</summary>
                <div>
                  {isStudent(user) && <a href="/roommates?view=mine">إعلاناتي</a>}
                  <button type="button" disabled={isLoggingOut} onClick={handleLogout}>تسجيل الخروج</button>
                </div>
              </details>
            ) : user ? (
              <>
                {user.fullName && <span className="text-sm font-bold">{user.fullName}</span>}
                <button className="theme-button" type="button" onClick={handleLogout} disabled={isLoggingOut}>
                  {isLoggingOut ? 'عم نسجّل خروجك…' : 'تسجيل الخروج'}
                </button>
              </>
            ) : activePage !== 'housing' && <a className="home-button primary" href="/register">إنشاء حساب</a>}
          </div>
    </>
  )

  return (
    <>
      <PageSky />
      <header className="home-header" data-scrolled={scrolled}>
        <div className="home-container home-nav">
          <Brand orbit />
          <button className="menu-toggle theme-button" type="button" aria-expanded={menuOpen} aria-controls="mobile-navigation" onClick={() => {
            drawerRef.current.showModal()
            setMenuOpen(true)
          }}>
            <UiIcon icon={menuIcon} /> القائمة
          </button>
          <div className="home-navigation">{navigation}</div>
        </div>
        <dialog className="mobile-navigation" id="mobile-navigation" aria-label="قائمة الموقع" ref={drawerRef}
          onClose={() => setMenuOpen(false)} onClick={(event) => {
            if (event.target === event.currentTarget) drawerRef.current.close()
            else if (event.target.closest('a')) drawerRef.current.close()
          }}>
          <div className="mobile-navigation-body">
            <div className="mobile-navigation-heading">
              <Brand />
              <button className="theme-button mobile-navigation-close" type="button" aria-label="إغلاق القائمة" autoFocus onClick={() => drawerRef.current.close()}>×</button>
            </div>
            {navigation}
          </div>
        </dialog>
        {logoutStatus && <p className="home-container login-error" role="alert">{logoutStatus}</p>}
      </header>
    </>
  )
}

export function HousingPhone({ phone, user }) {
  if (phone) return <a href={`tel:${phone}`} dir="ltr">{phone}</a>
  if (user) return <span>الرقم غير متوفر</span>
  const current = window.location.pathname + window.location.search
  return <a href={`/login?returnTo=${encodeURIComponent(current)}`}>سجّل دخول لتشوف الرقم</a>
}

export function ListingCard({ item, isHousing = false, detailsHref, showInstagram = false, children, user }) {
  const favoriteKey = `mehwar-favorite:${isHousing ? 'housing' : 'service'}:${item.id}`
  const [saved, setSaved] = useState(() => localStorage.getItem(favoriteKey) === '1')

  function toggleFavorite() {
    if (saved) localStorage.removeItem(favoriteKey)
    else localStorage.setItem(favoriteKey, '1')
    setSaved(!saved)
  }
  const message = `مرحباً، شفت إعلانك عن ${item.name} على محوَر وبدي أسأل عنه. هل لسا متاح؟`
  const phone = housingWhatsAppNumber(item.phone)

  return (
    <article className="listing-card" data-tilt>
      <div className="listing-media">
        <img
          src={item.photo || item.fallbackPhoto}
          alt=""
          loading="lazy"
          onError={(event) => {
            const image = event.currentTarget
            if (image.getAttribute('src') !== item.fallbackPhoto) image.src = item.fallbackPhoto
          }}
        />
        {item.minutes != null && <span className="walk-badge">{item.minutes} دقايق مشي{item.university && ` لـ${item.university}`}</span>}
        <button className="save-button" type="button" aria-pressed={saved} aria-label={`${saved ? 'إزالة من المفضلة:' : 'حفظ في المفضلة:'} ${item.name}`} onClick={toggleFavorite}>
          <UiIcon icon={saved ? filledHeartIcon : heartIcon} />
        </button>
      </div>
      <div className="listing-body">
        <div className="listing-tags">
          {item.isPreview && <span>مثال افتراضي</span>}
          {item.isOwner && <span>إعلاني</span>}
          {(item.gender || item.category) && <span className={item.gender === 'طالبات' ? 'sky-tag' : 'category-tag'}>{item.gender || item.category}</span>}
          {item.verified && <span className="listing-verified"><UiIcon icon={checkIcon} /> موثّق</span>}
          {!item.verified && detailsHref && <span>غير موثّق</span>}
        </div>
        <h3>{item.name}{item.area && ` — ${item.area}`}</h3>
        {isHousing && item.price && <p className="listing-price"><bdi>{item.price}</bdi> <small>/ بالشهر</small></p>}
        {item.status && <p className={`listing-status ${item.tone || ''}`}>{item.status}</p>}
        {item.room && <p className="room-details">{item.room}</p>}
        <ul className="listing-tags" aria-label="المزايا">
          {[...new Set(item.extras)].map((extra) => <li key={extra}>{extra}</li>)}
        </ul>
        {isHousing && <div className="listing-phone"><HousingPhone phone={item.phone} user={user} /></div>}
        <div className="listing-actions">
          {detailsHref ? (
            <a className="home-button secondary" href={detailsHref}>التفاصيل</a>
          ) : null}
          {(showInstagram || (isHousing && !detailsHref)) && <span className="home-button secondary">إنستغرام</span>}
          {phone && <a className="home-button whatsapp" href={`https://wa.me/${phone}?text=${encodeURIComponent(message)}`} target="_blank" rel="noreferrer"><img className="contact-icon" src={whatsappIcon} alt="" /> احكي عبر واتساب</a>}
        </div>
        {children}
      </div>
    </article>
  )
}

function HomeHero() {
  return (
    <section className="home-hero">
      <span className="hero-ring hero-ring-right" aria-hidden="true" />
      <span className="hero-ring hero-ring-left" aria-hidden="true" />
      <div className="hero-copy">
        <span className="hero-location">نابلس · جنين · وقريباً كافة جامعات الضفة والقدس</span>
        <h1>سكنك الجامعي،<br /><span>أقرب من ما بتتخيل.</span></h1>
        <p>محور بيجمعلك السكنات الموثوقة، شريك السكن المناسب، والخدمات اللي حوالي جامعتك، مع تواصل مباشر عبر واتساب.</p>
        <div className="hero-actions">
          <a className="home-button primary" href="/housing">تصفّح السكنات</a>
          <a className="home-button secondary" href="#how-it-works">كيف بيشتغل؟</a>
        </div>
        <dl className="hero-stats" aria-label="لمحة تجريبية عن محوَر">
          <div><dt>سكن طلابي موثّق</dt><dd><bdi>+180</bdi></dd></div>
          <div><dt>متوسط المشي للحرم</dt><dd>5 دقائق</dd></div>
          <div><dt>تواصل فوري واتساب</dt><dd>مباشر</dd></div>
        </dl>
      </div>
      <article className="hero-listing" data-tilt>
        <div className="hero-listing-media">
          <img className="hero-photo" src={heroPhoto} alt="غرفة سكن فيها سرير وإضاءة دافئة" />
          <span className="walk-badge">سكنات موثقة على بعد 3 إلى 15 دقيقة مشي من الحرم</span>
        </div>
        <div className="hero-listing-info">
          <img className="pillar-icon" src={housingIcon} alt="" />
          <div><strong>إطلالة رفيديا الطلابية</strong><small>غرفة مفردة · إنترنت فايبر</small></div>
          <div className="hero-price"><strong><bdi>850 ₪</bdi></strong><small>شهرياً</small></div>
        </div>
      </article>
    </section>
  )
}

const nearbyTiles = [
  [libraryIcon, 'مكتبات'], [campusIcon, 'قاعات دراسة'], [cafeIcon, 'مقاهي'],
  [restaurantIcon, 'مطاعم'], [pharmacyIcon, 'صيدليات'], [essentialsIcon, 'بقالة'],
]

function PillarHeading({ number, title, icon, badge, tone }) {
  return (
    <header className="pillar-heading">
      {icon && <img className="pillar-icon" src={icon} alt="" />}
      <div><span>الركيزة {number}</span><h3>{title}</h3></div>
      {badge && <span className={`pillar-badge ${tone}`}>{badge}</span>}
    </header>
  )
}

function HomeFeatures() {
  return (
    <section className="home-section home-pillars" aria-labelledby="sections-title">
      <div className="pillar-section-heading">
        <div><span>منظومة محوَر المتكاملة</span><h2 id="sections-title">كل شي بيلتقي بمحوَر.</h2></div>
        <p>سكن، شركاء، وخدمات حوالين جامعتك.</p>
      </div>
      <div className="feature-grid">
        <article className="home-feature pillar-housing">
          <PillarHeading number="الأولى" title="السكنات الطلابية" icon={housingIcon} badge="أسعار واضحة بالشيكل" tone="amber" />
          <p>شقق، استوديوهات، وغرف قريبة من جامعتك، بأسعار واضحة وتفاصيل كاملة.</p>
          <div className="pillar-examples">
            <div><strong>سكن الشروق — رفيديا</strong><small>3 دقائق للحرم · <bdi>900 ₪</bdi></small></div>
            <div><strong>أجنحة الجامعة — جنين</strong><small>5 دقائق للبوابة · <bdi>780 ₪</bdi></small></div>
          </div>
          <footer className="pillar-housing-footer">
            <small>تواصل مباشر مع المالك عبر واتساب بدون عمولات مخفية</small>
            <a className="home-button primary" href="/housing">تصفّح السكنات</a>
          </footer>
        </article>
        <article className="home-feature pillar-roommates">
          <PillarHeading number="الثانية" title="شريك السكن" icon={roommateIcon} badge="مطابقة حسب أسلوب الحياة" tone="sky" />
          <p>دوّر على شريك سكن بناسبك بالجامعة، الميزانية، وأسلوب الدراسة.</p>
          <ul className="roommate-tags"><li>غير مدخّن</li><li>تقاسم الفواتير</li><li>هدوء للدراسة</li></ul>
          <a className="pillar-link" href="/roommates">شوف الشركاء</a>
        </article>
        <article className="home-feature pillar-services">
          <PillarHeading number="الثالثة" title="الخدمات القريبة" />
          <p>مكتبات، طباعة، مقاهي، مطاعم، صيدليات، وبقالات حوالين الحرم.</p>
          <ul className="nearby-tiles">
            {nearbyTiles.map(([icon, label]) => <li key={label}><img src={icon} alt="" />{label}</li>)}
          </ul>
          <a className="pillar-link" href="/services">شوف الدليل</a>
        </article>
      </div>
    </section>
  )
}

function FeaturedListings({ result, emptyText, toCard, isHousing, example, user }) {
  const items = (example ? [example, ...result.items] : result.items).map(toCard)

  return (
    <>
      {result.loading && <p className="featured-message" role="status">عم نحمّل الإعلانات…</p>}
      <SkeletonHandoff loading={result.loading} skeleton={<ListingSkeleton count={4} grid="listing-grid" />}>
        {result.error && (
          <div className="featured-message">
            <p role="alert">{result.error}</p>
            <button className="theme-button mt-2" type="button" onClick={result.retry}>حاول مرة تانية</button>
          </div>
        )}
        {!result.error && !result.items.length && <p className="featured-message" role="status">{emptyText}</p>}
        {!!items.length && <div className="listing-grid">
          {items.map((item) => (
            <ListingCard
              key={item.id}
              item={item}
              isHousing={isHousing}
              user={user}
              detailsHref={isHousing ? (item.isPreview ? '/housing/details' : `/housing/details?listing=${item.id}`) : undefined}
              showInstagram={isHousing && !item.isPreview}
            />
          ))}
        </div>}
      </SkeletonHandoff>
    </>
  )
}

function FeaturedHousing({ user }) {
  const result = useHomeList(loadHousing, user)

  return (
    <section className="home-section" aria-labelledby="housing-title">
      <div className="section-heading">
        <h2 id="housing-title">سكنات مميزة</h2>
        <a href="/housing">شوف كل السكنات <UiIcon icon={chevronIcon} className="section-chevron" /></a>
      </div>
      <FeaturedListings result={result} emptyText="ما في سكنات مميزة حالياً." toCard={housingCard} isHousing example={housingPreview} user={user} />
    </section>
  )
}

function NearbyServices() {
  const [categoryId, setCategoryId] = useState(null)
  const categories = useHomeList(loadCategories)
  const result = useHomeList(getFeaturedServices, categoryId)

  return (
    <section className="home-section" aria-labelledby="services-title">
      <div className="section-heading">
        <h2 id="services-title">خدمات حوالين الحرم</h2>
        <a href="/services">شوف كل الخدمات <UiIcon icon={chevronIcon} className="section-chevron" /></a>
      </div>
      <div className="service-filters" role="group" aria-label="تصنيف الخدمات">
        <button type="button" aria-pressed={categoryId === null} onClick={() => setCategoryId(null)}>الكل</button>
        {categories.items.map(({ serviceCategoryId, name }) => (
          <button type="button" key={serviceCategoryId} aria-pressed={categoryId === serviceCategoryId} onClick={() => setCategoryId(serviceCategoryId)}>{name}</button>
        ))}
      </div>
      {categories.error && (
        <p className="featured-message" role="status">
          تعذّر تحميل التصنيفات. <button className="theme-button" type="button" onClick={categories.retry}>حاول مرة تانية</button>
        </p>
      )}
      <FeaturedListings result={result} emptyText="ما في خدمات معروضة بهاد التصنيف حالياً." toCard={serviceCard} />
    </section>
  )
}

function HowItWorks() {
  return (
    <section className="home-section how-section" id="how-it-works" aria-labelledby="how-title">
      <h2 id="how-title">كيف بيشتغل محوَر؟</h2>
      <ol className="how-grid">
        {steps.map(({ title, text }, index) => (
          <li key={title}><span>{index + 1}</span><h3>{title}</h3><p>{text}</p></li>
        ))}
      </ol>
    </section>
  )
}

function PublishListings({ user }) {
  return (
    <div className="publish-grid">
      {(!user || isHousingOwner(user)) && <section>
        <h2>سكنك فاضي؟ خلّي الطلاب يلاقوه</h2>
        <a className="home-button primary" href={housingPublishLink(user)}>انشر سكنك هلأ</a>
      </section>}
      <section>
        <h2>محلك قريب من الجامعة؟ خلّيه معروف</h2>
        <a className="home-button primary" href="/services/new">انشر خدمتك هلأ</a>
      </section>
    </div>
  )
}

export function HomeFooter() {
  return (
    <footer className="home-footer">
      <div className="home-container">
        <div className="footer-main">
          <div className="footer-brand">
            <Brand />
            <p>سكنات، شريك سكن، وخدمات قريبة من جامعات نابلس وجنين.</p>
          </div>
          <nav aria-label="روابط الفوتر">
            <a href="/housing">السكنات</a>
            <a href="/roommates">شريك السكن</a>
            <a href="/services">الخدمات القريبة</a>
          </nav>
          <ul className="footer-socials" aria-label="محوَر على مواقع التواصل">
            <li className="footer-social footer-facebook" title="فيسبوك"><span aria-hidden="true">f</span><span className="sr-only">فيسبوك</span></li>
              <li className="footer-social footer-instagram" title="إنستغرام"><span className="footer-instagram-mark" aria-hidden="true"></span><span className="sr-only">إنستغرام</span></li>
          </ul>
        </div>
      </div>
    </footer>
  )
}

export default function HomePage({ user, onLogout }) {
  const { theme, changeTheme } = useTheme()
  return (
    <div className="home-page" data-theme={theme}>
      <HomeHeader theme={theme} changeTheme={changeTheme} user={user} onLogout={onLogout} />

      <main className="home-container">
        <HomeHero />

        <HomeFeatures />

        <FeaturedHousing user={user} />

        <NearbyServices />

        <HowItWorks />

        <PublishListings user={user} />
      </main>

      <HomeFooter />
    </div>
  )
}
