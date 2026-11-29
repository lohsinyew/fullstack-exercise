import ArrowDownwardIcon from '@mui/icons-material/ArrowDownward'
import ArrowUpwardIcon from '@mui/icons-material/ArrowUpward'
import EditIcon from '@mui/icons-material/Edit'
import {
  Box,
  Card,
  CardContent,
  IconButton,
  MenuItem,
  Skeleton,
  Stack,
  TablePagination,
  TextField,
  Typography,
} from '@mui/material'
import type { GridSortModel } from '@mui/x-data-grid'
import type { ChangeEvent } from 'react'
import type { Enrollment } from '../api/types'
import { PAGE_SIZE_OPTIONS } from '../constants'
import { SORT_OPTIONS } from '../sorting'
import { formatDateTime } from '../utils/formatDateTime'
import type { EnrollmentListProps } from './EnrollmentListProps'
import { StatusChip } from './StatusChip'

const SKELETON_CARD_COUNT = 4
const SKELETON_CARD_HEIGHT = 132

// The no-sort choice, which the API treats as newest first.
const DEFAULT_SORT_LABEL = 'Newest first'

/** The phone alternative to the data grid. */
export function EnrollmentCardList({
  enrollments,
  totalCount,
  isLoading,
  paginationModel,
  onPaginationModelChange,
  sortModel,
  onSortModelChange,
  onEdit,
}: EnrollmentListProps) {
  const isFirstLoad = isLoading && enrollments.length === 0

  function handlePageChange(_event: unknown, page: number) {
    onPaginationModelChange({ ...paginationModel, page })
  }

  function handleRowsPerPageChange(event: ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) {
    const pageSize = Number(event.target.value)
    onPaginationModelChange({ page: 0, pageSize })
  }

  return (
    <Stack spacing={2}>
      <SortControls sortModel={sortModel} onSortModelChange={onSortModelChange} />

      {isFirstLoad &&
        Array.from({ length: SKELETON_CARD_COUNT }, (_, index) => (
          <Skeleton key={index} variant="rounded" height={SKELETON_CARD_HEIGHT} />
        ))}

      {!isLoading && enrollments.length === 0 && (
        <Typography color="text.secondary" sx={{ textAlign: 'center', py: 4 }}>
          No enrollments match your search
        </Typography>
      )}

      {/* Dim the old cards while reloading so the page height stays stable. */}
      <Stack spacing={2} sx={{ opacity: isLoading ? 0.5 : 1, transition: 'opacity 150ms' }}>
        {enrollments.map((enrollment) => (
          <EnrollmentCard key={enrollment.id} enrollment={enrollment} onEdit={onEdit} />
        ))}
      </Stack>

      <TablePagination
        component="div"
        count={totalCount}
        page={paginationModel.page}
        rowsPerPage={paginationModel.pageSize}
        rowsPerPageOptions={PAGE_SIZE_OPTIONS}
        labelRowsPerPage="Per page"
        showFirstButton
        showLastButton
        onPageChange={handlePageChange}
        onRowsPerPageChange={handleRowsPerPageChange}
      />
    </Stack>
  )
}

interface EnrollmentCardProps {
  enrollment: Enrollment
  onEdit: (enrollment: Enrollment) => void
}

function EnrollmentCard({ enrollment, onEdit }: EnrollmentCardProps) {
  function handleEditClick() {
    onEdit(enrollment)
  }

  return (
    <Card variant="outlined">
      <CardContent>
        <Stack direction="row" spacing={1} sx={{ justifyContent: 'space-between', alignItems: 'flex-start' }}>
          <Box sx={{ minWidth: 0 }}>
            <Typography variant="subtitle1" component="h2" noWrap>
              {enrollment.studentName}
            </Typography>
            <Typography variant="body2" color="text.secondary" noWrap>
              {enrollment.email}
            </Typography>
          </Box>
          <IconButton aria-label={`Edit ${enrollment.studentName}`} edge="end" onClick={handleEditClick}>
            <EditIcon />
          </IconButton>
        </Stack>

        <Typography variant="body2" sx={{ mt: 1 }}>
          {enrollment.courseCode} · {enrollment.courseTitle} · {enrollment.majorName}
        </Typography>

        <Stack direction="row" spacing={1} sx={{ mt: 1, alignItems: 'center', flexWrap: 'wrap', rowGap: 0.5 }}>
          <StatusChip status={enrollment.status} />
          <Typography variant="caption" color="text.secondary">
            Created {formatDateTime(enrollment.createdDate)}
          </Typography>
        </Stack>
      </CardContent>
    </Card>
  )
}

interface SortControlsProps {
  sortModel: GridSortModel
  onSortModelChange: (model: GridSortModel) => void
}

function SortControls({ sortModel, onSortModelChange }: SortControlsProps) {
  const [activeSort] = sortModel
  const isAscending = activeSort?.sort === 'asc'

  function handleSortFieldChange(event: ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) {
    const field = event.target.value

    if (!field) {
      onSortModelChange([])
      return
    }

    const direction = activeSort?.sort ?? 'asc'
    onSortModelChange([{ field, sort: direction }])
  }

  const sortDirectionLabel = isAscending
    ? 'Sorted ascending, switch to descending'
    : 'Sorted descending, switch to ascending'

  function reverseSortDirection() {
    const reversedDirection = isAscending ? 'desc' : 'asc'
    onSortModelChange([{ field: activeSort.field, sort: reversedDirection }])
  }

  return (
    <Stack direction="row" spacing={1} sx={{ alignItems: 'center' }}>
      <TextField
        select
        fullWidth
        size="small"
        label="Sort by"
        value={activeSort?.field ?? ''}
        onChange={handleSortFieldChange}
        slotProps={{ select: { displayEmpty: true }, inputLabel: { shrink: true } }}
      >
        <MenuItem value="">{DEFAULT_SORT_LABEL}</MenuItem>
        {SORT_OPTIONS.map((option) => (
          <MenuItem key={option.field} value={option.field}>
            {option.label}
          </MenuItem>
        ))}
      </TextField>

      <IconButton
        disabled={!activeSort}
        aria-label={sortDirectionLabel}
        onClick={reverseSortDirection}
      >
        {isAscending ? <ArrowUpwardIcon /> : <ArrowDownwardIcon />}
      </IconButton>
    </Stack>
  )
}
