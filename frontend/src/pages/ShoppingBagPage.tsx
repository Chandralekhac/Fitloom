import { GarmentReferenceImage } from '../components/GarmentReferenceImage'
import type { CartItem } from '../types/product'

interface ShoppingBagPageProps {
  items: CartItem[]
  onQuantityChange: (productId: string, size: string, quantity: number) => void
  onRemove: (productId: string, size: string) => void
  onContinueShopping: () => void
}

export function ShoppingBagPage({ items, onQuantityChange, onRemove, onContinueShopping }: ShoppingBagPageProps) {
  const itemCount = items.reduce((total, item) => total + item.quantity, 0)

  return (
    <section className="flow-page shopping-bag-page">
      <button className="back-link" type="button" onClick={onContinueShopping}>← Continue shopping</button>
      <p className="eyebrow">YOUR BAG · DEMO</p>
      <h1>Your selected<br /><em>pieces.</em></h1>
      <p className="page-intro">Bag contents stay in this browser session. These image references are not verified inventory and cannot be checked out yet.</p>
      <div className="journal-heading">
        <h2>Bag <span>{itemCount.toString().padStart(2, '0')}</span></h2>
      </div>
      {items.length === 0
        ? <p className="empty-state">Your bag is empty. Add a Standard Fit reference to see it here.</p>
        : (
          <div className="bag-list">
            {items.map(({ product, size, quantity }) => (
              <article className="bag-item" key={`${product.id}:${size}`}>
                <GarmentReferenceImage product={product} className="bag-item-image" />
                <div className="bag-item-copy">
                  <h2>{product.name}</h2>
                  <p>{product.category} · Size {size} · Image reference only</p>
                  <label>
                    Quantity
                    <select
                      value={quantity}
                      aria-label={`Quantity for ${product.name}, size ${size}`}
                      onChange={(event) => onQuantityChange(product.id, size, Number(event.target.value))}
                    >
                      {Array.from({ length: Math.max(5, quantity) }, (_, index) => index + 1)
                        .map((amount) => <option key={amount} value={amount}>{amount}</option>)}
                    </select>
                  </label>
                  <button className="remove-bag-item" type="button" onClick={() => onRemove(product.id, size)}>Remove</button>
                </div>
              </article>
            ))}
          </div>
        )}
      <p className="catalogue-note">Prices, stock, delivery and checkout are not available for these references.</p>
    </section>
  )
}
