import { useEffect, useRef, useState } from 'react'
import type { PoseLandmarker } from '@mediapipe/tasks-vision'
import {
  createPoseLandmarker,
  drawPoseLandmarks,
} from '../services/poseGuidance'
import { analyzePoseFraming, analyzeOutfitFit, classifyPoseView } from '../services/poseFraming'
import { createFourViewCaptureSessionDraft } from '../services/measurementProfiles'

interface CameraGuidePageProps {
  stream: MediaStream | null
  onBack: () => void
  onContinue: (captureSession: ReturnType<typeof createFourViewCaptureSessionDraft>) => void
}

const guidedAngles = [
  { key: 'front', label: 'Front', instruction: 'Face the camera. Stand naturally with your arms slightly away from your sides.' },
  { key: 'left', label: 'Left side', instruction: 'Turn 90 degrees to your left. Keep your posture relaxed.' },
  { key: 'back', label: 'Back', instruction: 'Turn until your back faces the camera. Keep your shoulders relaxed.' },
  { key: 'right', label: 'Right side', instruction: 'Turn 90 degrees to your right. Keep your posture relaxed.' },
] as const

type GuidedAngle = (typeof guidedAngles)[number]['key']
type GuidanceKind = ReturnType<typeof analyzePoseFraming>['kind']
  | 'wrong-angle'
  | 'outfit-not-ready'
  | 'loading'
  | 'angle-confirmed'

type OutfitAnalysisState = 'waiting-front' | 'analyzing' | 'skin-fit' | 'not-skin-fit' | 'uncertain'

const guidanceMessages: Record<GuidanceKind, string> = {
  loading: 'Preparing on-device camera guidance…',
  'no-person': 'Step into view so I can see you.',
  'full-body': 'Step back a little and make sure your head and feet are in the frame.',
  'too-close': 'You are too close. Move back a little.',
  'too-far': 'You are too far away. Come a little closer.',
  'move-left': 'Move a little to your left.',
  'move-right': 'Move a little to your right.',
  ready: 'Your framing looks ready. Hold still while I check this position.',
  'wrong-angle': 'Turn to the requested angle.',
  'angle-confirmed': 'Position checked. Get ready for the next angle.',
  'outfit-not-ready': 'Change into closer-fitting clothing. This outfit is too loose or could not be verified.',
}

const MIN_POSITION_STABILITY_MS = 1400
const GUIDANCE_CONFIRMATION_MS = 360
const GUIDANCE_REPEAT_MS = 3500
const AUTO_ADVANCE_DELAY_MS = 2200

function getAngleCorrection(target: GuidedAngle, detected: ReturnType<typeof classifyPoseView>) {
  if (detected === target) return ''
  if (detected === 'unknown') return 'Turn slowly until I can identify the requested angle.'
  if (target === 'front') return 'Turn back to face the camera.'
  if (target === 'back') {
    return detected === 'front'
      ? 'Turn around so your back faces the camera.'
      : 'Keep turning until your back faces the camera.'
  }
  if (detected === 'front') return target === 'left' ? 'Turn to your left.' : 'Turn to your right.'
  if (detected === 'back') return target === 'left'
    ? 'Turn to your left until your side faces the camera.'
    : 'Turn to your right until your side faces the camera.'
  if (detected !== target) {
    return target === 'left'
      ? 'Turn around the other way, then turn to your left.'
      : 'Turn around the other way, then turn to your right.'
  }
  return ''
}

