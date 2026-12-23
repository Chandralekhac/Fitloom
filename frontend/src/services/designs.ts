import type { CreateDesignRequest, Design } from '../types/design'

const apiBaseUrl = import.meta.env.VITE_API_BASE_URL ?? ''

async function requestDesigns<T>(path: string, options?: RequestInit): Promise<T> {
  const response = await fetch(`${apiBaseUrl}${path}`, options)

  if (!response.ok) {
    if (response.status === 400) {
      throw new Error('Please enter a description of up to 2,000 characters.')
    }
    if (response.status === 404) {
      throw new Error('That design could not be found.')
    }
    throw new Error('We couldn’t reach your design journal. Please try again.')
  }

  return (await response.json()) as T
}

export function createDesign(request: CreateDesignRequest): Promise<Design> {
  return requestDesigns<Design>('/api/designs', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(request),
  })
}

export function getDesigns(): Promise<Design[]> {
  return requestDesigns<Design[]>('/api/designs')
}

export function getDesign(id: number): Promise<Design> {
  return requestDesigns<Design>(`/api/designs/${id}`)
}
