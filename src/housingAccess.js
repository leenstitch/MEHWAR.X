export function isHousingOwner(user) {
  return user?.role?.toLowerCase() === 'housingowner'
}

export function isHousingDestination(path) {
  return /^\/housing\/new(?:\?edit=\d+)?$/.test(path)
}

export function housingPublishLink(user, destination = '/housing/new') {
  if (isHousingOwner(user)) return destination
  return '/login?returnTo=' + encodeURIComponent(destination)
}
