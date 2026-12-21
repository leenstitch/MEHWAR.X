import AddHousingPage from './AddHousingPage.jsx'
import HousingDetailsPage from './HousingDetailsPage.jsx'
import HousingPage from './HousingPage.jsx'
import HomePage from './HomePage.jsx'
import { logout, restoreSession } from './api.js'
import { useEffect, useState } from 'react'
import AuthLayout from './AuthLayout.jsx'
import LoginPage from './LoginPage.jsx'
import RegisterPage from './RegisterPage.jsx'
import './app.css'

const upcomingPages = {
  '/forgot-password': 'استعادة كلمة المرور',
  '/roommates': 'شريك السكن',
  '/services': 'الخدمات القريبة',
  '/services/new': 'انشر خدمتك',
  '/terms': 'الشروط',
  '/privacy': 'سياسة الخصوصية',
}

export default function App() {
  const [path, setPath] = useState(() => window.location.pathname.replace(/\/$/, ''))

  const [user, setUser] = useState(null)

  useEffect(() => {
    restoreSession().then((user) => {
      if (user) setUser(user)
    }).catch(() => {
      // An unavailable API should not prevent browsing as a guest.
    })
  }, [])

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
      setPath(destination === '/' ? '' : destination)
    }
  }

  async function handleLogout() {
    await logout()
    setUser(null)
  }

  if (path === '') return <HomePage user={user} onLogout={handleLogout} />
  if (path === '/housing') return <HousingPage user={user} onLogout={handleLogout} />
  if (path === '/housing/new') return <AddHousingPage user={user} onLogout={handleLogout} />
  if (path === '/housing/details') return <HousingDetailsPage user={user} onLogout={handleLogout} />

  const pageTitle = upcomingPages[path]

  if (pageTitle) {
    return (
      <main className="upcoming" data-theme={localStorage.getItem('mehwar-theme')}>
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
