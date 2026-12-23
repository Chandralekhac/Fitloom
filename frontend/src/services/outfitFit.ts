export type OutfitFitStatus =
  | 'skin-fit'
  | 'not-skin-fit'
  | 'analysis-unavailable'
  | ''

export function canTakeMeasurements(status: OutfitFitStatus): boolean {
  return status === 'skin-fit'
}

export function getOutfitFitStatusMessage(status: OutfitFitStatus): string {
  if (status === 'skin-fit') {
    return 'The camera silhouette check accepted this outfit as skin-fit.'
  }
  if (status === 'not-skin-fit') {
    return 'Measurements cannot be taken while the outfit is loose or not skin-fit.'
  }
  if (status === 'analysis-unavailable') {
    return 'Automated outfit-fit analysis could not verify that the clothing is skin-fit. Measurements are blocked until a validated outfit-fit model is available.'
  }
  return 'Automated outfit-fit analysis is required before measurements can start.'
}
