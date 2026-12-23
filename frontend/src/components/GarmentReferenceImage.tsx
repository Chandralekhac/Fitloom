import { GarmentArt } from './GarmentArt'
import type { Product } from '../types/product'

interface GarmentReferenceImageProps {
  product: Product
  variant?: number
  className?: string
  imageUrlOverride?: string
}

export function GarmentReferenceImage({ product, variant = 0, className = '', imageUrlOverride }: GarmentReferenceImageProps) {
  const imageUrl = imageUrlOverride ?? product.imageUrl
  if (!imageUrl) {
    return <GarmentArt color={product.colors[variant % product.colors.length]} variant={variant} label={`${product.name} illustration placeholder`} className={className} />
  }

  return (
    <div className={`garment-reference-figure ${className}`}>
      <img
        className="garment-reference-photo"
        src={imageUrl}
        alt={`${product.name}. ${product.description}`}
        loading="lazy"
        decoding="async"
      />
    </div>
  )
}
