import { useEffect, useMemo, useState, type SubmitEvent } from 'react'
import { Link, useSearchParams } from 'react-router'
import { ApiError } from '../api'
import { DatePicker } from '../components/DatePicker'
import { HistoryTable, HistoryTableSkeleton } from '../components/HistoryTable'
import { fetchHistory, type HistoryEntry, type HistoryFilters } from '../history'
import { parseXmrInput } from '../money'

const PAGE_SIZE = 20

// Either usable API filters or one message - never both
type ParsedFilters =
  | { filters: HistoryFilters; error: null }
  | { filters: null; error: string }

// "2026-12-24" -> local midnight of that day (+ offsetDays) as an ISO UTC string
// null = not a real calendar day
// new Date("2026-12-24") would parse as UTC midnight, not local - so the parts are passed one by one
function localDayStart(day: string, offsetDays = 0): string | null {
  const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(day)
  if (!match) return null

  const [y, m, d] = [Number(match[1]), Number(match[2]) - 1, Number(match[3])]
  // Date rolls 2026-02-31 over into March - a changed month means the day does not exist
  const check = new Date(y, m, d)
  if (check.getMonth() !== m || check.getDate() !== d) return null

  return new Date(y, m, d + offsetDays).toISOString()
}

// The URL's user-facing values -> API filters
// Used for the address bar (hand-edited links) and for the form before it navigates
function parseFilters(params: URLSearchParams): ParsedFilters {
  const fail = (error: string): ParsedFilters => ({ filters: null, error })

  const fromDay = params.get('from') ?? ''
  const toDay = params.get('to') ?? ''
  const directionText = params.get('direction') ?? 'all'
  const minText = params.get('min') ?? ''
  const maxText = params.get('max') ?? ''

  // "to" is inclusive in the UI: the API's exclusive "to" is the next day's midnight
  const from = fromDay ? localDayStart(fromDay) : undefined
  const to = toDay ? localDayStart(toDay, 1) : undefined
  if (from === null || to === null) return fail('Dates must be real days, like 2026-12-24.')
  if (from !== undefined && to !== undefined && from >= to) return fail('"From" must not be after "to".')

  const direction =
    directionText === 'all' || directionText === 'in' || directionText === 'out' ? directionText : null
  if (direction === null) return fail('Direction must be all, in or out.')

  // Amounts as typed (XMR-t) -> integer piconero, the same rules as the transfer form
  const min = minText ? parseXmrInput(minText) : undefined
  const max = maxText ? parseXmrInput(maxText) : undefined
  if (min === null || max === null) return fail('Enter amounts like 1.5 (dot as decimal point, at most 12 decimals).')
  if (min !== undefined && max !== undefined && min > max) return fail('"Min" must not be above "max".')

  return {
    filters: {
      from,
      to,
      direction: direction === 'all' ? undefined : direction,
      min: min?.toString(),
      max: max?.toString(),
    },
    error: null,
  }
}

function messageFor(err: unknown): string {
  if (err instanceof ApiError && err.status === 401) return 'Your session has ended - please log in again.'
  // 400: the server disagreed with a filter the client let through
  if (err instanceof ApiError && err.status === 400) return 'The server rejected these filters.'
  return 'Could not load your history.'
}

