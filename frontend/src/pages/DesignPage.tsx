import { useState, type FormEvent } from 'react'
import { createDesign } from '../services/designs'
import type { Design } from '../types/design'

const examples = [
  'A dramatic beige festive outfit with a fitted blouse and flowing skirt',
  'A relaxed linen shirt dress with a softly gathered waist',
  'A tailored jacket with sculpted shoulders and a cropped silhouette',
]

export function DesignPage() {
  const [description, setDescription] = useState('')
  const [savedDesign, setSavedDesign] = useState<Design | null>(null)
  const [error, setError] = useState('')
  const [isSaving, setIsSaving] = useState(false)

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError('')
    setSavedDesign(null)
    setIsSaving(true)

    try {
      const design = await createDesign({ description })
      setSavedDesign(design)
    } catch (submitError) {
      setError(submitError instanceof Error ? submitError.message : 'Something went wrong.')
    } finally {
      setIsSaving(false)
    }
  }

  function selectExample(example: string) {
    setDescription(example)
    setSavedDesign(null)
    setError('')
  }

  return (
    <main className="page-shell">
      <header className="topbar">
        <a className="wordmark" href="/" aria-label="Fitloom home">
          <span className="wordmark-mark" aria-hidden="true">f</span>
          fitloom
        </a>
        <span className="topbar-note">A little space for big ideas</span>
      </header>

      <section className="workspace" aria-labelledby="page-title">
        <div className="editor">
          <p className="eyebrow"><span className="eyebrow-line" /> YOUR DESIGN JOURNAL</p>
          <h1 id="page-title">Let’s make<br />something <em>yours.</em></h1>
          <p className="intro">
            Start with a feeling, a detail, or a day you’re dressing for.
            There’s no wrong way to begin.
          </p>

          <form onSubmit={handleSubmit} className="design-form">
            <label htmlFor="description">What are you imagining?</label>
            <textarea
              id="description"
              name="description"
              value={description}
              onChange={(event) => {
                setDescription(event.target.value)
                setSavedDesign(null)
                setError('')
              }}
              placeholder="A flowing silk dress for a summer evening…"
              maxLength={2000}
              required
              rows={5}
              aria-describedby="description-hint character-count"
            />
            <div className="field-meta">
              <span id="description-hint">Details, colors, fabrics — anything goes.</span>
              <span id="character-count">{description.length} / 2,000</span>
            </div>
            <button className="submit-button" type="submit" disabled={isSaving || !description.trim()}>
              {isSaving ? 'Saving your idea…' : 'Save this idea'}
              {!isSaving && <span aria-hidden="true">↗</span>}
            </button>
          </form>

          {error && <p className="feedback error" role="alert">{error}</p>}
          {savedDesign && (
            <div className="feedback success" role="status">
              <span className="success-icon" aria-hidden="true">✓</span>
              <div>
                <strong>Your idea is saved.</strong>
                <p>We’ve added it to your design journal as idea #{savedDesign.id}.</p>
              </div>
            </div>
          )}
        </div>

        <aside className="inspiration" aria-label="Writing inspiration">
          <div className="inspiration-art" aria-hidden="true">
            <div className="art-sun" />
            <div className="art-orbit art-orbit-one" />
            <div className="art-orbit art-orbit-two" />
            <div className="art-fabric"><span /><span /><span /><span /></div>
            <span className="art-caption">FORM STUDY · NO. 001</span>
          </div>
          <div className="inspiration-copy">
            <p className="eyebrow">A PLACE TO BEGIN</p>
            <h2>Good design starts<br />with a good question.</h2>
            <p>What would you wear if the occasion was entirely yours to create?</p>
            <div className="prompt-list">
              {examples.map((example, index) => (
                <button
                  key={example}
                  className="prompt"
                  type="button"
                  onClick={() => selectExample(example)}
                >
                  <span className="prompt-number">0{index + 1}</span>
                  <span>{example}</span>
                  <span className="prompt-arrow" aria-hidden="true">↗</span>
                </button>
              ))}
            </div>
          </div>
        </aside>
      </section>
      <footer className="footer">
        <span>Made for the things you haven’t made yet.</span>
        <span>FITLOOM · FIRST STITCH</span>
      </footer>
    </main>
  )
}
