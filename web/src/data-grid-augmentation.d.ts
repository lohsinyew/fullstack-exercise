import '@mui/x-data-grid'

declare module '@mui/x-data-grid' {
  /** Lets us show first-page and last-page buttons in the grid's pager. */
  interface BasePaginationPropsOverrides {
    showFirstButton?: boolean
    showLastButton?: boolean
  }
}
