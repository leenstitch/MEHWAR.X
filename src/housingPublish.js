import { authenticatedRequest, getOptions, safeId } from './api.js'
import { getUniversities, universityName } from './universities.js'

const housingPath = '/api/v1/housing'
export const housingTypes = { 'استوديو': 1, 'غرفة': 2, 'شقة مشتركة': 3 }
const amenities = {
  'ماء': 1, 'كهرباء': 2, 'إنترنت': 3, 'بويلر': 4, 'نظام تكييف': 5, 'تدفئة': 6,
  'شاشة تلفاز': 7, 'مقاعد جلوس': 8, 'شرفة': 9,
  'ثلاجة': 10, 'غسالة': 11, 'فرن كهربائي': 12, 'ميكروويف': 13,
  'طباخ غاز': 14, 'طاولة طعام': 15, 'أدوات مطبخ': 16,
  'توستر': 21, 'كراسي': 22, 'حمام شمسي': 23, 'طاولة وسط': 24,
}
const aliases = { 'برندة': 'شرفة', 'مايكروويف': 'ميكروويف', 'غاز طبخ': 'طباخ غاز' }
const amenityId = (name) => amenities[aliases[name] ?? name]
export const generalHousingEquipment = Object.keys(amenities).filter((name) => amenities[name] < 10 || amenities[name] >= 23)
export const kitchenHousingEquipment = Object.keys(amenities).filter((name) => amenities[name] >= 10 && amenities[name] <= 22)
export function isKitchenHousingEquipment(name) {
  return kitchenHousingEquipment.includes(aliases[name] ?? name)
}
async function basicsPayload(fields) {
  const [cities, universities] = await Promise.all([
    getOptions('cities', 'cityId'), getUniversities(),
  ])
  const cityName = fields.city === 'جنين' ? 'Jenin' : fields.city
  const cityId = cities.find(({ name }) => name === cityName)?.id
  const universityId = universities.find(({ name }) => name === universityName(fields.university))?.id
  if (!cityId || !universityId) throw new Error('ارجع لخطوة الأساسيات وتأكد إنك اخترت المدينة والجامعة من الخيارات.')

  const included = fields.amenities ?? []
  return {
    title: fields.title?.trim(), cityId, universityId, housingTypeId: housingTypes[fields.housingType],
    generalAddress: fields.address?.trim(), walkingMinutesToUniversity: fields.walkingMinutes || null,
    genderType: fields.gender === 'طالبات' ? 2 : 1, isFurnished: fields.furnished === 'مفروش',
    availableFrom: fields.availableDate ? `${fields.availableDate}T00:00:00Z` : null,
    includesBills: included.includes('فواتير'), includesInternet: included.includes('إنترنت'),
    includesWater: included.includes('مي'), includesHeating: included.includes('تدفئة'),
  }
}

export function getCurrentHousingDraft(signal) {
  return authenticatedRequest(`${housingPath}/drafts/current`, { signal })
}

export async function getHousingDraft(id, signal) {
  return authenticatedRequest(`${housingPath}/${safeId(id)}/draft`, { signal })
}

export async function uploadHousingImages(id, photos) {
  const files = new FormData()
  for (const photo of photos) files.append('files', photo)
  return authenticatedRequest(`${housingPath}/${safeId(id)}/images`, { method: 'POST', body: files })
}

export async function deleteHousingImage(id, imageId) {
  return authenticatedRequest(`${housingPath}/${safeId(id)}/images/${safeId(imageId)}`, { method: 'DELETE' })
}

export async function orderHousingImages(id, imageIds) {
  return authenticatedRequest(`${housingPath}/${safeId(id)}/images/order`, { method: 'PUT', body: { imageIds, coverImageId: imageIds[0] } })
}

export function sortHousingImages(images) {
  return [...images].sort((a, b) => Number(b.isCover) - Number(a.isCover) || a.displayOrder - b.displayOrder)
}

export function housingRooms(rooms) {
  return rooms.map((room) => ({
    name: room.roomName, monthlyPrice: room.monthlyPrice || '',
    capacity: room.capacity ?? 1, available: room.availableSpots ?? 0, full: room.isReservedAsWhole,
    furniture: { 'سرير': room.bedsCount, 'خزانة ملابس': room.wardrobesCount, 'مكتب دراسة': room.desksCount, 'كرسي مكتب': room.deskChairsCount, 'علاقة ملابس': room.clothesRacksCount, 'كومادينة': room.nightstandsCount },
    features: [
      [room.hasWindow, 'نافذة'], [room.hasBalcony, 'شرفة'], [room.hasAC, 'تكييف'],
      [room.hasPrivateBathroom, 'حمام خاص'], [room.hasHeating, 'تدفئة'],
    ].filter(([enabled]) => enabled).map(([, label]) => label),
  }))
}

