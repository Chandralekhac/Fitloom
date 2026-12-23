import assert from 'node:assert/strict'
import { readFile } from 'node:fs/promises'
import { test } from 'node:test'
import ts from 'typescript'

async function loadTypeScriptModule(path) {
  const source = await readFile(new URL(path, import.meta.url), 'utf8')
  const { outputText } = ts.transpileModule(source, {
    compilerOptions: { module: ts.ModuleKind.ESNext, target: ts.ScriptTarget.ES2022 },
  })
  return import(`data:text/javascript;base64,${Buffer.from(outputText).toString('base64')}`)
}

const units = await loadTypeScriptModule('../src/services/measurementUnits.ts')
const validation = await loadTypeScriptModule('../src/services/measurementValidation.ts')
const profiles = await loadTypeScriptModule('../src/services/measurementProfiles.ts')
const outfitFit = await loadTypeScriptModule('../src/services/outfitFit.ts')
const poseFraming = await loadTypeScriptModule('../src/services/poseFraming.ts')

const validValues = {
  chest: '92',
  waist: '74',
  hips: '100',
  shoulder: '40',
  arm: '58',
  blouseLength: '38',
  skirtLength: '100',
}

test('unit conversion preserves canonical precision and empty drafts', () => {
  const inches = units.convertMeasurementValues(validValues, 'cm', 'in')
  const roundTrip = units.convertMeasurementValues(inches, 'in', 'cm')

  assert.ok(Math.abs(Number(roundTrip.chest) - Number(validValues.chest)) < 1e-10)
  assert.equal(roundTrip.waist, validValues.waist)
  assert.equal(units.convertMeasurementValues({ ...validValues, chest: '' }, 'cm', 'in').chest, '')
  assert.equal(units.formatMeasurementValues({ ...validValues, chest: '91.236' }).chest, '91.24')
})

test('measurement validation accepts plausible positive values in centimetres and inches', () => {
  assert.deepEqual(validation.validateMeasurementValues(validValues, 'cm'), {})
  const inches = units.convertMeasurementValues(validValues, 'cm', 'in')
  assert.deepEqual(validation.validateMeasurementValues(inches, 'in'), {})
})

test('measurement validation rejects missing, non-finite, non-positive, and implausible values', () => {
  const invalidValues = {
    ...validValues,
    chest: '',
    waist: 'Infinity',
    hips: '0',
    shoulder: '81',
    arm: '-1',
    blouseLength: 'not-a-number',
    skirtLength: '181',
  }

  assert.deepEqual(
    Object.keys(validation.validateMeasurementValues(invalidValues, 'cm')).sort(),
    ['arm', 'blouseLength', 'chest', 'hips', 'shoulder', 'skirtLength', 'waist'],
  )
})

test('four-view session metadata is complete and does not invent calibration or model confidence', () => {
  const session = profiles.createFourViewCaptureSessionDraft()

  assert.equal(session.captureMode, 'four-view')
  assert.equal(session.calibrationMethod, 'none')
  assert.deepEqual(session.views.map((view) => view.view), ['front', 'left', 'back', 'right'])
  assert.ok(session.views.every((view) => view.framingStatus === 'full-body-ready'))
  assert.ok(session.views.every((view) => view.confidence === undefined))
  assert.ok(session.views.every((view) => !('image' in view) && !('video' in view)))
})

test('free hand measurement requires automated skin-fit analysis', () => {
  assert.equal(outfitFit.canTakeMeasurements('skin-fit'), true)
  assert.equal(outfitFit.canTakeMeasurements('not-skin-fit'), false)
  assert.equal(outfitFit.canTakeMeasurements('analysis-unavailable'), false)
  assert.equal(outfitFit.canTakeMeasurements(''), false)
  assert.match(outfitFit.getOutfitFitStatusMessage('analysis-unavailable'), /blocked/i)
})

test('silhouette analysis identifies loose clothing and conservative unknown cases', () => {
  const landmarks = Array.from({ length: 29 }, () => ({ x: 0.5, y: 0.5, visibility: 1 }))
  landmarks[0] = { x: 0.5, y: 0.1, visibility: 1 }
  landmarks[11] = { x: 0.40, y: 0.25, visibility: 1 }
  landmarks[12] = { x: 0.60, y: 0.25, visibility: 1 }
  landmarks[23] = { x: 0.40, y: 0.55, visibility: 1 }
  landmarks[24] = { x: 0.60, y: 0.55, visibility: 1 }
  landmarks[25] = { x: 0.44, y: 0.78, visibility: 1 }
  landmarks[26] = { x: 0.56, y: 0.78, visibility: 1 }
  landmarks[27] = { x: 0.44, y: 0.9, visibility: 1 }
  landmarks[28] = { x: 0.56, y: 0.9, visibility: 1 }

  function maskForPadding(paddingColumns) {
    const width = 100
    const height = 100
    const values = new Float32Array(width * height)
    for (let y = 20; y <= 80; y += 1) {
      const left = 40 - paddingColumns
      const right = 60 + paddingColumns
      for (let x = left; x <= right; x += 1) values[y * width + x] = 1
    }
    return {
      width,
      height,
      hasFloat32Array: () => true,
      getAsFloat32Array: () => values,
      hasUint8Array: () => false,
      getAsUint8Array: () => new Uint8Array(),
      close: () => {},
    }
  }

  const tight = poseFraming.analyzeOutfitFit(landmarks, maskForPadding(0))
  const loose = poseFraming.analyzeOutfitFit(landmarks, maskForPadding(12))
  assert.equal(tight.status, 'skin-fit')
  assert.equal(loose.status, 'not-skin-fit')
  assert.equal(poseFraming.analyzeOutfitFit(landmarks, undefined).status, 'unknown')

  landmarks[0] = { x: 0.7, y: 0.1, visibility: 1 }
  assert.equal(poseFraming.analyzeOutfitFit(landmarks, maskForPadding(0)).status, 'unknown')
})
