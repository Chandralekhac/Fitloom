import type { FormEvent } from 'react'
import { useState } from 'react'
import { convertMeasurementValues, formatMeasurementValues } from '../services/measurementUnits'
import { measurementFields, validateMeasurementValues } from '../services/measurementValidation'
import type { MeasurementErrors } from '../services/measurementValidation'
import type { MeasurementSource } from '../services/measurementProfiles'
import type { MeasurementCaptureContext } from '../services/measurementProfiles'
import type { MeasurementValues } from '../types/product'
import { getOutfitFitStatusMessage, type OutfitFitStatus } from '../services/outfitFit'

interface MeasurementsPageProps {
  canonicalValues: MeasurementValues
  unit: 'cm' | 'in'
  review?: boolean
  garmentName: string
  garmentCategory: string
  source: MeasurementSource
  captureContext: MeasurementCaptureContext | null
  hasSavedMeasurements: boolean
  hasUnsavedChanges: boolean
  isSaving: boolean
  isDeleting: boolean
  saveError: string
  onDelete: () => void
  onValuesChange: (values: MeasurementValues, unit: 'cm' | 'in') => void
  onUnitChange: (unit: 'cm' | 'in') => void
  onBack: () => void
  onSave: () => void
  outfitFitConfirmed: boolean
}

