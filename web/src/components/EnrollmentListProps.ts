import type { GridPaginationModel, GridSortModel } from '@mui/x-data-grid'
import type { Enrollment } from '../api/types'

/** Props shared by the grid and the card list. */
export interface EnrollmentListProps {
  enrollments: Enrollment[]
  totalCount: number
  isLoading: boolean
  paginationModel: GridPaginationModel
  onPaginationModelChange: (model: GridPaginationModel) => void
  sortModel: GridSortModel
  onSortModelChange: (model: GridSortModel) => void
  onEdit: (enrollment: Enrollment) => void
}
