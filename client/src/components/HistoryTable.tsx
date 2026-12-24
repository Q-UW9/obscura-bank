import { describeCounterparty, type HistoryEntry } from '../history'
import { formatXmr } from '../money'

// Shared by the table and its skeleton, so both have the same columns
function HistoryHead() {
  return (
    <thead>
      <tr>
        <th scope="col">Time</th>
        <th scope="col">Details</th>
        <th scope="col" className="num">Amount</th>
      </tr>
    </thead>
  )
}

// History rows, newest first, as the API sends them
// Presentational only: no fetching, no state
export function HistoryTable({ entries }: { entries: HistoryEntry[] }) {
  return (
    <table className="history">
      <HistoryHead />
      <tbody>
        {entries.map((e) => (
          <tr key={e.id}>
            {/* dateTime keeps the exact UTC value, the text is the local time */}
            <td><time dateTime={e.time.toISOString()}>{e.time.toLocaleString()}</time></td>
            <td>{describeCounterparty(e)}</td>
            <td className={`num ${e.direction}`}>
              {e.direction === 'out' ? '−' : '+'}{formatXmr(e.amount)}
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}

// Loading placeholder: the same table with `rows` empty rows
// The panel has its final height before the data arrives, so nothing jumps
// Each bone holds a non-breaking space: one line of text tall, like a real cell
export function HistoryTableSkeleton({ rows }: { rows: number }) {
  return (
    <table className="history skeleton" aria-busy="true" aria-label="Loading history">
      <HistoryHead />
      <tbody>
        {Array.from({ length: rows }, (_, i) => (
          <tr key={i}>
            <td><span className="bone">&nbsp;</span></td>
            <td><span className="bone">&nbsp;</span></td>
            <td className="num"><span className="bone">&nbsp;</span></td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}