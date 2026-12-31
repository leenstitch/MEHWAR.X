import { useEffect, useState } from 'react'

export default function SkeletonHandoff({ loading, skeleton, children }) {
  const [showSkeleton, setShowSkeleton] = useState(loading)

  useEffect(() => {
    if (loading) setShowSkeleton(true)
    else if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) setShowSkeleton(false)
  }, [loading])

  return <div className="skeleton-handoff">
    {!loading && <div className={showSkeleton ? 'skeleton-results' : undefined}>{children}</div>}
    {(loading || showSkeleton) && <div
      className={loading ? undefined : 'skeleton-exit'}
      aria-hidden="true"
      onAnimationEnd={event => {
        if (event.target === event.currentTarget && !loading) setShowSkeleton(false)
      }}
    >{skeleton}</div>}
  </div>
}

export function ListingSkeleton({ count, grid }) {
  return <div className={grid}>
    {Array.from({ length: count }, (_, index) => (
      <div className="catalog-skeleton" key={index}>
        <div className="skeleton-photo" />
        <div className="skeleton-body">
          <div className="skeleton-tags"><span /><span /></div>
          <div className="skeleton-title" />
          <div className="skeleton-price" />
          <div className="skeleton-description" />
          <div className="skeleton-meta" />
          <div className="skeleton-actions"><span /><span /></div>
        </div>
      </div>
    ))}
  </div>
}
