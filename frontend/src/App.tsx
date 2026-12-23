import { useCallback, useEffect, useMemo, useState } from 'react'
import { BottomNav } from './components/BottomNav'
import { Header } from './components/Header'
import { ProductCard } from './components/ProductCard'
import { SideMenu } from './components/SideMenu'
import { CameraGuidePage } from './pages/CameraGuidePage'
import { CameraSetupPage } from './pages/CameraSetupPage'
import { CategoryPage } from './pages/CategoryPage'
import { DesignJournalPage } from './pages/DesignJournalPage'
import { DesignComposerPage } from './pages/DesignComposerPage'
import { HomePage } from './pages/HomePage'
import { MeasurementsPage } from './pages/MeasurementsPage'
import { MeasurementPreviewPage } from './pages/MeasurementPreviewPage'
import { ProductDetailPage } from './pages/ProductDetailPage'
import { StandardFitPage } from './pages/StandardFitPage'
import { ShoppingBagPage } from './pages/ShoppingBagPage'
import { convertMeasurementValues } from './services/measurementUnits'
import { getScreenPath, resolveAppRoute } from './services/navigation'
import {
  deleteMeasurementProfile,
  loadMeasurementProfile,
  saveMeasurementProfile,
  updateMeasurement,
  type CaptureSessionDraft,
} from './services/measurementProfiles'
import type {
  MeasurementCaptureContext,
  MeasurementSource,
} from './services/measurementProfiles'
import type { CartItem, MeasurementSet, MeasurementValues, Product, Screen } from './types/product'
import './App.css'

const categories = {
  'Custom Fit': ['Lehenga', 'Saree', 'Sharara', 'Kurta', 'Anarkali'],
  'Standard Fit': ['Curvy', 'Sleepwear', 'Western', 'Ethnic', 'Co-ord sets'],
  More: ['Handbags', 'Footwear', 'Accessories'],
}

const lehengaImageFiles = [
  'Lehenga.jpg',
  ...Array.from({ length: 10 }, (_, index) => `Lehenga (${index + 1}).jpg`),
  'Lehenga.webp',
]

function createLehengaProduct(fileName: string, index: number): Product {
  return {
    id: `lehenga-${index + 1}`,
    name: `Lehenga ${index + 1}`,
    category: 'Lehenga',
    price: 'Reference only',
    description: 'Image provided for the Lehenga category. Fabric and construction details have not been verified.',
    colors: ['#d8cbb7'],
    referenceStatus: 'user-provided-image',
    imageUrl: `/images/ethnic-wear/${encodeURI(fileName)}`,
  }
}

const featuredProduct = createLehengaProduct(lehengaImageFiles[0], 0)
const customProducts: Product[] = [
  featuredProduct,
  ...lehengaImageFiles.slice(1).map((fileName, index) => createLehengaProduct(fileName, index + 1)),
]

const initialMeasurementValues: MeasurementValues = {
  chest: '',
  waist: '',
  hips: '',
  shoulder: '',
  arm: '',
  blouseLength: '',
  skirtLength: '',
}

const initialMeasurements: MeasurementSet = {
  values: initialMeasurementValues,
  unit: 'cm',
}

