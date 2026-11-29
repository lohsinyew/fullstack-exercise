import { useEffect, useState } from 'react'
import { getCoursesForMajor } from '../api/enrollmentApi'
import type { Course } from '../api/types'

const NO_COURSES: Course[] = []

interface LoadedCourses {
  majorCode: string
  courses: Course[]
}

export function useCoursesForMajor(majorCode: string): { courses: Course[]; isLoading: boolean } {
  const [loaded, setLoaded] = useState<LoadedCourses | null>(null)

  useEffect(
    function loadCourses() {
      if (!majorCode) {
        return
      }

      const controller = new AbortController()

      async function load() {
        try {
          const courses = await getCoursesForMajor(majorCode, controller.signal)
          setLoaded({ majorCode, courses })
        } catch {
          if (!controller.signal.aborted) {
            setLoaded({ majorCode, courses: NO_COURSES })
          }
        }
      }

      load()

      return function cancelRequest() {
        controller.abort()
      }
    },
    [majorCode],
  )

  // Hide courses loaded for a previous major.
  const isCurrent = loaded?.majorCode === majorCode

  if (isCurrent) {
    return { courses: loaded.courses, isLoading: false }
  }

  return { courses: NO_COURSES, isLoading: majorCode !== '' }
}
