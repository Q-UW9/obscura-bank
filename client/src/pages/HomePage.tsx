import { useEffect, useState } from 'react'
import { ApiError, api } from '../api'
import { useAuth } from '../auth/authContext'
import { formatXmr, parsePiconero } from '../money'

// Matches the API's AccountResponse record:
// The balance as a string of integer piconero
type AccountResponse = { balance: string }

// Start page behind the guard
// Placeholder until E3 (accounts, balances) - logout is in the Layout banner now
export function HomePage() {
  const { user } = useAuth()
  const [balance, setBalance] = useState<bigint | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    // StrictMode runs effects twice in dev
    // The flag drops the answer of the first, abandoned run
    let cancelled = false

    api.get<AccountResponse>('/api/account')
      .then((res) => {
        if (!cancelled && res)
          setBalance(parsePiconero(res.balance))
      })
      .catch((err: unknown) => {
        if (cancelled) return
        setError(err instanceof ApiError && err.status === 401
          ? 'Your session has ended - please log in again'
          : 'Could not load your balance')
      })

    return () => { cancelled = true }
  }, [])

  return (
    <section className="panel">
      <div className="ph">
        <h1>Welcome <span>back</span></h1>
      </div>
      <div className="pb">
        {error && <p className="strip error" role="alert"><strong>Error</strong>{error}</p>}
        <dl className="facts">
          <div><dt>Email</dt><dd>{user?.email}</dd></div>
          <div><dt>Role</dt><dd>{user?.role}</dd></div>
          <div>
            <dt>Balance</dt>
            {/* Loading until /api/account answered - never shows a made-up 0 */}
            <dd>{balance === null ? (error ? '-' : 'Loading…') : formatXmr(balance)}</dd>
          </div>
        </dl>
      </div>
    </section>
  )
}
