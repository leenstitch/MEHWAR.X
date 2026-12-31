import { useEffect, useRef } from 'react'
import './page-sky.css'

const stars = [
  [7, 21], [21, 36], [36, 14], [47, 53], [59, 25], [73, 17],
  [91, 32], [12, 77], [28, 88], [51, 73], [68, 91], [83, 65],
]

export default function PageSky() {
  const sky = useRef(null)

  useEffect(() => {
    const motion = window.matchMedia('(prefers-reduced-motion: no-preference) and (hover: hover)')
    const layer = sky.current
    function move(event) {
      if (!motion.matches || event.pointerType !== 'mouse') return
      const x = (event.clientX / window.innerWidth - 0.5) * 14
      const y = (event.clientY / window.innerHeight - 0.5) * 14
      layer.style.translate = `${x}px ${y}px`
    }
    window.addEventListener('pointermove', move, { passive: true })
    return () => window.removeEventListener('pointermove', move)
  }, [])

  return (
    <div className="page-sky" aria-hidden="true">
      <div className="sky-stars" ref={sky}>
        {stars.map(([x, y], index) => (
          <i key={x} style={{ left: x + '%', top: y + '%', animationDelay: -index * 0.7 + 's' }} />
        ))}
      </div>
      <span className="sky-meteor" />
      <span className="sky-meteor sky-arrow" />
      <span className="sky-meteor sky-gold" />
    </div>
  )
}
