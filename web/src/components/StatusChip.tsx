import { Chip } from '@mui/material'
import { alpha, type Theme } from '@mui/material/styles'
import type { EnrollmentStatus } from '../api/types'

const STATUS_PALETTE_COLOR: Record<EnrollmentStatus, 'success' | 'warning' | 'error'> = {
  Enrolled: 'success',
  Waitlisted: 'warning',
  Dropped: 'error',
}

export function StatusChip({ status }: { status: EnrollmentStatus }) {
  const paletteColor = STATUS_PALETTE_COLOR[status]

  function getChipStyle(theme: Theme) {
    return {
      fontWeight: 600,
      bgcolor: alpha(theme.palette[paletteColor].main, 0.12),
      color: theme.palette[paletteColor].dark,
    }
  }

  return (
    <Chip size="small" label={status} sx={getChipStyle} />
  )
}
