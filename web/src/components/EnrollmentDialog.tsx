import CloseIcon from '@mui/icons-material/Close'
import {
  Alert,
  Box,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  IconButton,
  MenuItem,
  Stack,
  TextField,
  Typography,
} from '@mui/material'
import { useState, type ChangeEvent, type SubmitEvent } from 'react'
import { createEnrollment, updateEnrollment } from '../api/enrollmentApi'
import type { Enrollment, Major, NewEnrollment } from '../api/types'
import { ENROLLMENT_STATUSES } from '../constants'
import { useCoursesForMajor } from '../hooks/useCoursesForMajor'

const FULL_ROW = { gridColumn: '1 / -1' }

const DIALOG_MAX_WIDTH = 760

const EMPTY_FORM: NewEnrollment = {
  studentName: '',
  email: '',
  majorCode: '',
  courseCode: '',
  status: 'Enrolled',
}

interface EnrollmentDialogProps {
  open: boolean
  /** Null means add a new enrollment. */
  enrollment: Enrollment | null
  majors: Major[]
  onClose: () => void
  onSaved: (savedEnrollment: Enrollment, wasEdit: boolean) => void
}

function toForm(enrollment: Enrollment | null): NewEnrollment {
  if (!enrollment) return EMPTY_FORM
  const { studentName, email, majorCode, courseCode, status } = enrollment
  return { studentName, email, majorCode, courseCode, status }
}

function getSubmitLabel(isSaving: boolean, isEdit: boolean): string {
  if (isSaving) return 'Saving…'
  if (isEdit) return 'Save changes'
  return 'Add enrollment'
}

/** Remounts the form for each enrollment so its fields reset. */
export function EnrollmentDialog(props: EnrollmentDialogProps) {
  return <EnrollmentDialogForm key={props.enrollment?.id ?? 'new'} {...props} />
}

function EnrollmentDialogForm({ open, enrollment, majors, onClose, onSaved }: EnrollmentDialogProps) {
  const isEdit = enrollment !== null
  const [form, setForm] = useState(toForm(enrollment))
  const [isSaving, setIsSaving] = useState(false)
  const [errorMessage, setErrorMessage] = useState<string | null>(null)
  const { courses, isLoading: isLoadingCourses } = useCoursesForMajor(form.majorCode)

  const submitLabel = getSubmitLabel(isSaving, isEdit)

  // Each field has a name that matches its key in the form.
  function handleFieldChange(event: ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) {
    const field = event.target.name as keyof NewEnrollment
    setForm({ ...form, [field]: event.target.value })
  }

  // Courses depend on the major, so changing it clears the course.
  function handleMajorChange(event: ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) {
    setForm({ ...form, majorCode: event.target.value, courseCode: '' })
  }

  function close() {
    setErrorMessage(null)
    onClose()
  }

  async function submit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault()
    setIsSaving(true)
    setErrorMessage(null)

    try {
      let savedEnrollment: Enrollment

      if (isEdit) {
        savedEnrollment = await updateEnrollment(enrollment.id, form)
      } else {
        savedEnrollment = await createEnrollment(form)
        setForm(EMPTY_FORM)
      }

      onSaved(savedEnrollment, isEdit)
      close()
    } catch (error) {
      setErrorMessage(error instanceof Error ? error.message : 'Could not save the enrollment.')
    } finally {
      setIsSaving(false)
    }
  }

  return (
    <Dialog
      open={open}
      onClose={close}
      fullWidth
      maxWidth={false}
      slotProps={{ paper: { sx: { maxWidth: DIALOG_MAX_WIDTH } } }}
    >
      <form onSubmit={submit}>
        <DialogTitle
          component="div"
          sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', pb: 1 }}
        >
          <Typography variant="h2" component="h2">
            {isEdit ? 'Edit enrollment' : 'Add enrollment'}
          </Typography>
          <IconButton aria-label="Close" edge="end" onClick={close} disabled={isSaving}>
            <CloseIcon />
          </IconButton>
        </DialogTitle>

        <DialogContent>
          <Stack spacing={2.5}>
            <Typography variant="body2" color="text.secondary">
              {isEdit ? 'Update the enrollment details.' : 'Enter the student’s details to enroll them in a course.'}
            </Typography>

            {errorMessage && <Alert severity="error">{errorMessage}</Alert>}

            <Box sx={{ display: 'grid', gap: 2, gridTemplateColumns: { xs: '1fr', sm: '1fr 1fr' } }}>
              <TextField
                required
                name="studentName"
                label="Student name"
                sx={FULL_ROW}
                value={form.studentName}
                onChange={handleFieldChange}
              />
              <TextField
                required
                type="email"
                name="email"
                label="Email"
                sx={FULL_ROW}
                value={form.email}
                // The email identifies the student, so it cannot change.
                disabled={isEdit}
                onChange={handleFieldChange}
              />
              <TextField
                required
                select
                label="Major"
                value={form.majorCode}
                onChange={handleMajorChange}
              >
                {majors.map((major) => (
                  <MenuItem key={major.code} value={major.code}>
                    {major.name}
                  </MenuItem>
                ))}
              </TextField>
              <TextField
                required
                select
                name="courseCode"
                label="Course"
                value={form.courseCode}
                disabled={!form.majorCode || isLoadingCourses}
                onChange={handleFieldChange}
              >
                {courses.map((course) => (
                  <MenuItem key={course.code} value={course.code}>
                    {course.code} · {course.title}
                  </MenuItem>
                ))}
              </TextField>
              <TextField
                select
                name="status"
                label="Status"
                value={form.status}
                onChange={handleFieldChange}
              >
                {ENROLLMENT_STATUSES.map((status) => (
                  <MenuItem key={status} value={status}>
                    {status}
                  </MenuItem>
                ))}
              </TextField>
            </Box>
          </Stack>
        </DialogContent>

        <DialogActions sx={{ px: 3, py: 2, borderTop: 1, borderColor: 'divider' }}>
          <Button color="inherit" onClick={close} disabled={isSaving}>
            Cancel
          </Button>
          <Button type="submit" variant="contained" disabled={isSaving}>
            {submitLabel}
          </Button>
        </DialogActions>
      </form>
    </Dialog>
  )
}
