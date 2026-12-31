import { getOptions } from './api.js'

export const universities = [
  { name: 'جامعة النجاح الوطنية', apiName: 'An-Najah National University' },
  { name: 'الجامعة العربية الأمريكية', apiName: 'Arab American University' },
  { name: 'جامعة بيرزيت', apiName: 'Birzeit University' },
]

export function universityName(value) {
  const name = value?.trim().split(/\s+[—–-]\s+/)[0]
  return universities.find(item => item.name === name || item.apiName === name)?.name
}

export function universityChoices(options) {
  return universities.map(({ name }) => ({
    name,
    id: options.find(option => universityName(option.name) === name)?.id,
  }))
}

export async function getUniversities(signal) {
  const options = await getOptions('universities', 'universityId', signal)
  return universityChoices(options)
}
