/**
 * ROOT APP COMPONENT — Data flow: API → State → UI
 *
 * This component is responsible for:
 * 1. Fetching bowler data from the backend when the app loads (useEffect).
 * 2. Holding that data, plus loading and error state, in React state.
 * 3. Passing the data down to BowlerTable and showing loading/error UI when appropriate.
 *
 * FRONTEND–BACKEND CONNECTION: The only API call happens here via fetchBowlers() from api/bowlers.ts.
 * That function uses the base URL from VITE_API_URL (or defaults) and calls GET /Bowlers. Configure
 * the API URL in .env or .env.production if your backend runs on a different host/port.
 */

import { useEffect, useState } from 'react'
import { Heading } from './components/Heading'
import { BowlerTable } from './components/BowlerTable'
import { fetchBowlers } from './api/bowlers'
import type { Bowler } from './types/bowler'
import './App.css'

function App() {
  // State that will hold the list of bowlers returned by the API (or empty array before/on error).
  const [bowlers, setBowlers] = useState<Bowler[]>([])
  // True while the GET /Bowlers request is in flight; used to show "Loading bowlers…".
  const [loading, setLoading] = useState(true)
  // If the API request fails, we store the error message here and show it to the user.
  const [error, setError] = useState<string | null>(null)

  // Run once when the component mounts: call the backend API and update state with the result.
  useEffect(() => {
    let cancelled = false
    setLoading(true)
    setError(null)
    fetchBowlers()
      .then((data) => {
        if (!cancelled) {
          setBowlers(data)
        }
      })
      .catch((err) => {
        if (!cancelled) {
          setError(err instanceof Error ? err.message : 'Failed to load bowlers')
        }
      })
      .finally(() => {
        if (!cancelled) {
          setLoading(false)
        }
      })
    // Cleanup: if the user navigates away before the request completes, don't update state (avoids "Can't perform a React state update on an unmounted component").
    return () => {
      cancelled = true
    }
  }, [])

  return (
    <>
      <section id="center">
        <Heading />
        {loading && <p className="bowler-table-empty">Loading bowlers…</p>}
        {error && (
          <p className="bowler-table-empty bowler-table-error" role="alert">
            {error}
          </p>
        )}
        {!loading && !error && <BowlerTable bowlers={bowlers} />}
      </section>
    </>
  )
}

export default App
