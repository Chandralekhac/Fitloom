import { useState } from 'react'
import { GarmentArt } from '../components/GarmentArt'
import { GarmentReferenceImage } from '../components/GarmentReferenceImage'
import type { Product } from '../types/product'

interface ProductDetailPageProps {
  product: Product
  isFavorite: boolean
  onBack: () => void
  onToggleFavorite: () => void
  onMeasure: () => void
  onManualMeasure: () => void
  onTailor: () => void
}

export function ProductDetailPage({
  product,
  isFavorite,
  onBack,
  onToggleFavorite,
  onMeasure,
  onManualMeasure,
  onTailor,
}: ProductDetailPageProps) {
  const [selectedImage, setSelectedImage] = useState(0)
  const [showCameraPermission, setShowCameraPermission] = useState(false)

  const referenceImages = product.imageUrl
    ? [{
        url: product.imageUrl,
        source: product.imageSource ?? '',
        attribution: product.imageAttribution ?? '',
        license: product.imageLicense ?? '',
        licenseUrl: product.imageLicenseUrl ?? '',
      }, ...(product.additionalImages ?? [])]
    : []
  const selectedReferenceImage = referenceImages.length
    ? referenceImages[selectedImage % referenceImages.length]
    : undefined

  return (
    <section className="product-detail-page">
      <button className="back-link" type="button" onClick={onBack}>← {product.category} collection</button>
      <div className="detail-gallery">
        <div className="detail-main-art">
          <GarmentReferenceImage
            product={product}
            variant={selectedImage}
            imageUrlOverride={selectedReferenceImage?.url}
          />
          <button className={`detail-heart${isFavorite ? ' is-favorite' : ''}`} type="button" onClick={onToggleFavorite} aria-label={isFavorite ? 'Remove from saved pieces' : 'Save this piece'}>
            {isFavorite ? '♥' : '♡'}
          </button>
          <span className="image-count">0{selectedImage + 1} / {(referenceImages.length || product.colors.length).toString().padStart(2, '0')}</span>
        </div>
        {referenceImages.length > 1 && <div className="gallery-thumbnails" aria-label="Choose a reference image view">
          {referenceImages.map((image, index) => (
            <button
              key={image.url}
              className={`gallery-thumb${selectedImage === index ? ' is-selected' : ''}`}
              type="button"
              aria-label={`Show reference image ${index + 1}`}
              aria-pressed={selectedImage === index}
              onClick={() => setSelectedImage(index)}
            >
              <img src={image.url} alt="" loading="lazy" />
            </button>
          ))}
        </div>}
        {referenceImages.length === 0 && <div className="gallery-thumbnails" aria-label="Choose an illustrative product view">
          {product.colors.map((color, index) => (
            <button
              key={color}
              className={`gallery-thumb${selectedImage === index ? ' is-selected' : ''}`}
              type="button"
              aria-label={`Show product view ${index + 1}`}
              aria-pressed={selectedImage === index}
              onClick={() => setSelectedImage(index)}
            >
              <GarmentArt color={color} variant={index} label="" />
            </button>
          ))}
        </div>}
        {selectedReferenceImage?.source && (
          <a className="photo-attribution detail-attribution" href={selectedReferenceImage.source} target="_blank" rel="noreferrer">
            {selectedReferenceImage.attribution} · Source
          </a>
        )}
        {selectedReferenceImage?.licenseUrl && <a className="photo-license" href={selectedReferenceImage.licenseUrl} target="_blank" rel="noreferrer">{selectedReferenceImage.license}</a>}
      </div>

      <div className="detail-copy">
        <p className="eyebrow">{product.category.toUpperCase()} · CUSTOM FIT</p>
        <h1>{product.name}</h1>
        <p className="detail-price">{product.price}</p>
        <p className="detail-description">{product.description}</p>
        <div className="detail-callout"><span>✳</span><p>{product.imageUrl ? 'User-provided image reference. Garment details are not verified specifications.' : 'This is an illustrative placeholder, not a real garment reference.'} Camera capture helps with positioning only. Fitloom does not calculate measurements from the image; values are entered or confirmed by you.</p></div>
        <div className="measurement-options" aria-label="Choose how to provide measurements">
          <button className="measurement-option" type="button" onClick={() => setShowCameraPermission(true)}>
            <span className="measurement-option-icon" aria-hidden="true">▣</span>
            <span>Click here for the camera<br />to take measurements</span>
          </button>
          <button className="measurement-option" type="button" onClick={onTailor}>
            <span className="measurement-option-check" aria-hidden="true"></span>
            <span>Book a tailor</span>
          </button>
          <button className="measurement-option" type="button" onClick={onManualMeasure}>
            <span className="measurement-option-check" aria-hidden="true"></span>
            <span>Manually add measurements</span>
          </button>
        </div>
      </div>
      {showCameraPermission && (
        <div className="camera-permission-backdrop" role="presentation">
          <div className="camera-permission-dialog" role="dialog" aria-modal="true" aria-labelledby="camera-permission-title">
            <span className="measurement-option-icon" aria-hidden="true">▣</span>
            <h2 id="camera-permission-title">Allow Fitloom to<br />access your camera?</h2>
            <div className="camera-permission-actions">
              <button
                type="button"
                onClick={() => {
                  setShowCameraPermission(false)
                  onMeasure()
                }}
              >
                Yes
              </button>
              <button type="button" onClick={() => setShowCameraPermission(false)}>No</button>
            </div>
          </div>
        </div>
      )}
    </section>
  )
}
