import { getOptions } from './api.js'
import { universityChoices, universityName } from './universities.js'

export const seeking = 'بدوّر على سكن'
export const offering = 'عندي سكن'

export function isStudent(user) {
  return user?.role?.toLowerCase() === 'student'
}

export function roommatePublishLink(user, type) {
  const destination = '/roommates/new' + (type ? '?type=' + (type === offering ? 'have' : 'seek') : '')
  return user ? destination : '/login?returnTo=' + encodeURIComponent(destination)
}

export function isRoommateDestination(path) {
  return /^\/roommates\/new(?:\?(?:type=(?:seek|have)|edit=\d+))?$/.test(path)
    || path === '/roommates?view=mine'
}
export const years = ['أولى', 'ثانية', 'ثالثة', 'رابعة', 'خامسة', 'سادسة', 'سابعة']
export const habits = [
  ['النوم', 'بنام بدري', 'بسهر'],
  ['التدخين', 'غير مدخّن', 'مدخّن'],
  ['الأجواء', 'هادي', 'اجتماعي'],
  ['النظافة', 'مرتب', 'عادي'],
  ['الدراسة', 'هدوء للدراسة', 'بدرس بالمكتبة'],
  ['الأكل', 'بطبخ', 'بطلب أكل'],
  ['الضيوف', 'بدون ضيوف', 'ضيوف أحياناً'],
]
export const bills = ['فواتير', 'إنترنت', 'مي', 'تدفئة']

export function exceedsCapacity(item) {
  return item.type === offering && item.residents + item.roommatesNeeded > item.capacity
}

export async function getRoommateOptions(signal) {
  const [cities, universities] = await Promise.all([
    getOptions('cities', 'cityId', signal), getOptions('universities', 'universityId', signal),
  ])
  return {
    cities: cities.map(option => ({ ...option, name: option.name === 'Jenin' ? 'جنين' : option.name })),
    universities: universities.map(option => ({ ...option, name: universityName(option.name) ?? option.name })),
  }
}

export function roommateChoices(options) {
  const cities = ['نابلس', 'جنين']
  return {
    universities: universityChoices(options.universities),
    cities: cities.map(name => ({ name, id: options.cities.find(item => item.name === name)?.id })),
  }
}

export function optionName(options, id) {
  return options.find((option) => option.id === Number(id))?.name ?? ''
}

export function priceText(item) {
  return item.minPrice && item.minPrice !== item.monthlyPrice
    ? item.minPrice + ' – ' + item.monthlyPrice : item.monthlyPrice
}

export function partnerCount(count) {
  if (count === 1) return 'شريك واحد'
  if (count === 2) return 'شريكين'
  return count + ' شركاء'
}

export function studentName(item) {
  return item.title?.split(' · ')[1] || item.title
}

// The shared housing API only has one price and one free-text field for additional preferences.
export function toRequest(item) {
  const extra = {
    minPrice: item.type === seeking ? item.minPrice : undefined,
    date: item.date, room: item.room, capacity: item.capacity, residents: item.residents,
    area: item.area, bills: item.bills, lifestyle: item.lifestyle, splitBills: item.splitBills,
    notes: item.notes,
  }
  return {
    title: item.title || item.type + ' · ' + item.name,
    cityId: Number(item.cityId) || null, universityId: Number(item.universityId) || null,
    generalAddress: item.address?.trim() || null, detailedAddress: item.detailedAddress || item.address?.trim() || null,
    monthlyPrice: Number(item.monthlyPrice), genderType: Number(item.genderType) || null,
    major: item.major?.trim() || null, studyYear: Number(item.studyYear) || null,
    roommatesNeeded: Number(item.roommatesNeeded), roommateDescription: item.bio?.trim() || null,
    sleepsEarly: item.lifestyle?.[0] ? item.lifestyle[0] === habits[0][1] : null,
    isSmoker: item.lifestyle?.[1] ? item.lifestyle[1] === habits[1][2] : null,
    otherHabits: JSON.stringify(extra), contactPhone: item.phone || null,
  }
}

export function fromResponse(data) {
  const item = data.summary
  const type = item.title?.startsWith(offering) ? offering : seeking
  let extra = {}
  if (data.otherHabits) {
    try {
      extra = JSON.parse(data.otherHabits)
      if (!Array.isArray(extra?.lifestyle)) extra = { notes: data.otherHabits }
    } catch {
      extra = { notes: data.otherHabits }
    }
  }
  const lifestyle = habits.map(([, first, second], index) => {
    const value = extra.lifestyle?.[index]
    return value === first || value === second ? value : ''
  })
  if (item.sleepsEarly != null) lifestyle[0] = habits[0][item.sleepsEarly ? 1 : 2]
  if (item.isSmoker != null) lifestyle[1] = habits[1][item.isSmoker ? 2 : 1]
  return {
    ...item, type, name: studentName(item), address: item.generalAddress, detailedAddress: data.detailedAddress,
    phone: data.contactPhone, bio: data.roommateDescription, lifestyle,
    minPrice: extra.minPrice, date: extra.date, room: extra.room,
    capacity: extra.capacity, residents: extra.residents, area: extra.area,
    bills: bills.filter((name) => extra.bills?.includes(name)), splitBills: extra.splitBills, notes: extra.notes,
  }
}
