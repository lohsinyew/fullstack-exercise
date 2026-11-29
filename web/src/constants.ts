import type { EnrollmentStatus } from './api/types'

/** Searches start at this many characters. */
export const MIN_SEARCH_LENGTH = 3

/** Wait after the last keystroke before searching. */
export const SEARCH_DEBOUNCE_MS = 300

export const PAGE_SIZE_OPTIONS = [5, 10, 25, 50]

export const DEFAULT_PAGE_SIZE = 10

/** Same limit as the API. */
export const MAX_SEARCH_LENGTH = 100

export const ENROLLMENT_STATUSES: EnrollmentStatus[] = ['Enrolled', 'Waitlisted', 'Dropped']
