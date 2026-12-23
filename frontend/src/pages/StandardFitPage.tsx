import { useMemo, useState } from 'react'
import { ProductCard } from '../components/ProductCard'
import type { Product } from '../types/product'

interface StandardFitPageProps {
  cartCount: number
  addedProductKey: string | null
  onAddToCart: (product: Product, size: string) => void
  onBuyNow: (product: Product, size: string) => void
  onOpenBag: () => void
  onBack: () => void
}

const standardFitImageFiles = [
  'images.jpg',
  ...Array.from({ length: 5 }, (_, index) => `images (${index + 1}).jpg`),
]

const readyToWear: Product[] = standardFitImageFiles.map((fileName, index) => ({
  id: `standard-fit-${index + 1}`,
  name: `Standard Fit ${index + 1}`,
  category: 'Western',
  price: 'Reference only',
  description: 'Image provided for the Standard Fit category. Product details, sizing, and availability have not been verified.',
  colors: ['#d8cbb7'],
  referenceStatus: 'user-provided-image',
  imageUrl: `/images/Standard-fit/${encodeURI(fileName)}`,
}))

const filters = ['All', 'Western']
const sizes = ['XS', 'S', 'M', 'L', 'XL', 'XXL']

export function StandardFitPage({ cartCount, addedProductKey, onAddToCart, onBuyNow, onOpenBag, onBack }: StandardFitPageProps) {
  const [activeFilter, setActiveFilter] = useState('All')
  const [selectedSizes, setSelectedSizes] = useState<Record<string, string>>({})
  const filteredProducts = useMemo(
    () => activeFilter === 'All'
      ? readyToWear
      : readyToWear.filter((product) => product.category === activeFilter),
    [activeFilter],
  )

  return (
    <section className="catalogue-page standard-page">
      <button className="back-link" type="button" onClick={onBack}>← Home</button>
      <div className="catalogue-heading">
        <p className="eyebrow">STANDARD FIT · THE READY-TO-WEAR EDIT</p>
        <h1>Good things,<br /><em>ready now.</em></h1>
        <p>Thoughtful pieces in familiar sizes, chosen for everyday living.</p>
      </div>
      <div className="standard-toolbar">
        <span>PROVIDED REFERENCES <small>· {filteredProducts.length.toString().padStart(2, '0')} IMAGES</small></span>
        <button className="cart-count" type="button" onClick={onOpenBag} aria-label={`Open bag, ${cartCount} items`}>
          Bag · {cartCount}
        </button>
      </div>
      <div className="filter-row" aria-label="Filter clothing category">
        {filters.map((filter) => (
          <button
            key={filter}
            type="button"
            className={activeFilter === filter ? 'is-selected' : ''}
            aria-pressed={activeFilter === filter}
            onClick={() => setActiveFilter(filter)}
          >
            {filter}
          </button>
        ))}
      </div>
      <div className="product-grid standard-grid">
        {filteredProducts.map((product, index) => {
          const size = selectedSizes[product.id] ?? ''
          const isAdded = Boolean(size) && addedProductKey === `${product.id}:${size}`
          return (
            <div className="standard-card" key={product.id}>
              <ProductCard
                product={product}
                index={index}
                isFavorite={false}
                showFavorite={false}
              />
              <div className="standard-size-field">
                <span>Size <small>· choose before adding</small></span>
                <div className="standard-size-options" role="group" aria-label={`Choose size for ${product.name}`}>
                  {sizes.map((option) => (
                    <button
                      key={option}
                      type="button"
                      className={size === option ? 'is-selected' : ''}
                      aria-pressed={size === option}
                      onClick={() => setSelectedSizes((current) => ({ ...current, [product.id]: option }))}
                    >
                      {option}
                    </button>
                  ))}
                </div>
              </div>
              <div className="standard-actions">
                <button
                  className="standard-add"
                  type="button"
                  disabled={!size}
                  aria-label={size ? `Add ${product.name} size ${size} to bag` : `Choose a size for ${product.name} before adding to bag`}
                  onClick={() => onAddToCart(product, size)}
                >
                  {isAdded ? `Added · ${size}` : 'Add to bag'}
                </button>
                <button
                  className="standard-buy"
                  type="button"
                  disabled={!size}
                  aria-label={size ? `Buy ${product.name} size ${size} now` : `Choose a size for ${product.name} before buying`}
                  onClick={() => onBuyNow(product, size)}
                >
                  Buy now
                </button>
              </div>
            </div>
          )
        })}
      </div>
      <p className="catalogue-note">Choose a demo size (XS–XXL) to add an item. These images are references, not verified products, size charts or inventory. Bag contents are temporary; checkout and payments are not connected.</p>
    </section>
  )
}
