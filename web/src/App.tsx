import AddIcon from '@mui/icons-material/Add'
import { Alert, Box, Button, Container, Paper, Snackbar, Stack, Typography, useMediaQuery, useTheme } from '@mui/material'
import { useState } from 'react'
import type { Enrollment } from './api/types'
import { AppHeader } from './components/AppHeader'
import { EnrollmentCardList } from './components/EnrollmentCardList'
import { EnrollmentDialog } from './components/EnrollmentDialog'
import { EnrollmentGrid } from './components/EnrollmentGrid'
import { ResultSummary } from './components/ResultSummary'
import { SearchToolbar } from './components/SearchToolbar'
import { useEnrollmentSearch } from './hooks/useEnrollmentSearch'
import { useMajors } from './hooks/useMajors'

export default function App() {
  const search = useEnrollmentSearch()
  const majors = useMajors()
  const theme = useTheme()
  const showCards = useMediaQuery(theme.breakpoints.down('md'))
  const [isDialogOpen, setIsDialogOpen] = useState(false)
  const [enrollmentBeingEdited, setEnrollmentBeingEdited] = useState<Enrollment | null>(null)
  const [confirmationMessage, setConfirmationMessage] = useState<string | null>(null)

  function openDialog(enrollment: Enrollment | null) {
    setEnrollmentBeingEdited(enrollment)
    setIsDialogOpen(true)
  }

  function handleAddClick() {
    openDialog(null)
  }

  function closeDialog() {
    setIsDialogOpen(false)
  }

  function hideConfirmation() {
    setConfirmationMessage(null)
  }

  function handleSaved(savedEnrollment: Enrollment, wasEdit: boolean) {
    if (wasEdit) {
      setConfirmationMessage(`Updated ${savedEnrollment.studentName}`)
      search.refresh()
    } else {
      setConfirmationMessage(`Added ${savedEnrollment.studentName}`)
      search.reloadFromFirstPage()
    }
  }

  const listProps = {
    enrollments: search.enrollments,
    totalCount: search.totalCount,
    isLoading: search.isLoading,
    paginationModel: search.paginationModel,
    onPaginationModelChange: search.changePaginationModel,
    sortModel: search.sortModel,
    onSortModelChange: search.changeSortModel,
    onEdit: openDialog,
  }

  return (
    <Box sx={{ minHeight: '100vh', bgcolor: 'background.default' }}>
      <AppHeader />

      <Container maxWidth="xl" sx={{ py: { xs: 2, md: 4 } }}>
        <Stack spacing={3}>
          <Stack direction="row" spacing={2} sx={{ justifyContent: 'space-between', alignItems: 'flex-end' }}>
            <Box>
              <Typography variant="h1" sx={{ fontSize: { xs: '1.5rem', md: '1.75rem' } }}>
                Student enrollments
              </Typography>
              <ResultSummary
                hasLoadedOnce={search.hasLoadedOnce}
                isSearchTextTooShort={search.isSearchTextTooShort}
                resultSearch={search.resultSearch}
                totalCount={search.totalCount}
              />
            </Box>
            <Button
              variant="contained"
              startIcon={<AddIcon />}
              onClick={handleAddClick}
              sx={{ flexShrink: 0, whiteSpace: 'nowrap' }}
            >
              Add
              <Box component="span" sx={{ display: { xs: 'none', sm: 'inline' }, ml: 0.5 }}>
                enrollment
              </Box>
            </Button>
          </Stack>

          {search.errorMessage && <Alert severity="error">{search.errorMessage}</Alert>}

          <Paper variant="outlined" sx={{ overflow: 'hidden' }}>
            <Box sx={{ p: 2 }}>
              <SearchToolbar
                searchText={search.searchText}
                onSearchTextChange={search.changeSearchText}
                mode={search.mode}
                onModeChange={search.changeMode}
                statusFilter={search.statusFilter}
                onStatusFilterChange={search.changeStatusFilter}
                majors={majors}
                majorFilter={search.majorFilter}
                onMajorFilterChange={search.changeMajorFilter}
                canReset={search.canReset}
                onReset={search.resetAll}
              />
            </Box>
            {!showCards && (
              <Box sx={{ borderTop: 1, borderColor: 'divider' }}>
                <EnrollmentGrid {...listProps} />
              </Box>
            )}
          </Paper>

          {showCards && <EnrollmentCardList {...listProps} />}
        </Stack>
      </Container>

      <EnrollmentDialog
        open={isDialogOpen}
        enrollment={enrollmentBeingEdited}
        majors={majors}
        onClose={closeDialog}
        onSaved={handleSaved}
      />

      <Snackbar
        open={confirmationMessage !== null}
        autoHideDuration={4000}
        onClose={hideConfirmation}
        message={confirmationMessage}
      />
    </Box>
  )
}