export async function restoreHousingDraft(signal) {
  const draft = await getCurrentHousingDraft(signal)
  if (!draft) return null
  const [cities, universities] = await Promise.all([
    getOptions('cities', 'cityId', signal), getUniversities(signal),
  ])
  const basics = draft.basics
  const building = draft.building ?? {}
  const city = cities.find(({ id }) => id === basics.cityId)?.name
  const selected = (options) => options.filter((name) => draft.amenityIds.includes(amenities[name]))
  const flags = (entries) => entries.filter(([enabled]) => enabled).map(([, label]) => label)
  return {
    housingId: draft.housingId,
    step: !draft.progress.buildingDone ? 1 : !draft.progress.roomsDone || draft.rooms.some(room => !room.monthlyPrice) ? 2 : !draft.progress.amenitiesDone ? 3 : 4,
    fields: {
      title: basics.title, city: city === 'Jenin' ? 'جنين' : city,
      university: universities.find(({ id }) => id === basics.universityId)?.name,
      housingType: Object.keys(housingTypes).find((name) => housingTypes[name] === basics.housingTypeId),
      address: basics.generalAddress, walkingMinutes: basics.walkingMinutesToUniversity ?? 7,
      gender: basics.genderType === 2 ? 'طالبات' : 'طلاب', furnished: basics.isFurnished ? 'مفروش' : 'غير مفروش',
      availableDate: basics.availableFrom?.slice(0, 10),
      amenities: flags([[basics.includesBills, 'فواتير'], [basics.includesInternet, 'إنترنت'], [basics.includesWater, 'مي'], [basics.includesHeating, 'تدفئة']]),
      yearBuilt: building.yearBuilt, area: building.areaSqm, floor: building.unitFloorNumber,
      buildingFloors: building.buildingFloorsCount, units: building.buildingApartmentsCount,
      bathrooms: building.bathroomsCount, livingRooms: building.livingRoomsCount,
      buildingFeatures: flags([[building.hasElevator, 'مصعد'], [building.hasParking, 'موقف سيارات'], [building.hasSecurity, 'خدمة أمن']]),
      generalFeatures: selected(generalHousingEquipment), kitchenFeatures: selected(kitchenHousingEquipment),
      rules: draft.notes ?? '', phone: draft.contactPhone ?? '',
    },
    rooms: housingRooms(draft.rooms),
    photos: sortHousingImages(draft.images),
  }
}

