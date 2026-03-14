/**
 * BowlerTable — displays the list of bowlers received from the parent (App).
 *
 * Data flow: App fetches from the API (GET /Bowlers) and passes the result here as the
 * bowlers prop. This component does not call the API; it only filters to Marlins/Sharks
 * (the backend already does this too; the filter here is redundant but defensive) and renders the table.
 */
import type { Bowler } from '../types/bowler'

const ALLOWED_TEAMS = ['Marlins', 'Sharks']

function formatBowlerName(b: Bowler): string {
  return [b.firstName, b.middleName, b.lastName].filter(Boolean).join(' ')
}

interface BowlerTableProps {
  bowlers: Bowler[]
}

export function BowlerTable({ bowlers }: BowlerTableProps) {
  const filtered = bowlers.filter((b) =>
    ALLOWED_TEAMS.includes(b.teamName)
  )

  if (filtered.length === 0) {
    return <p className="bowler-table-empty">No Marlins or Sharks bowlers to display.</p>
  }

  return (
    <div className="bowler-table-wrap">
      <table className="bowler-table">
        <thead>
          <tr>
            <th scope="col">Bowler Name</th>
            <th scope="col">Team Name</th>
            <th scope="col">Address</th>
            <th scope="col">City</th>
            <th scope="col">State</th>
            <th scope="col">Zip</th>
            <th scope="col">Phone Number</th>
          </tr>
        </thead>
        <tbody>
          {filtered.map((b, i) => (
            <tr key={i}>
              <td>{formatBowlerName(b)}</td>
              <td>{b.teamName}</td>
              <td>{b.address}</td>
              <td>{b.city}</td>
              <td>{b.state}</td>
              <td>{b.zip}</td>
              <td>{b.phoneNumber}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
