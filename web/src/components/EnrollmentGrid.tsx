import { useMemo } from 'react'
import EditIcon from '@mui/icons-material/Edit'
import { Typography, type SxProps, type Theme } from '@mui/material'
import {
  DataGrid,
  GridActionsCellItem,
  type GridColDef,
  type GridRenderCellParams,
  type GridRowParams,
} from '@mui/x-data-grid'
import type { Enrollment, EnrollmentStatus } from '../api/types'
import { PAGE_SIZE_OPTIONS } from '../constants'
import { formatDateTime } from '../utils/formatDateTime'
import type { EnrollmentListProps } from './EnrollmentListProps'
import { StatusChip } from './StatusChip'

/** Fills the screen under the toolbar, with a minimum height. */
const GRID_HEIGHT = 'max(420px, calc(100vh - 300px))'

const gridStyles: SxProps<Theme> = {
  height: GRID_HEIGHT,
  border: 0,
  borderRadius: 0,
  '& .MuiDataGrid-columnHeaders': { bgcolor: 'background.default' },
  '& .MuiDataGrid-columnHeaderTitle': {
    fontSize: 12,
    fontWeight: 600,
    letterSpacing: '0.04em',
    textTransform: 'uppercase',
    color: 'text.secondary',
  },
  '& .MuiDataGrid-cell': { display: 'flex', alignItems: 'center' },
  '& .muted-cell': { color: 'text.secondary' },
  '& .MuiDataGrid-row:hover': { bgcolor: 'action.hover' },
  '& .MuiDataGrid-cell:focus, & .MuiDataGrid-columnHeader:focus': { outline: 'none' },
}

function renderStudentName({ value }: GridRenderCellParams<Enrollment, string>) {
  return (
    <Typography variant="body2" sx={{ fontWeight: 600 }}>
      {value}
    </Typography>
  )
}

function renderStatus({ value }: GridRenderCellParams<Enrollment, EnrollmentStatus>) {
  return <StatusChip status={value as EnrollmentStatus} />
}

function getCourseText(_value: unknown, row: Enrollment) {
  return `${row.courseCode} · ${row.courseTitle}`
}

function formatDate(value: string) {
  return formatDateTime(value)
}

function createColumns(onEdit: (enrollment: Enrollment) => void): GridColDef<Enrollment>[] {
  function getActions({ row }: GridRowParams<Enrollment>) {
    function handleEditClick() {
      onEdit(row)
    }

    return [<GridActionsCellItem key="edit" icon={<EditIcon />} label={`Edit ${row.studentName}`} onClick={handleEditClick} />]
  }

  return [
    {
      field: 'studentName',
      headerName: 'Student',
      flex: 1,
      minWidth: 160,
      renderCell: renderStudentName,
    },
    { field: 'email', headerName: 'Email', flex: 1.3, minWidth: 220, cellClassName: 'muted-cell' },
    {
      field: 'course',
      headerName: 'Course',
      flex: 1.4,
      minWidth: 240,
      valueGetter: getCourseText,
    },
    { field: 'majorName', headerName: 'Major', flex: 1, minWidth: 170, sortable: false, cellClassName: 'muted-cell' },
    {
      field: 'status',
      headerName: 'Status',
      width: 120,
      sortable: false,
      renderCell: renderStatus,
    },
    {
      field: 'createdDate',
      headerName: 'Created date',
      width: 180,
      cellClassName: 'muted-cell',
      valueFormatter: formatDate,
    },
    {
      field: 'modifiedDate',
      headerName: 'Modified date',
      width: 180,
      cellClassName: 'muted-cell',
      valueFormatter: formatDate,
    },
    {
      field: 'actions',
      type: 'actions',
      headerName: '',
      width: 70,
      getActions,
    },
  ]
}

export function EnrollmentGrid({
  enrollments,
  totalCount,
  isLoading,
  paginationModel,
  onPaginationModelChange,
  sortModel,
  onSortModelChange,
  onEdit,
}: EnrollmentListProps) {
  const columns = useMemo(
    function buildColumns() {
      return createColumns(onEdit)
    },
    [onEdit],
  )

  function handleRowDoubleClick(params: GridRowParams<Enrollment>) {
    onEdit(params.row)
  }

  return (
    // Fixed height: rows scroll inside the grid while the header and pager stay in view.
    <DataGrid
      disableColumnMenu
      disableRowSelectionOnClick
      onRowDoubleClick={handleRowDoubleClick}
      columnHeaderHeight={44}
      rows={enrollments}
      columns={columns}
      loading={isLoading}
      slotProps={{
        loadingOverlay: { variant: 'skeleton' },
        basePagination: { showFirstButton: true, showLastButton: true },
      }}
      rowCount={totalCount}
      paginationMode="server"
      paginationModel={paginationModel}
      onPaginationModelChange={onPaginationModelChange}
      pageSizeOptions={PAGE_SIZE_OPTIONS}
      sortingMode="server"
      sortingOrder={['asc', 'desc', null]}
      sortModel={sortModel}
      onSortModelChange={onSortModelChange}
      localeText={{ noRowsLabel: 'No enrollments match your search' }}
      sx={gridStyles}
    />
  )
}
