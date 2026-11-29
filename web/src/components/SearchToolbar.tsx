import ClearIcon from '@mui/icons-material/Clear'
import RestartAltIcon from '@mui/icons-material/RestartAlt'
import SearchIcon from '@mui/icons-material/Search'
import { Box, Button, IconButton, InputAdornment, TextField, ToggleButton, ToggleButtonGroup } from '@mui/material'
import type { ChangeEvent, MouseEvent } from 'react'
import type { EnrollmentStatus, Major, SearchMode } from '../api/types'
import { ENROLLMENT_STATUSES, MAX_SEARCH_LENGTH } from '../constants'
import { FilterSelect } from './FilterSelect'

const SEARCH_PLACEHOLDER = 'Search name, email or course'

const STATUS_OPTIONS = ENROLLMENT_STATUSES.map((status) => ({ value: status, label: status }))

/** Grid areas for the toolbar at phone, tablet and wide widths. */
const TOOLBAR_LAYOUT = {
  display: 'grid',
  gap: 1.5,
  alignItems: 'center',
  gridTemplateColumns: {
    xs: '1fr 1fr',
    sm: '1fr 1fr auto',
    lg: 'minmax(240px, 1fr) auto 170px 210px auto',
  },
  gridTemplateAreas: {
    xs: '"search search" "mode mode" "status major" "reset reset"',
    sm: '"search search mode" "status major reset"',
    lg: '"search mode status major reset"',
  },
}

interface SearchToolbarProps {
  searchText: string
  onSearchTextChange: (text: string) => void
  mode: SearchMode
  onModeChange: (mode: SearchMode) => void
  statusFilter: EnrollmentStatus | ''
  onStatusFilterChange: (status: EnrollmentStatus | '') => void
  majors: Major[]
  majorFilter: string
  onMajorFilterChange: (majorCode: string) => void
  canReset: boolean
  onReset: () => void
}

export function SearchToolbar({
  searchText,
  onSearchTextChange,
  mode,
  onModeChange,
  statusFilter,
  onStatusFilterChange,
  majors,
  majorFilter,
  onMajorFilterChange,
  canReset,
  onReset,
}: SearchToolbarProps) {
  const majorOptions = majors.map((major) => ({ value: major.code, label: major.name }))

  function handleSearchTextChange(event: ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) {
    onSearchTextChange(event.target.value)
  }

  function handleClearSearch() {
    onSearchTextChange('')
  }

  function handleModeChange(_event: MouseEvent<HTMLElement>, newMode: SearchMode | null) {
    if (newMode) {
      onModeChange(newMode)
    }
  }

  return (
    <Box sx={TOOLBAR_LAYOUT}>
      <TextField
        fullWidth
        placeholder={SEARCH_PLACEHOLDER}
        value={searchText}
        onChange={handleSearchTextChange}
        sx={{ gridArea: 'search' }}
        slotProps={{
          htmlInput: { maxLength: MAX_SEARCH_LENGTH, 'aria-label': SEARCH_PLACEHOLDER },
          input: {
            startAdornment: (
              <InputAdornment position="start">
                <SearchIcon fontSize="small" />
              </InputAdornment>
            ),
            endAdornment: searchText && (
              <InputAdornment position="end">
                <IconButton size="small" aria-label="Clear search" edge="end" onClick={handleClearSearch}>
                  <ClearIcon fontSize="small" />
                </IconButton>
              </InputAdornment>
            ),
          },
        }}
      />

      <ToggleButtonGroup
        exclusive
        size="small"
        color="primary"
        value={mode}
        aria-label="Match type"
        sx={{ gridArea: 'mode', height: 40, '& .MuiToggleButton-root': { flex: { xs: 1, sm: 'none' } } }}
        onChange={handleModeChange}
      >
        <ToggleButton value="Contains">Contains</ToggleButton>
        <ToggleButton value="ExactMatch">Equals</ToggleButton>
      </ToggleButtonGroup>

      <FilterSelect
        label="Status"
        allLabel="All statuses"
        value={statusFilter}
        options={STATUS_OPTIONS}
        onChange={onStatusFilterChange}
        gridArea="status"
      />
      <FilterSelect
        label="Major"
        allLabel="All majors"
        value={majorFilter}
        options={majorOptions}
        onChange={onMajorFilterChange}
        gridArea="major"
      />

      <Button
        color="inherit"
        variant="outlined"
        startIcon={<RestartAltIcon />}
        disabled={!canReset}
        onClick={onReset}
        sx={{ gridArea: 'reset', height: 40, borderColor: 'divider', whiteSpace: 'nowrap' }}
      >
        Reset
      </Button>
    </Box>
  )
}
