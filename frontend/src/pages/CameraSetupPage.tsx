import { useState } from 'react'
import type { MeasurementCaptureContext } from '../services/measurementProfiles'

interface CameraSetupPageProps {
  productName: string
  error: string
  onBack: () => void
  onOpenCameraGuide: (captureContext: MeasurementCaptureContext) => void
}

export function CameraSetupPage({ productName, error, onBack, onOpenCameraGuide }: CameraSetupPageProps) {
  const [participantType, setParticipantType] = useState<'adult' | 'minor' | ''>('')
  const [adultConsent, setAdultConsent] = useState(false)
  const [heightCm, setHeightCm] = useState('')
  const [weightKg, setWeightKg] = useState('')
  const validHeight = Number(heightCm) >= 100 && Number(heightCm) <= 240
  const validWeight = Number(weightKg) >= 25 && Number(weightKg) <= 300
  const canStartCamera = participantType === 'adult'
    && adultConsent
    && validHeight
    && validWeight

  return (
    <section className="flow-page camera-choice-page">
      <button className="back-link" type="button" onClick={onBack}>← Back to piece</button>
      <p className="eyebrow">MEASUREMENT METHODS · {productName}</p>
      <h1>Start with<br /><em>your measure.</em></h1>
      <p className="page-intro">The camera provides positioning guidance only; it does not calculate measurements. After you start, it checks each view automatically, so you can stay in position without saying “OK” or returning to the phone. You will enter your measurements manually afterward.</p>
      {error && <p className="feedback error" role="alert">{error}</p>}
      <div className="measurement-status outfit-fit-check" role="status">
        <span aria-hidden="true">◎</span>
        <p>
          <strong>Outfit analysis runs during camera capture</strong><br />
          Start the camera to check the outfit silhouette. Measurement entry stays blocked until the front-view check passes.
        </p>
      </div>
      <p className="camera-start-guidance-copy">Place the phone at least 2 m away, with the camera lens below waist level. The guide will help you position yourself.</p>
      <fieldset className="measurement-consent">
        <legend>Camera setup and participant consent</legend>
        <label className="terms-check">
          <input
            type="radio"
            name="participant-type"
            value="adult"
            checked={participantType === 'adult'}
            onChange={() => {
              setParticipantType('adult')
              setAdultConsent(false)
            }}
          />
          <span>I am 18 or older.</span>
        </label>
        <label className="terms-check">
          <input
            type="radio"
            name="participant-type"
            value="minor"
            checked={participantType === 'minor'}
            onChange={() => {
              setParticipantType('minor')
              setAdultConsent(false)
            }}
          />
          <span>I am under 18.</span>
        </label>
        {participantType === 'adult' && (
          <>
            <label className="capture-context-field">
              <span>Height <small>Enter in centimetres (100–240 cm)</small></span>
              <input
                type="number"
                min="100"
                max="240"
                step="0.1"
                value={heightCm}
                onChange={(event) => setHeightCm(event.target.value)}
                required
              />
              <span>cm</span>
            </label>
            <label className="capture-context-field">
              <span>Weight <small>Enter in kilograms (25–300 kg)</small></span>
              <input
                type="number"
                min="25"
                max="300"
                step="0.1"
                value={weightKg}
                onChange={(event) => setWeightKg(event.target.value)}
                required
              />
              <span>kg</span>
            </label>
            <p className="measurement-hint">
              Height and weight help contextualize the capture, but do not by themselves determine body circumferences.
            </p>
            <label className="terms-check">
              <input
                type="checkbox"
                checked={adultConsent}
                onChange={(event) => setAdultConsent(event.target.checked)}
              />
              <span>
                I agree to temporary on-device processing of the live camera feed for positioning guidance. If I later approve saving my measurement profile, height, weight, and the four completed view-status records will be saved. No photo or video is captured, saved, or uploaded.
              </span>
            </label>
          </>
        )}
        {participantType === 'minor' && (
          <p className="feedback" role="status">
            Camera capture for participants under 18 is unavailable until Fitloom can verify parent or guardian consent. No camera will be opened.
          </p>
        )}
      </fieldset>
      {participantType === 'adult' && (
        <button
          className="primary-button full-button"
          type="button"
          disabled={!canStartCamera}
          onClick={() => onOpenCameraGuide({
            heightCm: Number(heightCm),
            weightKg: Number(weightKg),
          })}
        >
          Start camera capture <span>↗</span>
        </button>
      )}
      <p className="privacy-note">Only values you enter and approve on the review screen are saved in the database under this browser's anonymous profile. This is not a signed-in account and does not sync across devices.</p>
    </section>
  )
}
