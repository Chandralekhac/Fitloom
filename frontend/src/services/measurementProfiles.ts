import type { MeasurementValues } from '../types/product'

const profileStorageKey = 'fitloom.measurement-profile-id'
const accessTokenStorageKey = 'fitloom.measurement-access-token'

export type MeasurementSource = 'manual' | 'camera-assisted-manual'

export interface SavedMeasurementProfile {
  profileId: string
  unit: 'cm'
  source: MeasurementSource
  values: Record<keyof MeasurementValues, number>
  captureContext: MeasurementCaptureContext | null
  captureSessionId?: string | null
  measurementProvenance?: MeasurementProvenance[]
  updatedAt: string
}

export interface MeasurementCaptureContext {
  heightCm: number
  weightKg: number
}

export interface MeasurementProvenance {
  measurementKey: string
  source: MeasurementSource
  captureSessionId: string | null
  modelVersion: string | null
  confidence: number | null
  verificationStatus: 'unverified' | string
  recordedAtUtc: string
}

export interface MeasurementHistoryEntry {
  correctionId: string
  originalValue: number
  correctedValue: number
  unit: 'cm'
  source: 'manual-correction'
  recordedAtUtc: string
}

export interface MeasurementHistory {
  profileId: string
  measurementKey: string
  history: MeasurementHistoryEntry[]
}

export type CaptureViewName = 'front' | 'left' | 'back' | 'right'

export interface CaptureSessionDraft {
  captureMode: 'four-view' | 'guided-rotation-video'
  protocolVersion: string
  calibrationMethod: 'none' | 'fiducial' | 'known-reference' | 'calibrated-camera' | 'depth-sensor'
  views: Array<{
    view: CaptureViewName
    framingStatus: 'not-checked' | 'full-body-ready' | 'uncertain' | 'insufficient'
    stabilityStatus: 'not-checked' | 'stable' | 'unstable' | 'low-confidence'
    confidence?: number | null
    lightingQuality?: number | null
    blurQuality?: number | null
  }>
}

export function createFourViewCaptureSessionDraft(): CaptureSessionDraft {
  return {
    captureMode: 'four-view',
    protocolVersion: 'pose-guide-v1',
    calibrationMethod: 'none',
    views: (['front', 'left', 'back', 'right'] as const).map((view) => ({
      view,
      framingStatus: 'full-body-ready',
      stabilityStatus: 'stable',
    })),
  }
}

function getProfileCredentials() {
  const existingId = window.localStorage.getItem(profileStorageKey)
  const existingToken = window.localStorage.getItem(accessTokenStorageKey)
  if (existingId && existingToken) return { profileId: existingId, accessToken: existingToken }
  if (!window.crypto.randomUUID || !window.crypto.getRandomValues) {
    throw new Error('Secure browser storage is unavailable. Use a current browser over HTTPS or localhost.')
  }

  const profileId = window.crypto.randomUUID()
  const tokenBytes = window.crypto.getRandomValues(new Uint8Array(32))
  const accessToken = btoa(String.fromCharCode(...tokenBytes))
    .replaceAll('+', '-')
    .replaceAll('/', '_')
    .replace(/=+$/, '')
  window.localStorage.setItem(profileStorageKey, profileId)
  window.localStorage.setItem(accessTokenStorageKey, accessToken)
  return { profileId, accessToken }
}

async function readError(response: Response) {
  if (response.status >= 500) {
    return 'The measurement service is unavailable. Your measurements were not saved. Check the API database connection and try again.'
  }

  const contentType = response.headers.get('content-type')?.toLowerCase() ?? ''
  if (contentType.includes('application/json')) {
    try {
      const body = await response.json() as {
        title?: unknown
        errors?: Record<string, unknown>
      }
      const validationMessages = Object.values(body.errors ?? {})
        .flatMap((messages) => Array.isArray(messages) ? messages : [])
        .filter((message): message is string => typeof message === 'string')

      if (validationMessages.length > 0) return validationMessages.join(' ')
      if (typeof body.title === 'string') return body.title
    } catch {
      return `The measurement request failed (HTTP ${response.status}).`
    }
  }

  return `The measurement request failed (HTTP ${response.status}).`
}

export async function loadMeasurementProfile(): Promise<SavedMeasurementProfile | null> {
  const { profileId, accessToken } = getProfileCredentials()
  const response = await fetch(`/api/measurement-profiles/${profileId}`, {
    headers: { 'X-Measurement-Access-Token': accessToken },
  })
  if (response.status === 404) return null
  if (!response.ok) throw new Error(await readError(response))
  return await response.json() as SavedMeasurementProfile
}

export async function saveMeasurementProfile(
  values: MeasurementValues,
  source: MeasurementSource,
  captureContext?: MeasurementCaptureContext,
  captureSession?: CaptureSessionDraft,
  captureSessionId?: string | null,
): Promise<SavedMeasurementProfile> {
  const { profileId, accessToken } = getProfileCredentials()
  const numericValues = Object.fromEntries(
    Object.entries(values).map(([key, value]) => [key, Number(value)]),
  )
  const response = await fetch(`/api/measurement-profiles/${profileId}`, {
    method: 'PUT',
    headers: {
      'Content-Type': 'application/json',
      'X-Measurement-Access-Token': accessToken,
    },
    body: JSON.stringify({
      source,
      participantIsAdult: true,
      consentAccepted: true,
      values: numericValues,
      captureContext,
      captureSession,
      captureSessionId,
    }),
  })

  if (!response.ok) throw new Error(await readError(response))
  return await response.json() as SavedMeasurementProfile
}

export async function deleteMeasurementProfile(): Promise<void> {
  const { profileId, accessToken } = getProfileCredentials()
  const response = await fetch(`/api/measurement-profiles/${profileId}`, {
    method: 'DELETE',
    headers: { 'X-Measurement-Access-Token': accessToken },
  })

  if (!response.ok && response.status !== 404) {
    throw new Error(await readError(response))
  }
}

export async function updateMeasurement(
  measurementKey: string,
  value: number,
  unit: 'cm' | 'in',
): Promise<SavedMeasurementProfile> {
  const { profileId, accessToken } = getProfileCredentials()
  const response = await fetch(
    `/api/measurement-profiles/${profileId}/measurements/${encodeURIComponent(measurementKey)}`,
    {
      method: 'PATCH',
      headers: {
        'Content-Type': 'application/json',
        'X-Measurement-Access-Token': accessToken,
      },
      body: JSON.stringify({ value, unit }),
    },
  )
  if (!response.ok) throw new Error(await readError(response))
  return await response.json() as SavedMeasurementProfile
}

export async function loadMeasurementHistory(
  measurementKey: string,
): Promise<MeasurementHistory> {
  const { profileId, accessToken } = getProfileCredentials()
  const response = await fetch(
    `/api/measurement-profiles/${profileId}/measurements/${encodeURIComponent(measurementKey)}/history`,
    { headers: { 'X-Measurement-Access-Token': accessToken } },
  )
  if (!response.ok) throw new Error(await readError(response))
  return await response.json() as MeasurementHistory
}