export async function saveHousingStage({ fields, rooms, housingId }, step) {
  const put = (section, body) => authenticatedRequest(`${housingPath}/${safeId(housingId)}/${section}`, { method: 'PUT', body })
  if (step === 0) {
    const basics = await basicsPayload(fields)
    if (housingId) return put('basics', basics)
    const current = await getCurrentHousingDraft()
    if (current) return authenticatedRequest(`${housingPath}/${safeId(current.housingId)}/basics`, { method: 'PUT', body: basics })
    return authenticatedRequest(housingPath, { method: 'POST', body: basics })
  }
  if (!housingId) throw new Error('ارجع للأساسيات واحفظها أولاً.')
  if (step === 1) {
    if (fields.buildingFloors && fields.floor > fields.buildingFloors) throw new Error('رقم الطابق لازم يكون أقل من عدد طوابق العمارة أو يساويه.')
    const features = fields.buildingFeatures ?? []
    return put('building', {
      yearBuilt: Number(fields.yearBuilt) || null, areaSqm: Number(fields.area),
      unitFloorNumber: fields.floor ?? 0, bathroomsCount: fields.bathrooms ?? 0,
      buildingFloorsCount: fields.buildingFloors || null, buildingApartmentsCount: fields.units || null,
      livingRoomsCount: fields.livingRooms ?? 0, hasElevator: features.includes('مصعد'),
      hasParking: features.includes('موقف سيارات'), hasSecurity: features.includes('خدمة أمن'),
    })
  }
  if (step === 2) {
    const roomInputs = rooms.map(({ name, monthlyPrice, capacity, available, full, furniture, features }, index) => ({
      roomName: name || `غرفة ${index + 1}`, capacity, monthlyPrice: Number(monthlyPrice),
      availableSpots: full ? 0 : available, isReservedAsWhole: full,
      bedsCount: furniture['سرير'] ?? 0, wardrobesCount: furniture['خزانة ملابس'] ?? 0,
      desksCount: furniture['مكتب دراسة'] ?? 0, deskChairsCount: furniture['كرسي مكتب'] ?? 0,
      clothesRacksCount: furniture['علاقة ملابس'] ?? 0, hasWindow: features.includes('نافذة'),
      nightstandsCount: furniture['كومادينة'] ?? 0,
      hasPrivateBathroom: features.includes('حمام خاص'), hasBalcony: features.includes('شرفة'),
      hasAC: features.includes('تكييف'), hasHeating: features.includes('تدفئة'),
    }))
    for (const room of roomInputs) {
      if (!(room.monthlyPrice >= 1 && room.monthlyPrice <= 100000)) {
        throw new Error(`أدخل سعر الطالب في ${room.roomName} بين 1 و100,000 شيكل بالشهر.`)
      }
      if (!Number.isInteger(room.availableSpots) || room.availableSpots < 0 || room.availableSpots > room.capacity) {
        throw new Error(`حدّد عدد الأماكن المتاحة في ${room.roomName} من 0 إلى ${room.capacity}.`)
      }
    }
    const result = await put('rooms', { rooms: roomInputs })
    if (roomInputs.some((room) => room.nightstandsCount > 0)) {
      const saved = await getHousingDraft(housingId)
      if (roomInputs.some((room, index) => room.nightstandsCount !== (saved.rooms[index]?.nightstandsCount ?? 0))) {
        throw new Error('السيرفر ما حفظ عدد الكومادينات. تأكدوا إن تحديث الباك منشور.')
      }
    }
    return result
  }
  const equipment = [...(fields.generalFeatures ?? []), ...(fields.kitchenFeatures ?? [])]
  const unknown = equipment.filter((name) => !amenityId(name))
  if (unknown.length) throw new Error(`التجهيزات التالية غير مدعومة حالياً: ${unknown.join('، ')}.`)
  return put('amenities', { amenityIds: [...new Set(equipment.map(amenityId))], notes: fields.rules || null })
}

export async function publishHousing({ photos, housingId }, phone, rememberPhotos) {
  if (!housingId) throw new Error('احفظ الأساسيات أولاً.')
  const path = `${housingPath}/${safeId(housingId)}`
  const serverDraft = await getCurrentHousingDraft()
  if (serverDraft?.housingId !== housingId) {
    const existing = await authenticatedRequest(path)
    if (existing.isOwner && existing.status === 1) return existing
    throw new Error('تعذّر تأكيد المسودة الحالية. افتح نموذج إضافة السكن من جديد.')
  }
  const put = (section, body) => authenticatedRequest(`${path}/${section}`, { method: 'PUT', body })
  let progress
  try {
    progress = await put('contact', { phone })
  } catch (error) {
    const errors = error.validation?.Phone ?? error.validation?.phone ?? []
    const legacyPhoneValidation = error.status === 400 && errors.some((message) => message.includes('^0?5[69]'))
    if (!legacyPhoneValidation) throw error
    if (!phone.startsWith('+970')) throw new Error('السيرفر الحالي لسه ما بقبل مقدمة +972. جرّب بعد تحديث الباك.')
    progress = await put('contact', { phone: `0${phone.slice(4)}` })
  }

  const newPhotos = photos.filter((photo) => !photo.imageId)
  if (newPhotos.some((photo) => photo.size > 5 * 1024 * 1024)) throw new Error('حجم الصورة الواحدة لازم ما يتجاوز 5 ميغابايت.')
  let uploaded = []
  const existing = serverDraft.images.filter((image) => photos.some((photo) => photo.imageId === image.imageId))
  for (const image of serverDraft.images.filter((image) => !existing.includes(image))) {
    progress = await deleteHousingImage(housingId, image.imageId)
  }
  if (newPhotos.length) {
    uploaded = await uploadHousingImages(housingId, newPhotos)
  }
  let nextUpload = 0
  const serverPhotos = photos.map((photo) => photo.imageId ? photo : uploaded[nextUpload++])
  rememberPhotos(serverPhotos)
  const imageIds = serverPhotos.map((photo) => photo.imageId)
  const originalIds = sortHousingImages(serverDraft.images).map((image) => image.imageId)
  if (imageIds.length !== originalIds.length || imageIds.some((id, index) => id !== originalIds[index])) {
    progress = await orderHousingImages(housingId, imageIds)
  }
  if (!progress.canSubmit) throw new Error('راجع العمارة والغرف والصورة ورقم التواصل قبل النشر.')
  return authenticatedRequest(`${path}/submit`, { method: 'POST' })
}
