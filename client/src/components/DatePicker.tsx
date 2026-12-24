import { useEffect, useId, useRef, useState, type FocusEvent, type KeyboardEvent } from 'react'

// A calendar day; m is 0-11 like Date's month
type Day = { y: number; m: number; d: number }

type Props = {
  label: string
  value: string                      // "YYYY-MM-DD" or "" (no date)
  onChange: (value: string) => void
}

const WEEKDAYS = ['Mo', 'Tu', 'We', 'Th', 'Fr', 'Sa', 'Su']

// Fixed English formats - the native picker followed the browser locale ("tt.mm.jjjj")
const MONTH_FMT = new Intl.DateTimeFormat('en-GB', { month: 'long', year: 'numeric' })
const SHORT_FMT = new Intl.DateTimeFormat('en-GB', { day: 'numeric', month: 'short', year: 'numeric' })
const LONG_FMT = new Intl.DateTimeFormat('en-GB', { weekday: 'long', day: 'numeric', month: 'long', year: 'numeric' })

const toDate = (day: Day) => new Date(day.y, day.m, day.d)
const fromDate = (date: Date): Day => ({ y: date.getFullYear(), m: date.getMonth(), d: date.getDate() })
const sameDay = (a: Day, b: Day) => a.y === b.y && a.m === b.m && a.d === b.d
const today = () => fromDate(new Date())

// Monday = 0 ... Sunday = 6 (Date.getDay() starts on Sunday)
const weekday = (day: Day) => (toDate(day).getDay() + 6) % 7

// Date rolls over, so d + n past a month's end lands in the next month
const addDays = (day: Day, n: number) => fromDate(new Date(day.y, day.m, day.d + n))

// Same day in another month, clamped: 31 Jan + 1 month = 28 Feb, not 3 Mar
function addMonths(day: Day, n: number): Day {
  const first = new Date(day.y, day.m + n, 1)
  // Day 0 of the following month = last day of this one
  const lastDay = new Date(first.getFullYear(), first.getMonth() + 1, 0).getDate()
  return { y: first.getFullYear(), m: first.getMonth(), d: Math.min(day.d, lastDay) }
}

function toValue(day: Day): string {
  const pad = (n: number) => String(n).padStart(2, '0')
  return `${day.y}-${pad(day.m + 1)}-${pad(day.d)}`
}

// "" or malformed -> null (the page's parseFilters reports bad URL values)
function fromValue(value: string): Day | null {
  const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(value)
  if (!match) return null
  const day = { y: Number(match[1]), m: Number(match[2]) - 1, d: Number(match[3]) }
  // A rolled-over date (2026-02-31) does not survive the round trip
  return sameDay(fromDate(toDate(day)), day) ? day : null
}

// Always 6 weeks x 7 days, Monday first, padded with the neighbouring months
// A fixed size keeps the popup the same height in every month
function monthGrid(y: number, m: number): Day[][] {
  const first = { y, m, d: 1 }
  const start = addDays(first, -weekday(first))
  return Array.from({ length: 6 }, (_, w) =>
    Array.from({ length: 7 }, (_, i) => addDays(start, w * 7 + i)))
}

