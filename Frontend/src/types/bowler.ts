/**
 * Bowler — shape of one bowler as used in the React app (UI and API client).
 *
 * The backend returns similar data with different property names (e.g. BowlerFirstName).
 * The API client (api/bowlers.ts) maps the backend's response into this interface so the rest
 * of the app works with a consistent, camelCase shape.
 */
export interface Bowler {
  firstName: string
  middleName?: string
  lastName: string
  teamName: string
  address: string
  city: string
  state: string
  zip: string
  phoneNumber: string
}

