import { useEffect, useMemo, useState } from 'react'
import type { GridPaginationModel, GridSortModel } from '@mui/x-data-grid'
import { searchEnrollments } from '../api/enrollmentApi'
import type { Enrollment, EnrollmentSearchParams, EnrollmentStatus, PagedResult, SearchMode } from '../api/types'
import { DEFAULT_PAGE_SIZE, MIN_SEARCH_LENGTH, SEARCH_DEBOUNCE_MS } from '../constants'
import { DEFAULT_SORT_MODEL, toApiSort } from '../sorting'
import { useDebouncedValue } from './useDebouncedValue'

function isDefaultSort(sortModel: GridSortModel): boolean {
  const [defaultSort] = DEFAULT_SORT_MODEL
  const [currentSort] = sortModel

  const hasOneSort = sortModel.length === 1
  const isSameColumn = currentSort?.field === defaultSort.field
  const isSameDirection = currentSort?.sort === defaultSort.sort

  return hasOneSort && isSameColumn && isSameDirection
}

const NO_ENROLLMENTS: Enrollment[] = []

interface SearchResult {
  page: PagedResult<Enrollment>
  search: string
}

interface RequestOutcome {
  requestKey: string
  errorMessage: string | null
}

function toErrorMessage(error: unknown): string {
  if (error instanceof Error) {
    return error.message
  }

  return 'Something went wrong. Please try again.'
}

/** Holds the search, filter, sort and paging state, and loads the enrollments. */
export function useEnrollmentSearch() {
  const [searchText, setSearchText] = useState('')
  const [mode, setMode] = useState<SearchMode>('Contains')
  const [sortModel, setSortModel] = useState<GridSortModel>(DEFAULT_SORT_MODEL)
  const [paginationModel, setPaginationModel] = useState<GridPaginationModel>({
    page: 0,
    pageSize: DEFAULT_PAGE_SIZE,
  })
  const [statusFilter, setStatusFilter] = useState<EnrollmentStatus | ''>('')
  const [majorFilter, setMajorFilter] = useState('')
  const [result, setResult] = useState<SearchResult | null>(null)
  const [outcome, setOutcome] = useState<RequestOutcome>({ requestKey: '', errorMessage: null })
  const [reloadCount, setReloadCount] = useState(0)

  const trimmedText = searchText.trim()
  const debouncedText = useDebouncedValue(trimmedText, SEARCH_DEBOUNCE_MS)
  const hasEnoughCharacters = debouncedText.length >= MIN_SEARCH_LENGTH
  const activeSearch = hasEnoughCharacters ? debouncedText : ''
  const isSearchTextTooShort = trimmedText.length > 0 && trimmedText.length < MIN_SEARCH_LENGTH
  const { sortBy, sortDirection } = toApiSort(sortModel)
  const { page, pageSize } = paginationModel

  // The match type does nothing without a search term.
  const effectiveMode: SearchMode = activeSearch ? mode : 'Contains'
  const searchParams = useMemo(
    function buildSearchParams(): EnrollmentSearchParams {
      return {
        search: activeSearch,
        mode: effectiveMode,
        status: statusFilter,
        majorCode: majorFilter,
        sortBy,
        sortDirection,
        page: page + 1,
        pageSize,
      }
    },
    [activeSearch, effectiveMode, statusFilter, majorFilter, sortBy, sortDirection, page, pageSize],
  )
  // A reload re-sends the same params, so it is part of the key.
  const requestKey = `${JSON.stringify(searchParams)}#${reloadCount}`
  const isLoading = outcome.requestKey !== requestKey

  useEffect(
    function loadEnrollments() {
      const controller = new AbortController()

      async function load() {
        try {
          const newResult = await searchEnrollments(searchParams, controller.signal)
          setResult({ page: newResult, search: searchParams.search })
          setOutcome({ requestKey, errorMessage: null })
        } catch (error) {
          if (!controller.signal.aborted) {
            setOutcome({ requestKey, errorMessage: toErrorMessage(error) })
          }
        }
      }

      load()

      return function cancelRequest() {
        controller.abort()
      }
    },
    [searchParams, requestKey],
  )

  const hasSearchOrFilter = searchText !== '' || statusFilter !== '' || majorFilter !== ''
  const canReset = hasSearchOrFilter || mode !== 'Contains' || !isDefaultSort(sortModel)

  function goToFirstPage() {
    setPaginationModel({ page: 0, pageSize })
  }

  function changeSearchText(text: string) {
    // Short text is not searched, so the list and page stay as they are.
    const longestText = Math.max(text.trim().length, trimmedText.length)
    setSearchText(text)

    if (longestText >= MIN_SEARCH_LENGTH) {
      goToFirstPage()
    }
  }

  function changeMode(newMode: SearchMode) {
    setMode(newMode)

    if (activeSearch) {
      goToFirstPage()
    }
  }

  function changeStatusFilter(status: EnrollmentStatus | '') {
    setStatusFilter(status)
    goToFirstPage()
  }

  function changeMajorFilter(majorCode: string) {
    setMajorFilter(majorCode)
    goToFirstPage()
  }

  function changeSortModel(newSortModel: GridSortModel) {
    setSortModel(newSortModel)
    goToFirstPage()
  }

  function resetAll() {
    setSearchText('')
    setMode('Contains')
    setStatusFilter('')
    setMajorFilter('')
    setSortModel(DEFAULT_SORT_MODEL)
    goToFirstPage()
  }

  function refresh() {
    setReloadCount(reloadCount + 1)
  }

  function reloadFromFirstPage() {
    goToFirstPage()
    refresh()
  }

  return {
    searchText,
    changeSearchText,
    isSearchTextTooShort,
    mode,
    changeMode,
    statusFilter,
    changeStatusFilter,
    majorFilter,
    changeMajorFilter,
    sortModel,
    changeSortModel,
    canReset,
    resetAll,
    paginationModel,
    changePaginationModel: setPaginationModel,
    enrollments: result ? result.page.items : NO_ENROLLMENTS,
    totalCount: result ? result.page.totalCount : 0,
    /** The search text the shown list was loaded for. */
    resultSearch: result ? result.search : '',
    hasLoadedOnce: result !== null,
    isLoading,
    errorMessage: isLoading ? null : outcome.errorMessage,
    refresh,
    reloadFromFirstPage,
  }
}
