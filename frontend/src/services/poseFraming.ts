export interface PoseLandmark {
  x: number
  y: number
  visibility?: number
}

export type PoseFramingKind =
  | 'no-person'
  | 'full-body'
  | 'too-close'
  | 'too-far'
  | 'move-left'
  | 'move-right'
  | 'ready'

export interface PoseFraming {
  kind: PoseFramingKind
  centerX: number
  height: number
}

export type PoseView = 'front' | 'left' | 'back' | 'right' | 'unknown'

const landmarkVisibilityThreshold = 0.45
const tooCloseHeightRatio = 0.84
const tooFarHeightRatio = 0.48
const horizontalCenterRange: readonly [number, number] = [0.38, 0.62]

function isVisible(landmark: PoseLandmark | undefined): landmark is PoseLandmark {
  return landmark !== undefined
    && (landmark.visibility ?? 0) >= landmarkVisibilityThreshold
    && Number.isFinite(landmark.x)
    && Number.isFinite(landmark.y)
}

export function analyzePoseFraming(landmarks: PoseLandmark[] | undefined): PoseFraming {
  if (!landmarks || landmarks.length < 29) {
    return { kind: 'no-person', centerX: 0.5, height: 0 }
  }

  const headVisible = [landmarks[0], landmarks[7], landmarks[8]].some(isVisible)
  const ankleLeft = landmarks[27]
  const ankleRight = landmarks[28]
  const visibleAnkles = [ankleLeft, ankleRight].filter(isVisible)
  if (!headVisible || visibleAnkles.length === 0) {
    return { kind: 'full-body', centerX: 0.5, height: 0 }
  }

  const head = [landmarks[0], landmarks[7], landmarks[8]].filter(isVisible)
  const visibleBody = landmarks.filter(isVisible)
  const top = Math.min(...head.map((landmark) => landmark.y))
  const bottom = Math.max(...visibleAnkles.map((landmark) => landmark.y))
  const left = Math.min(...visibleBody.map((landmark) => landmark.x))
  const right = Math.max(...visibleBody.map((landmark) => landmark.x))
  const height = bottom - top
  const centerX = (left + right) / 2

  if (height <= 0 || top < 0 || bottom > 1 || left < 0 || right > 1) {
    return { kind: 'full-body', centerX, height }
  }
  if (height > tooCloseHeightRatio) return { kind: 'too-close', centerX, height }
  if (height < tooFarHeightRatio) return { kind: 'too-far', centerX, height }

  const mirroredCenterX = 1 - centerX
  if (mirroredCenterX < horizontalCenterRange[0]) return { kind: 'move-right', centerX, height }
  if (mirroredCenterX > horizontalCenterRange[1]) return { kind: 'move-left', centerX, height }
  return { kind: 'ready', centerX, height }
}

export function classifyPoseView(landmarks: PoseLandmark[] | undefined): PoseView {
  if (!landmarks || landmarks.length < 25) return 'unknown'

  const leftShoulder = landmarks[11]
  const rightShoulder = landmarks[12]
  const leftHip = landmarks[23]
  const rightHip = landmarks[24]
  if (![leftShoulder, rightShoulder, leftHip, rightHip].every(isVisible)) return 'unknown'

  const headPoints = [landmarks[0], landmarks[7], landmarks[8]].filter(isVisible)
  const visibleAnkles = [landmarks[27], landmarks[28]].filter(isVisible)
  if (visibleAnkles.length === 0) return 'unknown'

  const personHeight = Math.max(...visibleAnkles.map((landmark) => landmark.y))
    - Math.min(...(headPoints.length > 0
      ? headPoints
      : [leftShoulder, rightShoulder]).map((landmark) => landmark.y))
  if (personHeight <= 0) return 'unknown'

  const shoulderWidth = Math.abs(leftShoulder.x - rightShoulder.x) / personHeight
  const torsoCenter = (leftShoulder.x + rightShoulder.x + leftHip.x + rightHip.x) / 4
  const nose = landmarks[0]
  const faceVisible = isVisible(nose)
  if (!faceVisible) return shoulderWidth > 0.17 ? 'back' : 'unknown'

  const faceOffset = nose.x - torsoCenter
  if (shoulderWidth < 0.13) {
    if (faceOffset > 0.035) return 'left'
    if (faceOffset < -0.035) return 'right'
    return 'unknown'
  }
  if (shoulderWidth > 0.17 && Math.abs(faceOffset) < 0.045) return 'front'
  return 'unknown'
}

