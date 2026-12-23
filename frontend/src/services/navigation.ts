import type { Product, Screen } from '../types/product'

export interface AppRoute {
  screen: Screen
  category?: string
  product?: Product
}

export function slugify(value: string) {
  return value
    .trim()
    .toLowerCase()
    .replace(/[^a-z0-9]+/g, '-')
    .replace(/^-|-$/g, '')
}

export function getScreenPath(
  screen: Screen,
  category: string,
  productId: string,
) {
  switch (screen) {
    case 'splash':
      return '/'
    case 'home':
      return '/home'
    case 'category':
      return `/collections/${slugify(category)}`
    case 'product':
      return `/products/${encodeURIComponent(productId)}`
    case 'design-composer':
      return '/design/customize'
    case 'camera-setup':
      return '/measurements/method'
    case 'camera-guide':
      return '/measurements/camera'
    case 'measurements':
      return '/measurements/enter'
    case 'measurement-review':
      return '/measurements/review'
    case 'measurement-preview':
      return '/measurements/preview'
    case 'tailor':
      return '/tailor/request'
    case 'standard':
      return '/standard-fit'
    case 'bag':
      return '/bag'
    case 'design':
      return '/design-journal'
    case 'favorites':
      return '/favorites'
  }
}

export function resolveAppRoute(
  pathname: string,
  categories: string[],
  products: Product[],
): AppRoute {
  const normalizedPath = pathname.replace(/\/+$/, '') || '/'
  if (normalizedPath === '/') return { screen: 'splash' }
  if (normalizedPath === '/home') return { screen: 'home' }

  const collectionMatch = normalizedPath.match(/^\/collections\/([^/]+)$/)
  if (collectionMatch) {
    const category = categories.find((item) => slugify(item) === collectionMatch[1])
    return category
      ? { screen: 'category', category }
      : { screen: 'category', category: categories[0] }
  }

  const productMatch = normalizedPath.match(/^\/products\/([^/]+)$/)
  if (productMatch) {
    const productId = decodeURIComponent(productMatch[1])
    const product = products.find((item) => item.id === productId)
    return product
      ? { screen: 'product', category: product.category, product }
      : { screen: 'home' }
  }

  const staticRoutes: Record<string, Screen> = {
    '/design/customize': 'design-composer',
    '/measurements/method': 'camera-setup',
    '/measurements/camera': 'camera-setup',
    '/measurements/enter': 'measurements',
    '/measurements/review': 'measurement-review',
    '/measurements/preview': 'measurement-preview',
    '/tailor/request': 'tailor',
    '/standard-fit': 'standard',
    '/bag': 'bag',
    '/design-journal': 'design',
    '/favorites': 'favorites',
  }

  return { screen: staticRoutes[normalizedPath] ?? 'home' }
}
