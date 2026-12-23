import { GarmentReferenceImage } from '../components/GarmentReferenceImage'
import type { MeasurementCaptureContext } from '../services/measurementProfiles'
import { measurementFields } from '../services/measurementValidation'
import type { MeasurementSet, Product } from '../types/product'

interface MeasurementPreviewPageProps {
  product: Product
  measurements: MeasurementSet
  captureContext: MeasurementCaptureContext | null
  onEditMeasurements: () => void
  onContinue: () => void
}

export function MeasurementPreviewPage({
  product,
  measurements,
  captureContext,
  onEditMeasurements,
  onContinue,
}: MeasurementPreviewPageProps) {
  return (
    <section className="flow-page measurement-preview-page">
      <button className="back-link" type="button" onClick={onEditMeasurements}>← Edit measurements</button>
      <p className="eyebrow">YOUR FIT PROFILE · SAVED</p>
      <h1>A look to<br /><em>make yours.</em></h1>
      <p className="page-intro">
        Your approved measurements are saved. Here is the outfit reference you selected.
      </p>

      <div className="try-on-reference-card">
        <GarmentReferenceImage product={product} className="try-on-reference-image" />
        <div className="try-on-reference-copy">
          <p className="eyebrow">SELECTED OUTFIT · REFERENCE</p>
          <h2>{product.name}</h2>
          <p>{product.category} · {product.price}</p>
        </div>
      </div>

      <div className="preview-contract">
        <p className="eyebrow">PREVIEW STATUS</p>
        <h2>Virtual try-on is not connected yet</h2>
        <p className="preview-disclaimer">
          This is the selected garment image, not a rendering of you wearing it. Fitloom has no virtual try-on model, so this view does not predict appearance, drape, or fit.
        </p>
      </div>

      <section className="approved-measurements" aria-labelledby="approved-measurements-heading">
        <div className="journal-heading">
          <h2 id="approved-measurements-heading">Your approved measurements</h2>
          <button className="refresh-button" type="button" onClick={onEditMeasurements}>Edit</button>
        </div>
        <dl>
          {measurementFields.map((field) => (
            <div className="approved-measurement-row" key={field.key}>
              <dt>{field.label}</dt>
              <dd>{measurements.values[field.key]} cm</dd>
            </div>
          ))}
          {captureContext && (
            <>
              <div className="approved-measurement-row">
                <dt>Height</dt>
                <dd>{captureContext.heightCm} cm</dd>
              </div>
              <div className="approved-measurement-row">
                <dt>Weight</dt>
                <dd>{captureContext.weightKg} kg</dd>
              </div>
            </>
          )}
        </dl>
        <p className="measurement-hint">
          Values are user-entered and not camera-derived or tailor-verified.
        </p>
      </section>

      <button className="primary-button full-button" type="button" onClick={onContinue}>
        Continue to design <span>↗</span>
      </button>
    </section>
  )
}
