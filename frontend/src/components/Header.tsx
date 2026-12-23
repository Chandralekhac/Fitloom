interface HeaderProps {
  onHome: () => void
  onMenu: () => void
  onFavorites: () => void
  favoriteCount: number
}

export function Header({ onHome, onMenu, onFavorites, favoriteCount }: HeaderProps) {
  return (
    <header className="site-header">
      <button className="icon-button menu-trigger" type="button" aria-label="Open menu" onClick={onMenu}>
        <span /><span /><span />
      </button>
      <button className="brand-lockup" type="button" onClick={onHome} aria-label="Fitloom home">
        <span className="brand-monogram">f</span>
        <span>fitloom</span>
      </button>
      <button className="icon-button favorite-trigger" type="button" aria-label={`Saved pieces: ${favoriteCount}`} onClick={onFavorites}>
        ♡{favoriteCount > 0 && <span className="header-count">{favoriteCount}</span>}
      </button>
    </header>
  )
}
