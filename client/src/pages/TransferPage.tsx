import { useState, type SubmitEvent } from 'react'
import { Link } from 'react-router'
import { ApiError, api } from '../api'
import { formatAccountNumber, normalizeAccountNumber } from '../accountNumber'
import { formatXmr, parsePiconero, parseXmrInput } from '../money'

// Matches the API's TransferResponse: the sender's new balance, nothing else
type TransferResponse = { balance: string }

type FieldErrors = { recipient?: string; amount?: string }

// A checked request, waiting for the user's confirmation
type Pending = { recipient: string; piconero: bigint }

// Send money by account number (E4)
// Two steps: fill in -> review -> send
export function TransferPage() {
  const [recipient, setRecipient] = useState('')
  const [amount, setAmount] = useState('')
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({})
  const [pending, setPending] = useState<Pending | null>(null)
  const [sending, setSending] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [newBalance, setNewBalance] = useState<bigint | null>(null)

  // Step 1: check locally, then show the review
  function handleReview(e: SubmitEvent<HTMLFormElement>) {
    e.preventDefault()
    setError(null)
    setNewBalance(null)

    const number = normalizeAccountNumber(recipient)
    const piconero = parseXmrInput(amount)
    const errors: FieldErrors = {}
    if (!number) errors.recipient = 'Check the account number - it has a typo or is incomplete.'
    if (piconero === null) errors.amount = 'Enter an amount like 1.5 (dot as decimal point, at most 12 decimals).'
    setFieldErrors(errors)

    if (number && piconero !== null) setPending({ recipient: number, piconero })
  }

  // Step 2: send - the button is disabled meanwhile (double submit, real protection with B4)
  async function handleSend() {
    if (!pending || sending) return
    setSending(true)
    setError(null)

    try {
      // Amount as a string of integer piconero, like every amount in the API
      const res = await api.post<TransferResponse>('/api/transfers', {
        recipient: pending.recipient,
        amount: pending.piconero.toString(),
      })
      if (res) setNewBalance(parsePiconero(res.balance))
      setPending(null)
      setRecipient('')
      setAmount('')
    } catch (err) {
      setPending(null)
      if (err instanceof ApiError && err.status === 400 && err.problem?.errors) {
        // Server-side field errors (own account, above the maximum, …)
        setFieldErrors({
          recipient: err.problem.errors.recipient?.[0],
          amount: err.problem.errors.amount?.[0],
        })
      } else if (err instanceof ApiError && err.status === 401) {
        setError('Your session has ended - please log in again.')
      } else if (err instanceof ApiError && err.problem?.title) {
        // 403 frozen, 404 no such account, 422 insufficient funds: the server's text as it is
        setError(err.problem.title)
      } else {
        // No answer from the API (which could mean network or proxy error)
        // -> we cannot know whether the transfer comitted before the connection broke
        // "Try again" could send it twice
        setError('The transfer may or may not have gone through. Check your balance before trying again.')
      }
    } finally {
      setSending(false)
    }
  }

  return (
    <section className="panel">
      <div className="ph">
        <h1>Send <span>money</span></h1>
      </div>
      <div className="pb">
        {error && <p className="strip error" role="alert"><strong>Error</strong>{error}</p>}
        {newBalance !== null && (
          <p className="strip ok" role="status">
            <strong>Sent</strong>Your new balance: {formatXmr(newBalance)}
          </p>
        )}

        {pending === null ? (
          <form className="form" onSubmit={handleReview} noValidate>
            <label className="field">
              <span>Recipient's account number</span>
              <input className="mono" value={recipient} onChange={(e) => setRecipient(e.target.value)}
                placeholder="XXXX-XXXX-XXXX-X" autoComplete="off" spellCheck={false}
                aria-invalid={fieldErrors.recipient ? true : undefined}
                aria-describedby={fieldErrors.recipient ? 'recipient-error' : undefined} />
              {fieldErrors.recipient && <span id="recipient-error" className="field-error" role="alert">{fieldErrors.recipient}</span>}
            </label>

            <label className="field">
              <span>Amount (XMR-t)</span>
              <input value={amount} onChange={(e) => setAmount(e.target.value)}
                inputMode="decimal" placeholder="1.5" autoComplete="off"
                aria-invalid={fieldErrors.amount ? true : undefined}
                aria-describedby={fieldErrors.amount ? 'amount-error' : undefined} />
              {fieldErrors.amount && <span id="amount-error" className="field-error" role="alert">{fieldErrors.amount}</span>}
            </label>

            <button type="submit" className="btn">Review</button>
          </form>
        ) : (
          <div className="form">
            {/* Repeat exactly what will be sent - the only defence against a wrong but valid number */}
            <dl className="facts">
              <div><dt>To account</dt><dd className="mono">{formatAccountNumber(pending.recipient)}</dd></div>
              <div><dt>Amount</dt><dd>{formatXmr(pending.piconero)}</dd></div>
            </dl>
            <div className="actions">
              <button type="button" className="btn" onClick={handleSend} disabled={sending}>
                {sending ? 'Sending…' : 'Send'}
              </button>
              <button type="button" className="btn dark" onClick={() => setPending(null)} disabled={sending}>
                Back
              </button>
            </div>
          </div>
        )}

        <p className="more back"><Link to="/">Back to your account</Link></p>
      </div>
    </section>
  )
}