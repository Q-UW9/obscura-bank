// Account numbers in the client (E4)
// The API sends the canonical 13 characters, grouping in display only

// "16RQ811YF3GPJ" -> "16RQ-811Y-F3GP-J"
export function formatAccountNumber(canonical: string): string {
  return `${canonical.slice(0, 4)}-${canonical.slice(4, 8)}-${canonical.slice(8, 12)}-${canonical.slice(12)}`
}

// Same rules as the server's AccountNumber.TryNormalize
// Convenience only - the server checks again, a manipulated client still gets a 400
const ALPHABET = '0123456789ABCDEFGHJKMNPQRSTVWXYZ'

// Any spelling
// -> canonical 13 characters / null (if malformed / wrong check character)
export function normalizeAccountNumber(input: string): string | null {
  if (input.length > 64) return null

  let canonical = ''
  for (const raw of input) {
    // \s covers spaces, tabs and non-breaking spaces, like char.IsWhiteSpace
    if (raw === '-' || /\s/.test(raw)) continue
    const c = raw.toUpperCase().replace('O', '0').replace(/[IL]/, '1')
    if (!ALPHABET.includes(c)) return null
    canonical += c
  }

  if (canonical.length !== 13) return null
  return checkCharacter(canonical.slice(0, 12)) === canonical[12] ? canonical : null
}

// Luhn mod N over the 32 symbols - mirror of the C# CheckCharacter
function checkCharacter(data: string): string {
  let factor = 2
  let sum = 0
  for (let i = data.length - 1; i >= 0; i--) {
    const addend = factor * ALPHABET.indexOf(data[i])
    factor = factor === 2 ? 1 : 2
    sum += Math.floor(addend / 32) + (addend % 32)
  }
  return ALPHABET[(32 - (sum % 32)) % 32]
}