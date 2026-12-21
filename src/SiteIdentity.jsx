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

export function Brand() {
  return (
    <a className="brand" href="/" aria-label="محوَر إكس، الصفحة الرئيسية">
      <img src={logo} alt="" width="44" height="44" />
      <span>محوَر إكس<small dir="ltr">MEHWAR.X</small></span>
    </a>
  )
}

export function ThemeButton({ theme, onChange, iconOnly = false }) {
  const label = theme === 'dark' ? 'الوضع الفاتح' : 'الوضع الداكن'
  return (
    <button className={iconOnly ? 'theme-button nav-theme-toggle' : 'theme-button'} type="button" onClick={onChange} aria-label={iconOnly ? label : undefined} data-tooltip={iconOnly ? label : undefined}>
      <UiIcon icon={theme === 'dark' ? sunIcon : moonIcon} />
      {!iconOnly && label}
    </button>
  )
}