// Date field: a button that opens a month grid (WAI-ARIA date picker pattern)
// Keyboard: arrows = day/week, PageUp/PageDown = month (+Shift = year),
// Home/End = start/end of week, Enter/Space = choose, Escape = close
export function DatePicker({ label, value, onChange }: Props) {
  const selected = fromValue(value)
  const [open, setOpen] = useState(false)
  // The day with keyboard focus; its month is the one shown
  const [focused, setFocused] = useState<Day>(() => selected ?? today())
  const triggerRef = useRef<HTMLButtonElement>(null)
  const gridRef = useRef<HTMLDivElement>(null)
  const rootRef = useRef<HTMLDivElement>(null)
  // Set by the keyboard and by opening: only then does focus jump into the grid
  // (clicking "next month" keeps focus on that button)
  const focusGridRef = useRef(false)
  const labelId = useId()
  const valueId = `${labelId}-value`

  function openPicker() {
    setFocused(selected ?? today())
    focusGridRef.current = true
    setOpen(true)
  }

  function close() {
    setOpen(false)
    triggerRef.current?.focus()
  }

  function choose(day: Day | null) {
    onChange(day ? toValue(day) : '')
    close()
  }

  // Real keyboard focus follows the roving tabindex after a keyboard move
  useEffect(() => {
    if (!open || !focusGridRef.current) return
    focusGridRef.current = false
    gridRef.current?.querySelector<HTMLButtonElement>('button[tabindex="0"]')?.focus()
  }, [open, focused])

  // A click anywhere outside closes without choosing
  useEffect(() => {
    if (!open) return
    function onPointerDown(e: PointerEvent) {
      if (e.target instanceof Node && !rootRef.current?.contains(e.target)) setOpen(false)
    }
    document.addEventListener('pointerdown', onPointerDown)
    return () => document.removeEventListener('pointerdown', onPointerDown)
  }, [open])

  // Tabbing out closes too; relatedTarget = where focus goes next (null for non-focusable clicks)
  function handleBlur(e: FocusEvent<HTMLDivElement>) {
    const next = e.relatedTarget
    if (open && next instanceof Node && !e.currentTarget.contains(next)) setOpen(false)
  }

  function handleGridKey(e: KeyboardEvent<HTMLDivElement>) {
    const moves: Record<string, () => Day> = {
      ArrowLeft: () => addDays(focused, -1),
      ArrowRight: () => addDays(focused, 1),
      ArrowUp: () => addDays(focused, -7),
      ArrowDown: () => addDays(focused, 7),
      PageUp: () => addMonths(focused, e.shiftKey ? -12 : -1),
      PageDown: () => addMonths(focused, e.shiftKey ? 12 : 1),
      Home: () => addDays(focused, -weekday(focused)),
      End: () => addDays(focused, 6 - weekday(focused)),
    }
    const move = moves[e.key]
    if (!move) return
    e.preventDefault()
    focusGridRef.current = true
    setFocused(move())
  }

  const now = today()

  return (
    <div className="field datepicker" ref={rootRef} onBlur={handleBlur}>
      <span id={labelId}>{label}</span>
      <button ref={triggerRef} type="button" className="dp-trigger"
        aria-haspopup="dialog" aria-expanded={open} aria-labelledby={`${labelId} ${valueId}`}
        onClick={() => (open ? setOpen(false) : openPicker())}>
        <span id={valueId} className={selected ? undefined : 'dp-empty'}>
          {selected ? SHORT_FMT.format(toDate(selected)) : 'Any day'}
        </span>
      </button>

      {open && (
        <div className="dp-pop" role="dialog" aria-label={`${label}: choose a date`}
          onKeyDown={(e) => { if (e.key === 'Escape') { e.preventDefault(); close() } }}>
          <div className="dp-head">
            <button type="button" className="dp-nav" aria-label="Previous month"
              onClick={() => setFocused(addMonths(focused, -1))}>‹</button>
            <span className="dp-month" aria-live="polite">{MONTH_FMT.format(toDate(focused))}</span>
            <button type="button" className="dp-nav" aria-label="Next month"
              onClick={() => setFocused(addMonths(focused, 1))}>›</button>
          </div>

          <div className="dp-grid" role="grid" aria-label={MONTH_FMT.format(toDate(focused))}
            ref={gridRef} onKeyDown={handleGridKey}>
            <div className="dp-row" role="row">
              {WEEKDAYS.map((w) => <span key={w} className="dp-wd" role="columnheader">{w}</span>)}
            </div>
            {monthGrid(focused.y, focused.m).map((week, i) => (
              <div key={i} className="dp-row" role="row">
                {week.map((day) => (
                  <span key={toValue(day)} role="gridcell"
                    aria-selected={selected !== null && sameDay(day, selected)}>
                    <button type="button"
                      className={day.m === focused.m ? 'dp-day' : 'dp-day outside'}
                      tabIndex={sameDay(day, focused) ? 0 : -1}
                      aria-label={LONG_FMT.format(toDate(day))}
                      aria-current={sameDay(day, now) ? 'date' : undefined}
                      onClick={() => choose(day)}>
                      {day.d}
                    </button>
                  </span>
                ))}
              </div>
            ))}
          </div>

          <div className="dp-foot">
            <button type="button" className="btn small" onClick={() => choose(now)}>Today</button>
            <button type="button" className="btn small dark" onClick={() => choose(null)}>Clear</button>
          </div>
        </div>
      )}
    </div>
  )
}