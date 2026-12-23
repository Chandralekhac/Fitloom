import { GarmentArt } from '../components/GarmentArt'
import { ProductCard } from '../components/ProductCard'
import type { Product } from '../types/product'

interface HomePageProps {
  product: Product
  isFavorite: boolean
  onToggleFavorite: () => void
  onCustom: () => void
  onStandard: () => void
  onDescribe: () => void
}

export function HomePage({ product, isFavorite, onToggleFavorite, onCustom, onStandard, onDescribe }: HomePageProps) {
  return (
    <div className="home-page">
      <section className="home-intro">
        <p className="eyebrow"><span className="eyebrow-line" /> CLOTHING, CONSIDERED</p>
        <h1>Wear what<br />feels like <em>you.</em></h1>
        <p>Thoughtful pieces, made for the way you want to feel.</p>
      </section>

      <section className="fit-paths" aria-label="Shop your way">
        <button className="fit-path-card custom-path" type="button" onClick={onCustom}>
          <span className="path-art"><GarmentArt color="#d8cbb7" label="Illustration of a custom-fit festive outfit" /></span>
          <span className="path-copy">
            <span className="path-kicker">01 · MADE FOR YOU</span>
            <strong>Custom Fit</strong>
            <span>Made to your measurements, your way.</span>
            <span className="path-cta">Explore custom <b>↗</b></span>
          </span>
        </button>
        <button className="fit-path-card standard-path" type="button" onClick={onStandard}>
          <span className="path-art"><GarmentArt color="#c9bba5" variant={1} label="Illustration of a ready-to-wear outfit" /></span>
          <span className="path-copy">
            <span className="path-kicker">02 · READY WHEN YOU ARE</span>
            <strong>Standard Fit</strong>
            <span>Find your next everyday favourite.</span>
            <span className="path-cta">Browse the edit <b>↗</b></span>
          </span>
        </button>
      </section>

      <section className="home-feature">
        <div className="section-heading">
          <div><p className="eyebrow">A LITTLE INSPIRATION</p><h2>Made to make<br />an entrance.</h2></div>
          <span>01 / 03</span>
        </div>
        <ProductCard
          product={product}
          isFavorite={isFavorite}
          onOpen={onCustom}
          onToggleFavorite={onToggleFavorite}
        />
      </section>

      <section className="design-invitation">
        <p className="eyebrow">YOUR IDEA, FIRST</p>
        <h2>Have something<br />in mind?</h2>
        <p>Start with a few words. We’ll save your idea in your design journal.</p>
        <button className="text-button" type="button" onClick={onDescribe}>Describe a design <span>↗</span></button>
      </section>
    </div>
  )
}
