import SchoolIcon from '@mui/icons-material/School'
import { AppBar, Box, Container, Toolbar, Typography } from '@mui/material'

export function AppHeader() {
  return (
    <AppBar
      position="static"
      color="inherit"
      elevation={0}
      sx={{ borderBottom: 1, borderColor: 'divider', bgcolor: 'background.paper' }}
    >
      <Container maxWidth="xl">
        <Toolbar disableGutters sx={{ gap: 1.5 }}>
          <Box
            sx={{
              display: 'grid',
              placeItems: 'center',
              width: 36,
              height: 36,
              borderRadius: 2,
              bgcolor: 'primary.main',
              color: 'primary.contrastText',
            }}
          >
            <SchoolIcon fontSize="small" />
          </Box>
          <Typography variant="h2" component="span" sx={{ fontWeight: 700 }}>
            Enrollment Manager
          </Typography>
        </Toolbar>
      </Container>
    </AppBar>
  )
}
