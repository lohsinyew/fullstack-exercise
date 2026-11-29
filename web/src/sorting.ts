import type { GridSortModel } from '@mui/x-data-grid'
import type { EnrollmentSortField, SortDirection } from './api/types'

export interface SortOption {
  field: string
  label: string
  apiField: EnrollmentSortField
}

export const SORT_OPTIONS: SortOption[] = [
  { field: 'studentName', label: 'Student', apiField: 'StudentName' },
  { field: 'email', label: 'Email', apiField: 'Email' },
  { field: 'course', label: 'Course', apiField: 'Course' },
  { field: 'createdDate', label: 'Created date', apiField: 'CreatedDate' },
  { field: 'modifiedDate', label: 'Modified date', apiField: 'ModifiedDate' },
]

/** Newest first, which is also the API default. */
export const DEFAULT_SORT_MODEL: GridSortModel = [{ field: 'createdDate', sort: 'desc' }]

interface ApiSort {
  sortBy: EnrollmentSortField
  sortDirection: SortDirection
}

export function toApiSort(sortModel: GridSortModel): ApiSort {
  const activeSort = sortModel.length > 0 ? sortModel[0] : DEFAULT_SORT_MODEL[0]

  const option = SORT_OPTIONS.find((candidate) => candidate.field === activeSort.field)
  const sortBy: EnrollmentSortField = option ? option.apiField : 'CreatedDate'
  const sortDirection: SortDirection = activeSort.sort === 'asc' ? 'Ascending' : 'Descending'

  return { sortBy, sortDirection }
}
