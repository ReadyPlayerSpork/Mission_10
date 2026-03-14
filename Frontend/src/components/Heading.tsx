/** Presentational heading for the page; no API or data logic. */
interface HeadingProps {
  title?: string
  subtitle?: string
}

export function Heading({ title = 'Bowling League', subtitle = 'Marlins & Sharks bowlers' }: HeadingProps) {
  return (
    <header className="page-heading">
      <h1>{title}</h1>
      <h2>{subtitle}</h2>
    </header>
  )
}
