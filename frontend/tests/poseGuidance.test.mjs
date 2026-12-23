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

const { analyzePoseFraming, classifyPoseView } = await loadTypeScriptModule('../src/services/poseFraming.ts')

function makePose({ top = 0.1, bottom = 0.9, centerX = 0.5 } = {}) {
  const landmarks = Array.from({ length: 33 }, () => ({
    x: centerX,
    y: 0.5,
    visibility: 0.1,
  }))
  landmarks[0] = { x: centerX, y: top, visibility: 0.9 }
  landmarks[11] = { x: centerX - 0.1, y: 0.3, visibility: 0.9 }
  landmarks[12] = { x: centerX + 0.1, y: 0.3, visibility: 0.9 }
  landmarks[23] = { x: centerX - 0.08, y: 0.58, visibility: 0.9 }
  landmarks[24] = { x: centerX + 0.08, y: 0.58, visibility: 0.9 }
  landmarks[27] = { x: centerX - 0.05, y: bottom, visibility: 0.9 }
  landmarks[28] = { x: centerX + 0.05, y: bottom, visibility: 0.9 }
  return landmarks
}

test('asks the user to step back when their detected pose fills the frame', () => {
  assert.equal(analyzePoseFraming(makePose({ top: 0.02, bottom: 0.94 })).kind, 'too-close')
})

test('asks the user to come closer when their detected pose is too small', () => {
  assert.equal(analyzePoseFraming(makePose({ top: 0.3, bottom: 0.68 })).kind, 'too-far')
})

test('gives full-body guidance when head or feet are not detected', () => {
  const pose = makePose()
  pose[0].visibility = 0.1
  pose[7].visibility = 0.1
  pose[8].visibility = 0.1
  assert.equal(analyzePoseFraming(pose).kind, 'full-body')
})

test('guides horizontal centering and accepts a centered full-body pose', () => {
  assert.equal(analyzePoseFraming(makePose({ centerX: 0.75 })).kind, 'move-right')
  assert.equal(analyzePoseFraming(makePose({ centerX: 0.25 })).kind, 'move-left')
  assert.equal(analyzePoseFraming(makePose()).kind, 'ready')
})

test('reports no person when pose landmarks are absent', () => {
  assert.equal(analyzePoseFraming(undefined).kind, 'no-person')
})

test('classifies a front-facing pose from body width and a centered face', () => {
  assert.equal(classifyPoseView(makePose()), 'front')
})

test('classifies a back-facing pose when the face is not visible', () => {
  const pose = makePose()
  pose[0].visibility = 0.1
  assert.equal(classifyPoseView(pose), 'back')
})

test('classifies side views by face direction in the camera frame', () => {
  const leftFacing = makePose()
  leftFacing[11].x = 0.46
  leftFacing[12].x = 0.54
  leftFacing[23].x = 0.47
  leftFacing[24].x = 0.53
  leftFacing[0].x = 0.57
  assert.equal(classifyPoseView(leftFacing), 'left')

  const rightFacing = makePose()
  rightFacing[11].x = 0.46
  rightFacing[12].x = 0.54
  rightFacing[23].x = 0.47
  rightFacing[24].x = 0.53
  rightFacing[0].x = 0.43
  assert.equal(classifyPoseView(rightFacing), 'right')
})
