import { Brand, ThemeButton, useTheme } from './SiteIdentity.jsx'
import PageSky from './PageSky.jsx'
import campusIcon from './assets/campus.svg'
import walkingIcon from './assets/walking-distance.svg'
import roommateIcon from './assets/roommate.svg'
import verifiedHousingIcon from './assets/icon-verified-housing.svg'
import logo from './assets/mehwar-logo.jpg'

export default function AuthLayout({ page, onAuthLink, children }) {
  const { theme, changeTheme } = useTheme()

  return (
    <main className="login-page" data-page={page} data-theme={theme} onClick={onAuthLink}>
      <PageSky />
      <header className="login-header">
        <Brand />
        <div className="auth-header-actions">
          <ThemeButton theme={theme} onChange={changeTheme} />
          {page === 'register' && <a className="theme-button" href="/">العودة للرئيسية</a>}
        </div>
      </header>

      <div className="login-layout">
        <div className="login-orbits" aria-hidden="true">
          <span className="orbit orbit-outer" />
          <span className="orbit orbit-middle" />
          <span className="orbit orbit-inner" />
          <span className="orbit orbit-form" />
        </div>
        <aside className="login-intro">
          <div className="intro-content">
            <p className="intro-badge">
              <img src={campusIcon} alt="" />
              بوابة الطلاب · نابلس وجنين
            </p>
            <h2>
              {page === 'register' ? 'ابدأ محورك.' : 'ادخل مدارك.'}
              {page === 'register' && <img className="success-logo" src={logo} alt="" width="44" height="44" />}
            </h2>
            <p className="intro-description">
              نقطة التقاء سكناتك الموثوقة، شريك السكن المناسب، والخدمات القريبة من حرم جامعتك في مكان واحد سريع وواضح.
            </p>
            <ul className="intro-features">
              <li>
                <span className="feature-icon feature-icon-walk"><img src={walkingIcon} alt="" /></span>
                <div><strong>4 دقايق مشي للحرم</strong><small>مسافات فعلية موثّقة</small></div>
              </li>
              <li>
                <span className="feature-icon"><img src={roommateIcon} alt="" /></span>
                <div><strong>شريك سكن هادي</strong><small>توافق حسب التخصص والعادات</small></div>
              </li>
              <li>
                <span className="feature-icon"><img src={verifiedHousingIcon} alt="" /></span>
                <div><strong>من <bdi>850 ₪</bdi> بالشهر</strong><small>أسعار واضحة بدون عمولة</small></div>
              </li>
            </ul>
          </div>
        </aside>
        <section className="login-card" aria-labelledby={page === 'login' ? 'login-title' : 'register-title'}>
          <nav className="auth-switch pill-glide" aria-label="الدخول للموقع">
            <a href="/login" aria-current={page === 'login' ? 'page' : undefined}>تسجيل الدخول</a>
            <a href="/register" aria-current={page === 'register' ? 'page' : undefined}>إنشاء حساب جديد</a>
          </nav>
          {children}
        </section>
      </div>
    </main>
  )
}
