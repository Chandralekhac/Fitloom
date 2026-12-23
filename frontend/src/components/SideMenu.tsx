import { useEffect } from 'react'

interface SideMenuProps {
  categories: Record<string, string[]>
  onClose: () => void
  onSelect: (category: string) => void
}

export function SideMenu({ categories, onClose, onSelect }: SideMenuProps) {
  useEffect(() => {
    function handleKeyDown(event: KeyboardEvent) {
      if (event.key === 'Escape') onClose()
    }
    window.addEventListener('keydown', handleKeyDown)
    return () => window.removeEventListener('keydown', handleKeyDown)
  }, [onClose])

  return (
    <div className="drawer-backdrop" role="presentation" onMouseDown={(event) => {
      if (event.target === event.currentTarget) onClose()
    }}>
      <aside className="side-drawer" role="dialog" aria-modal="true" aria-label="Shop menu">
        <div className="drawer-heading">
          <span className="eyebrow">EXPLORE FITLOOM</span>
          <button className="icon-button close-button" type="button" aria-label="Close menu" onClick={onClose}>×</button>
        </div>
        {Object.entries(categories).map(([group, items]) => (
          <section className="drawer-section" key={group}>
            <h2>{group}</h2>
            {items.map((category) => (
              <button key={category} type="button" onClick={() => onSelect(category)}>
                {category}<span aria-hidden="true">↗</span>
              </button>
            ))}
          </section>
        ))}
      </aside>
    </div>
  )
}
