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

const navigation = await loadTypeScriptModule('../src/services/navigation.ts')
const categories = ['Lehenga', 'Standard Fit', 'Handbags']
const products = [
  { id: 'lehenga-1', name: 'Lehenga 1', category: 'Lehenga' },
]

test('screen navigation generates meaningful browser paths', () => {
  assert.equal(navigation.getScreenPath('home', 'Lehenga', 'lehenga-1'), '/home')
  assert.equal(navigation.getScreenPath('category', 'Standard Fit', 'lehenga-1'), '/collections/standard-fit')
  assert.equal(navigation.getScreenPath('product', 'Lehenga', 'lehenga-1'), '/products/lehenga-1')
  assert.equal(navigation.getScreenPath('camera-setup', 'Lehenga', 'lehenga-1'), '/measurements/method')
  assert.equal(navigation.getScreenPath('camera-guide', 'Lehenga', 'lehenga-1'), '/measurements/camera')
  assert.equal(navigation.getScreenPath('measurement-review', 'Lehenga', 'lehenga-1'), '/measurements/review')
  assert.equal(navigation.getScreenPath('measurement-preview', 'Lehenga', 'lehenga-1'), '/measurements/preview')
})

test('deep links restore known product and category pages', () => {
  assert.deepEqual(
    navigation.resolveAppRoute('/products/lehenga-1', categories, products),
    { screen: 'product', category: 'Lehenga', product: products[0] },
  )
  assert.deepEqual(
    navigation.resolveAppRoute('/collections/standard-fit/', categories, products),
    { screen: 'category', category: 'Standard Fit' },
  )
})

test('direct camera URL does not bypass camera consent', () => {
  assert.equal(
    navigation.resolveAppRoute('/measurements/camera', categories, products).screen,
    'camera-setup',
  )
})
