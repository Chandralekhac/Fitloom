import type { MeasurementValues } from '../types/product'

export const measurementFields: {
  key: keyof MeasurementValues
  label: string
  description: string
  minimumCm: number
  maximumCm: number
}[] = [
  {
    key: 'chest',
    label: 'Bust / chest circumference',
    description: 'With a relaxed posture, measure around the fullest part of the bust, keeping the tape level across the back. Do not pull it tight.',
    minimumCm: 40,
    maximumCm: 200,
  },
  {
    key: 'waist',
    label: 'Natural waist circumference',
    description: 'Measure around the narrowest natural waist, usually between the ribs and hips. Keep the tape level and comfortably snug.',
    minimumCm: 30,
    maximumCm: 200,
  },
  {
    key: 'hips',
    label: 'Full hip / seat circumference',
    description: 'With feet together, measure around the fullest part of the hips and seat. Keep the tape level.',
    minimumCm: 40,
    maximumCm: 220,
  },
  {
    key: 'shoulder',
    label: 'Back shoulder width',
    description: 'Measure across the back from one shoulder tip (acromion) to the other, following the body contour. A helper is recommended.',
    minimumCm: 20,
    maximumCm: 80,
  },
  {
    key: 'arm',
    label: 'Sleeve length',
    description: 'With the arm slightly bent, measure from the shoulder tip over the elbow to the intended sleeve end. This is not arm circumference.',
    minimumCm: 10,
    maximumCm: 100,
  },
  {
    key: 'blouseLength',
    label: 'Blouse body length',
    description: 'Measure from the high shoulder point beside the neck, over the bust, to the intended blouse hem. This is not a back-only length.',
    minimumCm: 20,
    maximumCm: 100,
  },
  {
    key: 'skirtLength',
    label: 'Lehenga / skirt length',
    description: 'Measure vertically from the intended waistband position to the desired hem, wearing the footwear planned for the outfit.',
    minimumCm: 30,
    maximumCm: 180,
  },
]

export type MeasurementErrors = Partial<Record<keyof MeasurementValues, string>>

export function validateMeasurementValues(
  values: MeasurementValues,
  unit: 'cm' | 'in',
): MeasurementErrors {
  const errors: MeasurementErrors = {}
  const centimetersPerUnit = unit === 'cm' ? 1 : 2.54

  for (const field of measurementFields) {
    const rawValue = values[field.key].trim()
    const numericValue = Number(rawValue)
    const valueInCentimeters = numericValue * centimetersPerUnit

    if (!rawValue) {
      errors[field.key] = 'This measurement is required.'
    } else if (!Number.isFinite(numericValue) || numericValue <= 0) {
      errors[field.key] = 'Enter a finite number greater than zero.'
    } else if (
      valueInCentimeters < field.minimumCm
      || valueInCentimeters > field.maximumCm
    ) {
      const minimum = unit === 'cm'
        ? field.minimumCm
        : field.minimumCm / centimetersPerUnit
      const maximum = unit === 'cm'
        ? field.maximumCm
        : field.maximumCm / centimetersPerUnit
      errors[field.key] = `Enter a value from ${minimum.toFixed(unit === 'cm' ? 0 : 2)} to ${maximum.toFixed(unit === 'cm' ? 0 : 2)} ${unit}. These are broad sanity limits, not tailoring tolerances.`
    }
  }

  return errors
}
