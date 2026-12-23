import type { CSSProperties } from 'react'

interface GarmentArtProps {
  color?: string
  variant?: number
  label?: string
  className?: string
}

export function GarmentArt({ color = '#d8cbb7', variant = 0, label = 'Fitloom design', className = '' }: GarmentArtProps) {
  const imageLabel = label.trim()
    ? `Illustrative placeholder, not a real garment photograph: ${label}`
    : 'Illustrative garment placeholder, not a real garment photograph'

  return (
    <div className={`garment-art garment-tone-${variant % 4} ${className}`} style={{ '--garment-color': color } as CSSProperties}>
      <span className="art-sun-disc" />
      <span className="art-orbit-ring" />
      <svg className="garment-illustration" viewBox="0 0 260 360" role="img" aria-label={imageLabel}>
        <path className="garment-shadow" d="M93 76 58 102 22 159l36 22 23-34-15 95 18 91h92l18-91-15-95 23 34 36-22-36-57-35-26-18-10H93z" />
        <path className="garment-shape" d={variant % 2 === 0
          ? 'M94 75 64 99 34 151l23 15 26-34-12 80-14 107h106l-14-107-12-80 26 34 23-15-30-52-30-24-16-9H94z'
          : 'M96 75 65 98l-27 52 24 15 23-34-10 77-29 131h114l-29-131-10-77 23 34 24-15-27-52-31-23-15-9H96z'} />
        <path className="garment-neck" d="m95 76 35 53 35-53-17-10h-36z" />
        <path className="garment-detail" d="M130 130v145m-52-77h104m-97 33h90m-84 31h78" />
        <path className="garment-embroidery" d="m106 158 5 6-5 6-5-6zm48 0 5 6-5 6-5-6zm-48 39 5 6-5 6-5-6zm48 0 5 6-5 6-5-6zm-24-80 4 5-4 5-4-5z" />
      </svg>
      <span className="art-label">ILLUSTRATIVE PLACEHOLDER</span>
    </div>
  )
}
