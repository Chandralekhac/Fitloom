import type { Screen } from '../types/product'

interface BottomNavProps {
  current: Screen
  cartCount: number
  onNavigate: (screen: Screen) => void
}

const links: { label: string; icon: string; screen: Screen }[] = [
  { label: 'Home', icon: '⌂', screen: 'home' },
  { label: 'Explore', icon: '◌', screen: 'category' },
  { label: 'My designs', icon: '✳', screen: 'design' },
  { label: 'Bag', icon: '⌑', screen: 'bag' },
]

export function BottomNav({ current, cartCount, onNavigate }: BottomNavProps) {
  return (
    <nav className="bottom-nav" aria-label="Main navigation">
      {links.map((link) => {
        const active = current === link.screen || (link.screen === 'category' && current === 'product')
        return (
          <button
            key={link.label}
            className={`bottom-nav-item${active ? ' is-active' : ''}`}
            type="button"
            aria-current={active ? 'page' : undefined}
            onClick={() => onNavigate(link.screen)}
          >
            <span className="nav-glyph">{link.icon}{link.label === 'Bag' && cartCount > 0 && <i>{cartCount}</i>}</span>
            <span>{link.label}</span>
          </button>
        )
      })}
    </nav>
  )
}
