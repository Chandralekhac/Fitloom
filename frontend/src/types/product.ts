export type Screen =
  | 'splash'
  | 'home'
  | 'category'
  | 'product'
  | 'design-composer'
  | 'camera-setup'
  | 'camera-guide'
  | 'measurements'
  | 'measurement-review'
  | 'measurement-preview'
  | 'tailor'
  | 'standard'
  | 'bag'
  | 'design'
  | 'favorites'

export interface Product {
  id: string
  name: string
  category: string
  price: string
  description: string
  colors: string[]
  referenceStatus?: 'illustration-placeholder' | 'licensed-photo' | 'user-provided-image'
  imageUrl?: string
  imageSource?: string
  imageAttribution?: string
  imageLicense?: string
  imageLicenseUrl?: string
  additionalImages?: ProductReferenceImage[]
}

export interface ProductReferenceImage {
  url: string
  source: string
  attribution: string
  license: string
  licenseUrl: string
}

export interface CartItem {
  product: Product
  size: string
  quantity: number
}

export interface MeasurementValues {
  chest: string
  waist: string
  hips: string
  shoulder: string
  arm: string
  blouseLength: string
  skirtLength: string
}

export interface MeasurementSet {
  // Canonical values are always centimetres; unit controls only the form display.
  values: MeasurementValues
  unit: 'cm' | 'in'
}
