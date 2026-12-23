import {
  FilesetResolver,
  PoseLandmarker,
} from '@mediapipe/tasks-vision'
import wasmBinaryUrl from '@mediapipe/tasks-vision/vision_wasm_internal.wasm?url'
import wasmLoaderUrl from '@mediapipe/tasks-vision/vision_wasm_internal.js?url'
import type { NormalizedLandmark } from '@mediapipe/tasks-vision'

const poseModelUrl = 'https://storage.googleapis.com/mediapipe-models/pose_landmarker/pose_landmarker_lite/float16/1/pose_landmarker_lite.task'
export { analyzePoseFraming } from './poseFraming'
export type { PoseFraming, PoseFramingKind } from './poseFraming'

const landmarkVisibilityThreshold = 0.45

function isVisible(landmark: NormalizedLandmark | undefined): landmark is NormalizedLandmark {
  return landmark !== undefined
    && (landmark.visibility ?? 0) >= landmarkVisibilityThreshold
    && Number.isFinite(landmark.x)
    && Number.isFinite(landmark.y)
}

export async function createPoseLandmarker(): Promise<PoseLandmarker> {
  const fileset = await FilesetResolver.forVisionTasks('/')
  const wasmFiles = {
    ...fileset,
    wasmLoaderPath: wasmLoaderUrl,
    wasmBinaryPath: wasmBinaryUrl,
  }
  const options = {
    baseOptions: {
      modelAssetPath: poseModelUrl,
      delegate: 'GPU' as const,
    },
    runningMode: 'VIDEO' as const,
    numPoses: 1,
    minPoseDetectionConfidence: 0.55,
    minPosePresenceConfidence: 0.55,
    minTrackingConfidence: 0.55,
    outputSegmentationMasks: true,
  }

  try {
    return await PoseLandmarker.createFromOptions(wasmFiles, options)
  } catch {
    return await PoseLandmarker.createFromOptions(wasmFiles, {
      ...options,
      baseOptions: { ...options.baseOptions, delegate: 'CPU' },
    })
  }
}

const poseConnections: ReadonlyArray<readonly [number, number]> = [
  [0, 7], [0, 8], [7, 11], [8, 12], [11, 12],
  [11, 13], [13, 15], [12, 14], [14, 16],
  [11, 23], [12, 24], [23, 24], [23, 25], [25, 27], [24, 26], [26, 28],
]

export function drawPoseLandmarks(
  canvas: HTMLCanvasElement,
  width: number,
  height: number,
  landmarks: NormalizedLandmark[] | undefined,
) {
  if (canvas.width !== width) canvas.width = width
  if (canvas.height !== height) canvas.height = height
  const context = canvas.getContext('2d')
  if (!context) return

  context.clearRect(0, 0, width, height)
  if (!landmarks) return

  context.strokeStyle = '#fffefa'
  context.fillStyle = '#d8cbb7'
  context.lineWidth = Math.max(2, width / 240)
  context.lineCap = 'round'
  for (const [fromIndex, toIndex] of poseConnections) {
    const from = landmarks[fromIndex]
    const to = landmarks[toIndex]
    if (!isVisible(from) || !isVisible(to)) continue
    context.beginPath()
    context.moveTo(from.x * width, from.y * height)
    context.lineTo(to.x * width, to.y * height)
    context.stroke()
  }

  for (const landmark of landmarks) {
    if (!isVisible(landmark)) continue
    context.beginPath()
    context.arc(landmark.x * width, landmark.y * height, Math.max(3, width / 100), 0, Math.PI * 2)
    context.fill()
  }
}
