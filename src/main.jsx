import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import App from './App.jsx'

const root = document.getElementById('root')
const motion = window.matchMedia('(prefers-reduced-motion: no-preference)')

const magneticButtons = '.home-button.primary:not(:disabled), .submit-button:not(:disabled)'
let activeButton = null
let buttonCenter = null

function resetButton() {
  if (!activeButton) return
  activeButton.style.removeProperty('translate')
  activeButton = null
  buttonCenter = null
}

const fillButtons = 'button, .home-button, .submit-button, .guest-link, [role="button"]'

function animateFill(event) {
  if (event.pointerType !== 'mouse' || !motion.matches) return
  const button = event.target.closest(fillButtons)
  if (!button || button.matches(':disabled, [aria-disabled="true"]') || button.contains(event.relatedTarget)) return

  const entering = event.type === 'pointerover'
  if (entering) {
    const rect = button.getBoundingClientRect()
    button.style.setProperty('--fill-x', `${event.clientX - rect.left}px`)
    button.style.setProperty('--fill-y', `${event.clientY - rect.top}px`)
  }

  const start = getComputedStyle(button).getPropertyValue('--fill-radius')
  const end = entering ? '100%' : '0%'
  button.style.setProperty('--fill-radius', end)
  button.animate(
    [{ '--fill-radius': start }, { '--fill-radius': end }],
    { duration: entering ? 380 : 280, easing: 'ease-out' },
  )
}

root.addEventListener('pointerover', animateFill)
root.addEventListener('pointerout', animateFill)

root.addEventListener('pointermove', (event) => {
  if (event.pointerType !== 'mouse' || !motion.matches || event.buttons) return resetButton()

  const button = event.target.closest(magneticButtons)
  if (button !== activeButton) resetButton()
  if (!button) return

  if (!buttonCenter) {
    const rect = button.getBoundingClientRect()
    // إذا رجع الماوس قبل انتهاء الحركة، احسب المركز بدون الإزاحة الحالية.
    const [x, y] = getComputedStyle(button).translate.split(' ').map(parseFloat)
    buttonCenter = {
      x: rect.left + rect.width / 2 - (x || 0),
      y: rect.top + rect.height / 2 - (y || 0),
    }
    activeButton = button
  }
  const dx = event.clientX - buttonCenter.x
  const dy = event.clientY - buttonCenter.y
  const offsetX = Math.max(-6, Math.min(6, dx * 0.12))
  const offsetY = Math.max(-4, Math.min(4, dy * 0.16))
  button.style.translate = `${offsetX}px ${offsetY}px`
})

root.addEventListener('pointerleave', resetButton)
root.addEventListener('pointerdown', resetButton)
window.addEventListener('scroll', resetButton, true)
window.addEventListener('resize', resetButton)
window.addEventListener('blur', resetButton)
motion.addEventListener('change', resetButton)

let tiltedCard = null
let lastMove = null
let tiltTimer

function resetTilt() {
  clearTimeout(tiltTimer)
  tiltedCard?.style.removeProperty('--tilt-x')
  tiltedCard?.style.removeProperty('--tilt-y')
  tiltedCard = null
  lastMove = null
}

root.addEventListener('pointermove', (event) => {
  if (event.pointerType !== 'mouse' || !motion.matches || event.buttons) return resetTilt()
  const card = event.target.closest('[data-tilt]')
  if (card !== tiltedCard) resetTilt()
  if (!card) return

  if (lastMove) {
    const elapsed = Math.max(8, event.timeStamp - lastMove.time)
    // سرعة المؤشر بالبكسل لكل ملّي ثانية، والميل محدود بدرجتين.
    const tilt = distance => Math.max(-2, Math.min(2, distance / elapsed))
    card.style.setProperty('--tilt-x', `${-tilt(event.clientY - lastMove.y)}deg`)
    card.style.setProperty('--tilt-y', `${tilt(event.clientX - lastMove.x)}deg`)
  }
  tiltedCard = card
  lastMove = { x: event.clientX, y: event.clientY, time: event.timeStamp }
  clearTimeout(tiltTimer)
  tiltTimer = setTimeout(resetTilt, 100)
})

root.addEventListener('pointerleave', resetTilt)
root.addEventListener('pointerdown', resetTilt)
window.addEventListener('blur', resetTilt)
motion.addEventListener('change', resetTilt)

root.addEventListener('click', (event) => {
  if (!motion.matches) return

  const control = event.target.closest(
    'button[aria-pressed], button[data-toggle], .password-field button, input[type="checkbox"], input[type="radio"]',
  )
  if (!control || control.matches(':disabled, .save-button') || control.closest('.pill-glide')) return

  // حرّك بطاقة الخيار إذا كان حقل الاختيار مخفياً.
  const target = control.closest('.role-option, label[data-selected]') || control
  target.animate([
    { scale: '1' },
    { scale: '1.04 0.87', offset: 0.32 },
    { scale: '0.99 1.04', offset: 0.68 },
    { scale: '1' },
  ], { duration: 260, easing: 'ease-out' })
})

createRoot(root).render(
  <StrictMode>
    <App />
  </StrictMode>,
)