export function CameraGuidePage({ stream, onBack, onContinue }: CameraGuidePageProps) {
  const videoRef = useRef<HTMLVideoElement>(null)
  const overlayRef = useRef<HTMLCanvasElement>(null)
  const landmarkerRef = useRef<PoseLandmarker | null>(null)
  const speechAllowedRef = useRef(false)
  const autoCaptureStartedRef = useRef(false)
  const currentAngleRef = useRef(0)
  const advanceAngleRef = useRef<() => void>(() => undefined)
  const advancePendingRef = useRef(false)
  const lastGuidanceRef = useRef<GuidanceKind>('loading')
  const lastSpokenAtRef = useRef(0)
  const speechPauseUntilRef = useRef(0)
  const pendingGuidanceRef = useRef<{ kind: GuidanceKind; detail: string; since: number } | null>(null)
  const advanceTimeoutRef = useRef<number | null>(null)
  const stableSinceRef = useRef<number | null>(null)
  const lastStableBoxRef = useRef<{ centerX: number; height: number } | null>(null)
  const outfitFitSamplesRef = useRef<Array<'skin-fit' | 'not-skin-fit' | 'unknown'>>([])
  const [currentAngle, setCurrentAngle] = useState(0)
  const [guidance, setGuidance] = useState<GuidanceKind>('loading')
  const [modelError, setModelError] = useState('')
  const [outfitAnalysis, setOutfitAnalysis] = useState<OutfitAnalysisState>('waiting-front')
  const [outfitAnalysisDetail, setOutfitAnalysisDetail] = useState('Turn to face the camera so the outfit silhouette can be checked.')
  const [audioEnabled, setAudioEnabled] = useState(false)
  const [isPaused, setIsPaused] = useState(false)
  const [guidanceDetail, setGuidanceDetail] = useState('')
  const currentCapture = guidedAngles[currentAngle]

  function speak(message: string) {
    if (!speechAllowedRef.current || !('speechSynthesis' in window)) return
    const utterance = new SpeechSynthesisUtterance(message)
    utterance.lang = 'en-US'
    utterance.rate = 0.96
    window.speechSynthesis.cancel()
    window.speechSynthesis.speak(utterance)
  }

  function confirmPositionAndAdvance() {
    if (advancePendingRef.current) return
    const angle = guidedAngles[currentAngleRef.current]
    advancePendingRef.current = true
    setGuidance('angle-confirmed')
    setGuidanceDetail(`${angle.label} position held steady. No photo was captured or stored.`)
    stableSinceRef.current = null
    lastStableBoxRef.current = null

    advanceTimeoutRef.current = window.setTimeout(() => {
      advanceTimeoutRef.current = null
      if (currentAngleRef.current >= guidedAngles.length - 1) {
        onContinue(createFourViewCaptureSessionDraft())
        return
      }

      const nextAngle = currentAngleRef.current + 1
      currentAngleRef.current = nextAngle
      setCurrentAngle(nextAngle)
      setGuidance('no-person')
      lastGuidanceRef.current = 'angle-confirmed'
      pendingGuidanceRef.current = null
      setGuidanceDetail('Turn to the next angle. I will check your framing before continuing.')
      advancePendingRef.current = false
      lastSpokenAtRef.current = performance.now()
      speechPauseUntilRef.current = performance.now() + 1800
      speak(guidedAngles[nextAngle].instruction)
    }, AUTO_ADVANCE_DELAY_MS)
  }

  useEffect(() => {
    advanceAngleRef.current = confirmPositionAndAdvance
  })

  useEffect(() => {
    if (!videoRef.current || !stream) return
    videoRef.current.srcObject = stream
  }, [stream])

  useEffect(() => {
    let disposed = false
    let animationFrame = 0
    let lastInferenceAt = 0
    let guidanceEnteredAt = 0
    let detector: PoseLandmarker | null = null

    async function initializeDetector() {
      try {
        detector = await createPoseLandmarker()
        if (disposed) {
          detector.close()
          return
        }
        landmarkerRef.current = detector
        setGuidance('no-person')
        setGuidanceDetail('Place the phone below waist level and step into view.')
        const video = videoRef.current
        if (video) {
          video.srcObject = stream
          await video.play()
        }

        const detectFrame = (timestamp: number) => {
          if (disposed) return
          animationFrame = window.requestAnimationFrame(detectFrame)
          const currentVideo = videoRef.current
          const overlay = overlayRef.current
          if (!currentVideo || !overlay || currentVideo.readyState < HTMLMediaElement.HAVE_CURRENT_DATA
            || timestamp - lastInferenceAt < 120 || !detector) return

          lastInferenceAt = timestamp
          const result = detector.detectForVideo(currentVideo, timestamp)
          const landmarks = result.landmarks[0]
          const framing = analyzePoseFraming(landmarks)
          const detectedView = classifyPoseView(landmarks)
          const angleCorrection = getAngleCorrection(guidedAngles[currentAngleRef.current].key, detectedView)
          const outfitFit = analyzeOutfitFit(landmarks, result.segmentationMasks?.[0])
          result.close()
          if (detectedView === 'front') {
            const detail = outfitFit.excessSilhouetteRatio === null
              ? 'Checking the visible torso and lower-body silhouette…'
              : `Silhouette width compared with pose landmarks: ${Math.round((outfitFit.excessSilhouetteRatio + 1) * 100)}%.`
            setOutfitAnalysisDetail(detail)
            setOutfitAnalysis((current) => current === 'skin-fit' ? current : 'analyzing')
          } else if (outfitFitSamplesRef.current.length === 0) {
            setOutfitAnalysis('waiting-front')
            setOutfitAnalysisDetail('Turn to face the camera so the outfit silhouette can be checked.')
          }

          if (detectedView === 'front' && outfitFit.status === 'skin-fit' && outfitFit.confidence >= 0.75) {
            outfitFitSamplesRef.current = [
              ...outfitFitSamplesRef.current.slice(-4),
              'skin-fit',
            ]
          } else if (detectedView === 'front' && outfitFit.status === 'not-skin-fit') {
            outfitFitSamplesRef.current = [
              ...outfitFitSamplesRef.current.slice(-4),
              'not-skin-fit',
            ]
          } else if (detectedView === 'front') {
            outfitFitSamplesRef.current = [
              ...outfitFitSamplesRef.current.slice(-4),
              'unknown',
            ]
          }
          const recentOutfitSamples = outfitFitSamplesRef.current.slice(-5)
          const outfitFitConfirmed = recentOutfitSamples.length >= 5
            && recentOutfitSamples.every((status) => status === 'skin-fit')
          const outfitRejected = recentOutfitSamples.length >= 3
            && recentOutfitSamples.slice(-3).every((status) => status === 'not-skin-fit')
          if (outfitFitConfirmed) {
            setOutfitAnalysis('skin-fit')
            setOutfitAnalysisDetail('Skin-fit silhouette passed the provisional front-view check.')
          } else if (outfitRejected) {
            setOutfitAnalysis('not-skin-fit')
            setOutfitAnalysisDetail('The clothing silhouette is notably wider than the detected body landmarks.')
          } else if (detectedView === 'front' && outfitFit.status === 'unknown') {
            setOutfitAnalysis('uncertain')
            setOutfitAnalysisDetail('The front-view silhouette was unclear. Improve lighting and keep your full body visible.')
          }
          const candidateKind = !outfitFitConfirmed
            ? 'outfit-not-ready'
            : framing.kind === 'ready' && angleCorrection
            ? 'wrong-angle'
            : framing.kind
          const candidateDetail = candidateKind === 'wrong-angle'
            ? angleCorrection
            : candidateKind === 'outfit-not-ready'
              ? outfitRejected
                ? 'Loose clothing silhouette detected. Change into close-fitting clothes and retry.'
                : 'Checking outfit fit: face the camera in clear lighting and hold still.'
              : ''
          drawPoseLandmarks(overlay, currentVideo.videoWidth, currentVideo.videoHeight, landmarks)

          const pendingGuidance = pendingGuidanceRef.current
          if (!pendingGuidance
            || pendingGuidance.kind !== candidateKind
            || pendingGuidance.detail !== candidateDetail) {
            pendingGuidanceRef.current = { kind: candidateKind, detail: candidateDetail, since: timestamp }
            stableSinceRef.current = null
            lastStableBoxRef.current = null
            return
          }
          if (timestamp - pendingGuidance.since < GUIDANCE_CONFIRMATION_MS) return

          const guidanceKind = candidateKind
          if (guidanceKind !== lastGuidanceRef.current) {
            lastGuidanceRef.current = guidanceKind
            guidanceEnteredAt = timestamp
            setGuidance(guidanceKind)
            setGuidanceDetail(candidateDetail)
            stableSinceRef.current = null
            lastStableBoxRef.current = null
            if (speechAllowedRef.current && timestamp >= speechPauseUntilRef.current) {
              speak(guidanceKind === 'wrong-angle' ? candidateDetail : guidanceMessages[guidanceKind])
              lastSpokenAtRef.current = timestamp
            }
          } else if (speechAllowedRef.current
            && guidanceKind !== 'ready'
            && timestamp >= speechPauseUntilRef.current
            && timestamp - guidanceEnteredAt >= GUIDANCE_REPEAT_MS
            && timestamp - lastSpokenAtRef.current >= GUIDANCE_REPEAT_MS) {
            speak(guidanceKind === 'wrong-angle' ? candidateDetail : guidanceMessages[guidanceKind])
            lastSpokenAtRef.current = timestamp
            guidanceEnteredAt = timestamp
          }

          if (guidanceKind !== 'ready' || !autoCaptureStartedRef.current || advancePendingRef.current) {
            stableSinceRef.current = null
            lastStableBoxRef.current = null
            return
          }

          const previousBox = lastStableBoxRef.current
          const isStable = previousBox !== null
            && Math.abs(previousBox.centerX - framing.centerX) < 0.025
            && Math.abs(previousBox.height - framing.height) < 0.035
          if (!isStable) {
            stableSinceRef.current = timestamp
            lastStableBoxRef.current = { centerX: framing.centerX, height: framing.height }
            return
          }

          if (stableSinceRef.current === null) stableSinceRef.current = timestamp
          lastStableBoxRef.current = { centerX: framing.centerX, height: framing.height }
          if (timestamp - stableSinceRef.current >= MIN_POSITION_STABILITY_MS) {
            advanceAngleRef.current()
          }
        }
        animationFrame = window.requestAnimationFrame(detectFrame)
      } catch {
        if (!disposed) {
          setModelError('On-device pose guidance could not load. Check your internet connection and camera permission, then retry.')
        }
      }
    }

    if (stream) void initializeDetector()
    return () => {
      disposed = true
      window.cancelAnimationFrame(animationFrame)
      detector?.close()
      landmarkerRef.current = null
      if (advanceTimeoutRef.current !== null) window.clearTimeout(advanceTimeoutRef.current)
      window.speechSynthesis?.cancel()
    }
  }, [stream])

  function startGuidance() {
    speechAllowedRef.current = true
    autoCaptureStartedRef.current = true
    advancePendingRef.current = false
    setAudioEnabled(true)
    setIsPaused(false)
    stableSinceRef.current = null
    pendingGuidanceRef.current = null
    speechPauseUntilRef.current = performance.now() + 1800
    speak('Hands-free guidance is on. Keep the phone still, then step into view. I will tell you how to adjust.')
  }

  function pauseGuidance() {
    autoCaptureStartedRef.current = false
    speechAllowedRef.current = false
    advancePendingRef.current = true
    stableSinceRef.current = null
    window.speechSynthesis?.cancel()
    setIsPaused(true)
  }

  return (
    <section className="camera-guide-page">
      <header className="camera-topbar">
        <button className="icon-button" type="button" aria-label="Back" onClick={onBack}>←</button>
        <span className="camera-brand"><span className="brand-monogram">f</span> fitloom</span>
        <span className="camera-step">{String(currentAngle + 1).padStart(2, '0')} / {guidedAngles.length}</span>
      </header>
      <div className="camera-instructions">
        <p className="eyebrow">ON-DEVICE CAMERA GUIDANCE · {currentCapture.label.toUpperCase()}</p>
        <h1>Find your<br /><em>frame.</em></h1>
        <p>{currentCapture.instruction} The camera checks your framing and gives spoken distance guidance.</p>
      </div>
      <div className="camera-viewport">
        {stream
          ? <video ref={videoRef} autoPlay muted playsInline aria-label="Live camera preview" />
          : <div className="camera-waiting" role="status">Connecting to your camera…</div>}
        <canvas ref={overlayRef} className="pose-overlay" aria-hidden="true" />
        <span className="camera-corner camera-corner-tl" />
        <span className="camera-corner camera-corner-tr" />
        <span className="camera-corner camera-corner-bl" />
        <span className="camera-corner camera-corner-br" />
      </div>
      <div className={`pose-guidance pose-guidance-${guidance}`} role="status" aria-live="polite">
        <strong>{guidanceMessages[guidance]}</strong>
        {guidanceDetail && <span>{guidanceDetail}</span>}
      </div>
      <div className={`measurement-status outfit-fit-analysis outfit-fit-${outfitAnalysis}`} role="status" aria-live="polite">
        <span aria-hidden="true">◎</span>
        <p>
          <strong>
            {outfitAnalysis === 'skin-fit'
              ? 'Skin-fit clothing detected'
              : outfitAnalysis === 'not-skin-fit'
                ? 'Loose clothing detected'
                : outfitAnalysis === 'analyzing'
                  ? 'Analyzing outfit'
                  : outfitAnalysis === 'uncertain'
                    ? 'Outfit fit unclear'
                    : 'Outfit analysis waiting'}
          </strong><br />
          {outfitAnalysisDetail}
        </p>
      </div>
      {modelError && <p className="feedback error" role="alert">{modelError}</p>}
      {!audioEnabled && !modelError && (
        <div className="camera-start-guidance">
          <p>Tap once near the phone, place it on a stable surface, and step away. Follow the spoken framing and turn instructions; Fitloom automatically checks each view and advances when you are steady. No need to say “OK” or tap between views. You will enter measurements manually after the guide.</p>
          <button
            className="primary-button full-button voice-start-button"
            type="button"
            onClick={startGuidance}
            disabled={guidance === 'loading'}
          >
            Begin hands-free guidance <span>↗</span>
          </button>
        </div>
      )}
      {audioEnabled && (
        <div className="camera-actions">
          {guidance === 'angle-confirmed'
            ? <p className="voice-position-hint">Advancing to the next view…</p>
            : isPaused
            ? <button className="primary-button" type="button" onClick={startGuidance}>Resume guidance</button>
            : <button className="secondary-button" type="button" onClick={pauseGuidance}>Pause camera guidance</button>}
        </div>
      )}
      <p className="privacy-note camera-disclaimer">
        A pretrained pose model and provisional silhouette check run in this browser to guide framing and block loose/uncertain clothing. Camera frames are not uploaded. No still photos are captured or stored. Live frames, pose landmarks, and masks are processed temporarily on this device. Distance and outfit-fit confidence are heuristic estimates, not validated metre or clothing measurements. The silhouette check is conservative and should be replaced by a validated clothing-fit model before production use.
      </p>
    </section>
  )
}
