import { GarmentReferenceImage } from './GarmentReferenceImage'
import type { Product } from '../types/product'

interface ProductCardProps {
  product: Product
  index?: number
  isFavorite: boolean
  onOpen?: () => void
  onToggleFavorite?: () => void
  showFavorite?: boolean
}

export function ProductCard({ product, index = 0, isFavorite, onOpen, onToggleFavorite, showFavorite = true }: ProductCardProps) {
  return (
    <article className="product-card">
      {onOpen
        ? <button className="product-image-button" type="button" onClick={onOpen} aria-label={`View ${product.name}`}>
            <GarmentReferenceImage product={product} variant={index} />
          </button>
        : <div className="product-image-button">
            <GarmentReferenceImage product={product} variant={index} />
          </div>}
      {showFavorite && onToggleFavorite && (
        <button className={`heart-button${isFavorite ? ' is-favorite' : ''}`} type="button" onClick={onToggleFavorite} aria-label={isFavorite ? 'Remove from saved pieces' : 'Save this piece'}>
          {isFavorite ? '♥' : '♡'}
        </button>
      )}
      {onOpen
        ? <button className="product-summary" type="button" onClick={onOpen}>
            <span><strong>{product.name}</strong><small>{product.category} · {product.price}</small></span>
            <span aria-hidden="true">↗</span>
          </button>
        : <div className="product-summary">
            <span><strong>{product.name}</strong><small>{product.category} · {product.price}</small></span>
          </div>}
      {product.imageSource && (
        <a className="photo-attribution" href={product.imageSource} target="_blank" rel="noreferrer">
          {product.imageAttribution} · Source
        </a>
      )}
      {product.imageLicenseUrl && (
        <a className="photo-license" href={product.imageLicenseUrl} target="_blank" rel="noreferrer">{product.imageLicense}</a>
      )}
    </article>
  )
}
