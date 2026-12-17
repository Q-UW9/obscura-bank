// Account numbers in the client (E4)
// The API sends the canonical 13 characters, grouping in display only

// "16RQ811YF3GPJ" -> "16RQ-811Y-F3GP-J"
export function formatAccountNumber(canonical: string): string {
  return `${canonical.slice(0, 4)}-${canonical.slice(8, 12)}-${canonical.slice(12)}`
}