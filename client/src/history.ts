// Transaction history (E5)
// Types, parsing and the one fetch function for GET /api/account/history
// Used by the home page ("Recent activity") and the history page

import { api } from './api'
import { formatAccountNumber } from './accountNumber'
import { parsePiconero } from './money'

// Matches the API's HistoryItem record - everything is a string on the wire
// id: ledger entry id, time: UTC ISO 8601 ending in Z, amount: absolute piconero
type HistoryItemResponse = {
  id: string
  time: string
  kind: string
  direction: string
  amount: string
  counterparty: string | null
}

type HistoryResponse = { items: HistoryItemResponse[]; nextCursor: string | null }

export type HistoryKind = 'issue' | 'transfer'
export type HistoryDirection = 'in' | 'out'

// After parsing: amount as BigInt, time as Date
export type HistoryEntry = {
  id: string
  time: Date
  kind: HistoryKind
  direction: HistoryDirection
  amount: bigint
  counterparty: string | null
}

export type HistoryPage = { entries: HistoryEntry[]; nextCursor: string | null }

// Filters as the API takes them - undefined or '' = filter off
// min/max: piconero strings (from parseXmrInput, never typed XMR-t text)
// from/to: ISO 8601 timestamps
export type HistoryFilters = {
  from?: string
  to?: string
  direction?: 'all' | HistoryDirection
  min?: string
  max?: string
}

// Unknown values throw instead of being shown as something they are not
function parseEntry(item: HistoryItemResponse): HistoryEntry {
  const kind = item.kind === 'issue' || item.kind === 'transfer' ? item.kind : null
  if (kind === null) throw new Error(`Unknown history kind: ${item.kind}`)

  const direction = item.direction === 'in' || item.direction === 'out' ? item.direction : null
  if (direction === null) throw new Error(`Unknown history direction: ${item.direction}`)

  const time = new Date(item.time)
  if (Number.isNaN(time.getTime())) throw new Error(`Not a timestamp: ${item.time}`)

  return {
    id: item.id,
    time,
    kind,
    direction,
    amount: parsePiconero(item.amount),
    counterparty: item.counterparty,
  }
}

// One page, newest first
// cursor: nextCursor of the previous page, undefined for page 1
export async function fetchHistory(
  filters: HistoryFilters,
  cursor?: string,
  limit = 20,
): Promise<HistoryPage> {
  // URLSearchParams encodes every value
  // "5&limit=500" stays one value instead of becoming a second parameter
  const params = new URLSearchParams()
  for (const [key, value] of Object.entries(filters))
    if (value !== undefined && value !== '') params.set(key, value)
  if (cursor !== undefined) params.set('cursor', cursor)
  params.set('limit', String(limit))

  const res = await api.get<HistoryResponse>(`/api/account/history?${params}`)
  if (!res) throw new Error('Empty history response')

  return { entries: res.items.map(parseEntry), nextCursor: res.nextCursor }
}

// What the "counterparty" column shows
// Incoming transfers never name the sender - the API sends null on purpose
export function describeCounterparty(entry: HistoryEntry): string {
  if (entry.kind === 'issue') return 'Issued by Obscura'
  if (entry.direction === 'in') return 'Received'
  return entry.counterparty ? `To ${formatAccountNumber(entry.counterparty)}` : 'Sent'
}