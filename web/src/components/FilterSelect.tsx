import { MenuItem, TextField } from '@mui/material'
import type { ChangeEvent } from 'react'

export interface FilterOption<TValue extends string> {
  value: TValue
  label: string
}

interface FilterSelectProps<TValue extends string> {
  label: string
  /** Text for the no-filter choice. */
  allLabel: string
  value: TValue | ''
  options: readonly FilterOption<TValue>[]
  onChange: (value: TValue | '') => void
  gridArea: string
}

export function FilterSelect<TValue extends string>({
  label,
  allLabel,
  value,
  options,
  onChange,
  gridArea,
}: FilterSelectProps<TValue>) {
  function handleChange(event: ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) {
    onChange(event.target.value as TValue | '')
  }

  return (
    <TextField
      select
      fullWidth
      label={label}
      value={value}
      onChange={handleChange}
      slotProps={{ select: { displayEmpty: true }, inputLabel: { shrink: true } }}
      sx={{ gridArea }}
    >
      <MenuItem value="">{allLabel}</MenuItem>
      {options.map((option) => (
        <MenuItem key={option.value} value={option.value}>
          {option.label}
        </MenuItem>
      ))}
    </TextField>
  )
}
