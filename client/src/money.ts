// Money in the client (E3)
// Integer piconero as BigInt, never Number
// JS Numbers are exactly only up to 2^53 (~ 9_007 XMR-t in piconero)
// - above that they round silently
// The API sends amounts as strings, these two functions are the only way in and out

const PICONERO_PER_XMR = 10n ** 12n

// "10000000000000001" -> 10000000000000001n
// Throws on anything that is not a plain integer string
// A Number here would already have lost precision
export function parsePiconero(value: unknown): bigint {
  if (typeof value !== 'string' || !/^-?\d+$/.test(value)) {
    throw new Error(`Not an integer piconero string: ${String(value)}`)
  }
  return BigInt(value)
}

// 10000000000000001n -> "10,000.000000000001 XMR-t"
// Display only:
// Always 12 decimals, computed with integer division, no floating point anywhere
export function formatXmr(piconero: bigint): string {
  const sign = piconero < 0n ? '-' : ''
  const abs = piconero < 0n ? -piconero : piconero

  const whole = abs / PICONERO_PER_XMR
  const fraction = (abs % PICONERO_PER_XMR).toString().padStart(12, '0')

  return `${sign}${whole.toLocaleString('en-US')}.${fraction} XMR-t`
}

// NEW (E4)
// What the user types in XMR-t -> integer piconero, for the API
// "1.5" -> 1500000000000n
// null = not a valid amount (shown as a field error, never sent)
// Works on the text: split at the dot, pad to 12 decimals, BigInt arithmetic
// parseFloat("10000.000000000001") * 1e12 would give ...002 - one piconero off
export function parseXmrInput(input: string): bigint | null {
  // Whole part, optionally a dot and 1 to 12 decimals
  // No sign, no exponent, no thousands separator, no comma as decimal point:
  // anything ambiguous is rejected instead of guessed
  const match = /^(\d+)(?:\.(\d{1,12}))?$/.exec(input.trim())
  if (!match) return null

  const [, whole, fraction = ''] = match
  const piconero = BigInt(whole) * PICONERO_PER_XMR + BigInt(fraction.padEnd(12, '0'))

  // 0 and 0.000 are well-formed but not an amount
  return piconero >= 1n ? piconero : null
}