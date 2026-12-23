import { useMemo, useState } from 'react'
import { ProductCard } from '../components/ProductCard'
import type { Product } from '../types/product'

interface CategoryPageProps {
  category: string
  products: Product[]
  favorites: string[]
  onBack: () => void
  onSelectProduct: (product: Product) => void
  onToggleFavorite: (productId: string) => void
}

export function CategoryPage({ category, products, favorites, onBack, onSelectProduct, onToggleFavorite }: CategoryPageProps) {
  const [filter, setFilter] = useState('All')
  const filteredProducts = useMemo(
    () => {
      const categoryProducts = products.filter((product) => product.category === category)
      return filter === 'All' ? categoryProducts : categoryProducts.filter((product) => product.category === filter)
    },
    [category, filter, products],
  )

  return (
    <section className="catalogue-page">
      <button className="back-link" type="button" onClick={onBack}>← Home</button>
      <div className="catalogue-heading">
        <p className="eyebrow">CUSTOM FIT · THE COLLECTION</p>
        <h1>A little more<br /><em>{category.toLowerCase()}.</em></h1>
        <p>Considered details. A fit that starts with you.</p>
      </div>
      <div className="collection-tools">
        <span>PROVIDED REFERENCES <small>· {filteredProducts.length.toString().padStart(2, '0')} IMAGES</small></span>
      </div>
      <div className="filter-row" role="group" aria-label="Filter ethnic-wear concepts">
        {['All', 'Lehenga'].map((option) => (
          <button key={option} type="button" className={filter === option ? 'is-selected' : ''} aria-pressed={filter === option} onClick={() => setFilter(option)}>{option}</button>
        ))}
      </div>
      <div className="product-grid">
        {filteredProducts.map((piece, index) => (
          <article className="reference-card" key={piece.id}>
            <ProductCard
              product={piece}
              index={index}
              isFavorite={favorites.includes(piece.id)}
              onOpen={() => onSelectProduct(piece)}
              onToggleFavorite={() => onToggleFavorite(piece.id)}
            />
            <p className="reference-description">{piece.description}</p>
            <button className="primary-button full-button" type="button" onClick={() => onSelectProduct(piece)}>Choose style for measurements <span>↗</span></button>
          </article>
        ))}
      </div>
      {filteredProducts.length === 0
        ? <p className="empty-state">There are no references in this category yet. The provided images are assigned to Lehenga only.</p>
        : <p className="catalogue-note">These user-provided Lehenga images are references, not verified garment specifications or fit examples.</p>}
    </section>
  )
}
