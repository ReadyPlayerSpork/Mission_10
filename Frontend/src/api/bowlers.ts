/**
 * BOWLERS API CLIENT (Frontend → Backend communication)
 *
 * This module is the only place the React app talks to the .NET API. It:
 * 1. Decides which API base URL to use (dev vs production, same-origin vs cross-origin).
 * 2. Calls the backend's GET /Bowlers endpoint.
 * 3. Maps the API's JSON shape (camelCase from .NET) into our app's Bowler type.
 *
 * CONFIGURATION (what you need to change):
 * - Development: No config needed if the API runs at http://localhost:5023 (see Backend's launchSettings.json).
 * - Production, same host: No config; we use relative URLs (e.g. fetch('/Bowlers')).
 * - Production, different host: Set VITE_API_URL at build time (see .env.example and vite-env.d.ts).
 */

import type { Bowler } from '../types/bowler'

/**
 * Shape of each object returned by the .NET API.
 * ASP.NET Core serializes JSON in camelCase by default, so property names here match
 * the backend's anonymous type but in camelCase (e.g. BowlerFirstName → bowlerFirstName).
 * If the API changes its response shape, update this interface and toBowler() below.
 */
interface BowlerDto {
  bowlerFirstName: string | null
  bowlerMiddleInit: string | null
  bowlerLastName: string | null
  teamName: string
  bowlerAddress: string | null
  bowlerCity: string | null
  bowlerState: string | null
  bowlerZip: string | null
  bowlerPhoneNumber: string | null
}

/**
 * Converts one API response object into our app's Bowler type.
 * Handles nulls from the database (e.g. optional middle initial) by using ?? '' or optional fields.
 */
function toBowler(dto: BowlerDto): Bowler {
  return {
    firstName: dto.bowlerFirstName ?? '',
    middleName: dto.bowlerMiddleInit?.trim() || undefined,
    lastName: dto.bowlerLastName ?? '',
    teamName: dto.teamName,
    address: dto.bowlerAddress ?? '',
    city: dto.bowlerCity ?? '',
    state: dto.bowlerState ?? '',
    zip: dto.bowlerZip ?? '',
    phoneNumber: dto.bowlerPhoneNumber ?? '',
  }
}

/** Default API base URL when running the frontend in development and no VITE_API_URL is set. Must match the backend's applicationUrl in Backend/.../Properties/launchSettings.json (e.g. http profile uses port 5023). */
const defaultDevUrl = 'http://localhost:5023'

/**
 * Returns the base URL for all API requests (no trailing slash).
 * - If VITE_API_URL is set (e.g. in .env or .env.production): use it (trimmed, trailing slash removed).
 * - If building for production and VITE_API_URL is not set: return '' so fetch() uses relative URLs (same-origin deployment).
 * - Otherwise (development, no env): return defaultDevUrl so the React app can call the local .NET API.
 */
function getBaseUrl(): string {
  const url = import.meta.env.VITE_API_URL
  if (typeof url === 'string' && url.trim()) {
    return url.replace(/\/$/, '')
  }
  if (import.meta.env.PROD) {
    return ''
  }
  return defaultDevUrl
}

/**
 * Fetches the list of bowlers from the backend API.
 * - Request: GET {baseUrl}/Bowlers (e.g. http://localhost:5023/Bowlers in dev).
 * - Response: JSON array of objects matching BowlerDto. The backend already filters to Marlins and Sharks teams.
 * - Throws on HTTP error (e.g. 404, 500) so the caller can show an error message.
 */
export async function fetchBowlers(): Promise<Bowler[]> {
  const baseUrl = getBaseUrl()
  const res = await fetch(`${baseUrl}/Bowlers`)
  if (!res.ok) {
    throw new Error(`Failed to load bowlers: ${res.status} ${res.statusText}`)
  }
  const data: BowlerDto[] = await res.json()
  return data.map(toBowler)
}