function App() {
  const initialRoute = useMemo(() => resolveAppRoute(
    window.location.pathname,
    Object.values(categories).flat(),
    customProducts,
  ), [])
  const [screen, setScreenState] = useState<Screen>(initialRoute.screen)
  const [menuOpen, setMenuOpen] = useState(false)
  const [activeCategory, setActiveCategory] = useState(initialRoute.category ?? 'Lehenga')
  const [selectedProduct, setSelectedProduct] = useState(initialRoute.product ?? featuredProduct)
  const [favorites, setFavorites] = useState<string[]>([])
  const [cartItems, setCartItems] = useState<CartItem[]>([])
  const [lastAddedProductKey, setLastAddedProductKey] = useState<string | null>(null)
  const [measurements, setMeasurements] = useState(initialMeasurements)
  const [measurementsReviewed, setMeasurementsReviewed] = useState(false)
  const [measurementSource, setMeasurementSource] = useState<MeasurementSource>('manual')
  const [captureContext, setCaptureContext] = useState<MeasurementCaptureContext | null>(null)
  const [captureSessionDraft, setCaptureSessionDraft] = useState<CaptureSessionDraft | null>(null)
  const [captureSessionId, setCaptureSessionId] = useState<string | null>(null)
  const [outfitFitConfirmed, setOutfitFitConfirmed] = useState(false)
  const [hasSavedMeasurements, setHasSavedMeasurements] = useState(false)
  const [hasUnsavedMeasurementChanges, setHasUnsavedMeasurementChanges] = useState(false)
  const [isSavingMeasurements, setIsSavingMeasurements] = useState(false)
  const [isDeletingMeasurements, setIsDeletingMeasurements] = useState(false)
  const [measurementSaveError, setMeasurementSaveError] = useState('')
  const [savedMeasurementSnapshot, setSavedMeasurementSnapshot] = useState<MeasurementValues>(initialMeasurementValues)
  const [cameraError, setCameraError] = useState('')
  const [cameraStream, setCameraStream] = useState<MediaStream | null>(null)
  const [tailorDraftSaved, setTailorDraftSaved] = useState(false)
  const [tailorTermsAccepted, setTailorTermsAccepted] = useState(false)
  const [tailorAddress, setTailorAddress] = useState('')
  const [tailorPhone, setTailorPhone] = useState('')
  const [designDescription, setDesignDescription] = useState('')

  const setScreen = useCallback((destination: Screen, pathOverride?: string) => {
    const path = pathOverride
      ?? getScreenPath(destination, activeCategory, selectedProduct.id)
    if (window.location.pathname !== path) {
      window.history.pushState({ screen: destination }, '', path)
    }
    setScreenState(destination)
  }, [activeCategory, selectedProduct.id])

  function goBack(destination: Screen) {
    const previousState = window.history.state as { screen?: Screen } | null
    if (previousState?.screen === destination) {
      window.history.back()
      return
    }
    setScreen(destination)
  }

  useEffect(() => {
    if (screen !== 'splash') return
    const timer = window.setTimeout(() => setScreen('home'), 1550)
    return () => window.clearTimeout(timer)
  }, [screen, setScreen])

  useEffect(() => {
    const path = getScreenPath(
      initialRoute.screen,
      initialRoute.category ?? 'Lehenga',
      initialRoute.product?.id ?? featuredProduct.id,
    )
    window.history.replaceState({ screen: initialRoute.screen }, '', path)
  }, [initialRoute])

  useEffect(() => {
    function handlePopState() {
      const route = resolveAppRoute(
        window.location.pathname,
        Object.values(categories).flat(),
        customProducts,
      )
      setScreenState(route.screen)
      if (route.category) setActiveCategory(route.category)
      if (route.product) setSelectedProduct(route.product)
      setMenuOpen(false)
    }

    window.addEventListener('popstate', handlePopState)
    return () => window.removeEventListener('popstate', handlePopState)
  }, [])

  useEffect(() => {
    let cancelled = false

    async function loadSavedMeasurements() {
      try {
        const profile = await loadMeasurementProfile()
        if (cancelled || !profile) return

        setMeasurements({
          unit: 'cm',
          values: {
            chest: String(profile.values.chest),
            waist: String(profile.values.waist),
            hips: String(profile.values.hips),
            shoulder: String(profile.values.shoulder),
            arm: String(profile.values.arm),
            blouseLength: String(profile.values.blouseLength),
            skirtLength: String(profile.values.skirtLength),
          },
        })
        setMeasurementSource(profile.source)
        setCaptureContext(profile.captureContext)
        setCaptureSessionId(profile.captureSessionId ?? null)
        setHasSavedMeasurements(true)
        setSavedMeasurementSnapshot({
          chest: String(profile.values.chest),
          waist: String(profile.values.waist),
          hips: String(profile.values.hips),
          shoulder: String(profile.values.shoulder),
          arm: String(profile.values.arm),
          blouseLength: String(profile.values.blouseLength),
          skirtLength: String(profile.values.skirtLength),
        })
      } catch (error) {
        if (!cancelled) {
          const reason = error instanceof Error
            ? error.message
            : 'The measurement service is unavailable. Check the API database connection and try again.'
          setMeasurementSaveError(`Previously saved measurements could not be loaded. ${reason}`)
        }
      }
    }

    void loadSavedMeasurements()
    return () => {
      cancelled = true
    }
  }, [])

  useEffect(() => {
    if (screen !== 'camera-guide') return

    let stream: MediaStream | null = null
    let cancelled = false

    async function startCamera() {
      try {
        if (!navigator.mediaDevices?.getUserMedia) {
          throw new Error('Camera access is not available in this browser.')
        }

        stream = await navigator.mediaDevices.getUserMedia({
          audio: false,
          video: { facingMode: 'user' },
        })

        if (cancelled) {
          stream.getTracks().forEach((track) => track.stop())
        } else {
          setCameraStream(stream)
        }
      } catch {
        if (!cancelled) {
          setCameraError('Camera access was unavailable or declined. You can enter measurements manually instead.')
          setScreen('camera-setup')
        }
      }
    }

    void startCamera()
    return () => {
      cancelled = true
      stream?.getTracks().forEach((track) => track.stop())
      setCameraStream(null)
    }
  }, [screen, setScreen])

  function toggleFavorite(productId: string) {
    setFavorites((current) => current.includes(productId)
      ? current.filter((id) => id !== productId)
      : [...current, productId])
  }

  function addToBag(product: Product, size: string) {
    setCartItems((current) => {
      const existing = current.find((item) => item.product.id === product.id && item.size === size)
      return existing
        ? current.map((item) => item.product.id === product.id
          && item.size === size
          ? { ...item, quantity: item.quantity + 1 }
          : item)
        : [...current, { product, size, quantity: 1 }]
    })
    setLastAddedProductKey(`${product.id}:${size}`)
  }

  function updateBagQuantity(productId: string, size: string, quantity: number) {
    setCartItems((current) => current.map((item) => item.product.id === productId
      && item.size === size
      ? { ...item, quantity }
      : item))
  }

  function removeFromBag(productId: string, size: string) {
    setCartItems((current) => current.filter((item) => item.product.id !== productId || item.size !== size))
  }

  function openCategory(category: string, destination: Screen = 'category') {
    setActiveCategory(category)
    setMenuOpen(false)
    setScreen(destination, destination === 'category'
      ? getScreenPath('category', category, selectedProduct.id)
      : undefined)
  }

  function openTailorDraft() {
    setTailorDraftSaved(false)
    setTailorTermsAccepted(false)
    setTailorAddress('')
    setTailorPhone('')
    setScreen('tailor')
  }

  function openProduct(product: Product) {
    setSelectedProduct(product)
    setActiveCategory(product.category)
    setScreen('product', getScreenPath('product', product.category, product.id))
  }

  function updateMeasurementValues(values: MeasurementValues, unit: 'cm' | 'in') {
    setMeasurements((current) => ({
      ...current,
      values: convertMeasurementValues(values, unit, 'cm'),
    }))
    setHasUnsavedMeasurementChanges(true)
    setMeasurementSaveError('')
    setMeasurementsReviewed(false)
    setSavedMeasurementSnapshot(initialMeasurementValues)
  }

  function updateMeasurementUnit(unit: 'cm' | 'in') {
    setMeasurements((current) => ({ ...current, unit }))
    setMeasurementsReviewed(false)
  }

  async function requestCamera() {
    setCameraError('')
    setScreen('camera-guide')
  }

  function startManualMeasurements() {
    setMeasurementSource('manual')
    setCaptureContext(null)
    setCaptureSessionDraft(null)
    setCaptureSessionId(null)
    setHasUnsavedMeasurementChanges(true)
    setScreen('measurements')
  }

  async function saveMeasurements() {
    setIsSavingMeasurements(true)
    setMeasurementSaveError('')
    try {
      const savedProfile = await saveMeasurementProfile(
        measurements.values,
        measurementSource,
        captureContext ?? undefined,
        captureSessionDraft ?? undefined,
        captureSessionId,
      )
      if (hasSavedMeasurements) {
        for (const key of Object.keys(measurements.values) as Array<keyof MeasurementValues>) {
          if (String(measurements.values[key]) !== String(savedMeasurementSnapshot[key])) {
            await updateMeasurement(
              key,
              Number(measurements.values[key]),
              'cm',
            )
          }
        }
      }
      setMeasurements((current) => ({ ...current, unit: savedProfile.unit }))
      setMeasurementSource(savedProfile.source)
      setCaptureContext(savedProfile.captureContext)
      setCaptureSessionId(savedProfile.captureSessionId ?? null)
      setCaptureSessionDraft(null)
      setHasSavedMeasurements(true)
      setHasUnsavedMeasurementChanges(false)
      setMeasurementsReviewed(true)
      setSavedMeasurementSnapshot({
        chest: String(measurements.values.chest),
        waist: String(measurements.values.waist),
        hips: String(measurements.values.hips),
        shoulder: String(measurements.values.shoulder),
        arm: String(measurements.values.arm),
        blouseLength: String(measurements.values.blouseLength),
        skirtLength: String(measurements.values.skirtLength),
      })
      setScreen('measurement-preview')
    } catch (error) {
      setMeasurementSaveError(
        `Measurements were not saved: ${error instanceof Error ? error.message : 'Unknown error.'}`,
      )
    } finally {
      setIsSavingMeasurements(false)
    }
  }

  async function deleteMeasurements() {
    if (!window.confirm('Delete the measurements saved in your Fitloom database profile? This cannot be undone.')) {
      return
    }

    setIsDeletingMeasurements(true)
    setMeasurementSaveError('')
    try {
      await deleteMeasurementProfile()
      setMeasurements(initialMeasurements)
      setMeasurementSource('manual')
      setCaptureContext(null)
      setCaptureSessionDraft(null)
      setCaptureSessionId(null)
      setHasSavedMeasurements(false)
      setHasUnsavedMeasurementChanges(false)
      setMeasurementsReviewed(false)
      setOutfitFitConfirmed(false)
    } catch (error) {
      setMeasurementSaveError(
        `Measurements could not be deleted: ${error instanceof Error ? error.message : 'Unknown error.'}`,
      )
    } finally {
      setIsDeletingMeasurements(false)
    }
  }

  if (screen === 'splash') {
    return (
      <main className="splash-screen" aria-label="Fitloom">
        <button className="splash-mark" type="button" onClick={() => setScreen('home')}>
          <span className="splash-word">fitloom</span>
          <span className="splash-monogram">f</span>
        </button>
        <p>MADE FOR YOUR MEASURE</p>
      </main>
    )
  }

  const isProductScreen = screen === 'product'
  const showHeader = screen !== 'camera-guide'

  return (
    <div className="app-shell">
      {showHeader && (
        <Header
          onHome={() => setScreen('home')}
          onMenu={() => setMenuOpen(true)}
          onFavorites={() => setScreen('favorites')}
          favoriteCount={favorites.length}
        />
      )}

      <main className="screen-content">
        {screen === 'home' && (
          <HomePage
            product={featuredProduct}
            isFavorite={favorites.includes(featuredProduct.id)}
            onToggleFavorite={() => toggleFavorite(featuredProduct.id)}
            onCustom={() => openCategory('Lehenga')}
            onStandard={() => setScreen('standard')}
            onDescribe={() => setScreen('design')}
          />
        )}
        {screen === 'category' && (
          <CategoryPage
            category={activeCategory}
            products={customProducts}
            favorites={favorites}
            onBack={() => goBack('home')}
            onSelectProduct={openProduct}
            onToggleFavorite={toggleFavorite}
          />
        )}
        {isProductScreen && (
          <ProductDetailPage
            product={selectedProduct}
            isFavorite={favorites.includes(selectedProduct.id)}
            onBack={() => goBack('category')}
            onToggleFavorite={() => toggleFavorite(selectedProduct.id)}
            onMeasure={() => {
              setCameraError('')
              setOutfitFitConfirmed(false)
              setScreen('camera-setup')
            }}
            onManualMeasure={() => {
              setCameraError('')
              setOutfitFitConfirmed(true)
              startManualMeasurements()
            }}
            onTailor={openTailorDraft}
          />
        )}
        {screen === 'design-composer' && (
          <DesignComposerPage
            product={selectedProduct}
            description={designDescription}
            measurementsReviewed={measurementsReviewed}
            onDescriptionChange={setDesignDescription}
            onBack={() => goBack('product')}
            onContinueToMeasurements={() => {
              setMeasurementsReviewed(false)
              setMeasurementSource('manual')
              setCaptureContext(null)
              setCaptureSessionDraft(null)
              setCaptureSessionId(null)
              setHasUnsavedMeasurementChanges(true)
              setScreen('measurements')
            }}
          />
        )}
        {screen === 'camera-setup' && (
          <CameraSetupPage
            productName={selectedProduct.name}
            error={cameraError}
            onBack={() => goBack('product')}
            onOpenCameraGuide={(context) => {
              setCaptureContext(context)
              setCaptureSessionDraft(null)
              setCaptureSessionId(null)
              void requestCamera()
            }}
          />
        )}
        {screen === 'camera-guide' && (
          <CameraGuidePage
            stream={cameraStream}
            onBack={() => goBack('camera-setup')}
            onContinue={(sessionDraft) => {
              setOutfitFitConfirmed(true)
              setMeasurementSource('camera-assisted-manual')
              setCaptureSessionDraft(sessionDraft)
              setCaptureSessionId(null)
              setHasUnsavedMeasurementChanges(true)
              setMeasurementSaveError('')
              setScreen('measurements')
            }}
          />
        )}
        {screen === 'measurements' && (
          <MeasurementsPage
            canonicalValues={measurements.values}
            unit={measurements.unit}
            garmentName={selectedProduct.name}
            garmentCategory={selectedProduct.category}
            source={measurementSource}
            captureContext={captureContext}
            hasSavedMeasurements={hasSavedMeasurements}
            hasUnsavedChanges={hasUnsavedMeasurementChanges}
            isSaving={isSavingMeasurements}
            isDeleting={isDeletingMeasurements}
            saveError={measurementSaveError}
            onDelete={() => void deleteMeasurements()}
            onValuesChange={updateMeasurementValues}
            onUnitChange={updateMeasurementUnit}
            onBack={() => goBack(measurementSource === 'camera-assisted-manual' ? 'camera-setup' : 'product')}
            onSave={() => setScreen('measurement-review')}
            outfitFitConfirmed={outfitFitConfirmed}
          />
        )}
        {screen === 'measurement-review' && (
          <MeasurementsPage
            canonicalValues={measurements.values}
            unit={measurements.unit}
            garmentName={selectedProduct.name}
            garmentCategory={selectedProduct.category}
            review
            source={measurementSource}
            captureContext={captureContext}
            hasSavedMeasurements={hasSavedMeasurements}
            hasUnsavedChanges={hasUnsavedMeasurementChanges}
            isSaving={isSavingMeasurements}
            isDeleting={isDeletingMeasurements}
            saveError={measurementSaveError}
            onDelete={() => void deleteMeasurements()}
            onValuesChange={updateMeasurementValues}
            onUnitChange={updateMeasurementUnit}
            onBack={() => goBack('measurements')}
            onSave={() => void saveMeasurements()}
            outfitFitConfirmed={outfitFitConfirmed}
          />
        )}
        {screen === 'measurement-preview' && (
          <MeasurementPreviewPage
            product={selectedProduct}
            measurements={measurements}
            captureContext={captureContext}
            onEditMeasurements={() => goBack('measurements')}
            onContinue={() => setScreen('design-composer')}
          />
        )}
        {screen === 'tailor' && (
          <section className="flow-page">
            <button className="back-link" type="button" onClick={() => setScreen('product')}>← Back to design</button>
            <p className="eyebrow">TAILOR VISIT · REQUEST</p>
            <h1>Bring a tailor<br /><em>to you.</em></h1>
            <p className="page-intro">Share your visit details for a tailor to measure you at home. This creates a request only and does not confirm an appointment.</p>
            <div className="draft-card">
              <span className="draft-icon">✳</span>
              <div><strong>{selectedProduct.name}</strong><p>Custom tailoring consultation</p></div>
              <span className="status-pill">DRAFT</span>
            </div>
            <div className="tailor-visit-form">
              <label>
                <span>Visit address</span>
                <textarea
                  value={tailorAddress}
                  onChange={(event) => setTailorAddress(event.target.value)}
                  placeholder="House or flat number, area, city"
                  rows={3}
                />
              </label>
              <label>
                <span>Phone number</span>
                <input
                  type="tel"
                  value={tailorPhone}
                  onChange={(event) => setTailorPhone(event.target.value)}
                  placeholder="Mobile number"
                />
              </label>
            </div>
            <label className="terms-check">
              <input
                type="checkbox"
                id="tailor-terms"
                checked={tailorTermsAccepted}
                onChange={(event) => setTailorTermsAccepted(event.target.checked)}
              />
              <span>I agree to share these visit details for a tailor request.</span>
            </label>
            <button
              className="primary-button full-button"
              type="button"
              onClick={() => setTailorDraftSaved(true)}
              disabled={!tailorTermsAccepted || !tailorAddress.trim() || !tailorPhone.trim()}
            >
              Request a home visit <span aria-hidden="true">↗</span>
            </button>
            {tailorDraftSaved && <p className="inline-success" role="status">Visit request saved for this session. No tailor has been contacted or booked.</p>}
          </section>
        )}
        {screen === 'standard' && (
          <StandardFitPage
            cartCount={cartItems.reduce((count, item) => count + item.quantity, 0)}
            addedProductKey={lastAddedProductKey}
            onAddToCart={addToBag}
            onBuyNow={(product, size) => {
              addToBag(product, size)
              setScreen('bag')
            }}
            onOpenBag={() => setScreen('bag')}
            onBack={() => setScreen('home')}
          />
        )}
        {screen === 'bag' && (
          <ShoppingBagPage
            items={cartItems}
            onQuantityChange={updateBagQuantity}
            onRemove={removeFromBag}
            onContinueShopping={() => setScreen('standard')}
          />
        )}
        {screen === 'design' && <DesignJournalPage onBack={() => setScreen('home')} />}
        {screen === 'favorites' && (
          <section className="flow-page">
            <button className="back-link" type="button" onClick={() => setScreen('home')}>← Home</button>
            <p className="eyebrow">YOUR SAVED PIECES</p>
            <h1>A few things<br />you <em>love.</em></h1>
            {favorites.length === 0
              ? <p className="empty-state">Your favourites will find a home here. Tap the heart on a piece to save it.</p>
              : <div className="product-grid">
                  {customProducts.filter((product) => favorites.includes(product.id)).map((product, index) => (
                    <ProductCard
                      key={product.id}
                      product={product}
                      index={index}
                      isFavorite
                      onOpen={() => openProduct(product)}
                      onToggleFavorite={() => toggleFavorite(product.id)}
                    />
                  ))}
                </div>}
          </section>
        )}
      </main>

      {menuOpen && (
        <SideMenu
          categories={categories}
          onClose={() => setMenuOpen(false)}
          onSelect={(category) => openCategory(
            category,
            categories['Standard Fit'].includes(category) ? 'standard' : 'category',
          )}
        />
      )}

      {showHeader && (
        <BottomNav
          current={screen}
          cartCount={cartItems.reduce((count, item) => count + item.quantity, 0)}
          onNavigate={(destination) => setScreen(destination)}
        />
      )}
    </div>
  )
}

export default App
