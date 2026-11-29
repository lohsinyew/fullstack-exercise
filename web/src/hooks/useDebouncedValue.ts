import { useEffect, useState } from 'react'

/** Returns the value once it has stopped changing for delayMs. */
export function useDebouncedValue<T>(value: T, delayMs: number): T {
  const [debouncedValue, setDebouncedValue] = useState(value)

  useEffect(
    function startTimer() {
      const timer = setTimeout(function useNewValue() {
        setDebouncedValue(value)
      }, delayMs)

      return function cancelTimer() {
        clearTimeout(timer)
      }
    },
    [value, delayMs],
  )

  return debouncedValue
}
