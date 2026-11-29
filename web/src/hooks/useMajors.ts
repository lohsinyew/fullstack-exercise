import { useEffect, useState } from 'react'
import { getMajors } from '../api/enrollmentApi'
import type { Major } from '../api/types'

const NO_MAJORS: Major[] = []

export function useMajors(): Major[] {
  const [majors, setMajors] = useState(NO_MAJORS)

  useEffect(function loadMajorsOnce() {
    const controller = new AbortController()

    async function loadMajors() {
      try {
        setMajors(await getMajors(controller.signal))
      } catch {
        // Without majors the dropdowns are just empty.
      }
    }

    loadMajors()

    return function cancelRequest() {
      controller.abort()
    }
  }, [])

  return majors
}
