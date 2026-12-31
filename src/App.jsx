import AddHousingPage from './AddHousingPage.jsx'
import HousingDetailsPage from './HousingDetailsPage.jsx'
import HousingPage, { HousingAccessNotice } from './HousingPage.jsx'
import { housingPublishLink, isHousingDestination, isHousingOwner } from './housingAccess.js'
import HomePage from './HomePage.jsx'
import { logout, restoreSession } from './api.js'
import { useEffect, useState } from 'react'
import AuthLayout from './AuthLayout.jsx'
import PageSky from './PageSky.jsx'
import LoginPage from './LoginPage.jsx'
import RegisterPage from './RegisterPage.jsx'
import RoommatesPage from './RoommatesPage.jsx'
import RoommateForm from './RoommateForm.jsx'
import RoommateDetails from './RoommateDetails.jsx'
import { isStudent, isRoommateDestination } from './roommateData.js'
import { RoommateLayout } from './RoommateUI.jsx'
import './app.css'

const upcomingPages = {
  '/forgot-password': 'استعادة كلمة المرور',
  '/services': 'الخدمات القريبة',
  '/services/new': 'انشر خدمتك',
  '/terms': 'الشروط',
  '/privacy': 'سياسة الخصوصية',
}

export default function App() {
  const [path, setPath] = useState(() => window.location.pathname.replace(/\/$/, ''))

  const [user, setUser] = useState(null)
  const [checkingSession, setCheckingSession] = useState(true)
  const destination = path + window.location.search
  const privateHousingPage = path === '/housing/new'
  const privateRoommatePage = path === '/roommates/new' ||
    (path === '/roommates' && new URLSearchParams(window.location.search).get('view') === 'mine')

  useEffect(() => {
    restoreSession().then((user) => {
      if (user) setUser(user)
    }).catch(() => {
      // An unavailable API should not prevent browsing as a guest.
    }).finally(() => setCheckingSession(false))
  }, [])

  useEffect(() => {
    if ((!privateHousingPage && !privateRoommatePage) || checkingSession || user) return
    const loginUrl = privateHousingPage
      ? housingPublishLink(null, isHousingDestination(destination) ? destination : '/housing/new')
      : '/login?returnTo=' + encodeURIComponent(isRoommateDestination(destination) ? destination : '/roommates/new')
    window.history.replaceState(null, '', loginUrl)
    setPath('/login')
  }, [privateHousingPage, privateRoommatePage, checkingSession, user, destination])

  useEffect(() => {
    function syncPath() {
      setPath(window.location.pathname.replace(/\/$/, ''))
    }

    window.addEventListener('popstate', syncPath)
    return () => window.removeEventListener('popstate', syncPath)
  }, [])

  function handleAuthLink(event) {
    if (event.defaultPrevented || event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return

    const href = event.target.closest('a')?.getAttribute('href')
    if (href !== '/login' && href !== '/register') return

    event.preventDefault()
    if (path === href) return

    window.history.pushState(null, '', href)
    setPath(href)
  }

  function handleAuthenticated(user, destination) {
    setUser(user)
    if (destination) {
      window.history.replaceState(null, '', destination)
      setPath(window.location.pathname.replace(/\/$/, ''))
    }
  }

  async function handleLogout() {
    await logout()
    setUser(null)
  }

  if (path === '') return <HomePage user={user} onLogout={handleLogout} />
  if (path === '/housing') return <HousingPage user={user} onLogout={handleLogout} />
  if (privateHousingPage) {
    if (checkingSession || !isHousingOwner(user)) {
      return <HousingAccessNotice user={user} onLogout={handleLogout} checkingSession={checkingSession} />
    }
    return <AddHousingPage user={user} onLogout={handleLogout} />
  }
  if (path === '/housing/details') return <HousingDetailsPage user={user} onLogout={handleLogout} />
  if (privateRoommatePage && !isStudent(user)) {
    return <RoommateLayout user={user} onLogout={handleLogout}>
      <div className="home-container rm-results">
        {user ? <div className="rm-panel rm-empty">
          <h2>إدارة إعلانات الشركاء للطلاب فقط</h2>
          <p>سجّل خروج من حسابك الحالي وادخل بحساب طالب عشان تنشر أو تعدّل إعلان شريك.</p>
          <a href="/roommates">الرجوع لإعلانات الشركاء</a>
        </div> : <p role="status">{checkingSession ? 'عم نتحقق من حسابك…' : 'عم نحوّلك لتسجيل الدخول…'}</p>}
      </div>
    </RoommateLayout>
  }
  if (path === '/roommates') return <RoommatesPage user={user} onLogout={handleLogout} />
  if (path === '/roommates/new') return <RoommateForm user={user} onLogout={handleLogout} />
  if (path === '/roommates/details') return <RoommateDetails user={user} onLogout={handleLogout} />

  const pageTitle = upcomingPages[path]

  if (pageTitle) {
    return (
      <main className="upcoming" data-theme={localStorage.getItem('mehwar-theme')}>
        <PageSky />
        <h1>{pageTitle}</h1>
        <p>قريباً</p>
        <a href="/">الرجوع للرئيسية</a>
      </main>
    )
  }

  const page = path === '/register' ? 'register' : 'login'

  return (
    <AuthLayout page={page} onAuthLink={handleAuthLink}>
      <div className="auth-panel" hidden={page !== 'login'}>
        <LoginPage onAuthenticated={handleAuthenticated} />
      </div>
      <div className="auth-panel" hidden={page !== 'register'}>
        <RegisterPage onAuthenticated={handleAuthenticated} />
      </div>
    </AuthLayout>
  )
}
