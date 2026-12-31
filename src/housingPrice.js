export function housingPrice({ monthlyPrice, maxMonthlyPrice }) {
  const low = Number(monthlyPrice)
  const high = Number(maxMonthlyPrice)
  if (!(low > 0)) return ''
  return high > low ? `${low} – ${high} ₪` : `${low} ₪`
}

export function roomPriceRange(rooms) {
  const prices = rooms.map(room => Number(room.monthlyPrice)).filter(price => price >= 1 && price <= 100000)
  if (!prices.length) return ''
  return housingPrice({ monthlyPrice: Math.min(...prices), maxMonthlyPrice: Math.max(...prices) })
}
