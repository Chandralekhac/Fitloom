import { useMemo, useState, type FormEvent } from 'react'
import { GarmentReferenceImage } from '../components/GarmentReferenceImage'
import { createDesign } from '../services/designs'
import type { Product } from '../types/product'

interface DesignComposerPageProps {
  product: Product
  description: string
  measurementsReviewed: boolean
  onDescriptionChange: (description: string) => void
  onBack: () => void
  onContinueToMeasurements: () => void
}

const prompts = [
  'Change the blouse neckline',
  'Use a different colour',
  'Add cream embroidery',
  'Make the sleeves longer',
  'Change the skirt shape',
  'Try a lighter-looking fabric',
]

const referenceText = (product: Product) => [
  `Reference garment: ${product.name} (${product.category})`,
  `Reference image: ${product.imageUrl ?? 'Illustration placeholder'}`,
  '',
  'Design request:',
  '',
].join('\n')

export function DesignComposerPage({
  product,
  description,
  measurementsReviewed,
  onDescriptionChange,
  onBack,
  onContinueToMeasurements,
}: DesignComposerPageProps) {
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState('')
  const [savedId, setSavedId] = useState<number | null>(null)
  const [correction, setCorrection] = useState('')
  const [correctionSaved, setCorrectionSaved] = useState(false)
  const prefix = useMemo(() => referenceText(product), [product])
  const maxRequestLength = Math.max(0, 2000 - prefix.length)

  function addPrompt(prompt: string) {
    onDescriptionChange(description.trim() ? `${description.trim()}${description.endsWith('.') ? ' ' : '. '}${prompt}` : prompt)
    setSavedId(null)
    setError('')
  }

  function saveCorrection() {
    setCorrectionSaved(true)
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (!description.trim()) return
    setError('')
    setSavedId(null)
    setIsSaving(true)
    try {
      const saved = await createDesign({ description: `${prefix}${description.trim()}` })
      setSavedId(saved.id)
    } catch (saveError) {
      setError(saveError instanceof Error ? saveError.message : 'Your design could not be saved.')
    } finally {
      setIsSaving(false)
    }
  }

  return (
    <section className="flow-page design-composer">
      <button className="back-link" type="button" onClick={onBack}>← Back to {product.category}</button>
      <p className="eyebrow">CUSTOM DESIGN · REFERENCE AND BRIEF</p>
      <h1>Make this idea<br /><em>your own.</em></h1>
      <div className="composer-reference">
        <GarmentReferenceImage product={product} />
        <div>
          <p className="eyebrow">SELECTED REFERENCE · {product.imageUrl ? 'PROVIDED IMAGE' : 'ILLUSTRATION PLACEHOLDER'}</p>
          <h2>{product.name}</h2>
          <p>{product.category} · {product.description}</p>
          <p className="reference-warning">{product.imageUrl
            ? 'User-provided reference image. Garment details and tailoring specifications have not been verified.'
            : 'This is an illustrative placeholder, not a real garment photo or verified construction reference.'}</p>
          {product.imageSource && <p><a className="photo-attribution" href={product.imageSource} target="_blank" rel="noreferrer">Open image source</a>{product.imageLicenseUrl && <> · <a className="photo-license" href={product.imageLicenseUrl} target="_blank" rel="noreferrer">{product.imageLicense}</a></>}</p>}
        </div>
      </div>

      <form className="design-form journal-form" onSubmit={handleSubmit}>
        <label htmlFor="design-request">Describe the changes you want</label>
        <p className="field-instructions">Be specific about colour, neckline, sleeves, embroidery, fabric appearance, and silhouette. These notes are saved as your design idea; no image is generated.</p>
        <div className="prompt-chips" aria-label="Writing prompts">
          {prompts.map((prompt) => (
            <button className="prompt-chip" key={prompt} type="button" onClick={() => addPrompt(prompt)}>{prompt}</button>
          ))}
        </div>
        <textarea
          id="design-request"
          value={description}
          onChange={(event) => {
            onDescriptionChange(event.target.value)
            setSavedId(null)
            setError('')
          }}
          placeholder="For example: Keep the flared skirt silhouette, change the base to warm beige, add delicate cream embroidery along the hem, and use a modest boat neckline with elbow-length sleeves."
          maxLength={maxRequestLength}
          required
          rows={6}
          aria-describedby="design-request-help design-request-count"
        />
        <div className="field-meta">
          <span id="design-request-help">The saved entry includes the reference name and local image path.</span>
          <span id="design-request-count">{(prefix.length + description.length).toString()} / 2,000</span>
        </div>
        {error && <p className="feedback error" role="alert">{error}</p>}
        {savedId !== null && <p className="inline-success" role="status">Idea #{savedId} saved to your journal. Image generation is not connected.</p>}
        <button className="primary-button full-button" type="submit" disabled={isSaving || !description.trim() || description.length > maxRequestLength}>
          {isSaving ? 'Saving your idea…' : 'Save design idea'} <span>↗</span>
        </button>
      </form>

      <div className="preview-contract">
        <p className="eyebrow">CONCEPT PREVIEW · NOT AVAILABLE YET</p>
        <h2>AI-generated concept preview</h2>
        <div className="preview-placeholder" role="status">
          <span aria-hidden="true">✳</span>
          <p><strong>Image generation is not connected.</strong><br />This area is a labelled placeholder, not an AI result. Your reference and written idea remain separate from any future generated preview.</p>
        </div>
        <p className="preview-disclaimer">When enabled, a concept image will not guarantee fit or exactly represent the finished garment. No image provider, upload, or photo retention is configured.</p>
        <div className="correction-box">
          <label htmlFor="preview-correction">Correction note (session only)</label>
          <textarea
            id="preview-correction"
            value={correction}
            maxLength={500}
            rows={2}
            placeholder="Keep a note for a future preview, such as which garment detail must not change."
            onChange={(event) => {
              setCorrection(event.target.value)
              setCorrectionSaved(false)
            }}
          />
          <button className="secondary-button" type="button" disabled={!correction.trim()} onClick={saveCorrection}>Keep correction note <span>↗</span></button>
          {correctionSaved && <p className="inline-success" role="status">Correction note is held for this browser session only. No preview was generated.</p>}
        </div>
      </div>

      <div className="composer-next">
        <p className="eyebrow">OPTIONAL · USER-ENTERED MEASUREMENTS</p>
        <p>{measurementsReviewed
          ? 'Measurements have been reviewed in this browser session. They remain user-entered and unverified; a tailor must confirm the required measurements and method before production.'
          : 'Measurement values stay in this browser session and are not independently verified. A tailor should review the measurement method before garment production.'}</p>
        <button className="secondary-button full-button" type="button" onClick={onContinueToMeasurements}>{measurementsReviewed ? 'Review or edit measurements' : 'Continue to measurements'} <span>↗</span></button>
      </div>
    </section>
  )
}
