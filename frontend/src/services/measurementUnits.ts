import type { MeasurementValues } from '../types/product'

const centimetersPerInch = 2.54

export function convertMeasurementValues(
  values: MeasurementValues,
  fromUnit: 'cm' | 'in',
  toUnit: 'cm' | 'in',
): MeasurementValues {
  if (fromUnit === toUnit) return values

  const factor = fromUnit === 'cm' ? 1 / centimetersPerInch : centimetersPerInch
  function convert(value: string) {
    const numericValue = Number(value)
    return value.trim() && Number.isFinite(numericValue)
      ? String(numericValue * factor)
      : value
  }

  return {
    chest: convert(values.chest),
    waist: convert(values.waist),
    hips: convert(values.hips),
    shoulder: convert(values.shoulder),
    arm: convert(values.arm),
    blouseLength: convert(values.blouseLength),
    skirtLength: convert(values.skirtLength),
  }
}

export function formatMeasurementValues(values: MeasurementValues): MeasurementValues {
  function format(value: string) {
    const numericValue = Number(value)
    return value.trim() && Number.isFinite(numericValue)
      ? numericValue.toFixed(2)
      : value
  }

  return {
    chest: format(values.chest),
    waist: format(values.waist),
    hips: format(values.hips),
    shoulder: format(values.shoulder),
    arm: format(values.arm),
    blouseLength: format(values.blouseLength),
    skirtLength: format(values.skirtLength),
  }
}
