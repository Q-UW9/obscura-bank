import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { ApiError, api } from '../api'
import { formatAccountNumber } from '../accountNumber'
import { useAuth } from '../auth/authContext'
import { HistoryTable, HistoryTableSkeleton } from '../components/HistoryTable'
import { fetchHistory, type HistoryEntry } from '../history'
import { formatXmr, parsePiconero } from '../money'

// Matches the API's AccountResponse record
// number: canonical 13 characters
// balance: integer piconero as a string
type AccountResponse = { number: string; balance: string }

// After parsing: the balance as BigInt, never Number
type Account = { number: string; balance: bigint }

// Start page behind the guard: who you are and your account
export function HomePage() {
  const { user } = useAuth()
  const [account, setAccount] = useState<Account | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [copied, setCopied] = useState(false)
  // null = still loading; its own error so a failed history never hides the balance
  const [recent, setRecent] = useState<HistoryEntry[] | null>(null)
  const [recentError, setRecentError] = useState<string | null>(null)

  useEffect(() => {
    // StrictMode runs effects twice in dev
    // The flag drops the answer of the first, abandoned run
    let cancelled = false

    api.get<AccountResponse>('/api/account')
      .then((res) => {
        if (!cancelled && res)
          setAccount({ number: res.number, balance: parsePiconero(res.balance) })
      })
      .catch((err: unknown) => {
        if (cancelled) return
        setError(err instanceof ApiError && err.status === 401
          ? 'Your session has ended - please log in again'
          : 'Could not load your account')
      })

    return () => { cancelled = true }
  }, [])

  const RECENT_COUNT = 5

  // Last 5 entries, no filters
  useEffect(() => {
    let cancelled = false

    fetchHistory({}, undefined, RECENT_COUNT)
      .then((page) => { if (!cancelled) setRecent(page.entries) })
      .catch(() => { if (!cancelled) setRecentError('Could not load recent activity') })

    return () => { cancelled = true }
  }, [])

  // Copies the grouped form - the transfer form accepts it as it is
  // The Clipboard API needs a secure context (https or localhost) and can still be refused
  async function copyNumber() {
    if (!account) return
    try {
      await navigator.clipboard.writeText(formatAccountNumber(account.number))
      setCopied(true)
      setTimeout(() => setCopied(false), 2000)
    } catch {
      setError('Could not copy - select the number and copy it by hand')
    }
  }

  // Until /api/account answered: "Loading…", never a made-up value
  const pending = error ? '-' : 'Loading…'

  return (
    <>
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
              <dt>Account number</dt>
              {account === null
                ? <dd>{pending}</dd>
                : (
                  <dd className="with-action">
                    <span className="mono">{formatAccountNumber(account.number)}</span>
                    <button type="button" className="btn small" onClick={copyNumber}>
                      {copied ? 'Copied' : 'Copy'}
                    </button>
                  </dd>
                )}
            </div>
            <div>
              <dt>Balance</dt>
              <dd>{account === null ? pending : formatXmr(account.balance)}</dd>
            </div>
          </dl>
        </div>
      </section>
      <section className="panel">
        <div className="ph">
          <h2>Recent <span>activity</span></h2>
        </div>
        <div className="pb">
          {recentError && <p className="strip error" role="alert"><strong>Error</strong>{recentError}</p>}
          {recent === null && !recentError && <HistoryTableSkeleton rows={RECENT_COUNT} />}
          {recent !== null && recent.length === 0 && <p>No activity yet.</p>}
          {recent !== null && recent.length > 0 && <HistoryTable entries={recent} />}
          <p className="more"><Link to="/history">Full history</Link></p>
        </div>
      </section>
    </>
  )
}