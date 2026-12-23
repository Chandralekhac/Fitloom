import { useEffect, useState, type FormEvent } from 'react'
import { createDesign, getDesign, getDesigns } from '../services/designs'
import type { Design } from '../types/design'

interface DesignJournalPageProps {
  onBack: () => void
}

function loadErrorMessage(error: unknown) {
  return error instanceof Error ? error.message : 'Your designs could not be loaded.'
}

export function DesignJournalPage({ onBack }: DesignJournalPageProps) {
  const [description, setDescription] = useState('')
  const [designs, setDesigns] = useState<Design[]>([])
  const [selectedDesign, setSelectedDesign] = useState<Design | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState('')
  const [notice, setNotice] = useState('')

  async function loadDesigns() {
    setIsLoading(true)
    setError('')
    try {
      setDesigns(await getDesigns())
    } catch (loadError) {
      setError(loadErrorMessage(loadError))
    } finally {
      setIsLoading(false)
    }
  }

  useEffect(() => {
    let isCurrent = true
    getDesigns()
      .then((loadedDesigns) => {
        if (isCurrent) setDesigns(loadedDesigns)
      })
      .catch((loadError: unknown) => {
        if (isCurrent) setError(loadErrorMessage(loadError))
      })
      .finally(() => {
        if (isCurrent) setIsLoading(false)
      })
    return () => {
      isCurrent = false
    }
  }, [])

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setIsSaving(true)
    setError('')
    setNotice('')
    setSelectedDesign(null)
    try {
      const savedDesign = await createDesign({ description })
      setDesigns((current) => [savedDesign, ...current.filter((design) => design.id !== savedDesign.id)])
      setDescription('')
      setNotice(`Idea #${savedDesign.id} is saved to your journal.`)
    } catch (saveError) {
      setError(saveError instanceof Error ? saveError.message : 'Your design could not be saved.')
    } finally {
      setIsSaving(false)
    }
  }

  async function selectDesign(id: number) {
    setError('')
    setNotice('')
    try {
      setSelectedDesign(await getDesign(id))
    } catch (loadError) {
      setError(loadError instanceof Error ? loadError.message : 'That design could not be opened.')
    }
  }

  return (
    <section className="flow-page journal-page">
      <button className="back-link" type="button" onClick={onBack}>← Home</button>
      <p className="eyebrow">YOUR DESIGN JOURNAL</p>
      <h1>Ideas take<br /><em>shape here.</em></h1>
      <p className="page-intro">Describe a garment you have in mind. Your idea is saved through the Fitloom API; the current prototype does not have user accounts or private journals.</p>

      <form className="design-form journal-form" onSubmit={handleSubmit}>
        <label htmlFor="journal-description">What are you imagining?</label>
        <textarea
          id="journal-description"
          value={description}
          onChange={(event) => setDescription(event.target.value)}
          placeholder="A beige kurta with a hand-embroidered collar…"
          maxLength={2000}
          required
          rows={4}
          aria-describedby="journal-count"
        />
        <div className="field-meta"><span>Details, colours, fabric — start anywhere.</span><span id="journal-count">{description.length} / 2,000</span></div>
        <button className="primary-button full-button" type="submit" disabled={isSaving || !description.trim()}>
          {isSaving ? 'Saving your idea…' : 'Save this idea'} <span>↗</span>
        </button>
      </form>

      {error && (
        <div className="feedback error" role="alert">
          <span>{error}</span>
          {error.includes('journal') && <button className="retry-button" type="button" onClick={() => void loadDesigns()}>Try again</button>}
        </div>
      )}
      {notice && <p className="inline-success" role="status">{notice}</p>}

      <div className="journal-heading">
        <h2>Saved ideas <span>{designs.length.toString().padStart(2, '0')}</span></h2>
        <button className="refresh-button" type="button" onClick={() => void loadDesigns()} disabled={isLoading}>Refresh</button>
      </div>

      {isLoading
        ? <p className="empty-state" role="status">Opening your journal…</p>
        : designs.length === 0
          ? <p className="empty-state">Your journal is waiting for its first idea. Start with the form above.</p>
          : (
            <div className="journal-list">
              {designs.map((design, index) => (
                <button
                  className={`journal-entry${selectedDesign?.id === design.id ? ' is-open' : ''}`}
                  key={design.id}
                  type="button"
                  onClick={() => void selectDesign(design.id)}
                >
                  <span className="entry-index">{(index + 1).toString().padStart(2, '0')}</span>
                  <span className="entry-copy"><strong>{design.description}</strong><small>{new Date(design.createdAtUtc).toLocaleDateString(undefined, { dateStyle: 'medium' })} · Idea #{design.id}</small></span>
                  <span aria-hidden="true">↗</span>
                </button>
              ))}
            </div>
          )}

      {selectedDesign && (
        <article className="selected-design">
          <p className="eyebrow">IDEA #{selectedDesign.id}</p>
          <p>{selectedDesign.description}</p>
          <time dateTime={selectedDesign.createdAtUtc}>{new Date(selectedDesign.createdAtUtc).toLocaleString()}</time>
        </article>
      )}
    </section>
  )
}
