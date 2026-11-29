export type EnrollmentStatus = 'Enrolled' | 'Waitlisted' | 'Dropped'

export type SearchMode = 'Contains' | 'ExactMatch'

export type SortDirection = 'Ascending' | 'Descending'

export type EnrollmentSortField = 'StudentName' | 'Email' | 'Course' | 'CreatedDate' | 'ModifiedDate'

export interface Enrollment {
  id: number
  studentName: string
  email: string
  majorCode: string
  majorName: string
  courseCode: string
  courseTitle: string
  status: EnrollmentStatus
  /** UTC timestamp, ISO 8601. */
  createdDate: string
  /** UTC timestamp, ISO 8601. */
  modifiedDate: string
}

export interface NewEnrollment {
  studentName: string
  email: string
  majorCode: string
  courseCode: string
  status: EnrollmentStatus
}

export interface Major {
  code: string
  name: string
}

export interface Course {
  code: string
  title: string
}

export interface PagedResult<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
}

export interface EnrollmentSearchParams {
  /** Empty means no search. */
  search: string
  mode: SearchMode
  /** Empty means any status. */
  status: EnrollmentStatus | ''
  /** Empty means any major. */
  majorCode: string
  sortBy: EnrollmentSortField
  sortDirection: SortDirection
  /** One-based, as the API expects. */
  page: number
  pageSize: number
}
