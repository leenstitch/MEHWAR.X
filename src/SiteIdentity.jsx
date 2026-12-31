import { useState } from 'react'
import logo from './assets/mehwar-logo.jpg'
import sunIcon from './assets/ui-sun.svg'
import moonIcon from './assets/ui-moon.svg'

export function UiIcon({ icon, className = '' }) {
  return <span aria-hidden="true" className={`ui-icon ${className}`} style={{ maskImage: `url("${icon}")` }} />
}

export function useTheme() {
  const [theme, setTheme] = useState(() =>
    localStorage.getItem('mehwar-theme') === 'dark' ? 'dark' : 'light',
  )

  function changeTheme() {
    const nextTheme = theme === 'dark' ? 'light' : 'dark'
    setTheme(nextTheme)
    localStorage.setItem('mehwar-theme', nextTheme)
  }

  return { theme, changeTheme }
}

export function Brand({ orbit = false }) {
  return (
    <a className="brand" href="/" aria-label="محوَر إكس، الصفحة الرئيسية">
      <span className="brand-mark">
        <img src={logo} alt="" width="44" height="44" />
        {orbit && <span className="brand-orbit" aria-hidden="true"><i /><i /><i /></span>}
      </span>
      <span>محوَر إكس<small dir="ltr">MEHWAR.X</small></span>
    </a>
  )
}

export function ThemeButton({ theme, onChange }) {
  const label = theme === 'dark' ? 'الوضع الفاتح' : 'الوضع الداكن'
  return (
    <button className="theme-button nav-theme-toggle" type="button" data-toggle onClick={onChange} aria-label={label} data-tooltip={label}>
      <UiIcon icon={theme === 'dark' ? sunIcon : moonIcon} />
    </button>
  )
}
