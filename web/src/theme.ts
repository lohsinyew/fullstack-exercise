import { createTheme } from '@mui/material/styles'

const BORDER_COLOR = '#E4E7EC'

export const theme = createTheme({
  palette: {
    primary: { main: '#3B5BDB', dark: '#2F49B0', light: '#EDF2FF' },
    background: { default: '#F5F6F8', paper: '#FFFFFF' },
    text: { primary: '#1A2233', secondary: '#5B6475' },
    divider: BORDER_COLOR,
  },
  shape: { borderRadius: 10 },
  typography: {
    fontFamily: '"Inter Variable", system-ui, -apple-system, "Segoe UI", Roboto, sans-serif',
    h1: { fontSize: '1.75rem', fontWeight: 700, letterSpacing: '-0.02em', lineHeight: 1.25 },
    h2: { fontSize: '1.125rem', fontWeight: 600, letterSpacing: '-0.01em' },
    subtitle1: { fontWeight: 600 },
    button: { textTransform: 'none', fontWeight: 600 },
  },
  components: {
    MuiButton: {
      defaultProps: { disableElevation: true },
      styleOverrides: { root: { borderRadius: 8, paddingInline: 16 } },
    },
    MuiTextField: { defaultProps: { size: 'small' } },
    MuiPaper: { styleOverrides: { outlined: { borderColor: BORDER_COLOR } } },
    MuiDialog: { styleOverrides: { paper: { borderRadius: 14 } } },
    MuiToggleButton: {
      styleOverrides: { root: { textTransform: 'none', fontWeight: 600, paddingInline: 16 } },
    },
  },
})
