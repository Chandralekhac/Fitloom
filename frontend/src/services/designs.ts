import type { CreateDesignRequest, Design } from '../types/design'

const apiBaseUrl = import.meta.env.VITE_API_BASE_URL ?? ''

export async function createDesign(request: CreateDesignRequest): Promise<Design> {
  const response = await fetch(`${apiBaseUrl}/api/designs`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(request),
  })

  if (!response.ok) {
    const message = response.status === 400
      ? 'Please enter a description of up to 2,000 characters.'
      : 'We couldn’t save your design. Please try again.'
    throw new Error(message)
  }

  return (await response.json()) as Design
}