export type OutfitFitStatus = 'skin-fit' | 'not-skin-fit' | 'unknown'

export interface OutfitFitAnalysis {
  status: OutfitFitStatus
  confidence: number
  excessSilhouetteRatio: number | null
}

export interface SegmentationMaskLike {
  width: number
  height: number
  hasFloat32Array(): boolean
  getAsFloat32Array(): Float32Array
  hasUint8Array(): boolean
  getAsUint8Array(): Uint8Array
  close(): void
}

export function analyzeOutfitFit(
  landmarks: PoseLandmark[] | undefined,
  mask: SegmentationMaskLike | undefined,
): OutfitFitAnalysis {
  if (!landmarks || landmarks.length < 29 || !mask
    || (!mask.hasFloat32Array() && !mask.hasUint8Array())) {
    return { status: 'unknown', confidence: 0, excessSilhouetteRatio: null }
  }

  const required = [landmarks[11], landmarks[12], landmarks[23], landmarks[24], landmarks[25], landmarks[26]]
  if (!required.every(isVisible)) {
    return { status: 'unknown', confidence: 0, excessSilhouetteRatio: null }
  }

  const view = classifyPoseView(landmarks)
  if (view !== 'front') {
    return { status: 'unknown', confidence: 0, excessSilhouetteRatio: null }
  }

  const values = mask.hasFloat32Array()
    ? mask.getAsFloat32Array()
    : mask.getAsUint8Array()
  const floats = values instanceof Float32Array
  const sampleRatio = (value: number) => floats ? value : value / 255

  const shoulderWidth = Math.abs(landmarks[12].x - landmarks[11].x)
  const hipWidth = Math.abs(landmarks[24].x - landmarks[23].x)
  const shoulderY = (landmarks[11].y + landmarks[12].y) / 2
  const hipY = (landmarks[23].y + landmarks[24].y) / 2
  const kneeY = (landmarks[25].y + landmarks[26].y) / 2

  let totalExpected = 0
  let totalActual = 0
  let sampleCount = 0

  for (const normalizedY of [shoulderY, (shoulderY + hipY) / 2, hipY, (hipY + kneeY) / 2]) {
    const row = Math.min(mask.height - 1, Math.max(0, Math.round(normalizedY * mask.height)))
    let left = mask.width
    let right = -1
    for (let x = 0; x < mask.width; x += 1) {
      const value = sampleRatio(values[row * mask.width + x])
      if (value >= 0.55) {
        left = Math.min(left, x)
        right = Math.max(right, x)
      }
    }
    if (right < left) continue

    const verticalProgress = normalizedY <= shoulderY
      ? 0
      : normalizedY >= hipY
        ? 1
        : (normalizedY - shoulderY) / Math.max(0.001, hipY - shoulderY)
    const expectedWidth = shoulderWidth + (hipWidth - shoulderWidth) * verticalProgress
    const actualWidth = (right - left + 1) / mask.width
    totalExpected += expectedWidth
    totalActual += actualWidth
    sampleCount += 1
  }

  if (sampleCount < 3 || totalExpected <= 0) {
    return { status: 'unknown', confidence: 0, excessSilhouetteRatio: null }
  }

  const excessRatio = totalActual / totalExpected - 1
  const visibilityCount = required.filter(isVisible).length / required.length
  const confidence = Math.min(0.99, 0.55 + visibilityCount * 0.35)

  if (excessRatio > 0.22) {
    return {
      status: 'not-skin-fit',
      confidence,
      excessSilhouetteRatio: excessRatio,
    }
  }

  if (excessRatio < 0.12) {
    return {
      status: 'skin-fit',
      confidence,
      excessSilhouetteRatio: excessRatio,
    }
  }

  return { status: 'unknown', confidence: confidence * 0.5, excessSilhouetteRatio: excessRatio }
}
