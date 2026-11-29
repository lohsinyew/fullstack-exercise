import { Typography } from '@mui/material'
import { MIN_SEARCH_LENGTH } from '../constants'

interface ResultSummaryProps {
  hasLoadedOnce: boolean
  isSearchTextTooShort: boolean
  resultSearch: string
  totalCount: number
}

/** Keeps its height and previous text while loading, so nothing jumps. */
export function ResultSummary({ hasLoadedOnce, isSearchTextTooShort, resultSearch, totalCount }: ResultSummaryProps) {
  return (
    <Typography variant="body2" color="text.secondary" aria-live="polite" sx={{ mt: 0.5 }}>
      {describe({ hasLoadedOnce, isSearchTextTooShort, resultSearch, totalCount })}
    </Typography>
  )
}

function describe({ hasLoadedOnce, isSearchTextTooShort, resultSearch, totalCount }: ResultSummaryProps): string {
  if (isSearchTextTooShort) return `Type at least ${MIN_SEARCH_LENGTH} characters to search`
  if (!hasLoadedOnce) return ' '

  const noun = totalCount === 1 ? 'enrollment' : 'enrollments'
  return resultSearch ? `${totalCount} ${noun} matching “${resultSearch}”` : `${totalCount} ${noun}`
}
