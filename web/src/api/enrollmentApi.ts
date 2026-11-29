import type { Course, Enrollment, EnrollmentSearchParams, Major, NewEnrollment, PagedResult } from './types'

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? ''
const ENROLLMENTS_URL = `${API_BASE_URL}/api/enrollments`

interface ProblemDetails {
  title?: string
  errors?: Record<string, string[]>
}

export async function searchEnrollments(
  params: EnrollmentSearchParams,
  signal: AbortSignal,
): Promise<PagedResult<Enrollment>> {
  const query = new URLSearchParams({
    mode: params.mode,
    sortBy: params.sortBy,
    sortDirection: params.sortDirection,
    page: String(params.page),
    pageSize: String(params.pageSize),
  })
  if (params.search) query.set('search', params.search)
  if (params.status) query.set('status', params.status)
  if (params.majorCode) query.set('majorCode', params.majorCode)

  const response = await fetch(`${ENROLLMENTS_URL}?${query}`, { signal })
  return readJson<PagedResult<Enrollment>>(response)
}

export async function getMajors(signal: AbortSignal): Promise<Major[]> {
  const response = await fetch(`${API_BASE_URL}/api/majors`, { signal })
  return readJson<Major[]>(response)
}

export async function getCoursesForMajor(majorCode: string, signal: AbortSignal): Promise<Course[]> {
  const response = await fetch(`${API_BASE_URL}/api/majors/${encodeURIComponent(majorCode)}/courses`, { signal })
  return readJson<Course[]>(response)
}

export function createEnrollment(enrollment: NewEnrollment): Promise<Enrollment> {
  return sendEnrollment(ENROLLMENTS_URL, 'POST', enrollment)
}

export function updateEnrollment(id: number, enrollment: NewEnrollment): Promise<Enrollment> {
  return sendEnrollment(`${ENROLLMENTS_URL}/${id}`, 'PUT', enrollment)
}

async function sendEnrollment(url: string, method: 'POST' | 'PUT', enrollment: NewEnrollment): Promise<Enrollment> {
  const response = await fetch(url, {
    method,
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(enrollment),
  })
  return readJson<Enrollment>(response)
}

async function readJson<T>(response: Response): Promise<T> {
  if (!response.ok) {
    throw new Error(await describeFailure(response))
  }
  return (await response.json()) as T
}

async function describeFailure(response: Response): Promise<string> {
  try {
    const problem = (await response.json()) as ProblemDetails
    const messages = Object.values(problem.errors ?? {}).flat()
    if (messages.length > 0) {
      return messages.join(' ')
    }
    return problem.title ?? `Request failed (${response.status}).`
  } catch {
    return `Request failed (${response.status}).`
  }
}