export function MeasurementsPage({
  canonicalValues,
  unit,
  review = false,
  garmentName,
  garmentCategory,
  source,
  captureContext,
  hasSavedMeasurements,
  hasUnsavedChanges,
  isSaving,
  isDeleting,
  saveError,
  onDelete,
  onValuesChange,
  onUnitChange,
  onBack,
  onSave,
  outfitFitConfirmed,
}: MeasurementsPageProps) {
  const [draftValues, setDraftValues] = useState(() =>
    formatMeasurementValues(convertMeasurementValues(canonicalValues, 'cm', unit)))
  const [touchedFields, setTouchedFields] = useState<Set<keyof MeasurementValues>>(() => new Set())
  const [unitNotice, setUnitNotice] = useState('')
  const [submitAttempted, setSubmitAttempted] = useState(false)
  const [participantType, setParticipantType] = useState<'adult' | 'minor' | ''>('')
  const [saveConsent, setSaveConsent] = useState(false)
  const [outfitFit] = useState<OutfitFitStatus>(
    outfitFitConfirmed ? 'skin-fit' : 'analysis-unavailable',
  )
  const errors: MeasurementErrors = validateMeasurementValues(draftValues, unit)
  const allValid = Object.keys(errors).length === 0

  function submitMeasurements(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setSubmitAttempted(true)
    if (outfitFitConfirmed && allValid && (!review || (participantType === 'adult' && saveConsent))) {
      onSave()
    }
  }

  return (
    <section className="flow-page measurements-page">
      <button className="back-link" type="button" onClick={onBack}>
        {review ? '← Edit draft measurements' : '← Choose another method'}
      </button>
      <p className="eyebrow">{review ? 'REVIEW YOUR DRAFT' : 'MANUAL MEASUREMENTS'}</p>
      <h1>{review ? <>A fit that starts<br /><em>with you.</em></> : <>A few numbers.<br /><em>Your own fit.</em></>}</h1>
      <p className="page-intro">
        Free hand measurements use a soft tape. Values are entered or confirmed by you; the camera does not calculate them.
      </p>

      <div className="measurement-status outfit-fit-check" role="alert">
        <span aria-hidden="true">◎</span>
        <p>
          <strong>Automated outfit-fit check required</strong><br />
          {getOutfitFitStatusMessage(outfitFit)}
        </p>
      </div>

      <div className="measurement-status" role="status">
        <span aria-hidden="true">ⓘ</span>
        <p>
          <strong>
            {hasSavedMeasurements && !hasUnsavedChanges
              ? 'Measurements saved to the database'
              : hasSavedMeasurements
                ? 'Your edits are not saved yet'
                : 'Measurements have not been saved yet'}
          </strong><br />
          Saved values belong to an anonymous profile stored in this browser, not a signed-in account. They are not synced across devices. Camera frames are not uploaded.
        </p>
      </div>
      {source === 'camera-assisted-manual' && (
        <div className="measurement-status" role="status">
          <span aria-hidden="true">ⓘ</span>
          <p>
            <strong>Positioning checks complete · no measurements were calculated</strong><br />
            Fitloom has a provisional pose detector for framing only, but no body-measurement model. Enter or confirm the values below yourself; live camera frames were not saved or used to estimate them.
          </p>
        </div>
      )}
      {captureContext && (
        <div className="capture-context-summary">
          <strong>Capture reference</strong>
          <span>Height: {captureContext.heightCm} cm</span>
          <span>Weight: {captureContext.weightKg} kg</span>
          <small>Saved with your profile only if you approve the save below.</small>
        </div>
      )}
      {saveError && <p className="feedback error" role="alert">{saveError}</p>}

      <form className="measurement-form" onSubmit={submitMeasurements} noValidate>
        <div className="unit-switch" role="group" aria-label="Measurement units">
          <span>UNITS</span>
          {(['cm', 'in'] as const).map((option) => (
            <button
              key={option}
              className={unit === option ? 'is-selected' : ''}
              type="button"
              aria-pressed={unit === option}
              onClick={() => {
                if (option === unit) return
                setDraftValues(formatMeasurementValues(
                  convertMeasurementValues(canonicalValues, 'cm', option),
                ))
                onUnitChange(option)
                setUnitNotice(`Displayed in ${option}. Values are retained internally in centimetres; 1 in = 2.54 cm.`)
              }}
            >
              {option}
            </button>
          ))}
        </div>
        {unitNotice && <p className="unit-notice" role="status">{unitNotice}</p>}

        <div className="measurement-fields">
          {measurementFields.map((field) => {
            const value = draftValues[field.key]
            const error = errors[field.key]
            const shouldShowError = Boolean(error)
              && (submitAttempted || touchedFields.has(field.key))
            const minimum = unit === 'cm' ? field.minimumCm : field.minimumCm / 2.54
            const maximum = unit === 'cm' ? field.maximumCm : field.maximumCm / 2.54

            return (
              <label className="measurement-field" key={field.key}>
                <span>
                  <strong>{field.label}</strong>
                  <small id={`${field.key}-description`}>{field.description}</small>
                </span>
                <span className="measurement-input-wrap">
                  <input
                    id={`measurement-${field.key}`}
                    type="number"
                    inputMode="decimal"
                    min={minimum}
                    max={maximum}
                    step="any"
                    value={value}
                    aria-invalid={shouldShowError}
                    aria-describedby={`${field.key}-description${shouldShowError ? ` ${field.key}-error` : ''}`}
                    required
                    onBlur={() => setTouchedFields((current) => new Set(current).add(field.key))}
                    onChange={(event) => {
                      const nextValues = { ...draftValues, [field.key]: event.target.value }
                      setDraftValues(nextValues)
                      onValuesChange(nextValues, unit)
                    }}
                  />
                  <span>{unit}</span>
                </span>
                {shouldShowError && (
                  <small className="measurement-field-error" id={`${field.key}-error`} role="alert">
                    {error}
                  </small>
                )}
              </label>
            )
          })}
        </div>
        <p className="measurement-hint">
          All seven listed measurements are required. The field-specific ranges are broad input sanity checks, not verified tailoring limits.
        </p>
        <div className="measurement-protocol">
          <strong>Provisional guide · {garmentName} ({garmentCategory})</strong>
          <p>
            These five body measurements and two garment lengths do not cover every construction detail needed for a blouse or lehenga. Confirm garment-specific requirements with a trained tailor. No camera estimate is generated.
          </p>
        </div>
        {review && (
          <fieldset className="measurement-consent">
            <legend>Measurement storage consent</legend>
            <p className="measurement-hint">
              Fitloom has no verified parent/guardian consent flow yet. Participants under 18 cannot save a measurement profile at this time.
            </p>
            <label className="terms-check">
              <input
                type="radio"
                name="measurement-participant-type"
                value="adult"
                checked={participantType === 'adult'}
                onChange={() => {
                  setParticipantType('adult')
                  setSaveConsent(false)
                }}
              />
              <span>I am 18 or older.</span>
            </label>
            <label className="terms-check">
              <input
                type="radio"
                name="measurement-participant-type"
                value="minor"
                checked={participantType === 'minor'}
                onChange={() => {
                  setParticipantType('minor')
                  setSaveConsent(false)
                }}
              />
              <span>I am under 18.</span>
            </label>
            {participantType === 'adult' && (
              <label className="terms-check">
                <input
                  type="checkbox"
                  checked={saveConsent}
                  onChange={(event) => setSaveConsent(event.target.checked)}
                />
                <span>
                  I confirm these values are entered or verified by me, understand they are not camera-derived or tailor-verified, and agree to save them in my Fitloom measurement profile. For a camera-assisted session, this also saves the height and weight shown above. I can delete this profile later.
                </span>
              </label>
            )}
            {participantType === 'minor' && (
              <p className="feedback error" role="alert">
                Saving measurements is unavailable for participants under 18 until guardian consent can be verified.
              </p>
            )}
          </fieldset>
        )}
        <button
          className="primary-button full-button"
          type="submit"
          disabled={!outfitFitConfirmed || !allValid || isSaving || (review && (participantType !== 'adult' || !saveConsent))}
        >
          {isSaving ? 'Saving…' : review ? 'Save measurements & continue' : 'Review measurements'} <span>↗</span>
        </button>
        {hasSavedMeasurements && !review && (
          <button
            className="text-button"
            type="button"
            onClick={onDelete}
            disabled={isDeleting}
          >
            {isDeleting ? 'Deleting saved measurements…' : 'Delete saved measurements'}
          </button>
        )}
      </form>
    </section>
  )
}