// The filter form - local state, starts from the URL
// Remounted (key) whenever the URL changes, so back/forward refill it
function FilterForm({ initial, onApply }: {
  initial: URLSearchParams
  onApply: (next: URLSearchParams) => void
}) {
  const [from, setFrom] = useState(initial.get('from') ?? '')
  const [to, setTo] = useState(initial.get('to') ?? '')
  const [direction, setDirection] = useState(initial.get('direction') ?? 'all')
  const [min, setMin] = useState(initial.get('min') ?? '')
  const [max, setMax] = useState(initial.get('max') ?? '')
  const [error, setError] = useState<string | null>(null)

  function handleSubmit(e: SubmitEvent<HTMLFormElement>) {
    e.preventDefault()

    // Only set filters go into the URL - "all" is the default and stays out
    const next = new URLSearchParams()
    if (from) next.set('from', from)
    if (to) next.set('to', to)
    if (direction !== 'all') next.set('direction', direction)
    if (min.trim()) next.set('min', min.trim())
    if (max.trim()) next.set('max', max.trim())

    // Same check the page runs on the URL - an invalid filter never becomes a request
    const parsed = parseFilters(next)
    if (parsed.error !== null) {
      setError(parsed.error)
      return
    }
    setError(null)
    onApply(next)
  }

  // Also clears the fields: if the URL is already empty, nothing remounts
  function handleClear() {
    setFrom('')
    setTo('')
    setDirection('all')
    setMin('')
    setMax('')
    setError(null)
    onApply(new URLSearchParams())
  }

  return (
    <form className="form filters" onSubmit={handleSubmit} noValidate>
      {error && <p className="strip error" role="alert"><strong>Filter</strong>{error}</p>}
      <DatePicker label="From" value={from} onChange={setFrom} />
      <DatePicker label="To (including)" value={to} onChange={setTo} />
      <label className="field">
        <span>Direction</span>
        <select value={direction} onChange={(e) => setDirection(e.target.value)}>
          <option value="all">All</option>
          <option value="in">Incoming</option>
          <option value="out">Outgoing</option>
        </select>
      </label>
      <label className="field">
        <span>Min (XMR-t)</span>
        <input value={min} onChange={(e) => setMin(e.target.value)} inputMode="decimal" placeholder="0.5" autoComplete="off" />
      </label>
      <label className="field">
        <span>Max (XMR-t)</span>
        <input value={max} onChange={(e) => setMax(e.target.value)} inputMode="decimal" placeholder="100" autoComplete="off" />
      </label>
      <div className="actions">
        <button type="submit" className="btn">Apply</button>
        <button type="button" className="btn dark" onClick={handleClear}>Clear</button>
      </div>
    </form>
  )
}

// The list for one set of filters - remounted (key) when they change,
// so its state starts fresh and a late "Load more" for old filters is dropped
function HistoryResults({ filters }: { filters: HistoryFilters }) {
  const [entries, setEntries] = useState<HistoryEntry[] | null>(null)
  const [nextCursor, setNextCursor] = useState<string | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [loadingMore, setLoadingMore] = useState(false)

  // Page 1
  useEffect(() => {
    let cancelled = false

    fetchHistory(filters, undefined, PAGE_SIZE)
      .then((page) => {
        if (cancelled) return
        setEntries(page.entries)
        setNextCursor(page.nextCursor)
      })
      .catch((err: unknown) => { if (!cancelled) setError(messageFor(err)) })

    return () => { cancelled = true }
  }, [filters])

  // Next page: continues after the last row the server gave us (keyset)
  // The button is disabled meanwhile, so one cursor is never fetched twice
  async function loadMore() {
    if (nextCursor === null || loadingMore) return
    setLoadingMore(true)
    setError(null)
    try {
      const page = await fetchHistory(filters, nextCursor, PAGE_SIZE)
      setEntries((prev) => [...(prev ?? []), ...page.entries])
      setNextCursor(page.nextCursor)
    } catch (err) {
      setError(messageFor(err))
    } finally {
      setLoadingMore(false)
    }
  }

  const errorStrip = error && <p className="strip error" role="alert"><strong>Error</strong>{error}</p>

  if (entries === null) return errorStrip || <HistoryTableSkeleton rows={PAGE_SIZE} />
  if (entries.length === 0) return <p>No entries match these filters.</p>

  return (
    <>
      <HistoryTable entries={entries} />
      {errorStrip}
      {nextCursor !== null
        ? (
          <button type="button" className="btn" onClick={loadMore} disabled={loadingMore}>
            {loadingMore ? 'Loading…' : 'Load more'}
          </button>
        )
        : <p className="hint">End of history.</p>}
    </>
  )
}

// Transaction history (E5): filters live in the URL
export function HistoryPage() {
  const [searchParams, setSearchParams] = useSearchParams()
  const parsed = useMemo(() => parseFilters(searchParams), [searchParams])
  const queryKey = searchParams.toString()

  return (
    <section className="panel">
      <div className="ph">
        <h1>Transaction <span>history</span></h1>
      </div>
      <div className="pb">
        <FilterForm key={`form:${queryKey}`} initial={searchParams} onApply={setSearchParams} />
        {parsed.error !== null
          ? <p className="strip error" role="alert"><strong>Error</strong>{parsed.error}</p>
          : <HistoryResults key={`results:${queryKey}`} filters={parsed.filters} />}
        <p className="more back"><Link to="/">Back to your account</Link></p>
      </div>
    </section>
  )
}